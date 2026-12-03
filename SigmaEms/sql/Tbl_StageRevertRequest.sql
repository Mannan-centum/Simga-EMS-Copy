
IF OBJECT_ID('dbo.Tbl_StageRevertRequest', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_StageRevertRequest
    (
        RequestID       INT IDENTITY(1,1) NOT NULL,
        RequestedBy     VARCHAR(50)     NOT NULL,
        RequestedAt     DATETIME        NOT NULL CONSTRAINT DF_StageRevertRequest_RequestedAt DEFAULT (GETDATE()),
        AssignedTo      VARCHAR(50)     NOT NULL,

        -- Pending: just submitted, nobody has opened it yet.
        -- InProgress: the approver opened it and ran at least one revert pass, but
        --             not every row reached "Reverted" yet (some Failed/still Ready).
        -- Completed: every row reached "Reverted".
        -- Rejected: the approver declined it (RejectReason explains why).
        Status          VARCHAR(20)     NOT NULL CONSTRAINT DF_StageRevertRequest_Status DEFAULT ('Pending'),

        ClosedBy        VARCHAR(50)     NULL,   -- who completed or rejected it
        ClosedAt        DATETIME        NULL,
        RejectReason    NVARCHAR(300)   NULL,
        BatchID         INT             NULL,   -- Tbl_StageRevertUndo.BatchID of the (last) revert batch run against this request

        CONSTRAINT PK_Tbl_StageRevertRequest PRIMARY KEY CLUSTERED (RequestID)
    );

    CREATE INDEX IX_StageRevertRequest_AssignedTo ON dbo.Tbl_StageRevertRequest (AssignedTo, Status);
    CREATE INDEX IX_StageRevertRequest_RequestedBy ON dbo.Tbl_StageRevertRequest (RequestedBy);
END
GO

IF OBJECT_ID('dbo.Tbl_StageRevertRequestRow', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_StageRevertRequestRow
    (
        RequestRowID        INT IDENTITY(1,1) NOT NULL,
        RequestID           INT             NOT NULL,
        SerialNumber        NVARCHAR(150)   NOT NULL,
        SheetCurrentStage   NVARCHAR(200)   NULL,
        SheetTargetStage    NVARCHAR(200)   NULL,

        -- Filled in as the approver processes the request (mirrors the in-memory
        -- RevertRow.Status/Message the screen already tracks) - NULL until then.
        RowStatus           VARCHAR(20)     NULL,
        RowMessage          NVARCHAR(300)   NULL,

        CONSTRAINT PK_Tbl_StageRevertRequestRow PRIMARY KEY CLUSTERED (RequestRowID),
        CONSTRAINT FK_StageRevertRequestRow_Request FOREIGN KEY (RequestID)
            REFERENCES dbo.Tbl_StageRevertRequest (RequestID)
    );

    CREATE INDEX IX_StageRevertRequestRow_RequestID ON dbo.Tbl_StageRevertRequestRow (RequestID);
END
GO
