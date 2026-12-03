/*
    Stored procs for the Stage Revert (Bulk) undo journal.
    Run once against SigmaEms, after Tbl_StageRevertUndo.sql.

    Capture side (called by FrmStageRevertBulk.RevertOneRow, BEFORE each clearLastOp call):
        eSig_BeginStageRevertBatch     allocate a BatchID for this "Revert Validated Rows" click

    Replay side (called by the Undo / History dialog):
        eSig_UndoStageRevertBatch      restore the whole batch in one transaction
*/

IF OBJECT_ID('dbo.eSig_BeginStageRevertBatch', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_BeginStageRevertBatch;
GO
CREATE PROCEDURE dbo.eSig_BeginStageRevertBatch
    @BatchID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Serialise BatchID allocation so two approvers clicking Revert at once can't collide.
    -- No header row here (unlike Tbl_WoOperationChangeUndo) - a batch with zero captured
    -- steps simply never appears in GetStageRevertBatches, which is the correct outcome
    -- (nothing was actually reverted, so there is nothing to undo).
    BEGIN TRANSACTION;

        SELECT @BatchID = ISNULL(MAX(BatchID), 0) + 1
        FROM dbo.Tbl_StageRevertUndo WITH (TABLOCKX, HOLDLOCK);

    COMMIT TRANSACTION;
END
GO


IF OBJECT_ID('dbo.eSig_UndoStageRevertBatch', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_UndoStageRevertBatch;
GO
/*
    Replays one Stage Revert (Bulk) batch backwards, in a single transaction:
      1) Re-links every captured WorkOrderOpSerialNbs row for the batch. clearLastOp
         unlinks in place (WorkOrderOperationID = -1, SerialNumber + '(ULK)'), so the
         row still exists and is restored by UPDATE back to its captured values. The
         IDENTITY_INSERT re-insert is kept only for a row that was genuinely deleted.
         (Before Oct-2026 only the re-insert existed - it never fired, so Undo
         restored WipStage but left every booking unlinked.)
      2) Puts back the sub-assembly marriages released for the batch
         (Tbl_StageRevertUndoSubAssy, see eSig_StageRevertSubAssyRelease.sql).
      3) Restores each affected serial's WorkOrderSerialNos.WipStage to the value
         captured at that serial's first step in the batch (the state before this
         batch touched it).
      4) Marks every step in the batch as undone.

    Refuses (no changes) when undoing would corrupt the unit's history:
      - a serial in the batch has been booked (staged out) again since the revert -
        restoring would give it two bookings for the same stages;
      - a later, not-undone batch reverted the same serial - undo that one first;
      - a released sub-assembly has since been married to a live booking - putting
        the old marriage back would marry it twice.
*/
CREATE PROCEDURE dbo.eSig_UndoStageRevertBatch
    @BatchID    INT,
    @UndoneBy   VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Tbl_StageRevertUndo WHERE BatchID = @BatchID)
    BEGIN
        RAISERROR('Stage revert undo batch %d not found.', 16, 1, @BatchID);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Tbl_StageRevertUndo WHERE BatchID = @BatchID AND IsUndone = 1)
    BEGIN
        RAISERROR('Stage revert undo batch %d has already been undone.', 16, 1, @BatchID);
        RETURN;
    END

    DECLARE @Blocker NVARCHAR(500);

    -- Booked again since the revert: a live booking newer than the latest one captured.
    SELECT TOP 1 @Blocker = u.SerialNumber
    FROM (SELECT SerialNumber, MAX(WorkOrderOpSerialNbID) AS MaxCapturedID
          FROM dbo.Tbl_StageRevertUndo WHERE BatchID = @BatchID GROUP BY SerialNumber) u
    WHERE EXISTS (SELECT 1 FROM dbo.WorkOrderOpSerialNbs w
                  WHERE w.SerialNumber = u.SerialNumber AND w.WorkOrderOpSerialNbID > u.MaxCapturedID);
    IF @Blocker IS NOT NULL
    BEGIN
        RAISERROR('Cannot undo batch %d: serial %s has been staged out again since the revert. Revert it back first, then undo.', 16, 1, @BatchID, @Blocker);
        RETURN;
    END

    -- A later batch, still in force, reverted the same serial further.
    SELECT TOP 1 @Blocker = CAST(l.BatchID AS NVARCHAR(20)) + ' (' + l.SerialNumber + ')'
    FROM dbo.Tbl_StageRevertUndo l
    WHERE l.BatchID > @BatchID AND l.IsUndone = 0
      AND l.SerialNumber IN (SELECT SerialNumber FROM dbo.Tbl_StageRevertUndo WHERE BatchID = @BatchID);
    IF @Blocker IS NOT NULL
    BEGIN
        RAISERROR('Cannot undo batch %d: later batch %s reverted the same serial. Undo that batch first.', 16, 1, @BatchID, @Blocker);
        RETURN;
    END

    -- A released sub-assembly has been married again to a live booking.
    SELECT TOP 1 @Blocker = j.SubAssemblySerialNbBefore
    FROM dbo.Tbl_StageRevertUndoSubAssy j
    WHERE j.BatchID = @BatchID
      AND j.WorkOrderOpSerialNbID IN (SELECT WorkOrderOpSerialNbID FROM dbo.Tbl_StageRevertUndo WHERE BatchID = @BatchID)
      AND EXISTS (SELECT 1 FROM dbo.WorkOrderOpSerialNbSubAssemblies sa
                  INNER JOIN dbo.WorkOrderOpSerialNbs s ON s.WorkOrderOpSerialNbID = sa.WorkOrderOpSerialNbID
                  WHERE sa.SubAssemblySerialNb = j.SubAssemblySerialNbBefore AND s.WorkOrderOperationID <> -1);
    IF @Blocker IS NOT NULL
    BEGIN
        RAISERROR('Cannot undo batch %d: sub-assembly %s is now married to a live booking.', 16, 1, @BatchID, @Blocker);
        RETURN;
    END

    BEGIN TRANSACTION;

        UPDATE w
        SET w.WorkOrderOperationID = u.WorkOrderOperationID,
            w.SerialNumber = u.SerialNumber
        FROM dbo.WorkOrderOpSerialNbs w
        INNER JOIN dbo.Tbl_StageRevertUndo u ON u.WorkOrderOpSerialNbID = w.WorkOrderOpSerialNbID
        WHERE u.BatchID = @BatchID
          AND w.WorkOrderOperationID = -1
          AND w.SerialNumber = u.SerialNumber + '(ULK)';

        -- Only where the parent booking is live again. The release proc also sweeps up
        -- marriages left on bookings unlinked by EARLIER reverts / Clear Last Operation;
        -- those parents stay unlinked after this undo, so their marriages stay released.
        UPDATE sa
        SET sa.SubAssemblySerialNb = j.SubAssemblySerialNbBefore
        FROM dbo.WorkOrderOpSerialNbSubAssemblies sa
        INNER JOIN dbo.Tbl_StageRevertUndoSubAssy j ON j.WoOpSlNbSubAssyID = sa.WoOpSlNbSubAssyID
        INNER JOIN dbo.WorkOrderOpSerialNbs s ON s.WorkOrderOpSerialNbID = sa.WorkOrderOpSerialNbID
        WHERE j.BatchID = @BatchID
          AND s.WorkOrderOperationID <> -1
          AND sa.SubAssemblySerialNb = j.SubAssemblySerialNbBefore + '(ULK)';

        SET IDENTITY_INSERT dbo.WorkOrderOpSerialNbs ON;

        INSERT INTO dbo.WorkOrderOpSerialNbs
            (WorkOrderOpSerialNbID, WorkOrderOperationID, SerialNumber, Operator, OutDateTime, PassFail, RejectCount, Remarks, OriginalOutDateTime)
        SELECT
            u.WorkOrderOpSerialNbID, u.WorkOrderOperationID, u.SerialNumber, u.Operator, u.OutDateTime, u.PassFail, u.RejectCount, u.Remarks, u.OriginalOutDateTime
        FROM dbo.Tbl_StageRevertUndo u
        WHERE u.BatchID = @BatchID
          AND NOT EXISTS (SELECT 1 FROM dbo.WorkOrderOpSerialNbs w WHERE w.WorkOrderOpSerialNbID = u.WorkOrderOpSerialNbID);
            -- Defensive NOT EXISTS: should never match in the normal flow (a deleted
            -- IDENTITY value is never reissued), but guards against a double-run.

        SET IDENTITY_INSERT dbo.WorkOrderOpSerialNbs OFF;

        UPDATE ws
        SET ws.WipStage = firstStep.WipStageBefore
        FROM dbo.WorkOrderSerialNos ws
        INNER JOIN (
            SELECT SerialNumber, WipStageBefore,
                   ROW_NUMBER() OVER (PARTITION BY SerialNumber ORDER BY StepSeq ASC) AS rn
            FROM dbo.Tbl_StageRevertUndo
            WHERE BatchID = @BatchID
        ) firstStep ON firstStep.SerialNumber = ws.SerialNumber AND firstStep.rn = 1
        WHERE firstStep.WipStageBefore IS NOT NULL;

        UPDATE dbo.Tbl_StageRevertUndo
        SET IsUndone = 1, UndoneAt = GETDATE(), UndoneBy = @UndoneBy
        WHERE BatchID = @BatchID;

    COMMIT TRANSACTION;
END
GO
