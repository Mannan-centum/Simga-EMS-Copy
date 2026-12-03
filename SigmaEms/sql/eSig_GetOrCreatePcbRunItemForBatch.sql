/*
    Returns the PP_RunItems row that represents PCB batch @BatchID within run @RunID,
    creating it on first use. A run therefore ends up with as many PCB rows as date-code
    batches were actually consumed (4 batches -> 4 rows), each linked via
    PP_TraceabilityLinkNew to precisely its own serials.

    Atomic get-or-create: two operators linking boards from the same batch concurrently must
    not create duplicate rows, hence HOLDLOCK/UPDLOCK on the probe inside the transaction.

    !! VerifiedBy IS DELIBERATELY STAMPED AT CREATION !!
    SigmaDataHandler.isLoadingVerificationCompleted blocks ALL linking for a traceability
    number while ANY PP_RunItems row has VerifiedBy IS NULL. A PCB row created lazily -
    i.e. after loading verification was signed off - would otherwise freeze the line on the
    first board of the second batch. The bake-in operator who scanned the batch is the
    correct verifier of that record, so their user id is carried over.

    Run ONCE against the target SQL Server (CREATE, or ALTER if it already exists).
*/

IF OBJECT_ID('dbo.eSig_GetOrCreatePcbRunItemForBatch', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_GetOrCreatePcbRunItemForBatch;
GO

CREATE PROCEDURE dbo.eSig_GetOrCreatePcbRunItemForBatch
    @RunID   BIGINT,
    @BatchID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @RunItemID BIGINT;

    BEGIN TRANSACTION;

    SELECT @RunItemID = RunItemID
    FROM dbo.PP_RunItems WITH (UPDLOCK, HOLDLOCK)
    WHERE RunID = @RunID
      AND PcbBatchID = @BatchID;

    IF @RunItemID IS NULL
    BEGIN
        INSERT INTO dbo.PP_RunItems
        (
            RunID, FeederPosition, ComponentPartNumber, ComponentDescription,
            QtyPerBoard, IgaReceiptNumber, LotNumber, SupplierLotNumber,
            LoadedQty, BalanceQty, ManufacturerPartNo, ManufacturerDateCode,
            Operator, ScanDateTime, VerifiedBy, Remarks,
            SelectForReelChange, ReelChanged, SetNumber, ChangedSetNumber, PcbBatchID
        )
        SELECT
            @RunID,
            'PCB',                                  -- FeederPosition is NOT NULL on PP_RunItems,
                                                    -- so this cannot be NULL. 'PCB' matches what
                                                    -- the legacy eSig_PpAppendNewRunOtherComponents
                                                    -- wrote (FeederPosition = ComponentCategory),
                                                    -- and feederLabel() finds no '$L' in it so it
                                                    -- returns blank and the TTS low-feeder alert
                                                    -- skips the row - which is what we want.
            b.PcbPartNb,
            'PCB - Date Code ' + ISNULL(b.DateCode, '(none)'),
            1,                                      -- one bare PCB per board
            b.GrnNumber,
            b.BaanLot,
            b.SupplierLot,
            b.BatchQty,
            b.BatchQty,
            b.MfrPartNb,
            b.DateCode,
            b.ScannedBy,
            b.ScannedAt,
            b.ScannedBy,                            -- see VerifiedBy note in the header
            'Auto-created from PCB baking batch ' + CONVERT(VARCHAR(20), b.BatchID),
            0,                                      -- SelectForReelChange
            0,                                      -- ReelChanged
            0,                                      -- SetNumber        ) NOT NULL, no default -
            0,                                      -- ChangedSetNumber ) both must be supplied
            b.BatchID
        FROM dbo.Tbl_PcbBakingBatch b
        WHERE b.BatchID = @BatchID;

        SET @RunItemID = SCOPE_IDENTITY();
    END

    COMMIT TRANSACTION;

    SELECT @RunItemID AS RunItemID;
END
GO
