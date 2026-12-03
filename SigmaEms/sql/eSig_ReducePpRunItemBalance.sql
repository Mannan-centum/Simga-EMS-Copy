/* =====================================================================================
   Reduce-only reel balance adjustment (SMT Traceability - Serial Number Link form)

   Parts lost on the line (droppings, pick-up rejects, feeder splice loss) are never
   charged by linking, so the recorded balance stays higher than what is on the reel.
   The operator can REDUCE a live reel's BalanceQty from FrmPpRunSerialNbLinkNew -
   never increase it (an increase could let a board be linked to a reel that is
   physically empty, which is exactly what the balance controls exist to stop).

   Rules enforced HERE, not just in the form:
     - quantity > 0, reason mandatory
     - only a live feeder row (ReelChanged = 0, PcbBatchID IS NULL)
     - never below 0 (a negative reel holds its boards at AOI)
   Every reduction is journalled in PP_RunItemBalanceReduction in the same transaction.
   Reducing below QtyPerBoard is allowed: the reel then shows "CHANGE REEL NOW", and a
   verified Advance reel swaps in via trg_AfterUpdate_PP_RunItems, as on a normal drain.

   Run once on CTMDB before releasing the build that uses it.
   ===================================================================================== */
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.PP_RunItemBalanceReduction') IS NULL
BEGIN
    CREATE TABLE dbo.PP_RunItemBalanceReduction (
        ReductionID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PP_RunItemBalanceReduction PRIMARY KEY,
        RunItemID      INT            NOT NULL,
        RunID          INT            NOT NULL,
        OldBalanceQty  INT            NOT NULL,
        ReducedQty     INT            NOT NULL,
        NewBalanceQty  INT            NOT NULL,
        Reason         NVARCHAR(500)  NOT NULL,
        ReducedBy      NVARCHAR(50)   NOT NULL,
        ReducedAt      DATETIME       NOT NULL CONSTRAINT DF_PP_RunItemBalanceReduction_ReducedAt DEFAULT (GETDATE())
    );
END
GO

CREATE OR ALTER PROCEDURE dbo.eSig_ReducePpRunItemBalance
    @RunItemID  INT,
    @ReduceQty  INT,
    @Reason     NVARCHAR(500),
    @ReducedBy  NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @ReduceQty IS NULL OR @ReduceQty <= 0
        THROW 50010, 'Quantity to reduce must be more than 0.', 1;
    IF LEN(LTRIM(RTRIM(ISNULL(@Reason, N'')))) = 0
        THROW 50011, 'Enter the reason for reducing the balance.', 1;

    DECLARE @o TABLE (RunID INT, OldQty INT, NewQty INT);

    BEGIN TRAN;

    -- Atomic: the balance check and the reduction are one statement, so a board linked at
    -- the same moment cannot push the reel below 0. OUTPUT needs INTO: the table has triggers.
    UPDATE dbo.PP_RunItems
    SET BalanceQty = BalanceQty - @ReduceQty
    OUTPUT inserted.RunID, deleted.BalanceQty, inserted.BalanceQty INTO @o (RunID, OldQty, NewQty)
    WHERE RunItemID = @RunItemID
      AND ReelChanged = 0
      AND PcbBatchID IS NULL
      AND BalanceQty >= @ReduceQty;

    IF NOT EXISTS (SELECT 1 FROM @o)
    BEGIN
        ROLLBACK;
        THROW 50012, 'Balance not reduced: the reel is no longer live (changed), or the quantity is more than its balance.', 1;
    END

    INSERT INTO dbo.PP_RunItemBalanceReduction (RunItemID, RunID, OldBalanceQty, ReducedQty, NewBalanceQty, Reason, ReducedBy, ReducedAt)
    SELECT @RunItemID, RunID, OldQty, @ReduceQty, NewQty, LTRIM(RTRIM(@Reason)), @ReducedBy, GETDATE()
    FROM @o;

    COMMIT;

    SELECT OldQty AS OldBalanceQty, NewQty AS NewBalanceQty FROM @o;
END
GO
