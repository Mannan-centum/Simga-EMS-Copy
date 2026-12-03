/* =====================================================================================
   PP_TraceabilityLinkNewSerialNbs - one header row per (TraceabilityNumber, serial)

   WHY
   Two stations link the same boards: the conveyor auto-scanner, and a catch-up station
   before AOI that scans every board so the ones the conveyor missed get linked.
   FrmPpRunSerialNbLinkNew's "already linked" check reads a list held in memory and loaded
   when the traceability number was entered, so it never sees the other station's links.
   Every board was therefore linked twice: 74,302 extra header rows on 1,132 traceability
   numbers as of 05-Nov-2026 (1,245 of them on 05-Nov alone).
   Each extra row fires Trg_UpdateBalanceQuantity, which charges the reels a second time
   (false "CHANGE REEL NOW" alarms and balance stops), and lets the linked count pass the
   work-order quantity. The component link rows (PP_TraceabilityLinkNew) are skip-if-exists,
   so the boards' actual component traceability was NOT doubled.

   WHAT THIS DOES
   1. Backs up every row about to be deleted (with the TraceID that is kept in its place).
   2. INSTEAD OF INSERT trigger: a duplicate insert is skipped without an error, so the build
      currently on the floor keeps working unchanged. The DataAdapter save still reports
      success (verified on LocalDB with the typed adapter's exact INSERT;SELECT
      SCOPE_IDENTITY() command). The AFTER triggers (balance, _Temp copy) fire only for rows
      actually stored. Side effect: the client no longer gets the new TraceID back. The
      form reads TraceID from the DB (getTraceIDForSlnb), never from the grid.
   3. Deletes the duplicates, keeping the EARLIEST link (LinkedDate, then TraceID). No delete
      trigger exists, so reel balances are not touched. No duplicate row has remarks.
   4. Unique index - the backstop for two stations inserting in the same instant.
      Standard Edition: no ONLINE build, so linking waits while it builds.

   ROLLBACK
     DROP INDEX UX_PP_TLNSN_TraceNb_Serial ON dbo.PP_TraceabilityLinkNewSerialNbs;
     DROP TRIGGER dbo.trg_PP_TLNSN_SkipDuplicateLink;
     SET IDENTITY_INSERT dbo.PP_TraceabilityLinkNewSerialNbs ON;  -- (disable the AFTER triggers first,
     INSERT ... SELECT TraceID, ... FROM dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105;  -- or reels are charged again)
     SET IDENTITY_INSERT dbo.PP_TraceabilityLinkNewSerialNbs OFF;

   Run with sqlcmd (uses GO). Safe to re-run: every step is guarded.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

/* ---- 1. Backup -------------------------------------------------------------------- */
IF OBJECT_ID('dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105') IS NULL
BEGIN
    WITH r AS (
        SELECT h.TraceID, h.TraceabilityNumber, h.PcbaSerialNumber, h.Operator, h.LinkedDate,
               ROW_NUMBER()  OVER (PARTITION BY h.TraceabilityNumber, h.PcbaSerialNumber ORDER BY h.LinkedDate, h.TraceID) AS rn,
               FIRST_VALUE(h.TraceID) OVER (PARTITION BY h.TraceabilityNumber, h.PcbaSerialNumber ORDER BY h.LinkedDate, h.TraceID) AS KeptTraceID
        FROM dbo.PP_TraceabilityLinkNewSerialNbs h)
    SELECT TraceID, TraceabilityNumber, PcbaSerialNumber, Operator, LinkedDate, KeptTraceID,
           CAST(GETDATE() AS DATETIME) AS BackedUpAt
    INTO dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105
    FROM r WHERE rn > 1;

    ALTER TABLE dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105
        ADD CONSTRAINT PK_PP_TLNSN_DupBackup_20261105 PRIMARY KEY (TraceID);
END
SELECT COUNT(*) AS BackedUpRows FROM dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105;
GO

/* ---- 2. Skip duplicate inserts (stops new duplicates immediately) --------------------- */
CREATE OR ALTER TRIGGER dbo.trg_PP_TLNSN_SkipDuplicateLink
ON dbo.PP_TraceabilityLinkNewSerialNbs
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    -- A board already linked to this traceability number (by the other station) is not
    -- linked again. Also collapses duplicates within one multi-row insert.
    INSERT INTO dbo.PP_TraceabilityLinkNewSerialNbs (TraceabilityNumber, PcbaSerialNumber, Operator, LinkedDate)
    SELECT i.TraceabilityNumber, i.PcbaSerialNumber, i.Operator, i.LinkedDate
    FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY TraceabilityNumber, PcbaSerialNumber ORDER BY LinkedDate) AS rn
          FROM inserted) i
    WHERE i.rn = 1
      AND NOT EXISTS (SELECT 1 FROM dbo.PP_TraceabilityLinkNewSerialNbs h
                      WHERE h.TraceabilityNumber = i.TraceabilityNumber
                        AND h.PcbaSerialNumber   = i.PcbaSerialNumber);
END
GO

/* ---- 3. Delete the backed-up duplicates, in batches (short locks) --------------------- */
DECLARE @n INT = 1, @total INT = 0;
WHILE @n > 0
BEGIN
    DELETE TOP (5000) h
    FROM dbo.PP_TraceabilityLinkNewSerialNbs h
    JOIN dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105 b ON b.TraceID = h.TraceID;
    SET @n = @@ROWCOUNT;
    SET @total += @n;
END
SELECT @total AS DeletedRows;
SELECT COUNT(*) AS RemainingDuplicatePairs
FROM (SELECT 1 x FROM dbo.PP_TraceabilityLinkNewSerialNbs
      GROUP BY TraceabilityNumber, PcbaSerialNumber HAVING COUNT(*) > 1) d;
GO

/* ---- 4. Unique key (backstop for a same-instant insert from two stations) ------------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.PP_TraceabilityLinkNewSerialNbs')
                 AND name = 'UX_PP_TLNSN_TraceNb_Serial')
    CREATE UNIQUE NONCLUSTERED INDEX UX_PP_TLNSN_TraceNb_Serial
        ON dbo.PP_TraceabilityLinkNewSerialNbs (TraceabilityNumber, PcbaSerialNumber);
GO
