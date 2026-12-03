/*
  Software Requirement - UAT pending escalation to the owner's manager.

  Database : CentumEms (run once, out of band; then add the job step at the foot).

  Rule     : a ticket whose status (TblSR_Main.ProjectStatus) has been 'Pending for UAT' for MORE THAN
             3 WORKING DAYS (Mon-Fri, public holidays are not excluded) is listed in an email to the
             ticket owner's manager (EmpMasterList.ManagerEmailID), owner on cc. The mail repeats every
             3 working days for as long as the status stays 'Pending for UAT'. An owner with no manager
             on record is skipped (nothing is sent, nothing is logged). Only the status matters - UAT
             scenarios / acknowledgement are not looked at. Tickets created before 2026-09-01 are ignored
             (same cut-off as the weekly "SoftwareReq Weekly UAT Reminder" job).

  Start of the wait = first daily snapshot in TblSR_ProjectStatusHistory with ProjectStatus =
  'Pending for UAT' AFTER the latest snapshot with any other status, so a ticket that left and re-entered
  the status starts counting again. Snapshots are written by Append_SoftwareRequirementStatusHistory
  (Mailer9AM job, step 8) - it must run before the new step.

  Not sent on Saturday/Sunday.
*/
USE [CentumEms]
GO

IF OBJECT_ID('dbo.TblSR_UATEscalationLog') IS NULL
    CREATE TABLE dbo.TblSR_UATEscalationLog
    (
        LogID          INT IDENTITY(1,1) CONSTRAINT PK_TblSR_UATEscalationLog PRIMARY KEY,
        RequirementID  INT           NOT NULL,
        ManagerEmail   NVARCHAR(200) NOT NULL,
        SentOn         DATETIME      NOT NULL CONSTRAINT DF_TblSR_UATEscalationLog_SentOn DEFAULT (GETDATE())
    );
GO

CREATE OR ALTER PROCEDURE dbo.Mailer_UATPendingEscalation
    @TestOnly BIT = 0          -- 1 = only SELECT what would be sent; no mail, no log rows
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @cutoff DATE = '2026-09-01';
    DECLARE @today  DATE = CAST(GETDATE() AS DATE);

    IF @TestOnly = 0 AND DATENAME(WEEKDAY, @today) IN ('Saturday', 'Sunday') RETURN;

    -- Working days elapsed between two dates (Mon-Fri), independent of DATEFIRST.
    -- wd(s,e) = DATEDIFF(day) - 2*DATEDIFF(week) - (s is Sunday) - (e is Saturday)   [s <= e]
    IF OBJECT_ID('tempdb..#p') IS NOT NULL DROP TABLE #p;

    ;WITH t AS
    (
        SELECT m.RequirementID, m.ReqNum, m.RequirementTitle, m.PreparedBy,
               e.Name AS OwnerName, e.EmailID AS OwnerEmail, LTRIM(RTRIM(e.ManagerEmailID)) AS ManagerEmail,
               fp.FirstPending
        FROM   dbo.TblSR_Main m
        CROSS APPLY
        (
            SELECT MIN(h.SnapShotDate) AS FirstPending
            FROM   dbo.TblSR_ProjectStatusHistory h
            WHERE  h.RequirementID = m.RequirementID
              AND  h.ProjectStatus = 'Pending for UAT'
              AND  h.SnapShotDate > ISNULL((SELECT MAX(o.SnapShotDate)
                                            FROM   dbo.TblSR_ProjectStatusHistory o
                                            WHERE  o.RequirementID = m.RequirementID
                                              AND  ISNULL(o.ProjectStatus, '') <> 'Pending for UAT'), '19000101')
        ) fp
        OUTER APPLY
        (
            SELECT TOP 1 x.Name, x.EmailID, x.ManagerEmailID
            FROM   dbo.EmpMasterList x
            WHERE  x.EmailID = m.PreparedBy + '@centumelectronics.com'
            ORDER BY CASE WHEN x.ManagerEmailID IS NULL OR LTRIM(RTRIM(x.ManagerEmailID)) = '' THEN 1 ELSE 0 END, x.EMID
        ) e
        WHERE  m.CreationDate >= @cutoff
          AND  m.ProjectStatus = 'Pending for UAT'
          AND  fp.FirstPending IS NOT NULL
    )
    SELECT t.*,
           DATEDIFF(DAY, t.FirstPending, @today) - 2 * DATEDIFF(WEEK, t.FirstPending, @today)
             - CASE WHEN DATENAME(WEEKDAY, t.FirstPending) = 'Sunday'   THEN 1 ELSE 0 END
             - CASE WHEN DATENAME(WEEKDAY, @today)         = 'Saturday' THEN 1 ELSE 0 END AS WorkingDaysPending,
           ls.LastSent
    INTO   #p
    FROM   t
    OUTER APPLY (SELECT MAX(CAST(l.SentOn AS DATE)) AS LastSent
                 FROM   dbo.TblSR_UATEscalationLog l WHERE l.RequirementID = t.RequirementID) ls
    WHERE  t.ManagerEmail IS NOT NULL AND t.ManagerEmail <> '';          -- skip if no manager

    DELETE FROM #p WHERE WorkingDaysPending <= 3;                         -- more than 3 working days

    DELETE FROM #p                                                         -- repeat every 3 working days
    WHERE  LastSent IS NOT NULL
      AND  DATEDIFF(DAY, LastSent, @today) - 2 * DATEDIFF(WEEK, LastSent, @today)
             - CASE WHEN DATENAME(WEEKDAY, LastSent) = 'Sunday'   THEN 1 ELSE 0 END
             - CASE WHEN DATENAME(WEEKDAY, @today)   = 'Saturday' THEN 1 ELSE 0 END < 3;

    IF @TestOnly = 1
    BEGIN
        SELECT ManagerEmail, OwnerEmail, ReqNum, RequirementTitle, FirstPending, WorkingDaysPending, LastSent
        FROM   #p ORDER BY ManagerEmail, ReqNum;
        RETURN;
    END

    DECLARE @mgr NVARCHAR(200), @cc NVARCHAR(MAX), @rows NVARCHAR(MAX), @body NVARCHAR(MAX);

    DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT DISTINCT ManagerEmail FROM #p;
    OPEN c;
    FETCH NEXT FROM c INTO @mgr;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @rows = '';
        SELECT @rows = @rows +
               '<tr><td>' + ISNULL(CAST(ReqNum AS NVARCHAR(20)), '-') + '</td>' +
               '<td>' + ISNULL(RequirementTitle, '-') + '</td>' +
               '<td>' + ISNULL(OwnerName, PreparedBy) + '</td>' +
               '<td>' + CONVERT(NVARCHAR(20), FirstPending, 106) + '</td>' +
               '<td>' + CAST(WorkingDaysPending AS NVARCHAR(10)) + '</td></tr>'
        FROM   #p WHERE ManagerEmail = @mgr ORDER BY WorkingDaysPending DESC, ReqNum;

        SET @cc = NULL;
        SELECT @cc = ISNULL(@cc + ';', '') + OwnerEmail
        FROM  (SELECT DISTINCT OwnerEmail FROM #p WHERE ManagerEmail = @mgr AND OwnerEmail IS NOT NULL) o;

        SET @body =
            '<p>Dear Sir/Madam,</p>' +
            '<p>The following Software Requirement request(s) raised by your team member(s) have been in <strong>Pending for UAT status for more than 3 working days</strong>. ' +
            'Please ask them to complete the UAT so the tickets can move forward (http://centumweb/apps/SoftwareReq).</p>' +
            '<table border="1" cellpadding="6" cellspacing="0" style="border-collapse:collapse;font-family:Arial;font-size:13px;">' +
            '<tr style="background:#003366;color:#fff;"><th>Req #</th><th>Requirement Title</th><th>Raised By</th><th>Pending For UAT Since</th><th>Working Days Pending</th></tr>' +
            @rows + '</table>' +
            '<br/><p>This reminder repeats every 3 working days while the tickets remain in Pending for UAT status.</p>' +
            '<p>Regards,<br/>IT Team - Centum Electronics</p>';

        BEGIN TRY
            EXEC msdb.dbo.sp_send_dbmail
                @profile_name    = 'CTMDB_Mailer',
                @recipients      = @mgr,
                @copy_recipients = @cc,
                @subject         = 'Escalation: Software Requirement Pending for UAT for more than 3 working days',
                @body            = @body,
                @body_format     = 'HTML';

            INSERT INTO dbo.TblSR_UATEscalationLog (RequirementID, ManagerEmail)
            SELECT RequirementID, @mgr FROM #p WHERE ManagerEmail = @mgr;
        END TRY
        BEGIN CATCH
            -- not logged, so the next daily run tries again
        END CATCH

        FETCH NEXT FROM c INTO @mgr;
    END
    CLOSE c; DEALLOCATE c;
END
GO

/* Job step - add to job Mailer9AM AFTER step 8 (SoftwareRequirementStatusHistory):
   Step name : SoftwareReqUATEscalation   Type: T-SQL   Database: CentumEms
   Command   : EXEC dbo.Mailer_UATPendingEscalation;
*/
