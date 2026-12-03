-- Linking stored procedure for backend traceability.
-- Run once against the SigmaEms database (CTMDB\SigmaEms) with ALTER (the proc already exists).
--
-- FIX 1 (earlier): the WHERE clause matched components with  B.OperationName LIKE '%' + @Stage + '%',
-- a substring match. Staging out at the generic "HAND LOADING" stage therefore also linked
-- components whose BOM operation is "HAND LOADING 1" (since 'HAND LOADING 1' LIKE
-- '%HAND LOADING%'), inflating BackendTraceabilityLinkSlnbs and falsely exhausting reels.
-- The corrected predicate mirrors SigmaDataHandler.islinkingrequired(): it normalises the
-- comma-joined OperationName list and matches a COMPLETE element, so @Stage = 'HAND LOADING'
-- matches only an operation named exactly 'HAND LOADING' and never 'HAND LOADING 1'.
--
-- FIX 2 (this change, 2026-09-21): reel selection was MAX(WorkOrderBackEndPartID) - "the most
-- recently ADDED reel row for this component, as of the instant of stage-out". That is a guess,
-- not a fact: the moment a second reel was loaded in FrmBackEndTrace, every subsequent board
-- linked to it even though the first reel still had stock and was the one physically feeding
-- the bench. Boards were therefore recorded against a date code they could not have been built
-- from, which is what customers raised.
--
-- Reels are now consumed FIFO: a board links to the OLDEST reel of that component that still
-- has boards left, and moves to the next only once the earlier one is used up. Loading a new
-- reel early is harmless - it is simply ignored until it is actually needed.
--
-- Remaining capacity is  LoadedQty - (distinct linked serials * Quantity-per-board).
-- A reel with Quantity = 0 or a NULL LoadedQty counts as HAVING room: no meaningful ceiling
-- can be computed for it, and treating an unknown as "full" would skip past a reel that is
-- genuinely in use. Consumables are routinely recorded that way.
--
-- If every reel of a component is full, it falls back to the newest reel - the old MAX()
-- behaviour - so the proc never silently declines to link a board. In practice that should not
-- be reached, because FrmStageOut's exhaustedCpns check blocks stage-out before calling this
-- when a component's pool is spent.
--
-- ROLLBACK: sql/esig_LinkNewBackendTraceForSerialNumber_ROLLBACK.sql restores the previous
-- (MAX) definition. Neither version modifies rows already in BackendTraceabilityLinkSlnbs;
-- only links written afterwards are affected.
--
-- KNOWN, NOT ADDRESSED HERE: the duplicate guard below is keyed on
-- (WorkOrderOperationID, SerialNumber), not (ComponentPartNb, SerialNumber). A component whose
-- ProductBom.OperationName lists several backend stages is therefore still linked once per
-- stage, which is the other half of the multi-date-code defect.

USE [SigmaEms];
GO
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

ALTER PROCEDURE [dbo].[esig_LinkNewBackendTraceForSerialNumber]
     @serialNumber AS NVARCHAR(100),
     @Stage        AS NVARCHAR(100),
     @WOID         AS INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @workorderoperationId AS INT =
        (SELECT WorkOrderOperationID FROM WorkOrderOperations
         WHERE WorkOrderID = @WOID AND Stage = @Stage);

    DECLARE @islinked AS INT =
        (SELECT COUNT(WorkOrderOperationID) FROM BackendTraceabilityLinkSlnbs
         WHERE WorkOrderOperationID = @workorderoperationId AND SerialNumber = @serialNumber);

    IF @islinked = 0
    BEGIN
        ;WITH reels AS
        (
            SELECT A.WorkOrderBackEndPartID,
                   A.ComponentPartNb,
                   CASE WHEN ISNULL(A.Quantity, 0) = 0 OR A.LoadedQty IS NULL THEN 1
                        WHEN c.Boards * A.Quantity < A.LoadedQty             THEN 1
                        ELSE 0 END AS HasRoom
            FROM WorkOrderBackEndTrace A
            CROSS APPLY (SELECT COUNT(DISTINCT L.SerialNumber) AS Boards
                         FROM BackendTraceabilityLinkSlnbs L
                         WHERE L.WorkOrderBackEndPartID = A.WorkOrderBackEndPartID) c
            WHERE A.WorkOrderID = @WOID
              AND EXISTS (SELECT 1
                          FROM ProductBom B
                          WHERE B.ComponentPartNb = A.ComponentPartNb
                            AND B.ProductID = (SELECT ProductID FROM WorkOrder WHERE WorkOrderID = @WOID)
                            -- exact list-element match: 'HAND LOADING' will NOT match 'HAND LOADING 1'
                            AND ',' + REPLACE(REPLACE(B.OperationName, ', ', ','), ' ,', ',') + ','
                                LIKE '%,' + LTRIM(RTRIM(@Stage)) + ',%')
        ),
        ranked AS
        (
            SELECT WorkOrderBackEndPartID,
                   ComponentPartNb,
                   ROW_NUMBER() OVER (
                       PARTITION BY ComponentPartNb
                       ORDER BY CASE WHEN HasRoom = 1 THEN 0 ELSE 1 END,               -- reels with stock first
                                CASE WHEN HasRoom = 1 THEN WorkOrderBackEndPartID END, -- oldest of those (FIFO)
                                WorkOrderBackEndPartID DESC                            -- all full: newest, as before
                   ) AS rn
            FROM reels
        )
        INSERT INTO BackendTraceabilityLinkSlnbs (WorkOrderBackEndPartID, WorkOrderOperationID, SerialNumber)
        SELECT WorkOrderBackEndPartID, @workorderoperationId, @serialNumber
        FROM ranked
        WHERE rn = 1;
    END
END
GO
