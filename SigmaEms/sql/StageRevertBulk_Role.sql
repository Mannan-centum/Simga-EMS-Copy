/* =====================================================================
   Stage Revert Request screen (FrmStageRevertBulk)

   ANY Sigma user can open this screen and submit a revert request - there is no
   role check on opening it. This role controls two things instead:
     1) Whether a user appears in the "Assign to approver" dropdown submitters pick
        from (SigmaDataHandler.GetStageRevertApprovers).
     2) Whether the "Pending Approvals" tab appears at all for that user, and
        therefore whether they can actually validate/revert/reject a request.
   Sig_Admin additionally sees every pending/in-progress request (not just ones
   assigned to them), for oversight / reassignment if the named approver is out.

   Roles are stored as a comma-separated list in Login.AccessibleRoles.
   Reverts are performed through the existing eSig_ClearLastOperation proc (via
   SigmaDataHandler.clearLastOp), one stage at a time, and are logged to the
   existing BlockedUnblockedSerialNumbers table with Action='STAGE REVERT BULK'.
   Requests themselves live in Tbl_StageRevertRequest / Tbl_StageRevertRequestRow
   (see sql/Tbl_StageRevertRequest.sql).

   Run this ONCE per person who should be allowed to bulk-revert stages
   (quality approvers only - this moves live production WIP data).
   Replace the @UserName value with the person's Sigma login (e.g. 'E12345').
   Re-running is safe - it will not duplicate the role.
   ===================================================================== */

DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';   -- e.g. 'E12345'

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = ''
                THEN 'Sig_QualityRevertApproval'
            WHEN CHARINDEX('Sig_QualityRevertApproval', AccessibleRoles) >= 1
                THEN AccessibleRoles                      -- already granted
            ELSE AccessibleRoles + ',Sig_QualityRevertApproval'
        END
WHERE UserName = @UserName;

-- Verify:
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName;

/* To REVOKE from a person (optional):
UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
    LTRIM(RTRIM(REPLACE(',' + AccessibleRoles + ',', ',Sig_QualityRevertApproval,', ',')))
WHERE UserName = @UserName;
-- (then clean any stray leading/trailing commas if your data has them)
*/
