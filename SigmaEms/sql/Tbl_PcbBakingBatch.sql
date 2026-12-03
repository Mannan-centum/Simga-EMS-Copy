/*
    PCB batch traceability - per-serial bare-PCB identity captured at 'PCB BAKING IN'.

    Physical process this models:
        A work order of (say) 200 boards receives its bare PCBs as several batches, each
        batch a different manufacturer date code (e.g. 4 x 50). Baking is done batch-wise.
        AFTER baking the boards are shuffled, so scan order at SMT linking tells you
        NOTHING about which PCB batch a board came from.

    Therefore the PCB<->serial association MUST be captured at bake-in, while the batch is
    still physically segregated, and replayed later at PP linking. Previously the PCB was
    modelled as a single pseudo-feeder row in PP_RunItems (see appendPpOtherComp(.., "PCB", ..))
    which the blanket fan-out in getRunitemsandlinkSerialNo linked to EVERY serial of the run
    - collapsing all 4 date codes into whichever one happened to be recorded. That is the
    wrong data the customer (Rafael) reported.

    ---------------------------------------------------------------------------------------
    NO INDEXES ARE CREATED HERE, BY DESIGN.
    Only the primary keys and foreign key are declared, because they are correctness
    constraints, not tuning:
      - Tbl_PcbBakingSerial.SerialNumber as PK is what enforces "one bare PCB per board" and
        makes the re-record after a PCB replacement a supersede rather than a second row.
      - Tbl_PcbBakingBatch.BatchID as PK is the identity the whole feature keys off.
    The supporting/performance indexes are collected separately in
    PcbBatchTrace_Indexes.sql - run that when you choose. Read the note at the top of it
    before enabling the AOI gate.
    ---------------------------------------------------------------------------------------

    Run ONCE against the target SQL Server. Prod DDL is not applied from code.
*/

IF OBJECT_ID('dbo.Tbl_PcbBakingBatch', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_PcbBakingBatch
    (
        BatchID         INT IDENTITY(1,1) NOT NULL,
        WorkOrderNumber VARCHAR(50)   NOT NULL,
        PcbPartNb       VARCHAR(100)  NOT NULL,   -- datamatrix field 0
        SupplierLot     VARCHAR(100)  NULL,       -- datamatrix field 1
        BaanLot         VARCHAR(100)  NULL,       -- datamatrix field 2
        GrnNumber       VARCHAR(100)  NULL,       -- datamatrix field 3
        DateCode        VARCHAR(50)   NULL,       -- datamatrix field 4
        MfrPartNb       VARCHAR(100)  NULL,       -- datamatrix field 5
        BatchQty        INT           NOT NULL,   -- datamatrix field 6 - the qty control ceiling
        ScannedBy       VARCHAR(50)   NOT NULL,
        ScannedAt       DATETIME      NOT NULL CONSTRAINT DF_PcbBakingBatch_ScannedAt DEFAULT (GETDATE()),
        ClosedAt        DATETIME      NULL,       -- set when the batch is short-closed / exhausted
        CONSTRAINT PK_Tbl_PcbBakingBatch PRIMARY KEY CLUSTERED (BatchID)
    );
END
GO

/*
    One row per board. SerialNumber is the PK, not just unique: a board has exactly one
    bare PCB. Re-recording after a PCB replacement is a DELETE + INSERT (the stage-in
    record is cleared and re-recorded), so the latest record always wins.
*/
IF OBJECT_ID('dbo.Tbl_PcbBakingSerial', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_PcbBakingSerial
    (
        SerialNumber          VARCHAR(100) NOT NULL,
        BatchID               INT          NOT NULL,
        WorkOrderOpSerialNbID BIGINT       NULL,   -- the PCB BAKING IN stage-out booking
        RecordedBy            VARCHAR(50)  NOT NULL,
        BakedAt               DATETIME     NOT NULL CONSTRAINT DF_PcbBakingSerial_BakedAt DEFAULT (GETDATE()),
        CONSTRAINT PK_Tbl_PcbBakingSerial PRIMARY KEY CLUSTERED (SerialNumber),
        CONSTRAINT FK_Tbl_PcbBakingSerial_Batch FOREIGN KEY (BatchID)
            REFERENCES dbo.Tbl_PcbBakingBatch (BatchID)
    );
END
GO

/*
    Marks a PP_RunItems row as a lazily-created PCB batch row rather than a real feeder/reel.
    NULL for every existing row: normal reels AND the legacy appendPpOtherComp(.., "PCB", ..)
    pseudo-row, so non-gated products keep behaving exactly as before.

    ADD COLUMN on an existing table is a metadata-only operation for a NULLable column with no
    default, so this does not rewrite PP_RunItems.
*/
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.PP_RunItems') AND name = 'PcbBatchID')
BEGIN
    ALTER TABLE dbo.PP_RunItems ADD PcbBatchID INT NULL;
END
GO
