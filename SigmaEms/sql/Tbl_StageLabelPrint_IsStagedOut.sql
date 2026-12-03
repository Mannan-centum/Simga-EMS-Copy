-- Generic label print-control: "only print the next label after the previous is staged out."
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- CentumLabelprint logs every print to Tbl_StageLabelPrint. SigmaEms flips IsStagedOut=1 when the
-- serial is staged out of that stage (FrmStageOut -> mySig.MarkLabelStagedOut). CentumLabelprint
-- blocks a new print while an un-staged print exists for the same LabelID (HasUnstagedPrint).
-- Backfilling all history to 1 means the control only governs the ongoing flow.

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_NAME = 'Tbl_StageLabelPrint' AND COLUMN_NAME = 'IsStagedOut')
BEGIN
    ALTER TABLE dbo.Tbl_StageLabelPrint ADD IsStagedOut BIT NOT NULL CONSTRAINT DF_Tbl_StageLabelPrint_IsStagedOut DEFAULT 0;
END
GO

-- Mark all existing print history as already staged-out so the gate only affects new prints.
UPDATE dbo.Tbl_StageLabelPrint SET IsStagedOut = 1 WHERE IsStagedOut = 0;
GO
