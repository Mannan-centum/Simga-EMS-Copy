-- One-time DDL for the RMA Tracker detail page (FrmRmaInwardingDetail).
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- RoutingCompletionDatetimeStamp records when the Routing completion tick was made, exactly
-- as DemandloadingDatetimeStamp already does for Demand loading. The form writes it from the
-- workstation clock at the moment the box is ticked (matching the Demand loading stamp), and
-- clears it back to NULL when the tick is removed, so the stamp can never outlive its flag.
--
-- Guarded so it is safe to re-run: adds the column only when it is missing. Rows already
-- carrying Routingcompletion = 'Yes' keep NULL - the moment they were ticked was never
-- recorded, so NULL is the honest value rather than a back-filled guess.

IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.RMA_TrackerDetails')
                 AND name = 'RoutingCompletionDatetimeStamp')
BEGIN
    ALTER TABLE dbo.RMA_TrackerDetails ADD RoutingCompletionDatetimeStamp DATETIME NULL;
    PRINT 'RMA_TrackerDetails.RoutingCompletionDatetimeStamp added.';
END
ELSE
BEGIN
    PRINT 'RMA_TrackerDetails.RoutingCompletionDatetimeStamp already exists - nothing to do.';
END
GO
