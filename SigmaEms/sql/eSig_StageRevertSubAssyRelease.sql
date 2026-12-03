/*
    eSig_ReleaseStageRevertSubAssemblies - releases the sub-assembly marriages of a
    serial's unlinked ('(ULK)') bookings. Called by FrmStageRevertBulk.RevertOneRow
    after clearLastOp. Run once against SigmaEms, after Tbl_StageRevertUndoSubAssy.sql.

    - Only rows whose parent booking is already unlinked (WorkOrderOperationID = -1 and
      SerialNumber = @SerialNumber + '(ULK)') are touched; a live booking's marriages
      never are.
    - Idempotent: rows already suffixed are skipped, so a retry after a partial run
      (or a later revert of the same unit) picks up whatever is still left.
    - Journal insert and suffix happen in one transaction - a marriage is never
      released without its undo record.

    Returns the number of marriages released as a single-row result (ReleasedCount).
*/

IF OBJECT_ID('dbo.eSig_ReleaseStageRevertSubAssemblies', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_ReleaseStageRevertSubAssemblies;
GO
CREATE PROCEDURE dbo.eSig_ReleaseStageRevertSubAssemblies
    @BatchID        INT,
    @SerialNumber   NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Released TABLE (WoOpSlNbSubAssyID INT PRIMARY KEY);

    BEGIN TRANSACTION;

        INSERT INTO dbo.Tbl_StageRevertUndoSubAssy
            (BatchID, SerialNumber, WoOpSlNbSubAssyID, WorkOrderOpSerialNbID, SubAssemblyProductCode, SubAssemblySerialNbBefore)
        OUTPUT inserted.WoOpSlNbSubAssyID INTO @Released
        SELECT @BatchID, @SerialNumber, sa.WoOpSlNbSubAssyID, sa.WorkOrderOpSerialNbID, sa.SubAssemblyProductCode, sa.SubAssemblySerialNb
        FROM dbo.WorkOrderOpSerialNbSubAssemblies sa WITH (UPDLOCK)
        INNER JOIN dbo.WorkOrderOpSerialNbs s ON s.WorkOrderOpSerialNbID = sa.WorkOrderOpSerialNbID
        WHERE s.SerialNumber = @SerialNumber + '(ULK)'
          AND s.WorkOrderOperationID = -1
          AND sa.SubAssemblySerialNb NOT LIKE '%(ULK)';

        UPDATE sa
        SET sa.SubAssemblySerialNb = sa.SubAssemblySerialNb + '(ULK)'
        FROM dbo.WorkOrderOpSerialNbSubAssemblies sa
        INNER JOIN @Released r ON r.WoOpSlNbSubAssyID = sa.WoOpSlNbSubAssyID;

    COMMIT TRANSACTION;

    SELECT COUNT(*) AS ReleasedCount FROM @Released;
END
GO
