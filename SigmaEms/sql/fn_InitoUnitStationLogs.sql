-- =============================================================================
-- fn_InitoUnitStationLogs — every station test log for ONE Inito unit, parsed.
-- Run once against CTMDB / SigmaEMS (CREATE OR ALTER). Used by Report_InitoNG_Detailed_report
-- and Report_InitoNG_Details_with_UUID, so the station → id mapping lives in one place.
--
-- Station → which id its QR carries (checked on live QRs, 2026-10-16):
--   assembly   component_id = main board
--   preeol     component_id = device (NG), pcba = main board
--   preeolqc   component_id = device
--   eol        component_id = device
--   eolqc      component_id = device
--   packaging  component_id = IWR number, device = device         (the "Flashing" stage)
-- A bare LIKE on an id can also hit another unit's QR, so each row is kept only if the id sits
-- in the field that station uses for THIS unit.
--
-- ⚡ WHY IT IS FAST. QRData can't be seeked on a substring, so the cost is how many log rows the
-- LIKEs have to read. The caller passes the window the unit was actually on the line
-- (@from/@to, from its own stage-outs): the live table's IX_InitoIWRTestLogs_EventStamp
-- (EventStamp key, QRData included) seeks straight to those days. The archive table has NO index
-- at all — reading it is always a full heap scan of ~400k rows — so it is only touched when the
-- caller says the unit is old enough to be there (@includeArchive = 1, a startup filter: the
-- branch is not executed otherwise). Measured: ~1.5–3 s per unit before, see the proc headers.
--
-- 🔴 ONE BAD QR MUST NEVER BREAK A REPORT. The old Report_InitoNG_Details_with_UUID cast EVERY log
-- row to XML and failed outright ("XML parsing: illegal name character") because some QR contains
-- '<' or '&'; one archive row (ID 347859, 2026-07-16) even carries a 0x1E record separator, which
-- is illegal in XML however it is escaped. So: GS1/ASCII separators (0x04, 0x1C-0x1F) are stripped,
-- & < > are escaped, and the cast is TRY_CAST — a QR that still can't parse simply yields no row.
--
-- Status values the stations actually log (all history, 2026-10-16): PASS, FAIL, ERROR (the eol /
-- assembly / preeol / packaging failure — e.g. eol has 4,535 FAIL and 1,448 ERROR), one 'EROR'
-- typo, and at Manual QC REWORK / RETEST / QUARANTINE. outcome maps FAIL/ERROR/EROR → 'Fail', the
-- QC results to 'Rework' / 'Retest' / 'Quarantine', and a blank or junk status to NULL (so a
-- caller can fall back to the stage-out result).
-- =============================================================================
CREATE OR ALTER FUNCTION [dbo].[fn_InitoUnitStationLogs]
(
    @mb             NVARCHAR(50),   -- main board serial
    @dev            NVARCHAR(50),   -- device (NG) serial — marriage 'BASE -SENSOR TRACKER'
    @iwr            NVARCHAR(50),   -- IWR number
    @from           DATETIME,       -- window the unit was on the line
    @to             DATETIME,
    @includeArchive BIT             -- 1 only if @from is before the live table's first row
)
RETURNS TABLE
AS
RETURN
WITH Raw AS (
    SELECT ID, EventStamp, QRData
    FROM dbo.Tbl_InitoIWRTestLogs
    WHERE EventStamp >= @from AND EventStamp < @to
      AND (QRData LIKE '%' + @mb + '%' OR QRData LIKE '%' + @dev + '%' OR QRData LIKE '%' + @iwr + '%')
    UNION ALL
    SELECT ID, EventStamp, QRData
    FROM dbo.Tbl_InitoIWRTestLogs_Archive
    WHERE @includeArchive = 1
      AND EventStamp >= @from AND EventStamp < @to
      AND (QRData LIKE '%' + @mb + '%' OR QRData LIKE '%' + @dev + '%' OR QRData LIKE '%' + @iwr + '%')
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
SELECT ID, EventStamp, uuid, station, component_id,
       CASE status
           WHEN 'PASS'       THEN 'Pass'
           WHEN 'FAIL'       THEN 'Fail'
           WHEN 'ERROR'      THEN 'Fail'
           WHEN 'EROR'       THEN 'Fail'
           WHEN 'REWORK'     THEN 'Rework'
           WHEN 'RETEST'     THEN 'Retest'
           WHEN 'QUARANTINE' THEN 'Quarantine'
       END AS outcome
FROM Parsed
WHERE (station = 'assembly'                     AND component_id = @mb)
   OR (station = 'preeol'                       AND (component_id = @dev OR pcba = @mb))
   OR (station IN ('preeolqc', 'eol', 'eolqc')  AND component_id = @dev)
   OR (station = 'packaging'                    AND (component_id = @iwr OR device = @dev));
GO
