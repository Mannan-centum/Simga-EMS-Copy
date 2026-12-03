-- Dedicated table for SMT Start Date, backing the Kitting Status Tracker.
-- Run once against the SigmaEms database (CTMDB\SigmaEms), BEFORE reissuing
-- eSig_AppendWorkOrderOpSerialNb_SmtStartDate.sql.
--
-- WorkOrder is a widely-referenced core table, so rather than adding a column to it, SMT Start
-- Date gets its own small table - one row per work order, only once its first SMT stage-out has
-- actually happened. Mirrors the existing InitoLaserEtchWoSelection pattern (a dedicated
-- feature-specific table keyed by WorkOrderID) rather than WorkOrderSerialNos.ClosedDate's
-- approach of a column on an existing table.
--
-- WHY this exists at all: SMT Start Date needs to know when the FIRST serial of a work order
-- cleared that work order's first StageGroup='02-SMT' operation. Computing that live means
-- joining WorkOrderOperations to WorkOrderOpSerialNbs (the plant-wide stage-out history log,
-- 80M+ rows, indexed only by SerialNumber) across every work order, unfiltered - a query found
-- consuming 90M+ logical reads / 10+ minutes of CPU on the shared production server. Stamping it
-- once, into this tiny table, makes the read O(1) instead.
--
-- No backfill: historical work orders whose first SMT stage-out already happened are left
-- unrepresented here (by decision) - only work orders whose first SMT stage-out happens after this
-- goes live will ever get a row.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'WorkOrderSmtStartDate')
BEGIN
    CREATE TABLE dbo.WorkOrderSmtStartDate (
        WorkOrderID INT NOT NULL PRIMARY KEY,
        SmtStartDate DATETIME NOT NULL
    );
END
GO
