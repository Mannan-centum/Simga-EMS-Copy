/*
    Trg_UpdateBalanceQuantity - exclude PCB batch rows from the blanket balance decrement.

    THE PROBLEM
    -----------
    The trigger decrements EVERY live run item of the run on every board linked:

        update PP_RunItems set BalanceQty = BalanceQty - QtyPerBoard
        where RunID = (...) and ReelChanged = 0

    That is exactly right for feeders - every board consumes every feeder - and exactly wrong for
    the PCB, because each board consumes ONE batch, not all of them. A work order of 200 boards
    built from four batches of 50 would leave every PCB row at 50 - 200 = -150.

    Consequences of leaving it alone:
      - BalanceQty on PCB rows becomes meaningless (deeply negative).
      - The ExceedComponents query (BalanceQty/LoadedQty <= 0.10) then matches every PCB row
        permanently, so all four sit in the low-stock grid for the rest of the run.

    PCB batch consumption is already counted correctly, and per batch, by
    COUNT(*) FROM Tbl_PcbBakingSerial WHERE BatchID = ... - which is what enforces the qty ceiling
    at PCB BAKING IN. The trigger has no way to know which batch a board came from, so it should
    not try: PcbBatchID IS NULL takes PCB rows out of the decrement and leaves BalanceQty on them
    as a static record of the batch size.

    Behaviour for every other product and every normal feeder row is UNCHANGED - PcbBatchID is
    NULL on all of them, including the legacy appendPpOtherComp(.., "PCB", ..) pseudo-row.

    Requires PP_RunItems.PcbBatchID (Tbl_PcbBakingBatch.sql). Run ONCE.
*/

IF OBJECT_ID('dbo.Trg_UpdateBalanceQuantity', 'TR') IS NULL
BEGIN
    RAISERROR('Trg_UpdateBalanceQuantity not found - check the database before running this.', 16, 1);
END
GO

ALTER TRIGGER [dbo].[Trg_UpdateBalanceQuantity]
   ON  [dbo].[PP_TraceabilityLinkNewSerialNbs]
   AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TraceabilityNumber INT;

    SELECT @TraceabilityNumber = (SELECT [TraceabilityNumber]
                                  FROM [dbo].[PP_TraceabilityLinkNewSerialNbs]
                                  WHERE [TraceID] = (SELECT [TraceID] FROM inserted));

    UPDATE PP_RunItems
    SET BalanceQty = BalanceQty - QtyPerBoard
    WHERE RunID = (SELECT [RunID] FROM [dbo].[PP_Run]
                   WHERE [TraceabilityNumber] = @TraceabilityNumber)
      AND ReelChanged = 0
      AND PcbBatchID IS NULL;      -- << the only change: PCB batch rows are not feeders
END
GO

/*
    NOTE, not fixed here because it is pre-existing and out of scope for this change:
    the @TraceabilityNumber lookup uses (SELECT [TraceID] FROM inserted), which assumes a
    SINGLE-ROW insert. A multi-row insert into PP_TraceabilityLinkNewSerialNbs would raise
    "Subquery returned more than 1 value" and roll the whole statement back. Every current
    caller inserts one row at a time, so it does not bite today - but anything that ever
    batch-inserts links will hit it.
*/
