-- Stamp WorkOrderSmtStartDate the first time a serial clears a work order's first SMT-stage
-- operation. Run once against the SigmaEms database (CTMDB\SigmaEms) with ALTER (proc already
-- exists). Run WorkOrderSmtStartDate_Table.sql first to create the table.
--
-- eSig_AppendWorkOrderOpSerialNb is the SINGLE shared entry point every stage-out, at every
-- station, for every product, across the whole company funnels through
-- (SigmaDataHandler.appendWoOpSerialNb). This is the busiest write path in the application, so the
-- added logic is deliberately structured to be near-free for the overwhelming majority of calls:
--   1. WorkOrderOperations is joined by its clustered PK (@WorkOrderOperationID) - a single-row
--      point lookup, no scan.
--   2. The StageGroup='02-SMT' check runs against that same already-fetched row - free, no extra
--      I/O - and is false for the overwhelming majority of stage-outs (empirically verified: ~3
--      logical reads, 0ms for a real non-SMT operation).
--   3. Only when this IS a WO's first SMT-stage operation does it run a correlated subquery against
--      WorkOrderOperations.WorkOrderID (indexed: NonClusteredIndex-20250111-122452) plus a NOT
--      EXISTS check against WorkOrderSmtStartDate (a tiny table, PK on WorkOrderID) - both cheap,
--      indexed, single-row-scale lookups (empirically verified: ~12 logical reads, 0-5ms).
-- WorkOrderOpSerialNbs (the 82M+ row history table) is never touched by this proc at all, and
-- WorkOrder is never modified - only WorkOrderSmtStartDate, and only once per work order.
--
-- No PassFail filter, matching the existing GetSmtStartDates semantics: the first stage-out record
-- at that operation counts, whether it was a pass or a fail.

USE [SigmaEms];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[eSig_AppendWorkOrderOpSerialNb]

@WorkOrderOperationID int, @SerialNumber nvarchar(150), @Operator nvarchar(50), @PassFail nvarchar(1), @Remarks nvarchar(100)

AS

   -- Declare a table variable to hold the inserted IDs
    DECLARE @InsertedIDs TABLE (WorkOrderOpSerialNbID INT);

    -- Insert into WorkOrderOpSerialNbs and capture the inserted IDs
    INSERT INTO WorkOrderOpSerialNbs (WorkOrderOperationID, SerialNumber, Operator, OutDateTime, PassFail, RejectCount, Remarks, OriginalOutDateTime)
    OUTPUT inserted.WorkOrderOpSerialNbID INTO @InsertedIDs
    VALUES (@WorkOrderOperationID, @SerialNumber, @Operator, CURRENT_TIMESTAMP, @PassFail,
            CASE WHEN @PassFail = 'P' THEN 0 ELSE 1 END, @Remarks, CURRENT_TIMESTAMP);

    INSERT INTO WorkOrderSmtStartDate (WorkOrderID, SmtStartDate)
    SELECT op.WorkOrderID, CURRENT_TIMESTAMP
    FROM WorkOrderOperations op
    WHERE op.WorkOrderOperationID = @WorkOrderOperationID
      AND op.StageGroup = '02-SMT'
      AND op.Stage IS NOT NULL
      AND op.OperationSequenceNumber = (
          SELECT MIN(op2.OperationSequenceNumber)
          FROM WorkOrderOperations op2
          WHERE op2.WorkOrderID = op.WorkOrderID AND op2.StageGroup = '02-SMT' AND op2.Stage IS NOT NULL
      )
      AND NOT EXISTS (SELECT 1 FROM WorkOrderSmtStartDate s WHERE s.WorkOrderID = op.WorkOrderID);

/*This output value can be captured in application using execute scalar method*/
    SELECT * FROM @InsertedIDs;
GO
