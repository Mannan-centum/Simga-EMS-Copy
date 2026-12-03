/* =====================================================================
   Face Auth - Stage Rules admin screen (FrmFaceAuthStageRules)

   Access to the screen is gated in FrmSigmaEmsMain.treeSigma_AfterSelect
   (node "NodeFaceAuthStageRules") on role Sig_FaceAuthAdmin OR Sig_Admin.

   Roles are stored as a comma-separated list in Login.AccessibleRoles.
   There is NO new table for this feature - the screen manages the existing
   Tbl_ProgramSpecifics rows:
       ProgramName='FrmStageOut', MethodName='EnableFaceAuth',
       SpecificValue=<project>, SpecificConditions=<stage name, no op-seq prefix>

   Run this ONCE per person who should be allowed to manage face-auth stages.
   Replace the @UserName value with the person's Sigma login (e.g. 'E12345').
   Re-running is safe - it will not duplicate the role.
   ===================================================================== */

DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';   -- e.g. 'E12345'

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = ''
                THEN 'Sig_FaceAuthAdmin'
            WHEN CHARINDEX('Sig_FaceAuthAdmin', AccessibleRoles) >= 1
                THEN AccessibleRoles                      -- already granted
            ELSE AccessibleRoles + ',Sig_FaceAuthAdmin'
        END
WHERE UserName = @UserName;

-- Verify:
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName;

/* To REVOKE from a person (optional):
UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
    LTRIM(RTRIM(REPLACE(',' + AccessibleRoles + ',', ',Sig_FaceAuthAdmin,', ',')))
WHERE UserName = @UserName;
-- (then clean any stray leading/trailing commas if your data has them)
*/
