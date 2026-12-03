/*
    Stored procs for the Work Order Operation Change undo journal.
    Run once against SigmaEms, after Tbl_WoOperationChangeUndo.sql.

    Capture side (called by FormWorkOrderOperationChange.BtnConfirm_Click, BEFORE it mutates):
        eSig_BeginOperationChangeUndo      allocate a BatchID for this Confirm click
        eSig_CaptureOperationChangeUndo    snapshot one operation + its bookings + WipStages
        eSig_CaptureAddedOperations        record the operation rows the change inserted

    Replay side (called by revert_Click):
        eSig_RevertOperationChange         restore the whole batch in one transaction
*/

IF OBJECT_ID('dbo.eSig_BeginOperationChangeUndo', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_BeginOperationChangeUndo;
GO
CREATE PROCEDURE dbo.eSig_BeginOperationChangeUndo
    @WorkOrderID INT,
    @ChangedBy   VARCHAR(50),
    @BatchID     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    -- Serialise BatchID allocation so two operators clicking Confirm at once can't collide.
    BEGIN TRANSACTION;

        SELECT @BatchID = ISNULL(MAX(BatchID), 0) + 1
        FROM dbo.Tbl_WoOperationChangeUndo WITH (TABLOCKX, HOLDLOCK);

        -- Header row: guarantees the batch exists even if the change touches nothing.
        INSERT INTO dbo.Tbl_WoOperationChangeUndo
            (BatchID, WorkOrderID, RowType, ChangedBy, ChangedAt)
        VALUES
            (@BatchID, @WorkOrderID, 'HEADER', @ChangedBy, GETDATE());

    COMMIT TRANSACTION;
END
GO


IF OBJECT_ID('dbo.eSig_CaptureOperationChangeUndo', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_CaptureOperationChangeUndo;
GO
/*
    Snapshots everything eSig_MoveOperationsToDummyWorkOrder and
    eSig_UnLinkOperationFromStageBooking are about to destroy for ONE operation.
    Must be called before those two procs, with the same arguments.
*/
CREATE PROCEDURE dbo.eSig_CaptureOperationChangeUndo
    @BatchID                INT,
    @WorkOrderOperationID   INT,
    @changeWipStageAlsoFor  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @WorkOrderID INT, @ChangedBy VARCHAR(50);

    SELECT TOP 1 @WorkOrderID = WorkOrderID, @ChangedBy = ChangedBy
    FROM dbo.Tbl_WoOperationChangeUndo
    WHERE BatchID = @BatchID AND RowType = 'HEADER';

    IF @WorkOrderID IS NULL
    BEGIN
        RAISERROR('Undo batch %d does not exist. Call eSig_BeginOperationChangeUndo first.', 16, 1, @BatchID);
        RETURN;
    END

    -- 1. The operation row and the WorkOrderID it is about to be moved off.
    INSERT INTO dbo.Tbl_WoOperationChangeUndo
        (BatchID, WorkOrderID, RowType, OperationID, OldWorkOrderID, ChangedBy, ChangedAt)
    SELECT @BatchID, @WorkOrderID, 'OPMOVED', w.WorkOrderOperationID, w.WorkOrderID, @ChangedBy, GETDATE()
    FROM dbo.WorkOrderOperations w
    WHERE w.WorkOrderOperationID = @WorkOrderOperationID;

    -- 2. Every stage-out row about to be nulled to -1 and suffixed '(ULK)'.
    --    This is the mapping the old revert had to guess at.
    INSERT INTO dbo.Tbl_WoOperationChangeUndo
        (BatchID, WorkOrderID, RowType, OperationID, OpSerialNbID, SerialNumber, ChangedBy, ChangedAt)
    SELECT @BatchID, @WorkOrderID, 'BOOKING', o.WorkOrderOperationID, o.WorkOrderOpSerialNbID,
           o.SerialNumber, @ChangedBy, GETDATE()
    FROM dbo.WorkOrderOpSerialNbs o
    WHERE o.WorkOrderOperationID = @WorkOrderOperationID;

    -- 3. WipStage for every serial the unlink is about to overwrite. Same predicate as
    --    eSig_UnLinkOperationFromStageBooking, so the two stay in step. Captured once per
    --    batch per serial — the first capture is the pre-change value.
    INSERT INTO dbo.Tbl_WoOperationChangeUndo
        (BatchID, WorkOrderID, RowType, SerialNumber, WipStage, WipStageGroup, ChangedBy, ChangedAt)
    SELECT @BatchID, @WorkOrderID, 'WIPSTAGE', s.SerialNumber, s.WipStage, s.WipStageGroup,
           @ChangedBy, GETDATE()
    FROM dbo.WorkOrderSerialNos s
    WHERE s.SerialNumber IN (
              SELECT o.SerialNumber
              FROM dbo.WorkOrderOpSerialNbs o
              WHERE o.WorkOrderOperationID = @WorkOrderOperationID
                 OR o.WorkOrderOperationID = @changeWipStageAlsoFor
          )
      AND NOT EXISTS (
              SELECT 1 FROM dbo.Tbl_WoOperationChangeUndo u
              WHERE u.BatchID = @BatchID AND u.RowType = 'WIPSTAGE'
                AND u.SerialNumber = s.SerialNumber
          );
END
GO


IF OBJECT_ID('dbo.eSig_CaptureAddedOperations', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_CaptureAddedOperations;
GO
/*
    Records the operation rows eSig_ChangeWorkOrderOperations inserted. Call it after that
    proc, passing the MAX(WorkOrderOperationID) observed for the WO beforehand.
*/
CREATE PROCEDURE dbo.eSig_CaptureAddedOperations
    @BatchID        INT,
    @WorkOrderID    INT,
    @MaxOpIdBefore  INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ChangedBy VARCHAR(50);

    SELECT TOP 1 @ChangedBy = ChangedBy
    FROM dbo.Tbl_WoOperationChangeUndo
    WHERE BatchID = @BatchID AND RowType = 'HEADER';

    INSERT INTO dbo.Tbl_WoOperationChangeUndo
        (BatchID, WorkOrderID, RowType, OperationID, ChangedBy, ChangedAt)
    SELECT @BatchID, @WorkOrderID, 'OPADDED', w.WorkOrderOperationID, @ChangedBy, GETDATE()
    FROM dbo.WorkOrderOperations w
    WHERE w.WorkOrderID = @WorkOrderID
      AND w.WorkOrderOperationID > @MaxOpIdBefore;
END
GO


IF OBJECT_ID('dbo.eSig_RevertOperationChange', 'P') IS NOT NULL
    DROP PROCEDURE dbo.eSig_RevertOperationChange;
GO
/*
    Replays one Confirm batch backwards, in a single transaction.

    Bookings made against the NEW routing after the change are NOT deleted. Each is
    re-pointed to the restored operation row for the same OperationName. Where no such
    stage exists in the restored routing (i.e. the change had added a brand-new stage,
    and someone scanned it before the revert), the added operation row is parked on the
    dummy WO with its bookings intact rather than deleted, so the scan record survives.

    @ReMappedBookings / @ParkedOperations report what happened so the caller can tell the
    operator instead of silently swallowing it.
*/
CREATE PROCEDURE dbo.eSig_RevertOperationChange
    @BatchID            INT,
    @RevertedBy         VARCHAR(50),
    @DummyWorkOrderID   INT,
    @ReMappedBookings   INT OUTPUT,
    @ParkedOperations   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @ReMappedBookings = 0;
    SET @ParkedOperations = 0;

    DECLARE @WorkOrderID INT;

    SELECT TOP 1 @WorkOrderID = WorkOrderID
    FROM dbo.Tbl_WoOperationChangeUndo
    WHERE BatchID = @BatchID AND RowType = 'HEADER';

    IF @WorkOrderID IS NULL
    BEGIN
        RAISERROR('Undo batch %d not found.', 16, 1, @BatchID);
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.Tbl_WoOperationChangeUndo
               WHERE BatchID = @BatchID AND RevertedAt IS NOT NULL)
    BEGIN
        RAISERROR('Undo batch %d has already been reverted.', 16, 1, @BatchID);
        RETURN;
    END

    BEGIN TRANSACTION;

        -- 1. Put the parked operations back on the work order.
        UPDATE w
        SET w.WorkOrderID = u.OldWorkOrderID
        FROM dbo.WorkOrderOperations w
        INNER JOIN dbo.Tbl_WoOperationChangeUndo u
                ON u.OperationID = w.WorkOrderOperationID
        WHERE u.BatchID = @BatchID AND u.RowType = 'OPMOVED';

        -- 2. Carry any post-change stage-outs across to the restored row for the same stage.
        UPDATE o
        SET o.WorkOrderOperationID = m.RestoredOperationID
        FROM dbo.WorkOrderOpSerialNbs o
        INNER JOIN (
            SELECT added.OperationID AS AddedOperationID,
                   MIN(restored.WorkOrderOperationID) AS RestoredOperationID
            FROM dbo.Tbl_WoOperationChangeUndo added
            INNER JOIN dbo.WorkOrderOperations addedOp
                    ON addedOp.WorkOrderOperationID = added.OperationID
            INNER JOIN dbo.Tbl_WoOperationChangeUndo movedU
                    ON movedU.BatchID = added.BatchID AND movedU.RowType = 'OPMOVED'
            INNER JOIN dbo.WorkOrderOperations restored
                    ON restored.WorkOrderOperationID = movedU.OperationID
                   AND restored.OperationName = addedOp.OperationName
            WHERE added.BatchID = @BatchID AND added.RowType = 'OPADDED'
            GROUP BY added.OperationID
        ) m ON m.AddedOperationID = o.WorkOrderOperationID;

        SET @ReMappedBookings = @@ROWCOUNT;

        -- 3. Park added operations that still hold bookings — a stage that exists only in the
        --    new routing. Deleting them would destroy a real scan record.
        UPDATE w
        SET w.WorkOrderID = @DummyWorkOrderID
        FROM dbo.WorkOrderOperations w
        INNER JOIN dbo.Tbl_WoOperationChangeUndo u
                ON u.OperationID = w.WorkOrderOperationID
        WHERE u.BatchID = @BatchID AND u.RowType = 'OPADDED'
          AND EXISTS (SELECT 1 FROM dbo.WorkOrderOpSerialNbs o
                      WHERE o.WorkOrderOperationID = w.WorkOrderOperationID);

        SET @ParkedOperations = @@ROWCOUNT;

        -- 4. Drop the added operations that carry no bookings.
        DELETE w
        FROM dbo.WorkOrderOperations w
        INNER JOIN dbo.Tbl_WoOperationChangeUndo u
                ON u.OperationID = w.WorkOrderOperationID
        WHERE u.BatchID = @BatchID AND u.RowType = 'OPADDED'
          AND NOT EXISTS (SELECT 1 FROM dbo.WorkOrderOpSerialNbs o
                          WHERE o.WorkOrderOperationID = w.WorkOrderOperationID);

        -- 5. Relink the unlinked stage-outs and strip the '(ULK)' suffix. Exact recorded
        --    values — no positional pairing, so reworks and skipped stages are irrelevant.
        UPDATE o
        SET o.WorkOrderOperationID = u.OperationID,
            o.SerialNumber         = u.SerialNumber
        FROM dbo.WorkOrderOpSerialNbs o
        INNER JOIN dbo.Tbl_WoOperationChangeUndo u
                ON u.OpSerialNbID = o.WorkOrderOpSerialNbID
        WHERE u.BatchID = @BatchID AND u.RowType = 'BOOKING';

        -- 6. Restore WipStage.
        UPDATE s
        SET s.WipStage      = u.WipStage,
            s.WipStageGroup = u.WipStageGroup
        FROM dbo.WorkOrderSerialNos s
        INNER JOIN dbo.Tbl_WoOperationChangeUndo u
                ON u.SerialNumber = s.SerialNumber
        WHERE u.BatchID = @BatchID AND u.RowType = 'WIPSTAGE'
          AND s.WorkOrderID = @WorkOrderID;

        -- 7. Stamp the batch so it can't be replayed twice.
        UPDATE dbo.Tbl_WoOperationChangeUndo
        SET RevertedBy = @RevertedBy,
            RevertedAt = GETDATE()
        WHERE BatchID = @BatchID;

    COMMIT TRANSACTION;
END
GO
