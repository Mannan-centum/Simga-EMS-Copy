-- Failure Analysis Based on Serial Number (FrmFailureAnalysisBySerialNb) - "Validate" button.
-- One row per validated serial: who validated it (Sigma login ID) and when (server time).
-- A serial can be validated only once. The unique constraint enforces that even if two people
-- click Validate at the same moment; the form turns the violation into "already validated".
-- Run once on CTMDB / SigmaEms. Safe to re-run.

IF OBJECT_ID('dbo.FailureAnalysisApproval', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FailureAnalysisApproval
    (
        FailureAnalysisApprovalID INT IDENTITY(1,1) NOT NULL,
        SerialNumber    VARCHAR(200)    NOT NULL,
        EmployeeID      VARCHAR(50)     NOT NULL,
        ValidatedDate   DATETIME        NOT NULL CONSTRAINT DF_FailureAnalysisApproval_ValidatedDate DEFAULT (GETDATE()),

        CONSTRAINT PK_FailureAnalysisApproval PRIMARY KEY CLUSTERED (FailureAnalysisApprovalID),
        CONSTRAINT UQ_FailureAnalysisApproval_SerialNumber UNIQUE (SerialNumber)
    );
END
GO
