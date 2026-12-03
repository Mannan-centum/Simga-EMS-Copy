/*
    Tbl_StageRevertUndoSubAssy - sub-assembly marriages released by FrmStageRevertBulk.

    Run once against SigmaEms, after Tbl_StageRevertUndo.sql. Production DDL is not
    applied from code. Then run eSig_StageRevertSubAssyRelease.sql and re-run
    eSig_StageRevertUndo.sql (its Undo proc reads this table).

    WHY THIS EXISTS
    ---------------
    eSig_ClearLastOperation unlinks a booking in place (WorkOrderOperationID = -1,
    SerialNumber + '(ULK)') but leaves its WorkOrderOpSerialNbSubAssemblies rows alone.
    isSubAssySlNbAlreadyExist matches on SubAssemblySerialNb alone, so after a revert
    the unit's own sub-assemblies stay "already linked" - to the dead booking - and the
    unit cannot be staged out again at the marriage stage (LM2853-A93171-002, batch 47,
    Oct-2026). The proc's old delete method removed these rows; the in-place unlink
    dropped that step.

    The revert form now releases them the same way the parent is released: suffix
    SubAssemblySerialNb with '(ULK)' (history kept, no delete). Each released row is
    journalled here under the revert BatchID so eSig_UndoStageRevertBatch can put the
    original value back.
*/

IF OBJECT_ID('dbo.Tbl_StageRevertUndoSubAssy', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tbl_StageRevertUndoSubAssy
    (
        UndoSubAssyID               INT IDENTITY(1,1) NOT NULL,
        BatchID                     INT             NOT NULL,
        SerialNumber                NVARCHAR(150)   NOT NULL,   -- parent serial (no '(ULK)')
        WoOpSlNbSubAssyID           INT             NOT NULL,
        WorkOrderOpSerialNbID       INT             NOT NULL,
        SubAssemblyProductCode      NVARCHAR(500)   NOT NULL,
        SubAssemblySerialNbBefore   NVARCHAR(500)   NOT NULL,   -- value before the '(ULK)' suffix
        CreatedAt                   DATETIME        NOT NULL CONSTRAINT DF_StageRevertUndoSubAssy_CreatedAt DEFAULT (GETDATE()),

        CONSTRAINT PK_Tbl_StageRevertUndoSubAssy PRIMARY KEY CLUSTERED (UndoSubAssyID)
    );

    CREATE INDEX IX_StageRevertUndoSubAssy_Batch
        ON dbo.Tbl_StageRevertUndoSubAssy (BatchID);
END
GO
