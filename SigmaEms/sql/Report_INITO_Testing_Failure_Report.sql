-- =============================================================================
-- Report_INITO_Testing_Failure_Report — every Inito TEST failure in a date range
-- (PCBA test, Pre-EOL, EOL, Flashing). Run once against CTMDB / SigmaEMS (CREATE OR ALTER).
-- Columns, names and order unchanged: DateTime, WorkOrderNumber, Operator, SerialNumber, Stage,
-- Status, RejectCount, UUID.
--
-- 🔴 WHAT WAS WRONG (2026-10-16):
--  1. THE UUID WAS PRE-EOL'S. It was WorkOrderOpSerialNbs.Remarks, which InitoTestLogCapture filled
--     from the unit's Pre-EOL log at every station after Pre-EOL (fixed in the app, 7.2.0.378+). So an
--     EOL or Flashing failure showed the Pre-EOL test's UUID. Each failure's UUID is now taken from
--     the station's own FAIL log — Tbl_InitoIWRTestLogs (+ _Archive before 2026-08-01) — matched by
--     unit, station and time, so failures recorded before the app fix are right too.
--  2. A FAILURE VANISHED ONCE IT WAS REWORKED. It kept only PassFail = 'F'. Sigma rewrites a failed
--     booking IN PLACE when the unit re-passes ('F' → 'P', OutDateTime moves to the re-pass), so a
--     failure dropped out of the report as soon as it was fixed — and a re-pass after the range
--     moved it out of the range. A failure is now RejectCount > 0 OR 'F', dated by
--     OriginalOutDateTime (when it failed, which never changes). Status still shows the booking's
--     CURRENT result, so 'P' = failed, since reworked and passed; 'F' = still failed.
--  3. `convert(Date, OutDateTime) between ...` could not use an index and scanned the 87M-row
--     table; it is now a plain range on OriginalOutDateTime (IX_WorkOrderOpSerialNbs_OriginalOutDateTime).
--
-- UUID matching. Each station's QR names the unit differently (see fn_InitoUnitStationLogs):
--   PCBA test  → assembly   (component_id = main board)
--   Pre-EOL    → preeol     (pcba = main board)
--   EOL        → eol        (component_id = device; device → main board via 'BASE -SENSOR TRACKER')
--   Flashing   → packaging  (device field   = device)
-- The failed-test log (status FAIL or ERROR — eol logs most failures as ERROR) closest in time to
-- the failure, within 15 minutes, is used. If none is found, the
-- remark is shown for PCBA and Pre-EOL (where it was always the station's own UUID) and the UUID is
-- left blank for EOL / Flashing rather than repeating Pre-EOL's.
-- =============================================================================
CREATE OR ALTER PROCEDURE [dbo].[Report_INITO_Testing_Failure_Report]
    @FromDate DATETIME,
    @ToDate   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    -- Whole days, as before (the old report compared on the date part).
    DECLARE @from DATETIME = CAST(CAST(@FromDate AS DATE) AS DATETIME);
    DECLARE @to   DATETIME = DATEADD(DAY, 1, CAST(CAST(@ToDate AS DATE) AS DATETIME));

    -- ── 1. The failures: first attempts in the range that failed ─────────────────────────────────
    SELECT c.WorkOrderOpSerialNbID,
           COALESCE(c.OriginalOutDateTime, c.OutDateTime) AS FailedAt,
           a.WorkOrderNumber, c.Operator, c.SerialNumber, b.Stage, c.PassFail, c.RejectCount, c.Remarks,
           CASE b.Stage
               WHEN 'PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN' THEN 'assembly'
               WHEN 'PRE EOL+QR SCANNING'                  THEN 'preeol'
               WHEN 'EOL + QR SCANNING'                    THEN 'eol'
               WHEN 'BATTERY PLACE & FIRM WARE FLASHING'   THEN 'packaging'
           END AS station
    INTO #Fail
    FROM WorkOrderOpSerialNbs c
    JOIN WorkOrderOperations b ON b.WorkOrderOperationID = c.WorkOrderOperationID
    JOIN WorkOrder a           ON a.WorkOrderID = b.WorkOrderID
    WHERE c.OriginalOutDateTime >= @from AND c.OriginalOutDateTime < @to
      AND (c.RejectCount > 0 OR c.PassFail = 'F')
      AND b.Stage IN ('PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN', 'PRE EOL+QR SCANNING',
                      'EOL + QR SCANNING', 'BATTERY PLACE & FIRM WARE FLASHING');

    -- Each failing board's device (NG) id — EOL and Flashing logs name the unit by it.
    SELECT DISTINCT f.SerialNumber AS MainBoard, sa.SubAssemblySerialNb AS Device
    INTO #Dev
    FROM (SELECT DISTINCT SerialNumber FROM #Fail WHERE station IN ('eol', 'packaging')) f
    JOIN WorkOrderOpSerialNbs o              ON o.SerialNumber = f.SerialNumber AND o.WorkOrderOperationID <> -1
    JOIN WorkOrderOpSerialNbSubAssemblies sa ON sa.WorkOrderOpSerialNbID = o.WorkOrderOpSerialNbID
                                            AND sa.SubAssemblyProductCode = 'BASE -SENSOR TRACKER';

    -- ── 2. Every FAIL log at these stations in the window (± 15 min), read once ──────────────────
    -- The live table seeks the window on its EventStamp index; the unindexed archive is only read
    -- when the range reaches back before the live table's first row.
    DECLARE @logFrom DATETIME = DATEADD(MINUTE, -15, @from), @logTo DATETIME = DATEADD(MINUTE, 15, @to);
    DECLARE @liveStart DATETIME = (SELECT MIN(EventStamp) FROM Tbl_InitoIWRTestLogs);

    ;WITH Raw AS (
        SELECT ID, EventStamp, QRData FROM Tbl_InitoIWRTestLogs
        WHERE EventStamp >= @logFrom AND EventStamp < @logTo
          AND (QRData LIKE '%,FAIL,%' OR QRData LIKE '%,ERROR,%' OR QRData LIKE '%,EROR,%')
        UNION ALL
        SELECT ID, EventStamp, QRData FROM Tbl_InitoIWRTestLogs_Archive
        WHERE @logFrom < @liveStart
          AND EventStamp >= @logFrom AND EventStamp < @logTo
          AND (QRData LIKE '%,FAIL,%' OR QRData LIKE '%,ERROR,%' OR QRData LIKE '%,EROR,%')
    ),
    Parsed AS (
        SELECT r.ID, r.EventStamp,
               x.v.value('(/v)[2]',  'varchar(50)') AS uuid,
               x.v.value('(/v)[3]',  'varchar(50)') AS station,
               x.v.value('(/v)[5]',  'varchar(20)') AS status,
               x.v.value('(/v)[6]',  'varchar(50)') AS component_id,
               x.v.value('(/v)[13]', 'varchar(50)') AS pcba,
               x.v.value('(/v)[20]', 'varchar(50)') AS device
        FROM Raw r
        CROSS APPLY (SELECT TRY_CAST('<v>' + REPLACE(REPLACE(REPLACE(REPLACE(
                         REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(r.QRData, CHAR(4), ''), CHAR(28), ''), CHAR(29), ''), CHAR(30), ''), CHAR(31), ''),
                         '&', '&amp;'), '<', '&lt;'), '>', '&gt;'), ',', '</v><v>') + '</v>' AS XML)) x(v)
    )
    SELECT p.EventStamp, p.uuid, p.station,
           CASE p.station
               WHEN 'assembly'  THEN p.component_id
               WHEN 'preeol'    THEN p.pcba
               WHEN 'eol'       THEN d1.MainBoard
               WHEN 'packaging' THEN d2.MainBoard
           END AS MainBoard
    INTO #Log
    FROM Parsed p
    LEFT JOIN #Dev d1 ON p.station = 'eol'       AND d1.Device = p.component_id
    LEFT JOIN #Dev d2 ON p.station = 'packaging' AND d2.Device = p.device
    WHERE p.station IN ('assembly', 'preeol', 'eol', 'packaging')
      AND p.status IN ('FAIL', 'ERROR', 'EROR');   -- a failed test logs FAIL or ERROR (eol: 1,448 ERROR)

    -- ── 3. One row per failure, with its own station's FAIL log UUID ─────────────────────────────
    SELECT f.FailedAt AS [DateTime], f.WorkOrderNumber, f.Operator, f.SerialNumber, f.Stage,
           f.PassFail AS Status, f.RejectCount,
           COALESCE(l.uuid, CASE WHEN f.station IN ('assembly', 'preeol') THEN f.Remarks END) AS UUID
    FROM #Fail f
    OUTER APPLY (
        SELECT TOP 1 x.uuid
        FROM #Log x
        WHERE x.MainBoard = f.SerialNumber AND x.station = f.station
          AND x.EventStamp >= DATEADD(MINUTE, -15, f.FailedAt) AND x.EventStamp < DATEADD(MINUTE, 15, f.FailedAt)
        ORDER BY ABS(DATEDIFF(SECOND, x.EventStamp, f.FailedAt))
    ) l
    ORDER BY f.FailedAt;
END
GO
