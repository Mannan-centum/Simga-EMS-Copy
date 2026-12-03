-- Customer Delivery Date column for the Kitting Status Tracker (FormKittingStatus).
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- CustomerDeliveryDate is entered directly in the WOAdgv grid. Edit access is role-based via
-- Sig_KittingTrackerCustomerDelivery (mirrors Sig_KittingTrackerPlan / Sig_KittingTrackerActual),
-- checked directly against currentUserDbRoles in FormKittingStatus - no MasterList lookup.
--
-- Note: an earlier revision of this script also added MasterList.CustomerDeliveryDateAccess for a
-- per-user access-flag approach that has since been replaced by the Sig_ role above. That column
-- (if already applied) is no longer read by the app and can be dropped by a DBA at their discretion;
-- this script no longer creates it.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'WorkOrderKittingStatus' AND COLUMN_NAME = 'CustomerDeliveryDate')
BEGIN
    ALTER TABLE dbo.WorkOrderKittingStatus ADD CustomerDeliveryDate DATETIME NULL;
END
GO
