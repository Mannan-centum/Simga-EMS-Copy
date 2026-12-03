-- One-time DDL for the EDC/MLC tracker masterlist feature.
-- Run once against the LN/ERP database (cendbs\lndb, database cen_mis) — NOT the SigmaEms DB.
--
-- Holds the current Excel-loaded (PartNumber, Description, PlanQty) masterlist for
-- FormEDCandMLC. Every "Load" click replaces the full contents of this table with the
-- newly loaded sheet (see FormEDCandMLC.ReplaceEDCandMLCMasterlist) — there is no history,
-- only the latest load.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'EDCandMLCPartMasterList')
BEGIN
    CREATE TABLE dbo.EDCandMLCPartMasterList
    (
        Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PartNumber   NVARCHAR(100) NOT NULL,
        Description  NVARCHAR(500) NULL,
        PlanQty      DECIMAL(18,2) NULL,
        LoadedAt     DATETIME      NOT NULL DEFAULT (GETDATE()),
        LoadedBy     NVARCHAR(50)  NULL
    );
END
GO
