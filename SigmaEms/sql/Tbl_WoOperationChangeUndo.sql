/*
    Tbl_WoOperationChangeUndo — undo journal for Work Order Operation Change.

    Run once against SigmaEms. Production DDL is not applied from code.

    WHY THIS EXISTS
    ---------------
    FormWorkOrderOperationChange.BtnConfirm_Click wipes the tail of a work order's
    routing and re-inserts it from the product master. It has to: WorkOrderOperationID
    is IDENTITY, so a stage inserted mid-routing can never get an ID that sorts into
    place, and callers such as GetWorkorderoperationidlist order by WorkOrderOperationID
    rather than OperationSequenceNumber. Keeping ID order monotonic with sequence order
    means moving every op from the change point onto the dummy WO and re-inserting.

    The operations survive (parked on the dummy WO), but two things are destroyed:

      * eSig_UnLinkOperationFromStageBooking sets WorkOrderOpSerialNbs.WorkOrderOperationID
        to -1 and appends '(ULK)' to the serial. The original operation is not recorded.
      * The same proc overwrites WorkOrderSerialNos.WipStage. The original is not recorded.

    trg_Update_WorkOrderOpSerialNbs mirrors updates into WorkOrderOpSerialNbs_Temp rather
    than journalling a before-image, so there is no recovery source anywhere in the DB.
    Any revert therefore has to *infer* the lost links, which is what made the old
    revert_Click unsafe.

    This table captures the before-state at Confirm time so the revert is a deterministic
    replay instead of a guess.
*/

IF OBJECT_ID('dbo.Tbl_WoOperationChangeUndo', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_WoOperationChangeUndo
    (
        UndoID          INT IDENTITY(1,1) NOT NULL,
        BatchID         INT             NOT NULL,   -- one per Confirm click
        WorkOrderID     INT             NOT NULL,

        -- HEADER   : one per batch — carries WorkOrderID, ChangedBy/At, RevertedBy/At
        -- OPMOVED  : an operation row moved off the WO onto the dummy WO
        -- OPADDED  : an operation row the change inserted from the product master
        -- BOOKING  : a stage-out row whose WorkOrderOperationID was about to be nulled to -1
        -- WIPSTAGE : a serial whose WipStage was about to be overwritten
        RowType         VARCHAR(12)     NOT NULL,

        OperationID     INT             NULL,       -- WorkOrderOperationID (OPMOVED / OPADDED / BOOKING)
        OldWorkOrderID  INT             NULL,       -- OPMOVED: the WorkOrderID it came from
        OpSerialNbID    INT             NULL,       -- BOOKING: WorkOrderOpSerialNbID
        SerialNumber    NVARCHAR(50)    NULL,       -- BOOKING: serial before '(ULK)' was appended
        WipStage        NVARCHAR(50)    NULL,       -- WIPSTAGE: original value
        WipStageGroup   NVARCHAR(20)    NULL,       -- WIPSTAGE: original value

        ChangedBy       VARCHAR(50)     NOT NULL,
        ChangedAt       DATETIME        NOT NULL,
        RevertedBy      VARCHAR(50)     NULL,
        RevertedAt      DATETIME        NULL,

        CONSTRAINT PK_Tbl_WoOperationChangeUndo PRIMARY KEY CLUSTERED (UndoID)
    );

    CREATE INDEX IX_WoOperationChangeUndo_Batch
        ON dbo.Tbl_WoOperationChangeUndo (BatchID, RowType);

    CREATE INDEX IX_WoOperationChangeUndo_Wo
        ON dbo.Tbl_WoOperationChangeUndo (WorkOrderID, RevertedAt) INCLUDE (BatchID);
END
GO
