/* =====================================================================
   Kitting Status Tracker (FormKittingStatus) - CTB Date edit access

   Sig_KittingTrackerCTB gates manual entry of the CTBDate column in the WOAdgv grid
   (see WorkOrderKittingStatus_CTBDate.sql). It is independent of
   Sig_KittingTrackerCustomerDelivery (which continues to gate Kit Revised Date only,
   now that Customer Delivery Date is sourced live from LN) - a person can hold either,
   both, or neither role.

   Roles are stored as a comma-separated list in Login.AccessibleRoles.

   Run this ONCE per person who should be allowed to edit CTB Date.
   Replace the @UserName value with the person's Sigma login (e.g. 'E12345').
   Re-running is safe - it will not duplicate the role.
   ===================================================================== */

DECLARE @UserName VARCHAR(50) = 'REPLACE_WITH_LOGIN';   -- e.g. 'E12345'

UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
        CASE
            WHEN AccessibleRoles IS NULL OR LTRIM(RTRIM(AccessibleRoles)) = ''
                THEN 'Sig_KittingTrackerCTB'
            WHEN CHARINDEX('Sig_KittingTrackerCTB', AccessibleRoles) >= 1
                THEN AccessibleRoles                      -- already granted
            ELSE AccessibleRoles + ',Sig_KittingTrackerCTB'
        END
WHERE UserName = @UserName;

-- Verify:
-- SELECT UserName, AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName;

/* To REVOKE from a person (optional):
UPDATE [SigmaEms].[dbo].[Login]
SET AccessibleRoles =
    LTRIM(RTRIM(REPLACE(',' + AccessibleRoles + ',', ',Sig_KittingTrackerCTB,', ',')))
WHERE UserName = @UserName;
-- (then clean any stray leading/trailing commas if your data has them)
*/
