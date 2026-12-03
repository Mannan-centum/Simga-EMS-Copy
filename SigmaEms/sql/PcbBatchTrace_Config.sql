/*
    Configuration rows that switch PCB batch traceability ON. Data only - no schema.
    Run AFTER the table and procedure scripts, and after the client is published.

    Scope: RAFAEL ONLY - product codes beginning 'R01'.

    ===========================================================================================
    THE GATES ARE PREFIX ROWS, NOT PER-PRODUCT LISTS. THIS IS DELIBERATE.

    An earlier version of this script derived one row per product code from the routings. That
    is a snapshot of the products that existed on the day it was run: a Rafael product released
    next month would have no row, capture would never run for it, and its boards would silently
    carry NO PCB traceability at all - the exact failure the customer raised, reintroduced
    quietly, on the products nobody is watching yet. "Remember to re-run the inserts" is not a
    control.

    The scope is "all Rafael products", which IS a prefix. One 'R01' row per gate covers every
    Rafael product, past and future.

    Matching is CHARINDEX(SpecificValue, @ProductCode) = 1 - the STORED value must appear at the
    START of the product code - resolved by SigmaDataHandler.TryGetPcbGate. Note this is the
    opposite direction to the ordinary getProgramSpecifics helper, which looks for the passed
    value INSIDE the stored one and so cannot express a prefix.

    LONGEST MATCH WINS. To carve out a single product, or give one a different effective date,
    add a row whose SpecificValue is its full product code - it overrides the 'R01' row without
    any code change. See the worked example at the bottom.
    ===========================================================================================
*/

/* ------------------------------------------------------------------------------------------
   1a. CAPTURE - 'PcbBatchTrace'.
       Makes the batch data-matrix scan mandatory at 'PCB BAKING IN' and fills the process
       parameters from it, with BatchQty capping how many boards may be recorded per batch.

       No effective date: capture only ADDS a record, it never rejects a board, so there is
       nothing in flight for it to break.
   ------------------------------------------------------------------------------------------ */

INSERT INTO dbo.Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificValue, SpecificConditions)
SELECT 'FrmStageout', 'PcbBatchTrace', 'R01', 'none'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Tbl_ProgramSpecifics
                  WHERE ProgramName = 'FrmStageout' AND MethodName = 'PcbBatchTrace'
                    AND SpecificValue = 'R01');
GO

/* ------------------------------------------------------------------------------------------
   1b. LINKING - 'PcbBatchLink'.
       Removes the PCB pseudo-feeder row from new runs and makes PP linking hard-reject a board
       with no bake-in record.

       SpecificReturnValue = EFFECTIVE DATE, compared against WorkOrder.WorkOrderDate. A work
       order released earlier keeps the OLD behaviour end to end (pseudo-feeder row at run
       creation AND blanket linking), so nothing in flight changes shape halfway through.

       Run this only once capture has been running long enough that bake-in records exist.
   ------------------------------------------------------------------------------------------ */

INSERT INTO dbo.Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificValue, SpecificConditions, SpecificReturnValue)
SELECT 'FrmStageout', 'PcbBatchLink', 'R01', 'none', '2026-08-12'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Tbl_ProgramSpecifics
                  WHERE ProgramName = 'FrmStageout' AND MethodName = 'PcbBatchLink'
                    AND SpecificValue = 'R01');
GO

/* ------------------------------------------------------------------------------------------
   1c. AOI TRACEABILITY GATE - 'AoiTraceabilityGate'.
       Blocks AOI auto stage-out for a board with no PP traceability header row, and - for
       products also on PcbBatchLink - no PCB batch record. Effective-dated the same way.
       Self-clearing: re-checked each 10s tick, so the board proceeds once the records exist.

       Enable last, once linking is running cleanly.
   ------------------------------------------------------------------------------------------ */

INSERT INTO dbo.Tbl_ProgramSpecifics (ProgramName, MethodName, SpecificValue, SpecificConditions, SpecificReturnValue)
SELECT 'FrmStageout', 'AoiTraceabilityGate', 'R01', 'none', '2026-08-12'
WHERE NOT EXISTS (SELECT 1 FROM dbo.Tbl_ProgramSpecifics
                  WHERE ProgramName = 'FrmStageout' AND MethodName = 'AoiTraceabilityGate'
                    AND SpecificValue = 'R01');
GO

/* ------------------------------------------------------------------------------------------
   2. Process parameters for 'PCB BAKING IN'.

      FOUR ALREADY EXIST and are reused rather than duplicated - PCB Supplier, PCB Lot code,
      PCB GRN Number, PCB Part Number (OpParameterIDs 88, 89, 91, 409). Three of them stop being
      hand-typed and are filled from the scan; 'PCB Supplier' stays manual because the supplier
      NAME is not carried in the data matrix.

      NOTE ON 'PCB Lot code': in practice this field has always held the DATE CODE (observed
      values like '072026'), not a lot number - so it keeps that meaning and is filled from
      data-matrix field 4. The genuine Baan lot gets its own new parameter rather than being
      conflated into it.

      ParametersMaster is keyed by OperationName only, NOT by product, so the three new rows
      appear for every product routed through 'PCB BAKING IN'. For non-Rafael products they are
      simply left blank - only PcbBatchTrace products have them filled programmatically.

      FrmStageOut.FillPcbBatchParameters matches these names case-insensitively and EXACTLY.
      Renaming one here silently stops that field being captured - change both together.

      !! ONLY ADD A PARAMETER THAT IS ALWAYS POPULATED !!
      FrmStageOut.vb:5604 refuses the stage-out with "Update process parameter values" if ANY row
      in the grid is empty. A parameter that is legitimately blank on some labels therefore blocks
      every board on those labels, with nothing the operator can do about it.

      That is why 'PCB Supplier Lot' (data matrix field 1) is NOT added: real PCB labels leave it
      empty ('...B_B!!R25006854...'). It is still captured in Tbl_PcbBakingBatch.SupplierLot and
      is recoverable for any board through 'PCB Batch No.' - which is the whole point of carrying
      that join key. The same logic applies to anything else added later: if it can be blank, keep
      it in the batch table only.

      The two below are safe because both are guaranteed non-empty - BatchID is an identity, and
      the Baan lot is rejected at scan time by ResolvePcbBakingBatch's mandatory-field check.
   ------------------------------------------------------------------------------------------ */

INSERT INTO dbo.ParametersMaster (OperationName, ParameterName)
SELECT 'PCB BAKING IN', v.ParameterName
FROM (VALUES
        ('PCB Batch No.'),      -- Tbl_PcbBakingBatch.BatchID - the join key back to the batch
        ('PCB Baan Lot')        -- data matrix field 2 - the real LN lot, mandatory at scan time
     ) AS v(ParameterName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ParametersMaster p
                  WHERE p.OperationName = 'PCB BAKING IN'
                    AND p.ParameterName = v.ParameterName);
GO

-- Removes 'PCB Supplier Lot' if an earlier run of this script created it. Safe if absent.
DELETE FROM dbo.ParametersMaster
WHERE OperationName = 'PCB BAKING IN' AND ParameterName = 'PCB Supplier Lot';
GO

/* ------------------------------------------------------------------------------------------
   WORKED EXAMPLES - not run by default.

   Carve one product out of the link gate (longest match wins; a far-future date means the
   effective-date test never passes, so the product keeps the old behaviour indefinitely):

     INSERT INTO dbo.Tbl_ProgramSpecifics
        (ProgramName, MethodName, SpecificValue, SpecificConditions, SpecificReturnValue)
     VALUES ('FrmStageout', 'PcbBatchLink', 'R01H32311B', 'none', '2099-01-01');

   Extend capture to another customer - one row, and every product of that family is covered:

     INSERT INTO dbo.Tbl_ProgramSpecifics
        (ProgramName, MethodName, SpecificValue, SpecificConditions)
     VALUES ('FrmStageout', 'PcbBatchTrace', 'T02', 'none');

   >> Before widening beyond R01, check the target products actually route through
      'PCB BAKING IN'. The plain 'PCB BAKING' stage is still live for non-Rafael products and
      is NOT matched by the capture code.
   ------------------------------------------------------------------------------------------ */
