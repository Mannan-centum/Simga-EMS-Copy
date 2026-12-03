-- =============================================================================
-- Report_InitoNG_Detailed_report — one IWR unit, end to end (Reports page, auto-discovered).
-- Run once against CTMDB / SigmaEMS (CREATE OR ALTER — replaces the live definition).
--
-- 🔴 WHY IT WAS REWRITTEN (2026-10-16). Two faults made it show duplicate UUIDs:
--
--  1. THE STAGE UUIDs CAME FROM THE WRONG PLACE. Each stage's UUID was read from
--     WorkOrderOpSerialNbs.Remarks. InitoTestLogCapture writes that remark from the unit's
--     PRE-EOL log (the lookup it uses to find the main board), not from the QR just scanned —
--     so Manual QC 1, EOL, Manual QC 2 and Flashing all carried Pre-EOL's UUID. Measured on
--     CEN2642IW85904 (main board HSX2639MB06335): Remarks held 9976edbf… at all five stages,
--     while the station logs hold 06dea00b… (preeolqc), b6acd569… (eol), 6e167a0d… (eolqc),
--     0db229c2… (packaging). Report_Inito_NG_Logs_Data_For_A_Slnb reads the logs, which is
--     why it was right. The UUIDs (and test date / outcome) now come from Tbl_InitoIWRTestLogs
--     — and Tbl_InitoIWRTestLogs_Archive, which holds everything before 2026-08-01 — so units
--     already built report correctly too, not just new ones. (The app is fixed separately.)
--
--  2. SEVEN OF THE EIGHT STAGE JOINS WERE CROSS JOINS. Every stage was joined
--     `ON srcData.Main_board = pcbatest.SerialNumber` — the PCBA alias, not its own — so a unit
--     with two rows at any stage multiplied the output (every Pre-EOL row × every EOL row × …).
--     Each stage is now resolved to ONE row (the latest) for this unit's main board.
--
-- Also fixed: the main board was MAX() over both marriage branches (an "(ULK)" — unlinked —
-- booking sorts after the live one and could win); the IWR's FG booking and its packing box
-- could each add rows (re-booking / re-packing). Unlinked bookings are ignored, the latest live
-- FG booking is used, and the CURRENT box (not unpacked, latest packed) is shown.
--
-- Depends on dbo.fn_InitoUnitStationLogs (run fn_InitoUnitStationLogs.sql FIRST). It reads only
-- the days this unit was on the line, so a unit costs a few hundred log rows instead of every row
-- in two tables — see that function's header for the measured gain.
--
-- The output columns, their names and their order are UNCHANGED, so the Reports page and any
-- export built on it keep working. Exactly one row per IWR number.
--
-- Station → log mapping (each station's QR carries a different id; checked on live QRs):
--   PCBA        assembly   component_id = main board
--   PreEOL      preeol     component_id = device (NG), pcba = main board
--   PreEOL MQC  preeolqc   component_id = device
--   EOL         eol        component_id = device
--   EOL MQC     eolqc      component_id = device
--   Flashing    packaging  component_id = IWR number, device = device
-- Where a station has several tests (re-test after a fail) the LATEST is reported — the one that
-- decided the stage. FQA1 / FQA2 have no station log and still come from the stage-outs.
-- =============================================================================
CREATE OR ALTER PROCEDURE [dbo].[Report_InitoNG_Detailed_report]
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
                  AND b2.SubAssemblyProductCode = 'IWR Number'
                  AND a2.WorkOrderOperationID <> -1)
    )
    SELECT
        @IWRSerialNumber AS [Serial Number],
        MAX(CASE WHEN SubAssemblyProductCode = 'IWR Number'            THEN MainSerialNumber END)    AS Datamatrix,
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
