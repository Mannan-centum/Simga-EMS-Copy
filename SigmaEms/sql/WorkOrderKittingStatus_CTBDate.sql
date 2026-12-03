-- CTB Date column for the Kitting Status Tracker (FormKittingStatus).
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- CTBDate is entered directly in the WOAdgv grid, alongside Customer Delivery Date / Kit Revised
-- Date. Edit access is a dedicated role, Sig_KittingTrackerCTB (mirrors Sig_KittingTrackerPlan /
-- Sig_KittingTrackerActual / Sig_KittingTrackerCustomerDelivery) - see KittingTrackerCTB_Role.sql
-- to grant it.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'WorkOrderKittingStatus' AND COLUMN_NAME = 'CTBDate')
BEGIN
    ALTER TABLE dbo.WorkOrderKittingStatus ADD CTBDate DATETIME NULL;
END
GO
