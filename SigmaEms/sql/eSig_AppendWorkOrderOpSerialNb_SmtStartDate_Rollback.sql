-- Rollback for the WorkOrder.SmtStartDate column approach, superseded by a dedicated
-- WorkOrderSmtStartDate table instead (see WorkOrderSmtStartDate_Table.sql and the reissued
-- eSig_AppendWorkOrderOpSerialNb_SmtStartDate.sql) - WorkOrder is a widely-referenced core table,
-- so we're not adding columns to it for this.
--
-- Run once, in this order, BEFORE creating the new table: reverting the proc first removes its
-- reference to WorkOrder.SmtStartDate, so the column can then be dropped safely without breaking
-- the proc mid-way (every stage-out in the company runs through this proc).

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

/*This output value can be captured in application using execute scalar method*/
    SELECT * FROM @InsertedIDs;
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'WorkOrder' AND COLUMN_NAME = 'SmtStartDate')
BEGIN
    ALTER TABLE dbo.WorkOrder DROP COLUMN SmtStartDate;
END
GO
