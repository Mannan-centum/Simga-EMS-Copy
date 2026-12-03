-- IwrIncident_InsertWoSerials.sql
-- Populates WorkOrderSerialNos for the incident re-etch work order with the 310 CORRECT
-- datamatrix serials from Tbl_InitoIwrIncidentEtch.
--
-- Usage (matches the planned flow):
--   1. Release a new WO for the FG product with quantity 310, in DEBUG.
--   2. Break BEFORE the app inserts serials (appendWorkOrderSerialNb loop) and do NOT let
--      that loop run (advance past it) - this script inserts the serials instead.
--   3. Set @WorkOrderNumber below to the released WO and run this script.
--
-- Mirrors a normal release insert (WipStage '001-KITTING' / group '01-KITTING',
-- SelectForPrinting 0). Transactional and guarded: aborts if the WO already has serials.

SET XACT_ABORT ON;
BEGIN TRAN;

DECLARE @WorkOrderNumber VARCHAR(50) = N'<<PUT_RELEASED_WO_NUMBER_HERE>>';
DECLARE @WorkOrderID INT = (SELECT WorkOrderID FROM WorkOrder WHERE WorkOrderNumber = @WorkOrderNumber);

IF @WorkOrderID IS NULL
BEGIN
    RAISERROR('WorkOrderNumber %s not found - aborting.', 16, 1, @WorkOrderNumber);
    ROLLBACK TRAN; RETURN;
END

-- Guard: the WO must be empty (debug break happened before the app's insert).
IF EXISTS (SELECT 1 FROM WorkOrderSerialNos WHERE WorkOrderID = @WorkOrderID)
BEGIN
    RAISERROR('WorkOrder already has serials - aborting to avoid duplicates.', 16, 1);
    ROLLBACK TRAN; RETURN;
END

-- Guard: quantity must match the 310 incident rows.
IF (SELECT COUNT(*) FROM Tbl_InitoIwrIncidentEtch) <> 310
BEGIN
    RAISERROR('Tbl_InitoIwrIncidentEtch does not contain exactly 310 rows - aborting.', 16, 1);
    ROLLBACK TRAN; RETURN;
END

INSERT INTO WorkOrderSerialNos
    (WorkOrderID, SerialNumber, FormattedSerialNumber, WipStage, WipStageGroup, SelectForPrinting)
SELECT
    @WorkOrderID, e.Datamatrix, e.Datamatrix, '001-KITTING', '01-KITTING', 0
FROM Tbl_InitoIwrIncidentEtch e
ORDER BY e.IWR;

DECLARE @Inserted INT = @@ROWCOUNT;
IF @Inserted <> 310
BEGIN
    RAISERROR('Inserted %d rows (expected 310) - rolling back.', 16, 1, @Inserted);
    ROLLBACK TRAN; RETURN;
END

SELECT @WorkOrderID AS WorkOrderID, @Inserted AS SerialsInserted;

-- Review the SELECT above, then COMMIT (or ROLLBACK to undo).
COMMIT TRAN;
