/*
    Reel balance controls from the shop-floor MOM of 29-Sep-2026 - PLANT-WIDE, all products.

    Two rows, both SpecificValue = '*' (every product; SigmaDataHandler.TryGetPcbGate ranks
    '*' LAST, so any prefix / full product-code row still overrides it - e.g. the existing
    'R01' AoiTraceabilityGate row keeps its own 2026-08-12 date).

    A. 'PpLinkBalanceGate' '*'  - switches on:
       1. PP linking (FrmPpRunSerialNbLinkNew): a board is NOT linked while any live reel of
          the run cannot supply it (BalanceQty < QtyPerBoard), or while two legacy 'PCB' rows
          of the same part are open at once. Stop-symbol pop-up; operator registers the reel
          change (or completes Advance Reel Change verification) and scans again.
          Immediate - it only refuses the NEXT scan.
       2. AOI (FrmAutoStageAOINew / FrmAutoStageOutTriAoi): a board linked to a reel whose
          balance is NEGATIVE is held. SpecificReturnValue = effective date, compared against
          WorkOrder.WorkOrderDate - reels on older work orders went negative routinely
          (29-Sep-2026: 84 of the last 14 days' 147 runs had a live reel already short), and
          those boards must not all be held for reels that went negative before the rule.

    B. 'AoiTraceabilityGate' '*'  - AOI holds a board with NO SMT traceability at all (never
       linked at PP linking). This was R01-only; MOM item 3 asks for it plant-wide. Also
       effective-dated on the work order. The extra PCB-batch requirement stays R01-only -
       it follows 'PcbBatchLink', which is untouched.
       Measured 16-29 Sep-2026 at the AOI TOP/BOTTOM stages: >99% of boards were linked;
       the unlinked ones (G09 56, TR1 51, A13 35, IN1 73, LM1 86, T20 27, ...) are exactly the
       gaps this is meant to stop.

    SCOPE IS SMT ONLY. PP linking and reel change are SMT by nature. At AOI the gate acts only
    while the board's WipStage is an SMT AOI stage (contains 'AOI', not 'PTH' - i.e. AOI TOP /
    AOI BOTTOM; the only other AOI stages in use are AOI PTH-TOP / AOI PTH-BOTTOM), and the
    PTH AOI forms (FrmAutoStageOutTriPTHAoi, FrmPTHAOI2) are not gated at all.

    Deleting a row is the instant rollback for what it controls.

    NOT plant-wide, by design: the reel-change interlock needs no row (always on for every
    product), and PCB batch capture/linking stays Rafael-only - it needs the bake-in data
    matrix scan, which other products' PCBs are not known to carry.

    ORDER OF DEPLOYMENT - this matters:
      a. Re-run sql/eSig_CheckSerialTraceability.sql. The app sends the new parameters only
         for products carrying row A; the OLD proc would reject the call, and the gate
         treats a failed call as "don't block".
      b. Publish the app build - with every production PC updated (ClickOnce).
      c. Run the step 0 queries.
      d. Insert the rows (step 1). Set the date to the go-live day.

    Run once, out of band.
*/

/* ------------------------------------------------------------------------------------------
   0a. LINKING impact on day one: runs still being linked whose live reel is already short.
       Their next scan is refused until the reel change is registered. Read-only.
   ------------------------------------------------------------------------------------------ */
SELECT r.WorkOrderNumber, r.TraceabilityNumber, r.SmtLine, ri.FeederPosition, ri.ComponentPartNumber,
       ri.LoadedQty, ri.BalanceQty, ri.QtyPerBoard
FROM dbo.PP_RunItems ri
INNER JOIN dbo.PP_Run r ON r.RunID = ri.RunID
WHERE r.RunDate >= DATEADD(DAY, -14, GETDATE())
  AND ri.ReelChanged = 0
  AND ri.PcbBatchID IS NULL
  AND ri.LoadedQty <> 0 AND ri.QtyPerBoard <> 0
  AND ri.BalanceQty < ri.QtyPerBoard
  AND (SELECT COUNT(*) FROM dbo.PP_TraceabilityLinkNewSerialNbs h
       WHERE h.TraceabilityNumber = r.TraceabilityNumber) < r.WorkOrderQty
ORDER BY r.SmtLine, r.WorkOrderNumber, ri.FeederPosition;
GO

/* ------------------------------------------------------------------------------------------
   0b. Runs with two legacy PCB rows of the same part open at once (linking refused).
       0 on 29-Sep-2026. Read-only.
   ------------------------------------------------------------------------------------------ */
SELECT r.WorkOrderNumber, r.TraceabilityNumber, ri.ComponentPartNumber, COUNT(*) AS OpenPcbRows
FROM dbo.PP_RunItems ri
INNER JOIN dbo.PP_Run r ON r.RunID = ri.RunID
WHERE r.RunDate >= DATEADD(DAY, -30, GETDATE())
  AND ri.FeederPosition = 'PCB' AND ri.ReelChanged = 0 AND ri.PcbBatchID IS NULL
GROUP BY r.WorkOrderNumber, r.TraceabilityNumber, ri.ComponentPartNumber
HAVING COUNT(*) > 1;
GO

/* ------------------------------------------------------------------------------------------
   1. Switch on plant-wide.
   ------------------------------------------------------------------------------------------ */
INSERT INTO dbo.Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificValue, SpecificConditions, SpecificReturnValue)
SELECT 'FrmStageout', 'PpLinkBalanceGate', '*', 'none', '2026-10-01'      -- << go-live date
WHERE NOT EXISTS (SELECT 1 FROM dbo.Tbl_ProgramSpecifics
                  WHERE ProgramName = 'FrmStageout' AND MethodName = 'PpLinkBalanceGate'
                    AND SpecificValue = '*');
GO

INSERT INTO dbo.Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificValue, SpecificConditions, SpecificReturnValue)
SELECT 'FrmStageout', 'AoiTraceabilityGate', '*', 'none', '2026-10-01'    -- << go-live date
WHERE NOT EXISTS (SELECT 1 FROM dbo.Tbl_ProgramSpecifics
                  WHERE ProgramName = 'FrmStageout' AND MethodName = 'AoiTraceabilityGate'
                    AND SpecificValue = '*');
GO

/* Rollback (either independently):
   DELETE FROM dbo.Tbl_ProgramSpecifics
   WHERE ProgramName = 'FrmStageout' AND MethodName = 'PpLinkBalanceGate'   AND SpecificValue = '*';
   DELETE FROM dbo.Tbl_ProgramSpecifics
   WHERE ProgramName = 'FrmStageout' AND MethodName = 'AoiTraceabilityGate' AND SpecificValue = '*';
*/
