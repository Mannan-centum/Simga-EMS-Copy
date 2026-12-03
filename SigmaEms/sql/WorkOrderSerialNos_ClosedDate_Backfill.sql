-- One-time backfill of WorkOrderSerialNos.ClosedDate for serials that were already 'Closed'
-- before eSig_UpdateWipStageForASlNb started stamping it going forward.
--
-- Run once, AFTER WorkOrderSerialNos_ClosedDate.sql and eSig_UpdateWipStageForASlNb_ClosedDate.sql,
-- during a low-traffic window: as of writing there are ~4.4 million already-closed serials, and
-- WorkOrderOpSerialNbs (the source of the closing timestamp) has 80M+ rows. This script pays that
-- cost exactly once, in bulk, so the tracker never has to touch WorkOrderOpSerialNbs live again.
--
-- Design: a per-serial correlated lookup against WorkOrderOpSerialNbs (indexed only on
-- SerialNumber) means 4.4M random index-seek+bookmark-lookups, which is what made the live query
-- time out. Instead, this does ONE sequential scan of the whole history table, aggregated by
-- SerialNumber into a temp table, then applies that in batches - a single scan beats millions of
-- random seeks by a wide margin.
--
-- Idempotent/resumable: the batch loop only touches rows where ClosedDate IS NULL, so if this is
-- stopped partway through the UPDATE loop it can simply be re-run (the aggregation step itself is
-- one query - either it completes or it doesn't; re-run from the top if interrupted).
--
-- BUG FIX (found after a live run spun for 2+ hours before its connection was force-closed): a
-- serial can have a WorkOrderOpSerialNbs row whose OutDateTime is NULL, making MAX(OutDateTime)
-- NULL for that serial. Without the "sm.ClosedDateTime IS NOT NULL" filter below, the UPDATE kept
-- re-selecting those rows every iteration (WHERE ClosedDate IS NULL matches again immediately,
-- since NULL was just written back), so @@ROWCOUNT never reached 0 and the loop never exited.
-- Excluding NULL ClosedDateTime up front means such rows are correctly left NULL (there is no
-- derivable closing timestamp for them) and don't stop the loop from terminating.

SET NOCOUNT ON;

SELECT SerialNumber, MAX(OutDateTime) AS ClosedDateTime
INTO #SerialMaxOut
FROM WorkOrderOpSerialNbs
GROUP BY SerialNumber
HAVING MAX(OutDateTime) IS NOT NULL;

CREATE UNIQUE CLUSTERED INDEX IX_temp_SerialMaxOut ON #SerialMaxOut(SerialNumber);

DECLARE @BatchSize INT = 50000;
DECLARE @RowsAffected INT = 1;

WHILE @RowsAffected > 0
BEGIN
    UPDATE TOP (@BatchSize) ws
    SET ws.ClosedDate = sm.ClosedDateTime
    FROM WorkOrderSerialNos ws
    INNER JOIN #SerialMaxOut sm ON sm.SerialNumber = ws.SerialNumber
    WHERE ws.WipStage = 'Closed' AND ws.ClosedDate IS NULL;

    SET @RowsAffected = @@ROWCOUNT;
    PRINT CONVERT(VARCHAR, GETDATE(), 120) + ' - Backfilled ' + CAST(@RowsAffected AS VARCHAR) + ' rows';
END

DROP TABLE #SerialMaxOut;
GO
