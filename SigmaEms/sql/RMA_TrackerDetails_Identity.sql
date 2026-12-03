-- One-time DDL for the RMA Tracker feature (FrmRmaTracker).
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- RMA_TrackerDetails already exists, but RMAID is a plain INT primary key with no
-- IDENTITY property, so every insert would have to generate the key itself. SQL Server
-- cannot add IDENTITY to an existing column in place, so the table is rebuilt here.
--
-- SAFETY: the rebuild only runs when the table is empty (it held 0 rows when this was
-- written). If rows exist the script raises an error and changes nothing, so it can never
-- silently discard data. Re-running after a successful run is a no-op.
--
-- The column list below reproduces the table exactly as it exists today; RMAID gains
-- IDENTITY(1,1) and nothing else changes. The table has no defaults, check constraints,
-- foreign keys, or dependent views/procs, so PK_RMA_TrackerDetails is all that needs
-- recreating.

IF EXISTS (SELECT 1 FROM sys.columns
           WHERE object_id = OBJECT_ID('dbo.RMA_TrackerDetails')
             AND name = 'RMAID'
             AND is_identity = 1)
BEGIN
    PRINT 'RMAID is already IDENTITY - nothing to do.';
END
ELSE IF EXISTS (SELECT 1 FROM dbo.RMA_TrackerDetails)
BEGIN
    RAISERROR('RMA_TrackerDetails is not empty - migrate the existing rows before rebuilding. No changes made.', 16, 1);
END
ELSE
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    DROP TABLE dbo.RMA_TrackerDetails;

    CREATE TABLE dbo.RMA_TrackerDetails
    (
        RMAID                INT           IDENTITY(1,1) NOT NULL,
        RecivedateCategory   NVARCHAR(100) NULL,
        Project              NVARCHAR(100) NULL,
        RecivedQTY           NVARCHAR(100) NULL,
        BatchID              NVARCHAR(100) NULL,
        ERONo                NVARCHAR(100) NULL,
        BOE                  NVARCHAR(100) NULL,
        Recivedate           DATETIME      NULL,
        Demandloading        NVARCHAR(100) NULL,
        Routingcompletion    NVARCHAR(100) NULL,
        Productcode          NVARCHAR(100) NULL,
        Projectdiscription   NVARCHAR(100) NULL,
        Receivedserialnumber NVARCHAR(100) NULL,
        Closeddate           DATETIME      NULL,
        Inwarddate           DATETIME      NULL,
        CONSTRAINT PK_RMA_TrackerDetails PRIMARY KEY CLUSTERED (RMAID)
    );

    COMMIT TRANSACTION;
    PRINT 'RMA_TrackerDetails rebuilt with RMAID IDENTITY(1,1).';
END
GO
