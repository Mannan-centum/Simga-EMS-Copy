/* =====================================================================
   Backend Traceability - Manual Linking screen (FrmBackendTraceManualLink)

   Repairs work orders built BEFORE per-serial backend linking existed. Those work
   orders have reels in WorkOrderBackEndTrace but nothing in
   BackendTraceabilityLinkSlnbs, because either Products.BackendTrace was off or every
   ProductBom.OperationName was blank - so the INNER JOIN inside
   esig_LinkNewBackendTraceForSerialNumber could never match and it silently wrote no
   rows. The customer-visible SSRS report ("Backend Traceability") is work-order
   scoped, so looking up one serial returns EVERY reel on the work order - which is why
   a single board appears to carry two or three date codes.

   Anyone may OPEN the screen (it is read-only without this role) so that quality can
   inspect what a work order is linked to. This role controls whether the two
   write actions are enabled:
     1) Create Baseline Links       - one link per (serial, CPN)
     2) Assign Selected Serials     - move exceptions onto the reel they came from

   Grant sparingly. This writes traceability data that is later shown to customers,
   and BackendTraceabilityLinkSlnbs has no provenance columns of its own - a manual
   link is indistinguishable from a scanned one inside that table. Every action is
   therefore logged to BlockedUnblockedSerialNumbers with
   Action='BACKEND TRACE BASELINE LINK' or 'BACKEND TRACE MANUAL LINK', which is the
   only audit trail of who asserted what. Sig_Admin also has access.

   Roles are stored as a comma-separated list in Login.AccessibleRoles.

   Run this ONCE per person who should be allowed to link backend traceability
   manually. Replace @UserName with the person's Sigma login (e.g. 'E12345').
   Re-running is safe - it will not duplicate the role.
   ===================================================================== */

DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';   -- e.g. 'E12345'

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = ''
                THEN 'Sig_BackendTraceLink'
            WHEN CHARINDEX('Sig_BackendTraceLink', AccessibleRoles) >= 1
                THEN AccessibleRoles                      -- already granted
            ELSE AccessibleRoles + ',Sig_BackendTraceLink'
        END
WHERE UserName = @UserName;

-- Verify:
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName;
