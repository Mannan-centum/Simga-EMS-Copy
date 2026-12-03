-- Kit Revised Date column for the Kitting Status Tracker (FormKittingStatus).
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- KitRevisedDate is entered directly in the WOAdgv grid, right next to Customer Delivery Date.
-- Edit access is the same Sig_KittingTrackerCustomerDelivery role that gates Customer Delivery
-- Date (mirrors Sig_KittingTrackerPlan / Sig_KittingTrackerActual) - no separate role needed.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'WorkOrderKittingStatus' AND COLUMN_NAME = 'KitRevisedDate')
BEGIN
    ALTER TABLE dbo.WorkOrderKittingStatus ADD KitRevisedDate DATETIME NULL;
END
GO
