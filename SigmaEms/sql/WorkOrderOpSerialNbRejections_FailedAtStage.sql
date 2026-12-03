-- Rejection-flow retest failures: the stage where the board actually failed (e.g. '390-FUNCTIONAL TEST').
-- A failure found at a retest stage inside the rejection flow is recorded on the ORIGINAL booking
-- (the stage that first sent the board into rework) so ReInspection / Debug / Rework handle it like any
-- other failure; this column says where it was really found. NULL = failed at the booking's own stage
-- (every normal failure and all rows that exist today - no backfill).
-- Run once, out of band, on the target SQL Server. Safe to re-run.
IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.WorkOrderOpSerialNbRejections') AND name = 'FailedAtStage')
BEGIN
    ALTER TABLE dbo.WorkOrderOpSerialNbRejections
        ADD FailedAtStage NVARCHAR(200) NULL;
END
