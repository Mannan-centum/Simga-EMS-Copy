/* =====================================================================
   Sig_SumWorkorders - work order clubbing override (FrmWorkOrder)

   Rafael (product code R01*) and Lam Research (LM*) carry a customer rule
   of one work order per PO. FrmWorkOrder therefore refuses to club work
   orders for those projects: the Miscellaneous field is locked empty on
   product selection, CreateWorkOrder blocks a release that carries one,
   and the quantity is taken from the single work order in txtWoNb instead
   of being summed across the list.

   Sig_SumWorkorders lifts that ban for one person - a holder clubs these
   projects exactly as before. Sig_Admin bypasses it too, so an admin does
   not need this role. Grant it only to planners authorised to depart from
   the customer rule.

   Roles are stored as a comma-separated list in Login.AccessibleRoles.
   No new table and no schema change - this script only grants the role.

   Run this ONCE per person who should be allowed to club R01 / LM work
   orders. Replace the @UserName value with the person's Sigma login
   (e.g. 'E12345'). Re-running is safe - it will not duplicate the role.
   ===================================================================== */

DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';   -- e.g. 'E12345'

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = ''
                THEN 'Sig_SumWorkorders'
            WHEN CHARINDEX('Sig_SumWorkorders', AccessibleRoles) >= 1
                THEN AccessibleRoles                      -- already granted
            ELSE AccessibleRoles + ',Sig_SumWorkorders'
        END
WHERE UserName = @UserName;

-- Verify:
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName;

-- Who can currently club R01 / LM work orders (this role or Sig_Admin):
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login]
-- WHERE AccessibleRoles LIKE '%Sig_SumWorkorders%'
--    OR AccessibleRoles LIKE '%Sig_Admin%';

/* To REVOKE from a person (optional):
UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
    LTRIM(RTRIM(REPLACE(',' + AccessibleRoles + ',', ',Sig_SumWorkorders,', ',')))
WHERE UserName = @UserName;
-- (then clean any stray leading/trailing commas if your data has them)
*/
