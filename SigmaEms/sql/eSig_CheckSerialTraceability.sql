/*
    AOI auto stage-out traceability gate - "does this board actually have its traceability
    records?" - answered in ONE round trip of index seeks.

    Called from FrmAutoStageAOINew and FrmAutoStageOutTriAoi.

    =======================================================================================
    HOW THIS STAYS CHEAP (plant-wide since Oct-2026)

    Every lookup is a seek:
      - HasSmtLink: Tbl_TraceabilityLinkPool (PK) first - a small self-clearing table ONLY the
        linking screen writes, in the same transaction as the link. In normal flow this hits.
        On a MISS (older board, rework return, or genuinely unlinked) it requires a HEADER row
        on one of the runs the board has link rows in: runs found via
        IX_PP_TraceabilityLinkNew_PcbaSerialNumber, header sought per TraceabilityNumber.
        Not a serial lookup straight on PP_TraceabilityLinkNewSerialNbs: that table's
        PcbaSerialNumber_With_IncludedColumns index is - despite its name - keyed
        (TraceabilityNumber, LinkedDate, PcbaSerialNumber), so that would SCAN, and
        IX_PP_TLNSN_PcbaSerialNumber (PcbBatchTrace_Indexes.sql) was never created.
        Then (2b) every run the board has link rows in must have its header - see below.
      - HasPcbBatch: Tbl_PcbBakingSerial PK.
      - HasNegativeBalance: the board's link rows by the same serial index, joined to
        PP_RunItems by PK.
    The AOI forms still cache passes and re-check a failing serial at most once a minute.

    Tbl_PcbBakingSerial needs no index: SerialNumber is its clustered primary key already.
    =======================================================================================

    Run ONCE against the target SQL Server (CREATE, or re-run to replace).
*/

IF OBJECT_ID('dbo.eSig_CheckSerialTraceability', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_CheckSerialTraceability;
GO

/*
    Returns bits. The first two are deliberately the cheapest question that can be asked. The
    CALLER decides what to do with them, because whether a missing PCB batch record is a
    blocking fault depends on that product's PcbBatchLink gate.

        HasSmtLink         - the board has a PP traceability header row, i.e. it was linked at
                             the PP linking screen and its component records exist.
        HasPcbBatch        - the board has a bare-PCB batch record from 'PCB BAKING IN'.
        HasNegativeBalance - (only when @CheckNegativeBalance = 1) the board is linked to a reel
                             whose BalanceQty went NEGATIVE, i.e. more boards were linked to that
                             reel than it held - the "-ve" rows in the PP linking form's low-stock
                             grid. The board's record then names a reel that was already used up.
                             Always 0 when not asked for.

    @CheckNegativeBalance / @IgnoreLegacyPcbRow default to 0, so a caller built before they
    existed gets exactly the old behaviour.
*/
CREATE PROCEDURE dbo.eSig_CheckSerialTraceability
    @SerialNumber          VARCHAR(100),
    @MinWorkOrderDate      DATE = NULL,
    @CheckNegativeBalance  BIT  = 0,
    @IgnoreLegacyPcbRow    BIT  = 0,  -- PCB-batch-linked product: the legacy 'PCB' pseudo-row's
                                      -- balance is meaningless (the trigger decrements it for
                                      -- every board), so it must not count as negative.
    @NegativeCheckFromDate DATE = NULL -- the negative check applies only to work orders released
                                       -- on/after this date. Reels on older work orders went
                                       -- negative routinely (hundreds of rows plant-wide, Sep-2026)
                                       -- and would otherwise hold every board of them at AOI.
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @HasSmtLink BIT = 0;
    DECLARE @GateApplies BIT = 1;

    /*
        EFFECTIVE-DATE RULE. The gate applies only to work orders released on or after
        @MinWorkOrderDate. This is what makes the feature safe to switch on mid-flight: boards
        from work orders released before the cutoff were baked and linked under the old rules,
        have no PCB batch record and possibly no pool row, and must NOT be blocked for it.

        Same shape as the existing pre-2025-12-17 carve-out in FrmAutoStageAOINew.

        Resolved FIRST and short-circuits everything else, so an exempt board costs one seek
        and nothing more. A serial whose work order cannot be resolved is treated as EXEMPT -
        never block a board we cannot classify.
    */
    DECLARE @WoDate DATE, @BoardWo NVARCHAR(100);
    SELECT @WoDate = w.WorkOrderDate, @BoardWo = w.WorkOrderNumber
    FROM dbo.WorkOrderSerialNos s
    INNER JOIN dbo.WorkOrder w ON w.WorkOrderID = s.WorkOrderID
    WHERE s.SerialNumber = @SerialNumber;

    IF @MinWorkOrderDate IS NOT NULL
    BEGIN
        IF @WoDate IS NULL OR @WoDate < @MinWorkOrderDate
            SET @GateApplies = 0;
    END

    -- Same unresolvable-work-order rule for the negative check: never block what we can't classify.
    IF @NegativeCheckFromDate IS NOT NULL AND (@WoDate IS NULL OR @WoDate < @NegativeCheckFromDate)
        SET @CheckNegativeBalance = 0;

    IF @GateApplies = 0
    BEGIN
        SELECT CAST(0 AS BIT) AS GateApplies,
               CAST(1 AS BIT) AS HasSmtLink,     -- reported as satisfied; the caller passes it through
               CAST(1 AS BIT) AS HasPcbBatch,
               CAST(0 AS BIT) AS HasNegativeBalance;
        RETURN;
    END

    -- 1. Fast path: the recent-link pool. PK seek on a small table.
    IF EXISTS (SELECT 1 FROM dbo.Tbl_TraceabilityLinkPool WHERE SerialNumber = @SerialNumber)
        SET @HasSmtLink = 1;
    ELSE
        -- 2. Miss - board older than the pool retention (typically back from rework), or the
        --    pool was not yet in service when it was linked. Ask the authoritative table.
        --    A miss here is a real "not linked", not a stale cache.
        --
        --    Linking always writes a HEADER row (PP_TraceabilityLinkNewSerialNbs) right after
        --    the component rows, so a header on a run the board is linked in is the real answer.
        --    Seek: the header index leads on TraceabilityNumber, so the board's own runs are
        --    found first from its link rows (IX_PP_TraceabilityLinkNew_PcbaSerialNumber INCLUDEs
        --    RunItemID -> PP_RunItems PK -> PP_Run PK). A serial lookup straight on the header
        --    table would scan it (IX_PP_TLNSN_PcbaSerialNumber was never created).
        IF EXISTS (SELECT 1
                   FROM (SELECT DISTINCT r.TraceabilityNumber
                         FROM dbo.PP_TraceabilityLinkNew l
                         INNER JOIN dbo.PP_RunItems ri ON ri.RunItemID = l.RunItemID
                         INNER JOIN dbo.PP_Run r       ON r.RunID = ri.RunID
                         WHERE l.PcbaSerialNumber = @SerialNumber) t
                   INNER JOIN dbo.PP_TraceabilityLinkNewSerialNbs h
                           ON h.TraceabilityNumber = t.TraceabilityNumber
                          AND h.PcbaSerialNumber   = @SerialNumber)
            SET @HasSmtLink = 1;

    /*
        2b. EVERY run OF THE BOARD'S OWN WORK ORDER that the board has link rows in must have
            its header too. Link rows on such a run with no header mean the board was never
            (fully) linked there. Two ways this happens, both seen in Sep-2026 data:
              - the PP Traceability Relink tool's "not linked yet - will add" path inserts a
                link row and writes no header;
              - linking wrote every component row, but the header save that follows it never
                happened (form closed / grid save failed) - e.g. CTMB26391575: 96/96 rows on its
                TOP run, no header. No header also means its reels were never charged for it
                (Trg_UpdateBalanceQuantity fires on the header insert).
            Runs of OTHER work orders are deliberately ignored: a correction may link a board
            to the reel it really used on another work order's run (CNT2632-0653 -> 26290051),
            with no header there by design - 103 such boards in a 14-day sample.
            In that sample (43,196 SMT AOI boards) this flagged 13.
            Seen on ESC260207-01 (Sep-2026): 5 boards linked properly on the BOT run
            (26390047, 57 rows + header) were never linked on the TOP run (26390059) - they had
            only the one alternate-CPLD row the relink added there. They passed both checks
            above (pool row and header from the BOT linking), so without this they leave AOI
            with no TOP-side traceability.
            Reported as HasSmtLink = 0 so the existing AOI message and block apply unchanged.
            A pool hit does not short-circuit this: the pool is per serial, not per run.
            (Not caught - and cannot be from link rows alone: a side with NO rows at all.)
            Board's work order unresolvable -> skipped: never block what we cannot classify.
    */
    IF @HasSmtLink = 1 AND @BoardWo IS NOT NULL
       AND EXISTS (SELECT 1
                   FROM (SELECT DISTINCT r.TraceabilityNumber
                         FROM dbo.PP_TraceabilityLinkNew l
                         INNER JOIN dbo.PP_RunItems ri ON ri.RunItemID = l.RunItemID
                         INNER JOIN dbo.PP_Run r       ON r.RunID = ri.RunID
                         WHERE l.PcbaSerialNumber = @SerialNumber
                           AND r.WorkOrderNumber = @BoardWo) t
                   WHERE NOT EXISTS (SELECT 1 FROM dbo.PP_TraceabilityLinkNewSerialNbs h
                                     WHERE h.TraceabilityNumber = t.TraceabilityNumber
                                       AND h.PcbaSerialNumber   = @SerialNumber))
        SET @HasSmtLink = 0;

    /*
        3. Negative balance. Only asked when the board IS linked (an unlinked board is blocked
           already) and the caller wants it. The board's own link rows, by serial
           (IX_PP_TraceabilityLinkNew_PcbaSerialNumber INCLUDEs RunItemID - a seek, ~one row
           per BOM component), each joined to its reel by PK. So it is exact: only the reels
           THIS board was actually linked to count, across every run it was linked in.
           ReelChanged rows are included on purpose: a reel that went negative before it was
           changed still over-counted the boards linked to it.
           Self-clearing: once Quality corrects the reel's quantity the balance is no longer
           negative and the next check passes.
    */
    DECLARE @HasNegativeBalance BIT = 0;
    IF @CheckNegativeBalance = 1 AND @HasSmtLink = 1
       AND EXISTS (SELECT 1
                   FROM dbo.PP_TraceabilityLinkNew l
                   INNER JOIN dbo.PP_RunItems ri ON ri.RunItemID = l.RunItemID
                   WHERE l.PcbaSerialNumber = @SerialNumber
                     AND ri.BalanceQty < 0
                     AND ri.PcbBatchID IS NULL
                     AND ri.LoadedQty <> 0 AND ri.QtyPerBoard <> 0
                     AND (@IgnoreLegacyPcbRow = 0 OR ri.FeederPosition <> 'PCB'))
        SET @HasNegativeBalance = 1;

    SELECT
        CAST(1 AS BIT) AS GateApplies,
        @HasSmtLink AS HasSmtLink,
        CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.Tbl_PcbBakingSerial
                               WHERE SerialNumber = @SerialNumber)
                  THEN 1 ELSE 0 END AS BIT) AS HasPcbBatch,
        @HasNegativeBalance AS HasNegativeBalance;
END
GO
