-- =============================================================================
-- Report_InitoNG_Details_with_UUID — Report_InitoNG_Detailed_report plus the CAMERA's own latest
-- test (uuid / TestDate / status after Camera_Qr), keyed on the kit box's 'Sl. No. - KIT BOX'.
-- Run once against CTMDB / SigmaEMS, AFTER fn_InitoUnitStationLogs.sql (CREATE OR ALTER).
--
-- 🔴 WHY IT WAS REWRITTEN (2026-10-16). The old version did not run at all: to find the camera's
-- latest test it cast EVERY row of Tbl_InitoIWRTestLogs to XML, and one QR containing '<' or '&'
-- failed the whole query ("XML parsing: illegal name character"). It also had both faults fixed in
-- Report_InitoNG_Detailed_report — stage UUIDs read from WorkOrderOpSerialNbs.Remarks (Pre-EOL's
-- UUID repeated at every later stage) and seven stage joins that were cross joins. See that
-- script's header; this one is the same query with the camera columns and the kit-box key.
-- (Its stored text still said CREATE PROCEDURE [Report_InitoNG_Detailed-Report_with_UUID] — it
-- was renamed with sp_rename at some point; this script uses the name it is actually called by.)
--
-- Camera: the unit's camera serial is its 'CAMERA LABEL' marriage; the camera station's QR carries
-- it as component_id. Only that serial is looked up — newest first on the live table's
-- EventStamp index, stopping at the first hit; the archive is read only if the live table has none.
-- =============================================================================
CREATE OR ALTER PROCEDURE [dbo].[Report_InitoNG_Details_with_UUID]
    @IWRSerialNumber NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    -- ── 1. The unit: every marriage of its main board, and of its FG kit (unchanged pivot) ─────
    ;WITH Married AS (
        SELECT 1 AS Branch, a.SerialNumber AS MainSerialNumber, b.SubAssemblyProductCode, b.SubAssemblySerialNb
        FROM WorkOrderOpSerialNbs a
        JOIN WorkOrderOpSerialNbSubAssemblies b ON a.WorkOrderOpSerialNbID = b.WorkOrderOpSerialNbID
        WHERE a.WorkOrderOperationID <> -1
          AND a.SerialNumber IN (
                SELECT a2.SerialNumber
                FROM WorkOrderOpSerialNbs a2
                JOIN WorkOrderOpSerialNbSubAssemblies b2 ON a2.WorkOrderOpSerialNbID = b2.WorkOrderOpSerialNbID
                WHERE b2.SubAssemblySerialNb = @IWRSerialNumber
                  AND b2.SubAssemblyProductCode = 'Customer Serial No.'
                  AND a2.WorkOrderOperationID <> -1)
        UNION ALL
        SELECT 2, a.SerialNumber, b.SubAssemblyProductCode, b.SubAssemblySerialNb
        FROM WorkOrderOpSerialNbs a
        JOIN WorkOrderOpSerialNbSubAssemblies b ON a.WorkOrderOpSerialNbID = b.WorkOrderOpSerialNbID
        WHERE a.WorkOrderOperationID <> -1
          AND a.SerialNumber IN (
                SELECT a2.SerialNumber
                FROM WorkOrderOpSerialNbs a2
                JOIN WorkOrderOpSerialNbSubAssemblies b2 ON a2.WorkOrderOpSerialNbID = b2.WorkOrderOpSerialNbID
                WHERE b2.SubAssemblySerialNb = @IWRSerialNumber
                  AND b2.SubAssemblyProductCode = 'Sl. No. - KIT BOX'
                  AND a2.WorkOrderOperationID <> -1)
    )
    SELECT
        @IWRSerialNumber AS [Serial Number],
        MAX(CASE WHEN SubAssemblyProductCode = 'Sl. No. - KIT BOX'     THEN MainSerialNumber END)    AS Datamatrix,
        MAX(CASE WHEN SubAssemblyProductCode = 'BASE -SENSOR TRACKER'  THEN SubAssemblySerialNb END) AS [BASE QR],
        MAX(CASE WHEN SubAssemblyProductCode = 'IN1NG001-005'          THEN SubAssemblySerialNb END) AS [OSA QR],
        -- The main board is the unit married to the IWR as 'Customer Serial No.' — branch 1 only.
        MAX(CASE WHEN Branch = 1                                       THEN MainSerialNumber END)    AS Main_board,
        MAX(CASE WHEN SubAssemblyProductCode = 'CAMERA LABEL'          THEN SubAssemblySerialNb END) AS Camera_Qr,
        MAX(CASE WHEN SubAssemblyProductCode = 'IN1NGR_PB_B.4.1'       THEN SubAssemblySerialNb END) AS Power_Board,
        MAX(CASE WHEN SubAssemblyProductCode = 'IN1NGR_SIB_B.4.1'      THEN SubAssemblySerialNb END) AS Strip_illumination_board,
        MAX(CASE WHEN SubAssemblyProductCode = 'IN1NGR_SSB_B.4.1'      THEN SubAssemblySerialNb END) AS strip_side_board,
        MAX(CASE WHEN SubAssemblyProductCode = 'Battery QR CODE'       THEN SubAssemblySerialNb END) AS Battery_QR,
        MAX(CASE WHEN SubAssemblyProductCode = 'Gs1 - KIT BOX'         THEN SubAssemblySerialNb END) AS [Gs1 - KIT BOX],
        MAX(CASE WHEN SubAssemblyProductCode = 'Sl. No. - KIT BOX'     THEN SubAssemblySerialNb END) AS [Sl. No. - KIT BOX],
        MAX(CASE WHEN SubAssemblyProductCode IN ('Supplier Lot', 'Strip Supplier GS1')
                                                                       THEN SubAssemblySerialNb END) AS [Supplier Lot]
    INTO #Unit
    FROM Married;

    DECLARE @mb  NVARCHAR(50) = (SELECT Main_board FROM #Unit);
    DECLARE @dev NVARCHAR(50) = (SELECT [BASE QR]  FROM #Unit);

    -- ── 2. This unit's station logs, latest per station ─────────────────────────────────────────
    -- Only the days the unit was on the line are read: from its first booking at a logged station
    -- (less a day) to its last (plus a day). The live table seeks those days on its EventStamp
    -- index; the unindexed archive is read only for a unit that started before the live table did.
    -- See fn_InitoUnitStationLogs for the station → id mapping.
    DECLARE @from DATETIME, @to DATETIME;
    SELECT @from = DATEADD(DAY, -1, MIN(COALESCE(a.OriginalOutDateTime, a.OutDateTime))),
           @to   = DATEADD(DAY,  1, MAX(a.OutDateTime))
    FROM WorkOrderOpSerialNbs a
    JOIN WorkOrderOperations b ON a.WorkOrderOperationID = b.WorkOrderOperationID
    WHERE a.SerialNumber = @mb
      AND b.Stage IN ('PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN', 'PRE EOL+QR SCANNING', 'MANUAL QC 1',
                      'EOL + QR SCANNING', 'MANUAL QC 2', 'BATTERY PLACE & FIRM WARE FLASHING');
    DECLARE @liveStart DATETIME = (SELECT MIN(EventStamp) FROM Tbl_InitoIWRTestLogs);
    DECLARE @includeArchive BIT = CASE WHEN @from < @liveStart THEN 1 ELSE 0 END;

    SELECT station, EventStamp, uuid, outcome
    INTO #Log
    FROM (
        SELECT l.*, ROW_NUMBER() OVER (PARTITION BY l.station ORDER BY l.EventStamp DESC, l.ID DESC) AS rn
        FROM dbo.fn_InitoUnitStationLogs(@mb, @dev, @IWRSerialNumber, @from, @to, @includeArchive) l
    ) x
    WHERE rn = 1;

    -- ── 2b. The camera's own latest test ───────────────────────────────────────────────────────
    DECLARE @cam NVARCHAR(50) = (SELECT Camera_Qr FROM #Unit);
    DECLARE @camId INT, @camStamp DATETIME, @camQr NVARCHAR(1000);
    IF @cam IS NOT NULL
    BEGIN
        SELECT TOP 1 @camId = ID, @camStamp = EventStamp, @camQr = QRData
        FROM Tbl_InitoIWRTestLogs WITH (INDEX(IX_InitoIWRTestLogs_EventStamp))
        WHERE QRData LIKE '%,camera,%' AND QRData LIKE '%' + @cam + '%'
          AND EventStamp < ISNULL(@to, GETDATE())
        ORDER BY EventStamp DESC
        OPTION (MAXDOP 1);
        IF @camId IS NULL
            SELECT TOP 1 @camId = ID, @camStamp = EventStamp, @camQr = QRData
            FROM Tbl_InitoIWRTestLogs_Archive
            WHERE QRData LIKE '%,camera,%' AND QRData LIKE '%' + @cam + '%'
            ORDER BY EventStamp DESC;
    END
    SELECT x.v.value('(/v)[2]', 'varchar(50)') AS uuid,
           @camStamp                            AS TestDate,
           x.v.value('(/v)[5]', 'varchar(20)') AS status,
           x.v.value('(/v)[6]', 'varchar(50)') AS component_id
    INTO #Cam
    FROM (SELECT @camQr AS QRData) q
    CROSS APPLY (SELECT TRY_CAST('<v>' + REPLACE(REPLACE(REPLACE(REPLACE(
                     REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(q.QRData, CHAR(4), ''), CHAR(28), ''), CHAR(29), ''), CHAR(30), ''), CHAR(31), ''),
                     '&', '&amp;'), '<', '&lt;'), '>', '&gt;'), ',', '</v><v>') + '</v>' AS XML)) x(v)
    WHERE q.QRData IS NOT NULL;

    -- ── 3. Stage-outs of the main board, one (latest) row per stage ────────────────────────────
    SELECT Stage, OutDateTime, Remarks,
           CASE PassFail WHEN 'P' THEN 'Pass' WHEN 'F' THEN 'Fail' END AS outcome
    INTO #Booked
    FROM (
        SELECT b.Stage, a.OutDateTime, a.Remarks, a.PassFail,
               ROW_NUMBER() OVER (PARTITION BY b.Stage ORDER BY a.WorkOrderOpSerialNbID DESC) AS rn
        FROM WorkOrderOpSerialNbs a
        JOIN WorkOrderOperations b ON a.WorkOrderOperationID = b.WorkOrderOperationID
        WHERE a.SerialNumber = @mb
          AND b.Stage IN ('PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN', 'PRE EOL+QR SCANNING', 'MANUAL QC 1',
                          'EOL + QR SCANNING', 'MANUAL QC 2', 'BATTERY PLACE & FIRM WARE FLASHING',
                          'FINAL VISUAL INSPECTION', 'FINAL VISUAL INSPECTION 1')
    ) s
    WHERE rn = 1;

    -- ── 4. One row: the unit, each station from its own log (stage-out only as a fallback) ─────
    -- A UUID falls back to the stage-out remark only for PCBA and Pre-EOL, the two stages where
    -- that remark really is the station's own UUID; elsewhere a missing log stays blank rather
    -- than repeating Pre-EOL's.
    SELECT
        fg.WorkOrderNumber,
        box.BoxID,
        RIGHT(fg.SerialNumber, 2) AS lot,
        u.[Serial Number], u.Datamatrix, u.[BASE QR], u.[OSA QR], u.Main_board, u.Camera_Qr,
        cam.uuid, cam.TestDate, cam.status,
        u.Main_board AS [Main_board1], u.Power_Board, u.Strip_illumination_board, u.strip_side_board,
        u.Battery_QR, u.[Gs1 - KIT BOX], u.[Sl. No. - KIT BOX], u.[Supplier Lot],

        COALESCE(lA.EventStamp, bA.OutDateTime) AS [PCBA TEST Date],
        COALESCE(lA.uuid, bA.Remarks)           AS PCBAUUID,
        COALESCE(lA.outcome, bA.outcome)        AS [PCBA TEST Outcome],

        COALESCE(lP.EventStamp, bP.OutDateTime) AS [PreEOL TEST Date],
        COALESCE(lP.uuid, bP.Remarks)           AS PreEOlUUID,
        COALESCE(lP.outcome, bP.outcome)        AS [PreEOl Test Outcome],

        COALESCE(lQ1.EventStamp, bQ1.OutDateTime) AS [PreEOL MQC Test Date],
        COALESCE(lQ1.outcome, bQ1.outcome)        AS [PreEOL MQC Test Outcome],
        lQ1.uuid                                  AS [PreEOL MQC UUID],

        COALESCE(lE.EventStamp, bE.OutDateTime) AS [EOL Test Date],
        lE.uuid                                 AS [EOL UUID],
        COALESCE(lE.outcome, bE.outcome)        AS [EOL Test Outcome],

        COALESCE(lQ2.EventStamp, bQ2.OutDateTime) AS [EOL MQC Test Date],
        lQ2.uuid                                  AS [EOL MQC UUID],
        COALESCE(lQ2.outcome, bQ2.outcome)        AS [EOL MQC Test Outcome],

        COALESCE(lF.EventStamp, bF.OutDateTime) AS [Flashing Test Date],
        lF.uuid                                 AS [Flashing UUID],
        COALESCE(lF.outcome, bF.outcome)        AS [Flashing Test Outcome],

        f1.OutDateTime AS [FQA1 Test Date], f1.outcome AS [FQA1 Test Outcome], f1.Remarks AS [FQA1 UUID],
        f2.OutDateTime AS [FQA2 Test Date], f2.outcome AS [FQA2 Test Outcome], f2.Remarks AS [FQA2 UUID],

        SUBSTRING(fg.SerialNumber,
                  CHARINDEX('(01)', fg.SerialNumber) + 4,
                  CHARINDEX('(21)', fg.SerialNumber) - CHARINDEX('(01)', fg.SerialNumber) - 4) AS [GS1-deviceBox],
        fg.ProductCode AS [GS1-FG]
    FROM #Unit u
    LEFT JOIN #Cam cam ON cam.component_id = u.Camera_Qr
    LEFT JOIN #Log lA  ON lA.station  = 'assembly'
    LEFT JOIN #Log lP  ON lP.station  = 'preeol'
    LEFT JOIN #Log lQ1 ON lQ1.station = 'preeolqc'
    LEFT JOIN #Log lE  ON lE.station  = 'eol'
    LEFT JOIN #Log lQ2 ON lQ2.station = 'eolqc'
    LEFT JOIN #Log lF  ON lF.station  = 'packaging'
    LEFT JOIN #Booked bA  ON bA.Stage  = 'PCBA QC+FUNCTIONAL TEST+PCBA QR SCAN'
    LEFT JOIN #Booked bP  ON bP.Stage  = 'PRE EOL+QR SCANNING'
    LEFT JOIN #Booked bQ1 ON bQ1.Stage = 'MANUAL QC 1'
    LEFT JOIN #Booked bE  ON bE.Stage  = 'EOL + QR SCANNING'
    LEFT JOIN #Booked bQ2 ON bQ2.Stage = 'MANUAL QC 2'
    LEFT JOIN #Booked bF  ON bF.Stage  = 'BATTERY PLACE & FIRM WARE FLASHING'
    LEFT JOIN #Booked f1  ON f1.Stage  = 'FINAL VISUAL INSPECTION'
    LEFT JOIN #Booked f2  ON f2.Stage  = 'FINAL VISUAL INSPECTION 1'
    -- The IWR's FG booking: the latest live one (a re-booked FG must not add a row).
    OUTER APPLY (
        SELECT TOP 1 d.SerialNumber, w.WorkOrderNumber, w.ProductCode
        FROM WorkOrderOpSerialNbSubAssemblies c
        JOIN WorkOrderOpSerialNbs d ON c.WorkOrderOpSerialNbID = d.WorkOrderOpSerialNbID
        JOIN WorkOrderOperations e  ON d.WorkOrderOperationID = e.WorkOrderOperationID
        JOIN WorkOrder w            ON e.WorkOrderID = w.WorkOrderID
        WHERE c.SubAssemblySerialNb = u.[Serial Number] AND c.SubAssemblyProductCode = 'IWR Number'
        ORDER BY d.WorkOrderOpSerialNbID DESC
    ) fg
    -- The box it is in NOW: not unpacked, most recently packed (a re-packed unit must not add a row).
    OUTER APPLY (
        SELECT TOP 1 pb.BoxID
        FROM Tbl_PackingBoxContents pc
        JOIN Tbl_PackingBox pb ON pb.BoxID = pc.BoxID
        WHERE pc.SerialNumber = u.[Serial Number] AND LEFT(pb.BoxID, 3) = 'IN1'
        ORDER BY CASE WHEN pc.UnPackedOn IS NULL THEN 0 ELSE 1 END, pc.PackedOn DESC
    ) box;
END
GO
