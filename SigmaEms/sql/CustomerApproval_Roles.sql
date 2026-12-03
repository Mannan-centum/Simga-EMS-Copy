/* =====================================================================
   Customer Approval screen (CustomerApproval.vb) - approver roles

   Anyone can open the screen and submit documents. The Approvals section is
   shown only to users holding one of these roles, and each approval row is
   usable only by its own role:
     Sig_CustomerQualityApproval_Approval1  -> Approval 1 (Quality)
     Sig_CustomerHeadApproval_Approval2     -> Approval 2 (Head)

   Part 1 registers the roles in LoginRolesMasterList so they can be granted
   from FrmUserPermissions. Run once. Re-running is safe.
   Part 2 (optional) grants a role directly to one login.
   ===================================================================== */

-- Part 1: register the roles
IF NOT EXISTS (SELECT 1 FROM [SigmaEms].[dbo].[LoginRolesMasterList] WHERE RoleName = 'Sig_CustomerQualityApproval_Approval1')
    INSERT INTO [SigmaEms].[dbo].[LoginRolesMasterList] (RoleName, RoleDescription, RoleRemarks)
    VALUES ('Sig_CustomerQualityApproval_Approval1', 'Customer Approval - Approval 1 (Quality)', 'Approve/Reject Approval 1 on the Customer Approval screen');

IF NOT EXISTS (SELECT 1 FROM [SigmaEms].[dbo].[LoginRolesMasterList] WHERE RoleName = 'Sig_CustomerHeadApproval_Approval2')
    INSERT INTO [SigmaEms].[dbo].[LoginRolesMasterList] (RoleName, RoleDescription, RoleRemarks)
    VALUES ('Sig_CustomerHeadApproval_Approval2', 'Customer Approval - Approval 2 (Head)', 'Approve/Reject Approval 2 on the Customer Approval screen');

-- Part 2 (optional): grant a role to one login. Roles are a comma list in Login.AccessibleRoles.
/*
DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';                        -- e.g. 'E12345'
DECLARE @Role     VARCHAR(100) = 'Sig_CustomerQualityApproval_Approval1';    -- or Sig_CustomerHeadApproval_Approval2

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = '' THEN @Role
            WHEN CHARINDEX(@Role, AccessibleRoles) >= 1 THEN AccessibleRoles   -- already granted
            ELSE AccessibleRoles + ',' + @Role
        END
WHERE UserName = @UserName;
*/
