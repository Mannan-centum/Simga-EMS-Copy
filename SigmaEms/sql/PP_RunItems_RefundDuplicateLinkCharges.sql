/* =====================================================================================
   Refund reel balance charged by duplicate link headers (05-Nov-2026)

   Every row deleted by PP_TraceabilityLinkNewSerialNbs_NoDuplicateLinks.sql had fired
   Trg_UpdateBalanceQuantity on insert, which takes QtyPerBoard off every feeder row
   that was live (ReelChanged = 0, PcbBatchID IS NULL) on that run at that moment.
   The rows are gone; the charges were not. Result: early "CHANGE REEL" alarms, false
   balance stops at linking, and AOI holds for boards linked to a reel driven negative.

   A reel is credited QtyPerBoard for each deleted duplicate on its run whose LinkedDate
   falls inside the reel's live window:
     start = later of ScanDateTime and the first board linked to this reel
             (linking is blocked until a new reel is verified, so it cannot be charged
             before it was scanned; the first-board time guards hand-edited ScanDateTimes)
     end   = ScanDateTime of the next row on the same feeder (open for a live reel)
   That is the conservative direction: it can under-credit, never over-credit. The new
   balance is capped at LoadedQty.

   Scope: runs with duplicates on or after 2026-09-29, the AOI negative-balance cutoff
   (PpLinkBalanceGate). Older runs are finished and not held by any gate.

   @Apply = 0 -> report only.  @Apply = 1 -> back up, update, report.
   Backup: PP_RunItems_BalanceBackup_20261105 (RunItemID, BalanceQty before, refund).
   Rollback: UPDATE ri SET BalanceQty = b.OldBalanceQty FROM PP_RunItems ri
             JOIN PP_RunItems_BalanceBackup_20261105 b ON b.RunItemID = ri.RunItemID;
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Apply BIT = 0;
DECLARE @From DATETIME = '2026-09-29';

IF OBJECT_ID('tempdb..#runs') IS NOT NULL DROP TABLE #runs;
IF OBJECT_ID('tempdb..#items') IS NOT NULL DROP TABLE #items;
IF OBJECT_ID('tempdb..#calc') IS NOT NULL DROP TABLE #calc;

SELECT DISTINCT r.RunID, r.TraceabilityNumber
INTO #runs
FROM dbo.PP_Run r
JOIN dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105 b ON b.TraceabilityNumber = r.TraceabilityNumber
WHERE b.LinkedDate >= @From;

SELECT ri.RunItemID, ru.RunID, ru.TraceabilityNumber, ri.FeederPosition, ri.ComponentPartNumber,
       ri.QtyPerBoard, ri.LoadedQty, ri.BalanceQty, ri.ReelChanged, ri.ScanDateTime,
       fb.FirstBoard,
       nx.NextScan
INTO #items
FROM #runs ru
JOIN dbo.PP_RunItems ri ON ri.RunID = ru.RunID
OUTER APPLY (SELECT MIN(h.LinkedDate) AS FirstBoard
             FROM dbo.PP_TraceabilityLinkNew l
             JOIN dbo.PP_TraceabilityLinkNewSerialNbs h
               ON h.PcbaSerialNumber = l.PcbaSerialNumber AND h.TraceabilityNumber = ru.TraceabilityNumber
             WHERE l.RunItemID = ri.RunItemID) fb
OUTER APPLY (SELECT MIN(n.ScanDateTime) AS NextScan
             FROM dbo.PP_RunItems n
             WHERE n.RunID = ri.RunID AND n.FeederPosition = ri.FeederPosition
               AND n.RunItemID > ri.RunItemID AND n.PcbBatchID IS NULL) nx
WHERE ri.PcbBatchID IS NULL
  AND ri.QtyPerBoard > 0;

SELECT i.*,
       d.Dups,
       d.Dups * i.QtyPerBoard AS Refund,
       CASE WHEN i.BalanceQty + d.Dups * i.QtyPerBoard > i.LoadedQty THEN i.LoadedQty
            ELSE i.BalanceQty + d.Dups * i.QtyPerBoard END AS NewBalanceQty
INTO #calc
FROM #items i
CROSS APPLY (SELECT COUNT(*) AS Dups
             FROM dbo.PP_TraceabilityLinkNewSerialNbs_DupBackup_20261105 b
             WHERE b.TraceabilityNumber = i.TraceabilityNumber
               AND i.FirstBoard IS NOT NULL            -- a reel no board was linked to was never live
               AND b.LinkedDate >= CASE WHEN i.ScanDateTime > i.FirstBoard THEN i.ScanDateTime ELSE i.FirstBoard END
               AND (i.NextScan IS NULL OR b.LinkedDate < i.NextScan)) d
WHERE d.Dups > 0;

/* ---- report ---- */
SELECT TraceabilityNumber, RunID, COUNT(*) AS ReelsCredited, SUM(NewBalanceQty - BalanceQty) AS QtyCredited,
       SUM(CASE WHEN BalanceQty < 0 THEN 1 ELSE 0 END) AS NegativeBefore,
       SUM(CASE WHEN NewBalanceQty < 0 THEN 1 ELSE 0 END) AS NegativeAfter,
       SUM(CASE WHEN ReelChanged = 0 THEN 1 ELSE 0 END) AS LiveReelsCredited
FROM #calc
GROUP BY TraceabilityNumber, RunID
ORDER BY TraceabilityNumber;

IF @Apply = 1
BEGIN
    BEGIN TRAN;

    IF OBJECT_ID('dbo.PP_RunItems_BalanceBackup_20261105') IS NOT NULL
        THROW 50001, 'PP_RunItems_BalanceBackup_20261105 already exists - refund already applied. Not applying twice.', 1;

    SELECT RunItemID, RunID, TraceabilityNumber, FeederPosition, ComponentPartNumber,
           BalanceQty AS OldBalanceQty, NewBalanceQty, Dups, Refund, GETDATE() AS AppliedAt
    INTO dbo.PP_RunItems_BalanceBackup_20261105
    FROM #calc;

    UPDATE ri
    SET BalanceQty = c.NewBalanceQty
    FROM dbo.PP_RunItems ri
    JOIN #calc c ON c.RunItemID = ri.RunItemID
    WHERE ri.BalanceQty = c.BalanceQty;   -- skip a row a link charged since the report was built

    SELECT @@ROWCOUNT AS RowsUpdated, (SELECT COUNT(*) FROM #calc) AS RowsPlanned;

    COMMIT;
END
