/* =====================================================================
   Serial Number Short Close - Planning mode (SerialNumberShortClose)

   Sig_PlanningShortClose lets Planning short close serial numbers whose current
   WipStage is one of these stages (by name, any op-seq number):
     KITTING, KIT IDENTIFICATION, PCBA TRACKING LABEL PLACEMENT,
     PCBA LASER ETCHING, STAGE IN
   (STAGE IN TOP/BOT, BACK END / BOX BUILD STAGE IN and (Scrap) stages do not qualify.)
   If any serial in the uploaded file is past these stages, the whole file is
   rejected and those serials are listed - nothing is closed.

   Users holding Sig_SLShortClose keep the unrestricted short close.
   Planning closes are audited in BlockedUnblockedSerialNumbers with
   Action = 'PLANNING SHORT CLOSE'.

   Roles are stored as a comma-separated list in Login.AccessibleRoles.
   Re-running is safe - nothing is duplicated.
   ===================================================================== */

-- 1) Register the role once, so it can be granted from FrmUserPermissions.
IF NOT EXISTS (SELECT 1 FROM [SigmaEms].[dbo].[LoginRolesMasterList] WHERE RoleName = 'Sig_PlanningShortClose')
    INSERT INTO [SigmaEms].[dbo].[LoginRolesMasterList] (RoleName, RoleDescription, RoleRemarks)
    VALUES ('Sig_PlanningShortClose',
            'Serial Number Short Close - Planning',
            'Short close only serials at KITTING / KIT IDENTIFICATION / PCBA TRACKING LABEL PLACEMENT / PCBA LASER ETCHING / STAGE IN');

-- 2) Grant to a person (run once per planner). Replace with their Sigma login.
DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';   -- e.g. 'E12345'

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = ''
                THEN 'Sig_PlanningShortClose'
            WHEN CHARINDEX('Sig_PlanningShortClose', AccessibleRoles) >= 1
                THEN AccessibleRoles                      -- already granted
            ELSE AccessibleRoles + ',Sig_PlanningShortClose'
        END
WHERE UserName = @UserName;

-- Verify:
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName;
