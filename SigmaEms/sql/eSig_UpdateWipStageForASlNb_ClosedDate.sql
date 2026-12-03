-- Stamp WorkOrderSerialNos.ClosedDate whenever a serial's WipStage transitions to/from 'Closed'.
-- Run once against the SigmaEms database (CTMDB\SigmaEms) with ALTER (the proc already exists).
-- Run WorkOrderSerialNos_ClosedDate.sql first to add the column.
--
-- eSig_UpdateWipStageForASlNb is the single shared entry point every stage-out path in the app
-- calls through (SigmaDataHandler.updateWipStageForASerialNb) - clsAutoStageOut.vb, FrmStageOut.vb,
-- FormFQACheckList.vb, FrmPpRunSerialNbLink(New).vb, FrmViewUnitLocation.vb all funnel here, so this
-- is the one place that needs to change to cover every way a serial can close.
--
-- ClosedDate is set to GETDATE() the moment @currentStage = 'Closed', and cleared back to NULL
-- whenever the stage moves away from 'Closed' (e.g. a closed unit gets pulled back for rework) -
-- this keeps ClosedDate meaning "the most recent time this serial closed", matching what the old
-- MAX(OutDateTime)-over-history approach effectively produced.

USE [SigmaEms];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[eSig_UpdateWipStageForASlNb]
    @currentStage NVARCHAR(200),
    @currentStageGroup NVARCHAR(200),
    @slNb NVARCHAR(200)
AS
BEGIN
    UPDATE WorkOrderSerialNos
    SET WipStage = @currentStage,
        WipStageGroup = @currentStageGroup,
        ClosedDate = CASE WHEN @currentStage = 'Closed' THEN GETDATE() ELSE NULL END
    WHERE SerialNumber = @slNb;
END
GO
