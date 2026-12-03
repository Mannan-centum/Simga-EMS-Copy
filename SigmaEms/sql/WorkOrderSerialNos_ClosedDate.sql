-- ClosedDate column for WorkOrderSerialNos, backing the Kitting Status Tracker's FG Moved Date.
-- Run once against the SigmaEms database (CTMDB\SigmaEms), BEFORE the backfill script and the
-- eSig_UpdateWipStageForASlNb_ClosedDate.sql proc change.
--
-- WHY: FG Moved Date needs to know WHEN a serial's WipStage became 'Closed'. That timestamp does
-- not exist anywhere cheap today - the only source is the latest OutDateTime for that serial in
-- WorkOrderOpSerialNbs, which is the plant-wide stage-out history log (82M+ rows, indexed only by
-- SerialNumber, not by work order/operation). Computing it live for every grid load was timing out.
-- Stamping ClosedDate once, at the moment a serial actually closes, makes the tracker's read O(1)
-- per serial instead of a scan against the history table.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'WorkOrderSerialNos' AND COLUMN_NAME = 'ClosedDate')
BEGIN
    ALTER TABLE dbo.WorkOrderSerialNos ADD ClosedDate DATETIME NULL;
END
GO
