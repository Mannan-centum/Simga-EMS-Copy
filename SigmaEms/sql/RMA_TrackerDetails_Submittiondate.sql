-- One-time DDL for the RMA Tracker feature (FrmRmaTracker / FrmRmaInwardingEntry).
-- Run once against the SigmaEms database (CTMDB\SigmaEms).
--
-- Submittiondate records when the RMA was submitted from the detail page (FrmRmaInwardingDetail),
-- as opposed to Recivedate, which is the receive date the operator picks and is routinely
-- back-dated. It is stamped by StampRmaSubmissionDate with GETDATE() (server clock, not the
-- workstation's), written once - the UPDATE ignores a record that already carries a stamp.
--
-- It is also the detail page's lock: NULL means the RMA is still open (scanning, corrections
-- to Recive date / ERO No / BOE and the per-row Closed date / Inward date, Save as Draft and
-- Submit are all available); non-NULL freezes the page. Creating an inwarding record leaves
-- it NULL on purpose.
--
-- Guarded so it is safe to re-run: adds the column only when it is missing. Existing rows
-- keep NULL, which reads as "still open" - correct for rows that were never submitted through
-- this flow, and it keeps them editable rather than locking history nobody can unlock.

IF NOT EXISTS (SELECT 1 FROM sys.columns
               WHERE object_id = OBJECT_ID('dbo.RMA_TrackerDetails')
                 AND name = 'Submittiondate')
BEGIN
    ALTER TABLE dbo.RMA_TrackerDetails ADD Submittiondate DATETIME NULL;
    PRINT 'RMA_TrackerDetails.Submittiondate added.';
END
ELSE
BEGIN
    PRINT 'RMA_TrackerDetails.Submittiondate already exists - nothing to do.';
END
GO
