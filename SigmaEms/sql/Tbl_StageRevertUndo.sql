/*
    Tbl_StageRevertUndo — undo journal for FrmStageRevertBulk (Stage Revert (Bulk)).

    Run once against SigmaEms. Production DDL is not applied from code.

    WHY THIS EXISTS
    ---------------
    FrmStageRevertBulk reverts a serial's stage by calling clearLastOp (proc
    eSig_ClearLastOperation) repeatedly. That proc is not checked into sql/ (it
    predates the convention) but its live definition has been pulled from CTMDB and
    confirmed (2026-09-08):

        SET @LastOpSlNbID = MAX(WorkOrderOpSerialNbID) WHERE SerialNumber = @SerialNumber
        -- (the @LastOpSlNbID parameter passed in is ignored/recomputed)
        UPDATE WorkOrderSerialNos SET WipStage/WipStageGroup = <stage of that row>
        UPDATE WorkOrderOpSerialNbs
        SET WorkOrderOperationID = -1, SerialNumber = SerialNumber + '(ULK)'
        WHERE WorkOrderOpSerialNbID = @LastOpSlNbID

    So it is an unlink-in-place (WorkOrderOperationID -> -1, SerialNumber suffixed
    '(ULK)'), not a DELETE - the row and its WorkOrderOpSerialNbID survive. A
    commented-out "Old Method" block at the foot of the proc does DELETE the row and
    cascades into WoReworkChecklist / WorkOrderRejectionRemarry /
    WorkOrderOpSerialNbRejections / WorkOrderOpSerialNbSubAssemblies /
    WorkOrderOpSerialNbParameters, but it is dead code - not executed by the live
    proc.

    Before each clearLastOp call, the app independently runs the same
    MAX(WorkOrderOpSerialNbID) lookup (SigmaDataHandler.GetWorkorderOpsrialnumid
    convention) to capture the exact row about to be unlinked, plus the serial's raw
    WipStage at that moment, into this table. Because the proc recomputes the same
    MAX() query itself rather than trusting the passed-in ID, the app's capture and
    the proc's target are guaranteed to be the same row. Undo is then a deterministic
    replay - re-insert the captured row(s) with their ORIGINAL WorkOrderOpSerialNbID
    (via IDENTITY_INSERT; the NOT EXISTS guard makes this a no-op if the row was
    never actually removed, which is the normal case) and restore WipStage to the
    value captured at the first step of the batch (i.e. the state immediately before
    this batch's revert began).

    CORRECTION (Oct-2026): the live proc never deletes the row, so the re-insert above
    never fires - Undo now restores the unlinked row in place by UPDATE (see
    eSig_UndoStageRevertBatch). And leaving WorkOrderOpSerialNbSubAssemblies untouched
    was NOT harmless: those marriages stay matched by SubAssemblySerialNb, so a
    reverted unit's own sub-assemblies read "already linked" at re-stage-out. The form
    now releases them (Tbl_StageRevertUndoSubAssy.sql / eSig_StageRevertSubAssyRelease.sql).
    WorkOrderOpSerialNbRejections, BackendTraceabilityLinkSlnbs and Tbl_StageLabelPrint
    are still left untouched by clearLastOp. If eSig_ClearLastOperation is ever changed
    to run its commented-out delete/cascade path, this journal would need revisiting.
*/

IF OBJECT_ID('dbo.Tbl_StageRevertUndo', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_StageRevertUndo
    (
        UndoStepID              INT IDENTITY(1,1) NOT NULL,
        BatchID                 INT             NOT NULL,   -- one per "Revert Validated Rows" click
        SerialNumber            NVARCHAR(150)   NOT NULL,
        StepSeq                 INT             NOT NULL,   -- 1-based order this serial's steps were captured in, within the batch

        -- Snapshot of the WorkOrderOpSerialNbs row about to be removed by clearLastOp
        WorkOrderOpSerialNbID   INT             NOT NULL,
        WorkOrderOperationID    INT             NOT NULL,
        Operator                NVARCHAR(50)    NULL,
        OutDateTime             DATETIME        NULL,
        PassFail                NVARCHAR(1)     NULL,
        RejectCount             INT             NULL,
        Remarks                 NVARCHAR(100)   NULL,
        OriginalOutDateTime     DATETIME        NULL,

        -- Raw WorkOrderSerialNos.WipStage value for this serial BEFORE this step's
        -- clearLastOp call. Only the StepSeq=1 row's value is used on undo (the state
        -- before the whole batch touched this serial); later steps keep it for audit.
        WipStageBefore          NVARCHAR(200)   NULL,

        CreatedAt               DATETIME        NOT NULL CONSTRAINT DF_StageRevertUndo_CreatedAt DEFAULT (GETDATE()),
        CreatedBy               VARCHAR(50)     NOT NULL,

        IsUndone                BIT             NOT NULL CONSTRAINT DF_StageRevertUndo_IsUndone DEFAULT (0),
        UndoneAt                DATETIME        NULL,
        UndoneBy                VARCHAR(50)     NULL,

        CONSTRAINT PK_Tbl_StageRevertUndo PRIMARY KEY CLUSTERED (UndoStepID)
    );

    CREATE INDEX IX_StageRevertUndo_Batch
        ON dbo.Tbl_StageRevertUndo (BatchID, SerialNumber, StepSeq);
END
GO
