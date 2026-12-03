/* =====================================================================
   ROLLBACK for esig_LinkNewBackendTraceForSerialNumber.

   This is the definition that was live on CTMDB\SigmaEms immediately BEFORE the
   FIFO reel-selection change was applied on 2026-09-21. Captured from
   OBJECT_DEFINITION() on that date, so it is the real deployed text, not a
   reconstruction.

   Run this ONCE with ALTER to put the previous behaviour back. It reverts reel
   selection to MAX(WorkOrderBackEndPartID) - i.e. every board links to the MOST
   RECENTLY ADDED reel of each component part number, regardless of whether the
   earlier reel still had stock.

   Reverting only affects links written AFTER the rollback. Rows already in
   BackendTraceabilityLinkSlnbs are not touched by either version of the proc.
   ===================================================================== */

USE [SigmaEms];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[esig_LinkNewBackendTraceForSerialNumber]
     @serialNumber AS NVARCHAR(100),
     @Stage        AS NVARCHAR(100),
     @WOID         AS INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @workorderoperationId AS INT =
        (SELECT WorkOrderOperationID FROM WorkOrderOperations
         WHERE WorkOrderID = @WOID AND Stage = @Stage);

    DECLARE @islinked AS INT =
        (SELECT COUNT(WorkOrderOperationID) FROM BackendTraceabilityLinkSlnbs
         WHERE WorkOrderOperationID = @workorderoperationId AND SerialNumber = @serialNumber);

    IF @islinked = 0
    BEGIN
        INSERT INTO BackendTraceabilityLinkSlnbs (WorkOrderBackEndPartID, WorkOrderOperationID, SerialNumber)
        SELECT MAX(WorkOrderBackEndPartID) AS WorkOrderBackEndPartID, @workorderoperationId, @serialNumber
        FROM WorkOrderBackEndTrace A
        INNER JOIN ProductBom B ON A.ComponentPartNb = B.ComponentPartNb
        WHERE A.WorkOrderID = @WOID
          -- exact list-element match: 'HAND LOADING' will NOT match 'HAND LOADING 1'
          AND ',' + REPLACE(REPLACE(B.OperationName, ', ', ','), ' ,', ',') + ',' LIKE '%,' + LTRIM(RTRIM(@Stage)) + ',%'
          AND ProductID = (SELECT ProductID FROM WorkOrder WHERE WorkOrderID = @WOID)
        GROUP BY A.ComponentPartNb;
    END
END
GO
