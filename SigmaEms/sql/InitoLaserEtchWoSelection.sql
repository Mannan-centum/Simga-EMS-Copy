-- One-time DDL for the Inito laser-etch WO gating feature.
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- Holds the SINGLE work order currently enabled for laser etching across the whole system
-- (exactly one row at a time). FrmInitoLaserEtchPlanning clears and re-inserts the row;
-- InitoLaserEtching loads serials only from that work order (getSerialnumbersForActiveInitoLaser).
-- ProductCode is the PK only to keep the table well-formed; functionally there is one global row.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'InitoLaserEtchWoSelection')
BEGIN
    CREATE TABLE dbo.InitoLaserEtchWoSelection
    (
        ProductCode      NVARCHAR(50)  NOT NULL PRIMARY KEY,  -- one active WO per product
        WorkOrderNumber  NVARCHAR(50)  NOT NULL,
        SelectedBy       NVARCHAR(50)  NULL,
        SelectedAt       DATETIME      NULL
    );
END
GO

-- Grant the laser-etch planning role to the relevant Quality / Line-lead users.
-- (The form is also visible to Sig_Admin during rollout.) Example:
-- UPDATE Login SET AccessibleRoles = AccessibleRoles + ',Sig_LaserEtchPlanner'
--   WHERE UserName = 'SOMEUSER' AND AccessibleRoles NOT LIKE '%Sig_LaserEtchPlanner%';

