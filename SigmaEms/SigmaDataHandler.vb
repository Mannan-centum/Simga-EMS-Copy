Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports OfficeOpenXml.FormulaParsing.Excel.Functions.Math

Public Class SigmaDataHandler

    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Dim SigmaEms_Archive As New SqlConnection(SigmaEms.My.Settings.SigmaArchiveDbConnectionString)
    Dim LnDbcon As New SqlConnection(SigmaEms.My.Settings.LNdbConnectionString)
    Dim CentumEmsCon As New SqlConnection(SigmaEms.My.Settings.CentumConnectionString)
    Public cOSECconn As New SqlConnection("Data Source=centumhrnew;Initial Catalog=COSEC;User ID=mis;Password=CHANGE_ME_DB_PASSWORD")
    Dim mailer As New Mailer

    Public Sub OpenConnection()
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
    End Sub

    Public Sub CloseConnection()
        If SigmaEmsConn.State <> ConnectionState.Closed Then SigmaEmsConn.Close()
    End Sub

    Public Sub CreateUser(ByVal UserName As String, Optional ByVal CommaSeperatedRoles As String = "")
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "INSERT INTO [SigmaEms].[dbo].[Login]([UserName],[AccessibleRoles]) VALUES(@UserName,@CommaSeperatedRoles)"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@UserName", UserName)
        Cmd.Parameters.AddWithValue("@CommaSeperatedRoles", CommaSeperatedRoles)
        Cmd.ExecuteNonQuery()
    End Sub
    Public Sub ClearPassword(ByVal UserName As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "Update [SigmaEms].[dbo].[Login] set Password=null  where UserName=@UserName"
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", UserName)
        Cmd.Connection = SigmaEmsConn
        Cmd.ExecuteNonQuery()
    End Sub
    Public Sub UpdatePassword(ByVal newPassWord As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "Update [SigmaEms].[dbo].[Login] set Password=@newPassWord  where UserName=@UserName"
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", currentUserName)
        Cmd.Parameters.AddWithValue("@newPassWord", newPassWord)
        Cmd.Connection = SigmaEmsConn
        Cmd.ExecuteNonQuery()
    End Sub

    Public Sub UpdateAccessibleRoles(ByVal newroles As String, ByVal username As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "Update [SigmaEms].[dbo].[Login] set [AccessibleRoles]=@AccessibleRoles  where UserName=@UserName"
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@AccessibleRoles", newroles)
        Cmd.Parameters.AddWithValue("@UserName", username)
        Cmd.Connection = SigmaEmsConn
        Cmd.ExecuteNonQuery()
    End Sub


    Public Function GetCommaSeperatedDbRoles() As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT [AccessibleRoles] FROM [SigmaEms].[dbo].[Login] where UserName=@UserName"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", currentUserName)
        GetCommaSeperatedDbRoles = Cmd.ExecuteScalar()

    End Function

    Public Function getFromSerialNumberForAWorkOrder(wonb As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "select isnull(fromserialnumber,'') from WorkOrder where WorkOrderNumber=@wonb"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@wonb", wonb)
        getFromSerialNumberForAWorkOrder = Cmd.ExecuteScalar()
    End Function
    Public Function getToSerialNumberForAWorkOrderNumber(wonb As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "select isnull(toserialnumber,'') from WorkOrder where WorkOrderNumber=@wonb"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@wonb", wonb)
        getToSerialNumberForAWorkOrderNumber = Cmd.ExecuteScalar()
    End Function
    Public Function GetCommaSeperatedDbRoles(username As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT [AccessibleRoles]
  FROM [SigmaEms].[dbo].[Login] where UserName=@UserName"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", username)
        GetCommaSeperatedDbRoles = Cmd.ExecuteScalar()

    End Function
    Public Function CheckUserExists() As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT Count(*)
  FROM [SigmaEms].[dbo].[Login] where UserName=@UserName"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", currentUserName)
        CheckUserExists = Cmd.ExecuteScalar()

    End Function

    Public Function ECNUpdateAccess(username As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT Count(*)
  FROM [SigmaEms].[dbo].[MasterList] where UpdateECNNumber=@UserName"
        Cmd.Connection = SigmaEmsConn

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", username)
        ECNUpdateAccess = Cmd.ExecuteScalar()

    End Function

    Public Function FQAUnblockAccess(username As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT Count(*)
  FROM [SigmaEms].[dbo].[MasterList] where FQAStageoutAccess=@UserName"
        Cmd.Connection = SigmaEmsConn

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", username)
        FQAUnblockAccess = Cmd.ExecuteScalar()

    End Function

    Public Sub UpdateKitRevisedDate(workOrderNumber As String, revisedDate As Date)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE [SigmaEms].[dbo].[WorkOrderKittingStatus] SET KitRevisedDate=@KitRevisedDate where WorkOrderNumber=@WorkOrderNumber"
        Cmd.Connection = SigmaEmsConn

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@KitRevisedDate", revisedDate)
        Cmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
        Cmd.ExecuteNonQuery()

    End Sub

    Public Sub UpdateCTBDate(workOrderNumber As String, ctbDate As Date)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE [SigmaEms].[dbo].[WorkOrderKittingStatus] SET CTBDate=@CTBDate where WorkOrderNumber=@WorkOrderNumber"
        Cmd.Connection = SigmaEmsConn

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@CTBDate", ctbDate)
        Cmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
        Cmd.ExecuteNonQuery()

    End Sub

    Public Sub ClearKitRevisedDate(workOrderNumber As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE [SigmaEms].[dbo].[WorkOrderKittingStatus] SET KitRevisedDate=NULL where WorkOrderNumber=@WorkOrderNumber"
        Cmd.Connection = SigmaEmsConn

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
        Cmd.ExecuteNonQuery()

    End Sub

    Public Sub ClearCTBDate(workOrderNumber As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE [SigmaEms].[dbo].[WorkOrderKittingStatus] SET CTBDate=NULL where WorkOrderNumber=@WorkOrderNumber"
        Cmd.Connection = SigmaEmsConn

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
        Cmd.ExecuteNonQuery()

    End Sub




    Public Function CheckOperationExists(productid As Integer) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT Count(*)
  FROM [SigmaEms].[dbo].[Operation] where productid=@productid"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@productid", productid)
        CheckOperationExists = Cmd.ExecuteScalar()

    End Function
    Public Function CheckUserExists(username As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT Count(*)
  FROM [SigmaEms].[dbo].[Login] where UserName=@UserName"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", username)
        CheckUserExists = Cmd.ExecuteScalar()

    End Function

    Public Function GetAESPassword() As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT isnull([Password],'')
  FROM [SigmaEms].[dbo].[Login] where UserName=@UserName"
        If SigmaEmsConn.State = ConnectionState.Closed Then
            SigmaEmsConn.Open()
        End If
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@UserName", currentUserName)
        GetAESPassword = Cmd.ExecuteScalar()

    End Function

    Public Sub DoFailDefectEntryForRejectionFlow(rejectionFlowId As Long, rejectCount As Integer, defectDetails As DataTable)
        Throw New NotImplementedException()
    End Sub

    Public Sub UpdateLastLoginTime(ByVal UserName As String)
        Dim Cmd As New SqlCommand("eSig_UpdateLastLoginTime", SigmaEmsConn)
        Cmd.CommandType = CommandType.StoredProcedure
        Cmd.Parameters.AddWithValue("@UserName", UserName)
        Cmd.Parameters.Add(New SqlParameter("@LastLoginDateTime", SqlDbType.DateTime, 0, "LastLoginDateTime"))
        Cmd.Parameters("@LastLoginDateTime").Direction = ParameterDirection.Output
        Cmd.ExecuteNonQuery()
    End Sub

    Public Function isLastRunIgaNoNulls() As Boolean
        Dim sqlStr As String = "SELECT COUNT(ComponentPartNumber) - COUNT(IgaReceiptNumber) AS IgaNullsCount " &
                                "FROM PP_RunItems " &
                                "WHERE RunID = (SELECT MAX(RunID) AS LastRunId FROM PP_Run)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim igaNulCount As Long = CLng(cmd.ExecuteScalar)
            If igaNulCount = 0 Then
                isLastRunIgaNoNulls = True
            Else
                isLastRunIgaNoNulls = False
            End If
        Catch ex As Exception
            isLastRunIgaNoNulls = False
        End Try
    End Function

    Public Function getLastPpTraceNb() As Long
        Dim sqlStr As String = "SELECT MAX(TraceabilityNumber) AS LastPpTraceNb FROM PP_Run"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getLastPpTraceNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getLastPpTraceNb = 0
        End Try
    End Function
    Public Function getTraceIDForSlnb(ByVal traceNb As Long, ByVal slnb As String) As Long
        Dim sqlStr As String = "SELECT  [TraceID] FROM [SigmaEms].[dbo].[PP_TraceabilityLinkNewSerialNbs] where [TraceabilityNumber]=@traceabilitynumber and [PcbaSerialNumber] = @slnb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("traceabilitynumber", traceNb)
        cmd.Parameters.AddWithValue("slnb", slnb)
        cmd.CommandType = CommandType.Text
        Try
            getTraceIDForSlnb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getTraceIDForSlnb = 0
        End Try
    End Function
    Public Function getTraceIDForSlnb(ByVal slnb As String) As Long
        Dim sqlStr As String = "SELECT  [TraceID] FROM [SigmaEms].[dbo].[PP_TraceabilityLinkNewSerialNbs] where  [PcbaSerialNumber] = @slnb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("slnb", slnb)
        cmd.CommandType = CommandType.Text
        Try
            getTraceIDForSlnb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getTraceIDForSlnb = 0
        End Try
    End Function
    Public Function getPPLinkRemarks(ByVal traceid As Long) As String
        Dim sqlStr As String = "SELECT [Remarks] FROM [SigmaEms].[dbo].[PP_TraceabilityLinkNewSerialNbsRemarks] where  [TraceID] =@traceid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@traceid", traceid)
        cmd.CommandType = CommandType.Text
        Try
            getPPLinkRemarks = cmd.ExecuteScalar
        Catch ex As Exception
            getPPLinkRemarks = ""
        End Try
    End Function
    Public Sub appendpplinkremarks(ByVal traceid As Long, ByVal remarks As String)
        Dim sqlStr As String = "INSERT INTO [SigmaEms].[dbo].[PP_TraceabilityLinkNewSerialNbsRemarks]([TraceID],[Remarks]) VALUES(@traceid,@remarks)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("traceid", traceid)
        cmd.Parameters.AddWithValue("remarks", remarks)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendPpNewRun(ByVal traceNb As Long, ByVal bomPrdName As String, ByVal woNb As String)
        Dim sqlStr As String = "eSig_PpAppendNewRun"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TraceabilityNumber", traceNb)
        cmd.Parameters.AddWithValue("@BomProductName", bomPrdName)
        cmd.Parameters.AddWithValue("@WorkOrderNumber", woNb)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendPpOtherComp(ByVal traceNb As Long, ByVal compCategory As String, ByVal prdCode As String)
        Dim sqlStr As String = "eSig_PpAppendNewRunOtherComponents"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TraceabilityNumber", traceNb)
        cmd.Parameters.AddWithValue("@ComponentCategory", compCategory)
        cmd.Parameters.AddWithValue("@ProductCode", prdCode)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub AddLocationsInDebug(operatorId As String, ByVal woOpSlNbId As Long, ByVal rejectGrpNb As Long, ByVal defectCode As String, tech As String, ByVal defectDetails As String)
        Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbRejections " &
                                "(WorkOrderOpSerialNbID, RejectGroupNumber, DefectCode, Quantity, Technology, RejectedBy, RejectedDate, DefectDetails, DebugINBy, DebugINDate) " &
                                "VALUES (" & woOpSlNbId & ", " & rejectGrpNb & ", '" & defectCode & "', 1, '" & tech & "', '" & operatorId & "', '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "',  '" & defectDetails & "','" & currentUserName & "','" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetSerialNumberForLikeCase(extractSerialNb As String) As String
        Using dbCommand As New SqlCommand() With
    {
        .Connection = SigmaEmsConn,
        .CommandText = "SELECT SerialNumber
                        FROM WorkOrderSerialNos
                        WHERE (SerialNumber LIKE N'%' + @SerialNumber + N'') AND (SerialNumber <> @SerialNumber)"
    }

            dbCommand.Parameters.AddWithValue("@SerialNumber", extractSerialNb)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())
        End Using
    End Function

    Public Sub appendPpReelChange(ByVal runId As Long)
        Dim sqlStr As String = "eSig_PpAppendReelChange"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@RunID", runId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getSetNumbersForRunId(ByVal runId As Long) As List(Of String)
        Dim setNbList As New List(Of String)
        Dim sqlStr As String = "SELECT SetNumber FROM PP_RunItems WHERE (RunID = " & runId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        setNbList.Clear()
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        If MyReader.HasRows Then
            Do While MyReader.Read()
                setNbList.Add(MyReader.GetValue(0))
            Loop
        End If
        MyReader.Close()
        getSetNumbersForRunId = setNbList
    End Function

    Public Function getPossibleNbBoardsForRunIdAndSetNb(ByVal runId As Long, ByVal setNb As Long,
                                                        ByVal sumOfNbBoardsLinkableToPreviousSetNb As Long) As Long
        Dim sqlStr As String = "eSig_GetNbBoardsForSetNb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@RunID", runId)
        cmd.Parameters.AddWithValue("@SetNumber", setNb)
        cmd.Parameters.AddWithValue("@SumOfNbBoardsLinkableToPreviousSetNb", sumOfNbBoardsLinkableToPreviousSetNb)
        Try
            getPossibleNbBoardsForRunIdAndSetNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getPossibleNbBoardsForRunIdAndSetNb = -1
        End Try
    End Function

    Public Sub appendNewWorkOrder(ByVal prdID As Long, ByVal WoNb As String, ByVal WoDate As Date, ByVal WoQty As Long,
                                  ByVal custPoNb As String, ByVal woPriority As Long, ByVal BinCode As String, ByVal miscellaneous As String, line As String, ECNNumber As String, Optional ConcessionNumber As String = "")
        Dim sqlStr As String = "eSig_CreateWorkOrder"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ProductID", prdID)
        cmd.Parameters.AddWithValue("@WorkOrderNumber", WoNb)
        cmd.Parameters.AddWithValue("@WorkOrderDate", WoDate)
        cmd.Parameters.AddWithValue("@WorkOrderQty", WoQty)
        cmd.Parameters.AddWithValue("@PurchaseOrderNo", custPoNb)
        cmd.Parameters.AddWithValue("@WorkOrderPriority", woPriority)
        cmd.Parameters.AddWithValue("@BinCode", BinCode)
        cmd.Parameters.AddWithValue("@Miscellaneous", miscellaneous)
        cmd.Parameters.AddWithValue("@line", line)
        cmd.Parameters.AddWithValue("@ECNNumber", ECNNumber)
        cmd.Parameters.AddWithValue("@ConcessionNumber", ConcessionNumber)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getLastFormattedSerialNbForProductDescription(ByVal ProductDescription As String) As String
        Dim sqlStr As String = "eSig_GetLastFormattedSerialNbForProductDescription"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ProductDescription", ProductDescription)
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForProductDescription = slNb
    End Function
    Public Function getLastFormattedSerialNbForASerialNbPattern(ByVal slNbPattern As String) As String
        Dim sqlStr As String = "eSig_GetLastFormattedSerialNbForASerialNbPattern"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNoFormat", slNbPattern)
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForASerialNbPattern = slNb
    End Function
    Public Function getLastFormattedSerialNbForT20LRU() As String
        Dim sqlStr As String = "SELECT  FormattedSerialNumber
FROM    WorkOrderSerialNos
WHERE   (WorkOrderSerialNbID = 
					(	
					SELECT	MAX(WorkOrderSerialNos.WorkOrderSerialNbID) AS LastWoSerialNbId
					FROM	WorkOrder INNER JOIN
					        WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID
					WHERE   (WorkOrder.ProductCode in (SELECT [SpecificValue]

  FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] where Description='T20 serial number continuation' ))
))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForT20LRU = slNb
    End Function
    Public Function getLastFormattedSerialNbForIN1IWR() As String
        Dim sqlStr As String = "SELECT  FormattedSerialNumber
FROM    WorkOrderSerialNos
WHERE   (WorkOrderSerialNbID = 
					(	
					SELECT	MAX(WorkOrderSerialNos.WorkOrderSerialNbID) AS LastWoSerialNbId
					FROM	WorkOrder INNER JOIN
					        WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID
					WHERE   (WorkOrder.ProductCode in (SELECT [SpecificValue]

  FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] where Description='IN1 serial number continuation' ))
))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForIN1IWR = slNb
    End Function
    Public Function getLastFormattedSerialNbForAProductId(ByVal prdId As Long) As String
        Dim sqlStr As String = "eSig_GetLastFormattedSerialNbForAProductId"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ProductID", prdId)
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForAProductId = slNb
    End Function

    Public Function getDateCodeConversionList(ByVal prdId As Long) As Dictionary(Of String, String)
        Dim convList As New Dictionary(Of String, String)
        Dim sqlStr As String = "SELECT DateCodePattern, DateCode, ConvertToStr " +
                                "FROM ProductDateCodePatterns " +
                                "WHERE (ProductID = " & prdId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        If MyReader.HasRows Then
            Do While MyReader.Read()
                convList.Add(MyReader.GetValue(0) & ";" & MyReader.GetValue(1), MyReader.GetValue(2))
            Loop
        End If
        MyReader.Close()
        getDateCodeConversionList = convList
    End Function

    Public Function getSerialNbFormatForWoNb(ByVal woNb As String) As String
        Dim sqlStr As String = "SELECT SerialNoFormat FROM WorkOrder WHERE (WorkOrderNumber = '" & woNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getSerialNbFormatForWoNb = cmd.ExecuteScalar
    End Function

    ''' <summary>
    ''' Applies the Inito serial-format overrides to a raw serial-number FORMAT string (the %..%$..$!..!
    ''' pattern from the product master). Used at the start of appendWoSerialNbs so generation itself
    ''' produces the correct serials and the per-pattern continuity counter
    ''' (eSig_GetLastFormattedSerialNbForASerialNbPattern) tracks each vendor / lot independently.
    ''' vendorPrefix: replaces the leading 3-char "%CEN%" vendor literal (Flow A - PCB Make: HSX/WON/SUN).
    ''' batchCode:    replaces the 2-char Lot code after the GS1 "(10)" group, e.g. (10)AG -> (10)AH (Flow B).
    ''' Either argument may be empty to leave that part unchanged.
    ''' </summary>
    Public Function ApplyInitoSerialFormatOverride(ByVal fmt As String, ByVal vendorPrefix As String, ByVal batchCode As String) As String
        If String.IsNullOrEmpty(fmt) Then Return fmt
        Dim result As String = fmt

        If Not String.IsNullOrEmpty(vendorPrefix) Then
            ' leading literal e.g. %CEN%$YYWW$%MB%!NNNNN! -> %HSX%$YYWW$%MB%!NNNNN!
            result = System.Text.RegularExpressions.Regex.Replace(result, "^%[A-Za-z]{3}%", "%" & vendorPrefix & "%")
        End If

        If Not String.IsNullOrEmpty(batchCode) Then
            ' the 2-char Lot after the GS1 "(10)" group, e.g. ...(10)AG% -> ...(10)AH%
            result = System.Text.RegularExpressions.Regex.Replace(result, "\(10\)[A-Za-z0-9]{2}", "(10)" & batchCode)
        End If

        Return result
    End Function

    ''' <summary>Persists a work order's serial-number format (so future WOs' continuity lookup sees it).</summary>
    Public Sub UpdateWoSerialFormat(ByVal woNb As String, ByVal fmt As String)
        Using cmd As New SqlCommand("UPDATE WorkOrder SET SerialNoFormat = @Fmt WHERE WorkOrderNumber = @WoNb", SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@Fmt", fmt)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Returns True if a Lot (PO batch code) has already been released for a given FG product and PO.
    ''' Detected by an existing serial number containing the GS1 "(10)&lt;lot&gt;" suffix for that PO + product.
    ''' </summary>
    Public Function IsPoLotAlreadyReleased(ByVal fgProductCode As String, ByVal poNumber As String, ByVal lotCode As String) As Boolean
        Dim sqlStr As String = "SELECT COUNT(*) FROM WorkOrderSerialNos s " &
                               "INNER JOIN WorkOrder w ON w.WorkOrderID = s.WorkOrderID " &
                               "WHERE w.PurchaseOrderNo = @Po AND w.ProductCode = @Fg AND s.SerialNumber LIKE '%(10)' + @Lot + '%'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@Po", poNumber)
        cmd.Parameters.AddWithValue("@Fg", fgProductCode)
        cmd.Parameters.AddWithValue("@Lot", lotCode)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Return CInt(cmd.ExecuteScalar()) > 0
    End Function

    Public Function getNbBoardsPerPanelForWoNb(ByVal woNb As String) As Long
        Dim sqlStr As String = "SELECT NoOfBoardsPerPanel FROM WorkOrder WHERE (WorkOrderNumber = '" & woNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getNbBoardsPerPanelForWoNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getNbBoardsPerPanelForWoNb = -1
        End Try
    End Function
    Public Function getNbBoardsPerPanelForProduct(ByVal productid As Integer) As Long
        Dim sqlStr As String = "SELECT NoOfBoardsPerPanel FROM products WHERE (productid = @productid)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getNbBoardsPerPanelForProduct = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getNbBoardsPerPanelForProduct = 1
        End Try
    End Function

    Public Function getProductTypeForWoNb(ByVal woNb As String) As String
        Dim sqlStr As String = "SELECT ProductType FROM WorkOrder WHERE (WorkOrderNumber = '" & woNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getProductTypeForWoNb = cmd.ExecuteScalar
    End Function

    Public Function getWorkOrderIdForWoNb(ByVal woNb As String) As Long
        Dim sqlStr As String = "SELECT WorkOrderID FROM WorkOrder WHERE (WorkOrderNumber = '" & woNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        cmd.CommandType = CommandType.Text
        getWorkOrderIdForWoNb = cmd.ExecuteScalar
    End Function

    Public Function GetRepairActions(workOrderOpSerialNbID As Long) As List(Of String)

        Try
            Using dbCommand As New SqlCommand("SELECT RepairAction
                                               FROM WorkOrderOpSerialNbRejections
                                               WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", workOrderOpSerialNbID)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using dataReader = dbCommand.ExecuteReader()
                    If dataReader.HasRows Then
                        Dim list As New List(Of String)
                        While dataReader.Read()
                            list.Add(Convert.ToString(dataReader(0)))
                        End While
                        Return list
                    End If
                End Using
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
        Return New List(Of String)
    End Function

    ' Lowest open retest row for the serial. Rows whose booking (WorkOrderOpSerialNbID) has been deleted are
    ' skipped: an old delete-based stage revert can leave such a row open, and picking it made every retest
    ' Fail hit FK_WorkOrderOpSerialNbRejections_WorkOrderOpSerialNbs (CTMB26220692, Oct-2026).
    Public Function GetRejectionFlowId(serialNumber As String) As Long
        Try
            Using dbCommand As New SqlCommand("SELECT CASE WHEN MIN(rf.RejectionFlowId) IS NULL THEN -1 ELSE MIN(rf.RejectionFlowId) END  AS RejectionFlowId
                                               FROM TblRejectionFlow rf
                                               INNER JOIN WorkOrderOpSerialNbs b ON b.WorkOrderOpSerialNbID = rf.WorkOrderOpSerialNbID
                                               WHERE (rf.OutDateTime IS NULL) AND (rf.SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToInt64(dbCommand.ExecuteScalar())

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try

        Return 0
    End Function

    Public Function GetRejectionFlowStageForId(rejectionFlowId As String) As String
        Try
            Using dbCommand As New SqlCommand("SELECT Stage
                                               FROM TblRejectionFlow
                                               WHERE (RejectionFlowId = @RejectionFlowId)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToString(dbCommand.ExecuteScalar())

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try

        Return String.Empty
    End Function

    Public Function GetRejectionFlowWorkOrderOpSlNumIdForId(rejectionFlowId As Long) As Long
        Using dbCommand As New SqlCommand("SELECT WorkOrderOpSerialNbID
                                               FROM TblRejectionFlow
                                               WHERE (RejectionFlowId = @RejectionFlowId)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Return Convert.ToInt64(dbCommand.ExecuteScalar())

        End Using
    End Function

    Public Sub UpdateWipStageForRejectionFlow(serialNumber As String, stage As String)


        Dim wipStage = getWipStageForASerialNb(serialNumber)

        If wipStage.Contains("DEVICE FERTILITY TEST") Then
            wipStage = wipStage.Replace("(ReInspection)", "")
        End If

        If wipStage.Contains("[") Then
            wipStage = wipStage.Substring(0, wipStage.IndexOf("["))
        End If

        ' A ' (Rework)' / ' (ReInspection)' marker left behind by an earlier stuck save must not be
        ' carried forward by every subsequent rejection-flow hop - that is what turns a transient
        ' stuck-marker bug into a permanent one requiring manual SQL to fix.
        wipStage = wipStage.Replace(" (Rework)", "").Replace(" (ReInspection)", "")

        Dim newWipStage = String.Format("{0}[{1}]", wipStage, stage)

        Try
            Using dbCommand As New SqlCommand("UPDATE WorkOrderSerialNos
                                               SET WipStage = @WipStage
                                               WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
                dbCommand.Parameters.AddWithValue("@WipStage", newWipStage)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Sub UpdateWipStageToExitRejectionFlow(serialNumber As String, stage As String)


        Try
            Using dbCommand As New SqlCommand("UPDATE WorkOrderSerialNos
                                               SET WipStage = @WipStage
                                               WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
                dbCommand.Parameters.AddWithValue("@WipStage", stage)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Sub appendWorkOrderSerialNb(ByVal workOrderId As Long, ByVal serialNb As String, ByVal formattedSlNb As String, Optional ByVal panelNb As Long = -1)
        Dim sqlStr As String
        If panelNb = -1 Then
            sqlStr = "INSERT INTO WorkOrderSerialNos (WorkOrderID, SerialNumber, FormattedSerialNumber, WipStage, WipStageGroup) " +
                            "VALUES (" & workOrderId & ", '" & serialNb & "', '" & formattedSlNb & "', '001-KITTING', '01-KITTING')"
        Else
            sqlStr = "INSERT INTO WorkOrderSerialNos (WorkOrderID, SerialNumber, FormattedSerialNumber, PanelNumber, WipStage, WipStageGroup) " +
                "VALUES (" & workOrderId & ", '" & serialNb & "', '" & formattedSlNb & "', " & panelNb & ", '001-KITTING', '01-KITTING')"
        End If

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getWorkOrderNbForASerialNb(ByVal serialNb As String) As String
        Dim sqlStr As String = "SELECT WorkOrder.WorkOrderNumber " +
                                "FROM WorkOrderSerialNos INNER JOIN " +
                                "WorkOrder ON WorkOrderSerialNos.WorkOrderID = WorkOrder.WorkOrderID " +
                                "WHERE (WorkOrderSerialNos.SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getWorkOrderNbForASerialNb = cmd.ExecuteScalar()
    End Function

    Public Function getProductCodeForASerialNb(ByVal serialNb As String) As String
        Dim sqlStr As String = "SELECT WorkOrder.ProductCode " +
                                "FROM WorkOrderSerialNos INNER JOIN " +
                                "WorkOrder ON WorkOrderSerialNos.WorkOrderID = WorkOrder.WorkOrderID " +
                                "WHERE (WorkOrderSerialNos.SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getProductCodeForASerialNb = cmd.ExecuteScalar()
    End Function

    Public Function getProductCodeForAWorkOrder(ByVal woNb As String) As String
        Dim sqlStr As String = "SELECT ProductCode FROM WorkOrder WHERE (WorkOrderNumber = '" & woNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getProductCodeForAWorkOrder = cmd.ExecuteScalar()
        'CloseConnection()
    End Function

    Public Function getWipStageForASerialNb(ByVal serialNb As String) As String
        Dim sqlStr As String = "SELECT WipStage FROM WorkOrderSerialNos WHERE (SerialNumber = '" & serialNb & "')
                                union all
                                select  WipStage FROM SigmaEms_Archive.dbo.WorkOrderSerialNos WHERE (SerialNumber = '" & serialNb & "')
                                "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.CommandType = CommandType.Text
        ' ExecuteScalar is Nothing when the serial is in neither the live nor the archive table.
        ' Callers universally do wipstage.Contains(...), so return "" rather than Nothing.
        Dim wipResult As Object = cmd.ExecuteScalar()
        If wipResult Is Nothing OrElse wipResult Is DBNull.Value Then Return ""
        Return wipResult.ToString()

    End Function

    Public Function getWorkOrderIdForASerialNb(ByVal serialNb As String) As Long
        Dim sqlStr As String = "SELECT WorkOrderID FROM WorkOrderSerialNos WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getWorkOrderIdForASerialNb = cmd.ExecuteScalar()
    End Function

    Public Function getCurrentStageForASerialNb(ByVal woId As Long, ByVal serialNb As String, ByRef currentStageGroup As String) As String
        Dim sqlStr As String = "eSig_GetCurrentStageForASerialNumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderID", woId)
        cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
        Dim stageArr() As String = Split(cmd.ExecuteScalar, ";")
        getCurrentStageForASerialNb = stageArr(0)
        If stageArr.Length = 2 Then
            currentStageGroup = stageArr(1)
        Else
            currentStageGroup = ""
        End If
    End Function

    Public Function getWoOpSerialNbIdForASerialNb(ByVal woOpId As Long, ByVal slNb As String) As Long
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbID " +
                                "FROM WorkOrderOpSerialNbs " +
                                "WHERE (WorkOrderOperationID = " & woOpId & ") AND (SerialNumber = '" & slNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim tempId As Long = CLng(cmd.ExecuteScalar)
            If tempId = 0 Then
                getWoOpSerialNbIdForASerialNb = -1
            Else
                getWoOpSerialNbIdForASerialNb = tempId
            End If
        Catch ex As Exception
            getWoOpSerialNbIdForASerialNb = -1
        End Try
    End Function
    'Public Function getWoOpSerialNbIdForASerialNb_Temp(ByVal woOpId As Long, ByVal slNb As String) As Long
    '    Dim sqlStr As String = "SELECT WorkOrderOpSerialNbID " +
    '                            "FROM WorkOrderOpSerialNbs_Temp " +
    '                            "WHERE (WorkOrderOperationID = " & woOpId & ") AND (SerialNumber = '" & slNb & "')"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    Try
    '        Dim tempId As Long = CLng(cmd.ExecuteScalar)
    '        If tempId = 0 Then
    '            getWoOpSerialNbIdForASerialNb_Temp = -1
    '        Else
    '            getWoOpSerialNbIdForASerialNb_Temp = tempId
    '        End If
    '    Catch ex As Exception
    '        getWoOpSerialNbIdForASerialNb_Temp = -1
    '    End Try
    'End Function

    Public Function autoStageOutgetWoOpSerialNbIdForASerialNb(ByVal slNb As String) As Long
        Dim sqlStr As String = "eSig_ICTStageOutGetWorkOrderOpSerialNbID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        Try
            Dim tempId As Long = CLng(cmd.ExecuteScalar)
            If tempId = 0 Then
                autoStageOutgetWoOpSerialNbIdForASerialNb = -1
            Else
                autoStageOutgetWoOpSerialNbIdForASerialNb = tempId
            End If
        Catch ex As Exception
            autoStageOutgetWoOpSerialNbIdForASerialNb = -1
        End Try
    End Function



    Public Function AllowReelChangeOver(ByVal CPN As String, ByVal RunID As Long) As Long
        Dim sqlStr As String = "eSig_AllowReelChangeOver"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@CPN", CPN)
        cmd.Parameters.AddWithValue("@RunID", RunID)
        Try
            Dim tempId As Long = CLng(cmd.ExecuteScalar)
            AllowReelChangeOver = tempId
        Catch ex As Exception
            AllowReelChangeOver = -1
        End Try
    End Function
    ' Manual reel change interlock: the ticked reels that still have balance for at least one more
    ' board. Checked PER ROW (per feeder), on that row's own BalanceQty. eSig_AllowReelChangeOver
    ' is per PART NUMBER and only looks at MAX(RunItemID) of that part, so with one part on two
    ' feeders (A1, A2) an exhausted A2 let A1 be changed with balance still on it.
    ' "Exhausted" = BalanceQty < QtyPerBoard - the same rule trg_AfterUpdate_PP_RunItems uses to
    ' swap in an advance reel, so both paths agree on when a reel is finished.
    ' Rows staged in PP_RunItems_Advance are left out: that trigger keeps them ticked on every
    ' update and swaps them itself at exhaustion, and eSig_PpAppendReelChange skips them anyway.
    ' Must be called AFTER the ticks are saved. Returns Nothing if the check could not run.
    Public Function GetSelectedReelsNotExhausted(ByVal runId As Long) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT ri.FeederPosition, ri.ComponentPartNumber, ri.BalanceQty, ri.QtyPerBoard
                                     FROM PP_RunItems ri
                                     WHERE ri.RunID = @RunID
                                       AND ri.SelectForReelChange = 1
                                       AND ri.ReelChanged = 0
                                       AND ri.PcbBatchID IS NULL
                                       AND ISNULL(ri.BalanceQty, 0) >= ISNULL(ri.QtyPerBoard, 0)
                                       AND NOT EXISTS (SELECT 1 FROM PP_RunItems_Advance a
                                                       WHERE a.RunItemID = ri.RunItemID)
                                     ORDER BY ri.FeederPosition", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            Try
                Using sda As New SqlDataAdapter(cmd)
                    sda.Fill(dt)
                End Using
            Catch ex As Exception
                Logger.WriteEntry("GetSelectedReelsNotExhausted failed for RunID " & runId & ": " & ex.Message)
                Return Nothing
            End Try
        End Using
        Return dt
    End Function

    ' Legacy PCB pseudo-rows (FeederPosition 'PCB') of the SAME part that are live at the same time.
    ' The blanket fan-out links a board to every live row, so each board linked now would carry
    ' ALL of their date codes. A normal reel change always closes the old row, so this state only
    ' comes from a manual correction that left its rows open - seen on E26003850-01, where three
    ' rows added on 05-Aug-2026 stayed live and 45 boards got four PCB date codes each.
    ' Returns "part (n open date codes: a, b)" per offending part; empty list if none; Nothing on error.
    Public Function GetPcbPartsWithMultipleLiveRows(ByVal runId As Long) As List(Of String)
        Dim result As New List(Of String)
        Using cmd As New SqlCommand("SELECT ComponentPartNumber, ISNULL(ManufacturerDateCode, '') AS DateCode
                                     FROM PP_RunItems
                                     WHERE RunID = @RunID AND FeederPosition = 'PCB'
                                       AND ReelChanged = 0 AND PcbBatchID IS NULL
                                       AND ComponentPartNumber IN (SELECT ComponentPartNumber FROM PP_RunItems
                                                                   WHERE RunID = @RunID AND FeederPosition = 'PCB'
                                                                     AND ReelChanged = 0 AND PcbBatchID IS NULL
                                                                   GROUP BY ComponentPartNumber
                                                                   HAVING COUNT(*) > 1)
                                     ORDER BY ComponentPartNumber, RunItemID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            Try
                Dim byPart As New Dictionary(Of String, List(Of String))
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim part As String = Convert.ToString(rdr("ComponentPartNumber"))
                        If Not byPart.ContainsKey(part) Then byPart(part) = New List(Of String)
                        byPart(part).Add(Convert.ToString(rdr("DateCode")))
                    End While
                End Using
                For Each kvp In byPart
                    result.Add(kvp.Key & " (" & kvp.Value.Count & " open rows, date codes: " & String.Join(", ", kvp.Value) & ")")
                Next
            Catch ex As Exception
                Logger.WriteEntry("GetPcbPartsWithMultipleLiveRows failed for RunID " & runId & ": " & ex.Message)
                Return Nothing
            End Try
        End Using
        Return result
    End Function

    ' Linking balance gate - opt-in per product PREFIX, same Tbl_ProgramSpecifics shape as the PCB
    ' gates ('FrmStageout' / 'PpLinkBalanceGate' / 'R01' / 'none'). Deleting the row is the rollback.
    ' A lookup failure returns False: never stop the line because the gate could not be read.
    Public Function IsPpLinkBalanceGateEnabledForRun(ByVal runId As Long) As Boolean
        Dim prdCode As String = ""
        Using cmd As New SqlCommand("SELECT PcbaPartNumber FROM PP_Run WHERE RunID = @RunID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            Try
                prdCode = Convert.ToString(cmd.ExecuteScalar())
            Catch ex As Exception
                Logger.WriteEntry("IsPpLinkBalanceGateEnabledForRun failed for RunID " & runId & ": " & ex.Message)
                Return False
            End Try
        End Using
        Dim unused As String = ""
        Return TryGetPcbGate("PpLinkBalanceGate", prdCode, unused)
    End Function

    ' Swaps in every VERIFIED advance reel waiting behind a live reel that can no longer supply a
    ' board. The swap is done by trg_AfterUpdate_PP_RunItems, which only runs on an UPDATE of the
    ' old row - normally the balance decrement when a board is linked. If the advance reel is
    ' verified AFTER the old reel ran out, nothing updates that row any more: the linking balance
    ' stop refuses the next board, so no decrement, so no swap - the line is stuck until someone
    ' edits the row (26400009, feeder 1-2- 3, 29-Sep-2026: verified 20:36, unstuck by a LoadedQty
    ' edit at 20:57). This makes that update itself.
    ' SelectForReelChange is set to 1 explicitly: the trigger's swap step reads the row as it is
    ' in `inserted`, i.e. with this UPDATE's values, and requires SelectForReelChange = 1.
    ' Same exhaustion rule as the trigger (BalanceQty < QtyPerBoard) and VerifiedBy on the advance
    ' row - an unverified advance reel is not swapped in. Returns the number of reels swapped;
    ' 0 on error (logged) - the caller then blocks as before, never links past an empty reel.
    Public Function ApplyVerifiedAdvanceReels(ByVal runId As Long) As Integer
        Using cmd As New SqlCommand("UPDATE ri SET ri.SelectForReelChange = 1
                                     FROM PP_RunItems ri
                                     WHERE ri.RunID = @RunID
                                       AND ri.ReelChanged = 0
                                       AND ri.PcbBatchID IS NULL
                                       AND ISNULL(ri.BalanceQty, 0) < ISNULL(ri.QtyPerBoard, 0)
                                       AND EXISTS (SELECT 1 FROM PP_RunItems_Advance a
                                                   WHERE a.RunItemID = ri.RunItemID
                                                     AND a.VerifiedBy IS NOT NULL)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            Try
                Return cmd.ExecuteNonQuery()
            Catch ex As Exception
                Logger.WriteEntry("ApplyVerifiedAdvanceReels failed for RunID " & runId & ": " & ex.Message)
                Return 0
            End Try
        End Using
    End Function

    ' Live feeder rows that cannot supply one more board (BalanceQty < QtyPerBoard). Linking a board
    ' now would push them negative - that is how the "-ve" rows in the linking form's low-stock grid
    ' get made. Same row filter as the ExceedComponents grid (LoadedQty / QtyPerBoard <> 0).
    ' ignoreLegacyPcbRow: on a PCB-batch-linked run the legacy 'PCB' pseudo-feeder row (if the run
    ' has one) is not what the boards consume - each board takes its own batch row - but the balance
    ' trigger still decrements it per board, so its balance means nothing and must not block.
    ' Returns Nothing if the check itself failed (caller does not block on that).
    Public Function GetFeedersShortForNextBoard(ByVal runId As Long, ByVal ignoreLegacyPcbRow As Boolean) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT FeederPosition, ComponentPartNumber, BalanceQty, QtyPerBoard
                                     FROM PP_RunItems
                                     WHERE RunID = @RunID
                                       AND ReelChanged = 0
                                       AND PcbBatchID IS NULL
                                       AND LoadedQty <> 0 AND QtyPerBoard <> 0
                                       AND BalanceQty < QtyPerBoard
                                       AND (@IgnoreLegacyPcbRow = 0 OR FeederPosition <> 'PCB')
                                     ORDER BY FeederPosition", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            cmd.Parameters.AddWithValue("@IgnoreLegacyPcbRow", If(ignoreLegacyPcbRow, 1, 0))
            Try
                Using sda As New SqlDataAdapter(cmd)
                    sda.Fill(dt)
                End Using
            Catch ex As Exception
                Logger.WriteEntry("GetFeedersShortForNextBoard failed for RunID " & runId & ": " & ex.Message)
                Return Nothing
            End Try
        End Using
        Return dt
    End Function

    ' Priority: 1 = no balance for next board, 2 = low with no advance reel, 3 = advance reel not verified, 4 = verified (auto-swaps).
    Public Function GetReelChangeStatus(ByVal runId As Long, ByVal lowBoards As Integer, ByVal ignoreLegacyPcbRow As Boolean) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT x.Priority, x.FeederPosition AS [Feeder], x.ComponentPartNumber AS [Part Number],
                                            x.QtyPerBoard AS [Qty/Board], x.BalanceQty AS [Balance], x.BoardsLeft AS [Boards Left],
                                            CASE x.AdvVerified WHEN 1 THEN 'Verified' WHEN 0 THEN 'Not verified' ELSE '' END AS [Advance Reel],
                                            CASE x.Priority
                                                 WHEN 1 THEN CASE WHEN x.AdvVerified = 0 THEN 'VERIFY ADVANCE REEL NOW - no balance for next board'
                                                                  ELSE 'CHANGE REEL NOW - no balance for next board' END
                                                 WHEN 2 THEN 'CHANGE REEL - ' + CAST(x.BoardsLeft AS VARCHAR(10)) + ' boards left'
                                                 WHEN 3 THEN 'VERIFY ADVANCE REEL - ' + CAST(x.BoardsLeft AS VARCHAR(10)) + ' boards left'
                                                 ELSE 'Advance reel ready - swaps automatically' END AS [Action]
                                     FROM (SELECT ri.FeederPosition, ri.ComponentPartNumber, ri.QtyPerBoard, ri.LoadedQty,
                                                  ISNULL(ri.BalanceQty, 0) AS BalanceQty,
                                                  CASE WHEN ISNULL(ri.BalanceQty, 0) > 0 THEN ri.BalanceQty / ri.QtyPerBoard ELSE 0 END AS BoardsLeft,
                                                  adv.AdvVerified,
                                                  CASE WHEN adv.AdvVerified = 1 THEN 4
                                                       WHEN ISNULL(ri.BalanceQty, 0) < ri.QtyPerBoard THEN 1
                                                       WHEN adv.AdvVerified = 0 THEN 3
                                                       ELSE 2 END AS Priority
                                           FROM PP_RunItems ri
                                           OUTER APPLY (SELECT MAX(CASE WHEN a.VerifiedBy IS NOT NULL THEN 1 ELSE 0 END) AS AdvVerified
                                                        FROM PP_RunItems_Advance a
                                                        WHERE a.RunItemID = ri.RunItemID) adv
                                           WHERE ri.RunID = @RunID
                                             AND ri.ReelChanged = 0
                                             AND ri.PcbBatchID IS NULL
                                             AND ri.LoadedQty <> 0 AND ri.QtyPerBoard <> 0
                                             AND (@IgnoreLegacyPcbRow = 0 OR ri.FeederPosition <> 'PCB')) x
                                     WHERE CONVERT(FLOAT, x.BalanceQty) / CONVERT(FLOAT, x.LoadedQty) <= 0.10
                                        OR x.BoardsLeft <= @LowBoards
                                     ORDER BY x.Priority, x.BoardsLeft, x.FeederPosition", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            cmd.Parameters.AddWithValue("@LowBoards", lowBoards)
            cmd.Parameters.AddWithValue("@IgnoreLegacyPcbRow", If(ignoreLegacyPcbRow, 1, 0))
            Try
                Using sda As New SqlDataAdapter(cmd)
                    sda.Fill(dt)
                End Using
            Catch ex As Exception
                Logger.WriteEntry("GetReelChangeStatus failed for RunID " & runId & ": " & ex.Message)
                Return Nothing
            End Try
        End Using
        Return dt
    End Function
    ' Every live feeder reel of a run (not just the low ones GetReelChangeStatus lists), for the
    ' reduce-only balance adjustment. RunItemID is returned for the update; hide it in the grid.
    Public Function GetLiveReelsForRun(ByVal runId As Long) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT ri.RunItemID, ri.FeederPosition AS [Feeder], ri.ComponentPartNumber AS [Part Number],
                                            ri.QtyPerBoard AS [Qty/Board], ISNULL(ri.BalanceQty, 0) AS [Balance],
                                            CASE WHEN ISNULL(ri.BalanceQty, 0) > 0 THEN ri.BalanceQty / ri.QtyPerBoard ELSE 0 END AS [Boards Left]
                                     FROM PP_RunItems ri
                                     WHERE ri.RunID = @RunID
                                       AND ri.ReelChanged = 0
                                       AND ri.PcbBatchID IS NULL
                                       AND ri.QtyPerBoard > 0
                                     ORDER BY ri.FeederPosition", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            Try
                Using sda As New SqlDataAdapter(cmd)
                    sda.Fill(dt)
                End Using
            Catch ex As Exception
                Logger.WriteEntry("GetLiveReelsForRun failed for RunID " & runId & ": " & ex.Message)
                Return Nothing
            End Try
        End Using
        Return dt
    End Function

    ' Reduce-only: eSig_ReducePpRunItemBalance enforces qty > 0, a reason, a live reel and
    ' never below 0, and journals the change (PP_RunItemBalanceReduction). There is
    ' deliberately no way to INCREASE a balance from the shop floor.
    Public Function ReducePpRunItemBalance(ByVal runItemId As Integer, ByVal reduceQty As Integer, ByVal reason As String,
                                           ByRef newBalance As Integer, ByRef errMsg As String) As Boolean
        errMsg = ""
        Using cmd As New SqlCommand("dbo.eSig_ReducePpRunItemBalance", SigmaEmsConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.Add("@RunItemID", SqlDbType.Int).Value = runItemId
            cmd.Parameters.Add("@ReduceQty", SqlDbType.Int).Value = reduceQty
            cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = reason
            cmd.Parameters.Add("@ReducedBy", SqlDbType.NVarChar, 50).Value = currentUserName
            Try
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then newBalance = CInt(rdr("NewBalanceQty"))
                End Using
                Return True
            Catch ex As SqlException When ex.Number >= 50010 AndAlso ex.Number <= 50012
                errMsg = ex.Message 'the proc's own rule message, written for the operator
                Return False
            Catch ex As Exception
                Logger.WriteEntry("ReducePpRunItemBalance failed for RunItemID " & runItemId & ": " & ex.Message)
                errMsg = "Balance not reduced: " & ex.Message
                Return False
            End Try
        End Using
    End Function
    Public Function autoStageOutgetWoOpIdForASerialNb(ByVal slNb As String) As Long
        Dim sqlStr As String = "eSig_ICTStageOutGetWorkOrderOperationID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        Try
            Dim tempId As Long = CLng(cmd.ExecuteScalar)
            If tempId = 0 Then
                autoStageOutgetWoOpIdForASerialNb = -1
            Else
                autoStageOutgetWoOpIdForASerialNb = tempId
            End If
        Catch ex As Exception
            autoStageOutgetWoOpIdForASerialNb = -1
        End Try
    End Function

    Public Function appendWoOpSerialNb(ByVal woOpId As Long, ByVal slNb As String, ByVal passFail As String, ByVal remarks As String) As Integer
        Dim sqlStr As String = "eSig_AppendWorkOrderOpSerialNb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        cmd.Parameters.AddWithValue("@Operator", currentUserName)
        cmd.Parameters.AddWithValue("@PassFail", passFail)
        cmd.Parameters.AddWithValue("@Remarks", remarks)
        appendWoOpSerialNb = cmd.ExecuteScalar()
    End Function
    'Public Function appendWoOpSerialNb_Temp(ByVal woOpId As Long, ByVal slNb As String, ByVal passFail As String, ByVal remarks As String) As Integer
    '    Dim sqlStr As String = "eSig_AppendWorkOrderOpSerialNb_Temp"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.StoredProcedure
    '    ' cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbId)
    '    cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
    '    cmd.Parameters.AddWithValue("@SerialNumber", slNb)
    '    cmd.Parameters.AddWithValue("@Operator", currentUserName)
    '    cmd.Parameters.AddWithValue("@PassFail", passFail)
    '    cmd.Parameters.AddWithValue("@Remarks", remarks)
    '    'appendWoOpSerialNb_Temp = cmd.ExecuteScalar()
    '    appendWoOpSerialNb_Temp = cmd.ExecuteNonQuery()
    'End Function

    Public Function appendWoOpSerialNbStageIn(ByVal woOpId As Long, ByVal slNb As String) As Integer
        Dim sqlStr As String = "eSig_AppendWorkOrderOpSerialNbStageIn"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        cmd.Parameters.AddWithValue("@InOperator", currentUserName)
        appendWoOpSerialNbStageIn = cmd.ExecuteScalar()
    End Function


    Public Sub changeWoOpSerialNbStatusStageIn(ByVal woOpSlNbId As Long)
        Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbs " &
                                "SET InOperator = '" & currentUserName & "', InDateTime = '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "' WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    'Public Sub changeWoOpSerialNbStatusStageIn_Temp(ByVal woOpSlNbId As Long)
    '    Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbs_Temp " &
    '                            "SET InOperator = '" & currentUserName & "', InDateTime = '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "' WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    cmd.ExecuteNonQuery()
    'End Sub

    Public Sub SetSerialNumberStatusToBlocked(ByVal SerialNumber As String, wipStage As String)

        wipStage = String.Concat(wipStage, " (Blocked) ", currentUserName)

        Dim cmd As New SqlCommand("UPDATE WorkOrderSerialNos
                                   SET WipStage = @WipStage
                                   WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)

        cmd.Parameters.AddWithValue("@WipStage", wipStage)
        cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)

        cmd.ExecuteNonQuery()
    End Sub

    Public Sub changeWoOpSerialNbStatus(ByVal woOpSlNbId As Long, ByVal passFail As String, ByVal rejectCount As Long, remarks As String)

        Dim outDateTime1 As DateTime = GetServerOutDateTime()
        Dim outDateTime = Format(outDateTime1, "yyyy-MM-dd hh:mm:ss tt") 'Format(Now, "yyyy-MM-dd hh:mm:ss tt"


        If GetOutDateTimeForwoOpSlNbIdStageIn(woOpSlNbId).ToString() = String.Empty Then
            Dim command As New SqlCommand("UPDATE WorkOrderOpSerialNbs 
                               SET  OriginalOutDateTime = @OriginalOutDateTime
                               WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)

            command.Parameters.AddWithValue("@OriginalOutDateTime", outDateTime)
            command.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbId)
            command.ExecuteNonQuery()
        End If

        Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbs " &
                                "SET Operator = '" & currentUserName & "', OutDateTime = '" & outDateTime & "', PassFail = '" & passFail & "', RejectCount = " & rejectCount & ", Remarks = '" & remarks & "'" &
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()

    End Sub
    'Public Sub changeWoOpSerialNbStatus_Temp(ByVal woOpSlNbId As Long, ByVal passFail As String, ByVal rejectCount As Long, remarks As String)

    '    Dim outDateTime1 As DateTime = GetServerOutDateTime()
    '    Dim outDateTime = Format(outDateTime1, "yyyy-MM-dd hh:mm:ss tt") 'Format(Now, "yyyy-MM-dd hh:mm:ss tt"


    '    If GetOutDateTimeForwoOpSlNbIdStageIn_Temp(woOpSlNbId).ToString() = String.Empty Then
    '        Dim command As New SqlCommand("UPDATE WorkOrderOpSerialNbs_Temp 
    '                           SET  OriginalOutDateTime = @OriginalOutDateTime
    '                           WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)

    '        command.Parameters.AddWithValue("@OriginalOutDateTime", outDateTime)
    '        command.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbId)
    '        command.ExecuteNonQuery()
    '    End If

    '    Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbs_Temp " &
    '                            "SET Operator = '" & currentUserName & "', OutDateTime = '" & outDateTime & "', PassFail = '" & passFail & "', RejectCount = " & rejectCount & ", Remarks = '" & remarks & "'" &
    '                            "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    cmd.ExecuteNonQuery()

    'End Sub
    Public Function GetServerOutDateTime()
        Dim sqlStr As String = "eSig_ServerOutDateTime"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure

        Try
            Dim tempId As DateTime = cmd.ExecuteScalar
            GetServerOutDateTime = tempId
        Catch ex As Exception
            GetServerOutDateTime = -1
        End Try
    End Function
    Public Function getLastRejectGroupNb(ByVal woOpSlNbId As Long) As Long
        Dim sqlStr As String = "SELECT COALESCE (MAX(RejectGroupNumber), 0) AS LastRejectGroupNumber " +
                                "FROM WorkOrderOpSerialNbRejections " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastRejectGroupNb = CLng(cmd.ExecuteScalar)
    End Function

    Public Function isPendingForRework(ByVal woOpSlNbId As Long) As Boolean
        Dim sqlStr As String = "SELECT WoOpSlNbRejectID " +
                                "FROM WorkOrderOpSerialNbRejections " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ") AND (ReworkDoneDate IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim pendingRejectId As Long = CLng(cmd.ExecuteScalar)
        If pendingRejectId > 0 Then
            isPendingForRework = True
        Else
            isPendingForRework = False
        End If
    End Function

    ' True if ANY rejection row across all of this serial's stage-out rows still has no
    ' ReworkDoneDate - i.e. rework is genuinely unfinished. Unlike isPendingForRework (one
    ' WorkOrderOpSerialNbID only), this spans the whole serial, for the manual (Rework) clear.
    Public Function HasOpenReworkRejection(ByVal serialNb As String) As Boolean
        Dim query As String = "
            SELECT COUNT(1)
            FROM WorkOrderOpSerialNbs o
            INNER JOIN WorkOrderOpSerialNbRejections r ON r.WorkOrderOpSerialNbID = o.WorkOrderOpSerialNbID
            WHERE o.SerialNumber = @SerialNb AND r.ReworkDoneDate IS NULL"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNb", serialNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return CInt(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    Public Function isDebugCompleted(ByVal woOpSlNbId As Long) As Boolean

        clearDebug(woOpSlNbId)

        Dim sqlStr As String = "SELECT WoOpSlNbRejectID " +
                                "FROM WorkOrderOpSerialNbRejections " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ") AND (DebugDate IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim pendingRejectId As Long = CLng(cmd.ExecuteScalar)
        If pendingRejectId > 0 Then
            isDebugCompleted = False
        Else
            isDebugCompleted = True
        End If
    End Function

    Public Sub clearDebug(woOpSlNbId As Long)

        Dim sqlStr As String = "update WorkOrderOpSerialNbRejections Set DebugBy = Case When DebugINBy Is null Then RejectedBy Else DebugINBy End ,DebugDate = Case When DebugDate Is null Then RejectedDate Else DebugINDate End
                               where DebugDate Is null And WorkOrderOpSerialNbID = '" & woOpSlNbId & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()

    End Sub


    Public Function GetSICDocumentforWO(ByVal ProductID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        Products.ProductID, Operation.Stage, Operation.SICDocumentNo
                              FROM            Products INNER JOIN
                         Operation ON Products.ProductID = Operation.ProductID
                                WHERE        (Products.ProductID = '" + ProductID + "') and Stage<>''and SICDocumentNo is null"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function PPRunItems(ByVal RunID As String) As DataTable


        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select distinct ComponentPartNumber  from PP_RunItems where RunID=" + (RunID) + ""
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function isPendingForDebug(ByVal slNb As String) As Boolean
        Dim sqlStr As String = "SELECT WipStage FROM WorkOrderSerialNos WHERE (SerialNumber = '" & slNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim wipStg = Convert.ToString(cmd.ExecuteScalar)
        If wipStg.Contains("Debug") Then
            isPendingForDebug = True
        Else
            isPendingForDebug = False
        End If
    End Function

    Public Sub clearReworkWipStage(ByVal serialNb As String, ByVal markAsScrap As Boolean)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(REPLACE(WipStage, ' (Rework)', ''), '(Rework)', '') " &
                                "WHERE (SerialNumber = @SerialNb)"
        If markAsScrap = True Then
            sqlStr = "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(REPLACE(WipStage, ' (Rework)', ' (Scrap)'), '(Rework)', '(Scrap)') " &
                               "WHERE (SerialNumber = @SerialNb)"
        End If
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@SerialNb", serialNb)
        cmd.ExecuteNonQuery()

        Dim wipstage = getWipStageForASerialNb(serialNb)

        ' The UPDATE above now strips both the space-prefixed and bare forms of the marker in one
        ' statement, so a second pass can no longer be a no-op - remove the recursion (and its
        ' 1-second UI-thread sleep per level) entirely rather than risk it looping again.
        If wipstage IsNot Nothing AndAlso wipstage.Contains("(Rework)") Then
            Logger.WriteEntry("clearReworkWipStage: WipStage for " & serialNb & " still contains '(Rework)' after clear attempt: '" & wipstage & "'")
        End If

    End Sub

    Public Sub convertWipStageFromDebugToRework(ByVal serialNb As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(WipStage, 'Debug', 'Rework') " &
                                "WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function isScrapDeclared(ByVal woOpSlNbId As Long) As Boolean
        Dim sqlStr As String = "SELECT WoOpSlNbRejectID " +
                                "FROM WorkOrderOpSerialNbRejections " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ") AND (ScrapDeclared = 1)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim scrapDeclaredId As Long = CLng(cmd.ExecuteScalar)
        If scrapDeclaredId > 0 Then
            isScrapDeclared = True
        Else
            isScrapDeclared = False
        End If
    End Function

    Public Function getDefectCodesForADefectType(ByVal defectType As String) As List(Of String)
        Dim defectCodeList As New List(Of String)
        Dim sqlStr As String = "SELECT DefectCode FROM DefectsMaster WHERE (DefectType = '" & defectType & "') ORDER BY DefectCode"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                defectCodeList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getDefectCodesForADefectType = defectCodeList
    End Function

    Public Function getCompDetailsForACompLocationRef(ByVal prdId As Long, ByVal locationRef As String,
                                                      ByRef compPrtNb As String, ByRef compDesc As String, ByRef compPackage As String, Optional workOrder As String = "") As Boolean

        Dim productType = String.Empty

        If Not workOrder = "" Then
            productType = getProductTypeForWoNb(workOrder)
        End If

        Dim productIdList As New List(Of Long)
        productIdList.Add(prdId)

        If productType = "Box Build" Then
            Dim SubAssemblyIdList = GetSubAssemblyForProductId(prdId)

            For Each SubAssembly In SubAssemblyIdList
                productIdList.Add(GetProductIdForProductCode(SubAssembly))
            Next
        End If

        For Each productId In productIdList

            '            Dim dbCommand As New SqlCommand("select ComponentPartNb, CompDescription, Package   
            '  FROM [SigmaEms].[dbo].[ProductBom]
            'WHERE (ProductID = @ProductID) AND (CompLocation LIKE '%' + @CompLocation + '%')", SigmaEmsConn)
            Dim dbCommand As New SqlCommand("select ComponentPartNb, CompDescription, Package,Trim(item) as Item  from(SELECT * FROM ProductBom pb

	                                        CROSS APPLY 

		                                        dbo.FUNC_string_split(pb.CompLocation, ';') fs

                                        WHERE (ProductID = @ProductID) AND (CompLocation LIKE '%' + @CompLocation + '%') )a where trim(Item)=@CompLocation", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@ProductID", productId)
            dbCommand.Parameters.AddWithValue("@CompLocation", locationRef)
            Using myReader As SqlDataReader = dbCommand.ExecuteReader()
                If myReader.HasRows Then
                    Do While myReader.Read()
                        compPrtNb = If(IsDBNull(myReader.GetValue(0)), "", myReader.GetValue(0))
                        compDesc = If(IsDBNull(myReader.GetValue(1)), "", myReader.GetValue(1))
                        compPackage = If(IsDBNull(myReader.GetValue(2)), "", myReader.GetValue(2))
                        Exit Do 'read only first row even if multiple records retrieved
                    Loop
                    Return True
                End If
            End Using
            'myReader.Close()
        Next
        Return False
    End Function

    Public Function getSubAssemblySerialNumbersForParentSerialNumber(parentSerialNumer As String) As List(Of String)
        Dim subAssemblySerialNumbersList As New List(Of String)


        Using dbCommand As New SqlCommand("Report_Sub_Assembly_Serial_Numbers_For_A_Parent_Serial_Number", SigmaEmsConn)

            dbCommand.CommandType = CommandType.StoredProcedure

            dbCommand.Parameters.AddWithValue("@Parent_Serial_Number", parentSerialNumer)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Using dataReader = dbCommand.ExecuteReader()
                If dataReader.HasRows Then
                    While dataReader.Read
                        subAssemblySerialNumbersList.Add(dataReader(4))
                    End While
                End If
            End Using

            Return subAssemblySerialNumbersList
        End Using
    End Function

    Private Function GetSubAssemblyForProductId(productId As Long) As List(Of String)
        Dim subAssemblyList As New List(Of String)
        Try
            Using dbCommand As New SqlCommand("SELECT OperationSubAssemblies.SubAssemblyProductCode
                                               FROM Products INNER JOIN
                                               Operation ON Products.ProductID = Operation.ProductID INNER JOIN
                                               OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID
                                               WHERE (Products.ProductID = @ProductID) AND (OperationSubAssemblies.SubAssemblyPattern = N'Sub Assembly')", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@ProductID", productId)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using dataReader = dbCommand.ExecuteReader()
                    If dataReader.HasRows Then
                        While dataReader.Read
                            subAssemblyList.Add(dataReader(0))
                        End While
                    End If
                End Using

                Return subAssemblyList
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return subAssemblyList
        End Try
    End Function

    Public Sub updateWipStageForASerialNb(ByVal serialNb As String, ByVal wipStage As String, ByVal wipStageGroup As String)
        Dim sqlStr As String = "eSig_UpdateWipStageForASlNb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@slNb", serialNb)
        cmd.Parameters.AddWithValue("@currentStage", wipStage)
        cmd.Parameters.AddWithValue("@currentStageGroup", wipStageGroup)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub StripEmptyBracketsFromWipStage(ByVal serialNb As String)
        Dim cmd As New SqlCommand(
            "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(WipStage, '[]', '') " &
            "WHERE SerialNumber = @SN AND CHARINDEX('[]', WipStage) > 0",
            SigmaEmsConn)
        cmd.Parameters.AddWithValue("@SN", serialNb)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendSubAssemblySerialNbs(ByVal woOpSerialNbID As Long, ByVal subAssyPrdCode As String, ByVal subAssySerialNb As String)
        Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbSubAssemblies (WorkOrderOpSerialNbID, SubAssemblyProductCode, SubAssemblySerialNb) " &
                                "VALUES (" & woOpSerialNbID & ", '" & subAssyPrdCode & "', '" & subAssySerialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getStageForWoOpSlNumId(workOrderOpSlNumId As Long) As String
        Using dbCommand As New SqlCommand("SELECT CONVERT(varchar(50), WorkOrderOperations.OperationSequenceNumber) + '-' + WorkOrderOperations.Stage AS Stage
                                           FROM WorkOrderOperations INNER JOIN
                                           WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
                                           WHERE (WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", workOrderOpSlNumId)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())

        End Using


    End Function

    Public Sub DoStageInForRejectionFlow(rejectionFlowId As Long)
        Try
            Using dbCommand As New SqlCommand("UPDATE TblRejectionFlow
                                               SET InOperator = @InOperator, InDateTime = @InDateTime
                                               WHERE  (RejectionFlowId = @RejectionFlowId)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@InOperator", currentUserName)
                dbCommand.Parameters.AddWithValue("@InDateTime", Now)
                dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Function GetRejectionFlowRejectCount(rejectionFlowId As Long) As Integer
        Using dbCommand As New SqlCommand("SELECT CASE WHEN RejectCount IS NULL THEN 0 ELSE RejectCount END AS RejectionGroup
                                           FROM TblRejectionFlow
                                           WHERE (RejectionFlowId = @RejectionFlowId)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToInt32(dbCommand.ExecuteScalar())

        End Using
    End Function

    Public Sub DoPassStageOutForRejectionFlow(rejectionFlowId As Long, rejectCount As String)
        Try
            Using dbCommand As New SqlCommand("UPDATE TblRejectionFlow
                                               SET OutOperator = @OutOperator, OutDateTime = @OutDateTime, PassFail = @PassFail, RejectCount = @RejectCount, OriginalOutDateTime = @OriginalOutDateTime
                                               WHERE (RejectionFlowId = @RejectionFlowId)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@OutOperator", currentUserName)
                dbCommand.Parameters.AddWithValue("@OutDateTime", Now)
                dbCommand.Parameters.AddWithValue("@PassFail", "P")
                dbCommand.Parameters.AddWithValue("@RejectCount", rejectCount)
                dbCommand.Parameters.AddWithValue("@OriginalOutDateTime", Now)
                dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    ' Closes the serial's currently-open TblRejectionFlow record (if any) outside the normal
    ' pass/fail station flow - used by FrmStageRevertBulk when a unit sitting inside an active
    ' rejection flow ("[...]" WipStage) is stage-reverted, so the flow record isn't left open
    ' pointing at a stage the unit no longer reflects. PassFail = 'M' (Manual) keeps this
    ' distinguishable from a real station P/F outcome; RejectCount is left untouched since this
    ' isn't a rejection event. Returns False if there was no open flow to close.
    Public Function CloseRejectionFlowForManualRevert(serialNumber As String) As Boolean
        Dim rejectionFlowId As Long = GetRejectionFlowId(serialNumber)
        If rejectionFlowId <= 0 Then Return False

        Using dbCommand As New SqlCommand("UPDATE TblRejectionFlow
                                           SET OutOperator = @OutOperator, OutDateTime = @OutDateTime, PassFail = @PassFail, OriginalOutDateTime = @OriginalOutDateTime
                                           WHERE (RejectionFlowId = @RejectionFlowId) AND (OutDateTime IS NULL)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@OutOperator", currentUserName)
            dbCommand.Parameters.AddWithValue("@OutDateTime", Now)
            dbCommand.Parameters.AddWithValue("@PassFail", "M")
            dbCommand.Parameters.AddWithValue("@OriginalOutDateTime", Now)
            dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Return dbCommand.ExecuteNonQuery() > 0

        End Using
    End Function

    ' A fail at a rejection-flow retest stage is recorded as a new reject group on the ORIGINAL booking (the stage that
    ' first sent the board into rework), tagged with the retest stage in FailedAtStage, so ReInspection / Debug / Rework
    ' handle it like any other failure. The retest row in TblRejectionFlow is left open: once Debug / Rework is done the
    ' board retests at the same stage. One transaction - all or nothing.
    Public Function FailRejectionFlowToOriginalBooking(rejectionFlowId As Long, serialNumber As String, defects As DataTable,
                                                       newWipStage As String, ByRef errMsg As String) As Boolean
        errMsg = ""
        If defects Is Nothing OrElse defects.Rows.Count = 0 Then
            errMsg = "No defect details to save."
            Return False
        End If
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                Dim origWoOpSlNbId As Long = 0
                Dim failedAtStage As String = ""
                Using cmd As New SqlCommand("SELECT WorkOrderOpSerialNbID, Stage FROM TblRejectionFlow WHERE RejectionFlowId = @Id", SigmaEmsConn, tx)
                    cmd.Parameters.AddWithValue("@Id", rejectionFlowId)
                    Using rdr As SqlDataReader = cmd.ExecuteReader()
                        If rdr.Read() Then
                            origWoOpSlNbId = Convert.ToInt64(rdr(0))
                            failedAtStage = Convert.ToString(rdr(1))
                        End If
                    End Using
                End Using
                If origWoOpSlNbId = 0 Then
                    tx.Rollback()
                    errMsg = "Rejection flow record not found."
                    Return False
                End If

                Dim rejectGroup As Long
                Using cmd As New SqlCommand("SELECT COALESCE(MAX(RejectGroupNumber), 0) + 1 FROM WorkOrderOpSerialNbRejections WITH (UPDLOCK, HOLDLOCK) WHERE WorkOrderOpSerialNbID = @Id", SigmaEmsConn, tx)
                    cmd.Parameters.AddWithValue("@Id", origWoOpSlNbId)
                    rejectGroup = Convert.ToInt64(cmd.ExecuteScalar())
                End Using

                ' Only these screen fields are copied; keys, group number, FailedAtStage and rejected by/date are set here.
                Dim copyCols As String() = {"DefectCode", "Quantity", "Technology", "ComponentLocation", "DefectDetails",
                                            "ComponentPartNumber", "ComponentDescription", "ComponentPackage",
                                            "RepairAction", "RepairDescription"}
                Dim now1 As DateTime = Now
                Dim saved As Integer = 0
                For Each row As DataRow In defects.Rows
                    If row.RowState = DataRowState.Deleted OrElse row.RowState = DataRowState.Detached Then Continue For
                    If defects.Columns.Contains("DefectCode") = False OrElse IsDBNull(row("DefectCode")) OrElse Convert.ToString(row("DefectCode")).Trim() = "" Then
                        Throw New Exception("A defect has no Defect Code.")
                    End If
                    Using cmd As New SqlCommand()
                        cmd.Connection = SigmaEmsConn
                        cmd.Transaction = tx
                        Dim colList As New List(Of String) From {"WorkOrderOpSerialNbID", "RejectGroupNumber", "RejectedBy", "RejectedDate", "FailedAtStage"}
                        Dim valList As New List(Of String) From {"@WoOp", "@Grp", "@By", "@Date", "@Failed"}
                        cmd.Parameters.AddWithValue("@WoOp", origWoOpSlNbId)
                        cmd.Parameters.AddWithValue("@Grp", rejectGroup)
                        cmd.Parameters.AddWithValue("@By", currentUserName)
                        cmd.Parameters.AddWithValue("@Date", now1)
                        cmd.Parameters.AddWithValue("@Failed", failedAtStage)
                        Dim idx As Integer = 0
                        For Each colName In copyCols
                            Dim v As Object = Nothing
                            If defects.Columns.Contains(colName) AndAlso Not IsDBNull(row(colName)) Then v = row(colName)
                            If colName = "Quantity" AndAlso (v Is Nothing OrElse Convert.ToString(v).Trim() = "") Then v = 1
                            If colName = "Technology" AndAlso v Is Nothing Then v = ""
                            If colName = "DefectDetails" AndAlso v IsNot Nothing Then v = Strings.Left(Convert.ToString(v), 2000)
                            If v Is Nothing Then Continue For
                            idx += 1
                            colList.Add("[" & colName & "]")
                            valList.Add("@c" & idx)
                            cmd.Parameters.AddWithValue("@c" & idx, v)
                        Next
                        cmd.CommandText = "INSERT INTO WorkOrderOpSerialNbRejections (" & String.Join(", ", colList.ToArray()) & ") VALUES (" & String.Join(", ", valList.ToArray()) & ")"
                        cmd.ExecuteNonQuery()
                        saved += 1
                    End Using
                Next
                If saved = 0 Then Throw New Exception("No defect details to save.")

                Using cmd As New SqlCommand("UPDATE WorkOrderOpSerialNbs SET PassFail = 'F', RejectCount = @Grp WHERE WorkOrderOpSerialNbID = @Id", SigmaEmsConn, tx)
                    cmd.Parameters.AddWithValue("@Grp", rejectGroup)
                    cmd.Parameters.AddWithValue("@Id", origWoOpSlNbId)
                    cmd.ExecuteNonQuery()
                End Using

                Using cmd As New SqlCommand("UPDATE WorkOrderSerialNos SET WipStage = @Wip WHERE SerialNumber = @Sn", SigmaEmsConn, tx)
                    cmd.Parameters.AddWithValue("@Wip", newWipStage)
                    cmd.Parameters.AddWithValue("@Sn", serialNumber)
                    cmd.ExecuteNonQuery()
                End Using

                tx.Commit()
                Return True
            Catch ex As Exception
                Try
                    tx.Rollback()
                Catch
                End Try
                WriteException(ex.Message)
                errMsg = ex.Message
                Return False
            End Try
        End Using
    End Function

    ' Retest stage (e.g. "390-FUNCTIONAL TEST") of the booking's LATEST reject group if that group was a rejection-flow
    ' failure; "" when the latest group is a normal fail (or on error).
    Public Function GetLatestRejectGroupFailedAtStage(woOpSlNbId As Long) As String
        Try
            Using cmd As New SqlCommand("SELECT TOP 1 FailedAtStage FROM WorkOrderOpSerialNbRejections
                                         WHERE WorkOrderOpSerialNbID = @Id AND FailedAtStage IS NOT NULL
                                           AND RejectGroupNumber = (SELECT MAX(RejectGroupNumber) FROM WorkOrderOpSerialNbRejections WHERE WorkOrderOpSerialNbID = @Id)", SigmaEmsConn)
                cmd.Parameters.AddWithValue("@Id", woOpSlNbId)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToString(cmd.ExecuteScalar())
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
            Return ""
        End Try
    End Function

    ' For screens that load by serial number: the retest stage of the serial's most recent defect, "" if that defect
    ' was a normal fail.
    Public Function GetFailedAtStageForSerial(serialNumber As String) As String
        Try
            Using cmd As New SqlCommand("SELECT TOP 1 ISNULL(r.FailedAtStage, '')
                                         FROM WorkOrderOpSerialNbs b
                                         INNER JOIN WorkOrderOpSerialNbRejections r ON r.WorkOrderOpSerialNbID = b.WorkOrderOpSerialNbID
                                         WHERE b.SerialNumber = @Sn
                                         ORDER BY r.RejectedDate DESC, r.WoOpSlNbRejectID DESC", SigmaEmsConn)
                cmd.Parameters.AddWithValue("@Sn", serialNumber)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToString(cmd.ExecuteScalar())
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
            Return ""
        End Try
    End Function

    ' Retest stage of each rejection-flow defect on one booking (FailedAtStage set). A group's defects share one
    ' RejectedDate, so the screen matches rows on RejectedDate + DefectCode + ComponentLocation.
    Public Function GetFailedAtStagesForBooking(woOpSlNbId As Long) As DataTable
        Dim dt As New DataTable()
        Try
            Using cmd As New SqlCommand("SELECT RejectedDate, DefectCode, ISNULL(ComponentLocation, '') AS ComponentLocation, FailedAtStage
                                         FROM WorkOrderOpSerialNbRejections
                                         WHERE WorkOrderOpSerialNbID = @Id AND FailedAtStage IS NOT NULL", SigmaEmsConn)
                cmd.Parameters.AddWithValue("@Id", woOpSlNbId)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
        End Try
        Return dt
    End Function

    ' Debug completion for a retest failure: closes only the retest-failure defects (Rework is skipped; the board
    ' returns to the retest stage).
    Public Sub CompleteRejectionFlowDefects(woOpSlNbId As Long, note As String)
        Using cmd As New SqlCommand("UPDATE WorkOrderOpSerialNbRejections
                                     SET ReworkDoneBy = @By, ReworkDoneDate = @Now, ReworkDescription = ISNULL(ReworkDescription, @Note)
                                     WHERE WorkOrderOpSerialNbID = @Id AND FailedAtStage IS NOT NULL AND ReworkDoneDate IS NULL", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@By", currentUserName)
            cmd.Parameters.AddWithValue("@Now", Now)
            cmd.Parameters.AddWithValue("@Note", Strings.Left(note, 400))
            cmd.Parameters.AddWithValue("@Id", woOpSlNbId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function DefectDetailsEntry(woOpSlNbId As Long, rejectCount As String, defectDetails As List(Of DefectDetails)) As Boolean

        Try
            Dim currentDateTime = Now

            For Each defectDetail In defectDetails

                Using dbCommand As New SqlCommand() With
                    {
                    .CommandText = "INSERT INTO WorkOrderOpSerialNbRejections
                                    (RejectGroupNumber, DefectCode, Quantity, Technology, RejectedBy, RejectedDate, 
                                    ComponentLocation, ComponentPartNumber, ComponentDescription, ComponentPackage, 
                                    RepairAction, RepairDescription,WorkOrderOpSerialNbID)
                                    VALUES (@RejectGroupNumber,@DefectCode,@Quantity,@Technology,@RejectedBy,
                                    @RejectedDate,@ComponentLocation,@ComponentPartNumber,@ComponentDescription,
                                    @ComponentPackage,@RepairAction,@RepairDescription,@WorkOrderOpSerialNbID)",
                    .Connection = SigmaEmsConn
                    }

                    dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbId)
                    dbCommand.Parameters.AddWithValue("@RejectGroupNumber", rejectCount)
                    dbCommand.Parameters.AddWithValue("@DefectCode", defectDetail.DefectCode)
                    dbCommand.Parameters.AddWithValue("@Quantity", defectDetail.Quantity)
                    dbCommand.Parameters.AddWithValue("@Technology", defectDetail.Technology)
                    dbCommand.Parameters.AddWithValue("@RejectedBy", currentUserName)
                    dbCommand.Parameters.AddWithValue("@RejectedDate", currentDateTime)
                    dbCommand.Parameters.AddWithValue("@ComponentLocation", defectDetail.ComponentLocation)
                    dbCommand.Parameters.AddWithValue("@RepairDescription", defectDetail.RepairDescription)
                    dbCommand.Parameters.AddWithValue("@ComponentPartNumber", defectDetail.ComponentPartNumber)
                    dbCommand.Parameters.AddWithValue("@ComponentDescription", defectDetail.ComponentDescription)
                    dbCommand.Parameters.AddWithValue("@ComponentPackage", defectDetail.ComponentPackage)
                    dbCommand.Parameters.AddWithValue("@RepairAction", defectDetail.RepairAction)

                    If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                    dbCommand.ExecuteNonQuery()

                End Using
            Next

            Return True
        Catch ex As Exception
            WriteException(ex.Message)
            Return False
        End Try
    End Function

    Public Sub RejectionchecklistEntry(WoOpSlNbRejectID As Long)
        Try
            Using dbCommand As New SqlCommand("INSERT INTO WoReworkChecklist (WoOpSlNbRejectID) VALUES (@WoOpSlNbRejectID)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WoOpSlNbRejectID", WoOpSlNbRejectID)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Function isreworkchecklistfilled(ByVal WoOpSlNbRejectID As Long) As DataTable

        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from WoReworkChecklist where WoOpSlNbRejectID = '" & WoOpSlNbRejectID & "'"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt

    End Function
    Public Function GetreworkscanedBinCode(ByVal CPN As String, ByVal WO As String, ByVal serialno As String)
        Dim dt As DataTable = New DataTable()
        Dim query As String = "Select  top 1 PP_RunItems.ManufacturerPartNo from PP_Run inner join PP_RunItems on PP_RunItems.RunID=PP_Run.RunID
  inner join PP_TraceabilityLinkNewSerialNbs on PP_Run.TraceabilityNumber=PP_TraceabilityLinkNewSerialNbs.TraceabilityNumber
  where ComponentPartNumber='" + CPN + "' and PP_Run.WorkOrderNumber='" + WO + "' and PcbaSerialNumber='" + serialno + "'
  order by RunItemID"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Return (cmd.ExecuteScalar())
    End Function
    Public Function isreworkchecklistallfilled(ByVal WoOpSlNbRejectID As Long) As DataTable

        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from WoReworkChecklist where WoOpSlNbRejectID = '" & WoOpSlNbRejectID & "'
                               and (NominalCompVal is null or ActualCompVal is null or NbofReworkLocPCBA is null or NbofFailLoc is null 
                               or ValMeasuredinGldBrd is null or ActValAftrRework is null or NonRLCComp is null)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt

    End Function

    Public Function getRejectIdforLoc(ByVal woOpSlNbId As Long, ByVal compLoc As String) As Long
        Dim sqlStr As String = "SELECT  MAX(WoOpSlNbRejectID) as Rejectionid from WorkOrderOpSerialNbRejections 
                                where WorkOrderOpSerialNbID ='" & woOpSlNbId & "' and ComponentLocation='" & compLoc & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getRejectIdforLoc = CLng(cmd.ExecuteScalar)

    End Function

    Public Function getRejectId(ByVal woOpSlNbId As Long) As Long
        Dim sqlStr As String = "SELECT  MAX(WoOpSlNbRejectID) as Rejectionid from WorkOrderOpSerialNbRejections where WorkOrderOpSerialNbID ='" & woOpSlNbId & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getRejectId = CLng(cmd.ExecuteScalar)

    End Function

    Public Function getReMarryId(ByVal woOpSlNbId As Long) As Long
        Dim sqlStr As String = "SELECT RemarryID FROM WorkOrderRejectionRemarry 
                                WHERE (WoOpSlNbRejectID = '" & woOpSlNbId & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getReMarryId = CLng(cmd.ExecuteScalar)

    End Function

    Public Sub RejectionMarryEntry(WoOpSlNbRejectID As Long)
        Try
            Using dbCommand As New SqlCommand("INSERT INTO WorkOrderRejectionRemarry (WoOpSlNbRejectID) VALUES (@WoOpSlNbRejectID)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WoOpSlNbRejectID", WoOpSlNbRejectID)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Function isreworkmarrydone(ByVal WoOpSlNbRejectID As Long) As DataTable

        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT *  FROM WorkOrderRejectionRemarry
                                WHERE DateTime IS NULL AND WoOpSlNbRejectID = '" & WoOpSlNbRejectID & "'"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt

    End Function

    Public Function UpdateRejectionMarrySlNb(ByVal woOpSlNbId As Long, ByVal Defectslno As String, ByVal newSlNb As String, rejectid As Long) As Long
        Dim sqlStr As String = "UPDATE WorkOrderRejectionRemarry SET WorkOrderOpSerialNbID='" & woOpSlNbId & "', RejectedSlNb= '" & Defectslno & "', ReplacedSlnb= '" & newSlNb & "', DateTime= '" & Now & "' 
                                WHERE RemarryID = '" & rejectid & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        UpdateRejectionMarrySlNb = cmd.ExecuteNonQuery()

    End Function

    Public Function GetStageGroupForStage(stage As String) As String

        Using dbCommand As New SqlCommand() With
            {
                .Connection = SigmaEmsConn,
                .CommandText = "SELECT StageGroup
                                FROM OperationMasterList
                                WHERE (BookingStage = @BookingStage)"
            }

            dbCommand.Parameters.AddWithValue("@BookingStage", stage)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())

        End Using

    End Function

    Public Function IsStageInDoneForRejectionFlow(rejectionFlowId As Long) As Boolean
        Using dbCommand As New SqlCommand("SELECT CASE WHEN InDateTime IS NULL THEN 0 ELSE 1 END AS IsStageInDone
                                           FROM TblRejectionFlow
                                           WHERE (RejectionFlowId = @RejectionFlowId)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToBoolean(dbCommand.ExecuteScalar())

        End Using
    End Function

    Public Sub appendProcessParameters(ByVal woOpSerialNbID As Long, ByVal prmName As String, ByVal prmValue As String)
        Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbParameters (WorkOrderOpSerialNbID, ParameterName, ParameterValue) " &
                                "VALUES (" & woOpSerialNbID & ", '" & prmName & "', '" & prmValue & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub


    Public Sub appendRejectionflowProcessParameters(ByVal woOpSerialNbID As Long, ByVal prmName As String, ByVal prmValue As String)
        Dim sqlStr As String = "INSERT INTO RejectionFlowOpSerialNbParameters (WorkOrderOpSerialNbID, ParameterName, ParameterValue) " &
                                "VALUES (" & woOpSerialNbID & ", '" & prmName & "', '" & prmValue & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub



    Public Sub PlanMasterAppend(ByVal weekNb As Long, ByVal fromDate As Date, ByVal toDate As Date)
        Dim cmd As New SqlCommand("eSig_PlanMasterAppendNew", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WeekNumber", weekNb)
        cmd.Parameters.AddWithValue("@FromDate", fromDate)
        cmd.Parameters.AddWithValue("@ToDate", toDate)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetDescriptionAndProjectForAProductCode(ByVal PrdCode As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT ProductDescription + ' (' + Project + ')' AS Decript FROM Products WHERE ProductCode = '" & PrdCode & "'"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Try
            GetDescriptionAndProjectForAProductCode = Cmd.ExecuteScalar()
        Catch ex As Exception
            GetDescriptionAndProjectForAProductCode = ""
        End Try
    End Function

    Public Function GetProjectForProductCode(ByVal productCode As String) As String
        Dim cmd As New SqlCommand("SELECT Project FROM Products WHERE ProductCode = @ProductCode", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProductCode", productCode)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Function getStageDetailsForAOpName(ByVal opName As String) As String
        Dim sqlStr As String = "SELECT COALESCE (BookingStage, '') + '!!' + StageGroup AS StageDetails " &
                                "FROM OperationMasterList WHERE (OperationName = '" & opName & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getStageDetailsForAOpName = cmd.ExecuteScalar
    End Function

    Public Function getPrdIdAndWoIdForASerialNb(ByVal serialNb As String, ByRef prdId As Long, ByRef woId As Long) As Boolean
        Dim sqlStr As String = "SELECT WorkOrder.ProductID, WorkOrder.WorkOrderID " &
                                "FROM WorkOrder INNER JOIN WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID " &
                                "WHERE (WorkOrderSerialNos.SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                prdId = CLng(myReader.GetValue(0))
                woId = CLng(myReader.GetValue(1))
                Exit Do 'read only first row
            Loop
            getPrdIdAndWoIdForASerialNb = True
        Else
            getPrdIdAndWoIdForASerialNb = False
        End If
        myReader.Close()
    End Function

    Public Sub appendLoginPermission(ByVal loginName As String, ByVal _project As String, ByVal _stage As String)
        Dim sqlStr As String = "INSERT INTO LoginPermissions (UserLoginName, Project, Stage) " +
                                "VALUES ('" & loginName & "', '" & _project & "', '" & _stage & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getAuthorisedProjectsForUser(ByVal userName As String) As List(Of String)
        Dim sqlStr As String = "SELECT Project FROM LoginPermissions " &
                                "WHERE (UserLoginName = '" & userName & "') " &
                                "GROUP BY Project"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getAuthorisedProjectsForUser = tempList
    End Function

    Public Function GetAuthorisedProjectsAndStagesForUser(ByVal userName As String, stage As String, project As String) As DataTable
        Using dbCommand As New SqlCommand("SELECT TrainingDoneDate, ValidityInDays, SixMonthTrainingDoneDate
                                           FROM LoginPermissions
                                           WHERE ((UserLoginName = @UserLoginName) AND  (Project = @Project) AND (Stage = @Stage))",
                                          SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@UserLoginName", userName)
            dbCommand.Parameters.AddWithValue("@Project", project)
            dbCommand.Parameters.AddWithValue("@Stage", stage)

            Using dataAdapter As New SqlDataAdapter(dbCommand)
                Dim dataTable As New DataTable()
                dataAdapter.Fill(dataTable)
                Return dataTable
            End Using
        End Using

    End Function

    Public Function GetOutDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn As Long) As Object
        Dim cmd As New SqlCommand("SELECT OutDateTime
                                   FROM WorkOrderOpSerialNbs
                                   WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbIdStageIn)
        GetOutDateTimeForwoOpSlNbIdStageIn = cmd.ExecuteScalar
    End Function
    'Public Function GetOutDateTimeForwoOpSlNbIdStageIn_Temp(woOpSlNbIdStageIn As Long) As Object
    '    Dim cmd As New SqlCommand("SELECT OutDateTime
    '                               FROM WorkOrderOpSerialNbs_Temp
    '                               WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)
    '    cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbIdStageIn)
    '    GetOutDateTimeForwoOpSlNbIdStageIn_Temp = cmd.ExecuteScalar
    'End Function

    Public Function GetInDateTimeForwoOpSlNbIdStageIn(woOpSlNbIdStageIn As Long) As Object
        Dim cmd As New SqlCommand("SELECT InDateTime
                                   FROM WorkOrderOpSerialNbs
                                   WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbIdStageIn)
        GetInDateTimeForwoOpSlNbIdStageIn = cmd.ExecuteScalar
    End Function
    'Public Function GetInDateTimeForwoOpSlNbIdStageIn_Temp(woOpSlNbIdStageIn As Long) As Object
    '    Dim cmd As New SqlCommand("SELECT InDateTime
    '                               FROM WorkOrderOpSerialNbs_Temp
    '                               WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)
    '    cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbIdStageIn)
    '    GetInDateTimeForwoOpSlNbIdStageIn_Temp = cmd.ExecuteScalar
    'End Function
    Public Function getAuthorisedStagesForUser(ByVal userName As String) As List(Of String)
        Dim sqlStr As String = "SELECT Stage FROM LoginPermissions " &
                                "WHERE (UserLoginName = '" & userName & "') " &
                                "GROUP BY Stage"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getAuthorisedStagesForUser = tempList
    End Function

    Public Sub appendBackEndBom(ByVal prdId As Long, ByVal WoID As Long)
        Dim cmd As New SqlCommand("eSig_CreateBackendTrace", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ProductID", prdId)
        cmd.Parameters.AddWithValue("@WorkOrderID", WoID)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getWipQtyForAStage(ByVal WoID As Long, ByVal wipStage As String) As Long
        Dim cmd As New SqlCommand("eSig_GetWipQtyForAStage", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderID", WoID)
        cmd.Parameters.AddWithValue("@WipStage", wipStage)
        getWipQtyForAStage = CLng(cmd.ExecuteScalar)
    End Function

    Public Function getLastPanelNb() As Long
        Dim sqlStr As String = "SELECT MAX(PanelNumber) AS LastPanelNb FROM WorkOrderSerialNos"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getLastPanelNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getLastPanelNb = 0
        End Try
    End Function

    Public Function getSerialNbsForAPanelNb(ByVal panelNb As Long) As List(Of String)
        Dim sqlStr As String = "SELECT SerialNumber FROM WorkOrderSerialNos WHERE (LinkedPanelNumber = " & panelNb & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getSerialNbsForAPanelNb = tempList
    End Function

    Public Function getBomComponentsCount(ByVal productID As Long) As Long
        Dim sqlStr As String = "SELECT COUNT(CompID) AS CountOfComponents FROM ProductBom WHERE (ProductID = " & productID & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getBomComponentsCount = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getBomComponentsCount = 0
        End Try
    End Function

    Public Function isPanelNbsCreated(ByVal woId As Long) As Boolean
        Dim sqlStr As String = "SELECT COUNT(PanelNumber) AS CountOfPanelNbs " &
                                "FROM WorkOrderSerialNos " &
                                "WHERE (WorkOrderID = " & woId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        If cmd.ExecuteScalar > 0 Then
            isPanelNbsCreated = True
        Else
            isPanelNbsCreated = False
        End If
    End Function

    Public Function getNbSerialNbsLinkedToPanelNb(ByVal panelNb As Long) As Long
        Dim sqlStr As String = "SELECT COUNT(SerialNumber) AS LinkedSerialNbs FROM WorkOrderSerialNos " &
                                "WHERE (LinkedPanelNumber = " & panelNb & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getNbSerialNbsLinkedToPanelNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getNbSerialNbsLinkedToPanelNb = 0
        End Try
    End Function

    Public Sub updatePanelNb(ByVal serialNb As String, ByVal panelNb As Long)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET LinkedPanelNumber = " & panelNb & " WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function appendSkillLevel(ByVal loginName As String, ByVal operationName As String, ByVal skillLevel As Integer) As Boolean
        Dim sqlStr As String = "INSERT INTO SkillLevels (UserLoginName, OperationName, SkillLevel, UpdatedBy, UpdatedDate) " &
                                "VALUES ('" & loginName & "', '" & operationName & "', " & skillLevel & ", '" & currentUserName & "', '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            cmd.ExecuteNonQuery()
            appendSkillLevel = True
        Catch ex As Exception
            appendSkillLevel = False
        End Try
    End Function

    Public Function getMovedSlNbsCount(ByVal woId As Long) As Long
        Dim sqlStr As String = "SELECT COUNT(WorkOrderOpSerialNbs.WorkOrderOpSerialNbID) AS CountOfSerialNbsMoved " &
                                "FROM WorkOrderOperations INNER JOIN " &
                                "WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID " &
                                "WHERE (WorkOrderOperations.WorkOrderID = " & woId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getMovedSlNbsCount = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getMovedSlNbsCount = -1
            Logger.WriteException(ex.Message, "Error in function getMovedSlNbsCount()")
        End Try
    End Function

    Public Sub deleteWorkOrder(ByVal woId As Long)
        Dim cmd As New SqlCommand("eSig_DeleteWorkOrder", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderID", woId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateDummyWoSlNb(ByVal slNb As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET SerialNumber = SerialNumber + '-" & slNb & "' WHERE (WorkOrderID = 99)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub resetDummyWoSlNb()
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET SerialNumber = LEFT(SerialNumber, 2) WHERE (WorkOrderID = 99)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function isSubAssySlNbAlreadyExist(ByVal subAssySlNb As String) As Boolean
        Dim sqlStr As String = "SELECT WoOpSlNbSubAssyID FROM WorkOrderOpSerialNbSubAssemblies WHERE (SubAssemblySerialNb = '" & subAssySlNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim id As Long = CLng(cmd.ExecuteScalar)
            If id > 0 Then
                isSubAssySlNbAlreadyExist = True
            Else
                isSubAssySlNbAlreadyExist = False
            End If
        Catch ex As Exception
            isSubAssySlNbAlreadyExist = False
        End Try
    End Function

    Public Function getProductCodefrmSubAss(ByVal newslnb As String) As String
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode FROM WorkOrderOpSerialNbSubAssemblies 
                                WHERE WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = '" & newslnb & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim str As String = TryCast(cmd.ExecuteScalar, String)
        If str Is Nothing Then str = ""
        getProductCodefrmSubAss = str
    End Function

    Public Function isLabelPrinted(ByVal artWorkName As String, ByVal slNb As String) As Boolean
        Dim sqlStr As String = "SELECT LabelPrintID FROM WorkOrderLabelPrint " &
                                "WHERE (LabelArtWorkName = '" & artWorkName & "') AND (SerialNumber = '" & slNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim id As Long = CLng(cmd.ExecuteScalar)
            If id > 0 Then
                isLabelPrinted = True
            Else
                isLabelPrinted = False
            End If
        Catch ex As Exception
            isLabelPrinted = False
        End Try
    End Function

    Public Sub appendPrintedLabel(ByVal woId As Long, ByVal artWork As String, ByVal slNb As String)
        Dim sqlStr As String =
        "INSERT INTO WorkOrderLabelPrint " &
        "(WorkOrderID, LabelArtWorkName, SerialNumber, PrintedBy, PrintedDate) " &
        "VALUES (" & woId & ", '" & artWork & "', '" & slNb & "', '" & currentUserName & "', '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "')"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    ''' <summary>
    ''' Generic label print-control: marks a serial's printed-label record(s) as staged-out so the next
    ''' label may print (CentumLabelprint's HasUnstagedPrint gate). Called from FrmStageOut after a
    ''' successful stage-out for EVERY product/stage - a harmless no-op when the serial/stage has no
    ''' printed label. The print log's StageName carries an op-seq prefix (e.g. "155-LABEL PLACEMENT")
    ''' while the stage-out bookingStage is plain ("LABEL PLACEMENT"), so match prefix-tolerantly.
    ''' </summary>
    Public Sub MarkLabelStagedOut(ByVal serialNumber As String, ByVal stageName As String)
        Try
            Dim sqlStr As String =
                "UPDATE Tbl_StageLabelPrint SET IsStagedOut = 1 " &
                "WHERE SerialNumber = @SerialNumber AND IsStagedOut = 0 " &
                "AND (StageName = @Stage OR StageName LIKE '%-' + @Stage)"
            Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
                cmd.CommandType = CommandType.Text
                cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
                cmd.Parameters.AddWithValue("@Stage", stageName)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            ' Non-fatal: the print-control flag is advisory; never block a stage-out on it.
            WriteException(ex.Message)
        End Try
    End Sub

    Public Function getWoIdForAPanelNb(ByVal panelNb As Long) As Long
        Dim sqlStr As String = "SELECT WorkOrderID FROM WorkOrderSerialNos WHERE (PanelNumber = " & panelNb & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getWoIdForAPanelNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getWoIdForAPanelNb = -1
        End Try
    End Function

    Public Function GetPanelNumbesForWoID(woid As Integer) As HashSet(Of Integer)
        Dim sqlStr As String = "select distinct panelnumber from WorkOrderSerialNos where WorkOrderID=" & woid & " and PanelNumber is not null"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim tempList As New HashSet(Of Integer)
        Using myReader As SqlDataReader = cmd.ExecuteReader()
            If myReader.HasRows Then
                Do While myReader.Read()
                    tempList.Add(myReader.GetValue(0))
                Loop
            End If
        End Using
        Return tempList
    End Function

    Public Function IsAlphaNumericSerialNbs(ByVal prdId As Long) As Boolean
        Dim sqlStr As String = "SELECT isnull(AlphaNumericSerialNbs,0) FROM Products WHERE (ProductID = " & prdId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        IsAlphaNumericSerialNbs = CBool(cmd.ExecuteScalar)
    End Function
    Public Function doNotResetSlNb(ByVal prdId As Long) As Boolean
        Dim sqlStr As String = "SELECT DoNotResetSerialNb FROM Products WHERE (ProductID = " & prdId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim result As Object = cmd.ExecuteScalar()

        If result Is Nothing OrElse IsDBNull(result) Then
            Return False  ' Default value when NULL
        End If

        Return CBool(result)
    End Function
    Public Function getNumberOfPriStagesForAPrdCode(ByVal prdCode As String) As Long
        Dim sqlStr As String = "SELECT COUNT(Operation.Stage) AS NbPRIs " &
                                "FROM Products INNER JOIN Operation ON Products.ProductID = Operation.ProductID " &
                                "WHERE (Products.ProductCode = '" & prdCode & "') AND (Operation.Stage = 'PRI TOP' OR Operation.Stage = 'PRI BOT')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getNumberOfPriStagesForAPrdCode = CLng(cmd.ExecuteScalar)
    End Function

    Public Function getFirstPriStageForAPrdCode(ByVal prdCode As String) As String
        Dim sqlStr As String = "SELECT TOP 1 Operation.Stage " &
                                "FROM Products INNER JOIN Operation ON Products.ProductID = Operation.ProductID " &
                                "WHERE (Products.ProductCode = @prdCode) AND (Operation.Stage = 'PRI TOP' OR Operation.Stage = 'PRI BOT') " &
                                "ORDER BY Operation.OperationSequenceNumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@prdCode", prdCode)
        cmd.CommandType = CommandType.Text
        Dim result = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Function getNumberOfPriStagesForAPrdId(ByVal prdId As Long) As Long
        Dim sqlStr As String = "SELECT COUNT(Operation.Stage) AS NbPRIs " &
                                "FROM Products INNER JOIN Operation ON Products.ProductID = Operation.ProductID " &
                                "WHERE (Products.ProductID = " & prdId & ") AND (Operation.Stage = 'PRI TOP' OR Operation.Stage = 'PRI BOT')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getNumberOfPriStagesForAPrdId = CLng(cmd.ExecuteScalar)
    End Function

    Public Function getTraceabilityPrdNamesForAWorkOrder(ByVal wonb As String) As List(Of String)
        Dim sqlStr As String = "select PP_Run.BomProductName from PP_Run where pp_run.WorkOrderNumber='" & wonb & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        tempList.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getTraceabilityPrdNamesForAWorkOrder = tempList
    End Function



    Public Function TraceabilityApprovalrecrds(wonb As String) As List(Of String)
        Dim sqlStr As String = "SELECT STRING_AGG(CAST(TraceabilityNumber AS nvarchar(50)), ','),
                                       STRING_AGG(CAST(QuallityApprovedDate AS nvarchar(50)), ',')
                            FROM PP_Run
                            WHERE WorkOrderNumber = @wonb
                               OR WorkOrderNumber = (SELECT WorkOrderNumber
                                                    FROM WorkOrder
                                                    WHERE WorkOrderID = (SELECT WorkOrderID
                                                                        FROM WorkOrderSerialNos
                                                                        WHERE SerialNumber = @wonb))"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@wonb", wonb)
            Using myReader As SqlDataReader = cmd.ExecuteReader()
                Dim tempList As New List(Of String)
                While myReader.Read()
                    If Not IsDBNull(myReader(0)) Then tempList.Add(myReader(0).ToString())
                    If Not IsDBNull(myReader(1)) Then tempList.Add(myReader(1).ToString())
                End While
                Return tempList
            End Using
        End Using
    End Function


    Public Function isstencilorsqueegeavailable(wonb As String) As Integer

        Dim sqlstr As String = "SELECT  
                                COUNT(*) FROM 

                                (SELECT StencilToolingCode FROM   PP_Run
                                                            WHERE StencilToolingCode is not null and  WorkOrderNumber = @wonb
                                                               OR WorkOrderNumber = (SELECT WorkOrderNumber
                                                                                    FROM WorkOrder
                                                                                    WHERE WorkOrderID = (SELECT WorkOrderID
                                                                                                        FROM WorkOrderSerialNos
                                                                                                        WHERE SerialNumber = @wonb))
                                UNION ALL 
                                SELECT SqueegeeToolingCode FROM   PP_Run
                                                            WHERE SqueegeeToolingCode is not null and WorkOrderNumber = @wonb
                                                               OR WorkOrderNumber = (SELECT WorkOrderNumber
                                                                                    FROM WorkOrder
                                                                                    WHERE WorkOrderID = (SELECT WorkOrderID
                                                                                                        FROM WorkOrderSerialNos
                                                                                                        WHERE SerialNumber = @wonb)) )aS a"
        Using cmd As New SqlCommand(sqlstr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@wonb", wonb)
            isstencilorsqueegeavailable = Convert.ToInt32(cmd.ExecuteScalar)
        End Using

    End Function


    Public Function GetProgramAndRevisonForWorkOrderOperationID(workOrderOperationID As Integer) As String
        Dim cmd As New SqlCommand("SELECT CTQs
                                   FROM WorkOrderOperations
                                   WHERE (WorkOrderOperationID = @WorkOrderOperationID)", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", workOrderOperationID)
        Try
            GetProgramAndRevisonForWorkOrderOperationID = CStr(cmd.ExecuteScalar)
        Catch ex As Exception
            GetProgramAndRevisonForWorkOrderOperationID = String.Empty
        End Try
    End Function


    Public Function GetXRayLocationsForProductId(productId As Integer, xRayOrPth As String) As String

        Using cmd As New SqlCommand()
            If xRayOrPth = "SMT" Then

                cmd.CommandText = "SELECT XRayLocationsForSmt
                                   FROM Products
                                   WHERE (ProductID = @ProductID)"

            ElseIf xRayOrPth = "PTH" Then
                cmd.CommandText = "SELECT XRayLocationsForPth
                                   FROM Products
                                   WHERE (ProductID = @ProductID)"
            End If

            cmd.Connection = SigmaEmsConn
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@ProductID", productId)
            Try
                Return Convert.ToString(cmd.ExecuteScalar)
            Catch ex As Exception
                Return String.Empty
            End Try
        End Using
    End Function


    Public Function getStageGroupForWoOpId(ByVal woOpId As Long) As String
        Dim sqlStr As String = "SELECT StageGroup FROM WorkOrderOperations WHERE (WorkOrderOperationID = " & woOpId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getStageGroupForWoOpId = cmd.ExecuteScalar
    End Function

    Public Function isSerialNbAlreadyExist(ByVal slNb As String) As Boolean
        Dim sqlStr As String = "SELECT WorkOrderSerialNbID FROM WorkOrderSerialNos WHERE (SerialNumber = '" & slNb & "') Union all
SELECT WorkOrderSerialNbID FROM [ctmdb].[SigmaEms_Archive].dbo.WorkOrderSerialNos WHERE (SerialNumber = '" & slNb & "')"

        'If Not SigmaEms_Archive.State = ConnectionState.Open Then SigmaEms_Archive.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        'SigmaEms_Archive.Close()
        cmd.CommandType = CommandType.Text
        Try
            Dim id As Long = CLng(cmd.ExecuteScalar)
            'SigmaEms_Archive.Close()
            If id > 0 Then
                isSerialNbAlreadyExist = True
            Else
                isSerialNbAlreadyExist = False
            End If
        Catch ex As Exception
            isSerialNbAlreadyExist = False
        End Try
    End Function

    Public Function getLastSerialNbForAPattern(ByVal fixedAndDateCodePartOfPattern As String) As String
        Dim sqlStr As String = "SELECT FormattedSerialNumber " &
                                "FROM WorkOrderSerialNos " &
                                "WHERE WorkOrderSerialNbID = " &
                                        "( " &
                                        "SELECT  MAX(WorkOrderSerialNbID) AS LastSlNbId " &
                                        "FROM WorkOrderSerialNos " &
                                        "WHERE (SerialNumber LIKE '%' + '" & fixedAndDateCodePartOfPattern & "' + '%') " &
                                        ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastSerialNbForAPattern = cmd.ExecuteScalar
    End Function

    Public Function createLot(ByVal prdCode As String, ByVal lotCreatedBy As String, ByVal lotType As String) As Long
        Dim Cmd As New SqlCommand("eSig_CreateLot", SigmaEmsConn)
        Cmd.CommandType = CommandType.StoredProcedure
        Cmd.Parameters.AddWithValue("@ProductCode", prdCode)
        Cmd.Parameters.AddWithValue("@LotCreatedBy", lotCreatedBy)
        Cmd.Parameters.AddWithValue("@LotType", lotType)
        createLot = CLng(Cmd.ExecuteScalar)
    End Function

    Public Sub appendLotSerialNbs(ByVal lotId As Long, ByVal serialNb As String, ByVal freshOrScreened As String, ByVal lastReScreenRemarks As String, ByVal lastLotDefectCount As Long)
        Dim sqlStr As String = "INSERT INTO LotInspectionSerialNos (LotID, SerialNumber, FreshOrScreened, LastReScreenRemarks, LastLotDefectCount) " &
                                "VALUES (" & lotId & ", '" & serialNb & "', '" & freshOrScreened & "', '" & lastReScreenRemarks & "', " & lastLotDefectCount & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function changeSubAssySlNb(ByVal WoOpSlNbSubAssyID As Long, ByVal newSlNb As String) As Long
        Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbSubAssemblies " &
                                "SET SubAssemblySerialNb = '" & newSlNb & "' " &
                                "WHERE (WoOpSlNbSubAssyID = " & WoOpSlNbSubAssyID & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        changeSubAssySlNb = cmd.ExecuteNonQuery()
    End Function

    Public Function changeSubAssySlNbinRework(ByVal Defectslno As String, ByVal newSlNb As String) As Long
        Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbSubAssemblies SET SubAssemblySerialNb = '" & newSlNb & "'
                                WHERE SubAssemblySerialNb = '" & Defectslno & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        changeSubAssySlNbinRework = cmd.ExecuteNonQuery()
    End Function

    Public Function isPlanReleasedForWeek(ByVal weekNb As Long) As Boolean
        Dim sqlStr As String = "SELECT PlanID FROM PlanMaster WHERE (WeekNumber = " & weekNb & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim planId As Long = CLng(cmd.ExecuteScalar)
            If planId > 0 Then
                isPlanReleasedForWeek = True
            Else
                isPlanReleasedForWeek = False
            End If
        Catch ex As Exception
            isPlanReleasedForWeek = False
        End Try
    End Function

    Public Sub createOpParameters(ByVal opId As Long)
        Dim Cmd As New SqlCommand("eSig_CreateOperationParameters", SigmaEmsConn)
        Cmd.CommandType = CommandType.StoredProcedure
        Cmd.Parameters.AddWithValue("@OperationID", opId)
        Cmd.ExecuteNonQuery()
    End Sub

    Public Function isStageNotRequired(ByVal opName As String) As Boolean
        Dim sqlStr As String = "SELECT DontCreateStageForTraveller FROM OperationMasterList WHERE (OperationName = '" & opName & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        isStageNotRequired = CBool(cmd.ExecuteScalar)
    End Function

    Public Function getAllSerialNumbersForAWorkOrderId(ByVal woId As Long) As List(Of String)
        Dim sqlStr As String = "SELECT SerialNumber FROM WorkOrderSerialNos WHERE (WorkOrderID = " & woId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        tempList.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getAllSerialNumbersForAWorkOrderId = tempList
    End Function


    Public Function getallserialnumbesforwipstage(ByVal woId As Long, wipstage As String) As List(Of String)
        Dim sqlStr As String = "SELECT SerialNumber FROM WorkOrderSerialNos WHERE WorkOrderID = @woId AND Wipstage = @wipstage  
                                union all
                                SELECT SerialNumber  FROM WorkOrderSerialNos WHERE WorkOrderID = @woId and Wipstage = '001-KITTING'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@woId", woId)
        cmd.Parameters.AddWithValue("@wipstage", wipstage)

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetString(0))
            Loop
        End If
        myReader.Close()
        Return tempList
    End Function

    Public Function getTraceabilityNbForWorkOrderNb(ByVal workOrderNb As String, ByVal topOrBot As String) As Long
        Dim sqlStr As String = "SELECT TraceabilityNumber FROM PP_Run " &
                                "WHERE (WorkOrderNumber = '" & workOrderNb & "') AND (BomProductName LIKE '%" & topOrBot & "%')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getTraceabilityNbForWorkOrderNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getTraceabilityNbForWorkOrderNb = -1
        End Try
    End Function

    ' Returns True if the work order has any operation whose stage group is the SMT group (02-SMT).
    Public Function workOrderHasSmtStage(ByVal workOrderId As Long) As Boolean
        Dim sqlStr As String = "SELECT COUNT(*) FROM WorkOrderOperations WHERE WorkOrderID = @woId AND StageGroup = '02-SMT'"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@woId", workOrderId)
            Return Convert.ToInt32(cmd.ExecuteScalar) > 0
        End Using
    End Function

    ' Returns True if an SMT traceability number (PP_Run) has been created for the work order.
    Public Function smtTraceabilityNumberExistsForWorkOrder(ByVal workOrderNb As String) As Boolean
        Dim sqlStr As String = "SELECT COUNT(*) FROM PP_Run WHERE WorkOrderNumber = @wonb AND TraceabilityNumber IS NOT NULL"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@wonb", workOrderNb)
            Return Convert.ToInt32(cmd.ExecuteScalar) > 0
        End Using
    End Function


    Public Function gettraceabilitydataforWONb(Wonb As String) As DataTable

        Dim dt As New DataTable

        Dim query As String = "dbo.[Report_Traceability_Numbers_For_A_Work_Order]"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@WorkOrderNumber", Wonb)
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt

    End Function


    'Public Function GetSelectiveSolderingparameters() As DataTable
    '    Dim dt As New DataTable

    '    Dim query As String = "select   [SelectiveSolderingParameters] FROM [SigmaEms].[dbo].[MasterList]
    '                            where [SelectiveSolderingParameters] is not null
    '                            Order by ID"

    '    Using cmd As New SqlCommand(query, SigmaEmsConn)
    '        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
    '        Using dataAdapter As New SqlDataAdapter(cmd)
    '            dataAdapter.Fill(dt)
    '        End Using
    '    End Using
    '    Return dt
    'End Function

    Public Function GetSelectiveSolderingparameters(linenumber As String) As DataTable
        Dim dt As New DataTable

        Dim query As String = ""
        If linenumber = "line-4" Then
            query = "select   [SelectiveSolderingParameters] FROM [SigmaEms].[dbo].[MasterList]
                                where [SelectiveSolderingParameters] is not null
                                Order by ID"
        ElseIf linenumber = "line-5" Then
            query = "select   [Selectiveline5parameters] FROM [SigmaEms].[dbo].[MasterList]
                                where [Selectiveline5parameters] is not null
                                Order by ID"
        End If

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using dataAdapter As New SqlDataAdapter(cmd)
                dataAdapter.Fill(dt)
            End Using
        End Using
        Return dt
    End Function






    Public Function isSlNbsLinkedToTraceNb(ByVal traceabilityNb As Long) As Boolean
        Dim sqlStr As String = "SELECT TraceLinkID FROM PP_TraceabilityLink WHERE (TraceabilityNumber = " & traceabilityNb & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim linkId As Long = CLng(cmd.ExecuteScalar)
            If linkId > 0 Then
                isSlNbsLinkedToTraceNb = True
            Else
                isSlNbsLinkedToTraceNb = False
            End If
        Catch ex As Exception
            isSlNbsLinkedToTraceNb = False
        End Try
    End Function

    Public Sub deletePpRun(ByVal traceabilityNumber As Long)
        Dim cmd As New SqlCommand("eSig_DeletePpRun", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
        cmd.CommandTimeout = 600
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getProductIdForACustomerSerialNb(ByVal custSlNb As String, ByVal prdId As Long) As Long
        Dim sqlStr As String = "SELECT WorkOrder.ProductID " &
                                "FROM WorkOrderOpSerialNbSubAssemblies INNER JOIN " &
                                "WorkOrderOpSerialNbs ON WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID INNER JOIN " &
                                "WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID INNER JOIN " &
                                "WorkOrder ON WorkOrderOperations.WorkOrderID = WorkOrder.WorkOrderID " &
                                "WHERE (WorkOrder.ProductID = " & prdId & ") AND (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = '" & custSlNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getProductIdForACustomerSerialNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getProductIdForACustomerSerialNb = -1
            Logger.WriteException(ex.Message, "Error in getProductIdForACustomerSerialNb()")
        End Try
        Logger.WriteEntry("getProductIdForACustomerSerialNb(" & custSlNb & "): " & getProductIdForACustomerSerialNb)
    End Function

    Public Function GetUniqueSubAssemblies(ByVal subAssemblySerialNb As String, ByVal subAssemblyProductCode As String) As Integer

        Dim dbCommand As New SqlCommand("SELECT COUNT(SubAssemblyProductCode) AS IsExists
                                   FROM WorkOrderOpSerialNbSubAssemblies
                                   WHERE (SubAssemblyProductCode = @SubAssemblyProductCode) AND (SubAssemblySerialNb = @SubAssemblySerialNb)", SigmaEmsConn)
        dbCommand.Parameters.AddWithValue("@SubAssemblyProductCode", subAssemblyProductCode)
        dbCommand.Parameters.AddWithValue("@SubAssemblySerialNb", subAssemblySerialNb)

        Try
            GetUniqueSubAssemblies = CInt(dbCommand.ExecuteScalar) '0 For New Entry & 1 For Duplicate
        Catch ex As Exception
            GetUniqueSubAssemblies = 1
            Logger.WriteException(ex.Message, "Error in getNeuronId()")
        End Try
        Logger.WriteEntry("GetUniqueSubAssemblies(" & subAssemblySerialNb & "): " & GetUniqueSubAssemblies)
    End Function

    Public Sub updateValuesInPpBomFromCompMaster()
        Dim cmd As New SqlCommand("eSig_UpdateValuesInPpBomFromCompMaster", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub updateValuesInPpBomFromCompMasterforaprogram(programid As Integer)
        Dim cmd As New SqlCommand("UPDATE  PP_BomItems
SET     ComponentDescription = b.ComponentDescription, MeasurementUnit = b.MeasurementUnit, 
		NominalValue = b.NominalValue, PercentageTolerance = b.PercentageTolerance

FROM PP_BomItems
INNER JOIN
	(
	SELECT ComponentPartNumber, ComponentDescription, MeasurementUnit, NominalValue, PercentageTolerance, a.BomItemID
	FROM   ComponentMaster
	INNER JOIN
		(
		SELECT  Case when len(CPNWithPrefix)>0 and CPNWithPrefix is not null then CPNWithPrefix else

		trim(REPLACE(LEFT(Products.Project, 4), '-', '')) + PP_BomItems.ComponentPartNumber END as  CompPartNb, PP_BomItems.BomItemID
		FROM    PP_Bom INNER JOIN
				 PP_BomItems ON PP_Bom.BomProductID = PP_BomItems.BomProductID INNER JOIN
				 Products ON PP_Bom.PcbaPartNumber = Products.ProductCode 
				 inner join Productbom B on Products.ProductID = B.ProductID and B.ComponentPartNb = PP_BomItems.ComponentPartNumber
				 
				 where PP_Bom.BomProductID=@BomProductID
		) AS a
		ON ComponentMaster.ComponentPartNumber = a.CompPartNb ) AS b
	ON PP_BomItems.BomItemID = b.BomItemID", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@BomProductID", programid)
        cmd.ExecuteNonQuery()
    End Sub
    Public Function getCustomerAddress(ByVal custName As String) As String

        Dim cmd As New SqlCommand("SELECT CustomerAddress FROM Customers WHERE (CustomerName = '" & custName & "')", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getCustomerAddress = cmd.ExecuteScalar

    End Function

    Public Function getCoCFormatName(ByVal custName As String) As String
        Dim cmd As New SqlCommand("SELECT CoCFormatName FROM Customers WHERE (CustomerName = '" & custName & "')", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getCoCFormatName = cmd.ExecuteScalar
    End Function

    Public Function getPrdDetailsForASerialNb(ByVal serialNb As String) As String
        Dim cmd As New SqlCommand("eSig_GetProductDetailsForCoC", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
        cmd.CommandType = CommandType.StoredProcedure
        getPrdDetailsForASerialNb = cmd.ExecuteScalar
    End Function

    Public Function getLastDespatchNb() As Long
        Dim cmd As New SqlCommand("SELECT COALESCE (MAX(DespatchNumber), 0) AS LastDespatchNb FROM Despatch", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastDespatchNb = CLng(cmd.ExecuteScalar)
    End Function

    Public Function getWoSeriesForDespatch(ByVal despatchId As Integer) As String
        Dim cmd As New SqlCommand("SELECT WoSeries FROM Despatch WHERE DespatchID = @DespatchID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@DespatchID", despatchId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Sub updateDespatchWoSeries(ByVal despatchId As Integer, ByVal woSeries As String)
        Dim cmd As New SqlCommand("UPDATE Despatch SET WoSeries = @WoSeries WHERE DespatchID = @DespatchID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@WoSeries", woSeries)
        cmd.Parameters.AddWithValue("@DespatchID", despatchId)
        cmd.ExecuteNonQuery()
    End Sub

    ' WO series of a serial's work order: "ESC", "ECN", or "STD" for every other series (E26..., etc.). "" if the
    ' serial is not found.
    Public Function getWoSeriesForSerialNb(ByVal serialNb As String) As String
        Using cmd As New SqlCommand("SELECT TOP 1 CASE WHEN w.WorkOrderNumber LIKE 'ESC%' THEN 'ESC'
                                                       WHEN w.WorkOrderNumber LIKE 'ECN%' THEN 'ECN' ELSE 'STD' END
                                     FROM WorkOrderSerialNos ws INNER JOIN WorkOrder w ON w.WorkOrderID = ws.WorkOrderID
                                     WHERE ws.SerialNumber = @SerialNumber", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Distinct WO series ("ESC" / "ECN" / "STD") of the serials already saved in a despatch.
    Public Function getSerialWoSeriesInDespatch(ByVal despatchId As Integer) As List(Of String)
        Dim list As New List(Of String)
        Using cmd As New SqlCommand("SELECT DISTINCT CASE WHEN w.WorkOrderNumber LIKE 'ESC%' THEN 'ESC'
                                                          WHEN w.WorkOrderNumber LIKE 'ECN%' THEN 'ECN' ELSE 'STD' END
                                     FROM DespatchSerialNumbers d
                                     INNER JOIN WorkOrderSerialNos ws ON ws.SerialNumber = d.SerialNumber
                                     INNER JOIN WorkOrder w ON w.WorkOrderID = ws.WorkOrderID
                                     WHERE d.DespatchID = @DespatchID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@DespatchID", despatchId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    list.Add(rdr.GetString(0))
                End While
            End Using
        End Using
        Return list
    End Function

    ' Sets Despatch.WoSeries from the serials actually in the despatch: "ESC" / "ECN" when it holds serials of that
    ' series, NULL otherwise. Returns the value set ("" for NULL).
    Public Function refreshDespatchWoSeries(ByVal despatchId As Integer) As String
        Using cmd As New SqlCommand("DECLARE @s VARCHAR(10) =
                                         (SELECT TOP 1 CASE WHEN w.WorkOrderNumber LIKE 'ESC%' THEN 'ESC' ELSE 'ECN' END
                                          FROM DespatchSerialNumbers d
                                          INNER JOIN WorkOrderSerialNos ws ON ws.SerialNumber = d.SerialNumber
                                          INNER JOIN WorkOrder w ON w.WorkOrderID = ws.WorkOrderID
                                          WHERE d.DespatchID = @DespatchID
                                            AND (w.WorkOrderNumber LIKE 'ESC%' OR w.WorkOrderNumber LIKE 'ECN%')
                                          ORDER BY 1 DESC);
                                     UPDATE Despatch SET WoSeries = @s WHERE DespatchID = @DespatchID;
                                     SELECT ISNULL(@s, '');", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@DespatchID", despatchId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return Convert.ToString(cmd.ExecuteScalar())
        End Using
    End Function

    Public Function getDespatchFaiUploadedAt(ByVal despatchId As Integer) As String
        Dim cmd As New SqlCommand("SELECT COALESCE(CONVERT(VARCHAR,DeltaFaiUploadedAt,120),'') FROM Despatch WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Function getDespatchFaiFilePath(ByVal despatchId As Integer) As String
        Dim cmd As New SqlCommand("SELECT COALESCE(DeltaFaiFilePath,'') FROM Despatch WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Function getAllCocSignatures() As DataTable
        Dim dt As New DataTable()
        Dim cmd As New SqlCommand("SELECT SignatureID, EmployeeId, PersonName, Designation, IsActive FROM CocSignatures ORDER BY SignatureID", SigmaEmsConn)
        Using da As New SqlDataAdapter(cmd)
            da.Fill(dt)
        End Using
        Return dt
    End Function

    Public Sub upsertCocSignature(ByVal signatureId As Integer, ByVal employeeId As String,
                                  ByVal personName As String, ByVal designation As String,
                                  ByVal imageBytes As Byte(), ByVal isActive As Boolean)
        Dim sql As String
        Dim isUpdate As Boolean = signatureId > 0 AndAlso doesCocSignatureExist(signatureId)
        If isUpdate Then
            sql = "UPDATE CocSignatures SET EmployeeId = @Emp, PersonName = @Name, Designation = @Desig, " &
                  "       ImageBytes = @Img, IsActive = @Active WHERE SignatureID = @ID"
        Else
            sql = "INSERT INTO CocSignatures (EmployeeId, PersonName, Designation, ImageBytes, IsActive) " &
                  "VALUES (@Emp, @Name, @Desig, @Img, @Active)"
        End If
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@Emp", If(employeeId, ""))
        cmd.Parameters.AddWithValue("@Name", If(personName, ""))
        cmd.Parameters.AddWithValue("@Desig", If(designation, ""))
        Dim imgParam As SqlParameter = cmd.Parameters.Add("@Img", SqlDbType.VarBinary)
        imgParam.Value = If(imageBytes, CType(DBNull.Value, Object))
        cmd.Parameters.AddWithValue("@Active", isActive)
        If isUpdate Then
            cmd.Parameters.AddWithValue("@ID", signatureId)
        End If
        cmd.ExecuteNonQuery()
    End Sub

    Private Function doesCocSignatureExist(ByVal signatureId As Integer) As Boolean
        Dim cmd As New SqlCommand("SELECT COUNT(*) FROM CocSignatures WHERE SignatureID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ID", signatureId)
        Return CInt(cmd.ExecuteScalar()) > 0
    End Function

    Public Function getDespatchFaiApprovedAt(ByVal despatchId As Integer) As String
        Dim cmd As New SqlCommand("SELECT COALESCE(CONVERT(VARCHAR,DeltaFaiApprovedAt,120),'') FROM Despatch WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Function getDespatchCocGeneratedAt(ByVal despatchId As Integer) As String
        Dim cmd As New SqlCommand("SELECT COALESCE(CONVERT(VARCHAR,CocGeneratedAt,120),'') FROM Despatch WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Sub updateDespatchFaiUploaded(ByVal despatchId As Integer, ByVal filePath As String, ByVal userName As String)
        Dim cmd As New SqlCommand("UPDATE Despatch SET DeltaFaiFilePath = @FilePath, DeltaFaiUploadedBy = @User, DeltaFaiUploadedAt = GETDATE() WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@FilePath", filePath)
        cmd.Parameters.AddWithValue("@User", userName)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateDespatchFaiApproved(ByVal despatchId As Integer, ByVal userName As String)
        Dim cmd As New SqlCommand("UPDATE Despatch SET DeltaFaiApprovedBy = @User, DeltaFaiApprovedAt = GETDATE() WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@User", userName)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateDespatchCocGenerated(ByVal despatchId As Integer, ByVal userName As String)
        Dim cmd As New SqlCommand("UPDATE Despatch SET CocGeneratedBy = @User, CocGeneratedAt = GETDATE() WHERE DespatchID = @ID AND CocGeneratedAt IS NULL", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@User", userName)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateDespatchCocPrinted(ByVal despatchId As Integer, ByVal userName As String, ByVal token As String)
        Dim cmd As New SqlCommand("UPDATE Despatch SET CocPrintedBy = @User, CocPrintedAt = GETDATE(), GateReleaseToken = @Token WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@User", userName)
        cmd.Parameters.AddWithValue("@Token", token)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getDespatchGateReleaseToken(ByVal despatchId As Integer) As String
        Dim cmd As New SqlCommand("SELECT COALESCE(GateReleaseToken,'') FROM Despatch WHERE DespatchID = @ID", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ID", despatchId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return ""
        Return result.ToString()
    End Function

    Public Function getInternalSlNbForCutomerSlNb(ByVal customerSlNb As String, ByVal prdCode As String) As String
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbs.SerialNumber  
                                FROM WorkOrderOpSerialNbSubAssemblies INNER JOIN  
                                WorkOrderOpSerialNbs ON WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID INNER JOIN 
                               WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID INNER JOIN
                                WorkOrder ON WorkOrderOperations.WorkOrderID = WorkOrder.WorkOrderID 
                                WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = '" & customerSlNb & "') AND (WorkOrder.ProductCode = '" & prdCode & "') AND 
                                (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Customer Serial No.')
                                union all
                                SELECT WorkOrderOpSerialNbs.SerialNumber  
                                FROM WorkOrderOpSerialNbSubAssemblies INNER JOIN  
                                WorkOrderOpSerialNbs ON WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID INNER JOIN 
                               WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID INNER JOIN
                                WorkOrder ON WorkOrderOperations.WorkOrderID = WorkOrder.WorkOrderID 
                                WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = '" & customerSlNb & "')  AND 
                                (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Logo Customer SN') 
                                union all
                                SELECT  WOS.SerialNumber  
                                FROM   ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbSubAssemblies WOP  INNER JOIN  
                                    ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbs WOS ON WOP.WorkOrderOpSerialNbID = WOS.WorkOrderOpSerialNbID INNER JOIN 
                                ctmdb.SigmaEms_Archive.dbo.WorkOrderOperations ON WOS.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID INNER JOIN
                                    ctmdb.SigmaEms_Archive.dbo.WorkOrder WO ON WorkOrderOperations.WorkOrderID = WO.WorkOrderID 
                                WHERE (WOP.SubAssemblySerialNb = '" & customerSlNb & "') AND (WO.ProductCode = '" & prdCode & "') AND 
                                (WOP.SubAssemblyProductCode = 'Customer Serial No.')
                                union all
                                    select SerialNumber from WorkOrderOpSerialNbs where WorkOrderOpSerialNbID  in 
                                    (select WorkOrderOpSerialNbID from WorkOrderOpSerialNbSubAssemblies where SubAssemblySerialNb = '" & customerSlNb & "' and (SubAssemblyProductCode = 'IWR Number' or SubAssemblyProductCode = 'Sl. No. - KIT BOX'))

                                "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim str As String = TryCast(cmd.ExecuteScalar, String)
        If str Is Nothing Then str = ""
        getInternalSlNbForCutomerSlNb = str
    End Function

    Public Function getCustomerSlNbForInternalSlNb(ByVal internalSlNb As String) As String
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb  
                                 FROM WorkOrderOpSerialNbs INNER JOIN 
                                 WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID  
                                WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Customer Serial No.') AND (WorkOrderOpSerialNbs.SerialNumber = '" & internalSlNb & "')
union all
 
SELECT WOS.SubAssemblySerialNb  
                                 FROM  ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbs WS INNER JOIN 
                                  ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbSubAssemblies WOS ON WS.WorkOrderOpSerialNbID = WOS.WorkOrderOpSerialNbID  
                                WHERE (WOS.SubAssemblyProductCode = 'Customer Serial No.') AND (WS.SerialNumber = '" & internalSlNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim str As String = TryCast(cmd.ExecuteScalar, String)
        If str Is Nothing Then str = ""
        getCustomerSlNbForInternalSlNb = str
    End Function

    Public Function getDespatchNb(ByVal serialNb As String) As Long
        Dim sqlStr As String = "SELECT Despatch.DespatchNumber " &
                                "FROM Despatch INNER JOIN " &
                                "DespatchSerialNumbers ON Despatch.DespatchID = DespatchSerialNumbers.DespatchID " &
                                "WHERE (DespatchSerialNumbers.SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim despNb As Long = CLng(cmd.ExecuteScalar)
            getDespatchNb = despNb
        Catch ex As Exception
            getDespatchNb = -1
        End Try
    End Function

    Public Function GetDespatchHeaderForDelete(ByVal despatchNumber As Integer) As DataTable
        Dim query As String = "SELECT DespatchID, DespatchNumber, ShipmentDate, CustomerName, CustomerAddress, " &
                              "ProductCode, ProductDescription, PurchaseOrderNumber, InvoiceNumber, DespatchQty, " &
                              "SubmittedBy, SubmittedDate, ReviewedOrCertifiedBy, ReviewedOrCertifiedDate, " &
                              "ApprovedBy, ApprovedDate, Remarks " &
                              "FROM Despatch WHERE DespatchNumber = @DespatchNumber"
        Dim dt As New DataTable()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@DespatchNumber", despatchNumber)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                dt.Load(reader)
            End Using
        End Using
        Return dt
    End Function

    Public Function GetDespatchSerialsForDelete(ByVal despatchId As Integer) As DataTable
        Dim query As String = "SELECT SerialNumber, CustomerSerialNumber, ConcessionNumber " &
                              "FROM DespatchSerialNumbers WHERE DespatchID = @DespatchID"
        Dim dt As New DataTable()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@DespatchID", despatchId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                dt.Load(reader)
            End Using
        End Using
        Return dt
    End Function

    Public Sub DeleteDespatchWithTransaction(ByVal despatchId As Integer)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sqlTransaction = SigmaEmsConn.BeginTransaction()
        Try
            Dim cmdSerials As New SqlCommand("DELETE FROM DespatchSerialNumbers WHERE DespatchID = @DespatchID", SigmaEmsConn)
            cmdSerials.Transaction = sqlTransaction
            cmdSerials.Parameters.AddWithValue("@DespatchID", despatchId)
            cmdSerials.ExecuteNonQuery()

            Dim cmdDespatch As New SqlCommand("DELETE FROM Despatch WHERE DespatchID = @DespatchID", SigmaEmsConn)
            cmdDespatch.Transaction = sqlTransaction
            cmdDespatch.Parameters.AddWithValue("@DespatchID", despatchId)
            cmdDespatch.ExecuteNonQuery()

            sqlTransaction.Commit()
        Catch ex As Exception
            sqlTransaction.Rollback()
            Throw
        End Try
    End Sub


    ' ===== Stage-In Idle Time Monitoring (Paste Printing) =====

    ' Returns True if this Work Order + Stage is currently idle-blocked.
    Public Function IsStageInBlocked(ByVal workOrder As String, ByVal stage As String) As Boolean
        Dim query As String = "SELECT IsBlocked FROM StageInIdleMonitor " &
                              "WHERE WorkOrder = @WorkOrder AND Stage = @Stage"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrder", workOrder)
            cmd.Parameters.AddWithValue("@Stage", stage)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return False
            Return Convert.ToBoolean(result)
        End Using
    End Function

    ' Minutes since the last STAGE IN scan for this WO+Stage (server time).
    ' Returns -1 if there is no prior scan (treat as first serial).
    Public Function GetMinutesSinceLastStageInScan(ByVal workOrder As String, ByVal stage As String) As Integer
        Dim query As String = "SELECT DATEDIFF(MINUTE, LastScanAt, GETDATE()) FROM StageInIdleMonitor " &
                              "WHERE WorkOrder = @WorkOrder AND Stage = @Stage AND LastScanAt IS NOT NULL"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrder", workOrder)
            cmd.Parameters.AddWithValue("@Stage", stage)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return -1
            Return Convert.ToInt32(result)
        End Using
    End Function

    ' Records a successful STAGE IN scan (sets LastScanAt = now). Upsert by WO+Stage.
    Public Sub RecordStageInScan(ByVal workOrder As String, ByVal stage As String, ByVal productCode As String, ByVal serialNumber As String)
        Dim query As String = "UPDATE StageInIdleMonitor " &
                              "SET LastScanAt = GETDATE(), LastScanSerial = @Serial, ProductCode = @Product " &
                              "WHERE WorkOrder = @WorkOrder AND Stage = @Stage; " &
                              "IF @@ROWCOUNT = 0 " &
                              "INSERT INTO StageInIdleMonitor (WorkOrder, Stage, ProductCode, LastScanAt, LastScanSerial, IsBlocked) " &
                              "VALUES (@WorkOrder, @Stage, @Product, GETDATE(), @Serial, 0);"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrder", workOrder)
            cmd.Parameters.AddWithValue("@Stage", stage)
            cmd.Parameters.AddWithValue("@Product", If(productCode, ""))
            cmd.Parameters.AddWithValue("@Serial", If(serialNumber, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Raises the idle block for this WO+Stage. Upsert by WO+Stage; clears any prior unblock info.
    Public Sub BlockStageInForIdle(ByVal workOrder As String, ByVal stage As String, ByVal productCode As String, ByVal lastSerial As String, ByVal idleMinutes As Integer)
        Dim query As String = "UPDATE StageInIdleMonitor " &
                              "SET IsBlocked = 1, BlockedAt = GETDATE(), IdleMinutes = @IdleMinutes, " &
                              "LastScanSerial = @Serial, ProductCode = @Product, " &
                              "UnblockedBy = NULL, UnblockedAt = NULL, UnblockReason = NULL " &
                              "WHERE WorkOrder = @WorkOrder AND Stage = @Stage; " &
                              "IF @@ROWCOUNT = 0 " &
                              "INSERT INTO StageInIdleMonitor (WorkOrder, Stage, ProductCode, LastScanSerial, IsBlocked, BlockedAt, IdleMinutes) " &
                              "VALUES (@WorkOrder, @Stage, @Product, @Serial, 1, GETDATE(), @IdleMinutes);"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrder", workOrder)
            cmd.Parameters.AddWithValue("@Stage", stage)
            cmd.Parameters.AddWithValue("@Product", If(productCode, ""))
            cmd.Parameters.AddWithValue("@Serial", If(lastSerial, ""))
            cmd.Parameters.AddWithValue("@IdleMinutes", idleMinutes)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Returns all currently idle-blocked rows (for the IPQA unblock form grid).
    Public Function GetBlockedStageInList() As DataTable
        Dim query As String = "SELECT MonitorID, WorkOrder, Stage, ProductCode, BlockedAt, IdleMinutes, LastScanSerial " &
                              "FROM StageInIdleMonitor WHERE IsBlocked = 1 ORDER BY BlockedAt"
        Dim dt As New DataTable()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                dt.Load(reader)
            End Using
        End Using
        Return dt
    End Function

    ' Clears the block (IPQA/Admin). Resets LastScanAt = now so the next scan won't immediately re-block.
    Public Sub UnblockStageInIdle(ByVal monitorId As Integer, ByVal unblockedBy As String, ByVal reason As String)
        Dim query As String = "INSERT INTO StageInIdleBlockHistory " &
                              "(MonitorID, WorkOrder, Stage, ProductCode, BlockedAt, IdleMinutes, LastScanSerial, UnblockedBy, UnblockedAt, UnblockReason) " &
                              "SELECT MonitorID, WorkOrder, Stage, ProductCode, BlockedAt, IdleMinutes, LastScanSerial, @UnblockedBy, GETDATE(), @Reason " &
                              "FROM StageInIdleMonitor WHERE MonitorID = @MonitorID; " &
                              "UPDATE StageInIdleMonitor " &
                              "SET IsBlocked = 0, UnblockedBy = @UnblockedBy, UnblockedAt = GETDATE(), " &
                              "UnblockReason = @Reason, LastScanAt = GETDATE() " &
                              "WHERE MonitorID = @MonitorID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@MonitorID", monitorId)
            cmd.Parameters.AddWithValue("@UnblockedBy", If(unblockedBy, ""))
            cmd.Parameters.AddWithValue("@Reason", If(reason, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub


    ' ===== AOI line qualification (FrmAutoStageAOINew) =====

    ' Returns WorkOrder.SMTLine (configured qualified lines) for the work order of a serial number.
    Public Function GetWorkOrderSmtLine(ByVal serialNumber As String) As String
        Dim query As String = "SELECT TOP 1 wo.SMTLine FROM WorkOrder wo " &
                              "INNER JOIN WorkOrderSerialNos s ON s.WorkOrderID = wo.WorkOrderID " &
                              "WHERE s.SerialNumber = @SerialNumber"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Returns the production line configured for an AOI machine ID (Tbl_ProgramSpecifics), or "" if not mapped.
    Public Function GetAoiMachineLine(ByVal machineId As String) As String
        Dim query As String = "SELECT SpecificReturnValue FROM Tbl_ProgramSpecifics " &
                              "WHERE ProgramName = 'FrmAutoStageAOINew' AND MethodName = 'AoiMachineLine' AND SpecificValue = @MachineId"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@MachineId", machineId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Returns WorkOrder.SMTLine for a work order number OR a serial number, or "" if not found/blank.
    Public Function GetSmtLineForWoNb(ByVal woNb As String) As String
        Dim query As String = "SELECT SMTLine FROM WorkOrder WHERE WorkOrderNumber = @WoNb " &
                              "OR WorkOrderID = (SELECT WorkOrderID FROM WorkOrderSerialNos WHERE SerialNumber = @WoNb)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Updates WorkOrder.SMTLine for a work order number OR a serial number (quality line override from FrmBlockUnblock).
    Public Sub UpdateWorkOrderSmtLine(ByVal woNb As String, ByVal smtLine As String)
        Dim query As String = "UPDATE WorkOrder SET SMTLine = @SmtLine WHERE WorkOrderNumber = @WoNb " &
                              "OR WorkOrderID = (SELECT WorkOrderID FROM WorkOrderSerialNos WHERE SerialNumber = @WoNb)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SmtLine", If(smtLine, ""))
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Returns Products.SMTLine (qualified lines selected in Product Master) for a product code, or "" if blank.
    Public Function GetSmtLineForProductCode(ByVal productCode As String) As String
        Dim query As String = "SELECT TOP 1 SMTLine FROM Products WHERE ProductCode = @ProductCode ORDER BY ProductID DESC"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductCode", productCode)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Returns Products.SMTLine (qualified lines selected in Product Master) for a product id, or "" if blank.
    Public Function GetSmtLineForProductId(ByVal productId As Long) As String
        Dim query As String = "SELECT SMTLine FROM Products WHERE ProductID = @ProductID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductID", productId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Returns WorkOrder.SelectiveLine (qualified selective-soldering lines for the work order) for a work order number OR a serial number, or "" if blank.
    Public Function GetSelectiveLineForWoNb(ByVal woNb As String) As String
        Dim query As String = "SELECT SelectiveLine FROM WorkOrder WHERE WorkOrderNumber = @WoNb " &
                              "OR WorkOrderID = (SELECT WorkOrderID FROM WorkOrderSerialNos WHERE SerialNumber = @WoNb)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Updates WorkOrder.SelectiveLine for a work order number OR a serial number (quality line override from FrmBlockUnblock).
    Public Sub UpdateWorkOrderSelectiveLine(ByVal woNb As String, ByVal selectiveLine As String)
        Dim query As String = "UPDATE WorkOrder SET SelectiveLine = @SelectiveLine WHERE WorkOrderNumber = @WoNb " &
                              "OR WorkOrderID = (SELECT WorkOrderID FROM WorkOrderSerialNos WHERE SerialNumber = @WoNb)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SelectiveLine", If(selectiveLine, ""))
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' Customer Approval header: Project / ProductCode / ProductDescription + count of the WO's
    ' serials that have a stage-out booking. Empty table if the WO has none (or doesn't exist).
    Public Function GetCustomerApprovalWoDetails(ByVal woNb As String) As DataTable
        Dim query As String =
            "SELECT A.Project, A.ProductCode, A.ProductDescription, " &
            "       COUNT(DISTINCT E.SerialNumber) AS SerialNumberCount " &
            "FROM WorkOrder A " &
            "INNER JOIN WorkOrderOperations  B ON A.WorkOrderID = B.WorkOrderID " &
            "INNER JOIN WorkOrderOpSerialNbs D ON B.WorkOrderOperationID = D.WorkOrderOperationID " &
            "INNER JOIN WorkOrderSerialNos   E ON D.SerialNumber = E.SerialNumber " &
            "WHERE A.WorkOrderNumber = @WoNb " &
            "GROUP BY A.Project, A.ProductCode, A.ProductDescription"
        Dim dt As New DataTable()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Fresh Login.AccessibleRoles for one login (not the list cached at sign-in); "" if the login has no row.
    Public Function GetAccessibleRolesForLogin(ByVal userName As String) As String
        Using cmd As New SqlCommand("SELECT AccessibleRoles FROM [SigmaEms].[dbo].[Login] WHERE UserName = @UserName", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@UserName", userName)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Customer Approval index grid - every submitted record, newest first.
    Public Function GetCustomerApprovalList() As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT CustomerID, WorkOrderNumber, Project, ProductCode, TotalSerialnumber, " &
                                     "Approver1Status, Approver2Status " &
                                     "FROM CustomerApprovalStage ORDER BY CustomerID DESC", SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' One CustomerApprovalStage row by its ID (empty table if not found).
    Public Function GetCustomerApprovalStageById(ByVal customerId As Integer) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT * FROM CustomerApprovalStage WHERE CustomerID = @ID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ID", customerId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Records Approval 1 or 2 ("Approved"/"Rejected") with who, remarks and GETDATE().
    ' Only writes if that level has no decision yet - returns False if it was already decided.
    Public Function SetCustomerApprovalDecision(ByVal customerId As Integer, ByVal level As Integer, ByVal status As String,
                                                ByVal employeeId As String, ByVal remarks As String) As Boolean
        If level <> 1 AndAlso level <> 2 Then Throw New ArgumentOutOfRangeException("level")
        Dim p As String = "Approver" & level   ' column prefix: Approver1... / Approver2...
        Dim query As String = "UPDATE CustomerApprovalStage SET " &
                              p & "Status = @Status, " & p & "EmployeeID = @EmpID, " &
                              p & "Remarks = @Remarks, " & p & "Date = GETDATE() " &
                              "WHERE CustomerID = @ID AND (" & p & "Status IS NULL OR LTRIM(RTRIM(" & p & "Status)) = '')"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Status", status)
            cmd.Parameters.AddWithValue("@EmpID", employeeId)
            cmd.Parameters.AddWithValue("@Remarks", If(remarks, ""))
            cmd.Parameters.AddWithValue("@ID", customerId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return cmd.ExecuteNonQuery() > 0
        End Using
    End Function

    ' Latest CustomerApprovalStage row for a work order (empty table if it was never submitted).
    Public Function GetCustomerApprovalStageForWo(ByVal woNb As String) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT TOP 1 * FROM CustomerApprovalStage WHERE WorkOrderNumber = @WoNb ORDER BY CustomerID DESC", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' WorkOrder.WorkOrderDate for a work order number; Nothing when the WO or its date isn't found.
    Public Function GetWorkOrderDateForWoNb(ByVal woNb As String) As Date?
        Using cmd As New SqlCommand("SELECT TOP 1 WorkOrderDate FROM WorkOrder WHERE WorkOrderNumber = @WoNb", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim o As Object = cmd.ExecuteScalar()
            If o Is Nothing OrElse o Is DBNull.Value Then Return Nothing
            Return CDate(o)
        End Using
    End Function

    ' Inserts a CustomerApprovalStage row and copies each picked document into its folder as
    ' "<CustomerID><ext>" (the table has no path column - files are found by their ID).
    ' files: (source path, destination folder) per document; blank sources are skipped.
    ' fairDoc / concessionDeviation / observationAndComments: the NA checkbox state per optional
    ' document ("NA" when ticked, "Uploaded" otherwise) -> the Checkboxfor... columns.
    ' All-or-nothing: if any copy fails the row is rolled back and every copied file deleted.
    ' Returns the new CustomerID.
    Public Function SubmitCustomerApproval(ByVal woNb As String, ByVal project As String, ByVal productCode As String,
                                           ByVal productDescription As String, ByVal totalSerialNumbers As String,
                                           ByVal overallRemarks As String, ByVal fairDoc As String,
                                           ByVal concessionDeviation As String, ByVal observationAndComments As String,
                                           ByVal files As List(Of KeyValuePair(Of String, String))) As Integer
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
        Dim copiedFiles As New List(Of String)
        Try
            Dim customerId As Integer
            Using cmd As New SqlCommand("INSERT INTO CustomerApprovalStage (WorkOrderNumber, Project, ProductCode, ProductDescription, TotalSerialnumber, " &
                                         "OverallRemarks, CheckboxforFAIRDoc, CheckboxforCustomerConcessiondeviation, CheckboxforObservationAndComments) " &
                                         "OUTPUT INSERTED.CustomerID " &
                                         "VALUES (@WoNb, @Project, @ProductCode, @ProductDescription, @TotalSerialnumber, " &
                                         "@OverallRemarks, @FairDoc, @ConcessionDeviation, @ObservationAndComments)", SigmaEmsConn, tx)
                cmd.Parameters.AddWithValue("@WoNb", woNb)
                cmd.Parameters.AddWithValue("@Project", project)
                cmd.Parameters.AddWithValue("@ProductCode", productCode)
                cmd.Parameters.AddWithValue("@ProductDescription", productDescription)
                cmd.Parameters.AddWithValue("@TotalSerialnumber", totalSerialNumbers)
                cmd.Parameters.AddWithValue("@OverallRemarks", If(overallRemarks, ""))
                cmd.Parameters.AddWithValue("@FairDoc", fairDoc)
                cmd.Parameters.AddWithValue("@ConcessionDeviation", concessionDeviation)
                cmd.Parameters.AddWithValue("@ObservationAndComments", observationAndComments)
                customerId = CInt(cmd.ExecuteScalar())
            End Using

            For Each fileToCopy As KeyValuePair(Of String, String) In files
                If String.IsNullOrEmpty(fileToCopy.Key) Then Continue For
                System.IO.Directory.CreateDirectory(fileToCopy.Value)
                Dim dest As String = System.IO.Path.Combine(fileToCopy.Value, customerId.ToString() & System.IO.Path.GetExtension(fileToCopy.Key))
                System.IO.File.Copy(fileToCopy.Key, dest, False)
                copiedFiles.Add(dest)
            Next

            tx.Commit()
            Return customerId
        Catch
            tx.Rollback()
            For Each copied In copiedFiles
                Try
                    System.IO.File.Delete(copied)
                Catch
                End Try
            Next
            Throw
        End Try
    End Function

    ' --- Humidity Chamber tracker (Tbl_HumidityChamberLog) ---

    ' Logs a board INTO the humidity chamber. Returns False if this SerialNumber+WipStage is
    ' already logged (unique-constraint hit) so the caller can show a duplicate-scan message.
    Public Function InsertHumidityChamberIn(ByVal workOrderNumber As String, ByVal productCode As String,
                                            ByVal project As String, ByVal serialNumber As String,
                                            ByVal slNo As String, ByVal wipStage As String,
                                            ByVal remarks As String, ByVal inBy As String) As Boolean
        Dim query As String =
            "INSERT INTO Tbl_HumidityChamberLog (WorkOrderNumber, ProductCode, Project, SerialNumber, SlNo, WipStage, Remarks, INDateTime, INBy) " &
            "VALUES (@WorkOrderNumber, @ProductCode, @Project, @SerialNumber, @SlNo, @WipStage, @Remarks, GETDATE(), @INBy)"
        Try
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
                cmd.Parameters.AddWithValue("@ProductCode", productCode)
                cmd.Parameters.AddWithValue("@Project", If(String.IsNullOrEmpty(project), CObj(DBNull.Value), project))
                cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
                cmd.Parameters.AddWithValue("@SlNo", slNo)
                cmd.Parameters.AddWithValue("@WipStage", wipStage)
                cmd.Parameters.AddWithValue("@Remarks", If(String.IsNullOrEmpty(remarks), CObj(DBNull.Value), remarks))
                cmd.Parameters.AddWithValue("@INBy", inBy)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.ExecuteNonQuery()
            End Using
            Return True
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            Return False   ' duplicate SerialNumber + WipStage
        End Try
    End Function

    ' Marks a board OUT of the humidity chamber — closes the most recent still-open row for the serial.
    ' Returns rows updated: 1 = removed, 0 = no open entry found (never logged in, or already out).
    Public Function UpdateHumidityChamberOut(ByVal serialNumber As String, ByVal outBy As String) As Integer
        Dim query As String =
            "UPDATE Tbl_HumidityChamberLog SET OUTDateTime = GETDATE(), OUTBy = @OUTBy " &
            "WHERE ID = (SELECT TOP 1 ID FROM Tbl_HumidityChamberLog " &
            "            WHERE SerialNumber = @SerialNumber AND OUTDateTime IS NULL " &
            "            ORDER BY INDateTime DESC, ID DESC)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
            cmd.Parameters.AddWithValue("@OUTBy", outBy)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    ' Loads the humidity-chamber log for a work order (newest first) for the grid.
    Public Function GetHumidityChamberLog(ByVal workOrderNumber As String) As DataTable
        Dim dt As New DataTable()
        Dim query As String =
            "SELECT ID, WorkOrderNumber, ProductCode, Project, SerialNumber, SlNo, WipStage, Remarks, " &
            "INDateTime, INBy, OUTDateTime, OUTBy " &
            "FROM Tbl_HumidityChamberLog WHERE WorkOrderNumber = @WorkOrderNumber ORDER BY INDateTime DESC"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                dt.Load(rdr)
            End Using
        End Using
        Return dt
    End Function

    ' True if this serial has an open (not yet scanned OUT) humidity chamber entry -
    ' i.e. it's still physically inside the chamber and must not be staged out.
    Public Function IsSerialInHumidityChamber(ByVal serialNumber As String) As Boolean
        Dim query As String =
            "SELECT COUNT(1) FROM Tbl_HumidityChamberLog WHERE SerialNumber = @SerialNumber AND OUTDateTime IS NULL"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return CInt(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    ' Buyoff gate (Buyoff Process portal, centumweb/apps/Buyoff). True when Quality has listed this
    ' product + booking stage in CentumEMS.dbo.TblBuyoffRequirement and no buyoff exists for it in
    ' the current shift. Shift and shift date use the DB server clock, exactly like the portal:
    ' 06-14 = 1, 14-22 = 2, 22-06 = 3, and 00:00-06:00 belongs to the previous day's shift 3.
    Public Function IsBuyoffPendingForStage(ByVal productCode As String, ByVal stageName As String,
                                            ByRef shiftNumber As Integer) As Boolean
        Dim query As String =
            "DECLARE @Now DATETIME = GETDATE(); " &
            "DECLARE @ShiftDate DATE = CAST(DATEADD(HOUR, -6, @Now) AS DATE); " &
            "DECLARE @Shift INT = CASE WHEN DATEPART(HOUR, @Now) BETWEEN 6 AND 13 THEN 1 " &
            "                          WHEN DATEPART(HOUR, @Now) BETWEEN 14 AND 21 THEN 2 ELSE 3 END; " &
            "SELECT @Shift AS ShiftNumber, " &
            "CASE WHEN EXISTS (SELECT 1 FROM CentumEMS.dbo.TblBuyoffRequirement " &
            "                  WHERE ProductCode = @ProductCode AND StageName = @StageName) " &
            "      AND NOT EXISTS (SELECT 1 FROM CentumEMS.dbo.TblBuyoff " &
            "                      WHERE ProductCode = @ProductCode AND StageName = @StageName " &
            "                        AND BuyoffDate = @ShiftDate AND ShiftNumber = @Shift) " &
            "THEN 1 ELSE 0 END AS Pending"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar, 100).Value = productCode.Trim()
            cmd.Parameters.Add("@StageName", SqlDbType.NVarChar, 200).Value = stageName.Trim()
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                rdr.Read()
                shiftNumber = CInt(rdr("ShiftNumber"))
                Return CInt(rdr("Pending")) = 1
            End Using
        End Using
    End Function

    ' Returns the work-order list (newest first) for the humidity-chamber tracker grid.
    Public Function GetWorkOrderList() As DataTable
        Dim dt As New DataTable()
        Dim query As String =
            "SELECT WorkOrderNumber, ECNNumber, BinCode, WorkOrderDate, WorkOrderQty, ProductCode, " &
            "ProductDescription, Project, BomRevNo, AssemblyDrawingRevNo, RoutingRevNo, ProductRevision " &
            "FROM WorkOrder ORDER BY WorkOrderID DESC"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                dt.Load(rdr)
            End Using
        End Using
        Return dt
    End Function

    ' Returns the latest chemical-cleaning checklist (CentumEMS) for a model within the last 8 hours,
    ' plus its approvals, as Name/Value pairs for the stage-out parameter grid. Empty if none found.
    Public Function GetChemicalChecklistParams(ByVal model As String) As List(Of KeyValuePair(Of String, String))
        Dim result As New List(Of KeyValuePair(Of String, String))()
        Dim checklistId As Integer = -1

        Using conn As New SqlConnection(My.Settings.CentumEmsConnectionString)
            conn.Open()

            Dim sql As String = "SELECT TOP 1 ChecklistId, CONVERT(date, CreatedOn) AS [Date], " &
                                "FORMAT(CreatedOn, 'hh:mm tt') AS [Time], Customer, Model, " &
                                "BeforeConcentration, ChemicalQuantity, AfterConcentration " &
                                "FROM ChemicalChecklist " &
                                "WHERE Model = @Model AND CreatedOn >= DATEADD(HOUR, -8, GETDATE()) and Status = 'Approved' " &
                                "ORDER BY CreatedOn DESC"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@Model", model)
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        checklistId = Convert.ToInt32(rdr("ChecklistId"))
                        result.Add(New KeyValuePair(Of String, String)("Checklist Date", Convert.ToString(rdr("Date"))))
                        result.Add(New KeyValuePair(Of String, String)("Checklist Time", Convert.ToString(rdr("Time"))))
                        result.Add(New KeyValuePair(Of String, String)("Checklist Customer", Convert.ToString(rdr("Customer"))))
                        result.Add(New KeyValuePair(Of String, String)("Model", Convert.ToString(rdr("Model"))))
                        result.Add(New KeyValuePair(Of String, String)("Before Concentration(%)", Convert.ToString(rdr("BeforeConcentration"))))
                        result.Add(New KeyValuePair(Of String, String)("Chemical Quantity(Ltr)", Convert.ToString(rdr("ChemicalQuantity"))))
                        result.Add(New KeyValuePair(Of String, String)("After Concentration(%)", Convert.ToString(rdr("AfterConcentration"))))
                    End If
                End Using
            End Using

            If checklistId > 0 Then
                Dim sqlAppr As String = "SELECT Department, ActionedBy, Status FROM ChemicalChecklistApprovals WHERE ChecklistId = @ChecklistId"
                Using cmd As New SqlCommand(sqlAppr, conn)
                    cmd.Parameters.AddWithValue("@ChecklistId", checklistId)
                    Using rdr As SqlDataReader = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim dept As String = Convert.ToString(rdr("Department"))
                            Dim actionedBy As String = Convert.ToString(rdr("ActionedBy"))
                            If actionedBy.Contains("\") Then actionedBy = actionedBy.Substring(actionedBy.LastIndexOf("\") + 1)
                            result.Add(New KeyValuePair(Of String, String)(dept & " Approved By", actionedBy))
                        End While
                    End Using
                End Using
            End If
        End Using

        Return result
    End Function

    Public Function isCustomerSlNbLinkingRequired(ByVal prdCode As String) As Boolean
        Dim sqlStr As String = "SELECT OperationSubAssemblies.SubAssemblyProductCode 
                                FROM Products INNER JOIN 
                                Operation ON Products.ProductID = Operation.ProductID INNER JOIN 
                                OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID 
                                WHERE (OperationSubAssemblies.SubAssemblyProductCode = 'Customer Serial No.') AND 
                                (Products.ProductCode = '" & prdCode & "')
                                Union all
                                SELECT OperationSubAssemblies.SubAssemblyProductCode 
                                FROM Products INNER JOIN 
                                Operation ON Products.ProductID = Operation.ProductID INNER JOIN 
                                OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID 
                                WHERE (OperationSubAssemblies.SubAssemblyProductCode = 'Logo Customer SN') AND 
                                (Products.ProductCode = '" & prdCode & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim str As String = TryCast(cmd.ExecuteScalar, String)
        If str Is Nothing Then str = ""
        If str.Length = 0 Then
            isCustomerSlNbLinkingRequired = False
        Else
            isCustomerSlNbLinkingRequired = True
        End If
    End Function

    Public Function getPrdCellsNbShifts() As Dictionary(Of String, Integer)
        Dim sqlStr As String = "SELECT ProductionCellName, PlannedShiftsPerDay FROM ProductionCells"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, Integer)
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempDic.Add(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        getPrdCellsNbShifts = tempDic
    End Function

    Public Function getPrdCellsNbDaysForSmtWip() As Dictionary(Of String, Integer)
        Dim sqlStr As String = "SELECT ProductionCellName, PackPlanStartDaysForSMTWip FROM ProductionCells"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, Integer)
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempDic.Add(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        getPrdCellsNbDaysForSmtWip = tempDic
    End Function

    Public Function getSubAssemblyListForMainProducts() As Dictionary(Of String, List(Of String))
        Dim sqlStr As String = "SELECT  Products.ProductCode, OperationSubAssemblies.SubAssemblyProductCode " &
                                "FROM Products INNER JOIN " &
                                "Operation ON Products.ProductID = Operation.ProductID INNER JOIN " &
                                "OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID " &
                                "WHERE (OperationSubAssemblies.SubAssemblyPattern = 'Sub Assembly') " &
                                "ORDER BY Products.ProductCode"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, List(Of String))
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                Dim mainPrd As String = myReader.GetValue(0)
                Dim subAssembly As String = myReader.GetValue(1)

                If tempDic.ContainsKey(mainPrd) Then
                    tempDic.Item(mainPrd).Add(subAssembly)
                Else
                    tempDic.Add(mainPrd, New List(Of String))
                    tempDic.Item(mainPrd).Add(subAssembly)
                End If
            Loop
        End If
        myReader.Close()
        getSubAssemblyListForMainProducts = tempDic
    End Function

    Public Function getserialNumbersAndLinkedPanelNumbers(woid As Integer) As Dictionary(Of Long, List(Of String))
        Dim sqlStr As String = "SELECT 
          isnull([LinkedPanelNumber],-1),[SerialNumber]
      FROM [SigmaEms].[dbo].[WorkOrderSerialNos] where workorderid=@woid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@woid", woid)
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of Long, List(Of String))
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                Dim linkedpanelnumer As Long = myReader.GetValue(0)
                Dim serialnumber As String = myReader.GetValue(1)

                If tempDic.ContainsKey(linkedpanelnumer) Then
                    tempDic(linkedpanelnumer).Add(serialnumber)
                Else
                    tempDic.Add(linkedpanelnumer, New List(Of String))
                    tempDic(linkedpanelnumer).Add(serialnumber)
                End If
            Loop
        End If
        myReader.Close()
        getserialNumbersAndLinkedPanelNumbers = tempDic

    End Function

    Public Sub updateWipForPackPlan()
        Dim cmd As New SqlCommand("eSig_UpdateWipForPackPlan", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub deletePackPlan()
        Dim cmd As New SqlCommand("DELETE FROM PackPlan", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub getDescriptionAndUnitPrice(ByVal prdCode As String, ByRef prdDescription As String, ByRef unitPrice As Double)
        Dim sqlStr As String = "SELECT ProductDescription, COALESCE (UnitPriceUSD, - 1) AS UnitPriceUSD " &
                                "FROM Products " &
                                "WHERE (ProductCode = '" & prdCode & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                prdDescription = myReader.GetValue(0)
                unitPrice = myReader.GetValue(1)
            Loop
        End If
        myReader.Close()
    End Sub

    Public Function getLastEpbWo() As String
        Dim sqlStr As String = "SELECT TOP (1) LEFT(WorkOrderNumber, 9) AS LastWoNb
                                FROM WorkOrder
                                WHERE (WorkOrderNumber LIKE 'EPB%')
                                ORDER BY WorkOrderNumber DESC"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastEpbWo = cmd.ExecuteScalar()
    End Function

    Public Function getPrdIdForApprovedProduct(ByVal prdCode As String) As Long
        Dim sqlStr As String = "SELECT ProductID
                                FROM Products
                                WHERE (ProductCode = '" & prdCode & "') AND (LEN(ApprovedBy) > 0)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim prdId As Long = CLng(cmd.ExecuteScalar)
            getPrdIdForApprovedProduct = prdId
        Catch ex As Exception
            getPrdIdForApprovedProduct = -1
        End Try
    End Function

    Public Function isWorkOrderCreated(ByVal woNbWithoutSuffix As String) As Boolean
        Dim sqlStr As String = "SELECT WorkOrderNumber
                                FROM WorkOrder
                                WHERE (LEFT(WorkOrderNumber, 9) = '" & woNbWithoutSuffix & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim s As String = TryCast(cmd.ExecuteScalar, String)
        If s Is Nothing Then s = ""

        If s = "" Then
            isWorkOrderCreated = False
        Else
            isWorkOrderCreated = True
        End If
    End Function

    Public Function getShelfLifeConcessionExpiryDate(ByVal partNb As String, ByVal dateCode As String) As Date
        Dim sqlStr As String = "SELECT ShelfLifeConcessionExpiryDate 
                                FROM ComponentMaster 
                                WHERE (ComponentPartNumber = '" & partNb & "') AND 
                                        (ShelfLifeConcessionApplicableDateCodes LIKE '%' + '" & dateCode & "' + '%')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            Dim dt As Date = CDate(cmd.ExecuteScalar)
            getShelfLifeConcessionExpiryDate = dt
        Catch ex As Exception
            getShelfLifeConcessionExpiryDate = Nothing
        End Try
    End Function

    Public Sub clearLastOp(ByVal serialNb As String)
        Dim cmd As New SqlCommand("eSig_ClearLastOperation", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        cmd.Parameters.AddWithValue("@LastOpSlNbID", DBNull.Value)
        cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
        cmd.ExecuteNonQuery()
    End Sub

#Region "Stage Revert (Bulk) - undo journal (FrmStageRevertBulk)"

    ' Allocates a new BatchID (one per "Revert Validated Rows" click) via
    ' eSig_BeginStageRevertBatch. See sql/eSig_StageRevertUndo.sql.
    Public Function BeginStageRevertBatch() As Integer
        Dim cmd As New SqlCommand("eSig_BeginStageRevertBatch", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        Dim outParam As New SqlParameter("@BatchID", SqlDbType.Int) With {.Direction = ParameterDirection.Output}
        cmd.Parameters.Add(outParam)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
        Return CInt(outParam.Value)
    End Function

    ' Snapshot of the WorkOrderOpSerialNbs row clearLastOp is about to remove - must be
    ' called with the ID from GetWorkorderOpsrialnumid BEFORE clearLastOp runs.
    Public Function GetWorkOrderOpSerialNbSnapshot(ByVal workOrderOpSerialNbID As Long) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbID, WorkOrderOperationID, SerialNumber, Operator, OutDateTime, PassFail, RejectCount, Remarks, OriginalOutDateTime " &
                                "FROM WorkOrderOpSerialNbs WHERE WorkOrderOpSerialNbID = @id"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@id", workOrderOpSerialNbID)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Journals one clearLastOp step so it can be replayed by UndoStageRevertBatch later.
    ' Must be called BEFORE the corresponding clearLastOp - if this insert fails, the
    ' caller must NOT proceed with clearLastOp for that step (no undo-safety, no mutation).
    Public Sub InsertStageRevertUndoStep(ByVal batchId As Integer, ByVal serialNb As String, ByVal stepSeq As Integer,
                                          ByVal snapshotRow As DataRow, ByVal wipStageBefore As String, ByVal createdBy As String)
        Dim sqlStr As String = "INSERT INTO Tbl_StageRevertUndo " &
            "(BatchID, SerialNumber, StepSeq, WorkOrderOpSerialNbID, WorkOrderOperationID, Operator, OutDateTime, PassFail, RejectCount, Remarks, OriginalOutDateTime, WipStageBefore, CreatedBy) " &
            "VALUES (@BatchID, @SerialNumber, @StepSeq, @WorkOrderOpSerialNbID, @WorkOrderOperationID, @Operator, @OutDateTime, @PassFail, @RejectCount, @Remarks, @OriginalOutDateTime, @WipStageBefore, @CreatedBy)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@BatchID", batchId)
        cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
        cmd.Parameters.AddWithValue("@StepSeq", stepSeq)
        cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", snapshotRow("WorkOrderOpSerialNbID"))
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", snapshotRow("WorkOrderOperationID"))
        cmd.Parameters.AddWithValue("@Operator", If(IsDBNull(snapshotRow("Operator")), CType(DBNull.Value, Object), snapshotRow("Operator")))
        cmd.Parameters.AddWithValue("@OutDateTime", If(IsDBNull(snapshotRow("OutDateTime")), CType(DBNull.Value, Object), snapshotRow("OutDateTime")))
        cmd.Parameters.AddWithValue("@PassFail", If(IsDBNull(snapshotRow("PassFail")), CType(DBNull.Value, Object), snapshotRow("PassFail")))
        cmd.Parameters.AddWithValue("@RejectCount", If(IsDBNull(snapshotRow("RejectCount")), CType(DBNull.Value, Object), snapshotRow("RejectCount")))
        cmd.Parameters.AddWithValue("@Remarks", If(IsDBNull(snapshotRow("Remarks")), CType(DBNull.Value, Object), snapshotRow("Remarks")))
        cmd.Parameters.AddWithValue("@OriginalOutDateTime", If(IsDBNull(snapshotRow("OriginalOutDateTime")), CType(DBNull.Value, Object), snapshotRow("OriginalOutDateTime")))
        cmd.Parameters.AddWithValue("@WipStageBefore", If(wipStageBefore Is Nothing, CType(DBNull.Value, Object), wipStageBefore))
        cmd.Parameters.AddWithValue("@CreatedBy", createdBy)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

    ' Releases the sub-assembly marriages left on a serial's unlinked '(ULK)' bookings
    ' (clearLastOp unlinks the booking but not its marriages, so the unit's own
    ' sub-assemblies would stay "already linked" at re-stage-out). Journalled under
    ' batchId so Undo restores them. Idempotent - see sql/eSig_StageRevertSubAssyRelease.sql.
    Public Function ReleaseStageRevertSubAssemblies(ByVal batchId As Integer, ByVal serialNb As String) As Integer
        Dim cmd As New SqlCommand("eSig_ReleaseStageRevertSubAssemblies", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@BatchID", batchId)
        cmd.Parameters.AddWithValue("@SerialNumber", serialNb)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Return CInt(cmd.ExecuteScalar())
    End Function

    ' One row per batch: when it ran, who ran it, how many steps/serials, and whether
    ' it has already been undone (all steps in a batch flip together in one transaction,
    ' so MAX(IsUndone) correctly reflects the whole batch's state).
    Public Function GetStageRevertBatches() As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT BatchID, MIN(CreatedAt) AS BatchTime, MAX(CreatedBy) AS CreatedBy, " &
                                "COUNT(*) AS StepCount, COUNT(DISTINCT SerialNumber) AS SerialCount, " &
                                "MAX(CAST(IsUndone AS INT)) AS IsUndone " &
                                "FROM Tbl_StageRevertUndo GROUP BY BatchID ORDER BY MIN(CreatedAt) DESC"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Replays a batch backwards in one transaction via eSig_UndoStageRevertBatch.
    ' Throws (propagates the SQL error) if the batch is unknown or already undone -
    ' callers must show that message rather than silently continuing.
    Public Sub UndoStageRevertBatch(ByVal batchId As Integer, ByVal undoneBy As String)
        Dim cmd As New SqlCommand("eSig_UndoStageRevertBatch", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@BatchID", batchId)
        cmd.Parameters.AddWithValue("@UndoneBy", undoneBy)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

#End Region

#Region "Stage Revert (Bulk) - request queue (FrmStageRevertBulk)"

    ' Users any submitter can choose as their approver - ONLY people holding
    ' Sig_QualityRevertApproval, deliberately NOT Sig_Admin too. Sig_Admin is a
    ' broad catch-all role many people already hold for unrelated things (Face Auth
    ' admin, etc.), so including it here filled the dropdown with people who were
    ' never meant to be quality revert approvers. Sig_Admin still sees every request
    ' in the Pending Approvals QUEUE (GetPendingStageRevertRequests, isAdmin param) -
    ' that is oversight of already-submitted requests, a different concern from who
    ' a NEW request should be assignable to.
    '
    ' DisplayText adds the friendly name for the dropdown ("Full Name (LoginID)"),
    ' falling back to just the LoginID when LoginNames has no match. NOTE the
    ' LoginNames join key: LoginNames.UserLoginName is the actual login ID (matches
    ' Login.UserName) - LoginNames.UserName is confusingly the DISPLAY name, not a
    ' login id (see SigmaDataHandler.GetUserName, which returns LoginNames.UserName
    ' for a given UserLoginName). Joining on the wrong column silently returns no
    ' match rather than an error, so this distinction matters.
    Public Function GetStageRevertApprovers() As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT l.UserName, " &
                                "       COALESCE(ln.UserName + ' (' + l.UserName + ')', l.UserName) AS DisplayText " &
                                "FROM Login l " &
                                "LEFT JOIN LoginNames ln ON LTRIM(RTRIM(ln.UserLoginName)) = l.UserName " &
                                "WHERE CHARINDEX('Sig_QualityRevertApproval', l.AccessibleRoles) >= 1 " &
                                "ORDER BY DisplayText"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Bulk display-name resolution for a set of login IDs (e.g. the RequestedBy/
    ' AssignedTo values shown in a grid) - one query instead of one per row. Logins
    ' with no LoginNames match are simply absent from the result; callers should
    ' fall back to the raw login ID.
    Public Function GetDisplayNamesForLogins(ByVal logins As List(Of String)) As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String)
        Dim distinctLogins = logins.Where(Function(l) Not String.IsNullOrWhiteSpace(l)).Distinct().ToList()
        If distinctLogins.Count = 0 Then Return result

        Dim quotedList As String = String.Join(",", distinctLogins.Select(Function(l) "'" & l.Replace("'", "''") & "'"))
        Dim sqlStr As String = "SELECT LTRIM(RTRIM(UserLoginName)) AS LoginID, UserName AS FullName " &
                                "FROM LoginNames WHERE LTRIM(RTRIM(UserLoginName)) IN (" & quotedList & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        sda.Fill(dt)
        For Each row As DataRow In dt.Rows
            Dim loginId As String = Convert.ToString(row("LoginID"))
            If Not result.ContainsKey(loginId) Then
                result.Add(loginId, Convert.ToString(row("FullName")))
            End If
        Next
        Return result
    End Function

    ' Email for one login ID (LoginNames.UserLoginName, not LoginNames.UserName -
    ' see the note on GetStageRevertApprovers). Returns "" if unknown or blank, so
    ' callers can just check for that rather than catching an exception.
    ' Checks LoginNames.EmailID first (the field actually designed for this). As of
    ' 2026-09, that column is blank for every account checked, so this falls back to
    ' CentumEMS.dbo.EmpMasterList - matched by NAME, since there is no shared key
    ' between Sigma's Login/LoginNames tables and EmpMasterList at all: EmpMasterList
    ' is keyed by EMID, an unrelated internal employee id (e.g. login E13549's EMID
    ' is 1174, not 13549). Exact match first (LoginNames.UserName vs
    ' EmpMasterList.Name); if that misses, a first-name-word LIKE match, since
    ' LoginNames.UserName is sometimes an abbreviated form of the full name (e.g.
    ' "Devesh T" vs EmpMasterList's "Devesh Thakur").
    '
    ' ACCEPTED RISK (explicit product decision, not an oversight): the LIKE fallback
    ' can match the wrong person if two employees share a first name - there is no
    ' way to guarantee correctness here without an actual shared key, which does not
    ' exist today. Prefer getting LoginNames.EmailID populated over relying on this.
    Public Function GetEmailForLogin(ByVal loginId As String) As String
        Dim sqlStr As String = "SELECT EmailID FROM LoginNames WHERE LTRIM(RTRIM(UserLoginName)) = @LoginID AND EmailID IS NOT NULL"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@LoginID", loginId)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim result As Object = cmd.ExecuteScalar()
        If result IsNot Nothing AndAlso result IsNot DBNull.Value AndAlso Not String.IsNullOrWhiteSpace(result.ToString()) Then
            Return result.ToString()
        End If

        Dim displayName As String = ""
        Using nameCmd As New SqlCommand("SELECT UserName FROM LoginNames WHERE LTRIM(RTRIM(UserLoginName)) = @LoginID", SigmaEmsConn)
            nameCmd.Parameters.AddWithValue("@LoginID", loginId)
            Dim nameResult As Object = nameCmd.ExecuteScalar()
            If nameResult IsNot Nothing AndAlso nameResult IsNot DBNull.Value Then displayName = nameResult.ToString().Trim()
        End Using
        If displayName.IsNullOrWhiteSpace() Then Return ""

        Using exactCmd As New SqlCommand(
            "SELECT TOP 1 EmailID FROM CentumEMS.dbo.EmpMasterList WHERE LTRIM(RTRIM(Name)) = @DisplayName AND EmailID IS NOT NULL", SigmaEmsConn)
            exactCmd.Parameters.AddWithValue("@DisplayName", displayName)
            Dim exactResult As Object = exactCmd.ExecuteScalar()
            If exactResult IsNot Nothing AndAlso exactResult IsNot DBNull.Value Then Return exactResult.ToString()
        End Using

        Dim firstToken As String = displayName.Split(" "c)(0)
        Using likeCmd As New SqlCommand(
            "SELECT TOP 1 EmailID FROM CentumEMS.dbo.EmpMasterList WHERE Name LIKE @Pattern AND EmailID IS NOT NULL ORDER BY EMID", SigmaEmsConn)
            likeCmd.Parameters.AddWithValue("@Pattern", firstToken & "%")
            Dim likeResult As Object = likeCmd.ExecuteScalar()
            If likeResult IsNot Nothing AndAlso likeResult IsNot DBNull.Value Then Return likeResult.ToString()
        End Using

        Return ""
    End Function

    ' Inserts the request header plus every row in one transaction - a request is
    ' never left half-written (header with no rows, or rows with no header).
    Public Function SubmitStageRevertRequest(ByVal requestedBy As String, ByVal assignedTo As String,
                                              ByVal rows As List(Of Tuple(Of String, String, String))) As Integer
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
        Try
            Dim requestId As Integer
            Using cmd As New SqlCommand("INSERT INTO Tbl_StageRevertRequest (RequestedBy, AssignedTo) " &
                                         "OUTPUT INSERTED.RequestID VALUES (@RequestedBy, @AssignedTo)", SigmaEmsConn, tx)
                cmd.Parameters.AddWithValue("@RequestedBy", requestedBy)
                cmd.Parameters.AddWithValue("@AssignedTo", assignedTo)
                requestId = CInt(cmd.ExecuteScalar())
            End Using

            For Each r In rows
                Using cmd As New SqlCommand("INSERT INTO Tbl_StageRevertRequestRow (RequestID, SerialNumber, SheetCurrentStage, SheetTargetStage) " &
                                             "VALUES (@RequestID, @SerialNumber, @SheetCurrentStage, @SheetTargetStage)", SigmaEmsConn, tx)
                    cmd.Parameters.AddWithValue("@RequestID", requestId)
                    cmd.Parameters.AddWithValue("@SerialNumber", r.Item1)
                    cmd.Parameters.AddWithValue("@SheetCurrentStage", CType(If(r.Item2, CType(DBNull.Value, Object)), Object))
                    cmd.Parameters.AddWithValue("@SheetTargetStage", CType(If(r.Item3, CType(DBNull.Value, Object)), Object))
                    cmd.ExecuteNonQuery()
                End Using
            Next

            tx.Commit()
            Return requestId
        Catch
            tx.Rollback()
            Throw
        End Try
    End Function

    ' Pending/InProgress requests an approver should see - assigned to them by name,
    ' plus every such request if they are Sig_Admin (oversight / reassignment cover).
    Public Function GetPendingStageRevertRequests(ByVal approverUserName As String, ByVal isAdmin As Boolean) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT r.RequestID, r.RequestedBy, r.RequestedAt, r.AssignedTo, r.Status, " &
                                "(SELECT COUNT(*) FROM Tbl_StageRevertRequestRow rr WHERE rr.RequestID = r.RequestID) AS [RowCount] " &
                                "FROM Tbl_StageRevertRequest r " &
                                "WHERE r.Status IN ('Pending', 'InProgress') "
        If Not isAdmin Then
            sqlStr &= "AND r.AssignedTo = @ApproverUserName "
        End If
        sqlStr &= "ORDER BY r.RequestedAt ASC"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ApproverUserName", approverUserName)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Every request a given user has submitted, regardless of status - the "My
    ' Requests" tab so a requester can check progress without asking Quality.
    Public Function GetMyStageRevertRequests(ByVal requestedBy As String) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT r.RequestID, r.AssignedTo, r.RequestedAt, r.Status, r.ClosedBy, r.ClosedAt, r.RejectReason, " &
                                "(SELECT COUNT(*) FROM Tbl_StageRevertRequestRow rr WHERE rr.RequestID = r.RequestID) AS [RowCount] " &
                                "FROM Tbl_StageRevertRequest r " &
                                "WHERE r.RequestedBy = @RequestedBy " &
                                "ORDER BY r.RequestedAt DESC"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@RequestedBy", requestedBy)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Rows for one request - source data for the approver's grid (equivalent to a
    ' browsed Excel file) and for a requester's read-only detail drill-down.
    Public Function GetStageRevertRequestRows(ByVal requestId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT RequestRowID, SerialNumber, SheetCurrentStage, SheetTargetStage, RowStatus, RowMessage " &
                                "FROM Tbl_StageRevertRequestRow WHERE RequestID = @RequestID ORDER BY RequestRowID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@RequestID", requestId)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Dim sda As New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Marks the request as being worked on the moment an approver opens it, so a
    ' second approver (or the requester) can see it is no longer untouched.
    Public Sub MarkStageRevertRequestInProgress(ByVal requestId As Integer)
        Dim sqlStr As String = "UPDATE Tbl_StageRevertRequest SET Status = 'InProgress' WHERE RequestID = @RequestID AND Status = 'Pending'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@RequestID", requestId)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

    ' Persists one row's outcome after a revert pass, so re-opening the request later
    ' (same session or a different day) resumes from what was actually done rather
    ' than re-deriving it from memory.
    Public Sub UpdateStageRevertRequestRowStatus(ByVal requestRowId As Integer, ByVal status As String, ByVal message As String)
        Dim sqlStr As String = "UPDATE Tbl_StageRevertRequestRow SET RowStatus = @Status, RowMessage = @Message WHERE RequestRowID = @RequestRowID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@Status", status)
        cmd.Parameters.AddWithValue("@Message", CType(If(message, CType(DBNull.Value, Object)), Object))
        cmd.Parameters.AddWithValue("@RequestRowID", requestRowId)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

    ' Call after a revert pass (or a per-row reject) over a request's rows: closes
    ' the request as Completed (recording the undo BatchID, if any) only when every
    ' row reached a TERMINAL state - Reverted or individually Rejected; otherwise
    ' leaves it InProgress so the approver's queue still shows it for retry. A
    ' request closed this way can still show a mix of Reverted/Rejected rows in its
    ' detail - "Completed" means "nothing left for the approver to do", not "every
    ' row succeeded".
    ' batchId is optional - a per-row reject (no clearLastOp call at all) has no
    ' batch to record, and must NOT overwrite a real BatchID left by an earlier
    ' revert pass over this same request with a meaningless placeholder.
    Public Sub UpdateStageRevertRequestProgress(ByVal requestId As Integer, ByVal closedBy As String, Optional ByVal batchId As Integer? = Nothing)
        Dim sqlStr As String =
            "UPDATE Tbl_StageRevertRequest SET " &
            If(batchId.HasValue, "BatchID = @BatchID, ", "") &
            "  Status = CASE WHEN NOT EXISTS (SELECT 1 FROM Tbl_StageRevertRequestRow WHERE RequestID = @RequestID AND ISNULL(RowStatus, '') NOT IN ('Reverted', 'Rejected')) " &
            "                THEN 'Completed' ELSE 'InProgress' END, " &
            "  ClosedBy = CASE WHEN NOT EXISTS (SELECT 1 FROM Tbl_StageRevertRequestRow WHERE RequestID = @RequestID AND ISNULL(RowStatus, '') NOT IN ('Reverted', 'Rejected')) " &
            "                  THEN @ClosedBy ELSE ClosedBy END, " &
            "  ClosedAt = CASE WHEN NOT EXISTS (SELECT 1 FROM Tbl_StageRevertRequestRow WHERE RequestID = @RequestID AND ISNULL(RowStatus, '') NOT IN ('Reverted', 'Rejected')) " &
            "                  THEN GETDATE() ELSE ClosedAt END " &
            "WHERE RequestID = @RequestID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@RequestID", requestId)
        cmd.Parameters.AddWithValue("@ClosedBy", closedBy)
        If batchId.HasValue Then cmd.Parameters.AddWithValue("@BatchID", batchId.Value)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub RejectStageRevertRequest(ByVal requestId As Integer, ByVal rejectedBy As String, ByVal reason As String)
        Dim sqlStr As String = "UPDATE Tbl_StageRevertRequest SET Status = 'Rejected', ClosedBy = @ClosedBy, ClosedAt = GETDATE(), RejectReason = @Reason " &
                                "WHERE RequestID = @RequestID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ClosedBy", rejectedBy)
        cmd.Parameters.AddWithValue("@Reason", reason)
        cmd.Parameters.AddWithValue("@RequestID", requestId)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

    ' Rejects individual rows within a request (mixed-quality sheet - some serials
    ' are fine, some are wrong/duplicate) rather than the whole request. Caller
    ' still has to call UpdateStageRevertRequestProgress afterwards to recompute the
    ' request's overall Status - this only touches the row-level records.
    Public Sub RejectStageRevertRequestRows(ByVal requestRowIds As List(Of Integer), ByVal reason As String)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        For Each id In requestRowIds
            Using cmd As New SqlCommand("UPDATE Tbl_StageRevertRequestRow SET RowStatus = 'Rejected', RowMessage = @Reason WHERE RequestRowID = @RequestRowID", SigmaEmsConn)
                cmd.Parameters.AddWithValue("@Reason", reason)
                cmd.Parameters.AddWithValue("@RequestRowID", id)
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub

    ' Reassigns an open request to a different approver - e.g. the current approver
    ' is out, or Sig_Admin is covering. Does not touch Status/progress - only who it
    ' is assigned to; whatever rows are already Reverted/Rejected stay that way.
    Public Sub ReassignStageRevertRequest(ByVal requestId As Integer, ByVal newAssignedTo As String)
        Dim sqlStr As String = "UPDATE Tbl_StageRevertRequest SET AssignedTo = @AssignedTo WHERE RequestID = @RequestID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@AssignedTo", newAssignedTo)
        cmd.Parameters.AddWithValue("@RequestID", requestId)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

#End Region

    Public Function isTraceabilityCompleted(ByVal traceabilityNb As Long) As Boolean
        Dim sqlStr As String = "SELECT PP_RunItems.RunItemID
                                FROM PP_Run INNER JOIN
                                PP_RunItems ON PP_Run.RunID = PP_RunItems.RunID
                                WHERE (PP_Run.TraceabilityNumber = " & traceabilityNb & ") AND (PP_RunItems.IgaReceiptNumber IS NULL) OR
                                        (PP_Run.TraceabilityNumber = " & traceabilityNb & ") AND (PP_RunItems.LoadedQty IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim runItmId As Long = 0
        Try
            runItmId = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            runItmId = 0
        End Try

        If runItmId = 0 Then
            isTraceabilityCompleted = True
        Else
            isTraceabilityCompleted = False
        End If
    End Function

    Public Sub uploadEmployeePhoto(ByVal imageBytesArray() As Byte, ByVal userLoginName As String)
        Dim sqlStr As String = "UPDATE LoginNames
                                SET EmployeePhoto = @EmployeePhoto
                                WHERE (UserLoginName = @UserLoginName)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@EmployeePhoto", imageBytesArray)
        cmd.Parameters.AddWithValue("@UserLoginName", userLoginName)
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub autofixsensatacpn(bomproductid As Integer)
        Dim sqlStr As String = "update [SigmaEms].[dbo].[PP_BomItems] set ComponentPartNumber='1'+ ComponentPartNumber where BomProductID=@bomproductid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@bomproductid", bomproductid)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getDockAuditDefectCategory(ByVal defectCode As String) As String
        Dim sqlStr As String = "SELECT DefectCategory
                                FROM DockAuditDefectsMaster
                                WHERE (DefectCode = '" & defectCode & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getDockAuditDefectCategory = cmd.ExecuteScalar
    End Function

    Public Function getLeadBuyerName(ByVal buyerName As String) As String
        Dim sqlStr As String = "SELECT LeadBuyerLoginName
                                FROM MasterList
                                WHERE (BuyerLoginName = '" & buyerName & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLeadBuyerName = cmd.ExecuteScalar
    End Function

    Public Function getOptionsForAParameter(ByVal opPrmId As Long) As String
        Dim sqlStr As String = "SELECT AvailableOptions
                                FROM ParametersMaster
                                WHERE (OpParameterID = " & opPrmId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim _options As String = TryCast(cmd.ExecuteScalar, String)
        If _options Is Nothing Then _options = ""
        getOptionsForAParameter = _options
    End Function

    Public Function isLoadingVerificationCompleted(ByVal traceabilityNb As Long) As Boolean
        Dim sqlStr As String = "SELECT PP_Run.TraceabilityNumber
                                FROM PP_Run INNER JOIN
                                PP_RunItems ON PP_Run.RunID = PP_RunItems.RunID
                                WHERE (PP_RunItems.VerifiedBy IS NULL) AND (PP_Run.TraceabilityNumber = " & traceabilityNb & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim trNb As Long = 0
        Try
            trNb = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            trNb = 0
        End Try

        If trNb > 0 Then
            isLoadingVerificationCompleted = False
        Else
            isLoadingVerificationCompleted = True
        End If

    End Function

    Public Function isStageBookingAllowed(ByVal slNb As String, ByVal prdId As Long, ByVal clearingOpSeqNb As Long) As Boolean
        Dim sqlStr As String = "eSig_IsStageBookingAllowed"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure

        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        cmd.Parameters.AddWithValue("@ProductID", prdId)
        cmd.Parameters.AddWithValue("@ToOpSeqNb", clearingOpSeqNb)
        cmd.Parameters.AddWithValue("@LastOpOutTime", DBNull.Value)
        cmd.Parameters.AddWithValue("@LastOutOpSeqNb", DBNull.Value)

        Dim isAllow As Integer = CInt(cmd.ExecuteScalar)
        Logger.WriteEntry("Function => isStageBookingAllowed(SerialNo=" & slNb & ", ProductID= " & prdId & ", ClearingOperatioSeqNo=" & clearingOpSeqNb)
        If isAllow = -1 Then
            isStageBookingAllowed = False
            Logger.WriteEntry("isStageBookingAllowed = False")
        Else
            isStageBookingAllowed = True
            Logger.WriteEntry("isStageBookingAllowed = True")
        End If
    End Function

    Public Function isStageBookingAllowedMaxTime(ByVal slNb As String, ByVal prdId As Long, ByVal clearingOpSeqNb As Long) As Boolean

        Using dbCommand As New SqlCommand With {.CommandText = "eSig_IsStageBookingAllowedMaxTime",
                                                .Connection = SigmaEmsConn, .CommandType = CommandType.StoredProcedure}



            dbCommand.Parameters.AddWithValue("@SerialNumber", slNb)
            dbCommand.Parameters.AddWithValue("@ProductID", prdId)
            dbCommand.Parameters.AddWithValue("@ToOpSeqNb", clearingOpSeqNb)
            dbCommand.Parameters.AddWithValue("@LastOpOutTime", DBNull.Value)
            dbCommand.Parameters.AddWithValue("@LastOutOpSeqNb", DBNull.Value)
            Dim isAllow As Integer = CInt(dbCommand.ExecuteScalar)

            If isAllow = -1 Then
                Return False
            Else
                Return True
            End If
        End Using
    End Function

    Public Function getNextCustomerSlNbForPrdId(ByVal productId As Long, workordernumber As String) As String
        Dim sqlStr As String = "eSig_GetNextCustomerSlNb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ProductID", productId)
        cmd.Parameters.AddWithValue("@WorkOrderNumber", workordernumber)
        Dim s As String = TryCast(cmd.ExecuteScalar, String)
        If s Is Nothing Then s = ""
        getNextCustomerSlNbForPrdId = s
    End Function

    Public Sub updateDebugAcceptance(ByVal WoOpSlNbRejectID As Long)
        Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbRejections 
                                SET DebugAcceptedBy = '" & currentUserName & "', DebugAcceptedDate = '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "' 
                                WHERE (WoOpSlNbRejectID = " & WoOpSlNbRejectID & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function appendForecastPeriod(ByVal customer As String, ByVal forecastReceivedDate As Date) As Integer
        Dim sqlStr As String = "eSig_AppendForecastPeriod"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@Customer", customer)
        cmd.Parameters.AddWithValue("@ForecastReceivedDate", forecastReceivedDate)
        cmd.Parameters.AddWithValue("@ForecastReceivedMonth", CDate(Year(forecastReceivedDate) & "-" & Month(forecastReceivedDate) & "-01"))
        cmd.Parameters.AddWithValue("@UpdatedBy", currentUserName)
        appendForecastPeriod = cmd.ExecuteScalar
    End Function

    Public Sub appendForecastQty(ByVal forecastId As Long, ByVal prdCode As String, ByVal prdDesc As String,
                                      ByVal forecastMonth As Date, ByVal forecastQty As Long)
        Dim sqlStr As String = "INSERT INTO ForecastQty (ForecastID, ProductCode, ProductDescription, ForecastMonth, ForecastQty)
                                VALUES (" & forecastId & ", '" & prdCode & "', '" & prdDesc & "', '" & Format(forecastMonth, "yyyy-MM-dd") & "', " & forecastQty & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub


    Public Function GetSerialNumberComponentDateCodes(serilNumber As String) As DataTable
        Dim dataTable As New DataTable()
        Try

            Using dbCommand As New SqlCommand("Report_Backward_Traceability_Frontend", SigmaEmsConn)
                dbCommand.CommandType = CommandType.StoredProcedure
                dbCommand.Parameters.AddWithValue("@PCBA_Serial_Number", serilNumber)
                Using dataAdapter As New SqlDataAdapter(dbCommand)
                    dataAdapter.Fill(dataTable)
                End Using
            End Using

            Return dataTable
        Catch ex As Exception
            WriteException(ex.Message)
            Return Nothing
        End Try
    End Function

    Public Function GetwonbProductRevNo(WorkOrderNumber As String) As String
        Try

            Using dbCommand As New SqlCommand("Select WorkOrder.ProductRevision from WorkOrder
                                               WHERE (WorkOrder.WorkOrderNumber = @WorkOrderNumber)", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@WorkOrderNumber", WorkOrderNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return CStr(dbCommand.ExecuteScalar())
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return String.Empty
        End Try
    End Function

    Public Function GetSerialNumberReworkHistory(serilNumber As String) As DataTable
        Dim dataTable As New DataTable()
        Try
            Using dbCommand As New SqlCommand("SELECT  WorkOrderOpSerialNbs.SerialNumber, WorkOrderOperations.Stage, WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.ComponentLocation, WorkOrderOpSerialNbRejections.ReworkDescription, 
                                               WorkOrderOpSerialNbRejections.ReworkDoneBy, WoReworkChecklist.NominalCompVal, WoReworkChecklist.ActualCompVal, WoReworkChecklist.NbofReworkLocPCBA, WoReworkChecklist.NbofFailLoc, 
                                               WoReworkChecklist.ValMeasuredinGldBrd, WoReworkChecklist.ActValAftrRework, WoReworkChecklist.NonRLCComp, ReworkLocperAssdraw
                                               FROM   WorkOrderOperations INNER JOIN
                                               WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                               WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID LEFT OUTER JOIN
                                               WoReworkChecklist ON WorkOrderOpSerialNbRejections.WoOpSlNbRejectID = WoReworkChecklist.WoOpSlNbRejectID
                                               WHERE (WorkOrderOpSerialNbs.SerialNumber = @SerialNumber)", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@SerialNumber", serilNumber)
                Using dataAdapter As New SqlDataAdapter(dbCommand)
                    dataAdapter.Fill(dataTable)
                End Using
            End Using

            Return dataTable
        Catch ex As Exception
            WriteException(ex.Message)
            Return Nothing
        End Try
    End Function

    ''' <summary>
    ''' To Extract Centum Serial Number From Customer Serial Number
    ''' </summary>
    ''' <param name="customerSerialNumber">Customer Serial Number</param>
    ''' <returns>Centum Serial Number</returns>
    Public Function GetCentumSerialNumberForCustomerSerialNumber(customerSerialNumber As String) As String
        Try

            Using dbCommand As New SqlCommand("SELECT WorkOrderOpSerialNbs.SerialNumber
                                               FROM WorkOrder INNER JOIN
                                               WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                               WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                               WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
                                               WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = @CustomerSerilNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@CustomerSerilNumber", customerSerialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return CStr(dbCommand.ExecuteScalar())
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return String.Empty
        End Try
    End Function


    Public Function getProgramSpecifics(programname As String, methodname As String, specificvalue As String, specificcondition As String)
        Dim sqlStr = "SELECT isnull(count(*),0) FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics]  
            where [ProgramName]=@programname and [MethodName]=@methodname and charindex(@SpecificValue,SpecificValue)>=1 
            and charindex(@specificcondition,SpecificConditions)>=1"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@programname", programname.Trim())
        sqlcommand.Parameters.AddWithValue("@methodname", methodname.Trim())
        sqlcommand.Parameters.AddWithValue("@specificvalue", specificvalue.Trim())
        sqlcommand.Parameters.AddWithValue("@specificcondition", specificcondition.Trim())

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Dim count = sqlcommand.ExecuteScalar
        If count > 0 Then
            getProgramSpecifics = True
        Else
            getProgramSpecifics = False
        End If
    End Function
    Public Function getProgramSpecificsExactValue(programname As String, methodname As String, specificvalue As String, specificcondition As String)
        Dim sqlStr = "SELECT isnull(count(*),0) FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics]  where [ProgramName]=@programname and [MethodName]=@methodname and @SpecificValue=SpecificValue and @specificcondition=SpecificConditions"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@programname", programname.Trim())
        sqlcommand.Parameters.AddWithValue("@methodname", methodname.Trim())
        sqlcommand.Parameters.AddWithValue("@specificvalue", specificvalue.Trim())
        sqlcommand.Parameters.AddWithValue("@specificcondition", specificcondition.Trim())
        Dim count = sqlcommand.ExecuteScalar
        If count > 0 Then
            getProgramSpecificsExactValue = True
        Else
            getProgramSpecificsExactValue = False
        End If
    End Function
    Public Function GetSpecificReturnValue(programname As String, methodname As String, specificvalue As String, specificcondition As String) As String
        Dim ReturnValue As String = String.Empty
        Dim cmd As New SqlCommand("select SpecificReturnValue FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] where ProgramName = @programname 
                                    and MethodName = @methodname and charindex(@SpecificValue,SpecificValue)>=1
                                    and charindex(@specificcondition,SpecificConditions)>=1
                                    ", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@programname", programname)
        cmd.Parameters.AddWithValue("@methodname", methodname)
        cmd.Parameters.AddWithValue("@SpecificValue", specificvalue)
        cmd.Parameters.AddWithValue("@specificcondition", specificcondition)
        ReturnValue = cmd.ExecuteScalar
        Return ReturnValue
    End Function

    ' ===== Face Auth stage-rule management (FrmFaceAuthStageRules) =====
    ' Face auth is gated in FrmStageOut via
    '   getProgramSpecifics("FrmStageOut","EnableFaceAuth", <project>, <stage>)
    ' i.e. a Tbl_ProgramSpecifics row whose SpecificValue contains the project
    ' and SpecificConditions contains the (prefix-stripped) stage name. These
    ' helpers let the admin screen manage exactly those rows without raw SQL.
    ' The gate itself is unchanged - a row present = ON, deleted = OFF instantly.

    ''' <summary>All current EnableFaceAuth rules (Project, Stage).</summary>
    Public Function GetFaceAuthStageRules() As DataTable
        Dim dt As New DataTable()
        Dim sql As String =
            "SELECT SpecificValue AS Project, SpecificConditions AS Stage " &
            "FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] " &
            "WHERE ProgramName='FrmStageOut' AND MethodName='EnableFaceAuth' " &
            "ORDER BY SpecificValue, SpecificConditions"
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Using da As New SqlDataAdapter(cmd)
            da.Fill(dt)
        End Using
        Return dt
    End Function

    ''' <summary>True if a rule for this exact project+stage already exists.</summary>
    Public Function FaceAuthStageRuleExists(project As String, stage As String) As Boolean
        Dim sql As String =
            "SELECT COUNT(*) FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] " &
            "WHERE ProgramName='FrmStageOut' AND MethodName='EnableFaceAuth' " &
            "AND SpecificValue=@p AND SpecificConditions=@s"
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@p", project.Trim())
        cmd.Parameters.AddWithValue("@s", stage.Trim())
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Return CInt(cmd.ExecuteScalar()) > 0
    End Function

    ''' <summary>Turn face auth ON for a project+stage. Returns False if it already existed.</summary>
    Public Function AddFaceAuthStageRule(project As String, stage As String) As Boolean
        If FaceAuthStageRuleExists(project, stage) Then Return False
        Dim sql As String =
            "INSERT INTO [SigmaEms].[dbo].[Tbl_ProgramSpecifics] " &
            "(ProgramName, MethodName, SpecificValue, SpecificConditions) " &
            "VALUES ('FrmStageOut','EnableFaceAuth',@p,@s)"
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@p", project.Trim())
        cmd.Parameters.AddWithValue("@s", stage.Trim())
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
        Return True
    End Function

    ''' <summary>Turn face auth OFF (delete the rule) for a project+stage.</summary>
    Public Sub RemoveFaceAuthStageRule(project As String, stage As String)
        Dim sql As String =
            "DELETE FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] " &
            "WHERE ProgramName='FrmStageOut' AND MethodName='EnableFaceAuth' " &
            "AND SpecificValue=@p AND SpecificConditions=@s"
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@p", project.Trim())
        cmd.Parameters.AddWithValue("@s", stage.Trim())
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.ExecuteNonQuery()
    End Sub

    ''' <summary>Distinct project names (Products.Project) for the picker.</summary>
    Public Function GetDistinctProjectsForFaceAuth() As List(Of String)
        Dim list As New List(Of String)
        Dim sql As String =
            "SELECT DISTINCT LTRIM(RTRIM(Project)) AS Project FROM Products " &
            "WHERE Project IS NOT NULL AND LTRIM(RTRIM(Project))<>'' ORDER BY Project"
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Using r As SqlDataReader = cmd.ExecuteReader()
            While r.Read()
                list.Add(Convert.ToString(r("Project")))
            End While
        End Using
        Return list
    End Function

    ''' <summary>Distinct stage names WITHOUT the op-seq prefix
    ''' (OperationMasterList.OperationName) - exactly the value bookingStage
    ''' carries at the gate.</summary>
    Public Function GetDistinctStageNamesForFaceAuth() As List(Of String)
        Dim list As New List(Of String)
        Dim sql As String =
            "SELECT DISTINCT LTRIM(RTRIM(OperationName)) AS OperationName FROM OperationMasterList " &
            "WHERE OperationName IS NOT NULL AND LTRIM(RTRIM(OperationName))<>'' ORDER BY OperationName"
        Dim cmd As New SqlCommand(sql, SigmaEmsConn)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Using r As SqlDataReader = cmd.ExecuteReader()
            While r.Read()
                list.Add(Convert.ToString(r("OperationName")))
            End While
        End Using
        Return list
    End Function


    ''' <summary>
    ''' To get the consumable values from the Product Master. if data is not updated returns empty string
    ''' </summary>
    ''' <param name="productId"> Product Id</param>
    ''' <param name="parameterName">Parameter Name</param>
    ''' <returns>consumable values</returns>
    Public Function GetOptionsForAParameterFromProductMaster(productId As Long, parameterName As String) As String
        Try

            Using dbCommand As New SqlCommand("SELECT TblProductConsumables.AvailableValues
                                               FROM Products INNER JOIN
                                               TblProductConsumables ON Products.ProductID = TblProductConsumables.ProductId
                                               WHERE (Products.ProductID = @ProductID) AND (TblProductConsumables.ParameterName = @ParameterName)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@ProductID", productId)
                dbCommand.Parameters.AddWithValue("@ParameterName", parameterName)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return CStr(dbCommand.ExecuteScalar())
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return String.Empty
        End Try

    End Function

    Public Function GetOptionsForAParameterFromProductMaster(productCode As String, parameterName As String) As String

        Return GetOptionsForAParameterFromProductMaster(GetProductIdForProductCode(productCode), parameterName)
    End Function

    Public Function GetProductIdForProductCode(productCode As String) As Long

        Try
            Using dbCommand As New SqlCommand("SELECT ProductID
                                               FROM Products 
                                               WHERE (ProductCode= @ProductCode)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@ProductCode", productCode)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToInt64(dbCommand.ExecuteScalar())
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return 0
        End Try
    End Function

    Public Function GetTemperaturedetails(ProductCode As String) As String

        Dim resultvalue As String = ""
        Try
            Using dbCommand As New SqlCommand("SELECT SpecificReturnValue
                                               FROM Tbl_ProgramSpecifics 
                                               WHERE (MethodName= @ProductCode)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@ProductCode", ProductCode)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using myReader As SqlDataReader = dbCommand.ExecuteReader()
                    While myReader.Read()
                        resultvalue = myReader("SpecificReturnValue")
                    End While
                End Using


                Return resultvalue
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return resultvalue
        End Try


    End Function







    Function InsertFgSentSerialNumbers(serialNumber As String) As Boolean
        Try
            Using dbCommand As New SqlCommand("INSERT INTO TblFgSentSerialNumbers
                                           (SerialNumber, ScannedDateTime, Operator)
                                           VALUES (@SerialNumber,@ScannedDateTime,@Operator)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
                dbCommand.Parameters.AddWithValue("@ScannedDateTime", Now)
                dbCommand.Parameters.AddWithValue("@Operator", currentUserName)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()
                Return True
            End Using

        Catch ex As Exception
            Return False
        End Try
    End Function

    Function InsertFgBlockedSerialNumbers(serialNumber As String) As Boolean
        Try

            Using dbCommand As New SqlCommand("INSERT INTO TblFgBlockedSerialNumbers
                                           (SerialNumber, ScannedDateTime, Operator)
                                           VALUES (@SerialNumber,@ScannedDateTime,@Operator)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
                dbCommand.Parameters.AddWithValue("@ScannedDateTime", Now)
                dbCommand.Parameters.AddWithValue("@Operator", currentUserName)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()
                Return True
            End Using

        Catch ex As Exception
            Return False
        End Try
    End Function


    Public Function IsSerialNumberSentToFg(serialNumber As String) As Boolean
        Try

            Using dbCommand As New SqlCommand("SELECT SerialNumber
                                               FROM TblFgSentSerialNumbers
                                               WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Dim serialNumberTemp As String = Convert.ToString(dbCommand.ExecuteScalar())

                If serialNumberTemp = String.Empty Then
                    Return False
                Else
                    Return True
                End If

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return True
        End Try

    End Function
    Public Function GetSentSerialNumberDateTime(ByVal serialNumber As String, ByRef Datee As String) As Boolean
        Try

            Using dbCommand As New SqlCommand("SELECT SerialNumber,ScannedDateTime
                                               FROM TblFgSentSerialNumbers
                                               WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Using myReader As SqlDataReader = dbCommand.ExecuteReader()
                    If myReader.HasRows Then
                        Do While myReader.Read()
                            serialNumber = myReader.GetValue(0)
                            Datee = myReader.GetValue(1)

                            Exit Do
                        Loop
                        Return True
                    End If
                End Using

                If serialNumber = String.Empty Then
                    Return False
                Else
                    Return True
                End If

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return True
        End Try

    End Function

    Public Function GetLastBoardOutDatetime(serialNumber As String) As DateTime
        Try
            Using dbCommand As New SqlCommand("SELECT MAX(OutDateTime) AS LastBoardOutDatetime
                                               FROM WorkOrderOpSerialNbs
                                               GROUP BY SerialNumber
                                               HAVING (SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Return Convert.ToDateTime(dbCommand.ExecuteScalar())

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return New DateTime(2018, 3, 1, 0, 0, 0)
        End Try

    End Function

    Public Function IsSerialNumberBlockedInShopfloor(serialNumber As String) As Boolean
        Try

            Using dbCommand As New SqlCommand("SELECT SerialNumber
                                               FROM TblFgBlockedSerialNumbers
                                               WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Dim serialNumberTemp As String = Convert.ToString(dbCommand.ExecuteScalar())

                If serialNumberTemp = String.Empty Then
                    Return False
                Else
                    Return True
                End If

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return True
        End Try

    End Function

    Public Function GetMacIdsForProductId(ByVal productId As Long) As DataTable
        Using dbCommand As New SqlCommand("SELECT MacId as [MAC ID]
                                           FROM TblMacIdMaster
                                           WHERE (ProductId = @ProductId)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@ProductId", productId)

            Using dataAdapter As New SqlDataAdapter(dbCommand)
                Dim dataTable As New DataTable()
                dataAdapter.Fill(dataTable)
                Return dataTable
            End Using
        End Using

    End Function

    Public Function IsValidMacId(ByVal macId As String) As Boolean
        Using dbCommand As New SqlCommand("SELECT Count(MacId) as [MAC ID]
                                           FROM TblMacIdMaster
                                           WHERE (MacId = @MacId)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@MacId", macId)

            Return Convert.ToBoolean(dbCommand.ExecuteScalar())

        End Using

    End Function

    'A16 Hitachi Energy - scanned MAC ID must exist in MasterList.MACIDforHitachiA16
    Public Function IsValidHitachiA16MacId(ByVal macId As String) As Boolean
        Try
            Using dbCommand As New SqlCommand("SELECT COUNT(*) FROM MasterList
                                               WHERE LTRIM(RTRIM(MACIDforHitachiA16)) = @MacId", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@MacId", macId.Trim())
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                IsValidHitachiA16MacId = CInt(dbCommand.ExecuteScalar()) > 0
            End Using
        Catch ex As Exception
            IsValidHitachiA16MacId = False
            Logger.WriteException(ex.Message, "Error in IsValidHitachiA16MacId()")
        End Try
        Logger.WriteEntry("IsValidHitachiA16MacId(" & macId & "): " & IsValidHitachiA16MacId)
    End Function

    'Returns the serial number a MAC ID is already married to (other than currentSerialNb), or "" if none.
    'Rows unlinked by Clear Last Operation carry a "(ULK)" suffix on SerialNumber and are ignored.
    Public Function GetSerialNbForLinkedMacId(ByVal macId As String, ByVal currentSerialNb As String) As String
        Try
            Using dbCommand As New SqlCommand("SELECT TOP 1 WorkOrderOpSerialNbs.SerialNumber
                                               FROM WorkOrderOpSerialNbSubAssemblies INNER JOIN
                                               WorkOrderOpSerialNbs ON WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID
                                               WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'MAC ID')
                                               AND (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = @MacId)
                                               AND (WorkOrderOpSerialNbs.SerialNumber <> @SerialNumber)
                                               AND (WorkOrderOpSerialNbs.SerialNumber NOT LIKE '%(ULK)')
                                               ORDER BY WorkOrderOpSerialNbs.WorkOrderOpSerialNbID DESC", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@MacId", macId.Trim())
                dbCommand.Parameters.AddWithValue("@SerialNumber", currentSerialNb.Trim())
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Dim result As Object = dbCommand.ExecuteScalar()
                If result Is Nothing OrElse result Is DBNull.Value Then Return ""
                Return result.ToString()
            End Using
        Catch ex As Exception
            Logger.WriteException(ex.Message, "Error in GetSerialNbForLinkedMacId()")
            Return ""
        End Try
    End Function

    Sub InsertMacIdForProdcut(ByVal productId As Long, macId As String)
        'Try
        Using dbCommand As New SqlCommand("INSERT INTO TblMacIdMaster
                                               (MacId, ProductId)
                                               VALUES (@MacId,@ProductId)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@MacId", macId)
            dbCommand.Parameters.AddWithValue("@ProductId", productId)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            dbCommand.ExecuteNonQuery()

        End Using
        'Catch ex As Exception
        'MsgBox(ex.Message)
        'End Try
    End Sub

    Public Function GetRejectionFlowSquenceNumberAndWorkOrderId(workOrderOpSerialNbID As Long) As Dictionary(Of Long, String)

        Try

            Using dbCommand As New SqlCommand("SELECT  WorkOrderOperations.WorkOrderID,CASE WHEN WorkOrderOperations.RejectionFlowSequenceNumbers IS NULL THEN '' ELSE WorkOrderOperations.RejectionFlowSequenceNumbers END AS SequenceNumbers
                                               FROM WorkOrderOpSerialNbs INNER JOIN
                                               WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID INNER JOIN
                                               WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID
                                               WHERE (WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", workOrderOpSerialNbID)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using dataReader = dbCommand.ExecuteReader()
                    If dataReader.HasRows Then
                        Dim dictionary As New Dictionary(Of Long, String)
                        While dataReader.Read()
                            dictionary.Add(Convert.ToInt64(dataReader(0)), Convert.ToString(dataReader(1)))
                            Exit While
                        End While
                        Return dictionary
                    End If
                End Using
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
        Return New Dictionary(Of Long, String)
    End Function

    Public Function GetStageForRejectionFlow(workOrderID As Long, operationSequenceNumber As Long) As String
        Try
            Using dbCommand As New SqlCommand("SELECT CONVERT(varchar(50), OperationSequenceNumber) +'-'+ Stage as Stage
                                               FROM WorkOrderOperations
                                               WHERE (WorkOrderID = @WorkOrderID) AND (OperationSequenceNumber = @OperationSequenceNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WorkOrderID", workOrderID)
                dbCommand.Parameters.AddWithValue("@OperationSequenceNumber", operationSequenceNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToString(dbCommand.ExecuteScalar())

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try

        Return String.Empty

    End Function

    Public Sub InsertStageForRejectionFlow(workOrderOpSerialNbID As Long, stage As String, serialNumber As String)
        Try
            Using dbCommand As New SqlCommand("INSERT INTO TblRejectionFlow
                                               (WorkOrderOpSerialNbID, Stage, SerialNumber)
                                               VALUES (@WorkOrderOpSerialNbID,@Stage,@SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", workOrderOpSerialNbID)
                dbCommand.Parameters.AddWithValue("@Stage", stage)
                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Sub InsertStageForMT(workOrderOpSerialNbID As Long, serialnumber As String)
        Try
            Using dbCommand As New SqlCommand("INSERT INTO TblManualTestStage
                                               (WorkOrderOpSerialNbID, SerialNumber)
                                               VALUES (@WorkOrderOpSerialNbID, @SerialNumber)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", workOrderOpSerialNbID)
                dbCommand.Parameters.AddWithValue("@SerialNumber", serialnumber)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub


    Public Function GetMTINDetails(ByVal WorkOrderOpSerialNbID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT  InDateTime  FROM  TblManualTestStage
                                WHERE (WorkOrderOpSerialNbID = '" + WorkOrderOpSerialNbID + "') and (InDateTime is not null and OrginalOutDateTime is null)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Sub UpdateMTStageIn(WorkOrderOpSerialNbID As String)
        Try
            Using dbCommand As New SqlCommand("UPDATE TblManualTestStage
                                               SET InOperator = @InOperator, InDateTime = @InDateTime
                                               WHERE (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID) and InDateTime IS NULL", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@InOperator", currentUserName)
                dbCommand.Parameters.AddWithValue("@InDateTime", Now)
                dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", WorkOrderOpSerialNbID)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Function isPendingForMT(ByVal woOpSlNbId As Long) As Boolean
        Dim sqlStr As String = "SELECT MTId " +
                                "FROM TblManualTestStage " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ") AND (OrginalOutDateTime IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim pendingRejectId As Long = CLng(cmd.ExecuteScalar)
        If pendingRejectId > 0 Then
            isPendingForMT = True
        Else
            isPendingForMT = False
        End If
    End Function

    Public Function IsComponentBaked(workOrder As String, cpn As String, grnNumber As String, lotNumber As String, mpn As String, dateCode As String, qty As String) As Boolean
        Using dbCommand As New SqlCommand("SELECT CASE WHEN COUNT(*) = 1 THEN 1 ELSE 0 END AS IsComponentBaked
                                           FROM TblBakingComponent INNER JOIN
                                           TblBakingTimings ON TblBakingComponent.BakingTimingId = TblBakingTimings.BakingTimingId
                                           WHERE (TblBakingTimings.WorkOrder = @WorkOrder) AND (TblBakingComponent.CPN = @CPN) AND (TblBakingComponent.GrnNumber = @GrnNumber) AND (TblBakingComponent.LotNumber = @LotNumber) AND 
                                           (TblBakingComponent.MPN = @MPN) AND (TblBakingComponent.DateCode = @DateCode) AND (TblBakingComponent.Qty = @Qty)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@WorkOrder", workOrder)
            dbCommand.Parameters.AddWithValue("@CPN", cpn)
            dbCommand.Parameters.AddWithValue("@GrnNumber", grnNumber)
            dbCommand.Parameters.AddWithValue("@LotNumber", lotNumber)
            dbCommand.Parameters.AddWithValue("@MPN", mpn)
            dbCommand.Parameters.AddWithValue("@DateCode", dateCode)
            dbCommand.Parameters.AddWithValue("@Qty", qty)

            Return Convert.ToBoolean(dbCommand.ExecuteScalar())

        End Using

    End Function

    Friend Function InsertExtendedShelfLife(cpnId As Long, dateCode As String,
                                       expiryDate As DateTime, concessionNumber As String, remarks As String, Productname As String) As Boolean
        Try


            Using dbCommand As New SqlCommand() With
        {
            .Connection = SigmaEmsConn,
            .CommandText = "INSERT INTO ComponentMasterDateCodeValidation
                            (ComponentId,ConcessionExpiryDate, DateCode, 
                            ConcessionNoteNo, Remarks, UpdatedBy, UpdatedDate,ProductName)
                            VALUES (@ComponentId,@ConcessionExpiryDate,
                            @DateCode,@ConcessionNoteNo,@Remarks,@UpdatedBy,@UpdatedDate,@ProductName)"
        }

                dbCommand.Parameters.AddWithValue("@ComponentId", cpnId)
                dbCommand.Parameters.AddWithValue("@DateCode", dateCode)
                dbCommand.Parameters.AddWithValue("@ConcessionExpiryDate", expiryDate)
                dbCommand.Parameters.AddWithValue("@ConcessionNoteNo", concessionNumber)
                dbCommand.Parameters.AddWithValue("@Remarks", remarks)
                dbCommand.Parameters.AddWithValue("@UpdatedBy", currentUserName)
                dbCommand.Parameters.AddWithValue("@UpdatedDate", Now)
                dbCommand.Parameters.AddWithValue("@Productname", Productname)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                dbCommand.ExecuteNonQuery()

            End Using
            Return True
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Friend Function GetExtendedDateCodes(cpnId As Integer) As DataTable
        Dim dataTable = New DataTable()

        Using dbCommand As New SqlCommand() With
        {
            .Connection = SigmaEmsConn,
            .CommandText = "SELECT ProductName,ConcessionExpiryDate, DateCode, ConcessionNoteNo, UpdatedBy, UpdatedDate
                            FROM ComponentMasterDateCodeValidation
                            WHERE (ComponentId = @ComponentId)"
        }

            dbCommand.Parameters.AddWithValue("@ComponentId", cpnId)


            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Using dataAdapter As New SqlDataAdapter(dbCommand)
                dataAdapter.Fill(dataTable)
            End Using
        End Using
        Return dataTable
    End Function

#Region "Common Feeder Setup"

    Public Sub UpdateComponentTraceabilityForCommonFeederSetup(runItemID As Long, igaReceiptNumber As String, lotNumber As String, supplierLotNumber As String,
                                                               manufacturerPartNo As String, manufacturerDateCode As String, loadedQty As Single, balanceQty As Single)

        Using dbCommand As New SqlCommand() With
       {
           .CommandText = "UPDATE PP_RunItems
                            SET IgaReceiptNumber = @IgaReceiptNumber, LotNumber = @LotNumber, SupplierLotNumber = @SupplierLotNumber, ManufacturerPartNo = @ManufacturerPartNo, 
                            ManufacturerDateCode = @ManufacturerDateCode,LoadedQty = @LoadedQty, BalanceQty = @BalanceQty, Operator = @Operator, ScanDateTime = @ScanDateTime
                            WHERE (RunItemID = @RunItemID)",
           .Connection = SigmaEmsConn
       }

            dbCommand.Parameters.AddWithValue("@IgaReceiptNumber", igaReceiptNumber)
            dbCommand.Parameters.AddWithValue("@LotNumber", lotNumber)
            dbCommand.Parameters.AddWithValue("@SupplierLotNumber", supplierLotNumber)
            dbCommand.Parameters.AddWithValue("@ManufacturerPartNo", manufacturerPartNo)
            dbCommand.Parameters.AddWithValue("@ManufacturerDateCode", manufacturerDateCode)
            dbCommand.Parameters.AddWithValue("@LoadedQty", loadedQty)
            dbCommand.Parameters.AddWithValue("@BalanceQty", balanceQty)
            dbCommand.Parameters.AddWithValue("@Operator", currentUserName)
            dbCommand.Parameters.AddWithValue("@ScanDateTime", Now)
            dbCommand.Parameters.AddWithValue("@RunItemID", runItemID)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            dbCommand.ExecuteNonQuery()

        End Using

    End Sub

    Public Sub UpdateLoadingVeficationForCommonFeederSetup(runItemId As Long)
        Using dbCommand As New SqlCommand() With
    {
        .CommandText = "UPDATE PP_RunItems
                        SET VerifiedBy = @VerifiedBy
                        WHERE (RunItemID = @RunItemID)",
        .Connection = SigmaEmsConn
    }

            dbCommand.Parameters.AddWithValue("@RunItemID", runItemId)
            dbCommand.Parameters.AddWithValue("@VerifiedBy", currentUserName)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            dbCommand.ExecuteNonQuery()

        End Using
    End Sub

    Public Function GetShelfLifeConcessionExpiryDate(cpn As String, grnNumber As String,
                                                     dateCode As String) As DateTime?
        Using dbCommand As New SqlCommand() With
    {
        .Connection = SigmaEmsConn,
        .CommandText = "SELECT MAX(ComponentMasterDateCodeValidation.ConcessionExpiryDate) AS ExpiryDate
                        FROM ComponentMaster INNER JOIN ComponentMasterDateCodeValidation ON 
                        ComponentMaster.ComponentID = ComponentMasterDateCodeValidation.ComponentId
                        WHERE (ComponentMaster.ComponentPartNumber = @ComponentPartNumber) AND 
                        (ComponentMasterDateCodeValidation.GRnNumber = @GRnNumber) AND 
                        (ComponentMasterDateCodeValidation.DateCode = @DateCode)"
    }

            dbCommand.Parameters.AddWithValue("@ComponentPartNumber", cpn)
            dbCommand.Parameters.AddWithValue("@GRnNumber", grnNumber)
            dbCommand.Parameters.AddWithValue("@DateCode", dateCode)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Dim result = dbCommand.ExecuteScalar()

            If Object.Equals(result, DBNull.Value) Then
                Return Nothing
            Else
                Return Convert.ToDateTime(result)
            End If

        End Using
    End Function

    Public Function IsCommonFeederSetupAvailable(cpn As String, workorder As String) As Boolean

        Using dbCommand As New SqlCommand() With
        {
            .CommandText = "SELECT COUNT(PP_RunItems.ComponentPartNumber) AS CpnCount
                            FROM PP_Run INNER JOIN
                            PP_RunItems ON PP_Run.RunID = PP_RunItems.RunID
                            WHERE (PP_Run.WorkOrderNumber = @WorkOrderNumber) AND 
                            (PP_RunItems.ComponentPartNumber = @ComponentPartNumber) AND 
                            (PP_RunItems.SetNumber = 0) AND (PP_Run.BomProductName LIKE N'CF%')",
            .Connection = SigmaEmsConn
        }

            dbCommand.Parameters.AddWithValue("@ComponentPartNumber", cpn)
            dbCommand.Parameters.AddWithValue("@WorkOrderNumber", workorder)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Dim cpnCount = Convert.ToInt32(dbCommand.ExecuteScalar())

            If cpnCount = 2 Then
                Return True
            Else
                Return False
            End If

        End Using
    End Function

    Public Function GetLoadedQtyForCommonFeederSetup(cpn As String, traceabilityNumber As String) As Integer
        Using dbCommand As New SqlCommand() With
        {
            .CommandText = "SELECT COALESCE(SUM( PP_RunItems.LoadedQty),0) as TotalLoadedQty
                            FROM PP_Run INNER JOIN PP_RunItems ON PP_Run.RunID = PP_RunItems.RunID
                            WHERE (PP_Run.TraceabilityNumber = @TraceabilityNumber) AND (PP_RunItems.ComponentPartNumber = @ComponentPartNumber)",
            .Connection = SigmaEmsConn
        }

            dbCommand.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
            dbCommand.Parameters.AddWithValue("@ComponentPartNumber", cpn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToInt32(dbCommand.ExecuteScalar())

        End Using
    End Function

    Public Function GetAnotherCpnAvailableForFillingDataForCommonFeederSetup(cpn As String, traceabilityNumber As Long) As Long

        Using dbCommand As New SqlCommand() With
        {
            .CommandText = "SELECT PP_RunItems.RunItemID
                            FROM PP_Run INNER JOIN PP_RunItems ON PP_Run.RunID = PP_RunItems.RunID
                            WHERE (PP_RunItems.SetNumber = 0) AND (PP_Run.TraceabilityNumber = @TraceabilityNumber) AND
                            (PP_RunItems.IgaReceiptNumber IS NULL) AND (PP_RunItems.LoadedQty IS NULL) AND 
                            (PP_RunItems.ComponentPartNumber = @ComponentPartNumber)",
            .Connection = SigmaEmsConn
        }

            dbCommand.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
            dbCommand.Parameters.AddWithValue("@ComponentPartNumber", cpn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Return Convert.ToInt64(dbCommand.ExecuteScalar())

        End Using

    End Function

    Public Function GetAnotherTraceabilityNumber(workorder As String, traceabilityNumber As Long) As String

        Using dbCommand As New SqlCommand() With
        {
            .CommandText = "SELECT TraceabilityNumber
                            FROM PP_Run
                            WHERE (WorkOrderNumber = @WorkOrderNumber) AND (TraceabilityNumber <> @TraceabilityNumber)",
            .Connection = SigmaEmsConn
        }

            dbCommand.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
            dbCommand.Parameters.AddWithValue("@WorkOrderNumber", workorder)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())

        End Using

    End Function

#End Region

    Public Function GetInternalSerialNumberForRMASerialNumber(serialNumber As String) As String

        Using dbCommand As New SqlCommand() With
        {
            .CommandText = "SELECT WorkOrderOpSerialNbs.SerialNumber
                            FROM WorkOrderOpSerialNbSubAssemblies INNER JOIN
                            WorkOrderOpSerialNbs ON WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID
                            WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'RMA Customer Serial No.') AND 
                            (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = @SubAssemblySerialNb)",
            .Connection = SigmaEmsConn
        }

            dbCommand.Parameters.AddWithValue("@SubAssemblySerialNb", serialNumber)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())

        End Using

    End Function
    Public Function isr01TraceabilityCompleted(ByVal traceabilityNb As String) As Boolean
        Dim sqlStr As String = "SELECT        PP_RunItems.RunItemID
                                FROM         PP_Run INNER JOIN
                                              PP_RunItems ON PP_Run.RunID = PP_RunItems.RunID
                                WHERE         (PP_Run.TraceabilityNumber = " + traceabilityNb + ") AND 
						                      (PP_RunItems.ManufacturerPartNo ='' or PP_RunItems.ManufacturerPartNo IS NULL OR
						                       PP_RunItems.LotNumber ='' or PP_RunItems.LotNumber IS NULL OR
						                       PP_RunItems.IgaReceiptNumber ='' or PP_RunItems.IgaReceiptNumber IS NULL OR 
						                       PP_RunItems.ManufacturerDateCode ='' or PP_RunItems.ManufacturerDateCode IS NULL OR
						                       PP_RunItems.LoadedQty ='' OR PP_RunItems.LoadedQty IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim runItmId As New DataTable()

        Try
            Dim reader As SqlClient.SqlDataReader = cmd.ExecuteReader
            runItmId.Load(reader)
        Catch ex As Exception
            runItmId.Clear()

        End Try

        If runItmId.Rows.Count > 0 Then
            isr01TraceabilityCompleted = False
        Else
            isr01TraceabilityCompleted = True
        End If
    End Function
    Public Function getPCBPartnumberforTrsacebility(TracebilityNB As String) As String

        Using dbCommand As New SqlCommand() With
        {
            .CommandText = "SELECT        PcbaPartNumber
                            FROM            PP_Run
                            WHERE        (TraceabilityNumber = @TraceabilityNumber)",
            .Connection = SigmaEmsConn
        }

            dbCommand.Parameters.AddWithValue("@TraceabilityNumber", TracebilityNB)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())

        End Using

    End Function
    Public Function productlist() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT ProductCode AS Prd, ProductID FROM  Products ORDER BY Prd"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function eSig_ExtendedExpiryDateValidation(ByVal ComponentPartNumber As String, ByVal ProductName As String, ByVal DateCode As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "eSig_ExtendedExpiryDateValidation"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ComponentPartNumber", ComponentPartNumber)
        cmd.Parameters.AddWithValue("@ProductName", ProductName)
        cmd.Parameters.AddWithValue("@DateCode", DateCode)
        Dim SQLDR As SqlDataAdapter = New SqlDataAdapter(cmd)
        SQLDR.Fill(dt)
        Return dt
    End Function
    Public Function NonCleanBoardViladition(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from NoCleanBoardValidation where SerialNo='" + SerialNo.ToString() + "' and Flag=0"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Sub NonCleanBoardViladition_Update(ByVal SerialNo As String)
        Dim sqlStr As String = "update NoCleanBoardValidation set flag=1 where SerialNo='" + SerialNo.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function NonCleanBoardViladition_Selectdata(ByVal ProductCode As String, ByVal WorkOrderNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "
       SELECT ProductCode, Flag, SerialNo
       FROM NoCleanBoardValidation where ProductCode='" + ProductCode.ToString + "' and flag=1 and WorkOrderNo='" + WorkOrderNo.ToString() + "' "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function getPrdNameAndWoIdForASerialNb(ByVal serialNb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT WorkOrder.ProductID, WorkOrder.WorkOrderID,WorkOrder.ProductCode
                                FROM WorkOrder INNER JOIN WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID 
                                WHERE (WorkOrderSerialNos.SerialNumber ='" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetMacIDLabel(ByVal serialNb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        WorkOrderOpSerialNbs.SerialNumber, WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode, WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb
FROM            WorkOrderOpSerialNbs INNER JOIN
                         WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
WHERE        (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode LIKE N'%MAC%') and  (WorkOrderOpSerialNbs.SerialNumber ='" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetMacIDICTLabel(ByVal serialNb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select MacID
                            from TblMacIDForTemp
                              where (SerialNb='" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetMSL(ByVal PartNb As String, ByVal TracebilityNb As String, ByVal SetNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        WorkOrderNumber, PartNb, TraceabilityNb, SetNo, OpenOperator, OpenDateTime
                               FROM            PP_Run_MSL_Tracking                             
                           WHERE        (TraceabilityNb = '" & TracebilityNb & "') AND (PartNb = '" & PartNb & "') AND (SetNo = '" & SetNo & "') AND (OpenOperator IS NOT NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Sub NonCleanBoardViladition_UpdateToZero(ByVal WorkOrderNo As String)
        Dim sqlStr As String = "update NoCleanBoardValidation set flag=0 where WorkOrderNo='" + WorkOrderNo.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function ProductBatchQty(ByVal productid As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select BatchQty,DynTestBatchQty from Products where ProductID='" + productid + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function getAllSerialNumbersForAWorkOrderId_BatchSplit(ByVal woId As Long) As List(Of String)
        Dim sqlStr As String = "SELECT WorkOrderSerialNos.SerialNumber FROM WorkOrderSerialNos INNER JOIN WorkOrder ON WorkOrderSerialNos.WorkOrderID = WorkOrder.WorkOrderID WHERE WorkOrderSerialNos.WorkOrderID=" + woId.ToString() + " and  WorkOrderSerialNos.WipStage like '%IONIC CONTAMINATION TEST%'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        tempList.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getAllSerialNumbersForAWorkOrderId_BatchSplit = tempList
    End Function

    Public Function getAllSerialNumbersForAWorkOrderId_BatchSplit_DynTest(ByVal woId As Long) As List(Of String)
        Dim sqlStr As String = "SELECT WorkOrderSerialNos.SerialNumber FROM WorkOrderSerialNos INNER JOIN WorkOrder ON WorkOrderSerialNos.WorkOrderID = WorkOrder.WorkOrderID WHERE WorkOrderSerialNos.WorkOrderID=" + woId.ToString() + " and  WorkOrderSerialNos.WipStage like '%DYNE TEST%'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        tempList.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getAllSerialNumbersForAWorkOrderId_BatchSplit_DynTest = tempList
    End Function


    Public Function getAllSerialNumbersForAWorkOrderId_BatchSplit_temp(ByVal woId As Long) As List(Of String)
        Dim sqlStr As String = "SELECT        WorkOrderSerialNos.SerialNumber
                                        FROM            WorkOrder INNER JOIN
                                                                 WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID
                                        WHERE        (WorkOrderSerialNos.WipStage LIKE N'%ionic%') AND (WorkOrder.WorkOrderID = " + woId.ToString() + ") AND 
                                                     WorkOrderSerialNos.SerialNumber NOT IN
							(SELECT         WorkOrderOpSerialNbs.SerialNumber
							FROM            WorkOrder INNER JOIN
													 WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
													 WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
							WHERE        (WorkOrderOperations.OperationName LIKE N'%ionic%') AND (WorkOrder.WorkOrderID = " + woId.ToString() + ") AND (WorkOrderOpSerialNbs.OutDateTime IS NULL))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        tempList.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getAllSerialNumbersForAWorkOrderId_BatchSplit_temp = tempList
    End Function

    Public Function GetRafaelCCBlockedProductcode(ByVal ProductName As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select CCBlockProductcode
                              from TblAoiBlockedRafaelPartNumbers
                              where CCBlockProductcode='" + ProductName.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetIMSINo(ByVal SerialNumber As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbs.SerialNumber, WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode, WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb
                                FROM         WorkOrderOpSerialNbs INNER JOIN
                                             WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
                                WHERE        WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode='IMSI No.' and WorkOrderOpSerialNbs.SerialNumber = '" + SerialNumber.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetCustomerSerilNB(ByVal SerialNumber As String, ByVal ProductCodde As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " Select CustomerSerialNb
        From CustomerSerailNbBeforeSigma
        Where (ProductCode = '" + ProductCodde.ToString() + "') And (CustomerSerialNb ='" + SerialNumber.ToString() + "')"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function GetCustomerSerialNbPattern(ByVal ProductCodde As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " SELECT   OperationSubAssemblies.SubAssemblyPattern
                                 FROM     Operation INNER JOIN
                                          OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID INNER JOIN
                                          Products ON Operation.ProductID = Products.ProductID
                                WHERE     (Products.ProductCode = '" + ProductCodde.ToString() + "') And (OperationSubAssemblies.SubAssemblyProductCode Like N'%Customer %')"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function GetProductNameFromSubbassembly(ByVal ProductCodde As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " SELECT   OperationSubAssemblies.SubAssemblyPattern
                                 FROM     Operation INNER JOIN
                                          OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID INNER JOIN
                                          Products ON Operation.ProductID = Products.ProductID
                                WHERE     (Products.ProductCode = '" + ProductCodde.ToString() + "') And (OperationSubAssemblies.SubAssemblyProductCode Like N'%Product%')"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function



    ' The serial's work-order routing (seq, Stage, OperationName) - FrmStageRevertBulk
    ' resolves the sheet's "Revert Back Stage" against this before reverting anything.
    Public Function GetWoRoutingForSerialNb(ByVal serialNb As String) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT OperationSequenceNumber, ISNULL(Stage, '') AS Stage, ISNULL(OperationName, '') AS OperationName " &
                               "FROM WorkOrderOperations " &
                               "WHERE WorkOrderID = (SELECT TOP 1 WorkOrderID FROM WorkOrderSerialNos WHERE SerialNumber = @SerialNumber) " &
                               "ORDER BY OperationSequenceNumber"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using sda As New SqlDataAdapter(cmd)
                sda.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    'IONC Procedure
    Public Function GetOperationStageForSerialNo(ByVal serialNb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT (CAST(OperationSequenceNumber as nvarchar) +'-'+OperationName) as OperationName, WorkOrderID
FROM WorkOrderOperations where WorkOrderID=(select WorkOrderID from WorkOrderSerialNos where SerialNumber='" + serialNb.ToString() + "') order by OperationSequenceNumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function PassTestBoardDetails_Exist(ByVal serialNb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT * FROM  PassTestBoardDetails where SerialNo='" + serialNb.ToString() + "' AND Status=0"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Sub UpdateWipStage(ByVal SerialNo As String, ByVal WipStage As String)
        Dim sqlStr As String = " UPDATE WorkOrderSerialNos SET WipStage='" + WipStage.ToString() + "' WHERE SerialNumber='" + SerialNo.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub PasstestboardStatusChange(ByVal SerialNo As String)
        Dim sqlStr As String = "UPDATE PassTestBoardDetails SET Status=1 WHERE SerialNo='" + SerialNo.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    Public Function PassTestBoardDetails_Ins(ByVal woOpId As Long, ByVal slNb As String, ByVal nextstage As String, ByVal prevstage As String) As Integer
        Dim sqlStr As String = "PassTestBoardDetails_Ins"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNo", slNb)
        cmd.Parameters.AddWithValue("@NextStage", nextstage)
        cmd.Parameters.AddWithValue("@PrevStage", prevstage)
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
        PassTestBoardDetails_Ins = cmd.ExecuteScalar()
    End Function
    'End IONC Procedure

    'Flux Validation Procedures
    Public Function GetOptionsForAParameterFromProductMaster_Flux(productId As Long, parameterName As String) As DataTable
        Try
            Dim dt As DataTable = New DataTable()
            Dim sqlStr As String = "SELECT TblProductConsumables.AvailableValues FROM Products INNER JOIN TblProductConsumables ON Products.ProductID = TblProductConsumables.ProductId WHERE (Products.ProductID = '" & productId & "') AND (TblProductConsumables.ParameterName like '" & parameterName.ToString() & "')"
            Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
            sda.Fill(dt)
            Return dt
        Catch ex As Exception
            WriteException(ex.Message)
            Dim dt1 As DataTable = New DataTable()
            Return dt1
        End Try

    End Function
    Public Function GetOptionsForAParameterFromProductMaster_Flux(productCode As String, parameterName As String) As DataTable

        Return GetOptionsForAParameterFromProductMaster_Flux(GetProductIdForProductCode(productCode), parameterName)
    End Function

    'Flux Validation Procedure End
    'Backend Tracibility Procedure
    Public Function ProductTypeByProductID(ByVal woNb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select ProductType from WorkOrder where WorkOrderNumber='" + woNb.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function BackEndTraceByWorkorderid(ByVal workorderid As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from WorkOrderBackEndTrace where WorkOrderID=" + workorderid.ToString() + ""
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function ProductNameFromSerailNo(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT Products.ProductID,Products.ProductCode, WorkOrderSerialNos.SerialNumber
FROM Products INNER JOIN WorkOrder ON Products.ProductID = WorkOrder.ProductID INNER JOIN
 WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID   where WorkOrderSerialNos.SerialNumber='" + SerialNo + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    'Backend tricibility procedure end
    Public Function XrayBlock(ByVal productname As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from TblAoiBlockedRafaelPartNumbers where XrayBlockProdName='" + productname.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetProductPartNo(ByVal productid As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " SELECT SUBSTRING(ProductCode, 4, 8) as ProductCode FROM Products where ProductID='" + productid.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetReworkINDate(ByVal WorkOrderOpSerialNbID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        MAX(ReworkInDate) AS ReworkInDate
                               FROM            WorkOrderOpSerialNbRejections
                              WHERE        (WorkOrderOpSerialNbID = '" + WorkOrderOpSerialNbID + "')  and (ReworkDoneDate is null AND ReworkInDate is not null)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetDebugINDate(ByVal WorkOrderOpSerialNbID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        COALESCE(MAX(DebugINDate), '1900-01-01') AS DebugINDate
                               FROM            WorkOrderOpSerialNbRejections
                              WHERE        (WorkOrderOpSerialNbID = '" + WorkOrderOpSerialNbID + "')  and (DebugDate is null AND DebugINDate is not null)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetReworkINDetails(ByVal WorkOrderOpSerialNbID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " SELECT        ReworkInDate
                                 FROM            WorkOrderOpSerialNbRejections
                                   WHERE        (WorkOrderOpSerialNbID = '" + WorkOrderOpSerialNbID + "') and (ReworkInDate is not null and ReworkDoneDate is null)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetDebugINDetails(ByVal WorkOrderOpSerialNbID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " SELECT        DebugINDate
                                 FROM            WorkOrderOpSerialNbRejections
                                   WHERE        (WorkOrderOpSerialNbID = '" + WorkOrderOpSerialNbID + "') and (DebugINDate is not null and DebugDate is null)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Sub UpdateReworkStageIn(rejectionFlowId As String)
        Try
            Using dbCommand As New SqlCommand("UPDATE WorkOrderOpSerialNbRejections
                                               SET ReworkInBy = @InOperator, ReworkInDate = @InDateTime
                                               WHERE  (WorkOrderOpSerialNbID = @RejectionFlowId) and ReworkInDate IS NULL", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@InOperator", currentUserName)
                dbCommand.Parameters.AddWithValue("@InDateTime", Now)
                dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Sub UpdateDebugStageIn(rejectionFlowId As String)
        Try
            Using dbCommand As New SqlCommand("UPDATE WorkOrderOpSerialNbRejections
                                               SET DebugINBy = @InOperator, DebugINDate = @InDateTime
                                               WHERE  (WorkOrderOpSerialNbID = @RejectionFlowId) and DebugDate IS NULL", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@InOperator", currentUserName)
                dbCommand.Parameters.AddWithValue("@InDateTime", Now)
                dbCommand.Parameters.AddWithValue("@RejectionFlowId", rejectionFlowId)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub
    Public Function GetLockDetails(ByVal Prodid As String, ByVal WorkOID As String, ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT Operation.OperationName_Locked, Operation.LockedHours, 
				Operation.OperationName, WorkOrderSerialNos.SerialNumber, 
						Operation.ProductID,WorkOrder.WorkOrderNumber FROM Operation inner JOIN WorkOrder on WorkOrder.ProductID=Operation.ProductID
					INNER JOIN WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID  where Operation.ProductID=" + Prodid.ToString() + " and WorkOrder.WorkOrderID='" + WorkOID.ToString() + "' and  WorkOrderSerialNos.SerialNumber='" + SerialNo.ToString() + "' and OperationName_Locked !='' "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function ExpDate(ByVal SerialNo As String, ByVal OperationName As String, ByVal PID As Integer) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "DECLARE @Hours int = (select LockedHours from operation where ProductID='" + PID.ToString() + "' and OperationName_Locked='" + OperationName.ToString() + "')
        SELECT WorkOrderOpSerialNbs.OutDateTime as OutDateTime_Prv, WorkOrderOpSerialNbs.OutDateTime, WorkOrderOpSerialNbs.PassFail, WorkOrderOperations.OperationName,
        dateadd(HOUR,@Hours, WorkOrderOpSerialNbs.OutDateTime) AS Expdatetime,	DATEDIFF(SECOND, WorkOrderOpSerialNbs.OutDateTime, getdate()) as DateDiff,
		(@Hours) as Exphours
        FROM WorkOrderOperations INNER JOIN WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
	    where WorkOrderOpSerialNbs.SerialNumber ='" + SerialNo.ToString() + "' and  PassFail='p' and OperationName='" + OperationName.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function ReworkExpLock(ByVal SerialNo As String, ByVal OperationName As String, ByVal PID As Integer) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "DECLARE @Hours int = (select LockedHours from operation where ProductID='" + PID.ToString() + "' and OperationName_Locked='" + OperationName.ToString() + "')

                            SELECT         Max(WorkOrderOpSerialNbRejections.ReworkDoneDate) AS ReworkDate,DATEADD(HOUR,@Hours, Max(WorkOrderOpSerialNbRejections.ReworkDoneDate)) AS ExpDate,
                                           DATEDIFF(SECOND, Max(WorkOrderOpSerialNbRejections.ReworkDoneDate), getdate()) as DateDiff,(@Hours) as Exphours
                            FROM            WorkOrderOpSerialNbs INNER JOIN
                                           WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
                            WHERE        (WorkOrderOpSerialNbs.SerialNumber = '" + SerialNo.ToString() + "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function ExpDatefortouchup(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "DECLARE @Hours int = 30;
        SELECT WorkOrderOpSerialNbs.SerialNumber,WorkOrderOpSerialNbs.InDateTime,WorkOrderOpSerialNbs.OutDateTime,WorkOrderOpSerialNbs.PassFail, WorkOrderOperations.OperationName,
        dateadd(MINUTE,@Hours, WorkOrderOpSerialNbs.InDateTime) AS Expdatetime
        FROM WorkOrderOperations INNER JOIN WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
	    where OperationName ='TOUCH UP' and WorkOrderOpSerialNbs.SerialNumber='" + SerialNo.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Sub Insert_ExpOpeTimeBoards(ByVal SerialNo As String, ByVal ExpiredDateTime As Date, ByVal StageOutDateTime As Date, ByVal WorkorderId As Integer)
        Dim sqlStr As String = "ExpOpeTimeBoards_Insert"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNo", SerialNo)
        cmd.Parameters.AddWithValue("@ExpiredDateTime", ExpiredDateTime)
        cmd.Parameters.AddWithValue("@StageOutDateTime", StageOutDateTime)
        cmd.Parameters.AddWithValue("@WorkorderId", WorkorderId)
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub Stager_PP_RunItems_Delete(ByVal runId As Long)
        Dim sqlStr As String = "eSig_Stager_PP_RunItems_Delete"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@RunID", runId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub Stager_PP_RunItems_Append(ByVal runId As Long)
        Dim sqlStr As String = "eSig_Stager_PP_RunItems_Append"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@RunID", runId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetRejectionFlowSquenceNumberAndWorkOrderId_IonicStage(serialno As String) As Dictionary(Of Long, String)

        Try

            Using dbCommand As New SqlCommand("DECLARE @WorkOrderOpSerialNbID int = (select WorkOrderOpSerialNbID from WorkOrderOpSerialNbs where serialnumber=@serialno and OutDateTime!='' and passfail='F')
SELECT  WorkOrderOperations.WorkOrderID,CASE WHEN WorkOrderOperations.RejectionFlowSequenceNumbers IS NULL THEN '' ELSE WorkOrderOperations.RejectionFlowSequenceNumbers END AS SequenceNumbers
 FROM WorkOrderOpSerialNbs INNER JOIN
 WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID
   WHERE (WorkOrderOpSerialNbs.WorkOrderOpSerialNbID =@WorkOrderOpSerialNbID)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@serialno", serialno)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using dataReader = dbCommand.ExecuteReader()
                    If dataReader.HasRows Then
                        Dim dictionary As New Dictionary(Of Long, String)
                        While dataReader.Read()
                            dictionary.Add(Convert.ToInt64(dataReader(0)), Convert.ToString(dataReader(1)))
                            Exit While
                        End While
                        Return dictionary
                    End If
                End Using
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
        Return New Dictionary(Of Long, String)
    End Function

    Public Function Get_WorkOrderOpSerialNbID(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select WorkOrderOpSerialNbID from WorkOrderOpSerialNbs where serialnumber='" + SerialNo.ToString() + "' and OutDateTime!='' and passfail='F'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function Get_ReworkLocationCount(ByVal SerialNo As String, ByVal Location As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbRejections.ComponentLocation, COUNT(WorkOrderOpSerialNbRejections.ComponentLocation) AS Counts, WorkOrderOpSerialNbs.SerialNumber                          
        FROM WorkOrderOpSerialNbRejections INNER JOIN
        WorkOrderOpSerialNbs ON WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID
        where WorkOrderOpSerialNbs.SerialNumber='" + SerialNo + "'  and WorkOrderOpSerialNbRejections.ComponentLocation='" + Location + "'
        GROUP BY WorkOrderOpSerialNbRejections.ComponentLocation, WorkOrderOpSerialNbs.SerialNumber
        HAVING (COUNT(WorkOrderOpSerialNbRejections.ComponentLocation) >= 3)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function Get_ReworkLocation(ByVal WOSEID As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT ComponentLocation, WorkOrderOpSerialNbID, WoOpSlNbRejectID
        FROM WorkOrderOpSerialNbRejections
        WHERE (WorkOrderOpSerialNbID = " + WOSEID + ") AND (ReworkDoneDate IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function Get_WorkOrderOpSerialNbID_new(ByVal serialno As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        WorkOrderOpSerialNbs.WorkOrderOpSerialNbID
FROM            WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
WHERE        (WorkOrderOpSerialNbs.SerialNumber = '" + serialno + "')  AND (WorkOrderOpSerialNbRejections.ReworkDoneDate IS NULL)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function ReworkLockRelease() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select Rework_Lock_Release from TempDataCopy where Rework_Lock_Release !=''"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Sub Workorderserialnoblocking_Ins(ByVal SerialNo As String, ByVal BlockStage As Date, ByVal Status As Date, ByVal createdate As Integer)
        Dim sqlStr As String = "ExpOpeTimeBoards_Insert"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNo", SerialNo)
        cmd.Parameters.AddWithValue("@BlockedStage", BlockStage)
        cmd.Parameters.AddWithValue("@Status", Status)
        cmd.Parameters.AddWithValue("@CreatedDate", createdate)
        cmd.ExecuteNonQuery()
    End Sub
    Public Function OperationLockRelease(ByVal serialnb As String, ByVal operationname As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from OperationLockRelease where Status=1 and SerialNo='" + serialnb.ToString() + "' and stage like '%" + operationname.ToString() + "%'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function TouchUpLock(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        WorkOrderOperations.OperationName, WorkOrderOpSerialNbs.SerialNumber, WorkOrderOpSerialNbs.InDateTime, WorkOrderOpSerialNbs.OutDateTime, WorkOrderOpSerialNbs.PassFail
                                FROM  WorkOrderOperations INNER JOIN
                                                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
                                WHERE        (WorkOrderOpSerialNbs.SerialNumber = '" + SerialNo + "') AND (WorkOrderOperations.OperationName = 'TOUCH UP') 
                                AND ((WorkOrderOpSerialNbs.OutDateTime IS NOT NULL AND WorkOrderOpSerialNbs.PassFail <> N'P') OR (WorkOrderOpSerialNbs.OutDateTime IS NULL))
                                "

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function



    Public Function Lockmanualsoldering(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT WorkOrderOperations.OperationName, WorkOrderOpSerialNbs.SerialNumber, WorkOrderOpSerialNbs.InDateTime
                                FROM WorkOrderOperations INNER JOIN
                                WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
						        where SerialNumber='" + SerialNo + "' and WorkOrderOperations.OperationName='MANUAL SOLDERING'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function GetProductCodeChem(ByVal BOMPartNumber As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        Chemestry
                                FROM            Products
                                WHERE        (ProductCode ='" + BOMPartNumber + "')"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetSMTDetailsForProduct(ByVal Productcode As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        ProductCode,SMTLine
                                FROM            Products
                                WHERE        (ProductCode = '" + Productcode + "') AND (SMTLine IS NOT NULL)"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetTrainingExpDate(ByVal UserName As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select TrainingExpDate
                                  from LoginNames
                                WHERE    TrainingExpDate is not null and  (UserLoginName ='" + UserName + "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetTrainingExpDays(ByVal UserName As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select datediff(day,getdate(),TrainingExpDate)as 'Days' from LoginNames WHERE TrainingExpDate is not null and   UserLoginName='" + UserName + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function BlockedSerialNb(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        SerialNb
                                FROM            TblBlockedSerialNbDump
                                WHERE        (SerialNb = '" + SerialNo + "') and SerialNb is not null"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function IsSerialNumberBlocked(wipstage As String, serialnumber As String)
        Dim snbcount As Integer = 0
        Dim sqlstr = "select count(*) from TblBlockedSerialNbDump where WIP like '%'+@Wip+'%' and SerialNb = @serialNumber"

        Using cmd As New SqlCommand(sqlstr, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@Wip", wipstage)
            cmd.Parameters.AddWithValue("@serialNumber", serialnumber)

            snbcount = Convert.ToInt32(cmd.ExecuteNonQuery)

        End Using

        Return snbcount
    End Function

    Public Function GetSlnbData(serialNumber As String) As String
        Dim result As String = String.Empty

        Dim query As String = "
        SELECT CONCAT(BoxID,'!',SerialNumber) AS slnbdata
        FROM Tbl_PackingBoxContents 
        WHERE SerialNumber = @SerialNumber
        AND SerialNumber NOT IN (
            SELECT SerialNumber 
            FROM DespatchSerialNumbers 
            WHERE SerialNumber = @SerialNumber
        )"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)

            Dim obj = cmd.ExecuteScalar()

            If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                result = obj.ToString()
            End If
        End Using


        Return result
    End Function





    Public Function GetSICDocumentNo(ByVal OperationId As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select SICDocumentNo
                               from WorkOrderOperations
                                WHERE (WorkOrderOperationID = '" + OperationId + "') and SICDocumentNo is not null"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetWorkOrderDate(ByVal OperationId As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select WorkOrderID
                                from WorkOrder
                                WHERE (WorkOrderNumber = '" + OperationId + "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function GetEmailID(ByVal UserName As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        EmailID
                                FROM            LoginNames
                                WHERE        (UserName = '" + UserName + "' and EmailID is not null) "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function GetSentMail(ByVal STNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        STNo
                                FROM            StockTransfer_Email
                                WHERE        (STNo = '" + STNo + "') and STNo is not null"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function GetLocation(ByVal SerialNb As String, ByVal Location As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "
                SELECT        WorkOrderOpSerialNbs.SerialNumber, WorkOrderOpSerialNbRejections.ComponentLocation
                FROM          WorkOrderOpSerialNbs INNER JOIN
                              WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
                WHERE        (WorkOrderOpSerialNbs.SerialNumber = '" + SerialNb + "') AND (WorkOrderOpSerialNbRejections.ComponentLocation = '" + Location + "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Function InsertWithoutAOITestingDone(SerialNb As String) As Boolean
        Try
            Using dbCommand As New SqlCommand("INSERT INTO TblWithoutAOITestingDone
                                           (SerialNb, OutDateTime, Operator)
                                           VALUES (@SerialNb,@OutDateTime,@Operator)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNb", SerialNb)
                dbCommand.Parameters.AddWithValue("@OutDateTime", Now)
                dbCommand.Parameters.AddWithValue("@Operator", currentUserName)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()
                Return True
            End Using

        Catch ex As Exception
            Return False
        End Try
    End Function

    Function StockTransferEmail(STNo As String) As Boolean
        Try
            Using dbCommand As New SqlCommand("INSERT INTO StockTransfer_Email
                                           (STNo, OutDateTime, UserName)
                                           VALUES (@STNo,@OutDateTime,@UserName)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@STNo", STNo)
                dbCommand.Parameters.AddWithValue("@OutDateTime", Now)
                dbCommand.Parameters.AddWithValue("@UserName", currentUserName)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()
                Return True
            End Using

        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function GetLastSTNumber() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "
             Select MAX(STNO) AS LastNumber from StockTrasferHeader"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetUserName(ByVal UserLoginName As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT   UserName
                                FROM     LoginNames
                               WHERE    LTRIM(RTRIM(UserLoginName)) = '" + UserLoginName.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetSetNo(ByVal SetNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        MAX(SetNo) AS SetNo
                            FROM    WorkOrderBackEndTrace
                            WHERE  (WorkOrderID = '" + SetNo + "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetOperationIDForIonic(ByVal AutoWorkOrder As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        WorkOrderOperations.WorkOrderOperationID
                               FROM            WorkOrder INNER JOIN
                                               WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID
                                where WorkOrder.WorkOrderNumber= '" + AutoWorkOrder + "' AND (WorkOrderOperations.OperationName = N'IONIC CONTAMINATION TEST')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetAutoIonicWorkorder(ByVal AutoWorkOrder As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select WorkOrderNo,SerialNb,TestedSerialNb,TestedResult,UpdatedBy,UpdatedDate
                                from TblAutoIonicTemp
                                where WorkOrderNo= '" + AutoWorkOrder + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    'Function InsertAutoIonicWorkOrders(WorkOrderNo As String, SerialNb As String, TestedSerialNb As String, TestedResult As String) As Boolean
    '    Try
    '        Using dbCommand As New SqlCommand("INSERT INTO TblAutoIonicTemp
    '                                       (WorkOrderNo, SerialNb, TestedSerialNb,TestedResult,UpdatedBy,UpdatedDate)
    '                                       VALUES (@WorkOrderNo,@SerialNb,@TestedSerialNb,@TestedResult,@UpdatedBy,@UpdatedDate)", SigmaEmsConn)

    '            dbCommand.Parameters.AddWithValue("@WorkOrderNo", WorkOrderNo)
    '            dbCommand.Parameters.AddWithValue("@SerialNb", SerialNb)
    '            dbCommand.Parameters.AddWithValue("@TestedSerialNb", TestedSerialNb)
    '            dbCommand.Parameters.AddWithValue("@TestedResult", TestedResult)
    '            dbCommand.Parameters.AddWithValue("@UpdatedDate", Now)
    '            dbCommand.Parameters.AddWithValue("@UpdatedBy", currentUserName)

    '            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
    '            dbCommand.ExecuteNonQuery()
    '            Return True
    '        End Using

    '    Catch ex As Exception
    '        Return False
    '    End Try
    'End Function

    Function InsertAutoIonicWorkOrders(WorkOrderNo As String, SerialNb As String, TestedSerialNb As String, TestedResult As String, FailPoint As String, StartingResistivity As String, Sensitivity As String, IPA As String) As Boolean
        Try
            Using dbCommand As New SqlCommand("INSERT INTO TblAutoIonicTemp
                                           (WorkOrderNo, SerialNb, TestedSerialNb,TestedResult,UpdatedBy,UpdatedDate,@FailPoint,@StartingResistivity,@Sensitivity,@IPA)
                                           VALUES (@WorkOrderNo,@SerialNb,@TestedSerialNb,@TestedResult,@UpdatedBy,@UpdatedDate,@FailPoint,@StartingResistivity,@Sensitivity,@IPA)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@WorkOrderNo", WorkOrderNo)
                dbCommand.Parameters.AddWithValue("@SerialNb", SerialNb)
                dbCommand.Parameters.AddWithValue("@TestedSerialNb", TestedSerialNb)
                dbCommand.Parameters.AddWithValue("@TestedResult", TestedResult)
                dbCommand.Parameters.AddWithValue("@UpdatedDate", Now)
                dbCommand.Parameters.AddWithValue("@UpdatedBy", currentUserName)
                dbCommand.Parameters.AddWithValue("@FailPoint", FailPoint)
                dbCommand.Parameters.AddWithValue("@StartingResistivity", StartingResistivity)
                dbCommand.Parameters.AddWithValue("@Sensitivity", Sensitivity)
                dbCommand.Parameters.AddWithValue("@IPA", IPA)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()
                Return True
            End Using

        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GetFromCPN(ByVal Item As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        FromCPN
                                FROM            StockTransferDetaile
                             where (StoresUpdate<>'COMPLETE'or StoresUpdate is null) and LTRIM(RTRIM(FromCPN))= '" + Item.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetProductCodeExp(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select ProductCode,ExpireyDate
                                 from products
                                WHERE        (ProductCode = '" + SerialNo + "') and ExpireyDate is not null "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function


    Public Function getreflowvalues(ByVal ProductCode As String, ByVal Side As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT PcbaPartNumber,Side,TCLocation,TAL_LCL,TAL_UCL,Peak_LCL,Peak_UCL
                                FROM TblReflowControlLimit_Master WHERE PcbaPartNumber='" + ProductCode.ToString() + "' AND Side='" + Side.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Sub insertintoreflowlimit(ByVal woId As Long, ByVal Productcode As String, ByVal Side As String, ByVal loc As String, ByVal TAL_LCL As Integer, ByVal TAL_UCL As Integer, ByVal Peak_LCL As Integer, ByVal Peak_UCL As Integer)
        Dim sqlStr As String = "INSERT INTO TblReflowControlLimit " &
                                "(WorkOrderID, PcbaPartNumber, Side, TCLocation, TAL_LCL, TAL_UCL, Peak_LCL, Peak_UCL) " &
                                "VALUES (" & woId & ", '" & Productcode & "', '" & Side & "', '" & loc & "', '" & TAL_LCL & "',  '" & TAL_UCL & "','" & Peak_LCL & "','" & Peak_UCL & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetBlockStatus(woid As Long, ByVal side As String) As Long
        Try
            Using dbCommand As New SqlCommand("select MAX(CONVERT(int,IsBlocked)) AS 'IsBlocked' from TblReflowControlLimit where WorkOrderID = " + woid.ToString() + " and Side ='" + side.ToString() + "'", SigmaEmsConn)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToInt64(dbCommand.ExecuteScalar())
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
        End Try

        Return -1
    End Function

    Public Function IsPrevDone(ByVal woId As Long, ByVal Side As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT * FROM TblReflowControlLimit WHERE  WorkorderID = " + woId.ToString() + " AND Side = '" + Side.ToString() + "' AND TAL_OUT_Actual IS NULL"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetWOtoCheck(ByVal woId As Long, ByVal Side As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT   WorkOrderSerialNos.SerialNumber FROM     WorkOrder INNER JOIN
                                WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID
                                WHERE (WorkOrderSerialNos.WipStage LIKE '%" & Side & "%') AND (WorkOrder.WorkOrderID = " + woId.ToString() + ") AND 
                                WorkOrderSerialNos.SerialNumber IN (SELECT WorkOrderOpSerialNbs.SerialNumber FROM   WorkOrder INNER JOIN
								WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
								WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID
                                WHERE (WorkOrderOperations.Stage LIKE '%" & Side & "%') AND (WorkOrder.WorkOrderID = " + woId.ToString() + ") 
                                AND (WorkOrderOpSerialNbs.InDateTime IS NOT NULL))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function getWOQty(ByVal woId As Long) As Integer
        Dim sqlStr As String = "SELECT  COUNT(SerialNumber) AS WipQty FROM  WorkOrderSerialNos
                                WHERE        (WorkOrderID =  " & woId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim Qty As String = cmd.ExecuteScalar

        getWOQty = Qty
    End Function

    Public Function GetWOSerialNoandWIP(ByVal woId As Long) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT SerialNumber AS 'SerialNb', WipStage+'(BLOCK)' AS 'WIP'
                                FROM WorkOrderSerialNos WHERE  WorkorderID = " + woId.ToString() + ""
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function BlockallSerialnoofWorkorder(WOSerialNB As DataTable) As Boolean

        Try
            For Each dataRow As DataRow In WOSerialNB.Rows

                Using dbCommand As New SqlCommand() With
                    {
                    .CommandText = "INSERT INTO TblBlockedSerialNbDump (SerialNb, WIP)
                                    VALUES (@SerialNb,@WIP)",
                    .Connection = SigmaEmsConn
                    }
                    dbCommand.Parameters.AddWithValue("@SerialNb", dataRow("SerialNb"))
                    dbCommand.Parameters.AddWithValue("@WIP", dataRow("WIP"))

                    If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                    dbCommand.ExecuteNonQuery()
                End Using
            Next

            Return True
        Catch ex As Exception
            WriteException(ex.Message)
            Return False
        End Try
    End Function

    ''' ''''''''''''''''''''''''''''''''''''''''''''''''''''

    ' Links a board to every live component of its run.
    '
    ' ONE set-based INSERT: the board is either fully linked or not linked at all. This used to be
    ' a SELECT followed by a row-by-row insert loop with no transaction, which 'Return False'd on
    ' the first failure - committing a PARTIAL link set. The caller then Exit Sub'd before writing
    ' the PP_TraceabilityLinkNewSerialNbs header row, so the scan looked to the operator like it
    ' had simply not registered (no message, no grid row, linked-qty unchanged). On the inevitable
    ' rescan the components that HAD succeeded were inserted a second time - PP_TraceabilityLinkNew
    ' has no unique key on (PcbaSerialNumber, RunItemID), only the non-unique IX_RunItemID, so
    ' nothing in the database stops that. The missing header row also defeats the duplicate guard
    ' in markTraceability, which seeds pcbaSerialNumbersSet from that very table.
    '
    ' NOT EXISTS additionally makes the link idempotent, so a rescan now repairs rather than doubles.
    '
    ' PcbBatchID IS NULL excludes the lazily-created PCB batch rows from this blanket fan-out.
    ' Those are linked per serial by LinkPcbBatchForSerial from the board's own bake-in record -
    ' without this filter the second batch's row would be linked to every serial of the run and
    ' we would be straight back to the collapsed-date-code bug that feature exists to fix.
    ' Normal reels and the legacy appendPpOtherComp(.., "PCB", ..) row are both NULL, so
    ' non-gated products are unaffected.
    ' excludeLegacyPcbRow: pass True on a PCB-batch-linked run. Such a run can still carry the legacy
    ' 'PCB' pseudo-feeder row (a run created before the gate applied to it). Blanket-linking that row
    ' as well as the board's own batch row gives one serial TWO PCB date codes.
    Public Function getRunitemsandlinkSerialNo(ByVal serialNo As String, ByVal runId As Long, ByRef errMsg As String,
                                               Optional ByVal excludeLegacyPcbRow As Boolean = False) As Boolean
        errMsg = ""
        ' The Tbl_TraceabilityLinkPool row rides in the SAME transaction as the link, so the pool
        ' can never claim a board is linked when the link failed. It is a cache in front of the
        ' 5.67M-row PP_TraceabilityLinkNewSerialNbs for the AOI gate - see
        ' sql/Tbl_TraceabilityLinkPool.sql. Failing to write it must not fail the link, but with
        ' XACT_ABORT the whole batch rolls back together, which is the safe direction: a missing
        ' pool row only costs a fallback lookup later, a phantom one would pass an unlinked board.
        Using cmd As New SqlCommand("SET XACT_ABORT ON;
                                     BEGIN TRANSACTION;

                                     INSERT INTO PP_TraceabilityLinkNew (PcbaSerialNumber, RunItemID)
                                     SELECT @SerialNumber, ri.RunItemID
                                     FROM PP_RunItems ri
                                     WHERE ri.RunID = @RunID
                                       AND ri.ReelChanged = 0
                                       AND ri.PcbBatchID IS NULL
                                       AND (@ExcludeLegacyPcbRow = 0 OR ri.FeederPosition <> 'PCB')
                                       AND NOT EXISTS (SELECT 1 FROM PP_TraceabilityLinkNew l
                                                       WHERE l.PcbaSerialNumber = @SerialNumber
                                                         AND l.RunItemID = ri.RunItemID);

                                     IF NOT EXISTS (SELECT 1 FROM Tbl_TraceabilityLinkPool
                                                    WHERE SerialNumber = @SerialNumber)
                                        INSERT INTO Tbl_TraceabilityLinkPool (SerialNumber)
                                        VALUES (@SerialNumber);

                                     COMMIT TRANSACTION;", SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@SerialNumber", serialNo)
            cmd.Parameters.AddWithValue("@RunID", runId)
            cmd.Parameters.AddWithValue("@ExcludeLegacyPcbRow", If(excludeLegacyPcbRow, 1, 0))
            Try
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                errMsg = "Failed to link serial " & serialNo & " to the run components: " & ex.Message
                Logger.WriteEntry("getRunitemsandlinkSerialNo failed for serial '" & serialNo &
                                  "' RunID " & runId & ": " & ex.ToString())
                Return False
            End Try
        End Using
    End Function

    ' No longer used by the linking path - getRunitemsandlinkSerialNo does the whole board in one
    ' set-based INSERT. Kept because it is Public and this codebase has no find-references; note
    ' that it still swallows its exception, so do not reintroduce it into a loop.
    Public Function appendSlNowithRunItems(ByVal serialNo As String, ByVal runItemId As Long) As Boolean

        Dim sqlStr As String = "INSERT INTO PP_TraceabilityLinkNew (PcbaSerialNumber, RunItemID) " &
                                "VALUES ('" & serialNo & "', '" & runItemId & "')"
        Dim cmd2 As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd2.CommandType = CommandType.Text
        Try
            cmd2.ExecuteNonQuery()
            appendSlNowithRunItems = True
        Catch ex As Exception
            appendSlNowithRunItems = False
        End Try

    End Function

#Region "PCB batch traceability (bare-PCB identity per serial)"

    ' The bare PCB is NOT a feeder. Its identity is captured per serial at 'PCB BAKING IN',
    ' while the batch is still physically segregated, and replayed at PP linking - because the
    ' boards are shuffled after baking, so scan order at linking carries no batch information.
    ' Gate is data-driven (Tbl_ProgramSpecifics), enabled per product code. Rafael only for now.

    ' CAPTURE side - opt-IN per product ('PcbBatchTrace'). Rafael (R01*) only for now.
    '
    ' The batch fields are filled by scanning the data matrix rather than typed, so making this
    ' mandatory costs the operator nothing and it would be reasonable to run it plant-wide. It is
    ' deliberately NOT plant-wide yet: a product whose bare PCBs carry no scannable batch label
    ' would be blocked at stage-out by a scan that cannot be performed, and that has not been
    ' verified outside Rafael. Widen by adding rows, once that is known.
    ' Resolves a PCB-gate row for a product, matching the stored SpecificValue as a PREFIX of the
    ' product code, and hands back its SpecificReturnValue (used as the effective date).
    '
    ' WHY PREFIX AND NOT PER-PRODUCT ROWS
    ' The scope of this feature is "all Rafael products", which IS a prefix - R01. A list of
    ' individual product codes is a snapshot of the products that existed the day it was written:
    ' a Rafael product released next month would have no row, so capture would never run for it
    ' and its boards would silently carry NO PCB traceability at all. That is the exact failure
    ' the customer raised, reintroduced quietly, on new products nobody is watching yet. One 'R01'
    ' row covers every Rafael product, past and future, with nothing to remember.
    '
    ' Note the CHARINDEX direction: CHARINDEX(SpecificValue, @ProductCode) = 1 means the STORED
    ' value must appear at the START of the product code. The ordinary getProgramSpecifics helper
    ' matches the other way round (passed value inside stored value), which cannot express this.
    '
    ' Longest match wins, so a full product code still overrides a prefix - useful for carving a
    ' single product out, or giving one an different effective date, without touching code.
    Public Function TryGetPcbGate(ByVal methodName As String, ByVal productCode As String,
                                  ByRef specificReturnValue As String) As Boolean
        specificReturnValue = ""
        If String.IsNullOrWhiteSpace(productCode) Then Return False

        ' SpecificValue '*' = every product (plant-wide). It always ranks LAST, so any prefix or
        ' full product-code row still overrides it - e.g. 'R01' keeps its own effective date.
        Using cmd As New SqlCommand("SELECT TOP 1 ISNULL(SpecificReturnValue, '')
                                     FROM Tbl_ProgramSpecifics
                                     WHERE ProgramName = 'FrmStageout'
                                       AND MethodName = @MethodName
                                       AND LEN(SpecificValue) > 0
                                       AND (SpecificValue = '*' OR CHARINDEX(SpecificValue, @ProductCode) = 1)
                                     ORDER BY CASE WHEN SpecificValue = '*' THEN 0 ELSE LEN(SpecificValue) END DESC", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@MethodName", methodName)
            cmd.Parameters.AddWithValue("@ProductCode", productCode.Trim())
            Try
                Dim o As Object = cmd.ExecuteScalar()
                If o Is Nothing OrElse o Is DBNull.Value Then Return False
                specificReturnValue = Convert.ToString(o)
                Return True
            Catch ex As Exception
                Logger.WriteEntry("TryGetPcbGate(" & methodName & ", " & productCode & ") failed: " & ex.Message)
                Return False
            End Try
        End Using
    End Function

    Public Function IsPcbBatchCaptureEnabled(ByVal productCode As String) As Boolean
        Dim unused As String = ""
        Return TryGetPcbGate("PcbBatchTrace", productCode, unused)
    End Function

    ' LINK side - narrower and opt-IN. This is what removes the PCB pseudo-feeder row and starts
    ' hard-rejecting boards with no bake-in record, so it is enabled per product once that product's
    ' capture is known to be running cleanly. Rafael first.
    Public Function IsPcbBatchLinkEnabled(ByVal productCode As String) As Boolean
        Dim unused As String = ""
        Return TryGetPcbGate("PcbBatchLink", productCode, unused)
    End Function

    ' Enabled + EFFECTIVE DATE in one lookup, from the matching PcbBatchLink row's
    ' SpecificReturnValue. Blank = applies to every work order.
    Public Function TryGetPcbBatchLinkGate(ByVal productCode As String, ByRef cutoff As String) As Boolean
        Return TryGetPcbGate("PcbBatchLink", productCode, cutoff)
    End Function

    ' Enabled + EFFECTIVE DATE for the AOI traceability gate, same shape.
    Public Function TryGetAoiTraceabilityGate(ByVal productCode As String, ByRef cutoff As String) As Boolean
        Return TryGetPcbGate("AoiTraceabilityGate", productCode, cutoff)
    End Function

    ' True only when the product is link-enabled AND the work order was released on or after the
    ' cutoff. A work order released earlier was built under the old rules - its boards have no
    ' bake-in record and its run already carries the legacy PCB pseudo-feeder row - so it must
    ' keep the old behaviour end to end. This is what lets the gate be switched on without
    ' waiting for a not-yet-baked work order.
    '
    ' A work order whose date cannot be resolved is treated as PRE-cutoff (old behaviour) - never
    ' start hard-rejecting boards on a work order we cannot classify.
    Public Function IsPcbBatchLinkEnabledForWo(ByVal productCode As String, ByVal woNb As String) As Boolean
        Dim cutoffText As String = ""
        If Not TryGetPcbBatchLinkGate(productCode, cutoffText) Then Return False

        Dim cutoff As Date
        If String.IsNullOrWhiteSpace(cutoffText) Then Return True          'no cutoff configured
        If Not Date.TryParse(cutoffText, cutoff) Then
            Logger.WriteEntry("PcbBatchLink: cutoff date '" & cutoffText & "' for product '" & productCode &
                              "' is not a valid date. Treating work order '" & woNb & "' as pre-cutoff.")
            Return False
        End If

        Using cmd As New SqlCommand("SELECT TOP 1 WorkOrderDate FROM WorkOrder WHERE WorkOrderNumber = @WorkOrderNumber", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrderNumber", woNb)
            Try
                Dim o As Object = cmd.ExecuteScalar()
                If o Is Nothing OrElse o Is DBNull.Value Then Return False
                Return CDate(o) >= cutoff
            Catch ex As Exception
                Logger.WriteEntry("IsPcbBatchLinkEnabledForWo failed for WO '" & woNb & "': " & ex.Message)
                Return False
            End Try
        End Using
    End Function

    ' Same link gate reached from the linking side, where only the RunID is in hand. One query
    ' for both the product code and the run's work order, then the same effective-date rule.
    Public Function IsPcbBatchLinkEnabledForRun(ByVal runId As Long) As Boolean
        Dim prdCode As String = ""
        Dim woNb As String = ""
        Using cmd As New SqlCommand("SELECT PcbaPartNumber, WorkOrderNumber FROM PP_Run WHERE RunID = @RunID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            Try
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        prdCode = Convert.ToString(rdr("PcbaPartNumber"))
                        woNb = Convert.ToString(rdr("WorkOrderNumber"))
                    End If
                End Using
            Catch ex As Exception
                Return False
            End Try
        End Using
        Return IsPcbBatchLinkEnabledForWo(prdCode, woNb)
    End Function

    ' The batch currently being baked for this work order - the one the operator is scanning
    ' boards against. Returns BatchID, DateCode, BatchQty and how many serials are already
    ' recorded against it, so the caller can enforce the qty ceiling.
    Public Function GetOpenPcbBakingBatch(ByVal woNb As String) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT TOP 1 b.BatchID, b.PcbPartNb, b.DateCode, b.BatchQty,
                                            ISNULL((SELECT COUNT(*) FROM Tbl_PcbBakingSerial s
                                                    WHERE s.BatchID = b.BatchID), 0) AS LinkedQty
                                     FROM Tbl_PcbBakingBatch b
                                     WHERE b.WorkOrderNumber = @WorkOrderNumber AND b.ClosedAt IS NULL
                                     ORDER BY b.BatchID DESC", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrderNumber", woNb)
            Using sda As New SqlDataAdapter(cmd)
                sda.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Function AppendPcbBakingBatch(ByVal woNb As String, ByVal pcbPartNb As String,
                                         ByVal supplierLot As String, ByVal baanLot As String,
                                         ByVal grnNumber As String, ByVal dateCode As String,
                                         ByVal mfrPartNb As String, ByVal batchQty As Integer,
                                         ByVal scannedBy As String,
                                         Optional ByVal supplierName As String = "") As Long
        Using cmd As New SqlCommand("INSERT INTO Tbl_PcbBakingBatch
                                        (WorkOrderNumber, PcbPartNb, SupplierLot, BaanLot, GrnNumber,
                                         DateCode, MfrPartNb, BatchQty, ScannedBy, SupplierName)
                                     VALUES (@WorkOrderNumber, @PcbPartNb, @SupplierLot, @BaanLot, @GrnNumber,
                                             @DateCode, @MfrPartNb, @BatchQty, @ScannedBy, @SupplierName);
                                     SELECT CAST(SCOPE_IDENTITY() AS BIGINT)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SupplierName", If(String.IsNullOrEmpty(supplierName), CObj(DBNull.Value), supplierName))
            cmd.Parameters.AddWithValue("@WorkOrderNumber", woNb)
            cmd.Parameters.AddWithValue("@PcbPartNb", pcbPartNb)
            cmd.Parameters.AddWithValue("@SupplierLot", If(String.IsNullOrEmpty(supplierLot), CObj(DBNull.Value), supplierLot))
            cmd.Parameters.AddWithValue("@BaanLot", If(String.IsNullOrEmpty(baanLot), CObj(DBNull.Value), baanLot))
            cmd.Parameters.AddWithValue("@GrnNumber", If(String.IsNullOrEmpty(grnNumber), CObj(DBNull.Value), grnNumber))
            cmd.Parameters.AddWithValue("@DateCode", If(String.IsNullOrEmpty(dateCode), CObj(DBNull.Value), dateCode))
            cmd.Parameters.AddWithValue("@MfrPartNb", If(String.IsNullOrEmpty(mfrPartNb), CObj(DBNull.Value), mfrPartNb))
            cmd.Parameters.AddWithValue("@BatchQty", batchQty)
            cmd.Parameters.AddWithValue("@ScannedBy", scannedBy)
            Return CLng(cmd.ExecuteScalar())
        End Using
    End Function

    Public Sub ClosePcbBakingBatch(ByVal batchId As Long)
        Using cmd As New SqlCommand("UPDATE Tbl_PcbBakingBatch SET ClosedAt = GETDATE()
                                     WHERE BatchID = @BatchID AND ClosedAt IS NULL", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@BatchID", batchId)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function GetPcbBakingBatchLinkedQty(ByVal batchId As Long) As Integer
        Using cmd As New SqlCommand("SELECT ISNULL(COUNT(*), 0) FROM Tbl_PcbBakingSerial WHERE BatchID = @BatchID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@BatchID", batchId)
            Return CInt(cmd.ExecuteScalar())
        End Using
    End Function

    ' DELETE then INSERT: a board has exactly one bare PCB, so re-recording after a PCB
    ' replacement (the bake-in record being cleared and re-recorded) must supersede, not stack.
    Public Sub AppendPcbBakingSerial(ByVal batchId As Long, ByVal serialNb As String,
                                     ByVal woOpSlNbId As Long, ByVal recordedBy As String)
        Using cmd As New SqlCommand("DELETE FROM Tbl_PcbBakingSerial WHERE SerialNumber = @SerialNumber;
                                     INSERT INTO Tbl_PcbBakingSerial
                                        (SerialNumber, BatchID, WorkOrderOpSerialNbID, RecordedBy)
                                     VALUES (@SerialNumber, @BatchID, @WoOpSlNbID, @RecordedBy)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            cmd.Parameters.AddWithValue("@BatchID", batchId)
            cmd.Parameters.AddWithValue("@WoOpSlNbID", If(woOpSlNbId > 0, CObj(woOpSlNbId), DBNull.Value))
            cmd.Parameters.AddWithValue("@RecordedBy", recordedBy)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ' 0 when this board has no bake-in record - the linking side treats that as a hard stop.
    Public Function GetPcbBatchIdForSerial(ByVal serialNb As String) As Long
        Using cmd As New SqlCommand("SELECT BatchID FROM Tbl_PcbBakingSerial WHERE SerialNumber = @SerialNumber", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            Try
                Dim o As Object = cmd.ExecuteScalar()
                If o Is Nothing OrElse o Is DBNull.Value Then Return 0
                Return CLng(o)
            Catch ex As Exception
                Return 0
            End Try
        End Using
    End Function

    Public Function GetPcbBakingBatchDetails(ByVal batchId As Long) As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT BatchID, PcbPartNb, SupplierLot, BaanLot, GrnNumber,
                                            DateCode, MfrPartNb, BatchQty, ISNULL(SupplierName, '') AS SupplierName
                                     FROM Tbl_PcbBakingBatch WHERE BatchID = @BatchID", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@BatchID", batchId)
            Using sda As New SqlDataAdapter(cmd)
                sda.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Function GetOrCreatePcbRunItemForBatch(ByVal runId As Long, ByVal batchId As Long) As Long
        Using cmd As New SqlCommand("eSig_GetOrCreatePcbRunItemForBatch", SigmaEmsConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@RunID", runId)
            cmd.Parameters.AddWithValue("@BatchID", batchId)
            Try
                Dim o As Object = cmd.ExecuteScalar()
                If o Is Nothing OrElse o Is DBNull.Value Then Return 0
                Return CLng(o)
            Catch ex As Exception
                Logger.WriteEntry("GetOrCreatePcbRunItemForBatch failed for RunID " & runId & " BatchID " & batchId & ": " & ex.Message)
                Return 0
            End Try
        End Using
    End Function

    ' Links THIS board to the PCB batch it was actually baked in - the whole point of the
    ' feature. Must be called BEFORE the blanket fan-out so a board with no bake-in record is
    ' rejected without leaving a half-linked serial behind.
    Public Function LinkPcbBatchForSerial(ByVal serialNb As String, ByVal runId As Long, ByRef errMsg As String) As Boolean
        errMsg = ""

        Dim batchId As Long = GetPcbBatchIdForSerial(serialNb)
        If batchId = 0 Then
            errMsg = "No PCB baking record found for serial " & serialNb &
                     ". The board must be scanned at 'PCB BAKING IN' against its PCB batch before linking."
            Return False
        End If

        Dim runItemId As Long = GetOrCreatePcbRunItemForBatch(runId, batchId)
        If runItemId = 0 Then
            errMsg = "Could not resolve the PCB traceability record for serial " & serialNb &
                     " (batch " & batchId & "). Contact IT."
            Return False
        End If

        'Idempotent: re-linking the same board must not duplicate the PCB row.
        Using cmd As New SqlCommand("IF NOT EXISTS (SELECT 1 FROM PP_TraceabilityLinkNew
                                                    WHERE PcbaSerialNumber = @SerialNumber AND RunItemID = @RunItemID)
                                        INSERT INTO PP_TraceabilityLinkNew (PcbaSerialNumber, RunItemID)
                                        VALUES (@SerialNumber, @RunItemID)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            cmd.Parameters.AddWithValue("@RunItemID", runItemId)
            Try
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                errMsg = "Failed to link the PCB record for serial " & serialNb & ": " & ex.Message
                Return False
            End Try
        End Using

        Return True
    End Function

    ' Keeps the recent-link pool small. Called once when the PP linking form opens, so the pool
    ' maintains itself without a SQL Agent job. Bounded DELETE TOP inside the proc, so it can
    ' never become a long lock on a table the line is writing to; a backlog just takes a few
    ' sessions to clear. Never allowed to disturb the operator - a failed purge is logged only.
    Public Sub PurgeTraceabilityLinkPool(Optional ByVal retentionDays As Integer = 14)
        Using cmd As New SqlCommand("eSig_PurgeTraceabilityLinkPool", SigmaEmsConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@RetentionDays", retentionDays)
            Try
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Logger.WriteEntry("PurgeTraceabilityLinkPool failed: " & ex.Message)
            End Try
        End Using
    End Sub

    ' AOI traceability gate. One round trip, two index seeks (see
    ' sql/eSig_CheckSerialTraceability.sql - the supporting index is what keeps it cheap).
    ' Returns False only if the check itself could not be run; a board that genuinely has no
    ' records returns True with both flags False, so the caller can distinguish "not traceable"
    ' from "could not tell" and never blocks the line over a transient DB error.
    ' minWoDate: the gate applies only to work orders released on or after this date. Blank =
    ' no cutoff, gate applies to everything. A board from an earlier work order comes back with
    ' gateApplies = False and is passed through untouched - that is what makes this safe to
    ' switch on while work is in flight.
    Public Function GetSerialTraceabilityStatus(ByVal serialNb As String,
                                                ByVal minWoDate As String,
                                                ByRef gateApplies As Boolean,
                                                ByRef hasSmtLink As Boolean,
                                                ByRef hasPcbBatch As Boolean,
                                                ByRef hasNegativeBalance As Boolean,
                                                Optional ByVal checkNegativeBalance As Boolean = False,
                                                Optional ByVal ignoreLegacyPcbRow As Boolean = False,
                                                Optional ByVal negativeCheckFromDate As String = "") As Boolean
        gateApplies = False
        hasSmtLink = False
        hasPcbBatch = False
        hasNegativeBalance = False
        Using cmd As New SqlCommand("eSig_CheckSerialTraceability", SigmaEmsConn)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            ' Sent ONLY when asked for: the proc version before the negative-balance check has no
            ' such parameters and would reject the whole call ("too many arguments"), switching
            ' the existing SMT-link check off with it. So the 'PpLinkBalanceGate' row that turns
            ' this on must go in after sql/eSig_CheckSerialTraceability.sql has been re-run.
            If checkNegativeBalance Then
                cmd.Parameters.AddWithValue("@CheckNegativeBalance", 1)
                cmd.Parameters.AddWithValue("@IgnoreLegacyPcbRow", If(ignoreLegacyPcbRow, 1, 0))
                ' Effective date from the 'PpLinkBalanceGate' row. Unparseable = do NOT run the
                ' negative check (logged): applying it to every old work order would hold boards
                ' from reels that went negative long before this control existed.
                Dim negFrom As Date
                If String.IsNullOrWhiteSpace(negativeCheckFromDate) Then
                    cmd.Parameters.AddWithValue("@NegativeCheckFromDate", DBNull.Value)
                ElseIf Date.TryParse(negativeCheckFromDate, negFrom) Then
                    cmd.Parameters.AddWithValue("@NegativeCheckFromDate", negFrom)
                Else
                    Logger.WriteEntry("PpLinkBalanceGate: cutoff '" & negativeCheckFromDate & "' is not a valid date. AOI negative-balance check skipped.")
                    cmd.Parameters("@CheckNegativeBalance").Value = 0
                End If
            End If

            Dim parsedDate As Date
            If Not String.IsNullOrWhiteSpace(minWoDate) AndAlso Date.TryParse(minWoDate, parsedDate) Then
                cmd.Parameters.AddWithValue("@MinWorkOrderDate", parsedDate)
            Else
                'Unparseable or absent cutoff must not silently gate everything - leave it NULL
                'only when genuinely absent, and log a bad value so a typo is visible.
                If Not String.IsNullOrWhiteSpace(minWoDate) Then
                    Logger.WriteEntry("AoiTraceabilityGate: cutoff date '" & minWoDate & "' is not a valid date. Gate applied to all work orders.")
                End If
                cmd.Parameters.AddWithValue("@MinWorkOrderDate", DBNull.Value)
            End If

            Try
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    If rdr.Read() Then
                        gateApplies = Convert.ToBoolean(rdr("GateApplies"))
                        hasSmtLink = Convert.ToBoolean(rdr("HasSmtLink"))
                        hasPcbBatch = Convert.ToBoolean(rdr("HasPcbBatch"))
                        For i As Integer = 0 To rdr.FieldCount - 1 'absent from the older proc version
                            If rdr.GetName(i) = "HasNegativeBalance" Then
                                hasNegativeBalance = Convert.ToBoolean(rdr(i))
                                Exit For
                            End If
                        Next
                    End If
                End Using
                Return True
            Catch ex As Exception
                Logger.WriteEntry("GetSerialTraceabilityStatus failed for serial '" & serialNb & "': " & ex.Message)
                Return False
            End Try
        End Using
    End Function

#End Region

    Public Function CheckMacIDAvl(ByVal Productcode As String, ByVal Machid As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select Products.ProductCode,TblMacIdMaster.MacId from Products inner join
                                TblMacIdMaster on Products.ProductID=TblMacIdMaster.ProductId
                                where Products.ProductCode='" & Productcode & "' and TblMacIdMaster.MacId='" & Machid & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt

    End Function
    Public Sub appendMachID(ByVal woOpSerialNbID As Long, ByVal SerialNb As String, ByVal Machid As String)

        Dim sqlStr As String = "INSERT INTO MachIDLinking (WorkOrderOpSerialNbID, SerialNumber, Machid) " &
                                "VALUES (" & woOpSerialNbID & ", '" & SerialNb & "', '" & Machid & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()

    End Sub
    Public Function CheckDuplictMachId(ByVal Machid As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select SerialNumber,Machid from MachIDLinking where  Machid='" & Machid & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt

    End Function
    Public Function valdlinkedserno(ByVal serialno As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " select SerialNumber,Machid from MachIDLinking where  SerialNumber='" & serialno & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetWorkorderOpsrialnumid(ByVal serialno As String) As Long

        Dim sqlStr As String = " Select Max(WorkOrderOpSerialNbID) from WorkOrderOpSerialNbs where SerialNumber='" & serialno & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Try
            Dim tempId As Long = CLng(cmd.ExecuteScalar)
            If tempId = 0 Then
                GetWorkorderOpsrialnumid = -1
            Else
                GetWorkorderOpsrialnumid = tempId
            End If
        Catch ex As Exception
            GetWorkorderOpsrialnumid = -1
        End Try


    End Function

    Public Function getlinkedserialno(ByVal serialno As String)

        Dim sqlStr As String = " Select Machid from MachIDLinking where SerialNumber='" & serialno & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Try
            Dim tempId As String = CStr(cmd.ExecuteScalar)

            If tempId Is Nothing Then
                getlinkedserialno = -1
            Else
                getlinkedserialno = tempId
            End If
        Catch ex As Exception
            getlinkedserialno = -1
        End Try


    End Function

    Public Function BlockedSerialNbsForPreBakking(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT  SerialNumber FROM TblBlockedSerialnosForPreBake
                                WHERE (SerialNumber = '" + SerialNo + "') and SerialNumber is not null and Status ='Blocked'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function UnBlockedSerialNbsForPreBakking(ByVal SerialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT  SerialNumber,max(Unblockeddate)as 'Unblockeddate' FROM TblBlockedSerialnosForPreBake
                                WHERE (SerialNumber = '" + SerialNo + "') and SerialNumber is not null and Status ='UnBlocked'
                                    group by SerialNumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Sub InsertFgBlockedSerialNumbersForPreBakking(serialNumber As String, stage As String)


        Using dbCommand As New SqlCommand("INSERT INTO TblBlockedSerialnosForPreBake
                                           (SerialNumber,Stage,Operator, BlockedDate,Status)
                                           VALUES (@SerialNumber,@Stage,@Operator,@BlockedDate,@Status)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
            dbCommand.Parameters.AddWithValue("@Stage", stage)
            dbCommand.Parameters.AddWithValue("@Operator", currentUserName)
            dbCommand.Parameters.AddWithValue("@BlockedDate", Now)
            dbCommand.Parameters.AddWithValue("@Status", "Blocked")

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            dbCommand.ExecuteNonQuery()

        End Using

    End Sub
    Public Function GetAOIINDate(ByVal serialNo As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select WorkOrderOpSerialNbs.OutDateTime from workorderoperations
inner join WorkOrderOpSerialNbs on workorderoperations.WorkOrderOperationID=WorkOrderOpSerialNbs.WorkOrderOperationID
where WorkOrderOpSerialNbs.SerialNumber='" + serialNo + "' and workorderoperations.OperationName = 'AOI TOP'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetComponentPartfromMaster(ByVal Parts As String, ByVal Sts As Integer) As DataTable
        Dim dt As DataTable = New DataTable()

        If Sts = 0 Then
            Dim sqlStr As String = "SELECT  *  FROM  ComponentMaster
                                WHERE (ComponentPartNumber = '" + Parts + "')"
            Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
            sda.Fill(dt)
            Return dt

        ElseIf Sts = 1 Then


            Dim sqlStr As String = "SELECT  *  FROM  ComponentMaster
                                WHERE (ComponentPartNumber = '" + Parts + "') and MeasurementUnit is null and NominalValue is null and PercentageTolerance is null"
            Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
            sda.Fill(dt)
            Return dt
        End If


        Return dt

    End Function

    Public Sub UpdateComponentMaster(Part As String, MeasureUnit As String, NominalVal As Double, PercentageTolerance As Double)
        Try
            Using dbCommand As New SqlCommand("UPDATE ComponentMaster
                                               SET MeasurementUnit = @MeasurementUnit, NominalValue = @NominalValue, PercentageTolerance = @PercentageTolerance, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate
                                               WHERE (ComponentPartNumber = @ComponentPartNumber)  and MeasurementUnit is null and NominalValue is null and PercentageTolerance is null", SigmaEmsConn)


                dbCommand.Parameters.AddWithValue("@MeasurementUnit", MeasureUnit)
                dbCommand.Parameters.AddWithValue("@NominalValue", NominalVal)

                dbCommand.Parameters.AddWithValue("@PercentageTolerance", PercentageTolerance)

                dbCommand.Parameters.AddWithValue("@UpdatedBy", currentUserName)
                dbCommand.Parameters.AddWithValue("@UpdatedDate", Now)

                dbCommand.Parameters.AddWithValue("@ComponentPartNumber", Part)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                dbCommand.ExecuteNonQuery()

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub
    Sub InsertMPNBlock(ByVal CPN As String, MPN As String, MFR As String, BlockedType As String, BlockReference As String, BlockedBy As String, BlockedDate As Date)
        'Try
        Using dbCommand As New SqlCommand("INSERT INTO TblMPNBlock
                                               (CPN, MPN,MFR,BlockedType,BlockReference,BlockedBy,BlockedDate)
                                               VALUES (@CPN,@MPN,@MFR,@BlockedType,@BlockReference,@BlockedBy,@BlockedDate)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@CPN", CPN)
            dbCommand.Parameters.AddWithValue("@MPN", MPN)
            dbCommand.Parameters.AddWithValue("@MFR", MFR)
            dbCommand.Parameters.AddWithValue("@BlockedType", BlockedType)
            dbCommand.Parameters.AddWithValue("@BlockReference", BlockReference)
            dbCommand.Parameters.AddWithValue("@BlockedBy", BlockedBy)
            dbCommand.Parameters.AddWithValue("@BlockedDate", BlockedDate)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            dbCommand.ExecuteNonQuery()

        End Using
        'Catch ex As Exception
        'MsgBox(ex.Message)
        'End Try
    End Sub
    Public Function GetMPNdetails() As DataTable

        Using dbCommand As New SqlCommand("SELECT [CPN]
      ,[MPN]
      ,[MFR]
      ,[BlockedType]
      ,[BlockReference]
      ,[BlockedBy]
      ,[BlockedDate] FROM [TblMPNBlock]", SigmaEmsConn)

            Using dataAdapter As New SqlDataAdapter(dbCommand)
                Dim dataTable As New DataTable()
                dataAdapter.Fill(dataTable)
                Return dataTable
            End Using
        End Using

    End Function
    Public Function GetMPNBlockDetails(ByVal CPN As String, ByVal MPN As String)
        Dim dt As DataTable = New DataTable()
        Dim query As String = "  Select Count(*) as BlockCount from TblMPNBlock
  where CPN='" + CPN + "' and MPN='" + MPN + "'"
        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Return (cmd.ExecuteScalar())
    End Function

    Public Function GetMPNandDateCodeBlockDetails(ByVal CPN As String, ByVal MPN As String, ByVal DateCode As String)
        Dim dt As DataTable = New DataTable()
        Dim query As String = "  Select Count(*) as BlockCount from TblMPNBlock
    where CPN='" + CPN + "' and MPN='" + MPN + "' and DateCode='" + DateCode + "'"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Return (cmd.ExecuteScalar())
    End Function
    Public Function GetDateCodeForCPNMPN(ByVal CPN As String, ByVal MPN As String)
        Dim dt As DataTable = New DataTable()
        Dim query As String = "  Select isnull(DateCode,'') as DateCode  from TblMPNBlock
    where CPN='" + CPN + "' and MPN='" + MPN + "' "
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        GetDateCodeForCPNMPN = (cmd.ExecuteScalar())
    End Function
    Public Function GetFirstScanedBinCodeforaTraceability(ByVal CPN As String, ByVal Runid As String)
        Dim dt As DataTable = New DataTable()
        Dim query As String = "Select top 1 PP_RunItems.ManufacturerPartNo from PP_Run inner join PP_RunItems On PP_RunItems.RunID=PP_Run.RunID
  where ComponentPartNumber ='AS300582-AA-4-3B-20' And PP_Run.RunID='" + Runid + "' order by RunItemID"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Return (cmd.ExecuteScalar())
    End Function
    Public Function GetMPNBlockReferenceDetails(ByVal CPN As String, ByVal MPN As String)
        Dim dt As DataTable = New DataTable()
        Dim query As String = "  Select BlockReference from TblMPNBlock
  where CPN='" + CPN + "' and MPN='" + MPN + "'"

        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Return (cmd.ExecuteScalar())
    End Function
    Public Function SLLinkedDetails(ByVal TraceabilityNumber As String, ByVal PcbaSerialNumber As String) As DataTable
        Dim dt As DataTable = New DataTable
        Dim sqlstr As String = "Select * from PP_TraceabilityLinkNewSerialNbs where TraceabilityNumber='" + TraceabilityNumber + "' and PcbaSerialNumber='" + PcbaSerialNumber + "'"

        Dim cmd As New SqlCommand(sqlstr, SigmaEmsConn)

        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@TraceabilityNumber", TraceabilityNumber)
        cmd.Parameters.AddWithValue("@PcbaSerialNumber", PcbaSerialNumber)
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt

        'Dim dt As DataTable = New DataTable()
        'Dim query As String = "Select * from PP_TraceabilityLinkNewSerialNbs where TraceabilityNumber='" + TraceabilityNumber + "' and PcbaSerialNumber='" + PcbaSerialNumber + "'"
        'Dim cmd As New SqlCommand(query, SigmaEmsConn)
        'cmd.CommandType = CommandType.Text
        'Return (cmd.ExecuteScalar())
    End Function
    Public Function BlockedSerialNbWIP(ByVal SerialNo As String, ByVal WIP As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT        SerialNb
                                FROM            TblBlockedSerialNbDump
                                WHERE        (SerialNb = '" + SerialNo + "') and SerialNb is not null and WIP like '%" + WIP + "%'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function isserialnbblocked(serialnumber As String) As Integer
        Dim isblocked As Integer = 0

        Dim query As String = "select count(*)   from TblBlockedSerialNbDump where SerialNb =  @SerialNb"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNb", serialnumber)
            isblocked = Convert.ToInt32(cmd.ExecuteScalar())
        End Using
        Return isblocked
    End Function


    Public Function Reworkavailable(serialnumber As String) As Integer
        Dim availablecount As Integer = 0

        Dim query As String = "
             SELECT         Count(*)
            FROM            WorkOrder INNER JOIN
                                     WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                     WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                     WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
            WHERE        (WorkOrderOpSerialNbs.SerialNumber = @SerialNumber) AND (WorkOrderOpSerialNbRejections.ReworkDoneDate IS NULL )"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialnumber)
            availablecount = Convert.ToInt32(cmd.ExecuteScalar())
        End Using
        Return availablecount
    End Function





    Public Function GetConcessionNO(ByVal SerialNB As String) As String
        Dim Con As SqlConnection = New SqlConnection("Data Source=CTMDB;Initial Catalog=SigmaEms;User ID=mis;Password=CHANGE_ME_DB_PASSWORD")
        Dim SN As String = SerialNB.Trim()
        Dim query As String = "SELECT cn.ConcessionNumber
FROM [CTMDB].CentumEms.dbo.TblConcessionNote cn
INNER JOIN WorkOrder wo ON rtrim(substring(cn.WorkOrderNo_Qty,0,CHARINDEX('/',cn.WorkOrderNo_Qty))) like wo.WorkOrderNumber
INNER JOIN WorkOrderSerialNos wos ON wo.WorkOrderID = wos.WorkOrderID
WHERE cn.ConcessionNumber is not null and  SerialNumber = '" + SN + "'"
        If Not Con.State = ConnectionState.Open Then Con.Open()
        Dim Cmd As New SqlCommand(query, Con)
        Cmd.CommandType = CommandType.Text
        Dim A As String = Cmd.ExecuteScalar()
        Return (Cmd.ExecuteScalar())

        'Cmd.ExecuteScalar()

    End Function
    Public Function GetProdutEditorMail(ByVal Emp As String) As String
        ' Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select  ProductMasterEmpMail from MasterList where ProductMasterEmpID ='" + Emp + "'"
        ' If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Return (cmd.ExecuteScalar())
    End Function

    Public Function GetProdutApproverMail(ByVal Emp As String) As String
        ' Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " Select  ProductMasterApproverMail from MasterList where ProductMasterEmpID  ='" + Emp + "'"
        ' If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Return (cmd.ExecuteScalar())
    End Function
    Public Sub convertWipStageReworkFromWipstage(ByVal serialNb As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(WipStage, ' (Debug)', '') " &
                                "WHERE (SerialNumber = '" & serialNb & "')"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    'Public Sub updaterework(ByVal RejectID As Long)
    '    Dim sqlStr As String = "UPDATE  WorkOrderOpSerialNbRejections
    '                            SET ReworkDoneBy = '" & currentUserName & "', ReworkDoneDate = '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "'
    '                            WHERE ( WorkOrderOpSerialNbRejections.WoOpSlNbRejectID= " & RejectID & ")"
    '    If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    cmd.ExecuteNonQuery()

    'End Sub
    Public Sub updaterework(ByVal WorkOrderOpSerialNbID As Long)
        Dim sqlStr As String = "UPDATE  WorkOrderOpSerialNbRejections
                                SET ReworkDoneBy = '" & currentUserName & "', ReworkDoneDate = '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "'
                                WHERE ( WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID  = " & WorkOrderOpSerialNbID & ") and ReworkDoneDate is null"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()

    End Sub
    Public Function GetOperation(ByVal productid As Integer) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select distinct Operation.OperationSequenceNumber,Operation.OperationName,Operation.YieldLossPercentage,Stage,StageGroup,Operation.UpdatedBy,UpdatedDate,TravellerRemark,TravellerDescription,CTQs
,SICDocumentNo,RejectionFlowSequenceNumbers,OperationName_Locked,LockedHours,UPH,SolderCount
from Products inner join  Operation on Products.productid=Operation.productid
where Products.productid=@productid order by OperationSequenceNumber"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@productid", productid)
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function AppendOperationsForAProduct(dataTable As DataTable, productID As Integer)


        Dim updateDate = Date.Now
        Dim updatedby = currentUserName
        Dim insertQuery As String = "INSERT INTO Operation(ProductID,OperationSequenceNumber, OperationName, YieldLossPercentage, Stage, StageGroup, UpdatedBy, UpdatedDate,TravellerRemark,TravellerDescription,CTQs,SICDocumentNo,RejectionFlowSequenceNumbers,
OperationName_Locked,LockedHours,UPH,SolderCount) 
                             VALUES (@ProductID,@OperationSequenceNumber, @OperationName, @YieldLossPercentage, @Stage, @StageGroup, @UpdatedBy, @UpdatedDate,@TravellerRemark,@TravellerDescription,@CTQs,@SICDocumentNo,@RejectionFlowSequenceNumbers,
@OperationName_Locked,@LockedHours,@UPH,@SolderCount)"

        ' Create a SqlCommand with parameters
        Using cmd As New SqlCommand(insertQuery, SigmaEmsConn)
            cmd.Parameters.Add("@ProductID", SqlDbType.Int)
            cmd.Parameters.Add("@OperationSequenceNumber", SqlDbType.Int)
            cmd.Parameters.Add("@OperationName", SqlDbType.VarChar)
            cmd.Parameters.Add("@YieldLossPercentage", SqlDbType.Decimal)
            cmd.Parameters.Add("@Stage", SqlDbType.VarChar)
            cmd.Parameters.Add("@StageGroup", SqlDbType.VarChar)
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.VarChar)
            cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime)
            cmd.Parameters.Add("@TravellerRemark", SqlDbType.VarChar)
            cmd.Parameters.Add("@TravellerDescription", SqlDbType.VarChar)
            cmd.Parameters.Add("@CTQs", SqlDbType.VarChar)
            cmd.Parameters.Add("@SICDocumentNo", SqlDbType.VarChar)
            cmd.Parameters.Add("@RejectionFlowSequenceNumbers", SqlDbType.VarChar)
            cmd.Parameters.Add("@OperationName_Locked", SqlDbType.VarChar)
            cmd.Parameters.Add("@LockedHours", SqlDbType.VarChar)
            cmd.Parameters.Add("@UPH", SqlDbType.VarChar)
            cmd.Parameters.Add("@SolderCount", SqlDbType.Int)

            ' Iterate through each row in the DataTable and insert the values into the table
            For Each row As DataRow In dataTable.Rows
                cmd.Parameters("@ProductID").Value = productID
                cmd.Parameters("@OperationSequenceNumber").Value = row("OperationSequenceNumber")
                cmd.Parameters("@OperationName").Value = row("OperationName")
                cmd.Parameters("@YieldLossPercentage").Value = row("YieldLossPercentage")
                cmd.Parameters("@Stage").Value = row("Stage")
                cmd.Parameters("@StageGroup").Value = row("StageGroup")
                cmd.Parameters("@UpdatedBy").Value = updatedby
                cmd.Parameters("@UpdatedDate").Value = updateDate
                cmd.Parameters("@TravellerRemark").Value = row("TravellerRemark")
                cmd.Parameters("@TravellerDescription").Value = row("TravellerDescription")
                If cmd.Parameters("@OperationName").Value = "ETL TOF FUNCTIONAL TEST" Then
                    cmd.Parameters("@CTQs").Value = "Ensure After testing Respective License key is placed on the respective PCBAs (Red, Green, White-4)"
                Else
                    cmd.Parameters("@CTQs").Value = ""
                End If
                cmd.Parameters("@SICDocumentNo").Value = row("SICDocumentNo")
                cmd.Parameters("@RejectionFlowSequenceNumbers").Value = row("RejectionFlowSequenceNumbers")
                cmd.Parameters("@OperationName_Locked").Value = row("OperationName_Locked")
                cmd.Parameters("@LockedHours").Value = row("LockedHours")
                cmd.Parameters("@UPH").Value = row("UPH")
                cmd.Parameters("@SolderCount").Value = row("SolderCount")

                cmd.ExecuteNonQuery()
            Next
            MsgBox("Data Updated")

        End Using


    End Function

    Public Function maxWorkopid(ByVal serialnumber As String) As Boolean
        Dim sqlStr As String = "Select Count(MaxOp) Countofmax from (
Select Max(WorkOrderOpSerialNbID) as MaxOp from workorder inner join 
WorkOrderOperations on  workorder.WorkOrderID=WorkOrderOperations.WorkOrderID
inner join WorkOrderOpSerialNbs on WorkOrderOperations.WorkOrderOperationID=WorkOrderOpSerialNbs.WorkOrderOperationID
where WorkOrderOpSerialNbs.SerialNumber= '" + serialnumber + "' and WorkOrderOpSerialNbs.WorkOrderOperationID=(
Select Max(WorkOrderOpSerialNbs.WorkOrderOperationID) as MaxOp from  WorkOrderOpSerialNbs where WorkOrderOpSerialNbs.SerialNumber= '" + serialnumber + "') and PassFail='P') as A"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim Opcount = CLng(cmd.ExecuteScalar)
        If Opcount = 0 Then
            maxWorkopid = False
        Else
            maxWorkopid = True
        End If
    End Function
    'Public Function getsysDateTime() As DateTime
    '    Dim sqlStr As String = "select SYSDATETIME()"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    Try
    '        getsysDateTime = cmd.ExecuteScalar
    '    Catch ex As Exception

    '    End Try
    '    Return getsysDateTime
    'End Function
    Public Function checksubassemblies(ByVal product As String, ByVal serial As String) As Dictionary(Of String, Integer)
        Dim sqlStr As String = "SELECT count(WorkOrder .productcode) as Countoflinks,substring(WorkOrder.productcode,0,CHARINDEX('-',WorkOrder.productcode)) as productcode
                                FROM WorkOrderOpSerialNbSubAssemblies INNER JOIN 
                                WorkOrderOpSerialNbs ON WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID = WorkOrderOpSerialNbs.WorkOrderOpSerialNbID INNER JOIN 
                                WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID INNER JOIN 
                                WorkOrder ON WorkOrderOperations.WorkOrderID = WorkOrder.WorkOrderID
                                WHERE  (WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = '" + serial + "') and substring(WorkOrder.productcode,0,CHArRINDEX('-',WorkOrder.productcode))='" + product + "'
								group by substring(WorkOrder.productcode,0,CHARINDEX('-',WorkOrder.productcode))"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempdic As New Dictionary(Of String, Integer)
        Do While MyReader.Read()
            tempdic.Add(MyReader("productcode"), MyReader("Countoflinks"))
        Loop

        Return tempdic
    End Function
    Public Function getdata(ByVal productid As String) As String
        Dim sqlStr As String = "select distinct SubAssemblyPattern from [OperationSubAssemblies] 
  inner join Operation on [OperationSubAssemblies].OperationID=Operation.OperationID
  inner join Products on Products.ProductID=Operation.ProductID where SubAssemblyProductCode='DataKeys' and Products.ProductID='" + productid + "'"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getdata = cmd.ExecuteScalar

    End Function
    Public Function getLockedOutdateTime(ByVal productid As String, ByVal serialNo As String, ByVal OperationName As String) As DateTime
        Dim sqlStr As String = "Select distinct Outdatetime from Workorder 
                                inner join WorkOrderOperations on Workorder.WorkOrderID=WorkOrderOperations.WorkOrderID
                                inner join WorkOrderOpSerialNbs on WorkOrderOpSerialNbs.WorkOrderOperationID=WorkOrderOperations.WorkOrderOperationID
                                inner join Products on Products.ProductCode=Workorder.ProductCode
                                where  SerialNumber='" + serialNo + "' and WorkOrderOperations.OperationName=
                                (select  OperationName from Operation inner join Products on Operation.ProductID=Products.ProductID where LockedOperations='" + OperationName + "' and Products.ProductID='" + productid + "')
"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLockedOutdateTime = cmd.ExecuteScalar

    End Function
    Public Function getlockedHours(ByVal productid As String, ByVal OperationName As String) As Integer
        Dim sqlStr As String = "select case when LockedHours is null then  HoursLocked Else LockedHours end as LockedHours  from Operation inner join Products on Operation.ProductID=Products.ProductID where LockedOperations='" + OperationName + "' and Products.ProductID='" + productid + "'"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getlockedHours = cmd.ExecuteScalar
        Catch ex As Exception
            getlockedHours = 0
        End Try

    End Function

    Public Function getSubassemblyforG3LC(ByVal SerialNumber As String) As String
        Dim sqlStr As String = "Select WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb,SubAssemblyProductCode from Workorder
                inner join WorkOrderOperations on Workorder.WorkOrderID=WorkOrderOperations.WorkOrderID
                inner join WorkOrderOpSerialNbs on WorkOrderOperations.WorkOrderOperationID=WorkOrderOpSerialNbs.WorkOrderOperationID
                inner join WorkOrderOpSerialNbSubAssemblies on WorkOrderOpSerialNbs.WorkOrderOpSerialNbID=WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
                where WorkOrderOperations.OperationName='MECHANICAL ASSEMBLY' and WorkOrderOpSerialNbs.SerialNumber=@SerialNumber and( SubAssemblyProductCode='A161KHW000621R0001')
                order by SubAssemblyProductCode desc"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
        cmd.CommandType = CommandType.Text
        getSubassemblyforG3LC = cmd.ExecuteScalar()
    End Function

    ''' <summary>
    ''' Returns the married sub-assembly value (SubAssemblySerialNb) for a given parent serial and
    ''' sub-assembly product code (e.g. "IWR Number", "GS1 Number", "Strip Supplier GS1",
    ''' "Sl. No. - KIT BOX"). Latest marriage wins. Empty string if none. Used by the Inito NG
    ''' FVI-2 / FVI-3 validations to compare live scans against what was married earlier.
    ''' </summary>
    Public Function GetMarriedSubAssemblyValue(ByVal parentSerial As String, ByVal subAssemblyProductCode As String) As String
        Dim sqlStr As String = "SELECT TOP 1 sub.SubAssemblySerialNb " &
            "FROM WorkOrderOpSerialNbSubAssemblies sub " &
            "INNER JOIN WorkOrderOpSerialNbs wosn ON wosn.WorkOrderOpSerialNbID = sub.WorkOrderOpSerialNbID " &
            "WHERE wosn.SerialNumber = @parent AND sub.SubAssemblyProductCode = @code " &
            "ORDER BY sub.WoOpSlNbSubAssyID DESC"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@parent", parentSerial)
            cmd.Parameters.AddWithValue("@code", subAssemblyProductCode)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    Public Function getSubassemblyforG1LB(ByVal SerialNumber As String) As String
        Dim sqlStr As String = "Select WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb,SubAssemblyProductCode from Workorder
            inner join WorkOrderOperations on Workorder.WorkOrderID=WorkOrderOperations.WorkOrderID
            inner join WorkOrderOpSerialNbs on WorkOrderOperations.WorkOrderOperationID=WorkOrderOpSerialNbs.WorkOrderOperationID
            inner join WorkOrderOpSerialNbSubAssemblies on WorkOrderOpSerialNbs.WorkOrderOpSerialNbID=WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
            where WorkOrderOperations.OperationName='MECHANICAL ASSEMBLY' and WorkOrderOpSerialNbs.SerialNumber=@SerialNumber and( SubAssemblyProductCode='A161KHW000601R0002')
            order by SubAssemblyProductCode desc"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
        getSubassemblyforG1LB = cmd.ExecuteScalar()
    End Function
    'Public Function getStageInRequired(ByVal workorderid As Integer, ByVal OperationName As String) As String
    '    Dim sqlStr As String = "Select StageInRequired from WorkOrderOperations where workorderid=@workorderid and OperationName=@OperationName"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.Parameters.AddWithValue("@workorderid", workorderid)
    '    cmd.Parameters.AddWithValue("@OperationName", OperationName)
    '    cmd.CommandType = CommandType.Text
    '    ' getStageInRequired = cmd.ExecuteScalar()
    '    Dim result As Object = cmd.ExecuteScalar()
    '    If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
    '        Return Convert.ToString(result)
    '    Else
    '        Return String.Empty
    '    End If
    'End Function
    Public Function getStageInRequired(ByVal ProductID As Integer, ByVal OperationName As String) As String
        Dim sqlStr As String = "Select StageInRequired from Operation where ProductID=@ProductID and OperationName=@OperationName"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProductID", ProductID)
        cmd.Parameters.AddWithValue("@OperationName", OperationName)
        cmd.CommandType = CommandType.Text
        ' getStageInRequired = cmd.ExecuteScalar()
        Dim result As Object = cmd.ExecuteScalar()
        If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
            Return Convert.ToString(result)
        Else
            Return String.Empty
        End If


    End Function
    Public Function ConcessionSLBlock(ByVal SerialNo As String, ByVal Stage As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "Select SerialNumber,ProductCode,Stage from TblConcessionSerialNumberBlock where SerialNumber='" + SerialNo + "' and Stage='" + Stage + "' and BlockStatus='BLOCK' "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetCentumSerialNb(ByVal SerialNumber As String) As String
        Dim sqlStr As String = "SELECT  WorkOrderOpSerialNbs.SerialNumber AS ParentSerialNumber, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode,  
            WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb
FROM    WorkOrder INNER JOIN
         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
         WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
WHERE	(WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = @Sub_Assembly_Serial_Number)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.Parameters.AddWithValue("@Sub_Assembly_Serial_Number", SerialNumber)
        GetCentumSerialNb = cmd.ExecuteScalar()
    End Function
    Public Function GetSysDate() As DateTime
        Dim sqlStr As String = "Select SYSDATETIME()"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.CommandType = CommandType.Text
        GetSysDate = cmd.ExecuteScalar()
    End Function

    'Public Sub appendProcessParameters_temp(ByVal woOpSerialNbID As Long, ByVal prmName As String, ByVal prmValue As String)
    '    Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbParameters_temp (WorkOrderOpSerialNbID, ParameterName, ParameterValue) " &
    '                            "VALUES (" & woOpSerialNbID & ", '" & prmName & "', '" & prmValue & "')"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    cmd.ExecuteNonQuery()
    'End Sub
    'Public Sub appendWoOpSerialNbStageIn_Temp(ByVal woOpId As Long, ByVal slNb As String)
    '    Dim sqlStr As String = "eSig_AppendWorkOrderOpSerialNbStageIn_Temp"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.StoredProcedure
    '    cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
    '    cmd.Parameters.AddWithValue("@SerialNumber", slNb)
    '    cmd.Parameters.AddWithValue("@InOperator", currentUserName)
    '    cmd.ExecuteNonQuery()
    'End Sub
    Public Sub AppendCycleCount(tagnumber As String, partnumber As String, PartDescription As String, location As String, physicallocation As String, uOM As String, stockQuantity As Double)
        Dim sqlcountofprn As String = "select count(*) from tbl_cyclecount where partnumber=@partnumber and tagnumber=@tagnumber"
        Dim sqlStr As String = "insert into tbl_cyclecount(tagnumber,partnumber,PartDescription,location,physicallocation,unitofmeasurement,stockquantity,updatedby,updateddate) values(@tagnumber,@partnumber,@PartDescription,@location,@physicallocation,@unitofmeasurement,@stockquantity,@updatedby,@updateddate)"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        Dim sqlcommand2 As New SqlCommand(sqlcountofprn, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@tagnumber", tagnumber)
        sqlcommand2.Parameters.AddWithValue("@tagnumber", tagnumber)
        sqlcommand.Parameters.AddWithValue("@partnumber", partnumber)
        sqlcommand2.Parameters.AddWithValue("@partnumber", partnumber)
        sqlcommand.Parameters.AddWithValue("@PartDescription", PartDescription)
        sqlcommand.Parameters.AddWithValue("@location", location)
        sqlcommand.Parameters.AddWithValue("@physicallocation", physicallocation)
        sqlcommand.Parameters.AddWithValue("@stockquantity", stockQuantity)
        sqlcommand.Parameters.AddWithValue("@unitofmeasurement", uOM)
        sqlcommand.Parameters.AddWithValue("@updatedby", currentUserName)
        sqlcommand.Parameters.AddWithValue("@updateddate", Date.Now)
        sqlcommand.Connection = SigmaEmsConn
        If Not sqlcommand2.ExecuteScalar > 0 Then
            sqlcommand.ExecuteNonQuery()
        End If


    End Sub
    Public Function getProductCodeandDescforslnb(serialNumber As String) As Dictionary(Of String, String)

        Dim sqlStr As String = "Select distinct workorder.productcode,WorkOrder.ProductDescription from Workorder
        inner join WorkOrderOperations on Workorder.WorkOrderID=WorkOrderOperations.WorkOrderID
        inner join WorkOrderOpSerialNbs on WorkOrderOperations.WorkOrderOperationID=WorkOrderOpSerialNbs.WorkOrderOperationID
        where   WorkOrderOpSerialNbs.SerialNumber=@SerialNumber"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
        sqlcommand.Connection = SigmaEmsConn
        Dim reader As SqlDataReader = sqlcommand.ExecuteReader
        Dim temp As New Dictionary(Of String, String)
        While reader.Read()
            temp.Add(reader("productcode"), reader("ProductDescription"))
        End While
        getProductCodeandDescforslnb = temp
    End Function
    Public Function getOnlineAvailedTime(startTime As DateTime, endTime As DateTime) As Double
        Dim sqlStr = "select isnull(sum(AvailedTimeInMin),0) from (
SELECT        A.Operator, A.ProductCode,A.OperationSequenceNumber, A.Stage, A.ProducedQty, TblOperatorEfficiencyMasterList.CTinMin, A.ProducedQty * TblOperatorEfficiencyMasterList.CTinMin AS AvailedTimeInMin
FROM            (SELECT DISTINCT WorkOrderOpSerialNbs_Temp.Operator,WorkOrder.ProductCode, WorkOrderOperations.OperationSequenceNumber, WorkOrderOperations.Stage, COUNT(WorkOrderOpSerialNbs_Temp.SerialNumber) AS ProducedQty
                          FROM            WorkOrder INNER JOIN
                                                    WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                                    WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID
                          WHERE      
						  (WorkOrderOpSerialNbs_Temp.OutDateTime between @startTime and @endTime ) and WorkOrderOpSerialNbs_Temp.Operator like '%'+@currentUserName+'%'
                          GROUP BY WorkOrderOperations.OperationSequenceNumber,WorkOrder.ProductCode, WorkOrderOpSerialNbs_Temp.Operator, WorkOrderOperations.Stage) AS A INNER JOIN
                         TblOperatorEfficiencyMasterList ON A.Stage = TblOperatorEfficiencyMasterList.OperationName AND a.ProductCode=TblOperatorEfficiencyMasterList.ProductCode) a"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@startTime", startTime)
        sqlcommand.Parameters.AddWithValue("@endTime", endTime)
        sqlcommand.Parameters.AddWithValue("@currentUserName", currentUserName.Replace("ET", "").Replace("E", ""))

        Dim availedTimeInMin = sqlcommand.ExecuteScalar
        Return availedTimeInMin
    End Function
    Public Function getWorkedProjectOfOperator(startTime As DateTime, endTime As DateTime) As String
        Dim sqlStr = "select isnull(max(ProductCode),'') from (
SELECT        A.Operator, A.ProductCode,A.OperationSequenceNumber, A.Stage, A.ProducedQty, TblOperatorEfficiencyMasterList.CTinMin, A.ProducedQty * TblOperatorEfficiencyMasterList.CTinMin AS AvailedTimeInMin
FROM            (SELECT DISTINCT WorkOrderOpSerialNbs_Temp.Operator,WorkOrder.ProductCode, WorkOrderOperations.OperationSequenceNumber, WorkOrderOperations.Stage, COUNT(WorkOrderOpSerialNbs_Temp.SerialNumber) AS ProducedQty
                          FROM            WorkOrder INNER JOIN
                                                    WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                                    WorkOrderOpSerialNbs_Temp ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs_Temp.WorkOrderOperationID
                          WHERE      
						  (WorkOrderOpSerialNbs_Temp.OutDateTime between @startTime and @endTime ) and WorkOrderOpSerialNbs_Temp.Operator=@currentUserName
                          GROUP BY WorkOrderOperations.OperationSequenceNumber,WorkOrder.ProductCode, WorkOrderOpSerialNbs_Temp.Operator, WorkOrderOperations.Stage) AS A INNER JOIN
                         TblOperatorEfficiencyMasterList ON A.Stage = TblOperatorEfficiencyMasterList.OperationName AND a.ProductCode=TblOperatorEfficiencyMasterList.ProductCode) a"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@startTime", startTime)
        sqlcommand.Parameters.AddWithValue("@endTime", endTime)
        sqlcommand.Parameters.AddWithValue("@currentUserName", currentUserName)

        Dim productcode = sqlcommand.ExecuteScalar
        Return productcode
    End Function
    Public Function getOfflineAvailedTime(entrydate As DateTime, shift As String) As Double
        Dim sqlStr = "SELECT isnull(sum([AvailedTimeInMin]),0)
     
  FROM [SigmaEms].[dbo].[TblOperatorEfficiencyOfflineEntries] where convert(date,entrydate)=convert(date,@entrydate)  and empid=@currentUserName and shift=@shift"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@entrydate", entrydate)
        sqlcommand.Parameters.AddWithValue("@currentUserName", currentUserName.Replace("ET", "").Replace("E", ""))
        sqlcommand.Parameters.AddWithValue("@shift", shift)
        Dim availedTimeInMin = sqlcommand.ExecuteScalar
        Return availedTimeInMin
    End Function
    Public Function getLeadForOfflineEntries(entrydate As DateTime, shift As String) As String
        Dim sqlStr = "SELECT top(1) Lead
  FROM [SigmaEms].[dbo].[TblOperatorEfficiencyOfflineEntries] where convert(date,entrydate)=convert(date,@entrydate)  
  and empid=@currentUserName and shift=@shift 
  and AvailedTimeInMin=(select max(AvailedTimeInMin)   
  FROM [SigmaEms].[dbo].[TblOperatorEfficiencyOfflineEntries] where convert(date,entrydate)=convert(date,@entrydate)  and empid=replace(replace(@currentUserName,'ET',''),'E','') and shift=@shift)"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@entrydate", entrydate)
        sqlcommand.Parameters.AddWithValue("@currentUserName", currentUserName)
        sqlcommand.Parameters.AddWithValue("@shift", shift)
        Dim lead = sqlcommand.ExecuteScalar
        Return lead
    End Function
    Public Function getCTForOfflineStage(productcode As String, stage As String) As Double
        Dim cTInMin As Double = 0
        Dim sqlStr = "SELECT [CTinMin]
  FROM [SigmaEms].[dbo].[TblOperatorEfficiencyMasterList] where ProductCode=@ProductCode and [OperationName]=@OperationName"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@ProductCode", productcode)
        sqlcommand.Parameters.AddWithValue("@OperationName", stage)
        cTInMin = sqlcommand.ExecuteScalar
        Return cTInMin
    End Function
    Public Sub appendOpperatorEfficiencyOfflineEntries(project As String, productcode As String, offlinestagename As String, ctinmin As Double, quantity As Integer, availedtimeinmin As Double, shift As String, lead As String, entryDate As DateTime)
        Dim sqlStr = "INSERT INTO [SigmaEms].[dbo].[TblOperatorEfficiencyOfflineEntries]
       ([EMPID]
       ,[ProjectCode]
       ,[ProductCode]
       ,[OfflineStageName]
       ,[CTInMin]
       ,[Quantity]
       ,[AvailedTimeInMin]
       ,[Shift]
       ,[Lead]
       ,[EntryDate])
      
VALUES
       (@EMPID,
        @ProjectCode,
        @ProductCode,
        @OfflineStageName,
        @CTInMin,
        @Quantity,
        @AvailedTimeInMin,
        @Shift,
        @Lead,@entryDate)"

        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@EMPID", currentUserName.Replace("ET", "").Replace("E", ""))
        sqlcommand.Parameters.AddWithValue("@ProductCode", productcode)
        sqlcommand.Parameters.AddWithValue("@ProjectCode", project)
        sqlcommand.Parameters.AddWithValue("@OfflineStageName", offlinestagename)
        sqlcommand.Parameters.AddWithValue("@CTInMin", ctinmin)
        sqlcommand.Parameters.AddWithValue("@Quantity", quantity)
        sqlcommand.Parameters.AddWithValue("@AvailedTimeInMin", availedtimeinmin)
        sqlcommand.Parameters.AddWithValue("@Shift", shift)
        sqlcommand.Parameters.AddWithValue("@Lead", lead)
        sqlcommand.Parameters.AddWithValue("@entryDate", entryDate)
        sqlcommand.ExecuteNonQuery()
    End Sub

    Public Sub updateEfficiencyFortheday(lead As String, workinginshift As String, onlineeff As Double, offlineeff As Double, efficiency As Double, shiftStartTime As DateTime)
        Dim sqlcheck = "select count(*) from [SigmaEms].[dbo].[TblOperatorEfficiency] where EmpID=@EMPID and convert(date,updatedon)=convert(date,@shiftStartTime)"
        Dim sqlcheckcommand As New SqlCommand(sqlcheck, SigmaEmsConn)
        sqlcheckcommand.Parameters.AddWithValue("@EmpID", currentUserName.Replace("ET", "").Replace("E", ""))
        sqlcheckcommand.Parameters.AddWithValue("@shiftStartTime", shiftStartTime)
        Dim count As Integer = 0
        count = sqlcheckcommand.ExecuteScalar
        If count > 0 Then
            Dim sqlStr = "UPDATE [SigmaEms].[dbo].[TblOperatorEfficiency]
SET Efficiency = @Efficiency,
    WorkingInShift = @WorkingInShift,
    UpdatedOn =@shiftStartTime,[OnlineEfficiency]=@onlineeff,[OfflineEfficiency]=@offlineeff
where EmpID=@EmpID and convert(date,updatedon)=convert(date,@shiftStartTime)"
            Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
            sqlcommand.Parameters.AddWithValue("@EmpID", currentUserName.Replace("ET", "").Replace("E", ""))
            sqlcommand.Parameters.AddWithValue("@Efficiency", efficiency)
            sqlcommand.Parameters.AddWithValue("@WorkingInShift", workinginshift)
            sqlcommand.Parameters.AddWithValue("@shiftStartTime", shiftStartTime)
            sqlcommand.Parameters.AddWithValue("@onlineeff", onlineeff)
            sqlcommand.Parameters.AddWithValue("@offlineeff", offlineeff)
            sqlcommand.ExecuteNonQuery()
        Else
            Dim sqlStr = "INSERT INTO [SigmaEms].[dbo].[TblOperatorEfficiency]
       ([EmpID]
       ,[Lead]
       ,[WorkingInShift]
       ,[Efficiency]
       ,[UpdatedOn]
,[OnlineEfficiency]
      ,[OfflineEfficiency])
VALUES
       (@EmpID,
        @Lead,
        @WorkingInShift,
        @Efficiency,
       @shiftStartTime,@onlineeff,@offlineeff)"
            Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
            sqlcommand.Parameters.AddWithValue("@EmpID", currentUserName.Replace("ET", "").Replace("E", ""))
            sqlcommand.Parameters.AddWithValue("@Lead", lead)
            sqlcommand.Parameters.AddWithValue("@Efficiency", efficiency)
            sqlcommand.Parameters.AddWithValue("@WorkingInShift", workinginshift)
            sqlcommand.Parameters.AddWithValue("@shiftStartTime", shiftStartTime)
            sqlcommand.Parameters.AddWithValue("@onlineeff", onlineeff)
            sqlcommand.Parameters.AddWithValue("@offlineeff", offlineeff)
            sqlcommand.ExecuteNonQuery()
        End If

    End Sub
    Public Function getOperatorEfficiencyForTheDay(shiftStartTime As DateTime) As Integer
        Dim sqlStr = "select Efficiency from [SigmaEms].[dbo].[TblOperatorEfficiency] where EmpID=@EmpID and convert(date,updatedon)=convert(date,@shiftStartTime)"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@EmpID", currentUserName.Replace("ET", "").Replace("E", ""))
        sqlcommand.Parameters.AddWithValue("@shiftStartTime", shiftStartTime)
        Dim efficiency = sqlcommand.ExecuteScalar
        Return efficiency
    End Function
    Public Function getLeadsList() As Dictionary(Of String, String)
        Dim sqlStr = "SELECT  [EmployeeID],[Incharge] FROM [SigmaEms].[dbo].[TblOperatorEfficiencyEmpMaster]"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.CommandType = CommandType.Text

        Dim tempdic As New Dictionary(Of String, String)
        Using MyReader = sqlcommand.ExecuteReader()
            While MyReader.Read()
                tempdic.Add(MyReader("EmployeeID"), MyReader("Incharge"))
            End While
        End Using


        Return tempdic
    End Function
    Public Function isPendingForReInsp(ByVal slNb As String) As Boolean
        Dim sqlStr As String = "SELECT WipStage FROM WorkOrderSerialNos WHERE (SerialNumber = '" & slNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim wipStg = Convert.ToString(cmd.ExecuteScalar)
        If wipStg.Contains("ReInspection") Or wipStg.Contains("Reinspection") Then
            isPendingForReInsp = True
        Else
            isPendingForReInsp = False
        End If
    End Function
    Sub InsertReInsp(ByVal WorkOrderOpSerialNbID As String, SerialNumber As String, ReInspRemarks As String, PassFail As String)
        'Try
        Using dbCommand As New SqlCommand("INSERT INTO WorkOrderOpSerialNbReInspection
                                               (WorkOrderOpSerialNbID, SerialNumber,ReInspRemarks,PassFail,ReInspBy,ReInspDate)
                                               VALUES (@WorkOrderOpSerialNbID,@SerialNumber,@ReInspRemarks,@PassFail,@ReInspBy,@ReInspDate)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", WorkOrderOpSerialNbID)
            dbCommand.Parameters.AddWithValue("@SerialNumber", SerialNumber)
            dbCommand.Parameters.AddWithValue("@ReInspRemarks", ReInspRemarks)
            dbCommand.Parameters.AddWithValue("@PassFail", PassFail)
            dbCommand.Parameters.AddWithValue("@ReInspBy", currentUserName)
            dbCommand.Parameters.AddWithValue("@ReInspDate", Now)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            dbCommand.ExecuteNonQuery()

        End Using
        'Catch ex As Exception
        'MsgBox(ex.Message)
        'End Try
    End Sub
    Public Sub convertWipStageFromReInspToDebug(ByVal serialNb As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(WipStage, 'ReInspection', 'Debug') " &
                                "WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub HandleReinspectionError(ByVal serialNb As String)
        Dim sqlStr As String = "update WorkOrderOpSerialNbRejections set ReInspDate=null where [WoOpSlNbRejectID] = (

SELECT   [WoOpSlNbRejectID]
FROM            WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
WHERE        (WorkOrderOpSerialNbs.SerialNumber = '" & serialNb & "') AND (WorkOrderOpSerialNbRejections.ReworkDoneDate IS NULL ) and ReInspDate is not null)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub convertWipStageFromReInspToRework(ByVal serialNb As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = REPLACE(WipStage, 'ReInspection', 'Rework') " &
                                "WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    'Public Function GetProductDetails(ByVal ProductCode As String) As String()
    '    Dim details As New List(Of String)()

    '    Dim sqlStr As String = "SELECT Approvedby, UpdatedBy FROM Products WHERE ProductCode LIKE '%' + @ProductCode + '%'"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.Parameters.AddWithValue("@ProductCode", ProductCode)
    '    cmd.CommandType = CommandType.Text

    '    If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

    '    Dim reader As SqlDataReader = cmd.ExecuteReader()
    '    If reader.Read() Then
    '        details.Add(reader.GetString(0)) ' Adding Approvedby
    '        details.Add(reader.GetString(1)) ' Adding UpdatedBy
    '    End If
    '    reader.Close()
    '    SigmaEmsConn.Close()

    '    Return details.ToArray()
    'End Function
    'Public Function GetProductDetails(ByVal ProductCode As String) As String()
    '    Dim details As New List(Of String)()

    '    Dim sqlStr As String = "SELECT Approvedby, UpdatedBy FROM Products WHERE ProductCode LIKE '%' + @ProductCode + '%'"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.Parameters.AddWithValue("@ProductCode", ProductCode)
    '    cmd.CommandType = CommandType.Text

    '    If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

    '    Dim reader As SqlDataReader = cmd.ExecuteReader()
    '    If reader.Read() Then
    '        If Not reader.IsDBNull(0) Then
    '            details.Add(reader.GetString(0)) ' Adding Approvedby
    '        Else
    '            details.Add("") ' or whatever default value you want to use for null
    '        End If
    '        If Not reader.IsDBNull(1) Then
    '            details.Add(reader.GetString(1)) ' Adding UpdatedBy
    '        Else
    '            details.Add("") ' or whatever default value you want to use for null
    '        End If
    '    End If
    '    reader.Close()
    '    SigmaEmsConn.Close()

    '    Return details.ToArray()
    'End Function
    Public Function GetProductDetails(ByVal ProductCode As String) As String()
        Dim details As New List(Of String)()

        Dim sqlStr As String = "SELECT Approvedby, UpdatedBy FROM Products WHERE ProductCode LIKE '%' + @ProductCode + '%'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProductCode", ProductCode)
        cmd.CommandType = CommandType.Text

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Dim reader As SqlDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            If Not reader.IsDBNull(0) Then
                details.Add(reader.GetValue(0).ToString()) ' Adding Approvedby
            Else
                details.Add("") ' or whatever default value you want to use for null
            End If
            If Not reader.IsDBNull(1) Then
                details.Add(reader.GetValue(1).ToString()) ' Adding UpdatedBy
            Else
                details.Add("") ' or whatever default value you want to use for null
            End If
        End If
        reader.Close()
        SigmaEmsConn.Close()

        Return details.ToArray()
    End Function


    Public Function SerialNumberFormatForProduct(ByVal ProductCode As String) As String
        Dim sqlStr As String = "Select SerialNoFormat from Products where ProductCode=@ProductCode"
        Dim Format As String = ""

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductCode", ProductCode)
            cmd.CommandType = CommandType.Text

            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                Format = Convert.ToString(result)
            End If
        End Using

        Return Format
    End Function
    Public Function Maxserial() As String
        Dim sqlStr As String = "SELECT top 1 CentumSerial FROM TOFTracker WHERE SerialNo LIKE '%KO%' and CentumSerial is not null
order by TOFID desc"
        Dim Format As String = ""

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text

            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                Format = Convert.ToString(result)
            End If
        End Using

        Return Format
    End Function
    Public Function CheckDuplicateSerialTOF(ByVal Serial As String) As Integer
        Dim sqlStr As String = "SELECT COUNT(CentumSerial) Duplicates FROM TOFTracker WHERE CentumSerial  LIKE '%' + @ProductCode + '%'"
        Dim count = 0

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductCode", Serial)
            cmd.CommandType = CommandType.Text

            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                count = result
            End If
        End Using

        Return count
    End Function
    Public Function CountofproductTof(ByVal ProductCode As String) As Integer
        Dim sqlStr As String = "Select  count(ABB_IdentNo) as countproductcode from TOFTracker where ABB_IdentNo=@ProductCode"
        Dim count = 0

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductCode", ProductCode)
            cmd.CommandType = CommandType.Text

            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                count = result
            End If
        End Using

        Return count
    End Function
    Public Sub UpdateApporvaLforProduct(ByVal ProductCode As String)
        Dim sqlStr As String = " Update  products Set ApprovedBy='' where ProductCode='" & ProductCode & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub Updatereinsp(WorkOrderOpSerialNbID As Integer, ByVal ReInspRemarks As String, ByVal ReInspStatus As String)

        Using dbCommand As New SqlCommand("UPDATE WorkOrderOpSerialNbRejections
                                               SET ReInspBy = @ReInspBy, ReInspDate = @ReInspDate,ReInspRemarks=@ReInspRemarks,ReInspStatus=@ReInspStatus
                                               WHERE  (WorkOrderOpSerialNbID = @WorkOrderOpSerialNbID)  and ReworkDoneDate is null and DebugDate is null", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@ReInspBy", currentUserName)
            dbCommand.Parameters.AddWithValue("@ReInspDate", Now)
            dbCommand.Parameters.AddWithValue("@WorkOrderOpSerialNbID", WorkOrderOpSerialNbID)
            dbCommand.Parameters.AddWithValue("@ReInspRemarks", ReInspRemarks)
            dbCommand.Parameters.AddWithValue("@ReInspStatus", ReInspStatus)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            dbCommand.ExecuteNonQuery()

        End Using


    End Sub
    Public Function GetProductclosedDate(ByVal SerialNo As String) As Date
        Dim sqlStr As String = "Select Max(outdatetime) as ProductionClosedDate from WorkOrderOpSerialNbs where SerialNumber=@SerialNumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@SerialNumber", SerialNo)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        GetProductclosedDate = cmd.ExecuteScalar
    End Function
    Public Function getSlnosforBoxId(boxid As String) As List(Of String)
        Dim SlnosforBoxId As New List(Of String)
        Try
            Using dbCommand As New SqlCommand("SELECT [SerialNumber]

  FROM [SigmaEms].[dbo].[Tbl_PackingBoxContents] where BoxID=@boxid", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("boxid", boxid)


                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using dataReader = dbCommand.ExecuteReader()
                    If dataReader.HasRows Then
                        While dataReader.Read
                            SlnosforBoxId.Add(dataReader(0))
                        End While
                    End If
                End Using

                Return SlnosforBoxId
            End Using

        Catch ex As Exception
            WriteException(ex.Message)
            Return SlnosforBoxId
        End Try
    End Function


    Public Sub disApproveProduct(ByVal productid As Integer)
        Dim sqlStr As String = " Update  products Set ApprovedBy='' ,SecondLevelApprovedBy='' where Productid=@productid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@productid", productid)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function isfaiapproved(productid As Integer) As Boolean
        Dim sqlStr = "SELECT isnull(len(FAIDCMApprovedBy),'') FROM [SigmaEms].[dbo].[products]  where productid=@productid"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@productid", productid)

        Dim count = sqlcommand.ExecuteScalar
        If count > 0 Then
            isfaiapproved = True
        Else
            isfaiapproved = False
        End If

    End Function
    Public Function IsProductApproved(productid As Integer) As Boolean
        Dim sqlStr = "SELECT isnull(len(ApprovedBy),0) FROM [SigmaEms].[dbo].[products]  where productid=@productid"
        Dim sqlcommand As New SqlCommand(sqlStr, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@productid", productid)

        Dim count = sqlcommand.ExecuteScalar
        If count IsNot Nothing AndAlso Not IsDBNull(count) AndAlso count > 0 Then
            IsProductApproved = True
        Else
            IsProductApproved = False
        End If

    End Function
    Public Function FAI() As Dictionary(Of Integer, Integer)
        Dim fais As New Dictionary(Of Integer, Integer)
        Using dbCommand As New SqlCommand(" 
        select a.productid,sum(c) c from(
        (select productid,count(workorderid) c  from sigmaems.dbo.WorkOrder  group by productid ) 
        UNION ALL
        (select productid,count(workorderid) c from ctmdb.sigmaems_archive.dbo.WorkOrder group by productid )
        ) a group by a.productid", SigmaEmsConn)



            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using dataReader = dbCommand.ExecuteReader()
                If dataReader.HasRows Then
                    While dataReader.Read
                        fais.Add(dataReader(0), dataReader(1))
                    End While
                End If
            End Using

            Return fais
        End Using
    End Function
    Public Function FAI(line As String) As Dictionary(Of Integer, Integer)
        Dim fais As New Dictionary(Of Integer, Integer)
        Using dbCommand As New SqlCommand(" 
                  select a.productid,sum(c) c from(
                (select productid,count(workorderid) c  from sigmaems.dbo.WorkOrder where line=@line  group by productid ) 
                ) a  group by a.productid", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@line", line)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using dataReader = dbCommand.ExecuteReader()
                If dataReader.HasRows Then
                    While dataReader.Read
                        fais.Add(dataReader(0), dataReader(1))
                    End While
                End If
            End Using

            Return fais
        End Using
    End Function

    Public Function FAITwoYears() As List(Of Integer)
        Dim fais As New List(Of Integer)
        Using dbCommand As New SqlCommand(" 
select a.productid from(
(select productid,workorderdate from ctmdb.sigmaems_archive.dbo.WorkOrder  )
union all 
(select productid,workorderdate from sigmaems.dbo.WorkOrder  )
) a  group by a.productid having DATEDIFF(DAY,max(workorderdate),current_timestamp)>=730", SigmaEmsConn)



            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using dataReader = dbCommand.ExecuteReader()
                If dataReader.HasRows Then
                    While dataReader.Read
                        fais.Add(dataReader(0))
                    End While
                End If
            End Using

            Return fais
        End Using
    End Function
    Public Function previousStagesForElephantChart(stage As String, serialnumber As String) As DataTable
        Dim dt As New DataTable
        Dim query As String
        If (stage.ToLower.Contains("inspection") Or stage.ToLower.Contains("dock") Or stage.ToLower.Contains("pri")) And (Not (stage.ToLower.Contains("ray"))) Then
            query = "declare @check as bit=0
SELECT       a.OperationSequenceNumber, a.Stage, WorkOrderOpSerialNbs.Operator, 
                         WorkOrderOpSerialNbs.OutDateTime,@check as 'Select'
FROM            WorkOrderOpSerialNbs RIGHT OUTER JOIN
                             (SELECT        WorkOrderOperationID, WorkOrderID, @serialnumber AS SlNb, OperationSequenceNumber, OperationName, Stage
                               FROM            WorkOrderOperations
                               WHERE        (Stage IS NOT NULL) AND (WorkOrderID =
                                                             (SELECT        WorkOrderID
                                                               FROM            WorkOrderSerialNos
                                                               WHERE        (SerialNumber = @serialnumber)))) AS a ON WorkOrderOpSerialNbs.WorkOrderOperationID = a.WorkOrderOperationID AND WorkOrderOpSerialNbs.SerialNumber = a.SlNb
															   where Operator is not null 
ORDER BY a.OperationSequenceNumber desc"

        Else
            Return dt
        End If
        Dim sqlcommand As New SqlCommand(query, SigmaEmsConn)
        sqlcommand.Parameters.AddWithValue("@serialnumber", serialnumber)
        Dim sda As SqlDataAdapter = New SqlDataAdapter(sqlcommand)
        sda.Fill(dt)
        Return dt

    End Function

    Public Sub markElephantChart(operatorid As String, operatorname As String, operationname As String, defectcategory As String, technology As String, markdate As Date, project As String, serialnumber As String)
        Dim checkq As String = "select isnull(max(ElephantMarkID),0) from [SigmaEms].[dbo].[Tbl_ElephantChart] where operator=@operator and markdate=@markdate and operationname=@operationname and project=@project"
        Dim cmd As New SqlCommand(checkq, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@operator", operatorid)
        cmd.Parameters.AddWithValue("@markdate", markdate.Date)
        cmd.Parameters.AddWithValue("@operationname", operationname)
        cmd.Parameters.AddWithValue("@project", project)
        Dim count = cmd.ExecuteScalar()
        If count >= 1 Then
            checkq = "update [SigmaEms].[dbo].[Tbl_ElephantChart] set markcount=markcount+1 where operator=@operator and markdate=@markdate and operationname=@operationname and project=@project"
            cmd = New SqlCommand(checkq, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@operator", operatorid)
            cmd.Parameters.AddWithValue("@markdate", markdate.Date)
            cmd.Parameters.AddWithValue("@operationname", operationname)
            cmd.Parameters.AddWithValue("@project", project)
            cmd.ExecuteNonQuery()
        Else
            checkq = "insert into [SigmaEms].[dbo].[Tbl_ElephantChart]([Operator]
      ,[OperatorName]
    ,[Project]
      ,[OperationName]
    ,[DefectCategory]
,[Technology]
      ,[MarkDate]
      ,[MarkCount]) values (@operator,@operatorname,@project,@operationname,@defectcategory,@technology,@markdate,1)"
            cmd = New SqlCommand(checkq, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@operator", operatorid)
            cmd.Parameters.AddWithValue("@markdate", markdate.Date)
            cmd.Parameters.AddWithValue("@operationname", operationname)
            cmd.Parameters.AddWithValue("@operatorname", operatorname)
            cmd.Parameters.AddWithValue("@defectcategory", defectcategory)
            cmd.Parameters.AddWithValue("@technology", technology)
            cmd.Parameters.AddWithValue("@project", project)
            cmd.ExecuteNonQuery()
        End If

        insertElephantMarkedslnbs(serialnumber, count)
    End Sub
    Public Sub markElephantChart(operatorid As String, operatorname As String, operationname As String, defectcategory As String, markdate As Date, project As String, serialnumber As String)
        Dim checkq As String = "select isnull(max(ElephantMarkID),0) from [SigmaEms].[dbo].[Tbl_ElephantChart] where operator=@operator and markdate=@markdate and operationname=@operationname and project=@project"
        Dim cmd As New SqlCommand(checkq, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@operator", operatorid)
        cmd.Parameters.AddWithValue("@markdate", markdate.Date)
        cmd.Parameters.AddWithValue("@operationname", operationname)
        cmd.Parameters.AddWithValue("@project", project)
        Dim count = cmd.ExecuteScalar()
        If count >= 1 Then
            checkq = "update [SigmaEms].[dbo].[Tbl_ElephantChart] set markcount=markcount+1 where operator=@operator and markdate=@markdate and operationname=@operationname and project=@project"
            cmd = New SqlCommand(checkq, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@operator", operatorid)
            cmd.Parameters.AddWithValue("@markdate", markdate.Date)
            cmd.Parameters.AddWithValue("@operationname", operationname)
            cmd.Parameters.AddWithValue("@project", project)
            cmd.ExecuteNonQuery()
        Else
            checkq = "insert into [SigmaEms].[dbo].[Tbl_ElephantChart]([Operator]
      ,[OperatorName]
    ,[Project]
      ,[OperationName]
    ,[DefectCategory]
      ,[MarkDate]
      ,[MarkCount]) values (@operator,@operatorname,@project,@operationname,@defectcategory,@markdate,1)"
            cmd = New SqlCommand(checkq, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@operator", operatorid)
            cmd.Parameters.AddWithValue("@markdate", markdate.Date)
            cmd.Parameters.AddWithValue("@operationname", operationname)
            cmd.Parameters.AddWithValue("@operatorname", operatorname)
            cmd.Parameters.AddWithValue("@defectcategory", defectcategory)
            cmd.Parameters.AddWithValue("@project", project)
            cmd.ExecuteNonQuery()
        End If
        insertElephantMarkedslnbs(serialnumber, count)
    End Sub
    Public Function getElephantMarkers(month As Integer, project As String, stage As String, empid As String) As Dictionary(Of Integer, Integer)
        Dim query As New StringBuilder("select DATEPART(day, [MarkDate]) as 'day', sum([MarkCount]) as 'noofdefects' from [SigmaEms].[dbo].[Tbl_ElephantChart] where operator = @operator and DATEPART(MONTH, [MarkDate]) = @month and DATEPART(YEAR, [MarkDate]) = datepart(year, CURRENT_TIMESTAMP)")

        Dim cmd As New SqlCommand
        If project <> "ALL" Then
            query.Append(" and project = @project")
            cmd.Parameters.AddWithValue("@project", project)
        End If

        If stage <> "ALL" Then
            query.Append(" and operationname = @operationname")
            cmd.Parameters.AddWithValue("@operationname", stage)
        End If

        query.Append(" group by DATEPART(day, [MarkDate])")

        cmd.CommandText = query.ToString()

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.Connection = SigmaEmsConn

        cmd.Parameters.AddWithValue("@operator", empid)
        cmd.Parameters.AddWithValue("@month", month)

        Dim monthdefectdic As New Dictionary(Of Integer, Integer)

        Using datareader = cmd.ExecuteReader()
            While datareader.Read
                monthdefectdic.Add(datareader.GetInt32(0), datareader.GetInt32(1))
            End While
        End Using

        Return monthdefectdic
    End Function


    Public Function getElephantAttendenceMarkers(empid As String, month As Integer) As Dictionary(Of Integer, Integer)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT DATEPART(day,UpdatedOn) as 'day', 1 as 'Present'
  FROM [SigmaEms].[dbo].[TblOperatorEfficiency]  
  where EmpID=replace(replace(@operator,'ET',''),'E','') 
  and DATEPART(MONTH,UpdatedOn)=@month  
  and DATEPART(YEAR,UpdatedOn)=datepart(year,CURRENT_TIMESTAMP)"
        cmd.Parameters.AddWithValue("@operator", empid)
        cmd.Parameters.AddWithValue("@month", month)
        cmd.Connection = SigmaEmsConn
        Dim monthpresentdic As New Dictionary(Of Integer, Integer)
        Using datareader = cmd.ExecuteReader()
            While datareader.Read
                monthpresentdic.Add(datareader(0), datareader(1))
            End While
        End Using
        Return monthpresentdic
    End Function

    Public Sub insertElephantMarkedslnbs(slnb As String, count As Integer)
        Dim cmd As New SqlCommand
        Dim str = "insert into [SigmaEms].[dbo].[Tbl_ElephantMarkedSlnbs]([SerialNumber]
      ,[MarkedBy],MarkedOn,ElephantMarkID
    ) values (@SerialNumber,@MarkedBy,getdate(),@ElephantMarkID)"
        cmd = New SqlCommand(str, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@SerialNumber", slnb)
        cmd.Parameters.AddWithValue("@MarkedBy", currentUserName)
        cmd.Parameters.AddWithValue("@ElephantMarkID", count)

        cmd.ExecuteNonQuery()
    End Sub
    Public Function GetUserNameasstring(ByVal UserLoginName As String) As String
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT   UserName
                                FROM     LoginNames
                               WHERE    LTRIM(RTRIM(UserLoginName)) = '" + UserLoginName.ToString() + "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Return cmd.ExecuteScalar
    End Function

    Public Sub AppendCompMasterFromProductBom()
        Dim sqlStr As String = "eSig_AppendCompMasterFromProductBom"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub UpdateComponentMasterMixMaxValues()
        Dim sqlStr As String = "esig_UpdateComponentMasterMixMaxValues"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetCookBookData(ByVal slnb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT
		DefectCode     
      ,[ComponentPartNumber]
      ,[ComponentLocation]
	  ,[RepairAction]
	  ,COUNT(*) as Occurrence
  FROM [SigmaEms].[dbo].[WorkOrderOpSerialNbRejections]
  where 
  (DebugAction<>'NDF' or RepairAction<>'NDF') and
  [WorkOrderOpSerialNbID] in (select 
									WorkOrderOpSerialNbID
										from WorkOrderOpSerialNbs inner join workorderoperations 
										ON WorkOrderOpSerialNbs.WorkOrderOperationID=WorkOrderOperations.WorkOrderOperationID
										inner join WorkOrder on WorkOrder.WorkOrderID=WorkOrderOperations.WorkOrderID 
										where concat(WorkOrder.ProductCode,OperationSequenceNumber) IN (select 
											max(concat(WorkOrder.ProductCode,OperationSequenceNumber))
										from WorkOrderOpSerialNbs inner join workorderoperations 
										ON WorkOrderOpSerialNbs.WorkOrderOperationID=WorkOrderOperations.WorkOrderOperationID
										inner join WorkOrder on WorkOrder.WorkOrderID=WorkOrderOperations.WorkOrderID where SerialNumber=@serialnumber )
										)
										GROUP BY       
        DefectCode,  
		[RepairAction]
      ,[ComponentPartNumber]
      ,[ComponentLocation]
	  ORDER BY COUNT(*) DESC"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@serialnumber", slnb)
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetCookBookDataHistory(ByVal slnb As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT 
		DefectCode     
      ,[ComponentPartNumber]
      ,[ComponentLocation]
	  ,[RepairAction]
	  ,COUNT(*) as Occurrence
  FROM [SigmaEms].[dbo].[WorkOrderOpSerialNbRejections]
  where 
  (DebugAction<>'NDF' or RepairAction<>'NDF') and
  [WorkOrderOpSerialNbID] in (select 
									WorkOrderOpSerialNbID
										from WorkOrderOpSerialNbs inner join workorderoperations 
										ON WorkOrderOpSerialNbs.WorkOrderOperationID=WorkOrderOperations.WorkOrderOperationID
										inner join WorkOrder on WorkOrder.WorkOrderID=WorkOrderOperations.WorkOrderID 
										 where SerialNumber=@serialnumber )
										GROUP BY       
        DefectCode,  
		[RepairAction]
      ,[ComponentPartNumber]
      ,[ComponentLocation]
	  ORDER BY COUNT(*) DESC"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@serialnumber", slnb)
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function Xraycompleteforstan(workordernumber As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT        count(SerialNumber)
FROM            WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID 
						 where (WorkOrder.WorkOrderNumber = @workordernumber) and stage = 'X-RAY PTH' and CONVERT(date,OutDateTime,102)= CONVERT(date,getdate(),102)"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
        Xraycompleteforstan = Cmd.ExecuteScalar()

    End Function

    Public Sub AppendOperationCT(operationID As Long, manct As Double, machinename As String, machinect As Double, changeovertime As Double, xups As Integer, noofpallets As Integer, noofworkstations As Integer, efficiencyfactor As Double)
        Try
            Dim Cmd As New SqlCommand()
            Cmd.CommandText = "INSERT INTO [SigmaEms].[dbo].[OperationCycleTime] ([OperationID], [ManCT], [MachineName], [MachineCT], [ChangeOverT], [XUp], [NoOfPallets], [NoOfWorkStations], [EfficiencyFactor]) " &
                          "VALUES (@OperationID, @ManCT, @MachineName, @MachineCT, @ChangeOverT, @XUp, @NoOfPallets, @NoOfWorkStations, @EfficiencyFactor)"
            Cmd.CommandType = CommandType.Text
            Cmd.Connection = SigmaEmsConn
            Cmd.Parameters.AddWithValue("@OperationID", operationID)
            Cmd.Parameters.AddWithValue("@ManCT", manct)
            Cmd.Parameters.AddWithValue("@MachineName", machinename)
            Cmd.Parameters.AddWithValue("@MachineCT", machinect)
            Cmd.Parameters.AddWithValue("@ChangeOverT", changeovertime)
            Cmd.Parameters.AddWithValue("@XUp", xups)
            Cmd.Parameters.AddWithValue("@NoOfPallets", noofpallets)
            Cmd.Parameters.AddWithValue("@NoOfWorkStations", noofworkstations)
            Cmd.Parameters.AddWithValue("@EfficiencyFactor", efficiencyfactor)
            Cmd.ExecuteNonQuery()
            MessageBox.Show("Record inserted successfully.")
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub

    Public Function CTavailablecount() As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "select count(*) as count from(
            SELECT distinct [OperationID]
            FROM [SigmaEms].[dbo].[OperationCycleTime])a"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text

        CTavailablecount = Cmd.ExecuteScalar()

    End Function
    Public Function Operationscount() As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "select count(*) as count from(
            SELECT distinct [OperationID]
            FROM [SigmaEms].[dbo].[Operation])a"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text

        Operationscount = Cmd.ExecuteScalar()

    End Function

    Public Sub moveFGtoPlanSheet(productid As Integer, productcode As String)
        Dim cmd As New SqlCommand
        cmd.CommandText = "Insert Into Tbl_CTMasterPlan(ProductID,ProductCode) values (@productid,@productcode)"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        cmd.Parameters.AddWithValue("@productcode", productcode)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getProductFamilyForAnFG(productid As Integer) As List(Of Integer)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT DISTINCT  products2.ProductID
FROM            Products LEFT OUTER JOIN
                         Operation ON Products.ProductID = Operation.ProductID LEFT OUTER JOIN
                         OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID LEFT OUTER JOIN
                         Products AS products2 ON ISNULL(OperationSubAssemblies.SubAssemblyProductCode, Products.ProductCode) = products2.ProductCode
WHERE        (Products.ProductCode IN
                             (SELECT DISTINCT ProductCode
                               FROM            Products AS Products_1)) AND (products2.ProductID IS NOT NULL) and Products.ProductID=@productid"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        Dim plist As New List(Of Integer)
        Using reader = cmd.ExecuteReader
            While reader.Read
                plist.Add(reader(0))
            End While
        End Using
        Return plist
    End Function

    Public Sub resetOperationCycleTimePlan()
        Dim cmd As New SqlCommand()
        Dim queryBuilder As New StringBuilder("UPDATE [SigmaEms].[dbo].[OperationCycleTime] SET PlanQTY=NULL, ")

        For i = 2 To 12
            queryBuilder.Append("PlanQTY" & i & "=NULL")
            If i < 12 Then
                queryBuilder.Append(", ")
            End If
        Next

        cmd.CommandText = queryBuilder.ToString()
        cmd.Connection = SigmaEmsConn
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub resetOperationCycleTimePlanTacttime()
        Dim cmd As New SqlCommand()
        Dim queryBuilder As New StringBuilder("UPDATE [SigmaEms].[dbo].[OperationCycleTime] SET tacttime=NULL, ")

        For i = 2 To 12
            queryBuilder.Append("tacttime" & i & "=NULL")
            If i < 12 Then
                queryBuilder.Append(", ")
            End If
        Next

        cmd.CommandText = queryBuilder.ToString()
        cmd.Connection = SigmaEmsConn
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub disabletrigger(triggername As String, tablename As String)
        ' Disable the specified trigger
        Dim cmd As New SqlCommand("DISABLE TRIGGER " & triggername & " ON " & tablename & "", SigmaEmsConn)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub enabletrigger(triggername As String, tablename As String)
        ' Enable the specified trigger
        Dim cmd As New SqlCommand("ENABLE TRIGGER " & triggername & " ON " & tablename & "", SigmaEmsConn)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub redocalculationsforCT()
        Dim cmd As New SqlCommand("update OperationCycleTime set changeovert=changeovert", SigmaEmsConn)
        cmd.CommandTimeout = 500
        cmd.ExecuteNonQuery()
        cmd = New SqlCommand("eSig_UpdateHC_UPHInCTMaster", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        Try
            cmd.ExecuteNonQuery()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub applyOperationCycleTimePlan(operationid As Integer, plist As List(Of Integer))
        Dim cmd As New SqlCommand()
        Dim planqty = plist(0)
        Dim temp As String
        If planqty = 0 Then
            temp = "NULL"
        Else
            temp = planqty
        End If

        Dim queryBuilder As New StringBuilder("UPDATE [SigmaEms].[dbo].[OperationCycleTime] SET PlanQTY=" & temp & ",")
        For i = 2 To 12
            Dim value = "Null"
            If plist(i - 1) > 0 Then
                value = plist(i - 1)
            End If
            queryBuilder.Append("PlanQTY" & i & "=" & value)
            If i < 12 Then
                queryBuilder.Append(", ")
            End If
        Next
        queryBuilder.Append(" where operationid=@operationid")
        cmd.CommandText = queryBuilder.ToString()
        cmd.Parameters.AddWithValue("@operationid", operationid)
        cmd.Connection = SigmaEmsConn
        cmd.CommandTimeout = 500
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getoperationIdsForAProduct(productid As Integer) As List(Of Integer)
        Dim cmd As New SqlCommand
        cmd.CommandText = "select operationid from operation where productid=@productid"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        Dim oplist As New List(Of Integer)
        Using reader = cmd.ExecuteReader
            While reader.Read
                oplist.Add(reader(0))
            End While
        End Using
        Return oplist
    End Function

    Public Sub appendWorkOrderLabelVariables(workorderid As Integer, productid As Integer)
        Dim cmd As New SqlCommand
        cmd.CommandText = "  insert into workorderlabelvariables(workorderid,variablename,[value])
                            (select @workorderid,variablename,[value] from Tbl_StageLabelVariables where productid=@productid)"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        cmd.Parameters.AddWithValue("@workorderid", workorderid)
        cmd.ExecuteNonQuery()

    End Sub
    Public Sub appendstageLabelVariables(productid As Integer, var As String, val As String)
        Dim cmd As New SqlCommand
        cmd.CommandText = "  insert into Tbl_StageLabelVariables(productid,variablename,[value]) values (@productid,@var,@val)"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        cmd.Parameters.AddWithValue("@var", var)
        cmd.Parameters.AddWithValue("@val", val)
        cmd.ExecuteNonQuery()

    End Sub
    Public Function GetXrayMaster() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT *
  FROM [SigmaEms].[dbo].[Tbl_XRayMaster]"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' SMT Start Date = the earliest date any serial cleared a work order's first StageGroup='02-SMT'
    ' operation, read from the dedicated WorkOrderSmtStartDate table (stamped by
    ' eSig_AppendWorkOrderOpSerialNb the moment it happens - see
    ' sql/WorkOrderSmtStartDate_Table.sql and sql/eSig_AppendWorkOrderOpSerialNb_SmtStartDate.sql).
    ' Deliberately NOT computed from WorkOrderOpSerialNbs (the plant-wide stage-out history log,
    ' 80M+ rows, indexed only by SerialNumber) - joining that live, unfiltered, across every work
    ' order was found consuming 90M+ logical reads on the shared production server. Also
    ' deliberately NOT a column on WorkOrder itself - that's a widely-referenced core table, so this
    ' gets its own small table instead (mirrors the existing InitoLaserEtchWoSelection pattern).
    ' No backfill: only work orders whose first SMT stage-out happens after this went live have a row.
    '
    ' WorkOrder.WorkOrderNumber always carries a "-NN" split-batch suffix (e.g. "E26004482-01") that
    ' Baan's raw "Production Order" does not - one Baan PO can map to several Sigma work orders when
    ' released in multiple batches. Grouping by the stripped BaanProductionOrder and taking MIN
    ' answers "when did SMT actually start for this production order" across all of its batches, and
    ' keys the result the same way callers look up the Baan aging report's "Production Order" column.
    Public Function GetSmtStartDates() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT
    LEFT(wo.WorkOrderNumber, LEN(wo.WorkOrderNumber) - CHARINDEX('-', REVERSE(wo.WorkOrderNumber))) AS WorkOrderNumber,
    MIN(CONVERT(Date, s.SmtStartDate)) AS SmtStartDate
FROM WorkOrderSmtStartDate s
INNER JOIN WorkOrder wo ON wo.WorkOrderID = s.WorkOrderID
GROUP BY LEFT(wo.WorkOrderNumber, LEN(wo.WorkOrderNumber) - CHARINDEX('-', REVERSE(wo.WorkOrderNumber)))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' FG Moved Date = the date on which the 80th-percentile serial number (by close order) for a WO
    ' reached WipStage = 'Closed', read from WorkOrderSerialNos.ClosedDate (stamped by
    ' eSig_UpdateWipStageForASlNb the moment a serial closes - see sql/eSig_UpdateWipStageForASlNb_ClosedDate.sql
    ' and sql/WorkOrderSerialNos_ClosedDate_Backfill.sql). Deliberately NOT computed from
    ' WorkOrderOpSerialNbs (the plant-wide stage-out history log, 80M+ rows, indexed only by
    ' SerialNumber) - joining that live per grid load is what caused production timeouts.
    ' WOs where fewer than 80% of serials have closed yet simply produce no row.
    '
    ' workOrderNumbers are Baan's raw "Production Order" values (no split-batch suffix), but
    ' WorkOrder.WorkOrderNumber always carries a "-NN" suffix (e.g. "E26004482-01") - one Baan PO
    ' can map to several Sigma work orders when it was released in multiple batches. WoFilter strips
    ' that suffix so the match (and the 80%-of-serials aggregation) spans all of a PO's batches together,
    ' and the result is keyed back by the stripped BaanProductionOrder so callers can look it up the
    ' same way they look up the Baan aging report's "Production Order" column.
    Public Function GetFgMovedDates(workOrderNumbers As IEnumerable(Of String)) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim woList = workOrderNumbers.Where(Function(w) Not String.IsNullOrWhiteSpace(w)).Distinct().ToList()
        If woList.Count = 0 Then Return dt

        Dim quotedList As String = String.Join(",", woList.Select(Function(w) "'" & w.Replace("'", "''") & "'"))
        Dim sqlStr As String = ";WITH WoFilter AS (
    SELECT wo.WorkOrderID,
           LEFT(wo.WorkOrderNumber, LEN(wo.WorkOrderNumber) - CHARINDEX('-', REVERSE(wo.WorkOrderNumber))) AS BaanProductionOrder
    FROM WorkOrder wo
    WHERE LEFT(wo.WorkOrderNumber, LEN(wo.WorkOrderNumber) - CHARINDEX('-', REVERSE(wo.WorkOrderNumber))) IN (" & quotedList & ")
),
Totals AS (
    SELECT wf.BaanProductionOrder, COUNT(*) AS TotalSerials
    FROM WorkOrderSerialNos ws
    INNER JOIN WoFilter wf ON wf.WorkOrderID = ws.WorkOrderID
    GROUP BY wf.BaanProductionOrder
),
ClosedRanked AS (
    SELECT wf.BaanProductionOrder, ws.ClosedDate,
           ROW_NUMBER() OVER (PARTITION BY wf.BaanProductionOrder ORDER BY ws.ClosedDate ASC) AS rn
    FROM WorkOrderSerialNos ws
    INNER JOIN WoFilter wf ON wf.WorkOrderID = ws.WorkOrderID
    WHERE ws.WipStage = 'Closed' AND ws.ClosedDate IS NOT NULL
)
SELECT cr.BaanProductionOrder AS WorkOrderNumber, CONVERT(Date, cr.ClosedDate) AS FgMovedDate
FROM ClosedRanked cr
INNER JOIN Totals t ON t.BaanProductionOrder = cr.BaanProductionOrder
WHERE cr.rn = CEILING(t.TotalSerials * 0.8)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.CommandTimeout = 120
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    ' Customer Delivery Date, live from LN (lnproddb) - queried fresh on every Kitting Tracker load,
    ' never persisted back to WorkOrderKittingStatus. Bounded to the aging report's own production-order
    ' list (mirrors GetFgMovedDates) rather than scanning ttisfc001101/ttcibd420101/ttdsls401101 unfiltered.
    ' po.t_spcn <> '' (no sales-order pegging, e.g. stock/planning orders) simply yields no row for that WO.
    ' A production order can peg against more than one sales order line, so results are aggregated with
    ' MIN(so.t_cdf_crdt) per production order to avoid fanning a single WO into duplicate grid rows.
    Public Function GetCustomerDeliveryDatesFromLN(workOrderNumbers As IEnumerable(Of String)) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim woList = workOrderNumbers.Where(Function(w) Not String.IsNullOrWhiteSpace(w)).Distinct().ToList()
        If woList.Count = 0 Then Return dt

        Dim quotedList As String = String.Join(",", woList.Select(Function(w) "'" & w.Replace("'", "''") & "'"))
        Dim sqlStr As String = "SELECT po.t_pdno AS WorkOrderNumber, MIN(so.t_cdf_crdt) AS CustomerDeliveryDate
FROM lnproddb.dbo.ttisfc001101 AS po
INNER JOIN lnproddb.dbo.ttcibd420101 AS peg ON peg.t_spcn = po.t_spcn
INNER JOIN lnproddb.dbo.ttdsls401101 AS so ON so.t_orno = peg.t_albo AND so.t_pono = TRY_CONVERT(int, peg.t_abor)
WHERE po.t_spcn <> '' AND po.t_pdno IN (" & quotedList & ")
GROUP BY po.t_pdno"
        Using cmd As New SqlCommand(sqlStr, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()
            cmd.CommandType = CommandType.Text
            Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
            sda.Fill(dt)
        End Using
        Return dt
    End Function

    Public Function GetWorkOrderKittingStatus() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT [WorkOrderNumber]
      ,[KitStartDateERM] as [KitRequiredDateFromERM]
      ,[Line]
      ,[DateUpdatedBy]
      ,[KittingStatus]
      ,[StatusUpdatedBy]
      ,Case When KittingStatus <> 'Moved'  Then 'Check Part Shortage' Else '' End as PartShortage
      ,[CustomerDeliveryDate]
      ,[KitRevisedDate]
      ,[CTBDate]
  FROM [SigmaEms].[dbo].[WorkOrderKittingStatus]"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetWorkOrderKittingKPI() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT [WorkOrderNumber],
       [KitStartDateERM],
       [Line],
       [DateUpdatedBy],
       [KittingStatus],
       [StatusUpdatedBy]
FROM [SigmaEms].[dbo].[WorkOrderKittingStatus]
WHERE 
    KittingStatus = 'Moved' AND
    ISDATE(
        REPLACE(
            SUBSTRING(
                StatusUpdatedBy,
                CHARINDEX('(', StatusUpdatedBy) + 1,
                CHARINDEX(')', StatusUpdatedBy) - CHARINDEX('(', StatusUpdatedBy) - 1
            ),
            ')', ''
        )
    ) = 1 AND
    KitStartDateERM < CONVERT(datetime,
        REPLACE(
            SUBSTRING(
                StatusUpdatedBy,
                CHARINDEX('(', StatusUpdatedBy) + 1,
                CHARINDEX(')', StatusUpdatedBy) - CHARINDEX('(', StatusUpdatedBy) - 1
            ),
            ')', ''
        )
    )"

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function getResourcesForAnOperation(ByVal operation As String) As String
        Dim sqlStr As String = "SELECT isnull([Resources],'')
  FROM [SigmaEms].[dbo].[OperationMasterList] where OperationName=@OperationName"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@OperationName", operation)
        cmd.CommandType = CommandType.Text
        getResourcesForAnOperation = cmd.ExecuteScalar()
    End Function
    Public Function getSPQ(ByVal productid As Integer) As Integer
        Dim sqlStr As String = "select isnull([StandardPackQuantity],0)
  FROM [SigmaEms].[dbo].[Products] where productid=@productid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@productid", productid)
        cmd.CommandType = CommandType.Text
        Try
            getSPQ = cmd.ExecuteScalar()
        Catch ex As Exception
            getSPQ = 0
        End Try

    End Function

    Public Sub appendppNewKittingStatus(workordernumber As String)
        Dim sqlStr As String = "INSERT INTO [SigmaEms].[dbo].[WorkOrderKittingStatus] ([WorkOrderNumber]
      ,[KitStartDateERM]
      ,[Line]
      ,[DateUpdatedBy]
      ,[KittingStatus]
      ,[StatusUpdatedBy]) VALUES(@workordernumber,null,null,null,null,null)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("workordernumber", workordernumber)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub TransferTraceabilityData(ByVal sourceTraceability As Integer, ByVal destinationTraceability As Integer)
        Dim sqlStr As String = "eSig_TransferRunItemsData"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SourceTraceabilityNumber", sourceTraceability)
        cmd.Parameters.AddWithValue("@TargetTraceabilityNumber", destinationTraceability)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub AppendThalesSerialNumberMain(ByVal WorkOrderNumber As String, ByVal ProductCode As String, ByVal Quantity As Integer, ByVal OrderBy As String, parentwo As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "INSERT INTO [SigmaEms].[dbo].[ThalesSerialNumbersMain]([WorkOrderNumber],[ProductCode],[Quantity],[OrderBy],[ParentWorkOrderNumber],[IsGenerated]) VALUES(@WorkOrderNumber, @ProductCode, @Quantity, @OrderBy,@ParentWorkOrderNumber,0)"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@WorkOrderNumber", WorkOrderNumber)
        Cmd.Parameters.AddWithValue("@ProductCode", ProductCode)
        Cmd.Parameters.AddWithValue("@Quantity", Quantity)
        Cmd.Parameters.AddWithValue("@OrderBy", OrderBy)
        Cmd.Parameters.AddWithValue("@ParentWorkOrderNumber", parentwo)
        Cmd.ExecuteNonQuery()
    End Sub
    Public Sub MarkThalesSerialNumberGeneration(ByVal TOrderID As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE [SigmaEms].[dbo].[ThalesSerialNumbersMain] SET [IsGenerated] = 1 WHERE [TOrderID]=@TOrderID"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@TOrderID", TOrderID)
        Cmd.ExecuteNonQuery()
    End Sub

    Public Function getLastFormattedSerialNbForThalesProducts(ByVal productCode As String) As String
        Dim sqlStr As String = "select FormatedSerialNumber from [SigmaEms].[dbo].[ThalesSerialNumbers] where [TslnbID] =(
    SELECT Max([TslnbID])
    FROM [SigmaEms].[dbo].[ThalesSerialNumbers] where TOrderID in (SELECT TOrderID
    FROM [SigmaEms].[dbo].[ThalesSerialNumbersMain] where ProductCode = @productcode))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@productcode", productCode)
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForThalesProducts = slNb
    End Function
    Public Function getLastFormattedSerialNbForThalesProductsWithCommonFormat(ByVal slnbpattern As String) As String
        Dim sqlStr As String = "SELECT [FormatedSerialNumber]
  FROM [SigmaEms].[dbo].[ThalesSerialNumbers] where TslnbID =(SELECT max([TslnbID])
  FROM [SigmaEms].[dbo].[ThalesSerialNumbers] where TOrderID=(SELECT max([TOrderID])
  FROM [SigmaEms].[dbo].[ThalesSerialNumbersMain] where ProductCode in (SELECT [PartNumber]
FROM [SigmaEms].[dbo].[ThalesSerialNumberMaster] where SlNbPattern=@slnbpattern)))"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@slnbpattern", slnbpattern)
        Dim slNb As String = TryCast(cmd.ExecuteScalar, String)
        If slNb Is Nothing Then slNb = ""
        getLastFormattedSerialNbForThalesProductsWithCommonFormat = slNb
    End Function
    Public Function IsThalesSerialNumberPendingforGeneration(ByVal workordernumber As String) As Boolean
        Dim sqlStr As String = "SELECT isnull(count(*),0) FROM [SigmaEms].[dbo].[ThalesSerialNumbersMain] where [IsGenerated]=0 and [WorkOrderNumber]=@workordernumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
        Dim slNb As Integer = cmd.ExecuteScalar()
        IsThalesSerialNumberPendingforGeneration = slNb > 0
    End Function
    Public Function ThalesWorkOrderPartsSum(ByVal workordernumber As String) As Integer
        Dim sqlStr As String = "SELECT isnull(sum([Quantity]),0) FROM [SigmaEms].[dbo].[ThalesSerialNumbersMain] where [WorkOrderNumber]=@workordernumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
        ThalesWorkOrderPartsSum = cmd.ExecuteScalar()
    End Function
    Public Function GetProductRevisionForAProductID(ByVal productId As Integer) As String
        Dim sqlStr As String = "SELECT isnull([ProductRevision],'') FROM [SigmaEms].[dbo].[Products] where productid =@productid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@productid", productId)
        GetProductRevisionForAProductID = cmd.ExecuteScalar()
    End Function
    Public Sub InsertThalesSerialNumber(ByVal TOrderID As Integer, ByVal SerialNumber As String, ByVal FormatedSerialNumber As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "INSERT INTO [SigmaEms].[dbo].[ThalesSerialNumbers] ([TOrderID], [SerialNumber], [FormatedSerialNumber], [GeneratedBy]) " &
                      "VALUES (@TOrderID, @SerialNumber, @FormatedSerialNumber, @GeneratedBy)"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@TOrderID", TOrderID)
        Cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
        Cmd.Parameters.AddWithValue("@FormatedSerialNumber", FormatedSerialNumber)
        Cmd.Parameters.AddWithValue("@GeneratedBy", currentUserName & "(" & Now & ")")
        Cmd.ExecuteNonQuery()
    End Sub


    'PM Machine Schedule tracker

    Public Sub UpdatePMMachineTracker(machineName As String, monthname As String, actualDate As String, Scheduledyear As Integer)
        Dim query As String = "UPDATE PMMachineSchedule SET ActualPMDate = @ActualPMDate WHERE MachineName = @MachineName AND CHARINDEX(@MonthName, MonthName) >= 1 and ScheduledYear = @ScheduledYear"
        'Using connection As New SqlConnection(SigmaEmsConn)
        Try
            'connection.Open()
            Using command As New SqlCommand(query, SigmaEmsConn)

                If String.IsNullOrEmpty(actualDate) Then
                    command.Parameters.AddWithValue("@ActualPMDate", DBNull.Value)
                Else

                    Dim actualDateValue As DateTime
                    If DateTime.TryParse(actualDate, actualDateValue) Then
                        command.Parameters.AddWithValue("@ActualPMDate", actualDateValue)
                    Else

                        MessageBox.Show("Invalid date format.")
                        Exit Sub
                    End If
                End If
                command.Parameters.AddWithValue("@MachineName", machineName)
                command.Parameters.AddWithValue("@ScheduledYear", Scheduledyear)

                command.Parameters.AddWithValue("@MonthName", monthname)
                command.ExecuteNonQuery()
            End Using
            MessageBox.Show("Data updated successfully.")
            'getdata() ' Refresh or reload data as needed
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            'SigmaEmsConn.Close()
        End Try
        'End Using
    End Sub


    Public Function GetMonthName(MonthName As String, MachineName As String) As String
        Dim sqlStr As String = "SELECT MonthName FROM PMMachineSchedule WHERE CHARINDEX(@MonthName, MonthName) >= 1 AND MachineName = @MachineName"

        ' Use the connection inside a Using block to ensure it's closed properly
        'Using SigmaEmsconn As New SqlConnection(Connectionstring)
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@MonthName", MonthName)
            cmd.Parameters.AddWithValue("@MachineName", MachineName)

            'Try
            'SigmaEmsconn.Open()
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                Return result.ToString()
            Else
                Return Nothing
            End If
            'Catch ex As Exception
            'MessageBox.Show("Error in fetching MonthName: " & ex.Message)
            'Return Nothing
            'End Try
        End Using
        'End Using
    End Function


    Public Function GetPMMachineScheduleData() As DataTable
        Dim dt As New DataTable()

        'Replace with your actual connection string
        Dim query As String = "select   MachineName,MonthName,'' as PlannedDate from  PMMachineSchedule  ORDER BY 
                               MachineName, CASE MonthName
                                    WHEN 'January' THEN 1
                                    WHEN 'February' THEN 2
                                    WHEN 'March' THEN 3
                                    WHEN 'April' THEN 4
                                    WHEN 'May' THEN 5
                                    WHEN 'June' THEN 6
                                    WHEN 'July' THEN 7
                                    WHEN 'August' THEN 8
                                    WHEN 'September' THEN 9
                                    WHEN 'October' THEN 10
                                    WHEN 'November' THEN 11
                                    WHEN 'December' THEN 12
                                    ELSE 13
                                END"

        'Using conn As New SqlConnection(Connectionstring)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            Using adapter As New SqlDataAdapter(cmd)
                'SigmaEmsConn.Open()
                adapter.Fill(dt)
            End Using
        End Using
        'End Using

        Return dt
    End Function



    ''Block and Unblock Serial Numbers
    Public Sub FillWipstageQty(datatable As DataTable, workordernumber As String)
        Dim query As String = "select WipStage,COUNT(SerialNumber) as WipQty from WorkOrderSerialNos where WorkOrderID = (select WorkOrderID from WorkOrder where WorkOrderNumber = @Workrorder)  
                                or WorkOrderID = (select WorkOrderID from WorkOrderSerialNos where SerialNumber = @Workrorder)
                                group by WipStage order by WipStage"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Workrorder", workordernumber)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(datatable)
            End Using
        End Using
    End Sub

    Public Sub FillWorkorderData(datatable As DataTable, Workordernumber As String)
        Dim query As String = "SELECT  WorkOrderNumber, WorkOrderDate, WorkOrderQty, ProductCode, ProductDescription, Project, BomRevNo, AssemblyDrawingRevNo, RoutingRevNo, BinCode, Miscellaneous
                                FROM  WorkOrder where WorkOrderNumber = @Workrorder or WorkOrderNumber = (select WorkOrderNumber from  WorkOrder  where WorkOrderID =  (select WorkOrderID from WorkOrderSerialNos where SerialNumber = @Workrorder))"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Workrorder", Workordernumber)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(datatable)
            End Using
        End Using
    End Sub


    Public Sub FillblockSerialNumber(datatable As DataTable, Workordernumber As String)
        Dim query As String = "select  SerialNumber,WipStage   from WorkOrderSerialNos where WorkOrderID = (select WorkOrderID from WorkOrder where WorkOrderNumber =  @Workrorder)  
                                 or WorkOrderID = (select WorkOrderID from WorkOrderSerialNos where SerialNumber = @Workrorder) order by SerialNumber"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Workrorder", Workordernumber)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(datatable)
            End Using
        End Using
    End Sub


    Public Sub FillUnblockSerialNumbers(datatable As DataTable, Workordernumber As String)
        Dim query As String = "select SerialNb,WIP,Remarks  from TblBlockedSerialNbDump where SerialNb in 
                               (select SerialNumber From WorkOrderSerialNos where WorkOrderID = (select WorkOrderID from WorkOrder where WorkOrderNumber =  @Workorder)) or
                                SerialNb in  (select SerialNumber From WorkOrderSerialNos where WorkOrderID = (select WorkOrderID from WorkOrderSerialNos where SerialNumber =  @Workorder))"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Workorder", Workordernumber)
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(datatable)
            End Using
        End Using

    End Sub

    Public Sub FillGateEntrySerialNumbers(datatable As DataTable)
        Dim query As String = "select SerialNumber,convert(Date,ScannedDateTime) as ScannedDateTime from TblFgBlockedSerialNumbers"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(datatable)
            End Using
        End Using

    End Sub

    Public Sub AppendBlockedSerialNb(selectedserialnumbers As List(Of String), Wipstage As String, remarks As String)

        Dim serialNumbers As List(Of String) = selectedserialnumbers

        Dim query As String = "Insert Into TblBlockedSerialNbDump (SerialNb,WIP,remarks) values(@SerialNumber,concat(@Wip,'(BLOCK)'),@remarks)"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        For Each Serialnumber In serialNumbers
            Using Command As New SqlCommand(query, SigmaEmsConn)
                Command.Parameters.AddWithValue("@SerialNumber", Serialnumber)
                Command.Parameters.AddWithValue("@Wip", Wipstage)
                Command.Parameters.AddWithValue("@remarks", remarks)
                Command.ExecuteNonQuery()
            End Using
        Next

    End Sub
    Public Function GetWorkorderoperations(WorkorderNumber As String) As List(Of String)
        Dim Workorderoperation As New List(Of String)
        Dim query As String = "
        select CONCAT(OperationSequenceNumber,'-',Stage) as Wipstage from WorkOrderOperations where WorkOrderID = (select WorkOrderID from WorkOrder where WorkOrderNumber = @Workorder or WorkOrderNumber = (select WorkOrderNumber from  WorkOrder  where WorkOrderID =  (select WorkOrderID from WorkOrderSerialNos where SerialNumber = @Workorder)))

            and Stage is not null and StageGroup <> '04-Test'
            "
        Try
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using Command As New SqlCommand(query, SigmaEmsConn)
                Command.Parameters.AddWithValue("@Workorder", WorkorderNumber)

                Using reader As SqlDataReader = Command.ExecuteReader()
                    While reader.Read()
                        Workorderoperation.Add(reader("Wipstage"))
                    End While
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Enter in fetching Workorder operations" & ex.Message)
        End Try
        Return Workorderoperation
    End Function

    Public Sub InsertBlockedUnblockedSN(selectedserialNumbers As List(Of String), Action As String, Username As String)
        Dim serialNumbers As List(Of String) = selectedserialNumbers
        Dim query As String = "Insert into BlockedUnblockedSerialNumbers(SerialNumber,Action,Username) values(@SerialNumber,@Action,@Username)"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        For Each Serialnumber In serialNumbers
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@SerialNumber", Serialnumber)
                cmd.Parameters.AddWithValue("@Action", Action)
                cmd.Parameters.AddWithValue("@Username", Username)
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub


    Public Sub unblockstagewiseSerialNumbers(serialnumberlist As List(Of Tuple(Of String, String)))
        Dim checkedItems As List(Of Tuple(Of String, String)) = serialnumberlist

        Dim query As String = "Delete from TblBlockedSerialNbDump where SerialNb in (@Serialnb) and WIP in (@WIP)"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Try
            For Each item As Tuple(Of String, String) In checkedItems
                Using cmd As New SqlCommand(query, SigmaEmsConn)
                    cmd.Parameters.AddWithValue("@Serialnb", item.Item1)
                    cmd.Parameters.AddWithValue("@WIP", item.Item2)
                    cmd.ExecuteNonQuery()
                End Using
            Next
        Catch ex As Exception
            MessageBox.Show("Error in Unblocking SerialNumber" & ex.Message)
            Exit Sub
        End Try


    End Sub


    Public Sub UnblockselectedSerialNumbers(selectedserialnumbers As List(Of String), SelectedTab As String)

        Dim serialnumbers As List(Of String) = selectedserialnumbers
        Dim stageQuery As String = String.Empty

        If SelectedTab = "Unblock" Then
            stageQuery = "Delete from TblBlockedSerialNbDump where SerialNb in (@Serialnb)"
        ElseIf SelectedTab = "Gate Entry Unblock" Then
            stageQuery = "Delete from TblFgBlockedSerialNumbers where SerialNumber in (@Serialnb)"
        End If

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        For Each serialnumber In serialnumbers
            Using command As New SqlCommand(stageQuery, SigmaEmsConn)
                command.Parameters.AddWithValue("@Serialnb", serialnumber)
                command.ExecuteNonQuery()
            End Using
        Next

    End Sub
    Public Function GetThalesSerialNumberData(partnumber As String, fg As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT  *
  FROM [SigmaEms].[dbo].[ThalesSerialNumberMaster] where [PartNumber]=@partnumber"
        If fg <> "" Then
            sqlStr = sqlStr & (" and FG=@fg")
        End If
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("partnumber", partnumber)
        If fg <> "" Then
            cmd.Parameters.AddWithValue("fg", fg)
        End If
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function updateLastGeneratedSlNbInThalesMaster(partnumber As String, fg As String, lastusedslnb As String, lastformattedslnb As String)
        Dim sqlStr As String = "update [SigmaEms].[dbo].[ThalesSerialNumberMaster] set lastusedslnb=@lastusedslnb,lastformattedSlnb=@lastformattedslnb where [PartNumber]=@partnumber"
        If fg <> "" Then
            sqlStr = sqlStr & (" and FG=@fg")
        End If
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("partnumber", partnumber)
        cmd.Parameters.AddWithValue("lastusedslnb", lastusedslnb)
        cmd.Parameters.AddWithValue("lastformattedslnb", lastformattedslnb)
        If fg <> "" Then
            cmd.Parameters.AddWithValue("fg", fg)
        End If
        cmd.ExecuteNonQuery()
    End Function
    Public Function ISPMSchedulesexistsforyear(year As Integer) As Integer

        Dim query As String = "Declare @ISUpdated as Int =
					case when 
						(select COUNT(*)   from PMMachineSchedule where ScheduledYear = 2025) >=1
					Then 1 Else 0 End

            select @ISUpdated as A"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            ISPMSchedulesexistsforyear = CInt(cmd.ExecuteScalar())

        End Using

    End Function

    Public Sub UpdatePMSchedules(dt As DataTable, ScheduledYear As Integer)

        Using adapter As New SqlDataAdapter()
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            adapter.InsertCommand = New SqlCommand("Insert Into PMMachineSchedule(MachineName,MonthName,PlannedDate,ScheduledYear)
                values	(@MachineName,@MonthName,@PlannedDate,@ScheduledYear)", SigmaEmsConn)

            adapter.InsertCommand.Parameters.Add("@MachineName", SqlDbType.VarChar, 50, "MachineName")
            adapter.InsertCommand.Parameters.Add("@MonthName", SqlDbType.VarChar, 50, "MonthName")
            adapter.InsertCommand.Parameters.Add("@PlannedDate", SqlDbType.Date).SourceColumn = "PlannedDate"
            adapter.InsertCommand.Parameters.Add("@ScheduledYear", SqlDbType.VarChar, 50, ScheduledYear)

            adapter.Update(dt)

        End Using

    End Sub

    Public Sub ExtendPMPlannedDate(machineid As Integer, Remarks As String, Release As Integer)
        Dim sqlStr As String = "eSig_ExtendPMScheduledDate"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@machineid", machineid)
        cmd.Parameters.AddWithValue("@Remarks", Remarks)
        cmd.Parameters.AddWithValue("@release", Release)

        cmd.ExecuteNonQuery()
        MessageBox.Show("Data Updated Successfully", "Sigma Ems")
    End Sub
    Public Function getLPMParametersForStanley() As Dictionary(Of String, String)
        Dim parameterList As New Dictionary(Of String, String)
        Dim sqlStr As String = "select top(18) ParameterName,ParameterValue from WorkOrderOpSerialNbParameters where ParameterName in ('Chiller Temperature',
'Cooling sec',
'Fill-1(Gram/Sec)',
'Fill-2(Gram/Sec)',
'Fill-2(Total/Sec)',
'Fill-3(Gram/Sec)',
'Fill-3(Total/Sec)',
'Hose temperature',
'LPM material expiry date and lot number',
'Main Air Pressure',
'Mold Cavity type',
'Nozzle temperature',
'Packing(Pressure)',
'Packing(Process time)',
'Reason for parameter changes',
'Tank A temperature',
'Tank B temperature',
'Tank Pressure(only to open cylinder)') order by WorkOrderOpSerialNbID desc"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        If MyReader.HasRows Then
            Do While MyReader.Read()
                parameterList.Add(MyReader.GetValue(0), MyReader.GetValue(1))
            Loop
        End If
        MyReader.Close()
        getLPMParametersForStanley = parameterList
    End Function
    Public Function GetDescriptionForAProductID(ByVal productID As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT ProductDescription FROM Products WHERE productid = '" & productID & "'"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Try
            GetDescriptionForAProductID = Cmd.ExecuteScalar()
        Catch ex As Exception
            GetDescriptionForAProductID = ""
        End Try
    End Function

    Public Function getMovedSlNbsCountWichHaveMovedPastChange(ByVal workorderoperationid As Long) As Long
        Dim sqlStr As String = "SELECT COUNT(WorkOrderOpSerialNbs.WorkOrderOpSerialNbID) AS CountOfSerialNbsMoved 
                                FROM WorkOrderOperations INNER JOIN 
                                WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID 
                                WHERE WorkOrderOpSerialNbs.WorkOrderOperationID = @workorderoperationid"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@workorderoperationid", workorderoperationid)
        Try
            getMovedSlNbsCountWichHaveMovedPastChange = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getMovedSlNbsCountWichHaveMovedPastChange = -1
        End Try
    End Function

    Public Sub MoveOperationsToDummyWorkOrder(DummuyWorkOrderID As Integer, WorkOrderOperationID As Integer)
        Dim sqlStr As String = "eSig_MoveOperationsToDummyWorkOrder"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@DummuyWorkOrderID", DummuyWorkOrderID)
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", WorkOrderOperationID)
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub UnLinkOperationFromStageBooking(WorkOrderOperationID As Integer, newoperationsequecenumber As String, newstage As String, newstagegroup As String, changeWipStageAlsoFor As Integer)
        Dim sqlStr As String = "eSig_UnLinkOperationFromStageBooking"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", WorkOrderOperationID)
        cmd.Parameters.AddWithValue("@newoperationsequecenumber", newoperationsequecenumber)
        cmd.Parameters.AddWithValue("@newstage", newstage)
        cmd.Parameters.AddWithValue("@newstagegroup", newstagegroup)
        cmd.Parameters.AddWithValue("@changeWipStageAlsoFor", changeWipStageAlsoFor)
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub ChangeWorkOrderOperations(WorkOrderID As Integer, ProductID As Integer, newoperationsequecenumber As Integer)
        Dim sqlStr As String = "eSig_ChangeWorkOrderOperations"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderID", WorkOrderID)
        cmd.Parameters.AddWithValue("@ProductID", ProductID)
        cmd.Parameters.AddWithValue("@newoperationsequecenumber", newoperationsequecenumber)
        cmd.ExecuteNonQuery()
    End Sub

#Region "Work Order Operation Change — undo journal"

    ' Allocates a BatchID for one Confirm click. Everything captured against this ID is
    ' reverted together. See SigmaEms\sql\Tbl_WoOperationChangeUndo.sql.
    Public Function BeginOperationChangeUndo(WorkOrderID As Integer) As Integer
        Dim cmd As New SqlCommand("eSig_BeginOperationChangeUndo", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderID", WorkOrderID)
        cmd.Parameters.AddWithValue("@ChangedBy", currentUserName)
        Dim batchParam As New SqlParameter("@BatchID", SqlDbType.Int)
        batchParam.Direction = ParameterDirection.Output
        cmd.Parameters.Add(batchParam)
        cmd.ExecuteNonQuery()
        Return CInt(batchParam.Value)
    End Function

    ' Snapshots one operation, its stage-out bookings and the affected WipStages BEFORE
    ' MoveOperationsToDummyWorkOrder / UnLinkOperationFromStageBooking destroy them.
    ' Pass the same changeWipStageAlsoFor the unlink will be called with.
    Public Sub CaptureOperationChangeUndo(BatchID As Integer, WorkOrderOperationID As Integer, changeWipStageAlsoFor As Integer)
        Dim cmd As New SqlCommand("eSig_CaptureOperationChangeUndo", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@BatchID", BatchID)
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", WorkOrderOperationID)
        cmd.Parameters.AddWithValue("@changeWipStageAlsoFor", changeWipStageAlsoFor)
        cmd.ExecuteNonQuery()
    End Sub

    ' Highest WorkOrderOperationID currently on the WO. Read this before
    ' ChangeWorkOrderOperations so the inserted rows can be identified afterwards.
    Public Function GetMaxWorkOrderOperationID(WorkOrderID As Integer) As Integer
        Dim cmd As New SqlCommand("SELECT ISNULL(MAX(WorkOrderOperationID), 0) FROM WorkOrderOperations WHERE WorkOrderID = @WorkOrderID", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@WorkOrderID", WorkOrderID)
        Return CInt(cmd.ExecuteScalar())
    End Function

    Public Sub CaptureAddedOperations(BatchID As Integer, WorkOrderID As Integer, MaxOpIdBefore As Integer)
        Dim cmd As New SqlCommand("eSig_CaptureAddedOperations", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@BatchID", BatchID)
        cmd.Parameters.AddWithValue("@WorkOrderID", WorkOrderID)
        cmd.Parameters.AddWithValue("@MaxOpIdBefore", MaxOpIdBefore)
        cmd.ExecuteNonQuery()
    End Sub

    ' Most recent not-yet-reverted change batch for a WO. Returns 0 when there is nothing
    ' to revert (including changes made before the undo journal existed).
    Public Function GetLastUnrevertedOperationChangeBatch(WorkOrderID As Integer, ByRef ChangedBy As String, ByRef ChangedAt As String) As Integer
        Dim batchId As Integer = 0
        ChangedBy = ""
        ChangedAt = ""
        Dim cmd As New SqlCommand("SELECT TOP 1 BatchID, ChangedBy, ChangedAt FROM Tbl_WoOperationChangeUndo " &
                                  "WHERE WorkOrderID = @WorkOrderID AND RowType = 'HEADER' AND RevertedAt IS NULL " &
                                  "ORDER BY BatchID DESC", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@WorkOrderID", WorkOrderID)
        Using reader As SqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                batchId = CInt(reader(0))
                ChangedBy = reader(1).ToString()
                ChangedAt = reader(2).ToString()
            End If
        End Using
        Return batchId
    End Function

    ' What the batch will restore, so the operator sees it before committing.
    Public Function GetOperationChangeBatchSummary(BatchID As Integer, ByRef OpsToRestore As Integer, ByRef OpsToRemove As Integer, ByRef BookingsToRelink As Integer, ByRef SerialsToRestore As Integer) As Boolean
        OpsToRestore = 0 : OpsToRemove = 0 : BookingsToRelink = 0 : SerialsToRestore = 0
        Dim cmd As New SqlCommand("SELECT RowType, COUNT(*) FROM Tbl_WoOperationChangeUndo WHERE BatchID = @BatchID GROUP BY RowType", SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@BatchID", BatchID)
        Using reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Select Case reader(0).ToString()
                    Case "OPMOVED" : OpsToRestore = CInt(reader(1))
                    Case "OPADDED" : OpsToRemove = CInt(reader(1))
                    Case "BOOKING" : BookingsToRelink = CInt(reader(1))
                    Case "WIPSTAGE" : SerialsToRestore = CInt(reader(1))
                End Select
            End While
        End Using
        Return OpsToRestore > 0 OrElse OpsToRemove > 0
    End Function

    ' Replays the batch backwards in a single transaction. ReMappedBookings counts
    ' post-change stage-outs carried onto the restored operation rows; ParkedOperations
    ' counts added operations kept on the dummy WO because they still hold bookings for a
    ' stage that does not exist in the restored routing.
    Public Sub RevertOperationChange(BatchID As Integer, DummyWorkOrderID As Integer, ByRef ReMappedBookings As Integer, ByRef ParkedOperations As Integer)
        Dim cmd As New SqlCommand("eSig_RevertOperationChange", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.CommandTimeout = 300
        cmd.Parameters.AddWithValue("@BatchID", BatchID)
        cmd.Parameters.AddWithValue("@RevertedBy", currentUserName)
        cmd.Parameters.AddWithValue("@DummyWorkOrderID", DummyWorkOrderID)
        Dim remapped As New SqlParameter("@ReMappedBookings", SqlDbType.Int)
        remapped.Direction = ParameterDirection.Output
        cmd.Parameters.Add(remapped)
        Dim parked As New SqlParameter("@ParkedOperations", SqlDbType.Int)
        parked.Direction = ParameterDirection.Output
        cmd.Parameters.Add(parked)
        cmd.ExecuteNonQuery()
        ReMappedBookings = CInt(remapped.Value)
        ParkedOperations = CInt(parked.Value)
    End Sub

#End Region

#Region "Stencil / Squeegee tooling code matching"
    ' Tooling codes are compared after NormalizeToolingCode: upper case, with every whitespace and
    ' control character removed. The master lists were keyed in / pasted from Excel and carry
    ' non-breaking spaces (CHAR(160)), line feeds, tabs, doubled spaces and spaces around hyphens, and
    ' scanned labels differ in spacing too, so an exact text compare rejected the correct tooling.
    ' SQL TRIM/LTRIM/RTRIM only strip CHAR(32), which is why the old queries never matched these rows.

    ''' <summary>Comparison key for a stencil/squeegee tooling code: upper case, no whitespace or control characters.</summary>
    Public Shared Function NormalizeToolingCode(code As String) As String
        If code Is Nothing Then Return ""
        Dim sb As New System.Text.StringBuilder(code.Length)
        For Each ch As Char In code.ToUpperInvariant()
            If Char.IsWhiteSpace(ch) OrElse Char.IsControl(ch) OrElse ch = ChrW(&H200B) OrElse ch = ChrW(&HFEFF) Then Continue For
            sb.Append(ch)
        Next
        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Display/storage form of a tooling code: every whitespace run (incl. NBSP/tab/CR/LF) collapsed to
    ''' one space, trimmed, and upper case unless upperCase = False (master-list screens keep the user's case).
    ''' </summary>
    Public Shared Function CleanToolingCode(code As String, Optional upperCase As Boolean = True) As String
        If code Is Nothing Then Return ""
        Dim sb As New System.Text.StringBuilder(code.Length)
        Dim pendingSpace As Boolean = False
        For Each ch As Char In If(upperCase, code.ToUpperInvariant(), code)
            If Char.IsWhiteSpace(ch) OrElse Char.IsControl(ch) OrElse ch = ChrW(&H200B) OrElse ch = ChrW(&HFEFF) Then
                pendingSpace = sb.Length > 0
                Continue For
            End If
            If pendingSpace Then sb.Append(" "c)
            pendingSpace = False
            sb.Append(ch)
        Next
        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Returns the master-list code (cleaned) that the scanned/typed code matches, ignoring case and
    ''' whitespace; "" when nothing matches.
    ''' </summary>
    Public Shared Function FindToolingCode(scannedCode As String, masterCodes As IEnumerable(Of String)) As String
        Dim wanted As String = NormalizeToolingCode(scannedCode)
        If wanted = "" OrElse masterCodes Is Nothing Then Return ""
        For Each code As String In masterCodes
            If NormalizeToolingCode(code) = wanted Then Return CleanToolingCode(code)
        Next
        Return ""
    End Function

    ' A Squeegee1/Squeegee2 cell may list alternatives: "DEK-NON ROHS-250MM-001 OR DEK-NON ROHS-250MM-002".
    ' Split on the word OR only (whitespace on both sides, after NBSP/tab/CR/LF are turned into spaces).
    ' The old SQL split on any "OR" substring, and left the NBSP that often follows "OR" on the next code.
    Private Shared ReadOnly squeegeeAlternativeSeparator As New System.Text.RegularExpressions.Regex(
        "\s+OR\s+", System.Text.RegularExpressions.RegexOptions.IgnoreCase)

    Private Shared Sub AddSqueegeeAlternatives(cellValue As String, target As List(Of String))
        If String.IsNullOrEmpty(cellValue) Then Return
        Dim spaced As String = " " & CleanToolingCode(cellValue) & " "
        For Each part As String In squeegeeAlternativeSeparator.Split(spaced)
            Dim code As String = CleanToolingCode(part)
            ' skip placeholders such as "--" and empty pieces
            If Not code.Any(Function(c) Char.IsLetterOrDigit(c)) Then Continue For
            If Not target.Any(Function(t) NormalizeToolingCode(t) = NormalizeToolingCode(code)) Then target.Add(code)
        Next
    End Sub

    ' Product code compare that also ignores NBSP/tab/CR/LF around the stored value.
    Private Const ToolingProductCodeColumn As String =
        "LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(REPLACE(ProductCode, NCHAR(160), ''), CHAR(9), ''), CHAR(13), ''), CHAR(10), '')))"

    ''' <summary>All squeegee codes allowed for a product (Squeegee1 + Squeegee2, alternatives split), cleaned.</summary>
    Public Function GetSqueegeeList(ProductCode As String) As List(Of String)
        Dim Squeegeelist As New List(Of String)
        Dim query As String = "SELECT Squeegee1, Squeegee2 FROM dbo.Tbl_SqueegeeMasterList WHERE " & ToolingProductCodeColumn & " = @productcode"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using Command As New SqlCommand(query, SigmaEmsConn)
            Command.Parameters.AddWithValue("@productcode", If(ProductCode, "").Trim())
            Using reader As SqlDataReader = Command.ExecuteReader()
                While reader.Read()
                    If Not reader.IsDBNull(0) Then AddSqueegeeAlternatives(reader(0).ToString(), Squeegeelist)
                    If Not reader.IsDBNull(1) Then AddSqueegeeAlternatives(reader(1).ToString(), Squeegeelist)
                End While
            End Using
        End Using

        Return Squeegeelist
    End Function

    ''' <summary>
    ''' All stencil codes in the master list for a product (and side, when given), cleaned.
    ''' Side is compared ignoring case/whitespace; "" = any side.
    ''' </summary>
    Public Function GetStencilCodesForProduct(ProductCode As String, Optional side As String = "") As List(Of String)
        Dim codes As New List(Of String)
        Dim query As String = "SELECT StencilToolingCode, Side FROM dbo.Tbl_SigStencilMasterList WHERE " & ToolingProductCodeColumn & " = @productcode"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Dim wantedSide As String = NormalizeToolingCode(side)
        Using command As New SqlCommand(query, SigmaEmsConn)
            command.Parameters.AddWithValue("@productcode", If(ProductCode, "").Trim())
            Using reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    If reader.IsDBNull(0) Then Continue While
                    Dim rowSide As String = If(reader.IsDBNull(1), "", reader(1).ToString())
                    If wantedSide <> "" AndAlso NormalizeToolingCode(rowSide) <> wantedSide Then Continue While
                    Dim code As String = CleanToolingCode(reader(0).ToString())
                    If code = "" Then Continue While
                    If Not codes.Any(Function(c) NormalizeToolingCode(c) = NormalizeToolingCode(code)) Then codes.Add(code)
                End While
            End Using
        End Using

        Return codes
    End Function

    ''' <summary>
    ''' Returns the master-list stencil code (cleaned) for the product/side that matches the scanned
    ''' code, ignoring case and whitespace; "" when the scanned code is not in the master list.
    ''' </summary>
    Public Function GetStencilCode(ProductCode As String, stenciltoolingcode As String, Optional side As String = "") As String
        If NormalizeToolingCode(stenciltoolingcode) = "" Then Return ""
        Return FindToolingCode(stenciltoolingcode, GetStencilCodesForProduct(ProductCode, side))
    End Function
#End Region


#Region "Stage resistance readings (e.g. ELECTRICAL TEST, R01H83931B)"
    ' A product/stage can require an instrument asset number plus a list of resistance readings at
    ' manual stage-out (FrmStageOut). Configured in Tbl_ProgramSpecifics:
    '   ProgramName = 'FrmStageOut', MethodName = 'StageOhmMeasurement',
    '   SpecificValue = product code (exact), SpecificConditions = stage name without op-seq (exact),
    '   SpecificReturnValue = measurement point labels separated by ';'
    '                         (optional item 'LIMIT=<ohm>' sets the Pass limit; default 1 = value must be < 1 ohm).
    ' Each point is saved as a process parameter named "<point> (Ohm)", the asset number as
    ' "INSTRUMENT ASSET NUMBER" (same name the RESISTANCE/CAPACITANCE MEASUREMENT stages use).

    Public Const StageOhmAssetParameter As String = "INSTRUMENT ASSET NUMBER"

    Public Class StageOhmMeasurementConfig
        Public Property Points As New List(Of String)
        Public Property LimitOhm As Double = 1.0

        ''' <summary>Parameter name a measurement point is saved under.</summary>
        Public Shared Function ParameterNameFor(point As String) As String
            Return point.Trim() & " (Ohm)"
        End Function

        ''' <summary>All parameter names this config requires: asset number first, then the readings.</summary>
        Public Function RequiredParameterNames() As List(Of String)
            Dim names As New List(Of String) From {StageOhmAssetParameter}
            For Each p As String In Points
                names.Add(ParameterNameFor(p))
            Next
            Return names
        End Function

        Public Function IsReadingParameter(parameterName As String) As Boolean
            If parameterName Is Nothing Then Return False
            For Each p As String In Points
                If String.Equals(ParameterNameFor(p), parameterName.Trim(), StringComparison.OrdinalIgnoreCase) Then Return True
            Next
            Return False
        End Function

        Public Function LimitText() As String
            Return LimitOhm.ToString(System.Globalization.CultureInfo.InvariantCulture)
        End Function
    End Class

    ''' <summary>
    ''' Readings required for this product at this stage, or Nothing when none are configured.
    ''' Throws on a database error so the caller can decide (stage-out blocks).
    ''' </summary>
    Public Function GetStageOhmMeasurementConfig(productCode As String, stageName As String) As StageOhmMeasurementConfig
        If String.IsNullOrWhiteSpace(productCode) OrElse String.IsNullOrWhiteSpace(stageName) Then Return Nothing

        Dim query As String = "SELECT TOP 1 SpecificReturnValue FROM dbo.Tbl_ProgramSpecifics " &
                              "WHERE ProgramName = 'FrmStageOut' AND MethodName = 'StageOhmMeasurement' " &
                              "AND LTRIM(RTRIM(SpecificValue)) = @product AND LTRIM(RTRIM(SpecificConditions)) = @stage"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Dim raw As Object
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@product", productCode.Trim())
            cmd.Parameters.AddWithValue("@stage", stageName.Trim())
            raw = cmd.ExecuteScalar()
        End Using
        If raw Is Nothing Then Return Nothing

        Dim cfg As New StageOhmMeasurementConfig()
        If Not IsDBNull(raw) Then
            For Each item As String In raw.ToString().Split(";"c)
                Dim t As String = item.Trim()
                If t = "" Then Continue For
                If t.ToUpperInvariant().StartsWith("LIMIT=") Then
                    Dim v As Double
                    If Double.TryParse(t.Substring(6).Trim(), System.Globalization.NumberStyles.Float,
                                       System.Globalization.CultureInfo.InvariantCulture, v) AndAlso v > 0 Then cfg.LimitOhm = v
                    Continue For
                End If
                If Not cfg.Points.Any(Function(p) String.Equals(p, t, StringComparison.OrdinalIgnoreCase)) Then cfg.Points.Add(t)
            Next
        End If
        Return cfg
    End Function

    ''' <summary>
    ''' Parses a resistance reading in ohms: a plain number, optionally followed by "ohm"/"ohms"/"Ω".
    ''' Anything else (k/M/m prefixes, text, negative numbers) is rejected so a reading is never misread.
    ''' </summary>
    Public Shared Function TryParseOhmReading(text As String, ByRef ohms As Double) As Boolean
        ohms = 0
        If text Is Nothing Then Return False
        Dim t As String = text.Trim().Replace(ChrW(&H3A9), "").Replace(ChrW(&H2126), "").Trim()
        Dim upper As String = t.ToUpperInvariant()
        For Each unit As String In New String() {"OHMS", "OHM"}
            If upper.EndsWith(unit) Then
                t = t.Substring(0, t.Length - unit.Length).Trim()
                Exit For
            End If
        Next
        If t = "" Then Return False
        If Not Double.TryParse(t, System.Globalization.NumberStyles.AllowDecimalPoint Or System.Globalization.NumberStyles.AllowLeadingWhite Or System.Globalization.NumberStyles.AllowTrailingWhite,
                               System.Globalization.CultureInfo.InvariantCulture, ohms) Then Return False
        Return ohms >= 0
    End Function
#End Region

    Public Function GetStencilCodeToporBOT(ProductCode As String, TOPorBOT As String) As List(Of String)
        Dim Stencilcode As New List(Of String)

        Dim query As String = "SELECT  StencilToolingCode FROM dbo.Tbl_SigStencilMasterList where  trim(ProductCode) = @produtcode and Side = @Side"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Using command As New SqlCommand(query, SigmaEmsConn)
            command.Parameters.AddWithValue("@produtcode", ProductCode)
            command.Parameters.AddWithValue("@Side", TOPorBOT)

            'Dim result As Object = command.ExecuteScalar()

            Using reader As SqlDataReader = command.ExecuteReader()
                While reader.Read()
                    Stencilcode.Add(reader("StencilToolingCode"))
                End While
            End Using

        End Using

        Return Stencilcode
    End Function


    Public Function Getpreviousparameterdata(workordernumber As String, Optional stage As String = "") As List(Of String)

        Dim query As String = "select Max([Stencil Tooling code]) as [Stencil Tooling code],Max([Squeegee Tooling code]) as [Squeegee Tooling code] from WorkOrderOpSerialNbParameters 
                                Pivot(
	                                Max(ParameterValue) 
	                                for ParameterName in([Stencil Tooling code],[Squeegee Tooling code])
                                ) as Pivottable
                                where WorkOrderOpSerialNbID = (select MAX(WorkOrderOpSerialNbID) as serialnbid from WorkOrder A
                                inner join WorkOrderOperations B 
                                On A.WorkOrderID = B.WorkOrderID
                                inner join WorkOrderOpSerialNbs C on B.WorkOrderOperationID = C.WorkOrderOperationID
                                where Stage = @Stage and WorkOrderNumber = @WorkorderNumber)"

        Dim stringlist As New List(Of String)()

        Using Command As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Command.Parameters.AddWithValue("@WorkorderNumber", workordernumber)
            Command.Parameters.AddWithValue("@Stage", stage)


            Using reader As SqlDataReader = Command.ExecuteReader()

                If Not reader.HasRows Then
                    MessageBox.Show("No Data Found")
                    Return stringlist
                End If

                While reader.Read()
                    Dim solderPasteGRNNo As String = If(reader("Stencil Tooling code") Is DBNull.Value, String.Empty, reader("Stencil Tooling code").ToString())
                    Dim solderPasteSupplier As String = If(reader("Squeegee Tooling code") Is DBNull.Value, String.Empty, reader("Squeegee Tooling code").ToString())

                    ' Add the values to the list
                    stringlist.Add(solderPasteGRNNo)
                    stringlist.Add(solderPasteSupplier)

                End While

            End Using

        End Using

        Return stringlist

    End Function
    Public Function GetAuthorisedProjectsAndStagesForBulkStageOut(ByVal userName As String, stage As String) As DataTable
        Using dbCommand As New SqlCommand("SELECT TrainingDoneDate, ValidityInDays, SixMonthTrainingDoneDate
                                           FROM LoginPermissions
                                           WHERE ((UserLoginName = @UserLoginName) and (Stage = @Stage))",
                                          SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@UserLoginName", userName)
            dbCommand.Parameters.AddWithValue("@Stage", stage)

            Using dataAdapter As New SqlDataAdapter(dbCommand)
                Dim dataTable As New DataTable()
                dataAdapter.Fill(dataTable)
                Return dataTable
            End Using
        End Using
    End Function

    Public Function checkdefectrate(workordernumber As String, stage As String) As Boolean
        Dim result As Integer = 0
        Dim sqlStr As String = "eSig_CheckDefectRate"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
        cmd.Parameters.AddWithValue("@stage", stage)
        Dim outputParam As New SqlParameter("@result", SqlDbType.Int)
        outputParam.Direction = ParameterDirection.Output
        cmd.Parameters.Add(outputParam)
        cmd.ExecuteNonQuery()
        result = Convert.ToInt32(outputParam.Value)
        If result = 1 Then
            checkdefectrate = True
        Else
            checkdefectrate = False
        End If
    End Function
    Public Function sendLineStopAlert()
        Dim sqlstr = "Mailer_AutoLineStopAlert"
        Dim cmd As New SqlCommand(sqlstr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Function
    Public Function InsertLineStop(workOrderNumber As String, stage As String, blockedDueTo As String) As Boolean
        Dim checkSql As String = "SELECT COUNT(1) 
                              FROM [SigmaEms].[dbo].[AutoLineStop]
                              WHERE [WorkOrderNumber] = @WorkOrderNumber 
                                AND [Stage] = @Stage 
                                AND [BlockedDueTo] = @BlockedDueTo 
                                AND ([UnBlockedBy] IS NULL or ([UnblockForTheDay]=1 and datediff(HOUR,BlockedOn,getdate())<=24 ))"

        Dim insertSql As String = "INSERT INTO [SigmaEms].[dbo].[AutoLineStop] 
                               ([WorkOrderNumber], [Stage], [BlockedDueTo],BlockedOn) 
                               VALUES (@WorkOrderNumber, @Stage, @BlockedDueTo,getdate())"
        Using checkCmd As New SqlCommand(checkSql, SigmaEmsConn)
            checkCmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
            checkCmd.Parameters.AddWithValue("@Stage", stage)
            checkCmd.Parameters.AddWithValue("@BlockedDueTo", blockedDueTo)

            Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
            If exists > 0 Then
                ' Record exists and is not unblocked; do not insert
                Return False
            End If
        End Using
        Using insertCmd As New SqlCommand(insertSql, SigmaEmsConn)
            insertCmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
            insertCmd.Parameters.AddWithValue("@Stage", stage)
            insertCmd.Parameters.AddWithValue("@BlockedDueTo", blockedDueTo)

            insertCmd.ExecuteNonQuery()
        End Using
        Return True
    End Function
    Public Function StopLine(workOrderNumber As String, stage As String) As Boolean
        Dim checkSql As String = "SELECT COUNT(1) 
                              FROM [SigmaEms].[dbo].[AutoLineStop]
                              WHERE [WorkOrderNumber] = @WorkOrderNumber 
                                AND [Stage] = @Stage 
                                AND [UnBlockedBy] IS NULL"

        Using checkCmd As New SqlCommand(checkSql, SigmaEmsConn)
            checkCmd.Parameters.AddWithValue("@WorkOrderNumber", workOrderNumber)
            checkCmd.Parameters.AddWithValue("@Stage", stage)
            Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
            If exists > 0 Then
                StopLine = True
            Else
                StopLine = False
            End If
        End Using
    End Function
    Public Function getCPNAndNetQuantityForAProduct(prodId As Integer, woqty As Integer) As Dictionary(Of String, Double)

        Dim CPNAndNetQuantity As New Dictionary(Of String, Double)
        Dim sqlStr As String = "SELECT 
      [ComponentPartNb]
      ,[Quantity]*@WoQty
  FROM [SigmaEms].[dbo].[ProductBom] where productid=@productid and ComponentCategory!='NA'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@productid", prodId)
        cmd.Parameters.AddWithValue("@WoQty", woqty)
        cmd.CommandType = CommandType.Text
        Using myReader As SqlDataReader = cmd.ExecuteReader()
            If myReader.HasRows Then
                Do While myReader.Read()
                    CPNAndNetQuantity.Add(myReader.GetString(0).Replace(" ", ""), myReader(1))
                Loop
            End If
        End Using
        Return CPNAndNetQuantity

    End Function

    Public Function getProgramsAvailableForAProduct(prodId As Integer, club As Boolean) As List(Of String)
        Dim programList As New List(Of String)
        Dim sqlStr As String
        If club Then
            sqlStr = "SELECT distinct replace(replace([BomProductName],'_BOT',''),'_TOP','')
         FROM [SigmaEms].[dbo].[PP_Bom] where pcbapartnumber=@productcode"
        Else
            sqlStr = "SELECT distinct [BomProductName]
         FROM [SigmaEms].[dbo].[PP_Bom] where pcbapartnumber=@productcode"
        End If

        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@productcode", GetproductcodeForAProductID(prodId))
        cmd.CommandType = CommandType.Text
        Using myReader As SqlDataReader = cmd.ExecuteReader()
            If myReader.HasRows Then
                Do While myReader.Read()
                    programList.Add(myReader.GetString(0))
                Loop
            End If
        End Using
        Return programList
    End Function
    Public Function getCPNAndNetQuantityForASMTProgram(smtProgram As String, woqty As Integer) As Dictionary(Of String, Double)

        Dim CPNAndNetQuantity As New Dictionary(Of String, Double)
        Dim sqlStr As String = "SELECT [ComponentPartNumber],
      sum([QtyPerBoard])*@WorkOrderQuantity
  FROM [SigmaEms].[dbo].[PP_BomItems] inner join PP_Bom on PP_Bom.BomProductID=PP_BomItems.BomProductID where replace(replace([BomProductName],'_BOT',''),'_TOP','')=@BomProductName group by [ComponentPartNumber]"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@BomProductName", smtProgram)
        cmd.Parameters.AddWithValue("@WorkOrderQuantity", woqty)
        cmd.CommandType = CommandType.Text
        Using myReader As SqlDataReader = cmd.ExecuteReader()
            If myReader.HasRows Then
                Do While myReader.Read()
                    CPNAndNetQuantity.Add(myReader.GetString(0).Replace(" ", ""), myReader(1))
                Loop
            End If
        End Using
        Return CPNAndNetQuantity

    End Function
    Public Function GetproductcodeForAProductID(ByVal productID As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT productcode FROM Products WHERE productid = '" & productID & "'"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Try
            GetproductcodeForAProductID = Cmd.ExecuteScalar()
        Catch ex As Exception
            GetproductcodeForAProductID = ""
        End Try
    End Function
    Public Sub Unjack(traceabilityNumber As Integer)
        Dim sqlUpdateRunItems As String = "UPDATE [SigmaEms].[dbo].[PP_RunItems] " &
                                       "SET VerifiedBy = NULL " &
                                       "WHERE RunID = (SELECT RunID FROM [SigmaEms].[dbo].[PP_Run] WHERE TraceabilityNumber = @traceabilityNumber) " &
                                       "AND SetNumber = 0"
        Dim cmdUpdate As New SqlCommand(sqlUpdateRunItems, SigmaEmsConn)
        cmdUpdate.CommandType = CommandType.Text
        cmdUpdate.Parameters.AddWithValue("@traceabilityNumber", traceabilityNumber)
        cmdUpdate.ExecuteNonQuery()
        Dim sqlLogUnjack As String = "INSERT INTO [SigmaEms].[dbo].[PP_Run_Unjacks] (TraceabilityNumber, UnjackedBy, UnjackedOn) " &
                                 "VALUES (@traceabilityNumber, @unjackedBy, GETDATE())"
        Dim cmdLog As New SqlCommand(sqlLogUnjack, SigmaEmsConn)
        cmdLog.CommandType = CommandType.Text
        cmdLog.Parameters.AddWithValue("@traceabilityNumber", traceabilityNumber)
        cmdLog.Parameters.AddWithValue("@unjackedBy", currentUserName)
        cmdLog.ExecuteNonQuery()
    End Sub


    Public Function DecideRouteForLAMTest(ByVal WorkOrderID As Long, OperationSequenceNumber As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT convert(nvarchar,[OperationSequenceNumber]) +'-' + [OperationName] FROM [SigmaEms].[dbo].[WorkOrderOperations] where WorkOrderID = @WorkOrderID and [OperationSequenceNumber]< @OperationSequenceNumber and OperationName like '%FUNCTIONAL TEST%'
            union all 
SELECT convert(nvarchar,[OperationSequenceNumber]) +'-' + [OperationName] FROM [SigmaEms].[dbo].[WorkOrderOperations] where WorkOrderID = @WorkOrderID and [OperationSequenceNumber]< @OperationSequenceNumber and OperationName like '%HI POT TEST%'"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Try
            DecideRouteForLAMTest = Cmd.ExecuteScalar()
        Catch ex As Exception
            DecideRouteForLAMTest = ""
        End Try
    End Function

    Public Sub clearReworkWipStageForLAM(ByVal serialNb As String, ByVal targetstage As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = '" & targetstage & "' " &
                                "WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetFTRejectCountForLAM(ByVal WorkOrderID As Long, serialnumber As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "select rejectcount from WorkOrderOpSerialNbs where SerialNumber=@serialnumber and WorkOrderOperationID = (
SELECT max([WorkOrderOperationID])
FROM [SigmaEms].[dbo].[WorkOrderOperations] where WorkOrderID=@WorkOrderID and OperationName like '%FUNCTIONAL TEST%')"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Try
            GetFTRejectCountForLAM = Cmd.ExecuteScalar()
        Catch ex As Exception
            GetFTRejectCountForLAM = -1
        End Try
    End Function
    Public Function GetLinkSlnbCount(traceabilitynumber As Integer) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT  isnull(count(*),0)
  FROM [SigmaEms].[dbo].[PP_TraceabilityLinkNewSerialNbs] where TraceabilityNumber=@traceabilityNumber"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@traceabilityNumber", traceabilitynumber)
        Try
            GetLinkSlnbCount = Cmd.ExecuteScalar()
        Catch ex As Exception
            GetLinkSlnbCount = -1
        End Try
    End Function
    Public Function getAD4CustomerSerialNb(ByVal internalSlNb As String) As List(Of String)
        Dim sqlStr As String = "SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb  
                             FROM WorkOrderOpSerialNbs INNER JOIN 
                             WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID  
                            WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = '2D Customer SN') AND (WorkOrderOpSerialNbs.SerialNumber = '" & internalSlNb & "')
                            and (SubAssemblySerialNb like 'DTR%' or SubAssemblySerialNb like 'NH%')
                                union all
                             SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb  
                             FROM WorkOrderOpSerialNbs INNER JOIN 
                             WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID  
                            WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Logo Customer SN') AND (WorkOrderOpSerialNbs.SerialNumber = '" & internalSlNb & "')
                            and SubAssemblySerialNb like 'ASOP%'
                                union all
                             SELECT WOS.SubAssemblySerialNb  
                             FROM  ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbs WS INNER JOIN 
                              ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbSubAssemblies WOS ON WS.WorkOrderOpSerialNbID = WOS.WorkOrderOpSerialNbID  
                            WHERE (WOS.SubAssemblyProductCode = 'Logo Customer SN') AND (WS.SerialNumber = '" & internalSlNb & "')
                            and SubAssemblySerialNb like 'ASOP%'
                            union all
                            SELECT WOS.SubAssemblySerialNb  
                            FROM  WorkOrderOpSerialNbs WS INNER JOIN 
                            WorkOrderOpSerialNbSubAssemblies WOS ON WS.WorkOrderOpSerialNbID = WOS.WorkOrderOpSerialNbID  
                            WHERE (WOS.SubAssemblyProductCode = 'Customer Serial No.') AND (WS.SerialNumber = '" & internalSlNb & "')
							union all
							SELECT WOS.SubAssemblySerialNb  
                                 FROM  ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbs WS INNER JOIN 
                                  ctmdb.SigmaEms_Archive.dbo.WorkOrderOpSerialNbSubAssemblies WOS ON WS.WorkOrderOpSerialNbID = WOS.WorkOrderOpSerialNbID  
                                WHERE (WOS.SubAssemblyProductCode = 'Customer Serial No.') AND (WS.SerialNumber = '" & internalSlNb & "')
                                and SubAssemblySerialNb like 'ASOP%'
							union all 
							SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb  
                                 FROM WorkOrderOpSerialNbs INNER JOIN 
                                 WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID  
                                WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Customer Serial No.') AND (WorkOrderOpSerialNbs.SerialNumber = 'CEB80042507000190')
                                and (SubAssemblySerialNb like 'DTR%' or SubAssemblySerialNb like 'NH%')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Dim serialNumbers As New List(Of String)

        Using reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                Dim serialNb As String = reader("SubAssemblySerialNb").ToString()
                serialNumbers.Add(serialNb.ToUpper())
            End While
        End Using

        Return serialNumbers
        End
    End Function


    Public Function GetAd4LogCustomerSN(internalsnb As String, productcode As String)

        Dim producttype As String = ""

        If productcode.Contains("ASOC") Then
            producttype = "ASOC"
        Else
            producttype = "ASOP"
        End If

        'If producttype = "" Then
        '    producttype = "ASOP"
        'End If

        Dim query As String = "select  SubAssemblySerialNb from (SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb
                                    FROM WorkOrderOpSerialNbs INNER JOIN 
                                    WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID  
                                    WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Logo Customer SN') AND (WorkOrderOpSerialNbs.SerialNumber =  '" & internalsnb & "')
                                    and SubAssemblySerialNb like 'ASOP%'
                                    union all
                                    SELECT WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb 
                                    FROM WorkOrderOpSerialNbs INNER JOIN 
                                    WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID  
                                    WHERE (WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode = 'Customer Serial No.') AND (WorkOrderOpSerialNbs.SerialNumber =  '" & internalsnb & "') ) As a
                                    where SubAssemblySerialNb like '%' + @ProductType +'%' 
                             "

        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProductType", producttype)
        cmd.CommandType = CommandType.Text

        Dim serialNumber As String = ""

        Using reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                serialNumber = reader("SubAssemblySerialNb").ToString()
            End While
        End Using

        Return serialNumber

    End Function




    Public Sub ApproveWorkOrderOperationChange(woid As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "Update [SigmaEms].[dbo].[WorkOrder] set [OperationChangeApprovedBy]=@OperationChangeApprovedBy,OperationChangeApprovedOn=getdate() where workorderid=@woid"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@woid", woid)
        Cmd.Parameters.AddWithValue("@OperationChangeApprovedBy", currentUserName)
        Cmd.ExecuteNonQuery()
    End Sub
    Public Sub AutoPanelNumberLink(woid As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "update WorkOrderSerialNos set LinkedPanelNumber=PanelNumber where WorkOrderID=@woid and (select count(*) from WorkOrderOperations where WorkOrderID=@woid and Stage = 'PCBA LASER ETCHING')>0"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@woid", woid)
        Cmd.ExecuteNonQuery()
    End Sub

    Public Sub UpdateMinMaxSerialNumberForAWorkOrder(woid As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE w
SET w.FromSerialNumber = sub.MinSerial,
    w.ToSerialNumber = sub.MaxSerial
FROM SigmaEms.dbo.WorkOrder w
JOIN (
    SELECT WorkOrderID,
           MIN(SerialNumber) AS MinSerial,
           MAX(SerialNumber) AS MaxSerial
    FROM SigmaEms.dbo.WorkOrderSerialNos
    WHERE WorkOrderID = @workorderid 
    GROUP BY WorkOrderID
) sub ON w.WorkOrderID = sub.WorkOrderID
WHERE w.WorkOrderID = @workorderid;
"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@workorderid", woid)
        Cmd.ExecuteNonQuery()
    End Sub
    Public Function IsWorkOrderApprovedOnTime(workOrderId As Integer) As Boolean
        Dim isApprovedOnTime As Boolean = False
        Using cmd As New SqlCommand("SELECT 
    w.OperationChangeApprovedOn, 
    CASE 
        WHEN CHARINDEX('(', p.ApprovedBy) > 0 AND CHARINDEX(')', p.ApprovedBy) > CHARINDEX('(', p.ApprovedBy) 
        THEN CONVERT(DATETIME, SUBSTRING(
            p.ApprovedBy, 
            CHARINDEX('(', p.ApprovedBy) + 1, 
            CHARINDEX(')', p.ApprovedBy) - CHARINDEX('(', p.ApprovedBy) - 1
        )) 
        ELSE NULL
    END AS ApprovedByTime
FROM [SigmaEms].[dbo].[WorkOrder] w
INNER JOIN [SigmaEms].[dbo].[Products] p ON p.ProductID = w.ProductID
WHERE w.WorkOrderID = @WorkOrderID", SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@WorkOrderID", workOrderId)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    Dim approvedOn As DateTime? = If(IsDBNull(reader("OperationChangeApprovedOn")), Nothing, CType(reader("OperationChangeApprovedOn"), DateTime?))
                    Dim approvedByTime As DateTime? = If(IsDBNull(reader("ApprovedByTime")), Nothing, CType(reader("ApprovedByTime"), DateTime?))
                    If approvedOn.HasValue AndAlso approvedByTime.HasValue Then
                        isApprovedOnTime = approvedOn.Value > approvedByTime.Value
                    End If
                End If
            End Using
        End Using
        Return isApprovedOnTime
    End Function
    Public Function getproductcodesforaproject(ByVal project As String) As List(Of String)
        Dim sqlStr As String = "SELECT distinct productcode FROM products " &
                                "WHERE (project = '" & project & "') "
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempList As New List(Of String)
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getproductcodesforaproject = tempList
    End Function
    Public Function GetSerialNumberforSubassembleySdevicecode(SubassemblySNo As String) As Tuple(Of String, String)
        Try
            Using dbCommand As New SqlCommand("select top 1 * from (select SerialNumber,WipStage from  WorkOrderSerialNos A 
                                                inner join WorkOrder B on A.WorkOrderID = B.WorkOrderID
                                                where SerialNumber in (
                                                select SerialNumber from WorkOrderOpSerialNbs where WorkOrderOpSerialNbID in
                                                (select Max(WorkOrderOpSerialNbID) From WorkOrderOpSerialNbSubAssemblies where SubAssemblySerialNb = @SubassemblySNb and SubAssemblyProductCode ='Customer Serial No.')
                                                )   and left(B.ProductCode,3) = 'IN1'
                union all
                select SerialNumber,WipStage from  WorkOrderSerialNos A 
                                                                inner join WorkOrder B on A.WorkOrderID = B.WorkOrderID
                                                                where SerialNumber in (
                                                                select SerialNumber from WorkOrderOpSerialNbs where WorkOrderOpSerialNbID in
                                                                (select Max(WorkOrderOpSerialNbID) From WorkOrderOpSerialNbSubAssemblies where SubAssemblySerialNb = @SubassemblySNb and SubAssemblyProductCode ='Customer Serial No.')
                                                                )   and left(B.ProductCode,3) = 'ID1' )as A
                                                                                    ", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@SubassemblySNb", SubassemblySNo)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using reader As SqlDataReader = dbCommand.ExecuteReader()
                    If reader.Read() Then
                        Dim serialNumber As String = reader("SerialNumber").ToString()
                        Dim wipStage As String = reader("WipStage").ToString()
                        Return Tuple.Create(serialNumber, wipStage)
                    End If
                End Using
                Return Nothing
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
            Return Nothing
        End Try
    End Function



    Public Function GetInitoSubassemblyforstageout(SubassemblySNo As String) As Tuple(Of String, String)
        Try
            Using dbCommand As New SqlCommand("select top 1 * from (select SerialNumber,WipStage from  WorkOrderSerialNos A 
                                                inner join WorkOrder B on A.WorkOrderID = B.WorkOrderID
                                                where SerialNumber in (
                                                select SerialNumber from WorkOrderOpSerialNbs where WorkOrderOpSerialNbID in
                                                (select Max(WorkOrderOpSerialNbID) From WorkOrderOpSerialNbSubAssemblies where SubAssemblySerialNb = @SubassemblySNb and SubAssemblyProductCode ='Customer Serial No.')
                                                )   and left(B.ProductCode,3) = 'IN1'
                union all
                select SerialNumber,WipStage from  WorkOrderSerialNos A 
                                                                inner join WorkOrder B on A.WorkOrderID = B.WorkOrderID
                                                                where SerialNumber in (
                                                                select SerialNumber from WorkOrderOpSerialNbs where WorkOrderOpSerialNbID in
                                                                (select Max(WorkOrderOpSerialNbID) From WorkOrderOpSerialNbSubAssemblies where SubAssemblySerialNb = @SubassemblySNb and SubAssemblyProductCode ='Customer Serial No.')
                                                                )   and left(B.ProductCode,3) = 'ID1' )as A
                                                                                    ", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@SubassemblySNb", SubassemblySNo)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using reader As SqlDataReader = dbCommand.ExecuteReader()
                    If reader.Read() Then
                        Dim serialNumber As String = reader("SerialNumber").ToString()
                        Dim wipStage As String = reader("WipStage").ToString()
                        Return Tuple.Create(serialNumber, wipStage)
                    End If
                End Using
                Return Nothing
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
            Return Nothing
        End Try
    End Function







    Public Function checkdevicecode(workordernumber As String, CustomerSerialNumber As String) As Integer
        Try
            Using dbcommand As New SqlCommand("select [Customer Serial No.] from (
                                    SELECT  WorkOrderOpSerialNbs.SerialNumber AS ParentSerialNumber, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode,  
                                                WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb
                                    FROM    WorkOrder INNER JOIN
                                                WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                                WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                                WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
                                    WHERE	(WorkOrderOpSerialNbs.SerialNumber in (select distinct SerialNumber from WorkOrderSerialNos where WorkOrderID = 
                                    (select WorkOrderID from WorkOrder where WorkOrderNumber = @workordernumber))) ) as A
                                    Pivot(
	                                    MAX(A.SubAssemblySerialNb)
	                                    For SubAssemblyProductCode in ([CLIP QR Label],[DC UPC Label],[Customer Serial No.],[IN1A-D005-102_TI,SC],[KIT UAN],[STRIP UPC Label],[SPFS UPC],[External Device Code])
                                    ) as Source
                                    where [Customer Serial No.] = @DeviceCode", SigmaEmsConn
        )

                dbcommand.Parameters.AddWithValue("@workordernumber", workordernumber)
                dbcommand.Parameters.AddWithValue("@DeviceCode", CustomerSerialNumber)

                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

                Using reader As SqlDataReader = dbcommand.ExecuteReader()
                    Dim rowCount As Integer = 0

                    While reader.Read()
                        rowCount += 1
                    End While

                    Return rowCount
                End Using
            End Using
        Catch ex As Exception
            Return -1
        End Try
    End Function
    Public Function getdcupcdatafordevicecode(devicecode As String, workordernumber As String) As List(Of String)

        Dim Marrydata As New List(Of String)

        Dim query As String = "select [Customer Serial No.],case when [DC UPC Label] is null then [FM SC Label]  else [DC UPC Label] end  as  [DC UPC Label] from (
                                    SELECT  WorkOrderOpSerialNbs.SerialNumber AS ParentSerialNumber, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrderOpSerialNbSubAssemblies.SubAssemblyProductCode,  
                                                WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb
                                    FROM    WorkOrder INNER JOIN
                                                WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                                WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                                WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
                                    WHERE	(WorkOrderOpSerialNbs.SerialNumber in (select distinct SerialNumber from WorkOrderSerialNos where WorkOrderID = 
                                    (select WorkOrderID from WorkOrder where WorkOrderNumber = @workordernumber))) ) as A
                                    Pivot(
	                                    MAX(A.SubAssemblySerialNb)
	                                    For SubAssemblyProductCode in ([CLIP QR Label],[DC UPC Label],[Customer Serial No.],[IN1A-D005-102_TI,SC],[KIT UAN],[STRIP UPC Label],[SPFS UPC],[External Device Code],[FM SC Label])
                                    ) as Source
                                    where [Customer Serial No.] = @devicecode"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
            cmd.Parameters.AddWithValue("@devicecode", devicecode)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    Marrydata.Add(reader("DC UPC Label").ToString())
                    Return Marrydata
                End While
            End Using
            Return Nothing
        End Using
    End Function


    Public Function getspfsupc(dcupc As String) As List(Of String)

        Dim list As New List(Of String)

        Dim query As String = "select Spfsupc,Workrordernumber from Initostripdata where Dcupc = @dcupc"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@dcupc", dcupc)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    list.Add(reader("Spfsupc").ToString())
                End While
            End Using
        End Using

        Return list
    End Function

    Public Function getstripupc(dcupc As String) As List(Of String)

        Dim list As New List(Of String)

        Dim query As String = "select Stripupc,Dcupc,Workrordernumber from Initostripdata where Dcupc = @dcupc"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@dcupc", dcupc)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    list.Add(reader("Stripupc").ToString())
                    list.Add(reader("Dcupc").ToString())
                    'list.Add(reader("Spfsupc").ToString())
                End While
            End Using
        End Using

        Return list
    End Function



    Public Function CheckDCUPCExists(DCUPClable As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT  SKU FROM [SigmaEms].[dbo].[MasterList] where DCUPCLabel = @dcupc"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@dcupc", DCUPClable)
        CheckDCUPCExists = Cmd.ExecuteScalar()
        Try
            CheckDCUPCExists = CheckDCUPCExists.Replace(vbCrLf, "")
        Catch ex As Exception
            CheckDCUPCExists = ""
        End Try
    End Function


    Public Sub Insertintostripdata(datatable As DataTable)
        For Each row As DataRow In datatable.Rows
            Dim checkquery = "select count(*) as isexists from Initostripdata 
                              where Stripupc = @stripupc and Dcupc = @dcupc 
                              and Spfsupc = @spfsupc"

            Dim query As String = "Insert into Initostripdata(Stripupc,Dcupc,Spfsupc) values
                                    (@stripupc,@dcupc,@spfsupc)"

            Using cmdcheck As New SqlCommand(checkquery, SigmaEmsConn)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

                cmdcheck.Parameters.AddWithValue("@stripupc", row("Strip UPC"))
                cmdcheck.Parameters.AddWithValue("@dcupc", row("DC UPC"))
                cmdcheck.Parameters.AddWithValue("@spfsupc", row("SPFS UPC"))

                Dim recordexits As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())

                If recordexits = 0 Then
                    Using cmd As New SqlCommand(query, SigmaEmsConn)
                        cmd.Parameters.AddWithValue("@stripupc", row("Strip UPC"))
                        cmd.Parameters.AddWithValue("@dcupc", row("DC UPC"))
                        cmd.Parameters.AddWithValue("@spfsupc", row("SPFS UPC"))
                        cmd.ExecuteNonQuery()
                    End Using
                End If
            End Using

        Next
        MessageBox.Show("Data Inserted Successfully")
    End Sub

    Public Function QualityOpenActionsCountForAProduct(product As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT count(*)
         FROM [CentumEms].[dbo].[QualityAction] where replace(ProductCodeAndDescription,' ','')=replace(@ProductCodeAndDescription,' ','') and ClosureDate is null"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@ProductCodeAndDescription", product)
        QualityOpenActionsCountForAProduct = Cmd.ExecuteScalar()
    End Function

    Public Function QualityReleasedworkorder(product As String, workordernumber As String) As Integer

        Dim cmd As New SqlCommand

        cmd.CommandText = "
                        SELECT count(*) FROM [CentumEms].[dbo].[QualityAction] where replace(ProductCodeAndDescription,' ','')=replace(@ProductCodeAndDescription,' ','') and

                        CHARINDEX(upper(@workordernumner),upper(WorkOrderRelease))>=1 "

        cmd.Connection = SigmaEmsConn
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ProductCodeAndDescription", product)
        cmd.Parameters.AddWithValue("@workordernumner", workordernumber)

        QualityReleasedworkorder = cmd.ExecuteScalar()
    End Function


    Public Sub addupdatedsqueegees()
        Dim query As String = "insert into Tbl_SqueegeeMasterList (ProductCode,Description,Project)
                                select distinct    ProductCode,ProductDescription,Project from Products A
                                inner join Operation B   on A.ProductID = B.ProductID
                                where A.ProductCode not in (select ProductCode From Tbl_SqueegeeMasterList) and Stage in ('AOI TOP','AOI BOTTOM')
                                "
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Try
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MessageBox.Show("Error in saving data", "SigmaEms", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        End Using
    End Sub

    Public Function getUpdatedqueegees() As DataTable
        Dim query As String = "select distinct    ProductCode,ProductDescription as Description,Project from Products A
                                inner join Operation B   on A.ProductID = B.ProductID
                                where A.ProductCode not in (select ProductCode From Tbl_SqueegeeMasterList) and Stage in ('AOI TOP','AOI BOTTOM')"

        Dim dt As New DataTable()

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

        End Using

        Return dt
    End Function

    Public Function getsqueegeedata(length As String, chemistrytype As String) As List(Of String)

        Dim squeegeelist As New List(Of String)

        Dim query As String = "Declare @length1 as Int = @length;
                                with cte as (
                                    select 
                                         RackNo,
                                        PrimarySqueegee,
                                        SecondarySqueegee,
                                        BoardLength,
                                        cast(SUBSTRING(BoardLength, 0, charindex('-', BoardLength)) as decimal(10,2)) as startlength,
                                        cast(SUBSTRING(BoardLength, charindex('-', BoardLength) + 1, LEN(Boardlength)) as decimal(10,2)) as Endlength
                                    from Tbl_SqueegeeChemistryList
                                )
                                select * From (select *,case when @length1>=startlength and @length1<=Endlength then 1 end as istrue,
                                SUBSTRING(PrimarySqueegee,CHARINDEX('-',PrimarySqueegee)+1, 
		                                CHARINDEX('-',PrimarySqueegee,CHARINDEX('-',PrimarySqueegee)+1)- CHARINDEX('-',PrimarySqueegee) - 1
			                                )   as chemistrytype
                                from cte ) as A where chemistrytype = @chemistrytype and istrue = 1"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            cmd.Parameters.AddWithValue("@length", length)
            cmd.Parameters.AddWithValue("@chemistrytype", chemistrytype)
            Try
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        squeegeelist.Add(reader("PrimarySqueegee").ToString())
                        squeegeelist.Add(reader("SecondarySqueegee").ToString())
                        squeegeelist.Add(reader("RackNo").ToString())

                    End While
                End Using
            Catch ex As Exception

            End Try

        End Using

        Return squeegeelist
    End Function



    Public Sub DeleteSqueegeeRacklevellist(Squeegeename As String, Type As String)
        Dim cmd As New SqlCommand("DELETE FROM  TblSqueegeRackLevelMasterList where SqueegeName =  @SqueegeName and Type = @Type", SigmaEmsConn)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        cmd.Parameters.AddWithValue("@SqueegeName", Squeegeename)
        cmd.Parameters.AddWithValue("@Type", Type)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub InsertBlockedUnblockedSN(selectedserialNumbers As List(Of String), Action As String, Username As String, Remarks As String)
        Dim serialNumbers As List(Of String) = selectedserialNumbers
        Dim query As String = "Insert into BlockedUnblockedSerialNumbers(SerialNumber,Action,Username,Remarks) values(@SerialNumber,@Action,@Username,@Remarks)"

        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        For Each Serialnumber In serialNumbers
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@SerialNumber", Serialnumber)
                cmd.Parameters.AddWithValue("@Action", Action)
                cmd.Parameters.AddWithValue("@Username", Username)
                cmd.Parameters.AddWithValue("@Remarks", Remarks)

                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub


    Public Sub UnblockBulkSerialNumbers(serialnumbers As List(Of String))

        Dim query As String = "Delete from TblBlockedSerialNbDump where SerialNb in (@Serialnb)"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        For Each serialNumber In serialnumbers
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@Serialnb", serialNumber)
                cmd.ExecuteNonQuery()
            End Using
        Next

    End Sub

    Public Function GetMslRating(MPN As String)
        Dim MSLRating As Integer = 0
        Dim query As String = "select Max(t_mch1) as MSLRating  from ttdipu045101 where TRIM(t_mpnr) =  @MPN"

        Using cmd As New SqlCommand(query, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()
            cmd.Parameters.AddWithValue("@MPN", MPN)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read
                    If Not IsDBNull(reader("MSLRating")) AndAlso reader("MSLRating") <> "" Then
                        MSLRating = reader("MSLRating")
                    End If
                End While
            End Using
        End Using
        If MSLRating = 0 Then
            Return Nothing
        Else
            Return MSLRating
        End If
    End Function

    Public Function IsValidWorkorder(WorkorderNumber As String)

        Dim query As String = "select Count(*) from ttisfc001101 A
                                inner join tticst001101 B on A.t_pdno = B.t_pdno 
                                where right(TRIM(t_mitm),4) = '_MSD'
                                and A.t_pdno = @WorkorderNumber "

        Dim isValidworkroder As Integer = 0

        Using cmd As New SqlCommand(query, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()

            cmd.Parameters.AddWithValue("@WorkorderNumber", WorkorderNumber)

            Try
                isValidworkroder = Convert.ToInt32(cmd.ExecuteScalar())
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

        End Using

        Return isValidworkroder
    End Function


    Public Function IsValidWorkorderPartNumber(WorkorderNumber As String, partnumber As String)

        Dim query As String = "select Count(*) from ttisfc001101 A
                                inner join tticst001101 B on A.t_pdno = B.t_pdno 
                                where right(TRIM(t_mitm),4) = '_MSD'
                                and A.t_pdno = @WorkorderNumber and trim(B.t_sitm) =@partNumber"

        Dim isValidworkroder As Integer = 0

        Using cmd As New SqlCommand(query, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()

            cmd.Parameters.AddWithValue("@WorkorderNumber", WorkorderNumber)
            cmd.Parameters.AddWithValue("@partNumber", partnumber)

            Try
                isValidworkroder = Convert.ToInt32(cmd.ExecuteScalar())
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try

        End Using

        Return isValidworkroder
    End Function

    Public Function getStageForACheckList(ByVal FQACheckListMasterID As String) As String
        Dim sqlStr As String = "SELECT [Stage] FROM [SigmaEms].[dbo].[FQACheckListMaster] where FQACheckListMasterID=@FQACheckListMasterID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@FQACheckListMasterID", FQACheckListMasterID)
        cmd.CommandType = CommandType.Text
        getStageForACheckList = cmd.ExecuteScalar()

    End Function
    Public Function getWoOpID(woid As Integer, stage As String) As String
        Dim sqlStr As String = "SELECT  [WorkOrderOperationID]
                                        FROM [SigmaEms].[dbo].[WorkOrderOperations] where WorkOrderID=@woid and Stage like '%' + @Stage"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@woid", woid)
        cmd.Parameters.AddWithValue("@Stage", stage)
        cmd.CommandType = CommandType.Text
        getWoOpID = cmd.ExecuteScalar()

    End Function


    Function InsertWorkOrderFQACheck(FQACheckListID As Integer, WorkOrderOpSerialNbID As Integer, Actual As String, MeasurementTool As String) As Boolean

        Dim query As String = "INSERT INTO WorkOrderFQACheck (FQACheckListID, WorkOrderOpSerialNbID, Actual, MeasurementTool) 
                           VALUES (@FQACheckListID, @WorkOrderOpSerialNbID, @Actual, @MeasurementTool)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@FQACheckListID", FQACheckListID)
            cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", WorkOrderOpSerialNbID)
            cmd.Parameters.AddWithValue("@Actual", Actual)
            cmd.Parameters.AddWithValue("@MeasurementTool", MeasurementTool)
            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
            Return rowsAffected > 0
        End Using
    End Function

    Public Sub InsertintoSNverification(Produccode As String, workorder As String, SerialNumber As String, stage As String, project As String)
        Dim query As String = "INSERT INTO SNVerification(SerialNumber,Operator,ScannedTime) 
                           VALUES (@serialNumber, @operator, GETDATE())"
        Try
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@serialNumber", SerialNumber)
                cmd.Parameters.AddWithValue("@operator", currentUserName)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As SqlException
            If ex.Number = 2627 Then
                MessageBox.Show($"The Serial Number '{SerialNumber}' is already scanned check for Duplicate Entry", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)

                Dim Serialnumberslist As New List(Of String)

                Serialnumberslist.Add(SerialNumber)

                If BlockedSerialNbWIP(SerialNumber, stage).Rows.Count <= 0 Then
                    AppendBlockedSerialNb(Serialnumberslist, stage, "Duplicate Serial Number Found")
                End If

                Dim SNBData As List(Of String) = getSNbdata(SerialNumber)
                Dim Recipentlist1 As String() = GetSpecificReturnValue("FrmStageOut", "stageduplicateSNVerification", stage.Substring(stage.IndexOf("-") + 1), project).Split(";")
                mailer.sendmailForSNVerification(SNBData(1), SNBData(3), SerialNumber, SNBData(4), "", Recipentlist1)
            Else
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub


    Public Function getprddata(productcode As String) As List(Of String)

        Dim prddata As New List(Of String)

        Dim query As String = "select ProductID,ProductCode,ProductDescription,Project,ProductType from Products where ProductCode = @productcode"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@productcode", productcode)


            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read
                    prddata.Add(If(IsDBNull(reader("ProductCode")), String.Empty, reader("ProductCode").ToString()))
                    prddata.Add(If(IsDBNull(reader("ProductDescription")), String.Empty, reader("ProductDescription").ToString()))
                    prddata.Add(If(IsDBNull(reader("Project")), String.Empty, reader("Project").ToString()))
                End While

            End Using
        End Using


        Return prddata
    End Function


    Public Function getSNbdata(serialnumber As String) As List(Of String)

        Dim SNdata As New List(Of String)

        Dim query As String = "
                            SELECT 
                            Products.ProductID,
                            Products.ProductCode,
                            WorkOrderSerialNos.SerialNumber,
                            WorkOrder.WorkOrderNumber,
                            CASE 
                                WHEN WipStage = 'Closed' 
                                    THEN WipStage 
                                WHEN CHARINDEX('[', WipStage) >= 1 
                                    THEN LTRIM(
                                        SUBSTRING(
                                            WipStage,
                                            CHARINDEX('-', WipStage, CHARINDEX('[', WipStage)) + 1, 
                                            CHARINDEX(']', WipStage) - CHARINDEX('-', WipStage, CHARINDEX('[', WipStage)) - 1
                                        )
                                    )
                                ELSE SUBSTRING(WipStage, CHARINDEX('-', WipStage) + 1, LEN(WipStage)) 
                            END AS WipStage,
                            WorkOrder.Project,
                            WipStage AS BlockWipStage,WipStageGroup
                        FROM Products 
                        INNER JOIN WorkOrder ON Products.ProductID = WorkOrder.ProductID 
                        INNER JOIN WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID  
                        WHERE WorkOrderSerialNos.SerialNumber = @serialnumber "

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@serialnumber", serialnumber)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read
                    SNdata.Add(If(IsDBNull(reader("ProductID")), String.Empty, reader("ProductID").ToString()))
                    SNdata.Add(If(IsDBNull(reader("ProductCode")), String.Empty, reader("ProductCode").ToString()))
                    SNdata.Add(If(IsDBNull(reader("SerialNumber")), String.Empty, reader("SerialNumber").ToString()))
                    SNdata.Add(If(IsDBNull(reader("WorkOrderNumber")), String.Empty, reader("WorkOrderNumber").ToString()))
                    SNdata.Add(If(IsDBNull(reader("Wipstage")), String.Empty, reader("Wipstage").ToString()))
                    SNdata.Add(If(IsDBNull(reader("Project")), String.Empty, reader("Project").ToString()))
                    SNdata.Add(If(IsDBNull(reader("BlockWipStage")), String.Empty, reader("BlockWipStage").ToString()))
                    SNdata.Add(If(IsDBNull(reader("WipStageGroup")), String.Empty, reader("WipStageGroup").ToString()))
                End While
            End Using

        End Using
        Return SNdata
    End Function

    Public Function IsSNVerified(serialnumber As String) As Integer
        Dim query As String = " select COUNT(*)  from SNVerification where SerialNumber = '" & serialnumber & "'"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            IsSNVerified = cmd.ExecuteScalar
        End Using
    End Function

    Public Function isMachineavailable(MachineparameterName) As Integer
        Dim query As String = " select   Count(MachineParameterName) from PMMachineSchedule where MachineParameterName is not null
                                and MachineParameterName = @MachineParameterName"
        Using cmd As New SqlCommand(query, SigmaEmsConn)

            cmd.Parameters.AddWithValue("@MachineParameterName", MachineparameterName)
            isMachineavailable = Convert.ToInt32(cmd.ExecuteScalar)
        End Using

    End Function

    Public Function IsMachineMaintenanceDone(MachineParametername As String) As List(Of String)

        Dim Machinedata As New List(Of String)

        Dim query As String = " select A.MachineName,B.MachineParameterName,PlannedDate,ActualPMDate,Release from PMMachineSchedule A
                                 inner join 
                                 (select Distinct MachineName,MachineParameterName from PMMachineSchedule where MachineParameterName is not null) B
                                 on A.MachineName = B.MachineName

                                 where ScheduledYear = YEAR(GETDATE()) and MONTH(PlannedDate) in (MONTH(GETDATE())) 
                                 and B.MachineParameterName = @MachineParameterName"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@MachineParameterName", MachineParametername)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read
                    Machinedata.Add(If(IsDBNull(reader("MachineName")), String.Empty, reader("MachineName").ToString()))
                    Machinedata.Add(If(IsDBNull(reader("MachineParameterName")), String.Empty, reader("MachineParameterName").ToString()))
                    Machinedata.Add(If(IsDBNull(reader("PlannedDate")), Nothing, Convert.ToDateTime(reader("PlannedDate"))))
                    Machinedata.Add(If(IsDBNull(reader("ActualPMDate")), String.Empty, reader("ActualPMDate").ToString()))
                    If Not IsDBNull(reader("Release")) Then
                        Machinedata.Add(reader("Release"))
                    End If

                End While
            End Using

        End Using
        Return Machinedata

    End Function


    Public Function ISDespatched(serialnumber As String) As Integer
        Dim query As String = " select COUNT(*)  from DespatchSerialNumbers where SerialNumber = '" & serialnumber & "'"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            ISDespatched = cmd.ExecuteNonQuery
        End Using
    End Function


    Public Function ISFQAEnabled(Productid As Integer, stage As String) As Integer
        Dim query As String = "select COUNT(*) from FQACheckListMaster where ProductID = '" & Productid & "'  and stage = '" & stage & "' "
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            ISFQAEnabled = cmd.ExecuteNonQuery
        End Using
    End Function


    Public Function getstandardValuesForParameters(Project As String, stagename As String) As Dictionary(Of String, String)

        Dim parameterList As New Dictionary(Of String, String)

        Dim sqlstr As String = "select SUBSTRING(Item,0,CHARINDEX('-',Item)) as ParameterName,SUBSTRING(Item,CHARINDEX('-',Item)+1,LEN(Item)) as Standardvalues from 
                               (select * from  FUNC_string_split((select SpecificReturnValue from Tbl_ProgramSpecifics where ProgramName = 'FrmStageout' and 
                               MethodName = 'setparametersavailablevalues' and SpecificConditions = @Project and SpecificValue = @operationame),';') ) as A
                                            "

        Using cmd As New SqlCommand(sqlstr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Project", Project)
            cmd.Parameters.AddWithValue("@operationame", stagename)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    parameterList.Add(reader("ParameterName").ToString(), reader("Standardvalues").ToString())
                End While

            End Using
        End Using
        getstandardValuesForParameters = parameterList
    End Function

    'Rejection Flow sequence Region

    Public Function GetWorkorderoperationid(WorkorderNumber As String, stage As String) As Integer
        Dim Workorderoperation As New List(Of String)
        Dim query As String = "
            select WorkOrderOperationID from WorkOrderOperations where WorkOrderID = (select WorkOrderID from WorkOrder where WorkOrderNumber = @Workorder or WorkOrderNumber = (select WorkOrderNumber from  WorkOrder  where WorkOrderID =  (select WorkOrderID from WorkOrderSerialNos where SerialNumber = @Workorder)))
                
            and Stage = @stage
            "
        Try
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using Command As New SqlCommand(query, SigmaEmsConn)
                Command.Parameters.AddWithValue("@Workorder", WorkorderNumber)
                Command.Parameters.AddWithValue("@stage", stage)

                Using reader As SqlDataReader = Command.ExecuteReader()
                    While reader.Read()
                        GetWorkorderoperationid = reader("WorkOrderOperationID")
                    End While
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Enter in fetching Workorder operations" & ex.Message)
        End Try
        Return GetWorkorderoperationid
    End Function


    Public Function GetRejectionflowOperator(SerialNumber As String, Wipstage As String) As List(Of String)
        Dim operatorID As New List(Of String)


        Dim query As String = "Declare @Rejectioncount as Int = (SELECT COUNT(*) FROM TblRejectionFlow WHERE SerialNumber = @serialNumber AND Stage = @wipstage)

                                If @Rejectioncount >0 
                                Begin
	                                SELECT top 1 OutOperator,OutDateTime FROM TblRejectionFlow WHERE SerialNumber = @serialNumber AND Stage = @wipstage
                                End "

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@serialNumber", SerialNumber)
            cmd.Parameters.AddWithValue("@wipstage", Wipstage)

            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            Using reader As SqlDataReader = cmd.ExecuteReader
                While reader.Read()
                    operatorID.Add(reader("OutOperator"))
                    operatorID.Add(reader("OutDateTime"))

                End While
            End Using
        End Using

        Return operatorID
    End Function

    Public Function GetIonicstageoutOperatordetails(Workorderoperationid As Integer) As String
        Dim operatorID As String = ""

        Dim query As String = "Declare @count as int = (select COUNT(*) from   WorkOrderOpSerialNbs where WorkOrderOperationID = @Workorderoperationid)
                                If @count>0
                                Begin
	                                select top 1 Operator from   WorkOrderOpSerialNbs where WorkOrderOperationID = @Workorderoperationid
                                End
                              "
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Workorderoperationid", Workorderoperationid)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader
                While reader.Read()
                    operatorID = reader("Operator")
                End While
            End Using
        End Using
        Return operatorID
    End Function

    Public Function appendRejectionflowSerialNb(ByVal woOpId As Long, ByVal slNb As String, Currentusername As String, ByVal passFail As String, ByVal remarks As String, Outdatetime As DateTime) As Integer
        Dim sqlStr As String = "eSig_AppendRejectionflowWorkOrderOpSerialNb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        cmd.Parameters.AddWithValue("@Operator", Currentusername)
        cmd.Parameters.AddWithValue("@PassFail", passFail)
        cmd.Parameters.AddWithValue("@Remarks", remarks)
        cmd.Parameters.AddWithValue("@OutDatetime", Outdatetime)
        appendRejectionflowSerialNb = cmd.ExecuteScalar()
    End Function


    Public Function appendbacthstageoutSlnb(ByVal woOpId As Long, ByVal slNb As String, Currentusername As String, ByVal passFail As String, ByVal remarks As String) As Integer
        Dim sqlStr As String = "eSig_AppendWorkOrderOpSerialNb"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderOperationID", woOpId)
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        cmd.Parameters.AddWithValue("@Operator", Currentusername)
        cmd.Parameters.AddWithValue("@PassFail", passFail)
        cmd.Parameters.AddWithValue("@Remarks", remarks)
        appendbacthstageoutSlnb = cmd.ExecuteScalar()
    End Function

    Public Function isRejectionflowCompletedforstage(serialnumber As String, wipstage As String) As Integer
        Dim query As String = "SELECT COUNT(*) FROM TblRejectionFlow WHERE SerialNumber = @serialNumber AND Stage = @wipstage"
        Dim result As Integer = 0

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@serialNumber", serialnumber)
            cmd.Parameters.AddWithValue("@wipstage", wipstage)

            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            result = Convert.ToInt32(cmd.ExecuteScalar())
        End Using

        Return result
    End Function

    Public Function GetAdetalMarryValidationDetails(CustomerSerialNumber As String, Producttype As String) As List(Of String)

        Dim validationdetails As New List(Of String)

        Dim query As String = "
                            select D.ProductCode,D.ProductType,D.ProductRevision from WorkOrderOpSerialNbs A
                            inner join WorkOrderOpSerialNbSubAssemblies B on A.WorkOrderOpSerialNbID = B.WorkOrderOpSerialNbID
                            inner join WorkOrderSerialNos C on A.SerialNumber = C.SerialNumber
                            inner join WorkOrder D  on C.WorkOrderID = D.WorkOrderID
                            where SubAssemblySerialNb = '" + CustomerSerialNumber + "' and D.ProductType = '" + Producttype + "'"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    validationdetails.Add(reader("ProductCode"))
                    validationdetails.Add(reader("ProductRevision"))
                End While
            End Using

        End Using
        Return validationdetails
    End Function

    Public Function GetECNNumberForWO(workordernumber As String) As String

        Dim ecnNumber As String = ""

        Dim query As String = "select t_cdf_odno as ECNNumber From ttisfc001101   where t_pdno = '" + workordernumber + "'"

        Using cmd As New SqlCommand(query, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    ecnNumber = reader("ECNNumber")
                End While
            End Using
        End Using
        Return ecnNumber
    End Function

    Public Sub GetBakingWorkorderdetails()
        Dim Cmd As New SqlCommand("eSig_GetBakingWorkorderDetails", SigmaEmsConn)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.StoredProcedure
        Cmd.ExecuteNonQuery()
    End Sub

    Public Sub GetBakingPartNumberdetails(Workordernumber As String, workorderid As String)

        Dim query As String = "eSig_GetBakingPartNumberDetails"

        Dim cmd As New SqlCommand(query, SigmaEmsConn)
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        cmd.Parameters.AddWithValue("@Workordernumber", Workordernumber)
        cmd.Parameters.AddWithValue("@WorkOrderID", workorderid)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()

    End Sub



    Public Function Bulkstageoutstages() As List(Of String)

        Dim stages As New List(Of String)

        Dim sqlStr As String = "Select distinct  BulkStageoutstages from MasterList where BulkStageoutstages is not null"
        ' If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text

        Using reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                stages.Add(reader("BulkStageoutstages"))
            End While
        End Using
        Return stages
    End Function


    Public Sub SaveSmartorqueData(SerialNumber As String, HousingPN As String, creatTime As DateTime, State As String, Alarm As String, Group As Integer, Position As Integer,
                                    LockingAngle As Integer, ScrewINAngleUp As Integer, ScrewInAngle As Integer, ScrewINAngleLow As Integer, TorqueUp As Double, Torque As Double,
                                    TorqueLow As Double, Unit As String, TightenAngleUp As Integer, TightenAngle As Integer, TightenAngleLow As Integer,
                                    Station As Integer, LockTime As Integer, EmployeeID As String, ScrewBitNumber As String, ScrewPartNumber As String)

        Dim query As String = "Insert into [SmartTorqueData]([SerialNumber],[HousingPN],[CreateTime],[State],[Alarm],[Group],[Position],[LockingAngle],[ScrewInAngleUp],[ScrewInAngle],[ScrewInAngleLow],[TorqueUp]
                              ,[Torque]
                              ,[TorqueLow]
                              ,[Unit]
                              ,[TightenAngleUp]
                              ,[TightenAngle]
                              ,[TightenAngleLow]
                              ,[Station]
                              ,[LockTime]
                              ,[EmployeeID]
                              ,[ScrewBitNumber]
                              ,[ScrewPartNumber]) Values 
	                          (@SerialNumber,@HousingPN,@CreateTime,@State,@Alarm,@Group,@Position,@LockingAngle,@ScrewInAngleUp,@ScrewInAngle,@ScrewInAngleLow,@TorqueUp,
	                          @Torque,@TorqueLow,@Unit,@TightenAngleUp,@TightenAngle,@TightenAngleLow,@Station,@LockTime,@EmployeeID,@ScrewBitNumber,@ScrewPartNumber 
	                          )"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()
            cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
            cmd.Parameters.AddWithValue("@HousingPN", HousingPN)
            cmd.Parameters.AddWithValue("@CreateTime", creatTime)
            cmd.Parameters.AddWithValue("@State", State)
            cmd.Parameters.AddWithValue("@Alarm", Alarm)
            cmd.Parameters.AddWithValue("@Group", Group)
            cmd.Parameters.AddWithValue("@Position", Position)
            cmd.Parameters.AddWithValue("@LockingAngle", LockingAngle)
            cmd.Parameters.AddWithValue("@ScrewInAngleUp", ScrewINAngleUp)
            cmd.Parameters.AddWithValue("@ScrewInAngle", ScrewInAngle)
            cmd.Parameters.AddWithValue("@ScrewInAngleLow", ScrewINAngleLow)
            cmd.Parameters.AddWithValue("@TorqueUp", TorqueUp)
            cmd.Parameters.AddWithValue("@Torque", Torque)
            cmd.Parameters.AddWithValue("@TorqueLow", Torque)
            cmd.Parameters.AddWithValue("@Unit", Unit)
            cmd.Parameters.AddWithValue("@TightenAngleUp", TightenAngleUp)
            cmd.Parameters.AddWithValue("@TightenAngle", TightenAngle)
            cmd.Parameters.AddWithValue("@TightenAngleLow", TightenAngleLow)
            cmd.Parameters.AddWithValue("@Station", Station)
            cmd.Parameters.AddWithValue("@LockTime", LockTime)
            cmd.Parameters.AddWithValue("@EmployeeID", EmployeeID)
            cmd.Parameters.AddWithValue("@ScrewBitNumber", ScrewBitNumber)
            cmd.Parameters.AddWithValue("@ScrewPartNumber", ScrewPartNumber)

            cmd.ExecuteNonQuery()

        End Using

    End Sub

    Public Function issmarttorqueexists(serialnumber As String, HousingCPN As String, LockingAngle As Integer, Position As Integer) As Integer
        Dim sqlStr As String = "select COUNT(*) from [SmartTorqueData] where  [SerialNumber] =@serialnumber and HousingPn = @HousingCpn and LockingAngle = @LockingAngle and Position = @Position"
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.Parameters.AddWithValue("@serialnumber", serialnumber)
        cmd.Parameters.AddWithValue("@HousingCpn", HousingCPN)
        cmd.Parameters.AddWithValue("@LockingAngle", LockingAngle)
        cmd.Parameters.AddWithValue("@Position", Position)

        cmd.CommandType = CommandType.Text

        issmarttorqueexists = CLng(cmd.ExecuteScalar)
        Return issmarttorqueexists
    End Function



    Public Function GetCurrentShiftYeildforStgeandWO(workordernumber As String, stage As String, shift As String)
        Dim Yeild As Integer

        Dim query As String = "select 

                SUM(TestedQty) as Testedqty,SUM(FirstPassQty) as FirstPassqty,

                SUM(FirstPassQty)/SUM(TestedQty)*100 as YeildPercentage

                from (SELECT   A.WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty,COUNT(case when RejectCount =0 then 1 else 0 End) as FirstPassQty,'ShiftA' as Shift
                FROM    WorkOrderOpSerialNbs_Temp A
                inner join WorkOrderOperations B on A.WorkOrderOperationID = B.WorkOrderOperationID
                inner join WorkOrder C on B.WorkOrderID = C.WorkOrderID
                WHERE   OriginalOutDateTime BETWEEN Dateadd(hour,6,Cast(Cast(GETDATE() as date) as datetime)) AND   Dateadd(hour,14,Cast(Cast(GETDATE() as date) as datetime))
                and C.WorkOrderNumber =  @Workordernumber
                and Stage = @Stage
                GROUP BY A.WorkOrderOperationID

                union all

                SELECT   A.WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty,COUNT(case when RejectCount =0 then 1 else 0 End) as FirstPassQty,'ShiftB' as Shift
                FROM    WorkOrderOpSerialNbs_Temp A
                inner join WorkOrderOperations B on A.WorkOrderOperationID = B.WorkOrderOperationID
                inner join WorkOrder C on B.WorkOrderID = C.WorkOrderID
                WHERE   OriginalOutDateTime BETWEEN Dateadd(hour,14,Cast(Cast(GETDATE() as date) as datetime)) AND   Dateadd(hour,22,Cast(Cast(GETDATE() as date) as datetime))
                and C.WorkOrderNumber =  @Workordernumber
                and Stage = @Stage
                GROUP BY A.WorkOrderOperationID

                union all

                SELECT   A.WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty,COUNT(case when RejectCount =0 then 1 else 0 End) as FirstPassQty,'ShiftC' as Shift
                FROM    WorkOrderOpSerialNbs_Temp A
                inner join WorkOrderOperations B on A.WorkOrderOperationID = B.WorkOrderOperationID
                inner join WorkOrder C on B.WorkOrderID = C.WorkOrderID
                WHERE   OriginalOutDateTime BETWEEN Dateadd(hour,22,Cast(Cast(GETDATE() as date) as datetime)) AND   Dateadd(hour,30,Cast(Cast(GETDATE() as date) as datetime))
                and C.WorkOrderNumber =  @Workordernumber
                and Stage = @Stage

                GROUP BY A.WorkOrderOperationID ) as A where Shift=  @Shift
     "

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@Workordernumber", workordernumber)
            cmd.Parameters.AddWithValue("@Stage", stage)
            cmd.Parameters.AddWithValue("@Shift", shift)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    If Not IsDBNull(reader("YeildPercentage")) Then
                        Yeild = Convert.ToInt32(reader("YeildPercentage"))
                    Else
                        Yeild = -1 ' Or another default value
                    End If
                End While
            End Using

        End Using
        Return Yeild
    End Function

    Public Function getworderopserialNumberforstage(serialnumber As String, stage As String)
        Dim woopsnbid As Integer = -1
        Dim query As String = "
                        select C.WorkOrderOpSerialNbID from WorkOrder A
                        inner join WorkOrderOperations B on A.WorkOrderID = B.WorkOrderID
                        inner join WorkOrderOpSerialNbs C on B.WorkOrderOperationID = C.WorkOrderOperationID

                        where C.SerialNumber =  @serialnumber and CONCAT(B.OperationSequenceNumber,'-',Stage) = @stage"


        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@serialnumber", serialnumber)
            cmd.Parameters.AddWithValue("@stage", stage)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()

                    If Not IsDBNull(reader("WorkOrderOpSerialNbID")) Then
                        woopsnbid = reader("WorkOrderOpSerialNbID")
                    End If
                End While
            End Using
        End Using
        Return woopsnbid

    End Function


    Public Sub deletesubassemblysnb(woopsnbid As Integer)

        If woopsnbid > 0 Then

            Dim query As String = " Delete from  WorkOrderOpSerialNbSubAssemblies where WorkOrderOpSerialNbID = @woopsnbid"

            Using cmd As New SqlCommand(query, SigmaEmsConn)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.Parameters.AddWithValue("@woopsnbid", woopsnbid)
                cmd.ExecuteNonQuery()
            End Using

        End If

    End Sub


    Public Function IsInspectiondonebyuser(serialnumber As String, Username As String)

        Dim isinspectiondone As Integer = 0

        Dim query As String = "
                            select Count(*) from WorkOrder A
                                                    inner join WorkOrderOperations B on A.WorkOrderID = B.WorkOrderID
                                                    inner join WorkOrderOpSerialNbs C on B.WorkOrderOperationID = C.WorkOrderOperationID
                            where C.SerialNumber =  @SerialNumber and Stage like '%Inspection%' and C.Operator = @username"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@username", Username)
            cmd.Parameters.AddWithValue("@SerialNumber", serialnumber)
            Dim result = cmd.ExecuteScalar()
            If result IsNot Nothing Then isinspectiondone = Convert.ToInt32(result)
        End Using

        Return isinspectiondone
    End Function

    Public Function getstencilupdates() As DataTable
        Dim query As String = "select distinct    ProductCode,ProductDescription as Description,Project from Products A
                                inner join Operation B   on A.ProductID = B.ProductID
                                where A.ProductCode not in (select ProductCode From Tbl_SigStencilMasterList) and Stage in ('AOI TOP','AOI BOTTOM')"

        Dim dt As New DataTable()

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            Using adapter As New SqlDataAdapter(cmd)
                adapter.Fill(dt)
            End Using

        End Using

        Return dt
    End Function

    Public Function IsFGhaveshortages(PartNumber As List(Of String)) As List(Of String)

        Dim FGlist As New List(Of String)

        Dim query As String = " 
                    WITH bom AS 
                    (SELECT t_mitm[FG_0], t_mitm[FG_1], t_sitm, t_qana, t_pono, t_seqn, t_cwar, t_indt, t_exdt,
                    1 AS BOMLevel
                    FROM  lnproddb.dbo.ttibom010101 AS bm
                    WHERE (TRIM(t_mitm) in (@FGITem))
                    AND (t_indt < CURRENT_TIMESTAMP) 
                    AND (t_exdt = '1970-01-01' OR t_exdt > CURRENT_TIMESTAMP)
                    AND (t_qana > 0)
                    UNION ALL

                    SELECT 
                    case when ba.t_sitm = bb.t_mitm then ba.FG_0 else bb.t_mitm end as [FG],
                    bb.t_mitm, bb.t_sitm, bb.t_qana, bb.t_pono, bb.t_seqn, bb.t_cwar, bb.t_indt, bb.t_exdt, ba.BOMLevel + 1 AS BOMLevel

                    FROM bom AS ba 
                    INNER JOIN [lnproddb].dbo.ttibom010101 AS bb ON ba.t_sitm = bb.t_mitm
                    WHERE (bb.t_exdt = '1970-01-01' OR bb.t_exdt > CURRENT_TIMESTAMP) AND (bb.t_indt < CURRENT_TIMESTAMP) AND (bb.t_qana > 0)
                    ),
                    cte2  as (
                    SELECT 
                    a.[FG Item No],a.[Child Item] 
                    FROM
                    (
                    SELECT
                    TRIM(FG_0) AS [FG Item No], TRIM(FG_1) AS [FG and Sub Assy Item No], TRIM(t_sitm) AS [Child Item], t_pono [BOM Position], 
                    t_seqn AS Sequance, t_qana AS TempQty, t_cwar [Warehouse], bom_1.t_indt [Effective Date], t_exdt [Expiry Date],
                    CASE 
                    when (A.t_kitm = 1  and A.t_subc = 1) THEN t_qana 
                    WHEN A.t_kitm = 1 THEN 0 
                    ELSE t_qana END AS [Bom Qty]
                    FROM 
                    bom AS bom_1 
                    INNER JOIN [lnproddb].dbo.ttcibd001101  A ON bom_1.FG_1 = A.t_item
                    )
                    AS a
                    left join lnproddb.dbo.ttdipu001101 d on a.[Child Item] = trim(d.t_item)
                    left join lnproddb.dbo.ttdipu010101 k on trim(d.t_item) = trim(k.t_item)  and  d.t_otbp =  k.t_otbp and k.t_exdt > CURRENT_TIMESTAMP
                    left join lnproddb.dbo.ttdipu001101 l on trim(d.t_item) = TRIM(l.t_item) and  d.t_otbp = l.t_otbp
                    left join lnproddb.dbo.ttccom100101 i on d.t_otbp = i.t_bpid
                    left join lnproddb.dbo.twhwmd400101 j on a.[Child Item] = trim(j.t_item)
                    left join lnproddb.dbo.ttcmcs060101 h on d.t_cmnf = h.t_cmnf ,
                    lnproddb.dbo.ttcibd001101 b,
                    lnproddb.dbo.ttcibd001101 c
                    left join lnproddb.dbo.ttcmcs023101 ItmGrp on c.t_citg = ItmGrp.t_citg,
                    lnproddb.dbo.ttcibd001101 e

                    where 
                    a.[FG Item No] = trim(b.t_item) and a.[Child Item]= trim(c.t_item) and trim(a.[FG and Sub Assy Item No]) = trim(e.t_item) 
                    and a.[Bom Qty] > 0),
                    cte1 as(
                    select trim(t_item) as Item,t_dsca as Description,
                    case 
	                    when t_kitm =1 then 'Purchased' 
	                    when t_kitm =2 then 'Manufactured' 
	                    when t_kitm =3 then 'Generic' 
	                    when t_kitm =4 then 'Cost' 
	                    when t_kitm =5 then 'Service' 
	                    when t_kitm =6 then 'Subcontracted Service' 
	                    when t_kitm =7 then 'Purchased' 
                    End as Itemtype from  lnproddb.dbo.ttcibd001101)

                    ,cte as(select 
                    trim(t_item) as Item,

                    SUm(t_qhnd) as [Qty On Hand],
                    SUM(t_qblk) as [Erm On Hold],

                    SUm(case when t_cwar= 'EWP' then  t_qall else 0 end) as [Qty Allocated],

                    SUm(t_qhnd) - SUm(case when t_cwar= 'EWP' then  t_qall else 0 end) as [ON Hand Stock]

                    from    lnproddb.dbo.twhwmd215101 where  t_cwar  in ('ERM','EWP','EDC','ECM') 
                    group by trim(t_item) )

                    select Count(*)  from cte1 inner join cte on cte1.Item = cte.Item
                    and cte1.Item in 
                    (select [Child Item] from cte2 where [FG Item No] in (@FGITem)) and [ON Hand Stock] <0 "


        Using cmd As New SqlCommand(query, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()

            For Each Item In PartNumber
                cmd.Parameters.Clear() ' Clear previous parameters
                cmd.Parameters.AddWithValue("@FGITem", Item) ' Update parameter value dynamically

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar()) ' Ensure correct type conversion

                If count = 0 Then
                    FGlist.Add(Item)
                End If
            Next

        End Using
        Return FGlist
    End Function
    Public Function getoperationIdForAOperation(productid As Integer, operation As String) As Integer
        Dim cmd As New SqlCommand
        cmd.CommandText = "select operationid from operation where productid=@productid and convert(nvarchar,OperationSequenceNumber) + '-' + Stage = @operation"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        cmd.Parameters.AddWithValue("@operation", operation)
        Dim oplist As New List(Of Integer)
        Return cmd.ExecuteScalar
    End Function

    Public Function getPalletConfigForAStage(opid As Integer) As Dictionary(Of Integer, List(Of String))
        Try
            Dim cmd As New SqlCommand
            cmd.CommandText = "select OrderOfScan  FROM [SigmaEms].[dbo].[OperationPalletConfig] where OperationID=@OperationID group by OrderOfScan"
            cmd.Connection = SigmaEmsConn
            cmd.Parameters.AddWithValue("@operationID", opid)
            Dim oreerofscan As New List(Of Integer)
            Using reader As SqlDataReader = cmd.ExecuteReader
                While reader.Read
                    oreerofscan.Add(reader(0))
                End While
            End Using

            Dim palletConfig As New Dictionary(Of Integer, List(Of String))
            For Each order In oreerofscan
                Dim palletQR As New List(Of String)
                cmd = New SqlCommand
                cmd.Connection = SigmaEmsConn
                cmd.CommandText = "select PalletCode  FROM [SigmaEms].[dbo].[OperationPalletConfig] where OperationID=@OperationID and OrderOfScan=@OrderOfScan and [EffectiveUseForProduction]=1"
                cmd.Parameters.AddWithValue("@operationID", opid)
                cmd.Parameters.AddWithValue("@OrderOfScan", order)
                Using reader As SqlDataReader = cmd.ExecuteReader
                    While reader.Read
                        palletQR.Add(reader(0))
                    End While
                End Using
                palletConfig.Add(order, palletQR)
            Next
            Return palletConfig
        Catch ex As Exception
            Return New Dictionary(Of Integer, List(Of String))
        End Try

    End Function

    Public Function getPalletConfigForAStageAfterStageIn(woOpSlNbIdAfterStageIn As Integer) As Dictionary(Of Integer, String)
        Dim palletConfig As New Dictionary(Of Integer, String)
        Dim cmd As New SqlCommand
        cmd.CommandText = "select distinct * from (SELECT distinct [ParameterName]
                          ,[ParameterValue]
                      FROM [SigmaEms].[dbo].[WorkOrderOpSerialNbParameters] where WorkOrderOpSerialNbID=@WorkOrderOpSerialNbID and parameterName like 'PalletQR%'
                      union all
                      SELECT distinct [ParameterName]
                          ,[ParameterValue]
                      FROM [SigmaEms].[dbo].RejectionFlowOpSerialNbParameters where WorkOrderOpSerialNbID=@WorkOrderOpSerialNbID and parameterName like 'PalletQR%') as A"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbIdAfterStageIn)

        Using reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read
                Dim key As Integer = CInt(reader(0).ToString.Replace("PalletQR", ""))
                If Not palletConfig.ContainsKey(key) And reader(1).ToString() <> "" Then
                    palletConfig.Add(key, reader(1).ToString())
                End If
            End While
        End Using

        Return palletConfig
    End Function
    Public Sub DeletePalletConfigForAStageAfterStageIn(woOpSlNbIdAfterStageIn As Integer)
        Dim palletConfig As New Dictionary(Of Integer, String)
        Dim cmd As New SqlCommand
        cmd.CommandText = "delete [SigmaEms].[dbo].[WorkOrderOpSerialNbParameters] where WorkOrderOpSerialNbID=@WorkOrderOpSerialNbID and parameterName like 'PalletQR%'"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", woOpSlNbIdAfterStageIn)
        cmd.ExecuteNonQuery()
    End Sub
    Public Sub UpdateCycleCountForAPallet(OperationId As String)
        Dim sqlStr As String = " UPDATE [SigmaEms].[dbo].[OperationPalletConfig] SET CycleCompletedCount=Isnull(CycleCompletedCount,0)+1 where OperationId=@OperationId"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@OperationId", OperationId)
        cmd.ExecuteNonQuery()
    End Sub


    Public Function GetpanelnumberforsSN(serialnumber As String)
        Dim Panelnumber As String = ""
        Dim query As String = "select LinkedPanelNumber from WorkOrderSerialNos where SerialNumber = @SerialNumber"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@SerialNumber", serialnumber)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    If Not IsDBNull(reader("LinkedPanelNumber")) Then
                        Panelnumber = reader("LinkedPanelNumber")
                    End If
                End While
            End Using
        End Using

        Return Panelnumber

    End Function

    Public Function GetMaxUniqueGroupID() As Integer

        Dim maxGroupID As Integer = 0 ' Default value if no records exist

        Dim query As String = "SELECT MAX([UniqueGroupID]) FROM [SigmaEms].[dbo].[LinkCleaningSerialNumbers]"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            Try
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Dim result As Object = cmd.ExecuteScalar()

                ' Check if result is not NULL
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    maxGroupID = Convert.ToInt32(result)
                End If
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally

            End Try
        End Using


        Return maxGroupID
    End Function


    Public Function GetCleaningSerialNumbers(ByVal SerialNumber As String, ByVal Stage As String) As List(Of String)
        Dim serialNumbers As New List(Of String)()

        Dim query As String = "SELECT DISTINCT SerialNumber FROM [SigmaEms].[dbo].[LinkCleaningSerialNumbers] " &
                                  "WHERE UniqueGroupID = (SELECT top 1 UniqueGroupID FROM [SigmaEms].[dbo].[LinkCleaningSerialNumbers] " &
                                  "WHERE upper(SerialNumber) = @SerialNumber AND Stage = @Stage  order by UpdateTime desc)"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber.ToUpper())
            cmd.Parameters.AddWithValue("@Stage", Stage)

            Try
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        serialNumbers.Add(reader("SerialNumber").ToString())
                    End While
                End Using
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally

            End Try
        End Using

        Return serialNumbers
    End Function


    Public Sub SaveCleaningSerialNumber(ByVal SerialNumber As String, ByVal Stage As String, ByVal Username As String, groupid As Integer)

        Dim query As String = "INSERT INTO [SigmaEms].[dbo].[LinkCleaningSerialNumbers] " &
                                  "([SerialNumber], [Stage], [UpdateTime], [Username],[UniqueGroupID]) " &
                                  "VALUES (@SerialNumber, @Stage, GETDATE(), @Username,@UniqueGroupID);"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
            cmd.Parameters.AddWithValue("@Stage", Stage)
            cmd.Parameters.AddWithValue("@Username", Username)
            cmd.Parameters.AddWithValue("@UniqueGroupID", groupid)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Try

                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally

            End Try
        End Using
    End Sub

    Public Function getinitoparentserialnumber(serialnumber As String)
        Dim parentserialnumber As String = ""
        Dim query As String = "
                        SELECT  WorkOrderOpSerialNbs.SerialNumber AS ParentSerialNumber
                        FROM    WorkOrder INNER JOIN
                                 WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                 WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                 WorkOrderOpSerialNbSubAssemblies ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbSubAssemblies.WorkOrderOpSerialNbID
                        WHERE	(WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb = @DeviceCode) and SubAssemblyProductCode = 'Customer Serial No.' and CHARINDEX('CLIP',ProductDescription) <1"


        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@DeviceCode", serialnumber)


            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()

                    If Not IsDBNull(reader("ParentSerialNumber")) Then
                        parentserialnumber = reader("ParentSerialNumber")
                    End If
                End While
            End Using
        End Using
        Return parentserialnumber
    End Function
    Public Function CheckProductQualityApproved(ByVal prdid As Long) As Long
        Dim sqlStr As String = "SELECT ProductID
                                FROM Products
                                WHERE (ProductID = '" & prdid & "') AND (LEN(QualityApproval) > 0)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try

            CheckProductQualityApproved = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            CheckProductQualityApproved = -1
        End Try
    End Function
    Public Function CheckProductQualityApprovedECN(ByVal prdid As Long) As String
        Dim sqlStr As String = "SELECT ECNQualityApproval
                                FROM Products
                                WHERE (ProductID = '" & prdid & "') AND (LEN(ECNQualityApproval) > 0)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try

            CheckProductQualityApprovedECN = cmd.ExecuteScalar
        Catch ex As Exception
            CheckProductQualityApprovedECN = ""
        End Try
    End Function

    Public Function CheckProductQualityApprovedESC(ByVal prdid As Long) As String
        Dim sqlStr As String = "SELECT ESCQualityApproval
                                FROM Products
                                WHERE (ProductID = '" & prdid & "') AND (LEN(ESCQualityApproval) > 0)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try

            CheckProductQualityApprovedESC = cmd.ExecuteScalar
        Catch ex As Exception
            CheckProductQualityApprovedESC = ""
        End Try
    End Function



    Public Function CheckProductQualityApprovedRafel(ByVal prdid As Long) As String
        Dim sqlStr As String = "SELECT ProductQualityApproval
                                FROM Products
                                WHERE (ProductID = '" & prdid & "') AND (LEN(ProductQualityApproval) > 0)"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try

            CheckProductQualityApprovedRafel = cmd.ExecuteScalar
        Catch ex As Exception
            CheckProductQualityApprovedRafel = ""
        End Try
    End Function



    ''validate panel numbers
    Public Sub clearBuyoffpanels(workordernumber As String)

        Dim sqlstr As String = "update WorkOrder set BuyoffPanelNumbers = NULL where WorkOrderNumber = @workordernumber"
        Using cmd As New SqlCommand(sqlstr, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Public Sub updateBuyoffPanelnumbers(workordernumber As String, panelnumber As String)

        Dim query As String = "update workorder set BuyoffPanelNumbers = case when BuyoffPanelNumbers is null then @panelnumber else Concat(BuyoffPanelNumbers,',',@panelnumber) End where workordernumber = @workordernumber"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
            cmd.Parameters.AddWithValue("@panelnumber", panelnumber)

            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Public Function getRandomPanelNumber(workordernumber As String)

        Dim panelnumber As Integer = 0

        Dim sqlstr As String = "select Top 1 LinkedPanelNumber from WorkOrderSerialNos where WorkOrderID  in (select WorkOrderID from WorkOrder where WorkOrderNumber = @workordernumber)
                                and PanelNumber not in (select * from string_split((select BuyoffPanelNumbers from WorkOrder where WorkOrderNumber = @workordernumber) ,','))
                                Order by NEWID()
                               "

        Using cmd As New SqlCommand(sqlstr, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@workordernumber", workordernumber)

            Using reader As SqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    If Not IsDBNull(reader("LinkedPanelNumber")) Then
                        panelnumber = reader("LinkedPanelNumber")
                    End If
                End While
            End Using
        End Using
        Return panelnumber

    End Function


    Public Function getNbBoardsallocatedPerPanel(ByVal panelnumber As String) As Long
        Dim sqlStr As String = "SELECT count(*) FROM WorkOrderSerialNos WHERE  PanelNumber = '" & panelnumber & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Try
            getNbBoardsallocatedPerPanel = CLng(cmd.ExecuteScalar)
        Catch ex As Exception
            getNbBoardsallocatedPerPanel = -1
        End Try
    End Function

    Public Function getworkorderdata(workordernumber As String, Optional workorderid As Integer = 0, Optional serialnumber As String = "") As List(Of String)

        Dim woData As New List(Of String)

        Dim query As String = "select WorkOrderNumber,WorkOrderQty,ProductCode,ProductDescription,Workorderid,ECNNumber,WorkOrderDate from workorder where WorkOrderNumber = @workordernumber OR Workorderid = @workorderid
                                or Workorderid = (select WorkOrderID from WorkOrderSerialNos where SerialNumber = @serialnumber)"
        Try
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
                cmd.Parameters.AddWithValue("@workorderid", If(String.IsNullOrEmpty(workorderid), DBNull.Value, workorderid))
                cmd.Parameters.AddWithValue("@serialnumber", If(String.IsNullOrEmpty(serialnumber), DBNull.Value, serialnumber))


                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read
                        woData.Add(If(IsDBNull(reader("WorkOrderNumber")), String.Empty, reader("WorkOrderNumber").ToString()))
                        woData.Add(If(IsDBNull(reader("WorkOrderQty")), String.Empty, reader("WorkOrderQty").ToString()))
                        woData.Add(If(IsDBNull(reader("ProductCode")), String.Empty, reader("ProductCode").ToString()))
                        woData.Add(If(IsDBNull(reader("ProductDescription")), String.Empty, reader("ProductDescription").ToString()))
                        woData.Add(If(IsDBNull(reader("Workorderid")), String.Empty, reader("Workorderid").ToString()))
                        woData.Add(If(IsDBNull(reader("ECNNumber")), String.Empty, reader("ECNNumber").ToString()))
                        woData.Add(If(IsDBNull(reader("WorkOrderDate")), String.Empty, reader("WorkOrderDate").ToString()))


                    End While
                End Using

            End Using
        Catch ex As Exception

        End Try

        Return woData
    End Function

    Public Sub insertintoPQE(workordernumber As String, Optional ecnnumber As String = "")

        If workordernumber <> "" Then
            Dim query As String = "insert into PQEFileApproval(WorkorderNumber,ECNNumber)values(@WorkorderNumber,@ecnnumber)"

            Using cmd As New SqlCommand(query, SigmaEmsConn)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.Parameters.AddWithValue("@WorkorderNumber", workordernumber)
                cmd.Parameters.AddWithValue("@ecnnumber", ecnnumber)
                cmd.ExecuteNonQuery()
            End Using
        End If

    End Sub


    Public Function getBuyoffPanelCount(workordernumber As String)

        Dim count As Integer = 0

        Dim query As String = "Select Count(*) from string_split((Select BuyoffPanelNumbers from WorkOrder where WorkOrderNumber =@workordernumber) ,',')"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            Try
                cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Dim result As Object = cmd.ExecuteScalar()

                ' Check if result is not NULL
                If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                    count = Convert.ToInt32(result)
                End If
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally

            End Try
        End Using
        Return count
    End Function

    Public Function getserailnumberforwoid(WoID As Integer) As String
        Dim sqlStr As String = "select Max(Serialnumber) from WorkOrderSerialNos where WorkOrderID = '" & WoID & "'"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getserailnumberforwoid = cmd.ExecuteScalar
    End Function

    Public Sub AutoPanellinkforSN(woid As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "update WorkOrderSerialNos set LinkedPanelNumber=PanelNumber where WorkOrderID=@woid "
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@woid", woid)
        Cmd.ExecuteNonQuery()
    End Sub
    Public Sub appendPpReelChangeAdvane(ByVal runId As Long)
        Dim sqlStr As String = "eSig_PpAppendAdvanceReelChange"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@RunID", runId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetRejectionFlowOpslnbId(serialNumber As String, minmax As String, stage As String) As Long
        Try
            Using dbCommand As New SqlCommand("SELECT CASE WHEN " + minmax + "(WorkOrderOpSerialNbID) IS NULL THEN -1 ELSE " + minmax + "(WorkOrderOpSerialNbID) END  AS RejectionFlowId
                                               FROM TblRejectionFlow
                                               WHERE  SUBSTRING(Stage,CHARINDEX('-',Stage)+1,50) = @Stage AND (SerialNumber = @SerialNumber) ", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
                dbCommand.Parameters.AddWithValue("@Stage", stage)


                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToInt64(dbCommand.ExecuteScalar())

            End Using

        Catch ex As Exception
            WriteException(ex.Message)
        End Try

        Return 0
    End Function
    Public Function getsubassyID(parentslnb As String, wrongslnb As String) As Integer
        Dim cmd As New SqlCommand
        cmd.CommandText = "select WoOpSlNbSubAssyID from WorkOrderOpSerialNbSubAssemblies
where WorkOrderOpSerialNbID in
(select distinct WorkOrderOpSerialNbID from WorkOrderOpSerialNbs where SerialNumber = @parentslnb)
and SubAssemblySerialNb=@wrongslnb"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@parentslnb", parentslnb)
        cmd.Parameters.AddWithValue("@wrongslnb", wrongslnb)
        Dim oplist As New List(Of Integer)
        Return cmd.ExecuteScalar
    End Function
    Public Sub changemarry(newslnb As String, id As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "update WorkOrderOpSerialNbSubAssemblies set SubAssemblySerialNb=@newslnb where WoOpSlNbSubAssyID=@id "
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@id", id)
        Cmd.Parameters.AddWithValue("@newslnb", newslnb)
        Cmd.ExecuteNonQuery()
    End Sub

    Public Function isAutoLinkenabled(Workorderid As Integer) As Boolean
        Dim sqlStr As String = "select SerialNumber from WorkOrderSerialNos where WorkOrderID = @WorkOrderID and LinkedPanelNumber is null"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@WorkOrderID", Workorderid)
        Try
            Dim slnb As String = cmd.ExecuteScalar
            If slnb = "" Then
                isAutoLinkenabled = True
            Else
                isAutoLinkenabled = False
            End If
        Catch ex As Exception
            isAutoLinkenabled = False
        End Try
    End Function

    Public Function GetID1CustomerSN(serialnumber As String)
        Dim CustomerSn As String = ""
        Dim query As String = "select  top 1 LinkedAsSubAssy from Tbl_StageLabelPrint where SerialNumber = @SerialNumber and len(LinkedAsSubAssy)>1"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@SerialNumber", serialnumber)

            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    If Not IsDBNull(reader("LinkedAsSubAssy")) Then
                        CustomerSn = reader("LinkedAsSubAssy")
                    End If
                End While
            End Using
        End Using

        Return CustomerSn

    End Function

    Public Sub UpdateRejectionparameter(workorderopsnbid As Integer, stage As String, SerialNumber As String)
        Dim sqlStr As String = "UpdateRejectionParametersforSerialnumber"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", workorderopsnbid)
        cmd.Parameters.AddWithValue("@Stage", stage)
        cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)

        cmd.ExecuteNonQuery()
    End Sub

    Public Function getproductchemistry(productid As Long) As String
        Dim cmd As New SqlCommand
        cmd.CommandText = "select Chemestry from products where productid=@productid"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@productid", productid)
        Return cmd.ExecuteScalar
    End Function

    Public Function getlinkedserialnumbers() As Dictionary(Of String, Tuple(Of String, String, DateTime))

        Dim dictionary As New Dictionary(Of String, Tuple(Of String, String, DateTime))()

        Dim query As String = "SELECT  [SerialNumber],[updatedate],WorkOrderOpSerialNbID,originaloutdatime
                                FROM [SigmaEms].[dbo].[LinedSerialNumberdata] "

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()

                While reader.Read()

                    Dim SerialNumber As String = reader("SerialNumber")
                    Dim updateDate As String = reader("updatedate")
                    Dim WorkOrderOpSerialNbID As String = reader("WorkOrderOpSerialNbID")
                    Dim originaloutdatetime As DateTime = Convert.ToDateTime(reader("originaloutdatime"))

                    If Not dictionary.ContainsKey(SerialNumber) Then
                        dictionary.Add(SerialNumber, Tuple.Create(updateDate, WorkOrderOpSerialNbID, originaloutdatetime))
                    End If

                End While

            End Using

        End Using
        Return dictionary
    End Function


    Public Function iscleaningserailnumberavailable(serialnumber As String, stage As String) As Integer
        Dim isavailable As Integer = 0

        Dim query As String = "select count(*) From LinkCleaningSerialNumbers where SerialNumber = @SerialNumber and Stage = @Stage"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@SerialNumber", serialnumber)
            cmd.Parameters.AddWithValue("@Stage", stage)

            isavailable = Convert.ToInt32(cmd.ExecuteScalar())
        End Using

        Return isavailable

    End Function


    Public Function CheckWorkorderStatus(Workordernumber As String) As Integer
        Using Cmd As New SqlCommand
            Cmd.CommandText = "
            SELECT 
                CASE 
                    WHEN COUNT(*) = 0 THEN 0 
                    WHEN SUM(CASE WHEN IsApproved = 1 THEN 1 ELSE 0 END) > 0 THEN 2 
                    ELSE 1 
                END
            FROM [SigmaEms].[dbo].[PQEFileApproval]
            WHERE [WorkorderNumber] = @WorkorderNumber"
            Cmd.Connection = SigmaEmsConn
            Cmd.CommandType = CommandType.Text
            Cmd.Parameters.AddWithValue("@WorkorderNumber", Workordernumber)

            Return Convert.ToInt32(Cmd.ExecuteScalar())
        End Using
    End Function


    Public Function isFPIApprovedforECNworkroder(workordernumber As String) As Integer
        Dim query As String = "select count(*) from PQEFileApproval where IsApproved = 1 and WorkorderNumber =  @WorkorderNumber"

        Dim isApproved As Integer = 0

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@WorkorderNumber", workordernumber)

            isApproved = Convert.ToInt32(cmd.ExecuteScalar())

        End Using
        Return isApproved
    End Function


    Public Function IsCleaningSerialNumberLinked(serialnumber As String, stage As String) As Integer

        Dim snbcount As Integer = 0

        Dim query As String = "select count(*) from LinkCleaningSerialNumbers where SerialNumber = @SerialNumber and Stage = @Stage"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.Parameters.AddWithValue("@SerialNumber", serialnumber)
            cmd.Parameters.AddWithValue("@Stage", stage)

            snbcount = Convert.ToInt32(cmd.ExecuteScalar())

        End Using
        Return snbcount
    End Function


    Public Sub Removeuser(EMPID As String)

        Dim sqlstr As String = "
                                DELETE FROM Login WHERE UserName LIKE '%' + @EMPID;
                                DELETE FROM LoginNames WHERE UserLoginName LIKE '%' + @EMPID;
                                DELETE FROM LoginPermissions WHERE UserLoginName LIKE '%' + @EMPID;
                            "

        Using cmd As New SqlCommand(sqlstr, SigmaEmsConn)
            Try
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.Parameters.AddWithValue("@EMPID", EMPID)
                cmd.ExecuteNonQuery()
                MessageBox.Show(EMPID & " User Removed", "", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception

            End Try
        End Using

    End Sub

    Public Function GetWorkorderoperationidlist(workorderid As Integer) As List(Of Integer)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT [WorkOrderOperationID] FROM [SigmaEms].[dbo].[WorkOrderOperations] where WorkOrderID=@workorderid and stage is not null order by WorkOrderOperationID"
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@workorderid", workorderid)
        Dim plist As New List(Of Integer)
        Using reader = cmd.ExecuteReader
            While reader.Read
                plist.Add(reader(0))
            End While
        End Using
        Return plist
    End Function


    Public Function getopslnbidforslnb(slnb As String) As List(Of Integer)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT  [WorkOrderOpSerialNbID] FROM [SigmaEms].[dbo].[WorkOrderOpSerialNbs] where SerialNumber = @slnb order by WorkOrderOpSerialNbID "
        cmd.Connection = SigmaEmsConn
        cmd.Parameters.AddWithValue("@slnb", slnb)
        Dim plist As New List(Of Integer)
        Using reader = cmd.ExecuteReader
            While reader.Read
                plist.Add(reader(0))
            End While
        End Using
        Return plist
    End Function

    Public Sub UpdatePassword(WorkOrderOpSerialNbID As Integer, WorkOrderOperationID As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "Update [SigmaEms].[dbo].[WorkOrderOpSerialNbs] set WorkOrderOperationID=@WorkOrderOperationID  where WorkOrderOpSerialNbID=@WorkOrderOpSerialNbID"
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@WorkOrderOpSerialNbID", WorkOrderOpSerialNbID)
        Cmd.Parameters.AddWithValue("@WorkOrderOperationID", WorkOrderOperationID)
        Cmd.Connection = SigmaEmsConn
        Cmd.ExecuteNonQuery()
    End Sub

    Public Sub ApproveTraceability(ApprovedBY As String, traceabilitynumber As Integer)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "update PP_Run set QuallityApprovedDate = @QuallityApprovedDate where TraceabilityNumber = @TraceabilityNumber"
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@QuallityApprovedDate", ApprovedBY)
        Cmd.Parameters.AddWithValue("@TraceabilityNumber", traceabilitynumber)
        Cmd.Connection = SigmaEmsConn
        Cmd.ExecuteNonQuery()
    End Sub


    Public Function Getworkordercountforproductcode(productcode As String) As DataTable

        Dim dt As New DataTable

        Dim query As String = " select WorkOrderNumber,WorkOrderDate,WorkOrderQty,ProductID,ProductCode,ProductDescription from WorkOrder where ProductCode = @ProductCode Order by WorkOrderDate"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductCode", productcode)

            cmd.CommandType = CommandType.Text
            Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
            sda.Fill(dt)

        End Using

        Return dt

    End Function


    Public Function Getyeilddetailsforworkorder(Fromdate As DateTime, workordernumber As String) As DataTable
        Dim dt As New DataTable
        Dim query As String = "SELECT 	WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber,c.Stage,
		                        SUM(c.TotalTestedQty) AS StageOutQty, SUM(c.TotalFirstPassQty) AS FirstPassQty,
		                        SUM(c.TotalTestedQty) - SUM(c.TotalFirstPassQty) AS Defectives, 
                                1e0 * SUM(c.TotalFirstPassQty) / SUM(c.TotalTestedQty) AS FirstPassYield,
                                SUM(c.TotalFinalPassQty) AS FinalPassQty,
                                1e0 * SUM(c.TotalFinalPassQty) / SUM(c.TotalTestedQty) AS FinalYield

                        FROM WorkOrder

                        INNER JOIN
	                        (
	                        SELECT WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage,
			                        WorkOrderOperations.StageGroup, SUM(a.TestedQty) AS TotalTestedQty, 
			                        COALESCE(SUM(b.FirstPassQty), 0) AS TotalFirstPassQty, COALESCE(SUM(b1.FinalPassQty), 0) AS TotalFinalPassQty

	                        FROM WorkOrderOperations

	                        INNER JOIN
		                        (
		                        SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty
		                        FROM    WorkOrderOpSerialNbs
		                        WHERE   OriginalOutDateTime BETWEEN @FromDate AND @ToDate
		                        GROUP BY WorkOrderOperationID
		                        ) AS a
		                        ON WorkOrderOperations.WorkOrderOperationID = a.WorkOrderOperationID

	                        LEFT OUTER JOIN
		                        (
		                        SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS FirstPassQty
		                        FROM    WorkOrderOpSerialNbs
		                        WHERE   (RejectCount = 0) AND (OriginalOutDateTime BETWEEN @FromDate AND @ToDate)
		                        and SerialNumber not in (select SerialNumber from WorkOrderSerialNos where WorkOrderID = (
		                        select WorkOrderID from WorkOrder where WorkOrderNumber = @workordernumber) and WipStage   like '%(Scrap)%')
		                        GROUP BY WorkOrderOperationID
		                        ) AS b
		                        ON WorkOrderOperations.WorkOrderOperationID = b.WorkOrderOperationID
		
	                        LEFT OUTER JOIN
		                        (
		                        SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS FinalPassQty
		                        FROM    WorkOrderOpSerialNbs
		                        WHERE   (PassFail = 'P') AND (OriginalOutDateTime BETWEEN @FromDate AND @ToDate)
		                        and SerialNumber not in (select SerialNumber from WorkOrderSerialNos where WorkOrderID = (
                        select WorkOrderID from WorkOrder where WorkOrderNumber = @workordernumber) and WipStage   like '%(Scrap)%')
		                        GROUP BY WorkOrderOperationID
		                        ) AS b1
		                        ON WorkOrderOperations.WorkOrderOperationID = b1.WorkOrderOperationID

	                        GROUP BY WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage, 
			                        WorkOrderOperations.StageGroup
	                        ) AS c

                        ON WorkOrder.WorkOrderID = c.WorkOrderID

                        GROUP BY WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage,Workorder.Line

                        HAVING    workorder.WorkOrderNumber  = @workordernumber and 

                        (c.Stage in ('AOI TOP','AOI BOT','FPT TOP','FPT BOTTOM','ICT','FUNCTIONAL TEST','HI POT TEST','FINAL VISUAL INSPECTION','AXI SMT & PTH'))"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@FromDate", Fromdate)
            cmd.Parameters.AddWithValue("@ToDate", DateTime.Now)
            cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
            Try
                Dim da As SqlDataAdapter = New SqlDataAdapter(cmd)
                da.Fill(dt)
            Catch ex As Exception

            End Try
        End Using

        Return dt
    End Function

    Public Function IsProductUnderVAlidation(ProductID As Long) As Boolean
        Using dbCommand As New SqlCommand("SELECT IsUnderValidation
                                           FROM Products
                                           WHERE (ProductID = @ProductID)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@ProductID", ProductID)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Try
                IsProductUnderVAlidation = Convert.ToBoolean(dbCommand.ExecuteScalar())
            Catch ex As Exception
                IsProductUnderVAlidation = False
            End Try

        End Using
    End Function

    Public Function GetWoCountByPrefix(prefix As String) As Integer
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT Count(*)
  FROM [SigmaEms].[dbo].[WorkOrder] where WorkOrderNumber like '" + prefix + "%'"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text

        GetWoCountByPrefix = Cmd.ExecuteScalar()

    End Function


    Public Function CheckConcessionforworkorder(workordernumber As String) As String
        Using Cmd As New SqlCommand("select top 1 ConcessionNumber from CentumEms.dbo.TblConcessionNote where ConcessionNumber is not null and WorkOrderNo_Qty LIKE '%' + @workordernumber + '%'", SigmaEmsConn)
            Cmd.CommandType = CommandType.Text
            Cmd.Parameters.AddWithValue("@workordernumber", workordernumber)

            Using reader As SqlDataReader = Cmd.ExecuteReader()
                If reader.Read() Then
                    Return If(Convert.IsDBNull(reader("ConcessionNumber")), String.Empty, reader("ConcessionNumber").ToString())
                Else
                    Return String.Empty  ' or Nothing based on your preference
                End If
            End Using
        End Using
    End Function

    Public Function getdatetimeforcleaningserialnumber(serialnumber, stage) As List(Of String)

        Dim datetimelist As New List(Of String)

        Dim query As String = "select distinct  format(Convert(date,UpdateTime),'MM/dd/yyyy') as snbdate,FORMAT(CONVERT(datetime, '2025-06-13 15:57:26.533'), 'hh:mm:ss tt') AS FormattedTime
        from LinkCleaningSerialNumbers where serialnumber = @serialnumber and Stage = @Stage"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@serialnumber", serialnumber)
            cmd.Parameters.AddWithValue("@Stage", stage)

            Using reader As SqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    datetimelist.Add(reader("snbdate").ToString())
                    datetimelist.Add(reader("FormattedTime").ToString())
                End While

            End Using
        End Using
        Return datetimelist
    End Function


    Public Function pmschedulesmachinenames() As List(Of String)

        Dim machinenamelist As New List(Of String)

        Dim query As String = "select distinct upper(MachineParameterName) as MachineParameterName from PMMachineSchedule where MachineParameterName is not null"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            Using reader As SqlDataReader = cmd.ExecuteReader()

                While reader.Read()

                    machinenamelist.Add(reader("MachineParameterName").ToString())
                End While

            End Using

        End Using

        Return machinenamelist
    End Function



    Public Function getcleaningboardcleaningcount() As Integer

        Dim cleaningboardcount As Integer = 0

        Dim query As String = "select  count(distinct UniqueGroupID) from LinkCleaningSerialNumbers where CONVERT(date,UpdateTime) = convert(Date,getdate())"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            Try
                cleaningboardcount = cmd.ExecuteScalar()

            Catch ex As Exception
                cleaningboardcount = 0
            End Try

        End Using
        Return cleaningboardcount
    End Function


    'Public Function Update(serialnumber, stage) As List(Of String)
    '    Dim datetimelist As New List(Of String)
    '    Dim query As String = "select distinct  format(Convert(date,UpdateTime),'MM/dd/yyyy') as snbdate,FORMAT(CONVERT(datetime, '2025-06-13 15:57:26.533'), 'hh:mm:ss tt') AS FormattedTime
    '    from LinkCleaningSerialNumbers where serialnumber = @serialnumber and Stage = @Stage"

    '    Using cmd As New SqlCommand(query, SigmaEmsConn)
    '        cmd.Parameters.AddWithValue("@serialnumber", serialnumber)
    '        cmd.Parameters.AddWithValue("@Stage", stage)

    '        Using reader As SqlDataReader = cmd.ExecuteReader()

    '            While reader.Read()
    '                datetimelist.Add(reader("snbdate").ToString())
    '                datetimelist.Add(reader("FormattedTime").ToString())
    '            End While

    '        End Using
    '    End Using
    '    Return datetimelist
    'End Function
    Public Sub InsertInitoLogs(ByVal Log As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "INSERT INTO [SigmaEms].[dbo].[Tbl_InitoIWRTestLogs]([QRData]) VALUES(@Log)"
        Cmd.CommandType = CommandType.Text
        Cmd.Connection = SigmaEmsConn
        Cmd.Parameters.AddWithValue("@Log", Log)
        Cmd.ExecuteNonQuery()
    End Sub

    ''' <summary>
    ''' Saves one or more Inito query rows - station stage, serial number, result, and the set
    ''' number they belong to (the MB serial for an assembly set, "" for a lone serial) - to
    ''' InitoQuri_SerialNumber. Standalone capture: it stages nothing out, moves no WIP stage and
    ''' touches no QR log.
    ''' ONE TRANSACTION on purpose. A part-written set of five is worse than none at all: it reads
    ''' exactly like a complete unit, so the missing boards are never noticed.
    ''' Returns False with errMsg set on failure. Unlike the advisory helpers here this does NOT
    ''' swallow its exception: the operator pressed a Save button, so a failure has to reach them
    ''' rather than leaving them believing the record was written.
    ''' </summary>
    Public Function SaveInitoQuriSerialNumbers(ByVal serialNumbers As List(Of String), ByVal stages As String,
                                               ByVal results As String, ByVal setSerialNumber As String,
                                               ByRef errMsg As String) As Boolean
        errMsg = ""
        If serialNumbers Is Nothing OrElse serialNumbers.Count = 0 Then
            errMsg = "There are no serial numbers to save."
            Return False
        End If

        Dim tx As SqlTransaction = Nothing
        Try
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            tx = SigmaEmsConn.BeginTransaction()

            ' One timestamp for the whole save, read from the SERVER, so every row this click writes
            ' carries the same UpdatedDate and a five-row set reads as a single event rather than
            ' five arrivals milliseconds apart. Server time rather than the PC's: shop-floor clocks
            ' drift, and a station a day out would file rows under the wrong date undetectably.
            Dim savedAt As DateTime
            Using nowCmd As New SqlCommand("SELECT GETDATE()", SigmaEmsConn, tx)
                nowCmd.CommandType = CommandType.Text
                savedAt = CDate(nowCmd.ExecuteScalar())
            End Using

            ' An assembly set must read as one unit with one result. A set can be completed across
            ' two saves (scan three now, two later), so the rows written earlier are brought onto
            ' this save's result - otherwise the set would carry two different results and no reader
            ' could tell which one applies to the unit.
            If Not String.IsNullOrEmpty(setSerialNumber) Then
                Using upd As New SqlCommand(
                    "UPDATE [SigmaEms].[dbo].[InitoQuri_SerialNumber] " &
                    "SET Results = @Results, UpdatedDate = @UpdatedDate " &
                    "WHERE SetSerialNumber = @SetSerialNumber", SigmaEmsConn, tx)
                    upd.CommandType = CommandType.Text
                    upd.Parameters.AddWithValue("@Results", results)
                    upd.Parameters.AddWithValue("@UpdatedDate", savedAt)
                    upd.Parameters.AddWithValue("@SetSerialNumber", setSerialNumber)
                    upd.ExecuteNonQuery()
                End Using
            End If

            Dim sqlStr As String =
                "INSERT INTO [SigmaEms].[dbo].[InitoQuri_SerialNumber] " &
                "(SerialNumber, Stages, Results, SetSerialNumber, UpdatedDate) " &
                "VALUES (@SerialNumber, @Stages, @Results, @SetSerialNumber, @UpdatedDate)"
            For Each serialNumber As String In serialNumbers
                Using cmd As New SqlCommand(sqlStr, SigmaEmsConn, tx)
                    cmd.CommandType = CommandType.Text
                    cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
                    cmd.Parameters.AddWithValue("@Stages", stages)
                    cmd.Parameters.AddWithValue("@Results", results)
                    cmd.Parameters.AddWithValue("@UpdatedDate", savedAt)
                    If String.IsNullOrEmpty(setSerialNumber) Then
                        cmd.Parameters.AddWithValue("@SetSerialNumber", DBNull.Value)
                    Else
                        cmd.Parameters.AddWithValue("@SetSerialNumber", setSerialNumber)
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            Next

            tx.Commit()
            Return True
        Catch ex As Exception
            Try
                If tx IsNot Nothing Then tx.Rollback()
            Catch rollbackEx As Exception
                WriteException(rollbackEx.Message)
            End Try
            errMsg = ex.Message
            WriteException(ex.Message)
            Return False
        End Try
    End Function

    ''' <summary>
    ''' The serials already saved under one set number (the MB serial), oldest first, and via
    ''' existingResult the result those rows carry. An EMPTY list means the MB has no set yet -
    ''' which is how the caller tells a brand-new set from one being resumed.
    ''' On error it returns an empty list rather than throwing; the caller then treats the set as
    ''' new, and the save's own error handling is what reports a genuinely broken connection.
    ''' </summary>
    ''' <summary>
    ''' True when this serial number already has a row in InitoQuri_SerialNumber - the duplicate-scan
    ''' check, table-wide, regardless of station or set.
    ''' Returns False on error rather than blocking: a transient DB fault must not stop a scan, and
    ''' the save's own error handling is what reports a genuinely broken connection. Same direction
    ''' as the AOI traceability gate - only a definite answer refuses anything.
    ''' </summary>
    Public Function InitoQuriSerialExists(ByVal serialNumber As String) As Boolean
        If String.IsNullOrEmpty(serialNumber) Then Return False
        Try
            Dim sqlStr As String =
                "SELECT CASE WHEN EXISTS (SELECT 1 FROM [SigmaEms].[dbo].[InitoQuri_SerialNumber] " &
                "WHERE SerialNumber = @SerialNumber) THEN 1 ELSE 0 END"
            Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
                cmd.CommandType = CommandType.Text
                cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Return CInt(cmd.ExecuteScalar()) = 1
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
            Return False
        End Try
    End Function

    Public Function GetInitoQuriSetSerials(ByVal setSerialNumber As String,
                                           ByRef existingResult As String) As List(Of String)
        Dim serials As New List(Of String)
        existingResult = ""
        Try
            Dim sqlStr As String =
                "SELECT SerialNumber, Results FROM [SigmaEms].[dbo].[InitoQuri_SerialNumber] " &
                "WHERE SetSerialNumber = @SetSerialNumber ORDER BY ID"
            Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
                cmd.CommandType = CommandType.Text
                cmd.Parameters.AddWithValue("@SetSerialNumber", setSerialNumber)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        If Not rdr.IsDBNull(0) Then serials.Add(rdr.GetString(0))
                        If Not rdr.IsDBNull(1) Then existingResult = rdr.GetString(1)
                    End While
                End Using
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
        End Try
        Return serials
    End Function

    ''' <summary>
    ''' Removes a just-inserted Inito QR log row. The log is written before the stage-out, so when the
    ''' scan then fails to process (missing pre-EOL record, wrong stage, blocked board, unexpected
    ''' error) the row must be rolled back - otherwise UK_QRData makes every rescan a "DUPLICATE SCAN"
    ''' and the board can never be processed again.
    ''' </summary>
    ''' <summary>
    ''' All DISTINCT parent serials a sub-assembly serial is married to, newest marriage first,
    ''' optionally restricted to one SubAssemblyProductCode role. Unlike
    ''' Report_Parent_Serial_Number_For_Sub_Assembly_Serial_Number (no TOP, no ORDER BY - so
    ''' ExecuteScalar picks an arbitrary row), this lets the caller SEE when a sub-assembly is married
    ''' to more than one board and refuse to guess. Production really does contain such rows.
    ''' </summary>
    Public Function GetParentSerialsForSubAssembly(ByVal subAssySerialNb As String, Optional ByVal role As String = "") As List(Of String)
        Dim parents As New List(Of String)
        Dim sqlStr As String =
            "SELECT w.SerialNumber, MAX(s.WoOpSlNbSubAssyID) AS LatestId " &
            "FROM WorkOrderOpSerialNbSubAssemblies s " &
            "INNER JOIN WorkOrderOpSerialNbs w ON w.WorkOrderOpSerialNbID = s.WorkOrderOpSerialNbID " &
            "WHERE s.SubAssemblySerialNb = @sn AND (@role = '' OR s.SubAssemblyProductCode = @role) " &
            "GROUP BY w.SerialNumber ORDER BY LatestId DESC"
        Try
            Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@sn", subAssySerialNb)
                cmd.Parameters.AddWithValue("@role", If(role, ""))
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        If Not IsDBNull(rdr(0)) Then parents.Add(rdr.GetString(0))
                    End While
                End Using
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
        End Try
        Return parents
    End Function

    Public Sub DeleteInitoLog(ByVal Log As String)
        Using cmd As New SqlCommand("DELETE FROM [SigmaEms].[dbo].[Tbl_InitoIWRTestLogs] WHERE QRData = @Log", SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@Log", Log)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function IsLatestPassInitoNG(componentId As String, station As String) As Boolean?

        Dim qr As String = GetLatestInitoQr(componentId, station)
        If qr Is Nothing Then Return Nothing

        Return qr.ToUpper().Contains(",PASS,")

    End Function
    Public Function GetLatestQrByTokenAndStation(componentId As String, station As String) As String

        Return GetLatestInitoQr(componentId, station)

    End Function
    Public Function GetLatestQrByToken(token As String) As String

        Return GetLatestInitoQr(token, "")

    End Function

    ''' <summary>
    ''' Newest Tbl_InitoIWRTestLogs row whose QRData contains @token (and @station, when given).
    ''' A leading-wildcard LIKE can't seek, and the optimizer's default plan was a parallel full scan
    ''' plus sort - ~3.3 s CPU on EVERY call, hit or miss (top CPU consumer on CTMDB, Oct-2026).
    ''' Walking IX_InitoIWRTestLogs_EventStamp (covers QRData) backwards serially stops at the first
    ''' match, so a board scanned recently costs a few dozen reads. Fixed parameter sizes keep one
    ''' cached plan instead of one per input length (AddWithValue sizes nvarchar to the value).
    ''' </summary>
    Private Function GetLatestInitoQr(token As String, station As String) As String

        ' No token means nothing to look up (previously a missing-parameter SqlException).
        If token Is Nothing Then Return Nothing

        Using cmd As New SqlCommand("
            SELECT TOP 1 QRData
            FROM Tbl_InitoIWRTestLogs WITH (INDEX(IX_InitoIWRTestLogs_EventStamp))
            WHERE QRData LIKE '%' + @token + '%'
              AND (@station = '' OR QRData LIKE '%' + @station + '%')
            ORDER BY EventStamp DESC
            OPTION (MAXDOP 1)", SigmaEmsConn)

            cmd.Parameters.Add("@token", SqlDbType.NVarChar, 1000).Value = token
            cmd.Parameters.Add("@station", SqlDbType.NVarChar, 100).Value = If(station, "")

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return Nothing

            Return result.ToString()
        End Using

    End Function

    Public Function iscomponentlocationavailable(productid As Integer) As Integer

        Dim query As String = "
                        select  count(replace(Item,' ','')) from (SELECT fs.Item FROM Operation pb

			                        CROSS APPLY 

		                        dbo.FUNC_string_split(pb.ComponetsList, ';') fs

                        WHERE (ProductID = @productid)) a"


        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            cmd.Parameters.AddWithValue("@productid", productid)

            iscomponentlocationavailable = cmd.ExecuteScalar()

        End Using

    End Function


    Public Function isBackendtraceAvailable(Productid As Integer, stage As String) As Boolean

        Dim backendtraceavailable As Boolean = True

        'Dim query As String = "select Count(*) from WorkOrderBackEndTrace WO
        '                        Cross Apply
        '                          dbo.FUNC_string_split(Wo.CompLocation, ';') fs
        '                        where WorkOrderID =  @WOID and fs.Item in(
        '                        select  replace(Item,' ','') as Componentlocationlist from WorkOrderOperations A

        '                        Cross Apply
        '                          dbo.FUNC_string_split(A.ComponentList, ';') fs

        '                        where WorkOrderID = @WOID and Stage = @Stage) and (IgaReceiptNumber is null or LotNumber is null or ManufacturerPartNo is null  or ManufacturerDateCode is null)"


        Dim query As String = "select count(*) from WorkOrderBackEndTrace
                where ComponentPartNb in (select distinct ComponentPartNb from ProductBom where ProductID in 
                (select ProductID from WorkOrder where WorkOrderID = @WOID)
                and ',' + REPLACE(REPLACE(OperationName, ', ', ','), ' ,', ',') + ',' LIKE '%,' + LTRIM(RTRIM(@Stage)) + ',%'
                ) and WorkOrderID = @WOID  and (IgaReceiptNumber is null or LotNumber is null or ManufacturerPartNo is null 
or ManufacturerDateCode is null or LoadedQty is null)"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            cmd.Parameters.AddWithValue("@WOID", Productid)
            cmd.Parameters.AddWithValue("@Stage", stage)
            Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If result > 0 Then
                backendtraceavailable = False
            Else
                backendtraceavailable = True
            End If

        End Using

        Return backendtraceavailable
    End Function


    Public Sub appendNewBackEndBom(ByVal prdId As Long, ByVal WoID As Long)
        Dim cmd As New SqlCommand("esig_CreateNewBackentrace", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@ProductID", prdId)
        cmd.Parameters.AddWithValue("@WorkOrderID", WoID)
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub LinkBackendTraceforSlnb(Serialnumber As String, Stage As String, WoID As Integer)
        Dim cmd As New SqlCommand("esig_LinkNewBackendTraceForSerialNumber", SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@serialNumber", Serialnumber)
        cmd.Parameters.AddWithValue("@Stage", Stage)
        cmd.Parameters.AddWithValue("@WOID", WoID)

        cmd.ExecuteNonQuery()

    End Sub


    Public Function HasUnscannedReelSlot(workorderid As Integer, cpn As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM WorkOrderBackEndTrace
                WHERE WorkOrderID = @WOID AND ComponentPartNb = @CPN
                  AND IgaReceiptNumber IS NULL AND LotNumber IS NULL
                  AND ManufacturerPartNo IS NULL AND ManufacturerDateCode IS NULL
                  AND LoadedQty IS NULL"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", workorderid)
            cmd.Parameters.AddWithValue("@CPN", If(cpn, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    Public Function GetBackendMountStagesForWorkOrder(workorderid As Integer) As Dictionary(Of String, String)
        Dim stages As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Using cmd As New SqlCommand("SELECT DISTINCT LTRIM(RTRIM(b.ComponentPartNb)) AS Cpn, LTRIM(RTRIM(b.OperationName)) AS Stage
                                     FROM ProductBom b
                                     WHERE b.ProductID = (SELECT ProductID FROM WorkOrder WHERE WorkOrderID = @WOID)
                                       AND ISNULL(LTRIM(RTRIM(b.OperationName)), '') <> ''", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", workorderid)
            Try
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim cpn As String = rdr("Cpn").ToString()
                        Dim stage As String = rdr("Stage").ToString()
                        If stages.ContainsKey(cpn) Then
                            If Not stages(cpn).Contains(stage) Then stages(cpn) &= ", " & stage
                        Else
                            stages(cpn) = stage
                        End If
                    End While
                End Using
            Catch ex As Exception
                Logger.WriteEntry("GetBackendMountStagesForWorkOrder failed for WorkOrderID " & workorderid & ": " & ex.Message)
            End Try
        End Using
        Return stages
    End Function

    Public Function GetReelConsumptionForWorkOrder(workorderid As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT A.ComponentPartNb,
                   ISNULL(C.LoadedQty,0) AS TotalLoadedQty,
                   ISNULL(COUNT(DISTINCT B.SerialNumber),0) * ISNULL(MAX(A.Quantity),0) AS ConsumedQty,
                   ISNULL(C.LoadedQty,0) - (ISNULL(COUNT(DISTINCT B.SerialNumber),0) * ISNULL(MAX(A.Quantity),0)) AS RemainingQty
            FROM WorkOrderBackEndTrace A
            LEFT JOIN BackendTraceabilityLinkSlnbs B ON A.WorkOrderBackEndPartID = B.WorkOrderBackEndPartID
            INNER JOIN (SELECT ComponentPartNb, SUM(LoadedQty) AS LoadedQty
                        FROM WorkOrderBackEndTrace WHERE WorkOrderID = @WOID
                        GROUP BY ComponentPartNb) C ON A.ComponentPartNb = C.ComponentPartNb
            WHERE A.WorkOrderID = @WOID
            GROUP BY A.ComponentPartNb, C.LoadedQty"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", workorderid)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' ===== Manual backend traceability linking (legacy work orders) =====
    ' Backs FrmBackendTraceManualLink, which repairs work orders built before per-serial
    ' linking existed (Products.BackendTrace off, or ProductBom.OperationName blank, so
    ' esig_LinkNewBackendTraceForSerialNumber could never have written a row).
    ' Invariant enforced by every method below: exactly ONE link per (SerialNumber,
    ' ComponentPartNb). Reassigning a serial UPDATEs its existing row rather than adding a
    ' second one - two rows for one CPN is the multi-date-code defect this repairs.

    Public Function GetWorkOrderIdForWoNumber(woNumber As String) As Integer
        Using cmd As New SqlCommand("SELECT WorkOrderID FROM WorkOrder WHERE WorkOrderNumber = @WO", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WO", If(woNumber, "").Trim())
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return 0
            Return Convert.ToInt32(result)
        End Using
    End Function

    Public Function GetWorkOrderStages(woId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "SELECT WorkOrderOperationID, OperationSequenceNumber, Stage,
                CAST(OperationSequenceNumber AS VARCHAR(10)) + '-' + Stage AS DisplayText
                FROM WorkOrderOperations
                WHERE WorkOrderID = @WOID AND Stage IS NOT NULL AND LTRIM(RTRIM(Stage)) <> ''
                ORDER BY OperationSequenceNumber"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Function GetBackendReelsForWo(woId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT T.WorkOrderBackEndPartID, T.ComponentPartNb, T.SetNo,
                   ISNULL(T.ManufacturerDateCode,'') AS DateCode,
                   ISNULL(T.IgaReceiptNumber,'')     AS GRN,
                   ISNULL(T.LotNumber,'')            AS LotNumber,
                   ISNULL(T.ManufacturerPartNo,'')   AS MPN,
                   T.LoadedQty, T.Quantity AS QtyPerBoard,
                   (SELECT COUNT(*) FROM BackendTraceabilityLinkSlnbs L
                     WHERE L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID) AS LinkedSerials,
                   (SELECT COUNT(*) FROM WorkOrderBackEndTrace X
                     WHERE X.WorkOrderID = T.WorkOrderID AND X.ComponentPartNb = T.ComponentPartNb) AS ReelsForCpn
            FROM WorkOrderBackEndTrace T
            WHERE T.WorkOrderID = @WOID
            ORDER BY T.ComponentPartNb, T.WorkOrderBackEndPartID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' One row per serial on the work order, showing which reel that serial is currently
    ' linked to FOR THIS CPN (blank when not yet linked).
    Public Function GetSerialLinksForCpn(woId As Integer, cpn As String) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT S.SerialNumber,
                   ISNULL(CAST(T.WorkOrderBackEndPartID AS VARCHAR(20)),'') AS LinkedPartID,
                   ISNULL(T.ManufacturerDateCode,'')                        AS LinkedDateCode,
                   ISNULL(T.IgaReceiptNumber,'')                            AS LinkedGRN
            FROM WorkOrderSerialNos S
            LEFT JOIN BackendTraceabilityLinkSlnbs L
                   ON L.SerialNumber = S.SerialNumber
                  AND L.WorkOrderBackEndPartID IN (SELECT WorkOrderBackEndPartID FROM WorkOrderBackEndTrace
                                                    WHERE WorkOrderID = @WOID AND ComponentPartNb = @CPN)
            LEFT JOIN WorkOrderBackEndTrace T ON T.WorkOrderBackEndPartID = L.WorkOrderBackEndPartID
            WHERE S.WorkOrderID = @WOID
            ORDER BY S.SerialNumber"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.Parameters.AddWithValue("@CPN", If(cpn, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Function GetSerialsForWorkOrder(woId As Integer) As List(Of String)
        Dim serials As New List(Of String)
        Using cmd As New SqlCommand("SELECT SerialNumber FROM WorkOrderSerialNos WHERE WorkOrderID = @WOID ORDER BY SerialNumber", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    serials.Add(reader("SerialNumber").ToString())
                End While
            End Using
        End Using
        Return serials
    End Function

    ' A CPN is UNAMBIGUOUS when every reel of it carries the same date code, GRN and lot -
    ' i.e. one reel, or several rows recording the same physical material. Only those can be
    ' auto-linked, because only for those is the answer knowable without asking a human.
    ' A CPN supplied as two or three genuinely different date codes must be scanned per
    ' serial: auto-linking it would assert a date code the reel could not have supplied,
    ' which is worse than no link at all - a wrong specific answer ships, an obviously
    ' missing one gets questioned.
    Private Const UnambiguousCpnHaving As String =
        "HAVING COUNT(DISTINCT ISNULL(ManufacturerDateCode,'') + '|' + ISNULL(IgaReceiptNumber,'') + '|' + ISNULL(LotNumber,'')) = 1"

    ' Step 1 - baseline, UNAMBIGUOUS CPNs ONLY. One link per (serial, CPN) pointing at that
    ' CPN's lowest WorkOrderBackEndPartID. Set-based and idempotent: NOT EXISTS is keyed on
    ' the CPN, not the reel, so re-running only fills gaps and never adds a second reel for a
    ' CPN a serial is already linked to.
    Public Function CreateBaselineBackendLinks(woId As Integer, operationId As Integer) As Integer
        Dim query As String = "
            INSERT INTO BackendTraceabilityLinkSlnbs (WorkOrderBackEndPartID, WorkOrderOperationID, SerialNumber)
            SELECT B.PartID, @OpID, S.SerialNumber
            FROM WorkOrderSerialNos S
            CROSS JOIN (SELECT ComponentPartNb, MIN(WorkOrderBackEndPartID) AS PartID
                        FROM WorkOrderBackEndTrace WHERE WorkOrderID = @WOID
                        GROUP BY ComponentPartNb " & UnambiguousCpnHaving & ") B
            WHERE S.WorkOrderID = @WOID
              AND NOT EXISTS (SELECT 1 FROM BackendTraceabilityLinkSlnbs L
                              INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
                              WHERE L.SerialNumber = S.SerialNumber
                                AND T.WorkOrderID = @WOID
                                AND T.ComponentPartNb = B.ComponentPartNb)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.Parameters.AddWithValue("@OpID", operationId)
            cmd.CommandTimeout = 120
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    ' Per-CPN worklist. Mode tells the operator which parts are done automatically and which
    ' they must scan; SerialsLinked/SerialsTotal is the completeness readout.
    Public Function GetBackendCpnSummaryForWo(woId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT T.ComponentPartNb,
                   COUNT(*) AS Reels,
                   COUNT(DISTINCT ISNULL(T.ManufacturerDateCode,'')) AS DateCodes,
                   CASE WHEN COUNT(DISTINCT ISNULL(T.ManufacturerDateCode,'') + '|' + ISNULL(T.IgaReceiptNumber,'') + '|' + ISNULL(T.LotNumber,'')) = 1
                        THEN 'Automatic' ELSE 'Scan per serial' END AS Mode,
                   -- the reel an Automatic part is armed with by default. For those every
                   -- reel row is the same material, so MIN is a real answer, not a guess.
                   MIN(T.WorkOrderBackEndPartID) AS FirstPartID,
                   MIN(ISNULL(T.ManufacturerDateCode,'')) AS FirstDateCode,
                   (SELECT COUNT(DISTINCT L.SerialNumber) FROM BackendTraceabilityLinkSlnbs L
                     INNER JOIN WorkOrderBackEndTrace X ON L.WorkOrderBackEndPartID = X.WorkOrderBackEndPartID
                     WHERE X.WorkOrderID = T.WorkOrderID AND X.ComponentPartNb = T.ComponentPartNb) AS SerialsLinked,
                   (SELECT COUNT(*) FROM WorkOrderSerialNos S WHERE S.WorkOrderID = T.WorkOrderID) AS SerialsTotal
            FROM WorkOrderBackEndTrace T
            WHERE T.WorkOrderID = @WOID
            GROUP BY T.ComponentPartNb, T.WorkOrderID
            ORDER BY Mode DESC, T.ComponentPartNb"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Reels of one CPN with their consumption. BoardCapacity is how many boards the reel can
    ' physically supply (LoadedQty / QtyPerBoard); NULL when QtyPerBoard is 0 or missing, in
    ' which case the caller treats the reel as uncapped rather than guessing a ceiling.
    Public Function GetBackendReelsForCpn(woId As Integer, cpn As String) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT T.WorkOrderBackEndPartID, T.ComponentPartNb,
                   ISNULL(T.ManufacturerDateCode,'') AS DateCode,
                   ISNULL(T.IgaReceiptNumber,'')     AS GRN,
                   ISNULL(T.LotNumber,'')            AS LotNumber,
                   T.LoadedQty, T.Quantity AS QtyPerBoard,
                   -- CAST to INT deliberately: FLOOR on a decimal returns a decimal, and
                   -- '70.0' fails Integer.TryParse in the form, which would leave the reel
                   -- looking uncapped and silently disable the quantity ceiling.
                   CASE WHEN ISNULL(T.Quantity,0) = 0 THEN NULL
                        ELSE CAST(FLOOR(T.LoadedQty / T.Quantity) AS INT) END AS BoardCapacity,
                   (SELECT COUNT(DISTINCT L.SerialNumber) FROM BackendTraceabilityLinkSlnbs L
                     WHERE L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID) AS BoardsLinked
            FROM WorkOrderBackEndTrace T
            WHERE T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN
            ORDER BY T.WorkOrderBackEndPartID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.Parameters.AddWithValue("@CPN", If(cpn, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' One scanned board, several component part numbers at once - each partId is a reel of a
    ' DIFFERENT CPN. All of it in ONE transaction: a board must not end up linked for some of
    ' its parts and not others because the connection dropped halfway through.
    ' Same update-or-insert-then-dedupe shape as AssignSerialsToReel, so the one-link-per-
    ' (serial, CPN) invariant holds here too.
    Public Function AssignSerialToReels(woId As Integer, operationId As Integer, serial As String,
                                        partIds As List(Of Integer)) As Integer
        If partIds Is Nothing OrElse partIds.Count = 0 Then Return 0
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Dim sql As String = "
            DECLARE @CPN NVARCHAR(200) = (SELECT ComponentPartNb FROM WorkOrderBackEndTrace
                                          WHERE WorkOrderBackEndPartID = @PartID);
            UPDATE L SET L.WorkOrderBackEndPartID = @PartID
            FROM BackendTraceabilityLinkSlnbs L
            INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
            WHERE L.SerialNumber = @Serial AND T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN;

            IF @@ROWCOUNT = 0
                INSERT INTO BackendTraceabilityLinkSlnbs (WorkOrderBackEndPartID, WorkOrderOperationID, SerialNumber)
                VALUES (@PartID, @OpID, @Serial);

            WITH dupes AS (
                SELECT L.BackendTraceId,
                       ROW_NUMBER() OVER (PARTITION BY L.SerialNumber ORDER BY L.BackendTraceId) AS rn
                FROM BackendTraceabilityLinkSlnbs L
                INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
                WHERE L.SerialNumber = @Serial AND T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN)
            DELETE FROM BackendTraceabilityLinkSlnbs
            WHERE BackendTraceId IN (SELECT BackendTraceId FROM dupes WHERE rn > 1);"

        Dim applied As Integer = 0
        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                For Each partId As Integer In partIds
                    Using cmd As New SqlCommand(sql, SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@PartID", partId)
                        cmd.Parameters.AddWithValue("@WOID", woId)
                        cmd.Parameters.AddWithValue("@OpID", operationId)
                        cmd.Parameters.AddWithValue("@Serial", serial)
                        cmd.ExecuteNonQuery()
                    End Using
                    applied += 1
                Next
                tx.Commit()
            Catch ex As Exception
                tx.Rollback()
                Throw
            End Try
        End Using
        Return applied
    End Function

    ' Per-serial completeness: how many of the work order's component part numbers each board
    ' is actually linked to. A board linked to only some of its parts reads as complete
    ' traceability while silently omitting components, so this is what proves a repair is
    ' finished. Ordered worst-first so the incomplete boards surface immediately.
    Public Function GetSerialCompletenessForWo(woId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT S.SerialNumber,
                   (SELECT COUNT(DISTINCT T.ComponentPartNb)
                      FROM BackendTraceabilityLinkSlnbs L
                      INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
                      WHERE T.WorkOrderID = @WOID AND L.SerialNumber = S.SerialNumber) AS PartsLinked,
                   (SELECT COUNT(DISTINCT ComponentPartNb)
                      FROM WorkOrderBackEndTrace WHERE WorkOrderID = @WOID) AS PartsTotal
            FROM WorkOrderSerialNos S
            WHERE S.WorkOrderID = @WOID
            ORDER BY PartsLinked, S.SerialNumber"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.CommandTimeout = 120
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Every reel on the work order with its consumption, in (CPN, PartID) order - PartID
    ' order IS the consumption order, since reels are entered as they are loaded.
    ' One query for the whole work order: the form re-arms every part after every scan, and
    ' doing that per part was a query each time.
    Public Function GetAllReelsWithConsumptionForWo(woId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT T.WorkOrderBackEndPartID, T.ComponentPartNb,
                   ISNULL(T.ManufacturerDateCode,'') AS DateCode,
                   ISNULL(T.IgaReceiptNumber,'')     AS GRN,
                   T.LoadedQty, T.Quantity AS QtyPerBoard,
                   CASE WHEN ISNULL(T.Quantity,0) = 0 THEN NULL
                        ELSE CAST(FLOOR(T.LoadedQty / T.Quantity) AS INT) END AS BoardCapacity,
                   (SELECT COUNT(DISTINCT L.SerialNumber) FROM BackendTraceabilityLinkSlnbs L
                     WHERE L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID) AS BoardsLinked
            FROM WorkOrderBackEndTrace T
            WHERE T.WorkOrderID = @WOID
            ORDER BY T.ComponentPartNb, T.WorkOrderBackEndPartID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.CommandTimeout = 120
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Function IsSerialOnWorkOrder(woId As Integer, serial As String) As Boolean
        Using cmd As New SqlCommand("SELECT COUNT(*) FROM WorkOrderSerialNos WHERE WorkOrderID = @WOID AND SerialNumber = @S", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.Parameters.AddWithValue("@S", If(serial, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    ' Which reel this serial is currently linked to for this CPN - 0 when not linked.
    ' Lets the scan path tell "already on this reel" from "moving off another reel".
    Public Function GetSerialCurrentReelForCpn(woId As Integer, cpn As String, serial As String) As Integer
        Dim query As String = "
            SELECT TOP 1 L.WorkOrderBackEndPartID
            FROM BackendTraceabilityLinkSlnbs L
            INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
            WHERE L.SerialNumber = @S AND T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.Parameters.AddWithValue("@CPN", If(cpn, ""))
            cmd.Parameters.AddWithValue("@S", If(serial, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim r = cmd.ExecuteScalar()
            If r Is Nothing OrElse IsDBNull(r) Then Return 0
            Return Convert.ToInt32(r)
        End Using
    End Function

    ' Clears every link for one CPN on one work order. Used to undo a baseline that was
    ' written against an ambiguous CPN before the scan-driven flow existed.
    Public Function DeleteLinksForCpn(woId As Integer, cpn As String) As Integer
        Dim query As String = "
            DELETE L FROM BackendTraceabilityLinkSlnbs L
            INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
            WHERE T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WOID", woId)
            cmd.Parameters.AddWithValue("@CPN", If(cpn, ""))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return cmd.ExecuteNonQuery()
        End Using
    End Function

    ' Step 2 - move selected serials onto a specific reel. Per serial: UPDATE the existing
    ' link for that CPN if there is one, otherwise INSERT. The trailing DELETE is a
    ' self-heal - if a serial somehow carries more than one link for the CPN, all but the
    ' earliest are removed, so the one-link-per-(serial, CPN) invariant holds afterwards
    ' even on data this screen did not create. All-or-nothing.
    Public Function AssignSerialsToReel(woId As Integer, partId As Integer, operationId As Integer,
                                        serials As List(Of String)) As Integer
        If serials Is Nothing OrElse serials.Count = 0 Then Return 0
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Dim sql As String = "
            DECLARE @CPN NVARCHAR(200) = (SELECT ComponentPartNb FROM WorkOrderBackEndTrace
                                          WHERE WorkOrderBackEndPartID = @PartID);
            UPDATE L SET L.WorkOrderBackEndPartID = @PartID
            FROM BackendTraceabilityLinkSlnbs L
            INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
            WHERE L.SerialNumber = @Serial AND T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN;

            IF @@ROWCOUNT = 0
                INSERT INTO BackendTraceabilityLinkSlnbs (WorkOrderBackEndPartID, WorkOrderOperationID, SerialNumber)
                VALUES (@PartID, @OpID, @Serial);

            WITH dupes AS (
                SELECT L.BackendTraceId,
                       ROW_NUMBER() OVER (PARTITION BY L.SerialNumber ORDER BY L.BackendTraceId) AS rn
                FROM BackendTraceabilityLinkSlnbs L
                INNER JOIN WorkOrderBackEndTrace T ON L.WorkOrderBackEndPartID = T.WorkOrderBackEndPartID
                WHERE L.SerialNumber = @Serial AND T.WorkOrderID = @WOID AND T.ComponentPartNb = @CPN)
            DELETE FROM BackendTraceabilityLinkSlnbs
            WHERE BackendTraceId IN (SELECT BackendTraceId FROM dupes WHERE rn > 1);"

        Dim applied As Integer = 0
        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                For Each serial As String In serials
                    Using cmd As New SqlCommand(sql, SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@PartID", partId)
                        cmd.Parameters.AddWithValue("@WOID", woId)
                        cmd.Parameters.AddWithValue("@OpID", operationId)
                        cmd.Parameters.AddWithValue("@Serial", serial)
                        cmd.ExecuteNonQuery()
                    End Using
                    applied += 1
                Next
                tx.Commit()
            Catch ex As Exception
                tx.Rollback()
                Throw
            End Try
        End Using
        Return applied
    End Function

    Public Function CheckConsumedQty(CPN As String, workorderid As Integer) As Double

        Dim consumedqty As Double = 0

        Dim query As String = "select case when Max(isnull(C.LoadedQty,0))>isnull(count(B.Serialnumber),0)* max(isnull(A.Quantity,0)) then 1 else 0 End as consumedQty   from WorkOrderBackEndTrace A
                        left join BackendTraceabilityLinkSlnbs B on A.WorkOrderBackEndPartID = B.WorkOrderBackEndPartID
                        inner join (select  ComponentPartNb,sum(LoadedQty) as LoadedQty from WorkOrderBackEndTrace where   ComponentPartNb =  @CPN and WorkOrderID = @WOID
                        group by ComponentPartNb) as C on A.ComponentPartNb = C.ComponentPartNb

                        where   A.ComponentPartNb =  @CPN and WorkOrderID =  @Woid"


        Using cmd As New SqlCommand(query, SigmaEmsConn)

            'cmd.Parameters.AddWithValue("@ReceiptNumber", Igareceiptnumber)
            'cmd.Parameters.AddWithValue("@LotNumber", LotNumber)
            cmd.Parameters.AddWithValue("@Woid", workorderid)

            cmd.Parameters.AddWithValue("@CPN", CPN)
            'cmd.Parameters.AddWithValue("@LoadedQty", LoadedQty)
            Try
                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        consumedqty = reader("consumedQty")
                    End While
                End Using

            Catch ex As Exception
                Return consumedqty
            End Try

        End Using

        Return consumedqty
    End Function


    Public Function IsuseNewbackendtraceenabled(ProductID As Long) As Boolean
        Using dbCommand As New SqlCommand("SELECT BackendTrace
                                           FROM Products
                                           WHERE (ProductID = @ProductID)", SigmaEmsConn)

            dbCommand.Parameters.AddWithValue("@ProductID", ProductID)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Try
                IsuseNewbackendtraceenabled = Convert.ToBoolean(dbCommand.ExecuteScalar())
            Catch ex As Exception
                IsuseNewbackendtraceenabled = False
            End Try

        End Using
    End Function

    Public Sub SetWorkOrderBackendTraceEnabled(ByVal workOrderId As Long, ByVal enabled As Boolean)
        Dim cmd As New SqlCommand(
            "UPDATE WorkOrder SET IsBackendTraceEnabled = @Enabled WHERE WorkOrderID = @WoId",
            SigmaEmsConn)
        cmd.Parameters.AddWithValue("@Enabled", enabled)
        cmd.Parameters.AddWithValue("@WoId", workOrderId)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function IsBackendTraceEnabledForWoId(ByVal workOrderId As Long) As Boolean
        Dim cmd As New SqlCommand(
            "SELECT IsBackendTraceEnabled FROM WorkOrder WHERE WorkOrderID = @WoId",
            SigmaEmsConn)
        cmd.Parameters.AddWithValue("@WoId", workOrderId)
        Dim result As Object = cmd.ExecuteScalar()
        If result Is Nothing OrElse IsDBNull(result) Then Return False
        Return Convert.ToBoolean(result)
    End Function

#Region "Serial number suffix by MPN"
    ' Some products carry a letter in the serial number that says which manufacturer's part was
    ' fitted (DN11202-036: sensor 516-027, YAGEO -> "Y", TE -> "T", placed after "4089-":
    ' 1202-036 REVH 4089-Y-2644-01618). The letter is only known once that part's reel is scanned
    ' in Backend Traceability, so serials are released without it and it is put into
    ' WorkOrderSerialNos.SerialNumber when the part's traceability is complete.
    ' FormattedSerialNumber is deliberately left alone: the next release reads its running number
    ' from there (FrmWorkOrder.appendWoSerialNbs), and a letter in it would reset the counter to 00001.
    '
    ' Rules are rows in Tbl_ProgramSpecifics - ProgramName 'FrmBackEndTrace', MethodName
    ' 'SerialSuffixByMpn', SpecificValue = product code (exact match, so "_RW" / " Validation"
    ' variants are not caught), SpecificConditions = 'CPN|MPN', SpecificReturnValue =
    ' 'Letter|yyyy-MM-dd|After'. "After" is the text the letter goes behind ('4089-' gives
    ' '4089-Y-'); left out, the letter goes at the end ('...-01618-Y'). Work orders dated before
    ' the date are never touched. One CPN per product.

    ''' <summary>Rules for a product: columns Cpn, Mpn, Suffix, EffectiveFrom, After. A row that can't be parsed is skipped.</summary>
    Public Function GetSerialSuffixRules(ByVal productCode As String) As DataTable
        Dim rules As New DataTable
        rules.Columns.Add("Cpn", GetType(String))
        rules.Columns.Add("Mpn", GetType(String))
        rules.Columns.Add("Suffix", GetType(String))
        rules.Columns.Add("EffectiveFrom", GetType(Date))
        rules.Columns.Add("After", GetType(String))
        If String.IsNullOrWhiteSpace(productCode) Then Return rules

        Dim raw As New DataTable
        Using cmd As New SqlCommand("SELECT SpecificConditions, SpecificReturnValue FROM Tbl_ProgramSpecifics " &
                                    "WHERE ProgramName = 'FrmBackEndTrace' AND MethodName = 'SerialSuffixByMpn' " &
                                    "AND SpecificValue = @ProductCode", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ProductCode", productCode.Trim())
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(raw)
            End Using
        End Using

        For Each r As DataRow In raw.Rows
            Dim cond() As String = Convert.ToString(r("SpecificConditions")).Split("|"c)
            Dim ret() As String = Convert.ToString(r("SpecificReturnValue")).Split("|"c)
            If cond.Length <> 2 OrElse ret.Length < 2 OrElse ret.Length > 3 Then Continue For
            Dim effectiveFrom As Date
            If Not Date.TryParseExact(ret(1).Trim(), "yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture,
                                      Globalization.DateTimeStyles.None, effectiveFrom) Then Continue For
            If cond(0).Trim() = "" OrElse cond(1).Trim() = "" OrElse ret(0).Trim() = "" Then Continue For
            Dim after As String = If(ret.Length = 3, ret(2).Trim(), "")
            rules.Rows.Add(cond(0).Trim().ToUpperInvariant(), cond(1).Trim().ToUpperInvariant(), ret(0).Trim(), effectiveFrom, after)
        Next
        Return rules
    End Function

    ''' <summary>True when the serial already carries this rule's letter, in the place the rule puts it.</summary>
    Private Shared Function SerialHasSuffixLetter(ByVal serialNb As String, ByVal rule As DataRow) As Boolean
        Dim suffix As String = Convert.ToString(rule("Suffix"))
        Dim after As String = Convert.ToString(rule("After"))
        If after = "" Then Return serialNb.EndsWith("-" & suffix, StringComparison.OrdinalIgnoreCase)
        Return serialNb.IndexOf(after & suffix & "-", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    ' Rules that apply to this work order: its product's rules, less those whose effective date is
    ' after the work order date. Empty table = the work order is not under the suffix rule.
    Private Function GetSerialSuffixRulesForWo(ByVal workOrderId As Long) As DataTable
        Dim productCode As String = ""
        Dim woDate As Date = Date.MinValue
        Using cmd As New SqlCommand("SELECT ProductCode, WorkOrderDate FROM WorkOrder WHERE WorkOrderID = @WoId", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoId", workOrderId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rd As SqlDataReader = cmd.ExecuteReader()
                If rd.Read() Then
                    productCode = Convert.ToString(rd("ProductCode"))
                    If Not IsDBNull(rd("WorkOrderDate")) Then woDate = Convert.ToDateTime(rd("WorkOrderDate"))
                End If
            End Using
        End Using

        Dim rules As DataTable = GetSerialSuffixRules(productCode)
        For i As Integer = rules.Rows.Count - 1 To 0 Step -1
            If woDate.Date < CDate(rules.Rows(i)("EffectiveFrom")).Date Then rules.Rows.RemoveAt(i)
        Next
        Return rules
    End Function

    ''' <summary>
    ''' Checks an MPN about to be saved against a backend-trace row. Returns "" when it may be saved,
    ''' else the reason: the MPN has no suffix rule, or another reel of this part on the same work
    ''' order already carries a different MPN (one work order = one suffix).
    ''' </summary>
    Public Function ValidateSerialSuffixMpn(ByVal workOrderId As Long, ByVal componentPartNb As String, ByVal mpn As String,
                                            Optional ByVal excludeBackEndPartId As Long = 0) As String
        If String.IsNullOrWhiteSpace(componentPartNb) Then Return ""
        Dim cpn As String = componentPartNb.Trim().ToUpperInvariant()
        Dim scannedMpn As String = If(mpn, "").Trim().ToUpperInvariant()

        Dim rules As DataTable = GetSerialSuffixRulesForWo(workOrderId)
        Dim allowed As New List(Of String)
        For Each r As DataRow In rules.Rows
            If Convert.ToString(r("Cpn")) = cpn Then allowed.Add(Convert.ToString(r("Mpn")))
        Next
        If allowed.Count = 0 Then Return ""   ' this part does not drive a serial suffix

        If Not allowed.Contains(scannedMpn) Then
            Return "MPN '" & mpn & "' is not allowed for part " & componentPartNb & " on this product." & vbCrLf &
                   "Allowed MPNs: " & String.Join(", ", allowed.ToArray())
        End If

        Using cmd As New SqlCommand("SELECT DISTINCT UPPER(LTRIM(RTRIM(ManufacturerPartNo))) FROM WorkOrderBackEndTrace " &
                                    "WHERE WorkOrderID = @WoId AND ComponentPartNb = @Cpn " &
                                    "AND WorkOrderBackEndPartID <> @ExcludeId " &
                                    "AND ManufacturerPartNo IS NOT NULL AND LTRIM(RTRIM(ManufacturerPartNo)) <> ''", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoId", workOrderId)
            cmd.Parameters.AddWithValue("@Cpn", componentPartNb.Trim())
            cmd.Parameters.AddWithValue("@ExcludeId", excludeBackEndPartId)
            Using rd As SqlDataReader = cmd.ExecuteReader()
                While rd.Read()
                    Dim existingMpn As String = Convert.ToString(rd(0))
                    If existingMpn <> scannedMpn Then
                        Return "Part " & componentPartNb & " is already loaded on this work order with MPN '" & existingMpn & "'." & vbCrLf &
                               "A second MPN ('" & mpn & "') cannot be used on the same work order."
                    End If
                End While
            End Using
        End Using
        Return ""
    End Function

    ''' <summary>
    ''' Adds the backend-trace row for the suffix part when the work order is under a suffix rule and
    ''' has none. Needed because eSig_CreateBackendTrace leaves out BOM category 'PCB' etc., which is
    ''' how 516-027 is classed.
    ''' </summary>
    Public Sub EnsureSerialSuffixTraceRows(ByVal workOrderId As Long, ByVal productId As Long)
        Dim rules As DataTable = GetSerialSuffixRulesForWo(workOrderId)
        If rules.Rows.Count = 0 Then Exit Sub
        Using cmd As New SqlCommand("INSERT INTO WorkOrderBackEndTrace (WorkOrderID, SetNo, ComponentPartNb, CompDescription, Package, CompLocation, Quantity) " &
                                    "SELECT TOP 1 @WoId, 0, b.ComponentPartNb, b.CompDescription, b.Package, b.CompLocation, b.Quantity " &
                                    "FROM ProductBom b WHERE b.ProductID = @ProductID AND b.ComponentPartNb = @Cpn " &
                                    "AND NOT EXISTS (SELECT 1 FROM WorkOrderBackEndTrace t WHERE t.WorkOrderID = @WoId AND t.ComponentPartNb = @Cpn)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoId", workOrderId)
            cmd.Parameters.AddWithValue("@ProductID", productId)
            cmd.Parameters.AddWithValue("@Cpn", Convert.ToString(rules.Rows(0)("Cpn")))
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Appends the suffix to every serial of the work order once the suffix part's backend
    ''' traceability is complete (every reel row has Receipt, Lot, MPN, Date Code and Loaded Qty).
    ''' Returns the number of serials changed. 0 with an empty message = nothing to do (not under a
    ''' rule, not complete yet, or already done); 0 with a message = complete but the MPNs are wrong.
    ''' Serials that already end in a rule suffix, or already have a stage-out, are left alone.
    ''' </summary>
    Public Function ApplySerialSuffixForWo(ByVal workOrderId As Long, ByRef message As String) As Integer
        message = ""
        Dim rules As DataTable = GetSerialSuffixRulesForWo(workOrderId)
        If rules.Rows.Count = 0 Then Return 0
        Dim cpn As String = Convert.ToString(rules.Rows(0)("Cpn"))

        Dim rowCount As Integer = 0
        Dim incomplete As Integer = 0
        Dim mpns As New List(Of String)
        Using cmd As New SqlCommand("SELECT UPPER(LTRIM(RTRIM(ISNULL(ManufacturerPartNo, '')))) AS Mpn, " &
                                    "CASE WHEN IgaReceiptNumber IS NULL OR LotNumber IS NULL OR ManufacturerPartNo IS NULL " &
                                    "OR ManufacturerDateCode IS NULL OR LoadedQty IS NULL " &
                                    "OR LTRIM(RTRIM(ManufacturerPartNo)) = '' THEN 1 ELSE 0 END AS Incomplete " &
                                    "FROM WorkOrderBackEndTrace WHERE WorkOrderID = @WoId AND ComponentPartNb = @Cpn", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoId", workOrderId)
            cmd.Parameters.AddWithValue("@Cpn", cpn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rd As SqlDataReader = cmd.ExecuteReader()
                While rd.Read()
                    rowCount += 1
                    incomplete += Convert.ToInt32(rd("Incomplete"))
                    Dim m As String = Convert.ToString(rd("Mpn"))
                    If m <> "" AndAlso Not mpns.Contains(m) Then mpns.Add(m)
                End While
            End Using
        End Using
        If rowCount = 0 OrElse incomplete > 0 Then Return 0

        If mpns.Count <> 1 Then
            message = "Part " & cpn & " is loaded with more than one MPN (" & String.Join(", ", mpns.ToArray()) &
                      ") on this work order. Serial number suffix not applied."
            Return 0
        End If

        Dim suffix As String = ""
        Dim after As String = ""
        Dim cpnRules As New List(Of DataRow)
        For Each r As DataRow In rules.Rows
            If Convert.ToString(r("Cpn")) <> cpn Then Continue For
            cpnRules.Add(r)
            If Convert.ToString(r("Mpn")) = mpns(0) Then
                suffix = Convert.ToString(r("Suffix"))
                after = Convert.ToString(r("After"))
            End If
        Next
        If suffix = "" Then
            message = "MPN '" & mpns(0) & "' of part " & cpn & " has no serial number letter defined. Serial numbers not changed."
            Return 0
        End If

        ' "After" set: the letter goes behind that text ('4089-' -> '4089-Y-'); else at the end ('-Y').
        ' Serials that already carry a rule letter, or already have a stage-out, are skipped.
        ' NOT EXISTS is one seek per serial on WorkOrderOpSerialNbs.SerialNumber (NVARCHAR, same as here).
        Dim sql As String
        If after = "" Then
            sql = "UPDATE s SET SerialNumber = s.SerialNumber + '-' + @Suffix "
        Else
            sql = "UPDATE s SET SerialNumber = STUFF(s.SerialNumber, CHARINDEX(@After, s.SerialNumber) + LEN(@After), 0, @Suffix + '-') "
        End If
        sql &= "FROM WorkOrderSerialNos s WHERE s.WorkOrderID = @WoId " &
               "AND LEN(s.SerialNumber) + LEN(@Suffix) + 1 <= 100 " &
               "AND NOT EXISTS (SELECT 1 FROM WorkOrderOpSerialNbs b WHERE b.SerialNumber = s.SerialNumber)"
        If after <> "" Then sql &= " AND CHARINDEX(@After, s.SerialNumber) > 0"

        Dim notDone As String = ""
        Using cmd As New SqlCommand("", SigmaEmsConn)
            For i As Integer = 0 To cpnRules.Count - 1
                Dim doneAfter As String = Convert.ToString(cpnRules(i)("After"))
                If doneAfter = "" Then
                    notDone &= " AND RIGHT(s.SerialNumber, LEN(@Done" & i & ")) <> @Done" & i
                    cmd.Parameters.AddWithValue("@Done" & i, "-" & Convert.ToString(cpnRules(i)("Suffix")))
                Else
                    notDone &= " AND CHARINDEX(@Done" & i & ", s.SerialNumber) = 0"
                    cmd.Parameters.AddWithValue("@Done" & i, doneAfter & Convert.ToString(cpnRules(i)("Suffix")) & "-")
                End If
            Next
            cmd.CommandText = sql & notDone
            cmd.Parameters.AddWithValue("@Suffix", suffix)
            cmd.Parameters.AddWithValue("@After", after)
            cmd.Parameters.AddWithValue("@WoId", workOrderId)
            cmd.CommandTimeout = 120
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim changed As Integer = cmd.ExecuteNonQuery()
            If changed > 0 Then
                message = "letter '" & suffix & "' (MPN " & mpns(0) & ")"
                Return changed
            End If

            ' Nothing changed: say so when it is because the serials do not contain the "After" text,
            ' otherwise stage-out stays blocked with no hint why.
            If after <> "" Then
                cmd.CommandText = "SELECT COUNT(*) FROM WorkOrderSerialNos s WHERE s.WorkOrderID = @WoId " &
                                  "AND CHARINDEX(@After, s.SerialNumber) = 0" & notDone
                Dim noAnchor As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If noAnchor > 0 Then
                    message = noAnchor & " serial numbers of this work order do not contain '" & after &
                              "', so the letter '" & suffix & "' could not be placed. Serial numbers not changed."
                End If
            End If
            Return 0
        End Using
    End Function

    ''' <summary>
    ''' Stage-out gate for suffix products, first routing stage only: returns "" when the serial may be
    ''' staged out, else the reason. A serial of a work order under a suffix rule must already carry
    ''' its suffix, i.e. the suffix part's backend traceability is complete.
    ''' </summary>
    Public Function GetSerialSuffixBlockReason(ByVal serialNb As String, ByVal bookingStage As String) As String
        Dim workOrderId As Long = 0
        Dim firstStage As String = ""
        Using cmd As New SqlCommand("SELECT w.WorkOrderID, " &
                                    "(SELECT TOP 1 o.Stage FROM WorkOrderOperations o WHERE o.WorkOrderID = w.WorkOrderID ORDER BY o.OperationSequenceNumber) AS FirstStage " &
                                    "FROM WorkOrderSerialNos s INNER JOIN WorkOrder w ON w.WorkOrderID = s.WorkOrderID " &
                                    "WHERE s.SerialNumber = @SerialNumber " &
                                    "AND EXISTS (SELECT 1 FROM Tbl_ProgramSpecifics p WHERE p.ProgramName = 'FrmBackEndTrace' " &
                                    "AND p.MethodName = 'SerialSuffixByMpn' AND p.SpecificValue = w.ProductCode)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using rd As SqlDataReader = cmd.ExecuteReader()
                If Not rd.Read() Then Return ""   ' product has no suffix rule
                workOrderId = Convert.ToInt64(rd("WorkOrderID"))
                firstStage = Convert.ToString(rd("FirstStage"))
            End Using
        End Using

        If String.Compare(firstStage.Trim(), If(bookingStage, "").Trim(), True) <> 0 Then Return ""

        Dim rules As DataTable = GetSerialSuffixRulesForWo(workOrderId)
        If rules.Rows.Count = 0 Then Return ""   ' work order released before the rule
        For Each r As DataRow In rules.Rows
            If SerialHasSuffixLetter(serialNb, r) Then Return ""
        Next
        Return "Backend traceability for part " & Convert.ToString(rules.Rows(0)("Cpn")) &
               " is not completed for this work order, so the serial number has no MPN letter yet."
    End Function
#End Region

    Public Function isbackendtraceenabledforstage(productid As Integer, operationname As String) As Boolean
        Using cmd As New SqlCommand(
        "SELECT COUNT(1) FROM ProductBom WHERE ProductID = @ProductID AND OperationName LIKE '%' + @operationName + '%'",
        SigmaEmsConn)

            cmd.Parameters.AddWithValue("@ProductID", productid)
            cmd.Parameters.AddWithValue("@operationName", operationname)

            Try

                If SigmaEmsConn.State <> ConnectionState.Open Then
                    SigmaEmsConn.Open()
                End If

                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result > 0

            Catch ex As Exception

                Return False
            End Try
        End Using
    End Function

    Public Function Subassemblyserialnumberblockcheck(ByVal serialNumber As String) As String
        Dim query As String = "select SerialNb from TblBlockedSerialNbDump where SerialNb in (" &
                              "select distinct SubAssemblySerialNb from WorkOrder A " &
                              "inner join WorkOrderOperations B on A.WorkOrderID = B.WorkOrderID " &
                              "inner join WorkOrderOpSerialNbs C on B.WorkOrderOperationID = C.WorkOrderOperationID " &
                              "inner join WorkOrderSerialNos D on A.WorkOrderID = D.WorkOrderID and C.SerialNumber = D.SerialNumber " &
                              "inner join WorkOrderOpSerialNbSubAssemblies E on C.WorkOrderOpSerialNbID = E.WorkOrderOpSerialNbID " &
                              "where C.SerialNumber = @SerialNumber)"

        Dim blockedSerials As New List(Of String)
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    blockedSerials.Add(reader("SerialNb").ToString())
                End While
            End Using
        End Using
        Return String.Join(", ", blockedSerials)
    End Function

    Public Function GetAbbIdentNoForSerialNb(ByVal serialNo As String) As String
        Dim query As String = "select distinct SUBSTRING(A.ProductCode,4,20) as [Identity] " &
                              "from WorkOrder A " &
                              "inner join WorkOrderOperations B on A.WorkOrderID = B.WorkOrderID " &
                              "inner join WorkOrderOpSerialNbs C on B.WorkOrderOperationID = C.WorkOrderOperationID " &
                              "inner join WorkOrderSerialNos D on A.WorkOrderID = D.WorkOrderID and C.SerialNumber = D.SerialNumber " &
                              "where C.SerialNumber = @SerialNo"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNo", serialNo)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return ""
            Return result.ToString()
        End Using
    End Function

    Public Function GetTofTrackerRecord(ByVal serialNo As String) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "select [Order], ABB_IdentNo, SerialNo from TOFTracker where SerialNo = @SerialNo"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNo", serialNo)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Function GetAllTofTrackerRecords() As DataTable
        Dim dt As New DataTable()
        Dim query As String = "select [Order], ABB_IdentNo, SerialNo from TOFTracker order by TOFID desc"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    Public Sub InsertTofTracker(ByVal orderNo As String, ByVal abbIdentNo As String, ByVal serialNo As String)
        Dim addedBy As String = currentUserName & " (" & Format(Now, "dd-MMM-yyyy hh:mm tt") & ")"
        Dim query As String = "insert into TOFTracker([Order], ABB_IdentNo, SerialNo, SigmaAutoeditifclosed) values(@Order, @ABB_IdentNo, @SerialNo, @SigmaAutoeditifclosed)"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Order", orderNo)
            cmd.Parameters.AddWithValue("@ABB_IdentNo", abbIdentNo)
            cmd.Parameters.AddWithValue("@SerialNo", serialNo)
            cmd.Parameters.AddWithValue("@SigmaAutoeditifclosed", addedBy)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Public Function islinkingrequired(productid As Integer, CPn As String, operationname As String) As Boolean
        ' OperationName holds a comma-joined list (e.g. "Handloading 1, SMT TOP") — match a complete
        ' list element, not a substring, so stage "Handloading" does not match "Handloading 1".
        Using cmd As New SqlCommand(
        "SELECT COUNT(1) FROM ProductBom WHERE ProductID = @ProductID AND ComponentPartNb = @ComponentPartNb " &
        "AND ',' + REPLACE(REPLACE(OperationName, ', ', ','), ' ,', ',') + ',' LIKE '%,' + LTRIM(RTRIM(@operationName)) + ',%'",
        SigmaEmsConn)

            cmd.Parameters.AddWithValue("@ProductID", productid)
            cmd.Parameters.AddWithValue("@operationName", operationname)
            cmd.Parameters.AddWithValue("@ComponentPartNb", CPn)

            Try

                If SigmaEmsConn.State <> ConnectionState.Open Then
                    SigmaEmsConn.Open()
                End If

                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result > 0

            Catch ex As Exception

                Return False
            End Try
        End Using
    End Function





    Public Function isbackendcompleted(workordernumber As String) As Integer

        Dim query As String = "select count(*) from WorkOrderBackEndTrace where WorkOrderID = (select WorkOrderID from WorkOrder where WorkOrderNumber = @workordernumber) and (left(ComponentPartNb,4) Not in('ASOC','ASOP') and (left(ComponentPartNb,3) Not in('DTR') and CompLocation <> '-;' and CompLocation <>'FG;' and CompLocation <>'NA;' and CompLocation <>'SA;')
        and IgaReceiptNumber is  null and LotNumber is  null and LoadedQty is  null)"

        Dim cmd As New SqlCommand(query, SigmaEmsConn)

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@workordernumber", workordernumber)
        isbackendcompleted = cmd.ExecuteScalar()


    End Function

    Public Function checkOperatorPresence(username As String) As Boolean
        Dim ignorelist As New List(Of String)
        ignorelist.Add("11995")
        ignorelist.Add("11996")
        ignorelist.Add("13420")
        ignorelist.Add("ICT_MANUAL")
        ignorelist.Add("FPT_MANUAL")
        If ignorelist.Contains(username.Replace("ET", "").Replace("E", "")) Then
            Return True
        End If
        Dim query As String = ";WITH PunchSequence AS (
    SELECT 
        UserID, 
        Edatetime,
        ROW_NUMBER() OVER (PARTITION BY UserID, CAST(Edatetime AS date) ORDER BY Edatetime) as PunchSequence,
        -- Detect overnight shift continuation
        CASE 
            WHEN EXISTS (
                SELECT 1 FROM Mx_ATDEventTrn prev 
                WHERE prev.UserID = Mx_ATDEventTrn.UserID 
                AND CAST(prev.Edatetime AS date) = DATEADD(day, -1, CAST(Mx_ATDEventTrn.Edatetime AS date))
                AND CAST(prev.Edatetime AS time) >= '18:00:00'
                AND CAST(Mx_ATDEventTrn.Edatetime AS time) <= '08:00:00'
            ) THEN 1 ELSE 0 
        END as IsContinuationPunch
    FROM Mx_ATDEventTrn
    WHERE DATEDIFF(day, CONVERT(date, Edatetime, 102), CONVERT(date, CURRENT_TIMESTAMP, 102)) = 0
      AND MID IN (SELECT MID FROM COSEC.dbo.Mx_SDCCfg WHERE IPAddress in ('172.16.7.111',
'172.16.7.113',
'172.16.4.78',
'172.16.7.110',
'172.16.7.116',
'172.16.7.115'))
      AND NOT (
        (CAST(Edatetime AS time) BETWEEN '09:30:00' AND '10:30:00') OR
        (CAST(Edatetime AS time) BETWEEN '19:00:00' AND '20:30:00') OR
        (CAST(Edatetime AS time) BETWEEN '01:00:00' AND '02:00:00') OR
        (CAST(Edatetime AS time) BETWEEN '12:45:00' AND '13:47:00')
      )
),
DeduplicatedPunches AS (
    SELECT
        ps.UserID,
        ps.Edatetime,
        ps.PunchSequence,
        ps.IsContinuationPunch,
        LAG(ps.Edatetime) OVER (PARTITION BY ps.UserID ORDER BY ps.Edatetime) AS PrevTime
    FROM PunchSequence AS ps
),
CleanEvents AS (
    SELECT UserID, Edatetime, PunchSequence, IsContinuationPunch
    FROM DeduplicatedPunches
    WHERE (PrevTime IS NULL OR DATEDIFF(minute, PrevTime, Edatetime) >= 30)
),
AttendanceStatus AS (
    SELECT 
        u.UserID,
        COUNT(c.Edatetime) AS EventCount,
        MAX(c.Edatetime) AS LastEventTime,
        -- CORRECTED PRESENCE LOGIC
        CASE 
            WHEN COUNT(c.Edatetime) = 0 THEN 0
            WHEN MAX(c.IsContinuationPunch) = 1 THEN
                CASE WHEN MAX(c.PunchSequence) % 2 = 1 THEN 0 ELSE 1 END
            ELSE
                CASE WHEN MAX(c.PunchSequence) % 2 = 1 THEN 1 ELSE 0 END
        END as IsCurrentlyPresent
    FROM Mx_UserMst u
    LEFT JOIN CleanEvents c ON u.UserID = c.UserID
    WHERE u.UserIDEnbl = 1
    GROUP BY u.UserID
)
SELECT 
    a.IsCurrentlyPresent
FROM Mx_UserMst u
LEFT JOIN AttendanceStatus a ON u.UserID = a.UserID
WHERE u.UserIDEnbl = 1 and u.UserID=@UserID"

        If cOSECconn.State <> ConnectionState.Open Then cOSECconn.Open()
        Dim cmd As New SqlCommand(query, cOSECconn)
        cmd.Parameters.AddWithValue("@UserID", username.Replace("ET", "").Replace("E", ""))
        Dim a = cmd.ExecuteScalar()
        If a = 0 Then
            Return False
        Else
            Return True
        End If


    End Function

    Public Function getSerialnumbersForInitoLaser(productCode As String) As HashSet(Of String)
        Dim setNbList As New HashSet(Of String)
        ' Gated by FrmInitoLaserEtchPlanning: only the work order released for this product is loaded.
        ' If no WO has been released (subquery returns NULL), the comparison matches nothing -> empty list.
        Dim sqlStr As String = "SELECT [SerialNumber]
  FROM [SigmaEms].[dbo].[WorkOrderSerialNos]
  INNER JOIN WorkOrder ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID
  WHERE ProductCode = @ProductCode AND SelectForPrinting = 0
    AND WorkOrder.WorkOrderNumber = ISNULL((SELECT WorkOrderNumber FROM InitoLaserEtchWoSelection WHERE ProductCode = @ProductCode), '')
  ORDER BY WorkOrderSerialNbID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ProductCode", productCode)

        setNbList.Clear()
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        If MyReader.HasRows Then
            Do While MyReader.Read()
                setNbList.Add(MyReader.GetValue(0))
            Loop
        End If
        MyReader.Close()
        getSerialnumbersForInitoLaser = setNbList
    End Function

    ''' <summary>
    ''' Returns the work orders for an Inito product (for the laser-etch planning grid):
    ''' WorkOrderNumber, WorkOrderDate, WorkOrderQty, and PendingForEtch (serials not yet etched).
    ''' </summary>
    Public Function GetWorkOrdersForInitoProduct(productCode As String) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String = "SELECT w.WorkOrderNumber, w.WorkOrderDate, w.WorkOrderQty,
        (SELECT COUNT(*) FROM WorkOrderSerialNos s WHERE s.WorkOrderID = w.WorkOrderID AND s.SelectForPrinting = 0) AS PendingForEtch,
        (SELECT TOP 1 SUBSTRING(s.SerialNumber, CHARINDEX('(10)', s.SerialNumber) + 4, 2)
           FROM WorkOrderSerialNos s WHERE s.WorkOrderID = w.WorkOrderID AND CHARINDEX('(10)', s.SerialNumber) > 0) AS Lot
  FROM WorkOrder w
  WHERE w.ProductCode = @ProductCode
  ORDER BY w.WorkOrderID DESC"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@ProductCode", productCode)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Returns the work order currently released for laser etching for the given product ("" if none).
    ''' </summary>
    Public Function GetInitoLaserEtchWo(productCode As String) As String
        Dim sqlStr As String = "SELECT WorkOrderNumber FROM InitoLaserEtchWoSelection WHERE ProductCode = @ProductCode"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@ProductCode", productCode)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return ""
            Return Convert.ToString(result)
        End Using
    End Function

    ''' <summary>
    ''' Releases the SINGLE globally-active work order for laser etching. Only one (product, WO) is ever
    ''' enabled across the whole system, so this clears any prior selection and stores just this one.
    ''' </summary>
    Public Sub SaveInitoLaserEtchWo(productCode As String, woNb As String, selectedBy As String)
        Dim sqlStr As String =
            "DELETE FROM InitoLaserEtchWoSelection; " &
            "INSERT INTO InitoLaserEtchWoSelection (ProductCode, WorkOrderNumber, SelectedBy, SelectedAt) " &
            "VALUES (@ProductCode, @WoNb, @By, GETDATE());"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@ProductCode", productCode)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            cmd.Parameters.AddWithValue("@By", selectedBy)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Returns the single globally-active laser-etch selection (0 or 1 row): ProductCode, WorkOrderNumber,
    ''' and the Lot (the 2-char code after the GS1 "(10)" group on that WO's serials).
    ''' </summary>
    Public Function GetActiveInitoLaserEtchWo() As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String =
            "SELECT TOP 1 sel.ProductCode, sel.WorkOrderNumber, " &
            "  (SELECT TOP 1 SUBSTRING(s.SerialNumber, CHARINDEX('(10)', s.SerialNumber) + 4, 2) " &
            "     FROM WorkOrderSerialNos s INNER JOIN WorkOrder w ON w.WorkOrderID = s.WorkOrderID " &
            "     WHERE w.WorkOrderNumber = sel.WorkOrderNumber AND CHARINDEX('(10)', s.SerialNumber) > 0) AS Lot " &
            "FROM InitoLaserEtchWoSelection sel"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Serial numbers pending laser etch for the single globally-active released work order.
    ''' Empty if nothing has been released in FrmInitoLaserEtchPlanning.
    ''' </summary>
    Public Function getSerialnumbersForActiveInitoLaser() As HashSet(Of String)
        Dim setNbList As New HashSet(Of String)
        Dim sqlStr As String =
            "SELECT s.SerialNumber FROM WorkOrderSerialNos s " &
            "INNER JOIN WorkOrder w ON w.WorkOrderID = s.WorkOrderID " &
            "WHERE s.SelectForPrinting = 0 " &
            "  AND w.WorkOrderNumber = ISNULL((SELECT TOP 1 WorkOrderNumber FROM InitoLaserEtchWoSelection), '') " &
            "ORDER BY s.WorkOrderSerialNbID"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    setNbList.Add(Convert.ToString(rdr(0)))
                End While
            End Using
        End Using
        Return setNbList
    End Function

    Public Sub UpdateSelectForPrinting(serialNumber As String)
        Try
            Using dbCommand As New SqlCommand("UPDATE WorkOrderSerialNos
                                               SET SelectForPrinting = 1
                                               WHERE (SerialNumber = @SerialNumber)", SigmaEmsConn)
                dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                dbCommand.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub
    ' Add this method to your SigmaDataHandler class

    ''' <summary>
    ''' Incident re-etch (IWR (01)-prefix defect): returns the correct, verbatim datamatrix to etch for
    ''' a scanned NG serial from Tbl_InitoIwrIncidentEtch (only while not yet etched). Empty string when
    ''' the NG is not part of the incident batch, so normal etching is completely unaffected.
    ''' </summary>
    Public Function GetIncidentEtchDatamatrix(ByVal ng As String) As String
        Try
            Using cmd As New SqlCommand("SELECT TOP 1 Datamatrix FROM Tbl_InitoIwrIncidentEtch WHERE NG=@ng AND IsEtched=0", SigmaEmsConn)
                cmd.Parameters.AddWithValue("@ng", ng)
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                Dim r As Object = cmd.ExecuteScalar()
                If r Is Nothing OrElse r Is DBNull.Value Then Return ""
                Return r.ToString()
            End Using
        Catch ex As Exception
            ' Table absent / any error -> behave as "not an incident device" (fail-safe to normal flow).
            WriteException(ex.Message)
            Return ""
        End Try
    End Function

    ''' <summary>
    ''' Incident flashing stage-out: returns the incident main boards currently parked at
    ''' 410 BATTERY PLACE & FIRM WARE FLASHING (resolved NG -> MB via BASE -SENSOR TRACKER),
    ''' with the IWR/NG so the caller can verify the stored packaging PASS log before advancing.
    ''' </summary>
    Public Function GetIncidentMbsAtFlashing() As DataTable
        Dim dt As New DataTable()
        Dim sql As String =
            "SELECT DISTINCT wos.SerialNumber AS MB, e.IWR, e.NG " &
            "FROM Tbl_InitoIwrIncidentEtch e " &
            "JOIN WorkOrderOpSerialNbSubAssemblies sub ON sub.SubAssemblySerialNb = e.NG AND sub.SubAssemblyProductCode = 'BASE -SENSOR TRACKER' " &
            "JOIN WorkOrderOpSerialNbs won ON won.WorkOrderOpSerialNbID = sub.WorkOrderOpSerialNbID " &
            "JOIN WorkOrderSerialNos wos ON wos.SerialNumber = won.SerialNumber " &
            "WHERE wos.WipStage = '410-BATTERY PLACE & FIRM WARE FLASHING'"
        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            cmd.CommandTimeout = 120
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>Marks an incident NG as re-etched (audit trail; prevents a second re-etch).</summary>
    Public Sub MarkIncidentEtched(ByVal ng As String, ByVal etchedBy As String)
        Try
            Using cmd As New SqlCommand("UPDATE Tbl_InitoIwrIncidentEtch SET IsEtched=1, EtchedAt=GETDATE(), EtchedBy=@by WHERE NG=@ng", SigmaEmsConn)
                cmd.Parameters.AddWithValue("@ng", ng)
                cmd.Parameters.AddWithValue("@by", If(etchedBy, ""))
                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            WriteException(ex.Message)
        End Try
    End Sub

    Public Function GetParentMainboardAndEolDate(ByVal baseCoverSerialNumber As String) As Tuple(Of String, Date?)
        Try
            ' Query to get parent mainboard serial number from WoOpSlNbSubAssy table
            ' and its EOL passed date from WorkOrderOpSerialNbs table
            Dim sqlStr As String = "
            SELECT TOP 1 
                parent.SerialNumber AS ParentSerialNumber,
                parent.OutDateTime AS EolPassedDate
            FROM WorkOrderOpSerialNbSubAssemblies subassy
            INNER JOIN WorkOrderOpSerialNbs parent ON subassy.WorkOrderOpSerialNbID = parent.WorkOrderOpSerialNbID
            WHERE subassy.SubAssemblySerialNb = @BaseCoverSerialNumber
            AND parent.PassFail = 'P'
            ORDER BY parent.OutDateTime DESC"

            Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@BaseCoverSerialNumber", baseCoverSerialNumber)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim parentSerialNumber As String = reader("ParentSerialNumber").ToString()
                        Dim eolDate As Date? = If(IsDBNull(reader("EolPassedDate")), Nothing, CDate(reader("EolPassedDate")))
                        Return New Tuple(Of String, Date?)(parentSerialNumber, eolDate)
                    End If
                End Using
            End Using

            Return Nothing
        Catch ex As Exception
            Throw New Exception($"Error retrieving parent mainboard and EOL date: {ex.Message}", ex)
        End Try
    End Function
    Public Sub UpdateQRWithEolDate(originalQR As String, updatedQR As String)
        Try
            Dim sqlStr As String = "
            UPDATE WorkOrderSerialNos 
            SET serialnumber = @UpdatedQR
            WHERE serialnumber = @OriginalQR"

            Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@OriginalQR", originalQR)
                cmd.Parameters.AddWithValue("@UpdatedQR", updatedQR)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            Throw New Exception($"Error updating QR with EOL date: {ex.Message}", ex)
        End Try
    End Sub

    Public Function getParentSerialNumberForSubAssemblySerialNumber(subAssemblySerialNumber As String) As String
        Dim subAssemblySerialNumbersList As New List(Of String)

        Using dbCommand As New SqlCommand("Report_Parent_Serial_Number_For_Sub_Assembly_Serial_Number", SigmaEmsConn)

            dbCommand.CommandType = CommandType.StoredProcedure

            dbCommand.Parameters.AddWithValue("@Sub_Assembly_Serial_Number", subAssemblySerialNumber)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            ' ExecuteScalar returns Nothing when the sub-assembly has no parent (not married yet) -
            ' guard so callers get "" instead of a NullReferenceException.
            Dim parentResult As Object = dbCommand.ExecuteScalar()
            If parentResult Is Nothing OrElse parentResult Is DBNull.Value Then Return ""
            Return parentResult.ToString()
        End Using
    End Function


    Public Function GetTravellerSequenceandDescriptionCount(productid As Integer) As List(Of Integer)

        Dim travellersequenvceanddescriptoncount As New List(Of Integer)

        Dim query As String = "select 

                                COUNT(TravellerDescription) as travellerdescriptioncount,
                                count(TravellerSequenceNo) as travellersequencecount

                                from Operation where  ProductID = @productid and TravellerDescription is not null"

        Using cmd As New SqlCommand(query, SigmaEmsConn)

            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            cmd.Parameters.AddWithValue("@productid", productid)

            Using reader As SqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    travellersequenvceanddescriptoncount.Add(Convert.ToInt32(reader("travellerdescriptioncount")))
                    travellersequenvceanddescriptoncount.Add(Convert.ToInt32(reader("travellersequencecount")))
                End While

            End Using

        End Using
        Return travellersequenvceanddescriptoncount
    End Function


    Public Sub UpdateShortClosed(SerialNumber As String)
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "UPDATE WorkOrderSerialNos
                SET WipStage = 'Short Closed',
                    WipStageGroup = 'Short Closed'
                WHERE SerialNumber = @SerialNumber"
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
        Cmd.Connection = SigmaEmsConn
        Cmd.ExecuteNonQuery()
    End Sub

    ' Planning short close (Sig_PlanningShortClose): planning may only short close serials whose
    ' current WipStage is one of these early stages, matched by stage NAME at any op-seq
    ' (e.g. 120-STAGE IN and 130-STAGE IN both qualify). The op-seq prefix (digits up to the first
    ' "-") is stripped before comparing, and the match is exact, so STAGE IN TOP/BOT, BACK END
    ' STAGE IN, BOX BUILD STAGE IN and any "(Scrap)"/"(Rework)" marked stage do NOT qualify.
    Private Const PlanningShortCloseStageName As String = "
            LTRIM(RTRIM(CASE WHEN S.WipStage LIKE '[0-9]%-%'
                             THEN SUBSTRING(S.WipStage, CHARINDEX('-', S.WipStage) + 1, 4000)
                             ELSE S.WipStage END))"
    Private Const PlanningShortCloseAllowedFilter As String = PlanningShortCloseStageName & " IN
            ('KITTING', 'KIT IDENTIFICATION', 'PCBA TRACKING LABEL PLACEMENT', 'PCBA LASER ETCHING', 'STAGE IN')"

    ' Returns one row (SerialNumber, CurrentStage, Reason) per serial planning is not allowed to
    ' short close. Empty table = every serial is at an allowed stage.
    Public Function GetPlanningShortCloseBlockers(serials As List(Of String)) As DataTable
        Dim result As New DataTable()
        result.Columns.Add("SerialNumber")
        result.Columns.Add("CurrentStage")
        result.Columns.Add("Reason")

        Dim sql As String = "
            SELECT S.WipStage,
                   CASE WHEN " & PlanningShortCloseAllowedFilter & " THEN 1 ELSE 0 END AS IsAllowed
            FROM WorkOrderSerialNos S
            WHERE S.SerialNumber = @SerialNumber"

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        For Each serial As String In serials
            Dim reason As String = ""
            Dim stage As String = ""
            Using cmd As New SqlCommand(sql, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@SerialNumber", serial)
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    Dim found As Boolean = False
                    While rdr.Read()
                        found = True
                        Dim rowStage As String = If(rdr.IsDBNull(0), "", rdr.GetString(0))
                        If stage = "" Then stage = rowStage
                        If reason <> "" Then Continue While
                        If rowStage = "Short Closed" Then
                            reason = "Already short closed"
                            stage = rowStage
                        ElseIf Convert.ToInt32(rdr("IsAllowed")) = 0 Then
                            reason = "Started - stage not allowed for Planning short close"
                            stage = rowStage
                        End If
                    End While
                    If Not found Then reason = "Serial number not found"
                End Using
            End Using
            If reason <> "" Then result.Rows.Add(serial, stage, reason)
        Next

        Return result
    End Function

    ' All-or-nothing: short closes every serial in one transaction, re-checking the allowed-stage
    ' filter in the UPDATE itself so a serial staged out after validation can't slip through. If any
    ' serial no longer qualifies, nothing is closed and errMsg names it. Each close is audited to
    ' BlockedUnblockedSerialNumbers (with the stage it was closed from) in the same transaction.
    Public Function ShortCloseUnstartedSerials(serials As List(Of String), userName As String, ByRef errMsg As String) As Boolean
        errMsg = ""
        ' Audit first, reading the from-stage under UPDLOCK so it can't change before the UPDATE.
        Dim auditSql As String = "
            INSERT INTO BlockedUnblockedSerialNumbers(SerialNumber, Action, Username, Remarks)
            SELECT TOP 1 @SerialNumber, 'PLANNING SHORT CLOSE', @Username, LEFT('Short closed from ' + S.WipStage, 250)
            FROM WorkOrderSerialNos S WITH (UPDLOCK, HOLDLOCK)
            WHERE S.SerialNumber = @SerialNumber AND " & PlanningShortCloseAllowedFilter
        Dim updateSql As String = "
            UPDATE S
            SET WipStage = 'Short Closed', WipStageGroup = 'Short Closed'
            FROM WorkOrderSerialNos S
            WHERE S.SerialNumber = @SerialNumber AND " & PlanningShortCloseAllowedFilter
        ' Audit Action is varchar(20) - keep the literal at 20 chars or the insert fails and rolls back every close.

        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                For Each serial As String In serials
                    Dim audited As Integer
                    Using cmd As New SqlCommand(auditSql, SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@SerialNumber", serial)
                        cmd.Parameters.AddWithValue("@Username", userName)
                        audited = cmd.ExecuteNonQuery()
                    End Using
                    Dim updated As Integer = 0
                    If audited > 0 Then
                        Using cmd As New SqlCommand(updateSql, SigmaEmsConn, tx)
                            cmd.Parameters.AddWithValue("@SerialNumber", serial)
                            updated = cmd.ExecuteNonQuery()
                        End Using
                    End If
                    If updated = 0 Then
                        tx.Rollback()
                        errMsg = "Serial " & serial & " is no longer at a stage Planning can short close (it was staged out or changed after validation). Nothing was short closed."
                        Return False
                    End If
                Next
                tx.Commit()
                Return True
            Catch ex As Exception
                Try
                    tx.Rollback()
                Catch
                End Try
                errMsg = "Short close failed, nothing was closed: " & ex.Message
                Return False
            End Try
        End Using
    End Function


    Public Sub InterFalseCallDetails(SerialNumber, PanelIDValue, PanelBarCodeValue, RefDesignatorValue, LeadValue, ComponentPartNumberValue, PackageNameValue, MachineCallValue, RepairStatusValue, OperatorCallValue, MachineID)
        Dim sql As String = "
                            INSERT INTO falsecalldetails
                            (
                                SerialNumber,
                                PanelID,
                                PanelBarCode,
                                RefDesignator,
                                Lead,
                                ComponentPartNumber,
                                PackageName,
                                MachineCall,
                                RepairStatus,
                                OperatorCall,
                                MachineID
                            )
                            VALUES
                            (
                                @SerialNumber,
                                @PanelID,
                                @PanelBarCode,
                                @RefDesignator,
                                @Lead,
                                @ComponentPartNumber,
                                @PackageName,
                                @MachineCall,
                                @RepairStatus,
                                @OperatorCall,
                                @MachineID
                            )"

        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
            cmd.Parameters.AddWithValue("@PanelID", PanelIDValue)
            cmd.Parameters.AddWithValue("@PanelBarCode", PanelBarCodeValue)
            cmd.Parameters.AddWithValue("@RefDesignator", RefDesignatorValue)
            cmd.Parameters.AddWithValue("@Lead", LeadValue)
            cmd.Parameters.AddWithValue("@ComponentPartNumber", ComponentPartNumberValue)
            cmd.Parameters.AddWithValue("@PackageName", PackageNameValue)
            cmd.Parameters.AddWithValue("@MachineCall", MachineCallValue)
            cmd.Parameters.AddWithValue("@RepairStatus", RepairStatusValue)
            cmd.Parameters.AddWithValue("@OperatorCall", OperatorCallValue)
            cmd.Parameters.AddWithValue("@MachineID", MachineID)

            cmd.ExecuteNonQuery()
        End Using


    End Sub


    Public Function Getquantities(currentOperationId As Integer, componentCode As String, parentProductCode As String) As Boolean



        Using con As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
            con.Open()

            Dim sql As String = "
                                    SELECT 
                                            ISNULL(pb.Quantity,0) AS BomQty,
                                            (
                                                SELECT COUNT(*)
                                                FROM OperationSubAssemblies osa
                                                WHERE osa.OperationID = @OperationID
                                                  AND osa.SubAssemblyProductCode = @ComponentCode
                                                  AND osa.SubAssemblyPattern = 'Sub Assembly'
                                            ) AS ExistingQty
                                        FROM ProductBom pb
                                        INNER JOIN Products p ON p.ProductID = pb.ProductID
                                        WHERE p.ProductCode = @ParentProductCode
                                        AND pb.ComponentPartNb = @ComponentCode
                                        AND pb.ComponentCategory = 'Sub Assembly';
                                "
            Dim bomQty As Integer = 0
            Dim existingQty As Integer = 0

            Using cmd As New SqlCommand(sql, con)

                cmd.Parameters.AddWithValue("@OperationID", currentOperationId)
                cmd.Parameters.AddWithValue("@ComponentCode", componentCode)
                cmd.Parameters.AddWithValue("@ParentProductCode", parentProductCode)

                Using rdr As SqlDataReader = cmd.ExecuteReader()

                    If rdr.Read() Then
                        bomQty = Convert.ToInt32(rdr("BomQty"))
                        existingQty = Convert.ToInt32(rdr("ExistingQty"))
                        'MsgBox("BOM Qty = " & bomQty & vbCrLf & "Existing Qty = " & existingQty)
                        MessageBox.Show("Subassembly Product " & componentCode & " Code is already availble as per BOM Qty", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        If existingQty >= bomQty Then
                            Return False
                        End If
                    End If

                End Using
            End Using
            Return True
        End Using
    End Function

    Public Sub InsertServicableTagDetail(ByVal serialNumber As String, ByVal servicableTag As String, ByVal operatorId As String)
        Try

            'Using con As New SqlConnection(si)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()

            Dim query As String = "INSERT INTO [SigmaEms].[dbo].[RafaelServicableTagDetails] " &
                                      "([SerialNumber], [ServicableTag], [Operator], [ScannedTime]) " &
                                      "VALUES (@SerialNumber, @ServicableTag, @Operator, @ScannedTime)"

            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
                cmd.Parameters.AddWithValue("@ServicableTag", servicableTag)
                cmd.Parameters.AddWithValue("@Operator", operatorId)
                cmd.Parameters.AddWithValue("@ScannedTime", DateTime.Now)

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                'If rowsAffected > 0 Then
                '    MessageBox.Show("Record inserted successfully.", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'Else
                '    MessageBox.Show("Insert failed.", "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
                'End If
            End Using
            'End Using

        Catch ex As SqlException
            MessageBox.Show("Database error: " & ex.Message, "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Sigma EMS", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function CheckServiceTagExists(SerialNumber As String) As String
        Dim Cmd As New SqlCommand
        Cmd.CommandText = "SELECT TOP 1 ServicableTag FROM [RafaelServicableTagDetails] WHERE SerialNumber = @SerialNumber AND ServicableTag IS NOT NULL"
        Cmd.Connection = SigmaEmsConn
        Cmd.CommandType = CommandType.Text
        Cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber)
        Dim result As Object = Cmd.ExecuteScalar()

        If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
            Return result.ToString()  ' ← Return the actual tag string
        Else
            Return ""  ' ← Return empty if not found
        End If
    End Function

    Public Function LoadOperationsFromDatabase(productid As Integer)
        Dim operationOptions As New List(Of String)
        Try
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            'Change query/table/column to match YOUR database
            Dim query As String = "select Stage from Operation where ProductID = @productid and stage is not null and Stage <> ''"

            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@productid", productid)

                Using reader As SqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        If Not IsDBNull(reader("Stage")) Then
                            operationOptions.Add(reader("Stage").ToString().Trim())
                        End If
                    End While
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading operations: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Return operationOptions
    End Function

    ' Per-work-order cache of every serial number, loaded once and reused for all
    ' subsequent IWR lookups. Avoids the non-SARGable LIKE '%token%' scan over the
    ' whole (millions-row) WorkOrderSerialNos table on every scan.
    Private iwrSerialCache As New Dictionary(Of Integer, HashSet(Of String))

    Private Function getSerialNumbersForWorkOrder(woID As Integer) As HashSet(Of String)
        Dim serials As HashSet(Of String) = Nothing
        If iwrSerialCache.TryGetValue(woID, serials) Then
            Return serials
        End If

        serials = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim query As String = "SELECT serialnumber FROM workorderserialnos WHERE workorderid = @woID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@woID", woID)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using reader As SqlDataReader = cmd.ExecuteReader()
                While reader.Read()
                    If Not IsDBNull(reader(0)) Then serials.Add(reader.GetString(0))
                End While
            End Using
        End Using

        iwrSerialCache(woID) = serials
        Return serials
    End Function

    Function getIWRDatamatrix(token As String, woID As Integer) As String
        For Each serial As String In getSerialNumbersForWorkOrder(woID)
            If serial.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0 Then
                Return serial
            End If
        Next
        Return String.Empty
    End Function

    Public Function GetInitoMonthlyRequiredQty(reportDate As Date) As Integer
        Dim monthYear As String = reportDate.ToString("MM-yyyy")
        Dim raw As String = GetSpecificReturnValue(
            "InitoDailyTracker",
            "FetchMonthlyRequiredQty",
            monthYear,
            "MonthlyRequiredQty")
        Dim qty As Integer = 0
        Integer.TryParse(raw, qty)
        Return qty
    End Function
    Public Function GetInitoStageTargets() As Dictionary(Of String, Integer)
        Dim targets As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim sql As String =
            "SELECT SpecificValue, SpecificReturnValue " &
            "FROM [SigmaEms].[dbo].[Tbl_ProgramSpecifics] " &
            "WHERE ProgramName = 'InitoDailyTracker' " &
            "  AND MethodName = 'ShiftTarget' " &
            "  AND SpecificConditions = 'ShiftTarget'"
        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim stageName As String = If(IsDBNull(reader(0)), "", reader.GetString(0).Trim())
                    Dim rawVal As String = If(IsDBNull(reader(1)), "0", reader.GetString(1).Trim())
                    Dim target As Integer = 0
                    Integer.TryParse(rawVal, target)
                    If stageName <> "" Then
                        targets(stageName) = target
                    End If
                End While
            End Using
        End Using
        Return targets
    End Function


    'Public Function getracknumber() As String

    '    Dim rackno As String = ""



    'End Function

    Public Function IsProjectBlocked(project As String, stage As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM AutoSigmaStageFailureCount " &
                              "WHERE Project = @Project AND Stage = @Stage AND FailCount >= 3"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@Project", project)
            cmd.Parameters.AddWithValue("@Stage", stage)
            If SigmaEmsConn.State <> ConnectionState.Open Then
                SigmaEmsConn.Open()
            End If
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            Return count > 0
        End Using
    End Function

    ''' <summary>
    ''' The product's first work order after the ENB builds (number starting EPB, E26, ECN or ESC) - the one the Lam FQA
    ''' gate at FINAL VISUAL INSPECTION blocks until Quality unblocks the product. Engineering / NPI
    ''' builds (ENB ...) are ignored, so releasing several ENB work orders first no longer
    ''' moves the gate off the first real production build. Ties on WorkOrderDate go to the lower ID.
    ''' </summary>
    Public Function GetFirstProductionWorkOrderNumber(productCode As String) As String
        Const query As String =
            "SELECT TOP 1 WorkOrderNumber
            FROM WorkOrder
            WHERE ProductCode = @ProductCode
              AND (WorkOrderNumber LIKE 'EPB%' OR WorkOrderNumber LIKE 'E26%'
                OR WorkOrderNumber LIKE 'ECN%' OR WorkOrderNumber LIKE 'ESC%')
            ORDER BY WorkOrderDate, WorkOrderID"


        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar).Value = productCode

            If SigmaEmsConn.State <> ConnectionState.Open Then
                SigmaEmsConn.Open()
            End If

            Dim result = cmd.ExecuteScalar()

            If result Is Nothing OrElse result Is DBNull.Value Then
                Return String.Empty
            End If

            Return result.ToString()
        End Using

    End Function



    Public Function InsertProgramSpecific(productCode As String) As Integer
        Const query As String = "INSERT INTO Tbl_ProgramSpecifics " &
                                "(ProgramName, MethodName, SpecificConditions, SpecificValue) " &
                                "VALUES (@ProgramName, @MethodName, @SpecificConditions, @ProductCode)"


        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.Add("@ProgramName", SqlDbType.NVarChar).Value = "FrmStageOut"
            cmd.Parameters.Add("@MethodName", SqlDbType.NVarChar).Value = "BlockProjectinStage"
            cmd.Parameters.Add("@SpecificConditions", SqlDbType.NVarChar).Value = "none"
            cmd.Parameters.Add("@ProductCode", SqlDbType.NVarChar).Value = productCode
            If SigmaEmsConn.State <> ConnectionState.Open Then
                SigmaEmsConn.Open()
            End If

            Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
            Return rowsAffected
        End Using

    End Function







    ''' <summary>
    ''' Returns the number of times a serial number has failed at a specific stage.
    ''' Stage parameter should be the stage name without the operation sequence prefix.
    ''' </summary>
    Public Function GetFailCountForStageInitoNG(serialNb As String, stage As String) As Integer
        ' Strip operation sequence prefix if present (e.g. "320-PCBA QC..." → "PCBA QC...")
        If stage.Contains("-") Then
            stage = stage.Substring(stage.IndexOf("-") + 1)
        End If

        Dim sql As String =
            "SELECT COUNT(*) " &
            "FROM WorkOrderOpSerialNbs " &
            "INNER JOIN WorkOrderOperations ON WorkOrderOpSerialNbs.WorkOrderOperationID = WorkOrderOperations.WorkOrderOperationID " &
            "INNER JOIN WorkOrderSerialNos ON WorkOrderOpSerialNbs.SerialNumber = WorkOrderSerialNos.SerialNumber " &
            "WHERE WorkOrderOpSerialNbs.SerialNumber = @SerialNb " &
            "  AND WorkOrderOperations.Stage = @Stage " &
            "  AND WorkOrderOpSerialNbs.PassFail = 'F'"
        Using cmd As New SqlCommand(sql, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@SerialNb", serialNb)
            cmd.Parameters.AddWithValue("@Stage", stage)
            Dim result = cmd.ExecuteScalar()
            Return If(result Is Nothing OrElse IsDBNull(result), 0, Convert.ToInt32(result))
        End Using
    End Function

    Private Function getLastRejectGroupNbInitoNG(ByVal woOpSlNbId As Long) As Long
        Dim sqlStr As String = "SELECT COALESCE (RejectCount, 0) AS LastRejectGroupNumber " +
                                "FROM [SigmaEms].[dbo].[WorkOrderOpSerialNbs] " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastRejectGroupNbInitoNG = CLng(cmd.ExecuteScalar)
    End Function

    ''' <summary>
    ''' Returns the reject count for the serial number at its current stage operation.
    ''' Must be called BEFORE updatePassFailInitoNG since that moves the WIP stage.
    ''' </summary>
    Public Function GetCurrentStageRejectCount(serialNb As String) As Integer
        Dim woOpSlNbId As Long = autoStageOutgetWoOpSerialNbIdForASerialNb(serialNb)
        If woOpSlNbId = -1 Then Return 0
        Return CInt(getLastRejectGroupNbInitoNG(woOpSlNbId))
    End Function

    Public Sub deleteWorkOrderSerialNbs(workOrderId As Long)
        Dim cmd As New SqlCommand("DELETE FROM WorkOrderSerialNos WHERE WorkOrderID = @woid", SigmaEmsConn)
        cmd.Parameters.AddWithValue("@woid", workOrderId)
        If SigmaEmsConn.State <> ConnectionState.Open Then
            SigmaEmsConn.Open()
        End If
        cmd.ExecuteNonQuery()
    End Sub

#Region "RMA Tracker (FrmRmaTracker)"

    ''' <summary>
    ''' The curated project master list (MasterList.ProjectNames), e.g. "A16-Hitachi Energy".
    ''' Same source the G09 failure-analysis project picker uses, so the RMA Tracker stores
    ''' project names in the identical "CODE-Customer" form as WorkOrder.Project / Products.Project.
    ''' </summary>
    Public Function GetProjectList() As List(Of String)
        Dim projects As New List(Of String)
        Dim sqlStr As String =
            "SELECT DISTINCT LTRIM(RTRIM(ProjectNames)) AS ProjectName " &
            "FROM MasterList " &
            "WHERE ProjectNames IS NOT NULL AND LEN(LTRIM(RTRIM(ProjectNames))) > 0 " &
            "ORDER BY 1"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    projects.Add(Convert.ToString(rdr(0)))
                End While
            End Using
        End Using
        Return projects
    End Function

    ''' <summary>
    ''' The header row for one RMA, or an empty table when the id is unknown.
    ''' </summary>
    Public Function GetRmaTrackerDetailById(ByVal rmaId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String =
            "SELECT RMAID, RecivedateCategory, Project, RecivedQTY, ERONo, BOE, Recivedate, " &
            "       Demandloading, Routingcompletion, DemandloadingDatetimeStamp, " &
            "       RoutingCompletionDatetimeStamp, Submittiondate " &
            "FROM RMA_TrackerDetails WHERE RMAID = @RmaId"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' The saved item rows for one RMA, in entry order.
    ''' </summary>
    Public Function GetRmaTrackerItems(ByVal rmaId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String =
            "SELECT RMAID_Items, BatchID, ProductCode, Projectdiscription, Receivedserialnumber, " &
            "       Closeddate, Inwarddate " &
            "FROM RMA_TrackerDetails_Items WHERE RMAID = @RmaId ORDER BY RMAID_Items"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Every item row carrying a given batch id, in entry order. RMAID is included so the
    ''' detail page can tell whether the batch belongs to the RMA currently open.
    ''' </summary>
    Public Function GetRmaTrackerItemsByBatch(ByVal batchId As String) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String =
            "SELECT RMAID_Items, RMAID, BatchID, ProductCode, Projectdiscription, " &
            "       Receivedserialnumber, Closeddate, Inwarddate " &
            "FROM RMA_TrackerDetails_Items " &
            "WHERE LTRIM(RTRIM(BatchID)) = @BatchId ORDER BY RMAID_Items"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@BatchId", batchId)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Product code, description and closed date for a scanned serial number - what the RMA
    ''' item grid auto-fills. SerialNumber is unique across WorkOrderSerialNos, so this
    ''' returns at most one row.
    ''' </summary>
    Public Function GetSerialInfoForRma(ByVal serialNumber As String) As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String =
            "SELECT TOP 1 w.ProductCode, w.ProductDescription, s.ClosedDate " &
            "FROM WorkOrderSerialNos s INNER JOIN WorkOrder w ON w.WorkOrderID = s.WorkOrderID " &
            "WHERE s.SerialNumber = @SerialNumber"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@SerialNumber", serialNumber)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' A project's batch prefix - the code before the first "-", or the first word when the
    ''' project name has no "-". "A16-Hitachi Energy" gives "A16", "A13-VARODARA" gives "A13".
    ''' </summary>
    Public Function RmaBatchPrefix(ByVal project As String) As String
        If project Is Nothing Then Return ""
        Dim text As String = project.Trim()
        If text.Length = 0 Then Return ""
        Dim cut As Integer = text.IndexOf("-"c)
        If cut < 0 Then cut = text.IndexOf(" "c)
        If cut > 0 Then text = text.Substring(0, cut)
        Return text.Trim()
    End Function

    ''' <summary>
    ''' The batch id already issued for an RMA ("" when it has never been submitted).
    ''' </summary>
    Public Function GetRmaBatchId(ByVal rmaId As Integer) As String
        Dim sqlStr As String =
            "SELECT TOP 1 BatchID FROM RMA_TrackerDetails_Items " &
            "WHERE RMAID = @RmaId AND BatchID IS NOT NULL AND LEN(BatchID) > 0"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return ""
            Return Convert.ToString(result)
        End Using
    End Function

    ''' <summary>
    ''' Every batch id already issued for a project, oldest first - the choices offered in the
    ''' detail page's Batch ID picker so an RMA can join an existing batch.
    ''' </summary>
    Public Function GetRmaBatchIdsForProject(ByVal project As String) As List(Of String)
        Dim result As New List(Of String)
        Dim prefix As String = RmaBatchPrefix(project)
        If prefix.Length = 0 Then Return result

        Dim sqlStr As String =
            "SELECT DISTINCT LTRIM(RTRIM(BatchID)) AS BatchID FROM RMA_TrackerDetails_Items " &
            "WHERE BatchID IS NOT NULL AND LTRIM(RTRIM(BatchID)) LIKE @Pattern ORDER BY 1"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@Pattern", prefix & "-%")
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    If Not IsDBNull(rdr(0)) Then result.Add(Convert.ToString(rdr(0)))
                End While
            End Using
        End Using
        Return result
    End Function

    ''' <summary>
    ''' The next batch id for a project: prefix + "-" + a 2-digit sequence that increments over
    ''' every batch already issued for that prefix, e.g. A16-01 then A16-02.
    ''' Sequences are parsed in code rather than in SQL so a stray non-numeric batch id can
    ''' never break the numbering.
    ''' </summary>
    Public Function GetNextRmaBatchId(ByVal project As String) As String
        Dim prefix As String = RmaBatchPrefix(project)
        If prefix.Length = 0 Then Return ""

        Dim maxSeq As Integer = 0
        Dim sqlStr As String =
            "SELECT DISTINCT BatchID FROM RMA_TrackerDetails_Items WHERE BatchID LIKE @Pattern"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@Pattern", prefix & "-%")
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using rdr As SqlDataReader = cmd.ExecuteReader()
                While rdr.Read()
                    If Not IsDBNull(rdr(0)) Then
                        Dim existing As String = Convert.ToString(rdr(0)).Trim()
                        If existing.Length > prefix.Length + 1 Then
                            Dim seq As Integer
                            If Integer.TryParse(existing.Substring(prefix.Length + 1), seq) AndAlso seq > maxSeq Then
                                maxSeq = seq
                            End If
                        End If
                    End If
                End While
            End Using
        End Using

        Return prefix & "-" & (maxSeq + 1).ToString("00")
    End Function

    ''' <summary>
    ''' Replaces the item rows for one batch of one RMA in a single transaction, and inserts the
    ''' supplied rows stamped with batchId (blank for a draft).
    ''' Scoped to the batch, not the whole RMA: an RMA may carry more than one batch once it has
    ''' been submitted and a further batch started, and an RMA-wide delete would wipe the batches
    ''' that are not on screen. Unbatched rows are always cleared as well - they are the working
    ''' draft being saved or promoted, so leaving them would duplicate every row on submit.
    ''' RMAID_Items is the primary key but is NOT an IDENTITY column, so ids are allocated here
    ''' under TABLOCKX, which serialises concurrent savers and prevents duplicate keys.
    ''' </summary>
    Public Sub SaveRmaTrackerItems(ByVal rmaId As Integer, ByVal items As DataTable,
                                   ByVal batchId As String, ByVal category As String)
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Dim targetBatch As String = ""
        If batchId IsNot Nothing Then targetBatch = batchId.Trim()

        Dim tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
        Try
            Using del As New SqlCommand(
                "DELETE FROM RMA_TrackerDetails_Items " &
                "WHERE RMAID = @RmaId " &
                "  AND (ISNULL(LTRIM(RTRIM(BatchID)), '') = @BatchId " &
                "       OR ISNULL(LTRIM(RTRIM(BatchID)), '') = '')",
                SigmaEmsConn, tx)
                del.Parameters.AddWithValue("@RmaId", rmaId)
                del.Parameters.AddWithValue("@BatchId", targetBatch)
                del.ExecuteNonQuery()
            End Using

            Dim nextId As Integer
            Using maxCmd As New SqlCommand(
                "SELECT ISNULL(MAX(RMAID_Items), 0) + 1 FROM RMA_TrackerDetails_Items WITH (TABLOCKX)",
                SigmaEmsConn, tx)
                nextId = Convert.ToInt32(maxCmd.ExecuteScalar())
            End Using

            Dim insertSql As String =
                "INSERT INTO RMA_TrackerDetails_Items " &
                "(RMAID_Items, RMAID, BatchID, RecivedateCategory, ProductCode, Projectdiscription, " &
                " Receivedserialnumber, Closeddate, Inwarddate) " &
                "VALUES (@ItemId, @RmaId, @BatchId, @Category, @ProductCode, @Description, " &
                "        @Serial, @ClosedDate, @InwardDate)"

            For Each row As DataRow In items.Rows
                Using ins As New SqlCommand(insertSql, SigmaEmsConn, tx)
                    ins.Parameters.AddWithValue("@ItemId", nextId)
                    ins.Parameters.AddWithValue("@RmaId", rmaId)
                    ins.Parameters.AddWithValue("@BatchId", NullIfBlank(batchId))
                    ins.Parameters.AddWithValue("@Category", NullIfBlank(category))
                    ins.Parameters.AddWithValue("@ProductCode", NullIfBlank(Convert.ToString(row("ProductCode"))))
                    ins.Parameters.AddWithValue("@Description", NullIfBlank(Convert.ToString(row("Projectdiscription"))))
                    ins.Parameters.AddWithValue("@Serial", NullIfBlank(Convert.ToString(row("Receivedserialnumber"))))
                    If IsDBNull(row("Closeddate")) Then
                        ins.Parameters.AddWithValue("@ClosedDate", DBNull.Value)
                    Else
                        ins.Parameters.AddWithValue("@ClosedDate", Convert.ToDateTime(row("Closeddate")))
                    End If
                    If IsDBNull(row("Inwarddate")) Then
                        ins.Parameters.AddWithValue("@InwardDate", DBNull.Value)
                    Else
                        ins.Parameters.AddWithValue("@InwardDate", Convert.ToDateTime(row("Inwarddate")))
                    End If
                    ins.ExecuteNonQuery()
                End Using
                nextId += 1
            Next

            tx.Commit()
        Catch
            tx.Rollback()
            Throw
        Finally
            tx.Dispose()
        End Try
    End Sub

    ''' <summary>
    ''' Persists the header values owned by the detail page: the received qty (the number of
    ''' serials scanned), the Demand loading / Routing completion flags, the moment each of
    ''' them was ticked, and the three fields the operator may correct before submission
    ''' (Recive date / ERO No / BOE). Qty and the flags are NVARCHAR columns, so the qty is
    ''' stored as text and the flags as "Yes" / "No"; the two stamps are Dates, or DBNull when
    ''' unticked. Submittiondate is not touched here - see StampRmaSubmissionDate.
    ''' </summary>
    Public Sub UpdateRmaHeaderOnSave(ByVal rmaId As Integer, ByVal receivedQty As String,
                                     ByVal demandLoading As String, ByVal routingCompletion As String,
                                     ByVal demandLoadingStamp As Object, ByVal category As String,
                                     ByVal routingCompletionStamp As Object,
                                     ByVal receiveDate As Object, ByVal eroNo As String,
                                     ByVal boe As String)
        ' The label is only refreshed when the caller could actually build one - a blank leaves
        ' the stored label alone rather than wiping it.
        Dim sqlStr As String =
            "UPDATE RMA_TrackerDetails " &
            "SET RecivedQTY = @Qty, Demandloading = @Demand, Routingcompletion = @Routing, " &
            "    DemandloadingDatetimeStamp = @DemandStamp, " &
            "    RoutingCompletionDatetimeStamp = @RoutingStamp, " &
            "    Recivedate = @Recivedate, ERONo = @EroNo, BOE = @Boe, " &
            "    RecivedateCategory = CASE WHEN LEN(@Category) > 0 THEN @Category ELSE RecivedateCategory END " &
            "WHERE RMAID = @RmaId"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@Qty", receivedQty)
            If receiveDate Is Nothing OrElse IsDBNull(receiveDate) Then
                cmd.Parameters.AddWithValue("@Recivedate", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@Recivedate", Convert.ToDateTime(receiveDate))
            End If
            cmd.Parameters.AddWithValue("@EroNo", NullIfBlank(eroNo))
            cmd.Parameters.AddWithValue("@Boe", NullIfBlank(boe))
            cmd.Parameters.AddWithValue("@Category", If(category Is Nothing, "", category))
            cmd.Parameters.AddWithValue("@Demand", demandLoading)
            cmd.Parameters.AddWithValue("@Routing", routingCompletion)
            If demandLoadingStamp Is Nothing OrElse IsDBNull(demandLoadingStamp) Then
                cmd.Parameters.AddWithValue("@DemandStamp", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@DemandStamp", Convert.ToDateTime(demandLoadingStamp))
            End If
            If routingCompletionStamp Is Nothing OrElse IsDBNull(routingCompletionStamp) Then
                cmd.Parameters.AddWithValue("@RoutingStamp", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@RoutingStamp", Convert.ToDateTime(routingCompletionStamp))
            End If
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Removes one unit from a submitted RMA and returns the number of units left on it.
    ''' Written straight through rather than staged for the next save: once an RMA is submitted
    ''' the detail page is locked and Save as Draft is gone, so this is the only remaining way
    ''' to correct the list and it has to persist by itself. RecivedQTY is recounted in the same
    ''' transaction, so the header can never disagree with the rows it counts.
    ''' </summary>
    Public Function DeleteRmaTrackerItem(ByVal rmaId As Integer, ByVal itemId As Integer) As Integer
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Dim tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
        Try
            Using del As New SqlCommand(
                "DELETE FROM RMA_TrackerDetails_Items WHERE RMAID_Items = @ItemId AND RMAID = @RmaId",
                SigmaEmsConn, tx)
                del.Parameters.AddWithValue("@ItemId", itemId)
                del.Parameters.AddWithValue("@RmaId", rmaId)
                del.ExecuteNonQuery()
            End Using

            Dim remaining As Integer
            Using cnt As New SqlCommand(
                "SELECT COUNT(*) FROM RMA_TrackerDetails_Items WHERE RMAID = @RmaId",
                SigmaEmsConn, tx)
                cnt.Parameters.AddWithValue("@RmaId", rmaId)
                remaining = Convert.ToInt32(cnt.ExecuteScalar())
            End Using

            Using upd As New SqlCommand(
                "UPDATE RMA_TrackerDetails SET RecivedQTY = @Qty WHERE RMAID = @RmaId",
                SigmaEmsConn, tx)
                upd.Parameters.AddWithValue("@Qty", remaining.ToString())
                upd.Parameters.AddWithValue("@RmaId", rmaId)
                upd.ExecuteNonQuery()
            End Using

            tx.Commit()
            Return remaining
        Catch
            tx.Rollback()
            Throw
        Finally
            tx.Dispose()
        End Try
    End Function

    ''' <summary>
    ''' Stamps Submittiondate on the detail page's Submit and returns the stored value.
    ''' Written once: the WHERE clause ignores a record that already carries a stamp, so a
    ''' later save can never move the submission time forward. GETDATE() rather than a
    ''' client-supplied value, so a mis-set workstation clock cannot date a submission.
    ''' The follow-up SELECT returns whatever is stored - the value just written, or the
    ''' original one when this was a re-submit - so the caller shows the true stamp.
    ''' </summary>
    Public Function StampRmaSubmissionDate(ByVal rmaId As Integer) As Object
        Dim sqlStr As String =
            "UPDATE RMA_TrackerDetails SET Submittiondate = GETDATE() " &
            "WHERE RMAID = @RmaId AND Submittiondate IS NULL; " &
            "SELECT Submittiondate FROM RMA_TrackerDetails WHERE RMAID = @RmaId;"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing Then Return DBNull.Value
            Return result
        End Using
    End Function

    ''' <summary>
    ''' DBNull for blank/whitespace text, so optional columns stay NULL instead of empty strings.
    ''' </summary>
    Private Function NullIfBlank(ByVal value As String) As Object
        If value Is Nothing OrElse value.Trim().Length = 0 Then Return DBNull.Value
        Return value.Trim()
    End Function

    ''' <summary>
    ''' Inwarding records for the RMA Tracker index grid, newest first.
    ''' </summary>
    Public Function GetRmaTrackerDetails() As DataTable
        Dim dt As New DataTable()
        Dim sqlStr As String =
            "SELECT RMAID, Recivedate, Project, RecivedQTY, ERONo, BOE, RecivedateCategory " &
            "FROM RMA_TrackerDetails " &
            "ORDER BY RMAID DESC"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Builds the RecivedateCategory label:
    ''' "[Receive date] - [Project] - [Qty] - [reference]".
    ''' The reference is the ERO No; BOE is used only as a fallback when ERO No is blank, and
    ''' the segment is dropped when neither is filled. The date is formatted dd-MMM-yyyy
    ''' (invariant culture) to match the existing RMATracker rows, e.g. "11-Feb-2023".
    ''' The qty segment is likewise dropped when there is no qty yet: the label is first written
    ''' at inwarding, before a single serial has been scanned, so a bare "0" would be misleading.
    ''' The detail page rebuilds the label on every save, once the scanned count is known.
    ''' Capped at 100 characters to fit RecivedateCategory NVARCHAR(100).
    ''' </summary>
    Public Function BuildRecivedateCategory(ByVal receiveDate As Date, ByVal project As String,
                                            ByVal qty As String, ByVal eroNo As String,
                                            ByVal boe As String) As String
        Dim reference As String = ""
        If eroNo IsNot Nothing AndAlso eroNo.Trim().Length > 0 Then
            reference = eroNo.Trim()
        ElseIf boe IsNot Nothing AndAlso boe.Trim().Length > 0 Then
            reference = boe.Trim()
        End If

        Dim projectText As String = ""
        If project IsNot Nothing Then projectText = project.Trim()

        Dim qtyText As String = ""
        If qty IsNot Nothing Then qtyText = qty.Trim()
        Dim qtyValue As Integer
        If Not Integer.TryParse(qtyText, qtyValue) OrElse qtyValue <= 0 Then qtyText = ""

        Dim category As String =
            receiveDate.ToString("dd-MMM-yyyy", Globalization.CultureInfo.InvariantCulture) &
            " - " & projectText
        If qtyText.Length > 0 Then category = category & " - " & qtyText
        If reference.Length > 0 Then category = category & " - " & reference

        If category.Length > 100 Then category = category.Substring(0, 100)
        Return category
    End Function

    ''' <summary>
    ''' Saves one RMA inwarding record and returns the generated RMAID.
    ''' Recivedate is the date the operator picked on the form. RecivedateCategory is
    ''' derived here - see BuildRecivedateCategory.
    ''' Submittiondate is deliberately left NULL: it marks the detail page's Submit, not the
    ''' creation of the record, and NULL is what keeps the detail page's header fields
    ''' editable until then - see StampRmaSubmissionDate.
    ''' Relies on RMAID being IDENTITY - see sql/RMA_TrackerDetails_Identity.sql.
    ''' </summary>
    Public Function InsertRmaTrackerDetail(ByVal receiveDate As Date, ByVal project As String,
                                           ByVal eroNo As String, ByVal boe As String) As Integer
        ' BOE is optional - store NULL rather than an empty string when it is left blank.
        Dim boeParam As Object = DBNull.Value
        If boe IsNot Nothing AndAlso boe.Trim().Length > 0 Then boeParam = boe.Trim()

        ' RecivedQTY is deliberately not written - qty is no longer captured at inwarding,
        ' so the column stays NULL rather than holding a made-up value.
        Dim sqlStr As String =
            "INSERT INTO RMA_TrackerDetails (Recivedate, Project, ERONo, BOE, RecivedateCategory) " &
            "VALUES (@Recivedate, @Project, @EroNo, @Boe, @Category); " &
            "SELECT CAST(SCOPE_IDENTITY() AS INT);"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@Recivedate", receiveDate)
            cmd.Parameters.AddWithValue("@Project", project)
            cmd.Parameters.AddWithValue("@EroNo", eroNo)
            cmd.Parameters.AddWithValue("@Boe", boeParam)
            ' No qty at inwarding time - the detail page fills it in on the first save.
            cmd.Parameters.AddWithValue("@Category", BuildRecivedateCategory(receiveDate, project, "", eroNo, boe))
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result As Object = cmd.ExecuteScalar()
            If result Is Nothing OrElse IsDBNull(result) Then Return 0
            Return Convert.ToInt32(result)
        End Using
    End Function

    ''' <summary>
    ''' Deletes one RMA inwarding record and every item row filed under it, in a single
    ''' transaction - a header without its items, or items orphaned from their header, would be
    ''' worse than either the record or nothing at all. Items go first: RMAID is the link
    ''' between the two tables, so deleting the header first would leave nothing to find them by.
    ''' Returns the number of item rows removed with it, for the caller's confirmation message.
    ''' </summary>
    Public Function DeleteRmaTrackerDetail(ByVal rmaId As Integer) As Integer
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

        Dim tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
        Try
            Dim itemsDeleted As Integer
            Using del As New SqlCommand("DELETE FROM RMA_TrackerDetails_Items WHERE RMAID = @RmaId",
                                        SigmaEmsConn, tx)
                del.Parameters.AddWithValue("@RmaId", rmaId)
                itemsDeleted = del.ExecuteNonQuery()
            End Using

            Using del As New SqlCommand("DELETE FROM RMA_TrackerDetails WHERE RMAID = @RmaId",
                                        SigmaEmsConn, tx)
                del.Parameters.AddWithValue("@RmaId", rmaId)
                del.ExecuteNonQuery()
            End Using

            tx.Commit()
            Return itemsDeleted
        Catch
            tx.Rollback()
            Throw
        Finally
            tx.Dispose()
        End Try
    End Function

    ''' <summary>
    ''' The customer half of a "CODE-Customer" project name - "A16-Hitachi Energy" gives
    ''' "Hitachi Energy". Mirror of RmaBatchPrefix, which returns the code half, and it cuts on
    ''' the same delimiters in the same order so the two can never disagree about where the code
    ''' ends. Returns "" when there is no delimiter at all: a bare code carries no customer name,
    ''' and "" is honest where echoing the code back as a customer would not be.
    ''' </summary>
    Public Function RmaCustomerName(ByVal project As String) As String
        If project Is Nothing Then Return ""
        Dim text As String = project.Trim()
        If text.Length = 0 Then Return ""
        Dim cut As Integer = text.IndexOf("-"c)
        If cut < 0 Then cut = text.IndexOf(" "c)
        If cut < 0 Then Return ""
        Return text.Substring(cut + 1).Trim()
    End Function

    ''' <summary>
    ''' A nullable column as trimmed text - Nothing and DBNull both become "", so a missing value
    ''' renders as an empty cell instead of throwing when the grid formats it.
    ''' </summary>
    Private Function TextOrEmpty(ByVal value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return ""
        Return Convert.ToString(value).Trim()
    End Function

    ''' <summary>
    ''' A nullable date column as "dd-MMM-yyyy", DBNull becoming "". InvariantCulture so the
    ''' month abbreviation and field order do not shift with the operator's locale - this text
    ''' goes onto a sheet the customer reads, where "03-02-2026" would be ambiguous. Date only,
    ''' matching how the inwarding screen stores and shows Recivedate.
    ''' </summary>
    Private Function DateOrEmpty(ByVal value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return ""
        Return Convert.ToDateTime(value).ToString("dd-MMM-yyyy", Globalization.CultureInfo.InvariantCulture)
    End Function

    ''' <summary>
    ''' The customers the Thales tracker covers, as LIKE patterns against
    ''' RMA_TrackerDetails.Project - which carries the customer name in its second half, e.g.
    ''' "T05-Thales" or "TR1-Trixell".
    '''
    ''' More than one pattern because the customer name alone does not identify the tracker.
    ''' Trixell is a Thales joint venture and its projects are named "TR1-Trixell", with no
    ''' "Thales" anywhere in the string - matching on that word alone sends them to the Industrial
    ''' tab. Any other customer that belongs on the Thales sheet needs adding here, not to a
    ''' WHERE clause.
    '''
    ''' The Industrial tracker is the exact complement of this list, so a project belongs to
    ''' precisely one tab: adding a pattern here removes those records from Industrial in the same
    ''' change, and nothing can end up on both or neither.
    '''
    ''' SQL Server's default collation is case-insensitive, so casing in the stored name does not
    ''' matter.
    ''' </summary>
    Private Shared Function ThalesCustomerMatches() As String()
        Return New String() {"%Thales%", "%Trixell%"}
    End Function

    ''' <summary>
    ''' Rows for a tracker grid on RMATrackerDetails, joined on RMAID.
    '''
    ''' thalesOnly True gives the Thales tab its records; False gives the Industrial tab everything
    ''' that is not Thales. The two are complements, so between them they cover every RMA record
    ''' exactly once - no unit is missing from both tabs, and none is counted twice.
    '''
    ''' One row per unit, not per inwarding record: RMA_TrackerDetails_Items holds one row per
    ''' received unit and RMA_TrackerDetails holds the header it belongs to, so the join is the
    ''' many side driving. That matches the customer sheet, whose rows are units - it carries a
    ''' serial number and a failure per line, not per consignment.
    '''
    ''' Sources, per template column:
    '''   Customer, Project code  - RMA_TrackerDetails.Project, which stores the MasterList
    '''                            project name as "CODE-Customer" (e.g. "A16-Hitachi Energy").
    '''                            The customer half feeds Customer, the code half feeds Project
    '''                            code. The inwarding combo is a DropDownList over that master
    '''                            list, so Project is never free text - see
    '''                            FrmRmaTracker.LoadProjects.
    '''   Product code            - RMA_TrackerDetails_Items.ProductCode
    '''   Product description     - RMA_TrackerDetails_Items.Projectdiscription. The column is
    '''                            spelled that way in the table (and means product, not
    '''                            project); it is not a typo here.
    '''   ERO number, BOE         - RMA_TrackerDetails.ERONo and .BOE
    '''   Centum Received Date    - RMA_TrackerDetails.Recivedate, rendered dd-MMM-yyyy
    '''   Customer serial number  - RMA_TrackerDetails_Items.Receivedserialnumber
    '''   RMA centum serial number- resolved from the customer serial through the sub-assembly
    '''                            marriage: the customer serial is matched against
    '''                            WorkOrderOpSerialNbSubAssemblies.SubAssemblySerialNb, and the
    '''                            married WorkOrderOpSerialNbs.SerialNumber is the Centum serial
    '''                            shown here. Same direction as
    '''                            GetCentumSerialNumberForCustomerSerialNumber, which is the
    '''                            existing definition of this lookup.
    '''
    '''                            Exactly one serial, never a list. A customer serial can match
    '''                            several marriage rows - one per operation the board passed, and
    '''                            more if it was re-married - and the latest wins: OutDateTime
    '''                            descending, with WorkOrderOpSerialNbID as the tiebreaker for
    '''                            rows that never got stamped.
    '''
    '''                            TOP 1 also makes this safe as a scalar subquery. Returning more
    '''                            than one row here would fail the whole grid load, not just this
    '''                            cell.
    '''
    '''                            Left as a correlated subquery rather than a join so a serial
    '''                            with no marriage still yields its row, with this cell empty,
    '''                            instead of dropping the unit from the tracker.
    '''   RPB W/O                 - the most recent WorkOrder of the RMA centum serial, reached
    '''                            down the real key chain: WorkOrderOpSerialNbs ->
    '''                            WorkOrderOperations -> WorkOrder. The inner IN resolves the
    '''                            centum serial(s) for this row the same way the RMA centum
    '''                            serial column does; the latest WorkOrderDate wins.
    '''
    '''                            No SubAssemblyProductCode = ProductCode join here. Matching on
    '''                            a product code finds every work order that ever built that
    '''                            product; going through WorkOrderOperationID finds the work
    '''                            order this actual board was built on.
    '''
    '''                            The sub-assembly table appears only inside the IN. Once the
    '''                            parent serial is known it adds nothing to the outer query -
    '''                            every parent the IN returns already has a marriage, which is
    '''                            how it was found.
    '''                            TOP 1 with ORDER BY rather than comparing against a repeated
    '''                            MAX(WorkOrderDate) subquery - same row, one pass, and it cannot
    '''                            return two rows and fail as a scalar subquery when two work
    '''                            orders share the newest date.
    '''   Stage                   - WorkOrderSerialNos.WipStage of the RMA CENTUM serial, not of
    '''                            the customer serial. The customer serial is only the marriage
    '''                            key: it resolves to the parent Centum serial, and that parent
    '''                            is what WorkOrderSerialNos tracks a WIP stage for. Looking the
    '''                            customer serial up directly finds nothing unless it happens to
    '''                            also exist as a Centum serial.
    '''
    '''                            Falling
    '''                            back to SigmaEms_Archive.dbo.WorkOrderSerialNos - RMA'd boards
    '''                            are old enough to have been archived, which is why
    '''                            getWipStageForASerialNb unions the two as well. The live table
    '''                            wins where a serial is in both; the pref column makes that
    '''                            deterministic rather than trusting UNION ALL's order.
    '''                            The value keeps its op-seq prefix, e.g. "320-PCBA QC", because
    '''                            that is how WipStage is stored.
    '''   Sl no.                  - a display counter over the returned rows, matching the
    '''                            customer sheet's row numbering. Not RMAID.
    '''
    ''' The Project split runs in VB, not T-SQL, so RmaBatchPrefix stays the single definition of
    ''' where the code ends - restating the delimiter rule in SQL is how the two quietly drift
    ''' apart.
    '''
    ''' Filtered in SQL rather than fetched and discarded in memory - see
    ''' ThalesCustomerMatches for which projects count as Thales.
    '''
    ''' INNER JOIN, so an inwarding header with no units recorded yet contributes no row. Column
    ''' names are the DataPropertyName values RMATrackerDetails binds to. Columns the operator
    ''' fills in are deliberately absent - RMATrackerDetails.AddEntryColumns adds those from its
    ''' own ColKind list, so the editable set is defined in one place rather than half here.
    ''' </summary>
    Public Function GetRmaTrackerRows(ByVal thalesOnly As Boolean) As DataTable
        Dim src As New DataTable()

        ' One LIKE per Thales customer pattern, OR'd together; the Industrial tab takes the exact
        ' negation. ISNULL so a project with no name lands in Industrial rather than vanishing from
        ' both tabs - NOT (NULL LIKE ...) is NULL, which no WHERE clause keeps.
        Dim patterns As String() = ThalesCustomerMatches()
        Dim tests As New List(Of String)
        For i As Integer = 0 To patterns.Length - 1
            tests.Add("ISNULL(h.Project, '') LIKE @c" & i)
        Next
        Dim customerTest As String = "(" & String.Join(" OR ", tests.ToArray()) & ")"

        Dim sqlStr As String =
            "SELECT i.RMAID, h.Project, i.ProductCode, i.Projectdiscription, " &
            "       h.ERONo, h.BOE, h.Recivedate, i.Receivedserialnumber, " &
            "       (SELECT TOP 1 sn.SerialNumber " &
            "          FROM WorkOrderOpSerialNbSubAssemblies AS sa " &
            "               INNER JOIN WorkOrderOpSerialNbs AS sn " &
            "                       ON sa.WorkOrderOpSerialNbID = sn.WorkOrderOpSerialNbID " &
            "         WHERE sa.SubAssemblySerialNb = i.Receivedserialnumber " &
            "         ORDER BY sn.OutDateTime DESC, sn.WorkOrderOpSerialNbID DESC) AS CentumSerialNumber, " &
            "       (SELECT TOP 1 x.WipStage FROM ( " &
            "            SELECT 1 AS pref, w.WipStage " &
            "              FROM WorkOrderOpSerialNbSubAssemblies AS ssa " &
            "                   INNER JOIN WorkOrderOpSerialNbs AS ssn " &
            "                           ON ssa.WorkOrderOpSerialNbID = ssn.WorkOrderOpSerialNbID " &
            "                   INNER JOIN WorkOrderSerialNos AS w " &
            "                           ON w.SerialNumber = ssn.SerialNumber " &
            "             WHERE ssa.SubAssemblySerialNb = i.Receivedserialnumber " &
            "            UNION ALL " &
            "            SELECT 2 AS pref, a.WipStage " &
            "              FROM WorkOrderOpSerialNbSubAssemblies AS asa " &
            "                   INNER JOIN WorkOrderOpSerialNbs AS asn " &
            "                           ON asa.WorkOrderOpSerialNbID = asn.WorkOrderOpSerialNbID " &
            "                   INNER JOIN SigmaEms_Archive.dbo.WorkOrderSerialNos AS a " &
            "                           ON a.SerialNumber = asn.SerialNumber " &
            "             WHERE asa.SubAssemblySerialNb = i.Receivedserialnumber " &
            "        ) AS x ORDER BY x.pref) AS WipStage, " &
            "       (SELECT TOP 1 wo.WorkOrderNumber " &
            "          FROM WorkOrderOpSerialNbs AS rsn " &
            "               INNER JOIN WorkOrderOperations AS rop " &
            "                       ON rsn.WorkOrderOperationID = rop.WorkOrderOperationID " &
            "               INNER JOIN WorkOrder AS wo " &
            "                       ON rop.WorkOrderID = wo.WorkOrderID " &
            "         WHERE rsn.SerialNumber IN ( " &
            "               SELECT csn.SerialNumber " &
            "                 FROM WorkOrderOpSerialNbSubAssemblies AS csa " &
            "                      INNER JOIN WorkOrderOpSerialNbs AS csn " &
            "                              ON csa.WorkOrderOpSerialNbID = csn.WorkOrderOpSerialNbID " &
            "                WHERE csa.SubAssemblySerialNb = i.Receivedserialnumber) " &
            "         ORDER BY wo.WorkOrderDate DESC) AS RpbWorkOrder " &
            "FROM RMA_TrackerDetails_Items AS i " &
            "     INNER JOIN RMA_TrackerDetails AS h ON h.RMAID = i.RMAID " &
            "WHERE " & If(thalesOnly, "", "NOT ") & customerTest & " " &
            "ORDER BY i.RMAID, i.RMAID_Items"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            For i As Integer = 0 To patterns.Length - 1
                cmd.Parameters.AddWithValue("@c" & i, patterns(i))
            Next
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(src)
            End Using
        End Using

        Dim dt As New DataTable("ThalesTracker")
        ' The save key for each row - RMA_TrackerDetails_Items.RMAID, i.e. the RMAID carried by
        ' the item row that Receivedserialnumber identifies. Not displayed.
        '
        ' Taken from the item, not the header: the item row is what a grid row IS, so its own
        ' RMAID is the one the row's edits belong under. The INNER JOIN equates i.RMAID and
        ' h.RMAID, so this returns the same value - but it no longer depends on the header for it,
        ' and a serial that has been returned more than once keeps each visit under its own RMAID.
        dt.Columns.Add("RMAID", GetType(Integer))
        dt.Columns.Add("RmId", GetType(String))
        dt.Columns.Add("Customer", GetType(String))
        dt.Columns.Add("ProjectCode", GetType(String))
        dt.Columns.Add("ProductPartNo", GetType(String))
        dt.Columns.Add("ModelName", GetType(String))
        dt.Columns.Add("ERONo", GetType(String))
        dt.Columns.Add("BOENo", GetType(String))
        dt.Columns.Add("CentumReceivedDate", GetType(String))
        dt.Columns.Add("CustomerSerialNumber", GetType(String))
        dt.Columns.Add("SIGMASerialNo", GetType(String))
        dt.Columns.Add("Stage", GetType(String))
        dt.Columns.Add("RPBWO", GetType(String))

        Dim slNo As Integer = 0
        For Each row As DataRow In src.Rows
            Dim project As String = TextOrEmpty(row("Project"))
            slNo += 1
            dt.Rows.Add(row("RMAID"),
                        slNo.ToString(),
                        RmaCustomerName(project),
                        RmaBatchPrefix(project),
                        TextOrEmpty(row("ProductCode")),
                        TextOrEmpty(row("Projectdiscription")),
                        TextOrEmpty(row("ERONo")),
                        TextOrEmpty(row("BOE")),
                        DateOrEmpty(row("Recivedate")),
                        TextOrEmpty(row("Receivedserialnumber")),
                        TextOrEmpty(row("CentumSerialNumber")),
                        TextOrEmpty(row("WipStage")),
                        TextOrEmpty(row("RpbWorkOrder")))
        Next
        Return dt
    End Function

    ''' <summary>
    ''' Everything already saved for one tracker table, keyed by RMAID - one row per inwarding
    ''' record. Each tab passes its own table: the Thales and Industrial trackers do not share
    ''' storage, and their column names differ.
    '''
    ''' SELECT * is deliberate here. RMATrackerDetails decides which columns it fills in, from its
    ''' own SavedColumns list, and merges the ones it recognises - naming them again would put the
    ''' saved set in two places and guarantee they drift. A column added to
    ''' RMA_TrackerDetails_Thales and to SavedColumns needs no change in this method.
    ''' </summary>
    ''' <summary>
    ''' Rejects anything that is not a plain SQL identifier.
    '''
    ''' Table and column names cannot be parameterised, so they are concatenated into the SQL.
    ''' Every caller passes a compile-time constant from RMATrackerDetails, but this is what keeps
    ''' that safe if one ever does not.
    ''' </summary>
    Private Shared Sub RequireSafeIdentifier(ByVal name As String, ByVal what As String)
        If name Is Nothing OrElse
           Not System.Text.RegularExpressions.Regex.IsMatch(name, "^[A-Za-z_][A-Za-z0-9_]*$") Then
            Throw New ArgumentException("Unsafe " & what & " name: " & Convert.ToString(name))
        End If
    End Sub

    Public Function GetRmaTrackerSaved(ByVal tableName As String) As DataTable
        RequireSafeIdentifier(tableName, "tracker table")
        Dim dt As New DataTable("TrackerSaved")
        Using cmd As New SqlCommand("SELECT * FROM dbo.[" & tableName & "]", SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ''' <summary>
    ''' Writes the RMA centum serial onto an existing tracker row, without creating one.
    '''
    ''' Both trackers store that serial, so when it resolves to a new value the copy held in each
    ''' is stale - not just the one on the tab being saved. UPDATE only, never an upsert: a
    ''' tracker with no row for this RMAID has nothing to correct and must not gain an otherwise
    ''' empty row.
    '''
    ''' The column name differs per table, which is why it is a parameter.
    ''' </summary>
    Public Sub UpdateTrackerCentumSerial(ByVal tableName As String, ByVal columnName As String,
                                         ByVal rmaId As Integer, ByVal serial As String)
        RequireSafeIdentifier(tableName, "tracker table")
        RequireSafeIdentifier(columnName, "tracker column")

        Dim sqlStr As String =
            "UPDATE dbo.[" & tableName & "] SET [" & columnName & "] = @Serial WHERE RMAID = @RmaId"
        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            If serial Is Nothing OrElse serial.Trim().Length = 0 Then
                cmd.Parameters.AddWithValue("@Serial", DBNull.Value)
            Else
                cmd.Parameters.AddWithValue("@Serial", serial.Trim())
            End If
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    ''' <summary>
    ''' Saves one tracker row - the operator-entered columns for a single received unit.
    '''
    ''' Update-then-insert rather than MERGE: it is a single-row upsert on the primary key, and
    ''' the two-statement form is easier to read and free of MERGE's edge cases.
    '''
    ''' The keys are RMA_TrackerDetails_Thales column names, supplied by RMATrackerDetails'
    ''' SavedColumns map rather than by anything typed on screen. They are still checked against a
    ''' plain identifier pattern before going into the SQL: values are parameterised and column
    ''' names cannot be, so the guard is what keeps that true if this is ever called from
    ''' somewhere less careful.
    '''
    ''' The table carries no ModifiedBy/ModifiedOn, so this records no audit trail. Add those two
    ''' columns and they can be written here.
    ''' </summary>
    ''' <param name="rmaId">RMA_TrackerDetails.RMAID - the key the row is stored under.</param>
    ''' <param name="values">RMA_TrackerDetails_Thales column name to value. Nothing and blank
    ''' both become DBNull.</param>
    Public Sub SaveRmaTrackerRow(ByVal tableName As String,
                                ByVal rmaId As Integer,
                                ByVal values As Dictionary(Of String, Object))
        RequireSafeIdentifier(tableName, "tracker table")
        If values Is Nothing OrElse values.Count = 0 Then Exit Sub

        Dim names As New List(Of String)
        For Each key As String In values.Keys
            RequireSafeIdentifier(key, "tracker column")
            names.Add(key)
        Next

        Dim sets As New List(Of String)
        Dim cols As New List(Of String)
        Dim vals As New List(Of String)
        For i As Integer = 0 To names.Count - 1
            sets.Add("[" & names(i) & "] = @p" & i)
            cols.Add("[" & names(i) & "]")
            vals.Add("@p" & i)
        Next

        Dim sqlStr As String =
            "UPDATE dbo.[" & tableName & "] SET " & String.Join(", ", sets.ToArray()) &
            " WHERE RMAID = @RmaId; " &
            "IF @@ROWCOUNT = 0 " &
            "INSERT INTO dbo.[" & tableName & "] (RMAID, " & String.Join(", ", cols.ToArray()) &
            ") VALUES (@RmaId, " & String.Join(", ", vals.ToArray()) & ");"

        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.CommandType = CommandType.Text
            cmd.Parameters.AddWithValue("@RmaId", rmaId)
            For i As Integer = 0 To names.Count - 1
                Dim v As Object = values(names(i))
                ' An empty cell is stored as NULL, not "" - the column genuinely has no value, and
                ' NULL is what the sheet renders as blank.
                If v Is Nothing OrElse IsDBNull(v) OrElse
                   (TypeOf v Is String AndAlso CStr(v).Trim().Length = 0) Then
                    cmd.Parameters.AddWithValue("@p" & i, DBNull.Value)
                Else
                    cmd.Parameters.AddWithValue("@p" & i, v)
                End If
            Next
            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
            cmd.ExecuteNonQuery()
        End Using
    End Sub

#End Region


    ' --- DANA auto label printing (view dbo.DANA_Serial_Numer_EWP) ---
    ' The DANA label printer is bound to that one fixed view, whose WHERE clause carries a hardcoded
    ' work order number. Pointing the printer at a different work order therefore means rewriting the
    ' literal inside the view, which is DDL and cannot be parameterized - UpdateDanaEwpViewWorkOrder
    ' whitelists the work order number instead. Driven from FrmDANA_Auto_Lable_Printing.

    Public Const DanaEwpViewName As String = "dbo.DANA_Serial_Numer_EWP"

    ' Matches the work order literal in the view's WHERE clause, e.g. WorkOrderNumber = 'E26000166-01'.
    ' The bare column name in the SELECT list has no "= '...'" after it, so it is not matched.
    Private Const DanaWoLiteralPattern As String = "WorkOrderNumber\s*=\s*'(?<wo>[^']*)'"

    ' Returns the live CREATE VIEW text for the DANA view, or "" if the view does not exist.
    Private Function GetDanaEwpViewDefinition() As String
        Using cmd As New SqlCommand("SELECT definition FROM sys.sql_modules WHERE object_id = OBJECT_ID(@ViewName)", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@ViewName", DanaEwpViewName)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Dim result = cmd.ExecuteScalar()
            If result Is Nothing OrElse result Is DBNull.Value Then Return ""
            Return result.ToString()
        End Using
    End Function

    ' Returns the work order number the DANA view is currently pinned to, or "" if it cannot be read
    ' (view missing, or its WHERE clause no longer has exactly one work order condition).
    Public Function GetDanaEwpViewWorkOrder() As String
        Try
            Dim definition As String = GetDanaEwpViewDefinition()
            If definition = "" Then Return ""
            Dim matches = System.Text.RegularExpressions.Regex.Matches(definition, DanaWoLiteralPattern,
                                                                      System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            If matches.Count <> 1 Then Return ""
            Return matches(0).Groups("wo").Value
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ' Number of serial numbers the DANA view will expose for woNb - i.e. how many labels the printer
    ' will see. A valid work order with 0 serials is the failure the operator needs to notice.
    Public Function GetDanaEwpSerialCount(ByVal woNb As String) As Integer
        Dim query As String = "SELECT COUNT(*) FROM WorkOrderSerialNos s INNER JOIN WorkOrder w ON s.WorkOrderID = w.WorkOrderID " &
                              "WHERE w.WorkOrderNumber = @WoNb"
        Try
            Using cmd As New SqlCommand(query, SigmaEmsConn)
                cmd.Parameters.AddWithValue("@WoNb", woNb)
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        Catch ex As Exception
            Return 0
        End Try
    End Function

    ' True if woNb is an exact WorkOrder.WorkOrderNumber, split-batch "-NN" suffix included.
    Public Function DoesWorkOrderNumberExist(ByVal woNb As String) As Boolean
        Using cmd As New SqlCommand("SELECT COUNT(*) FROM WorkOrder WHERE WorkOrderNumber = @WoNb", SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WoNb", woNb)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    ' Repoints the DANA view at woNb by rewriting the work order literal in its WHERE clause and
    ' running ALTER VIEW. Returns False with errMsg set - and leaves the view untouched - if the
    ' number fails validation, the work order does not exist, or the view is not in the expected
    ' shape. The live definition is read and rewritten rather than a copy of the view body being
    ' held here, so a later change to the view's SELECT list survives this update.
    Public Function UpdateDanaEwpViewWorkOrder(ByVal woNb As String, ByRef errMsg As String) As Boolean
        errMsg = ""
        woNb = If(woNb, "").Trim()

        If woNb = "" Then
            errMsg = "Enter a work order number."
            Return False
        End If

        ' The work order number is concatenated into DDL, which SQL Server will not accept as a
        ' parameter. Anything outside this character set is rejected outright rather than escaped -
        ' no quote can reach the ALTER VIEW text.
        If Not System.Text.RegularExpressions.Regex.IsMatch(woNb, "^[A-Za-z0-9][A-Za-z0-9\-_/\.]{0,49}$") Then
            errMsg = "Invalid work order number: " & woNb
            Return False
        End If

        Try
            If Not DoesWorkOrderNumberExist(woNb) Then
                errMsg = "Work order " & woNb & " does not exist in SigmaEms."
                Return False
            End If

            Dim definition As String = GetDanaEwpViewDefinition()
            If definition = "" Then
                errMsg = "View " & DanaEwpViewName & " was not found."
                Return False
            End If

            Dim matches = System.Text.RegularExpressions.Regex.Matches(definition, DanaWoLiteralPattern,
                                                                      System.Text.RegularExpressions.RegexOptions.IgnoreCase)
            If matches.Count <> 1 Then
                errMsg = "View " & DanaEwpViewName & " has " & matches.Count & " work order conditions - expected exactly 1. " &
                         "It has been changed; update it manually."
                Return False
            End If

            Dim alterSql As String = System.Text.RegularExpressions.Regex.Replace(
                definition, DanaWoLiteralPattern, "WorkOrderNumber = '" & woNb & "'",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase)

            alterSql = System.Text.RegularExpressions.Regex.Replace(
                alterSql, "^\s*CREATE\s+VIEW", "ALTER VIEW",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase)

            If Not System.Text.RegularExpressions.Regex.IsMatch(alterSql, "^\s*ALTER\s+VIEW",
                                                               System.Text.RegularExpressions.RegexOptions.IgnoreCase) Then
                errMsg = "View " & DanaEwpViewName & " does not start with CREATE VIEW; update it manually."
                Return False
            End If

            Using cmd As New SqlCommand(alterSql, SigmaEmsConn)
                cmd.CommandType = CommandType.Text
                If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
                cmd.ExecuteNonQuery()
            End Using

            ' Read it back - a silent no-op here would leave the printer on the previous work order.
            If String.Compare(GetDanaEwpViewWorkOrder(), woNb, True) <> 0 Then
                errMsg = "View " & DanaEwpViewName & " did not take the new work order number."
                Return False
            End If

            Return True
        Catch ex As Exception
            errMsg = ex.Message
            Return False
        End Try
    End Function

    Public Function GetNiceLabelProjects() As DataTable
        Dim dt As New DataTable()
        Dim cmd As New SqlCommand(
            "SELECT ProjectName, CurrentWorkOrder, UpdatedBy, UpdatedAt " &
            "FROM Tbl_NiceLabelPrintConfig ORDER BY ProjectName", SigmaEmsConn)
        Dim da As New SqlDataAdapter(cmd)
        da.Fill(dt)
        Return dt
    End Function

    Public Sub ApplyNiceLabelProject(ByVal projectName As String, ByVal workOrder As String, ByVal updatedBy As String)
        Dim templateCmd As New SqlCommand(
            "SELECT QueryTemplate FROM Tbl_NiceLabelPrintConfig WHERE ProjectName = @ProjectName", SigmaEmsConn)
        templateCmd.Parameters.AddWithValue("@ProjectName", projectName)
        Dim template As String = Convert.ToString(templateCmd.ExecuteScalar())
        If String.IsNullOrWhiteSpace(template) Then
            Throw New Exception("Query template not found for project: " & projectName)
        End If

        Dim normalizedTemplate As String = template.Replace("'{WO}'", "{WO}")
        Dim finalQuery As String = normalizedTemplate.Replace("{WO}", "'" & workOrder.Replace("'", "''") & "'")
        Dim alterCmd As New SqlCommand("ALTER VIEW NiceLabel_ActivePrint AS " & finalQuery, SigmaEmsConn)
        alterCmd.ExecuteNonQuery()

        Dim updateCmd As New SqlCommand(
            "UPDATE Tbl_NiceLabelPrintConfig SET CurrentWorkOrder = @WO, UpdatedBy = @By, UpdatedAt = GETDATE() " &
            "WHERE ProjectName = @ProjectName", SigmaEmsConn)
        updateCmd.Parameters.AddWithValue("@WO", workOrder)
        updateCmd.Parameters.AddWithValue("@By", updatedBy)
        updateCmd.Parameters.AddWithValue("@ProjectName", projectName)
        updateCmd.ExecuteNonQuery()
    End Sub

    Public Sub AddNiceLabelProject(ByVal projectName As String, ByVal queryTemplate As String)
        Dim cmd As New SqlCommand(
            "IF EXISTS (SELECT 1 FROM Tbl_NiceLabelPrintConfig WHERE ProjectName = @ProjectName) " &
            "    UPDATE Tbl_NiceLabelPrintConfig SET QueryTemplate = @QueryTemplate, ViewName = 'NiceLabel_ActivePrint' WHERE ProjectName = @ProjectName " &
            "ELSE " &
            "    INSERT INTO Tbl_NiceLabelPrintConfig (ProjectName, QueryTemplate, ViewName) VALUES (@ProjectName, @QueryTemplate, 'NiceLabel_ActivePrint')",
            SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProjectName", projectName)
        cmd.Parameters.AddWithValue("@QueryTemplate", queryTemplate)
        cmd.ExecuteNonQuery()
    End Sub

    Public Function GetNiceLabelQueryTemplate(ByVal projectName As String) As String
        Dim cmd As New SqlCommand(
            "SELECT QueryTemplate FROM Tbl_NiceLabelPrintConfig WHERE ProjectName = @ProjectName",
            SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProjectName", projectName)
        Return Convert.ToString(cmd.ExecuteScalar())
    End Function

    Public Sub DeleteNiceLabelProject(ByVal projectName As String)
        Dim cmd As New SqlCommand(
            "DELETE FROM Tbl_NiceLabelPrintConfig WHERE ProjectName = @ProjectName",
            SigmaEmsConn)
        cmd.Parameters.AddWithValue("@ProjectName", projectName)
        cmd.ExecuteNonQuery()
    End Sub

    ' Credit Plan upload: replace-all semantics — both tables are cleared and
    ' repopulated from the uploaded sheet (+ its subassembly lookup) in one transaction.
    Public Shared Function StripProcessSuffix(itemNo As String) As String
        Return System.Text.RegularExpressions.Regex.Replace(If(itemNo, "").Trim(), "_(SMT|PTH|TH)$", "",
                                                            System.Text.RegularExpressions.RegexOptions.IgnoreCase)
    End Function

    Private Function GetExistingProductCodes(codes As IEnumerable(Of String)) As HashSet(Of String)
        Dim found As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim list As List(Of String) = codes.Where(Function(c) c <> "").Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        For start As Integer = 0 To list.Count - 1 Step 1000
            Dim chunk = list.Skip(start).Take(1000).ToList()
            Using cmd As New SqlCommand()
                cmd.Connection = SigmaEmsConn
                Dim names As New List(Of String)
                For i = 0 To chunk.Count - 1
                    names.Add("@P" & i)
                    cmd.Parameters.AddWithValue("@P" & i, chunk(i))
                Next
                cmd.CommandText = "SELECT DISTINCT LTRIM(RTRIM(ProductCode)) FROM Products WHERE LTRIM(RTRIM(ProductCode)) IN (" & String.Join(",", names) & ")"
                Using rdr As SqlDataReader = cmd.ExecuteReader()
                    While rdr.Read()
                        found.Add(rdr.GetString(0))
                    End While
                End Using
            End Using
        Next
        Return found
    End Function

    Public Function SaveCreditPlanData(dt As DataTable, uploadedBy As String, ByRef errMsg As String, ByRef skipped As List(Of String)) As Boolean
        errMsg = ""
        skipped = New List(Of String)

        ' Subassembly data lives on a different SQL Server (CENDBS\LNDB), so it can't be
        ' part of the same transaction as the Tbl_CreditPlan writes below. Fetch it first -
        ' if this fails, nothing in Tbl_CreditPlan/Tbl_CreditPlanSubassembly is touched.
        Dim distinctFgItems As New List(Of String)
        Dim seenFg As New HashSet(Of String)
        For Each row As DataRow In dt.Rows
            Dim fg As String = row("FGItemNo").ToString()
            If Not String.IsNullOrWhiteSpace(fg) AndAlso seenFg.Add(fg) Then
                distinctFgItems.Add(fg)
            End If
        Next

        Dim subassemblyData As DataTable
        Try
            subassemblyData = GetSubassembliesForFgItems(distinctFgItems)
        Catch ex As Exception
            errMsg = "Subassembly lookup failed: " & ex.Message
            Return False
        End Try

        Dim allCodes As New List(Of String)
        For Each fg As String In distinctFgItems : allCodes.Add(StripProcessSuffix(fg)) : Next
        For Each childRow As DataRow In subassemblyData.Rows : allCodes.Add(StripProcessSuffix(childRow("SubassemblyItemNo").ToString())) : Next
        Dim inMaster As HashSet(Of String)
        Try
            inMaster = GetExistingProductCodes(allCodes)
        Catch ex As Exception
            errMsg = "Product master check failed: " & ex.Message
            Return False
        End Try

        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                Using delChildCmd As New SqlCommand("DELETE FROM Tbl_CreditPlanSubassembly", SigmaEmsConn, tx)
                    delChildCmd.ExecuteNonQuery()
                End Using

                Using delCmd As New SqlCommand("DELETE FROM Tbl_CreditPlan", SigmaEmsConn, tx)
                    delCmd.ExecuteNonQuery()
                End Using

                Dim insertSql As String = "
                    INSERT INTO Tbl_CreditPlan
                        (Project, FGItemNo, FGItemDescription, UnitPrice, PlanQty, PlanRevenue, UploadedBy, UploadedAt)
                    VALUES
                        (@Project, @FGItemNo, @FGItemDescription, @UnitPrice, @PlanQty, @PlanRevenue, @UploadedBy, GETDATE());
                    SELECT CAST(SCOPE_IDENTITY() AS INT);"

                Dim insertChildSql As String = "
                    INSERT INTO Tbl_CreditPlanSubassembly (CreditPlanID, FGSubassemblyItemNo, FGandSubassItemDescription, ReqQty)
                    VALUES (@CreditPlanID, @FGSubassemblyItemNo, @FGandSubassItemDescription, @ReqQty)"

                For Each row As DataRow In dt.Rows
                    Dim fgItemNo As String = row("FGItemNo").ToString()
                    Dim fgStripped As String = StripProcessSuffix(fgItemNo)
                    If Not inMaster.Contains(fgStripped) Then
                        skipped.Add("FG " & fgItemNo & " (not in product master)")
                        Continue For
                    End If

                    Dim newCreditPlanId As Integer
                    Using cmd As New SqlCommand(insertSql, SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@Project", row("Project").ToString())
                        cmd.Parameters.AddWithValue("@FGItemNo", fgStripped)
                        cmd.Parameters.AddWithValue("@FGItemDescription", row("FGItemDescription").ToString())
                        cmd.Parameters.AddWithValue("@UnitPrice", CDbl(If(row("UnitPrice").ToString() = "", "0", row("UnitPrice").ToString())))
                        cmd.Parameters.AddWithValue("@PlanQty", CDbl(If(row("PlanQty").ToString() = "", "0", row("PlanQty").ToString())))
                        cmd.Parameters.AddWithValue("@PlanRevenue", CDbl(If(row("PlanRevenue").ToString() = "", "0", row("PlanRevenue").ToString())))
                        cmd.Parameters.AddWithValue("@UploadedBy", uploadedBy)
                        newCreditPlanId = CInt(cmd.ExecuteScalar())
                    End Using

                    Dim savedSubs As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    For Each childRow As DataRow In subassemblyData.Rows
                        If childRow("FGItemNo").ToString() = fgItemNo Then
                            Dim subNo As String = childRow("SubassemblyItemNo").ToString()
                            Dim subStripped As String = StripProcessSuffix(subNo)
                            If Not inMaster.Contains(subStripped) Then
                                skipped.Add("Subassembly " & subNo & " of FG " & fgItemNo & " (not in product master)")
                                Continue For
                            End If
                            If Not savedSubs.Add(subStripped) Then Continue For
                            Using cmd As New SqlCommand(insertChildSql, SigmaEmsConn, tx)
                                cmd.Parameters.AddWithValue("@CreditPlanID", newCreditPlanId)
                                cmd.Parameters.AddWithValue("@FGSubassemblyItemNo", subStripped)
                                cmd.Parameters.AddWithValue("@FGandSubassItemDescription", childRow("SubassemblyDescription").ToString())
                                cmd.Parameters.AddWithValue("@ReqQty", CInt(If(IsDBNull(childRow("QtyPerFG")), 0, childRow("QtyPerFG"))))
                                cmd.ExecuteNonQuery()
                            End Using
                        End If
                    Next
                Next

                tx.Commit()
                Return True
            Catch ex As Exception
                tx.Rollback()
                errMsg = ex.Message
                Return False
            End Try
        End Using
    End Function

    ' Runs your BOM-explosion query (cen_mis.FUNC_BOMITEMS joined to lnproddb item master)
    ' against CENDBS\LNDB for every distinct FG item number in the uploaded sheet, in one round trip.
    Public Function GetSubassembliesForFgItems(fgItemNumbers As List(Of String)) As DataTable
        Dim dt As New DataTable()
        If fgItemNumbers Is Nothing OrElse fgItemNumbers.Count = 0 Then Return dt

        Dim valuesClauses As New List(Of String)
        Dim parameters As New List(Of SqlParameter)
        For i = 0 To fgItemNumbers.Count - 1
            Dim paramName As String = "@FG" & i
            valuesClauses.Add("(" & paramName & ")")
            parameters.Add(New SqlParameter(paramName, fgItemNumbers(i)))
        Next

        Dim query As String = "
            WITH fg AS
            (
                SELECT v.FGItemNo
                FROM (VALUES " & String.Join(", ", valuesClauses) & ") v(FGItemNo)
            )
            SELECT
                f.FGItemNo,
                LTRIM(RTRIM(b.ChildItem)) AS SubassemblyItemNo,
                LTRIM(RTRIM(im.t_dsca)) AS SubassemblyDescription,
                b.TempQty AS QtyPerFG
            FROM fg f
            CROSS APPLY cen_mis.dbo.FUNC_BOMITEMS(f.FGItemNo) b
            INNER JOIN lnproddb.dbo.ttcibd001101 im
                ON LTRIM(RTRIM(im.t_item)) = LTRIM(RTRIM(b.ChildItem))
            WHERE im.t_kitm = 2
            ORDER BY f.FGItemNo, SubassemblyItemNo"

        Using cmd As New SqlCommand(query, LnDbcon)
            If Not LnDbcon.State = ConnectionState.Open Then LnDbcon.Open()
            cmd.Parameters.AddRange(parameters.ToArray())
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using

        Return dt
    End Function

    Public Function GetCreditPlanData() As DataTable
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT Project, FGItemNo, FGItemDescription, UnitPrice, PlanQty, PlanRevenue, UploadedBy, UploadedAt FROM Tbl_CreditPlan ORDER BY CreditPlanID", SigmaEmsConn)
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' --- PP Traceability manual component relink (PP_TraceabilityLinkNew) ---
    ' Supports FrmPpTraceabilityRelink: a standalone correction tool for moving a serial's linked
    ' component row when the wrong lot/date-code/receipt was linked and the correct PP_RunItems row
    ' for the same ComponentPartNumber + TraceabilityNumber exists separately. Link-table fix only -
    ' does not touch PP_RunItems quantities.

    Public Function GetPpRunItemsForTraceabilityAndPart(traceabilityNumber As String, componentPartNumber As String) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "
            SELECT ri.RunItemID, ri.ComponentPartNumber, ri.FeederPosition, ri.SetNumber, ri.ReelChanged,
                   ri.IgaReceiptNumber, ri.LotNumber, ri.SupplierLotNumber, ri.ManufacturerPartNo, ri.ManufacturerDateCode
            FROM PP_RunItems ri
            INNER JOIN PP_Run r ON r.RunID = ri.RunID
            WHERE r.TraceabilityNumber = @TraceabilityNumber AND ri.ComponentPartNumber = @ComponentPartNumber
            ORDER BY ri.RunItemID"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
            cmd.Parameters.AddWithValue("@ComponentPartNumber", componentPartNumber)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Links of the given serials on one traceability number to reels with this date code (optionally one part).
    ' OtherLinksForPart = links the serial keeps for the same part after this one is removed.
    Public Function GetPpLinksByDateCode(traceabilityNumber As String, dateCode As String, serials As List(Of String), componentPartNumber As String) As DataTable
        Dim dt As New DataTable()
        If serials Is Nothing OrElse serials.Count = 0 Then Return dt
        Using cmd As New SqlCommand()
            cmd.Connection = SigmaEmsConn
            Dim names As New List(Of String)
            For i = 0 To serials.Count - 1
                names.Add("(@S" & i & ")")
                cmd.Parameters.AddWithValue("@S" & i, serials(i))
            Next
            cmd.CommandText = "
                SELECT l.NewTraceLinkID, l.PcbaSerialNumber, ri.ComponentPartNumber, ri.FeederPosition,
                       ri.IgaReceiptNumber, ri.LotNumber, ri.ManufacturerDateCode, ri.RunItemID,
                       (SELECT COUNT(*) FROM PP_TraceabilityLinkNew l2
                        JOIN PP_RunItems ri2 ON ri2.RunItemID = l2.RunItemID
                        WHERE ri2.RunID = ri.RunID AND ri2.ComponentPartNumber = ri.ComponentPartNumber
                          AND l2.PcbaSerialNumber = l.PcbaSerialNumber
                          AND LTRIM(RTRIM(ISNULL(ri2.ManufacturerDateCode, ''))) <> LTRIM(RTRIM(@DateCode))) AS OtherLinksForPart
                FROM PP_Run r
                JOIN PP_RunItems ri ON ri.RunID = r.RunID
                JOIN PP_TraceabilityLinkNew l ON l.RunItemID = ri.RunItemID
                JOIN (SELECT v.Sn FROM (VALUES " & String.Join(", ", names) & ") AS v(Sn)) s ON s.Sn = l.PcbaSerialNumber
                WHERE r.TraceabilityNumber = @Trace
                  AND LTRIM(RTRIM(ri.ManufacturerDateCode)) = LTRIM(RTRIM(@DateCode))
                  AND (@Cpn = '' OR ri.ComponentPartNumber = @Cpn)
                ORDER BY l.PcbaSerialNumber, ri.ComponentPartNumber"
            cmd.Parameters.AddWithValue("@Trace", traceabilityNumber)
            cmd.Parameters.AddWithValue("@DateCode", dateCode)
            cmd.Parameters.AddWithValue("@Cpn", If(componentPartNumber, "").Trim())
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Deletes exactly the previewed link rows, all or nothing. Returns the number removed.
    Public Function UnlinkPpTraceabilityLinks(linkIds As List(Of Integer), ByRef errMsg As String) As Integer
        errMsg = ""
        If linkIds Is Nothing OrElse linkIds.Count = 0 Then Return 0
        If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                Dim removed As Integer = 0
                For Each id In linkIds
                    Using cmd As New SqlCommand("DELETE FROM PP_TraceabilityLinkNew WHERE NewTraceLinkID = @Id", SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@Id", id)
                        removed += cmd.ExecuteNonQuery()
                    End Using
                Next
                tx.Commit()
                Return removed
            Catch ex As Exception
                tx.Rollback()
                errMsg = ex.Message
                Return 0
            End Try
        End Using
    End Function

    Public Function GetSerialsLinkedToRunItem(runItemId As Integer) As DataTable
        Dim dt As New DataTable()
        Dim query As String = "SELECT PcbaSerialNumber FROM PP_TraceabilityLinkNew WHERE RunItemID = @RunItemID ORDER BY PcbaSerialNumber"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunItemID", runItemId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Links each listed serial to targetRunItemId. If a serial already has a PP_TraceabilityLinkNew
    ' row at a DIFFERENT PP_RunItems row for this same (TraceabilityNumber, ComponentPartNumber) -
    ' i.e. it was linked to the wrong lot/date-code/receipt - that row is removed first, so the
    ' operator never has to identify which row was "wrong": picking the correct target is enough.
    ' A serial with no existing link for this component is simply linked. Idempotent - a serial
    ' already linked to the target is left alone.
    Public Function RelinkPpTraceabilitySerials(traceabilityNumber As String, componentPartNumber As String, targetRunItemId As Integer, serialNumbers As List(Of String), ByRef errMsg As String) As Integer
        errMsg = ""
        Dim processed As Integer = 0
        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                Dim sql As String = "
                    DELETE l
                    FROM PP_TraceabilityLinkNew l
                    INNER JOIN PP_RunItems ri ON ri.RunItemID = l.RunItemID
                    INNER JOIN PP_Run r ON r.RunID = ri.RunID
                    WHERE l.PcbaSerialNumber = @Serial
                      AND r.TraceabilityNumber = @TraceabilityNumber
                      AND ri.ComponentPartNumber = @ComponentPartNumber
                      AND l.RunItemID <> @TargetRunItemID;

                    IF NOT EXISTS (SELECT 1 FROM PP_TraceabilityLinkNew WHERE RunItemID = @TargetRunItemID AND PcbaSerialNumber = @Serial)
                        INSERT INTO PP_TraceabilityLinkNew (PcbaSerialNumber, RunItemID) VALUES (@Serial, @TargetRunItemID);"

                For Each serial As String In serialNumbers
                    Using cmd As New SqlCommand(sql, SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@Serial", serial)
                        cmd.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
                        cmd.Parameters.AddWithValue("@ComponentPartNumber", componentPartNumber)
                        cmd.Parameters.AddWithValue("@TargetRunItemID", targetRunItemId)
                        cmd.ExecuteNonQuery()
                    End Using
                    processed += 1
                Next
                tx.Commit()
                Return processed
            Catch ex As Exception
                tx.Rollback()
                errMsg = ex.Message
                Return 0
            End Try
        End Using
    End Function

    ' For each serial, returns its current PP_TraceabilityLinkNew row IF it's linked to one of the
    ' PP_RunItems rows for this (TraceabilityNumber, ComponentPartNumber) - NULL columns if not
    ' linked to any of them yet. Used to preview/highlight before a relink: green = already on the
    ' target row, yellow = linked to a different row (will move), blue = not linked (will add).
    Public Function GetCurrentLinksForSerials(traceabilityNumber As String, componentPartNumber As String, serialNumbers As List(Of String)) As DataTable
        Dim dt As New DataTable()
        If serialNumbers Is Nothing OrElse serialNumbers.Count = 0 Then Return dt

        Dim valuesClauses As New List(Of String)
        Dim parameters As New List(Of SqlParameter)
        For i = 0 To serialNumbers.Count - 1
            Dim paramName As String = "@S" & i
            valuesClauses.Add("(" & paramName & ")")
            parameters.Add(New SqlParameter(paramName, serialNumbers(i)))
        Next

        Dim query As String = "
            ;WITH wanted(SerialNumber) AS (SELECT v.SerialNumber FROM (VALUES " & String.Join(", ", valuesClauses) & ") v(SerialNumber)),
            candidates AS (
                SELECT ri.RunItemID, ri.LotNumber, ri.SupplierLotNumber, ri.ManufacturerDateCode
                FROM PP_RunItems ri
                INNER JOIN PP_Run r ON r.RunID = ri.RunID
                WHERE r.TraceabilityNumber = @TraceabilityNumber AND ri.ComponentPartNumber = @ComponentPartNumber
            ),
            currentLinks AS (
                -- Pre-filter PP_TraceabilityLinkNew to only links at a candidate RunItemID for THIS
                -- component/traceability number - a bare join on PcbaSerialNumber alone would pull in
                -- every OTHER component that serial is linked to as well (a board can have 100+ links).
                SELECT l.PcbaSerialNumber, cand.RunItemID, cand.LotNumber, cand.SupplierLotNumber, cand.ManufacturerDateCode
                FROM PP_TraceabilityLinkNew l
                INNER JOIN candidates cand ON cand.RunItemID = l.RunItemID
            )
            SELECT w.SerialNumber, cl.RunItemID, cl.LotNumber, cl.SupplierLotNumber, cl.ManufacturerDateCode
            FROM wanted w
            LEFT JOIN currentLinks cl ON cl.PcbaSerialNumber = w.SerialNumber"

        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@TraceabilityNumber", traceabilityNumber)
            cmd.Parameters.AddWithValue("@ComponentPartNumber", componentPartNumber)
            cmd.Parameters.AddRange(parameters.ToArray())
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

    ' Manually adds a component row to an existing PP run - for a component missing from the BOM.
    ' Sig_Admin only (enforced in FrmPpRunVal). New rows start as first-generation (SetNumber 0,
    ' never reel-changed), matching how BOM-sourced rows are created.
    Public Function AddPpRunItemManually(runId As Integer, componentPartNumber As String, componentDescription As String, qtyPerBoard As Integer, feederPosition As String) As Integer
        Dim query As String = "
            INSERT INTO PP_RunItems
                (RunID, SelectForReelChange, ReelChanged, SetNumber, ChangedSetNumber, FeederPosition, ComponentPartNumber, ComponentDescription, QtyPerBoard)
            VALUES
                (@RunID, 0, 0, 0, 0, @FeederPosition, @ComponentPartNumber, @ComponentDescription, @QtyPerBoard);
            SELECT CAST(SCOPE_IDENTITY() AS INT);"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunID", runId)
            cmd.Parameters.AddWithValue("@FeederPosition", feederPosition)
            cmd.Parameters.AddWithValue("@ComponentPartNumber", componentPartNumber)
            cmd.Parameters.AddWithValue("@ComponentDescription", componentDescription)
            cmd.Parameters.AddWithValue("@QtyPerBoard", qtyPerBoard)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return CInt(cmd.ExecuteScalar())
        End Using
    End Function

    ' Deletes a manually-correctable component row, but only if no reel has been scanned against
    ' it yet (LotNumber and IgaReceiptNumber both blank). The guard is enforced in the DELETE
    ' itself (not just checked in the UI first), so it can't race with a scan happening in between.
    ' Returns False (deletes nothing) if either is already filled in, or the row no longer exists.
    Public Function DeletePpRunItemIfUnscanned(runItemId As Integer) As Boolean
        Dim query As String = "
            DELETE FROM PP_RunItems
            WHERE RunItemID = @RunItemID
              AND (LotNumber IS NULL OR LotNumber = '')
              AND (IgaReceiptNumber IS NULL OR IgaReceiptNumber = '')"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@RunItemID", runItemId)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return cmd.ExecuteNonQuery() > 0
        End Using
    End Function

    ' Manually adds a genuinely NEW component to a work order's backend trace - distinct from
    ' the existing AddNew_Click, which duplicates an EXISTING selected component into another
    ' reel/SetNo. First-generation row (SetNo = 0, SetChanged = NULL), matching how BOM-sourced
    ' rows look (confirmed against CTMDB).
    Public Function AddWorkOrderBackEndTraceItemManually(workOrderId As Integer, componentPartNb As String, compDescription As String, package As String, compLocation As String, quantity As Double) As Integer
        Dim query As String = "
            INSERT INTO WorkOrderBackEndTrace
                (WorkOrderID, SetNo, ComponentPartNb, CompDescription, Package, CompLocation, Quantity)
            VALUES
                (@WorkOrderID, 0, @ComponentPartNb, @CompDescription, @Package, @CompLocation, @Quantity);
            SELECT CAST(SCOPE_IDENTITY() AS INT);"
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@WorkOrderID", workOrderId)
            cmd.Parameters.AddWithValue("@ComponentPartNb", componentPartNb)
            cmd.Parameters.AddWithValue("@CompDescription", compDescription)
            cmd.Parameters.AddWithValue("@Package", If(String.IsNullOrEmpty(package), CObj(DBNull.Value), package))
            cmd.Parameters.AddWithValue("@CompLocation", If(String.IsNullOrEmpty(compLocation), CObj(DBNull.Value), compLocation))
            cmd.Parameters.AddWithValue("@Quantity", quantity)
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Return CInt(cmd.ExecuteScalar())
        End Using
    End Function

    ' Bulk-deletes backend-trace component rows, but only those with no reel scanned yet
    ' (LotNumber and IgaReceiptNumber both blank) - enforced per-row in the DELETE itself, same
    ' guard style as DeletePpRunItemIfUnscanned. Returns how many of the given IDs were actually
    ' deleted; the rest were silently skipped because they already have scan data.
    Public Function DeleteWorkOrderBackEndTraceItemsIfUnscanned(workOrderBackEndPartIds As List(Of Integer), ByRef errMsg As String) As Integer
        errMsg = ""
        Dim deleted As Integer = 0
        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                Dim query As String = "
                    DELETE FROM WorkOrderBackEndTrace
                    WHERE WorkOrderBackEndPartID = @ID
                      AND (LotNumber IS NULL OR LotNumber = '')
                      AND (IgaReceiptNumber IS NULL OR IgaReceiptNumber = '')"
                For Each id As Integer In workOrderBackEndPartIds
                    Using cmd As New SqlCommand(query, SigmaEmsConn, tx)
                        cmd.Parameters.AddWithValue("@ID", id)
                        If cmd.ExecuteNonQuery() > 0 Then deleted += 1
                    End Using
                Next
                tx.Commit()
                Return deleted
            Catch ex As Exception
                tx.Rollback()
                errMsg = ex.Message
                Return 0
            End Try
        End Using
    End Function

    ' Bulk relink for multiple traceability numbers / part numbers in one upload. For each row,
    ' finds the PP_RunItems row under that TraceabilityNumber whose ComponentPartNumber +
    ' IgaReceiptNumber + LotNumber + ManufacturerDateCode all match exactly. If found, links the
    ' serial to it (removing any existing link to a different row of that same component/
    ' traceability number first - same guard as RelinkPpTraceabilitySerials). If no matching row
    ' exists, the serial is left untouched and reported back as "Not Found" - never linked
    ' speculatively.
    Public Function BulkRelinkPpTraceabilityFromCombinations(uploadRows As DataTable, ByRef errMsg As String) As DataTable
        errMsg = ""
        Dim result As New DataTable()
        result.Columns.Add("TraceabilityNumber")
        result.Columns.Add("SerialNumber")
        result.Columns.Add("ComponentPartNumber")
        result.Columns.Add("IgaReceiptNumber")
        result.Columns.Add("LotNumber")
        result.Columns.Add("ManufacturerDateCode")
        result.Columns.Add("Status")

        Dim findSql As String = "
            SELECT TOP 1 ri.RunItemID
            FROM PP_RunItems ri
            INNER JOIN PP_Run r ON r.RunID = ri.RunID
            WHERE r.TraceabilityNumber = @TraceabilityNumber
              AND LTRIM(RTRIM(ri.ComponentPartNumber)) = LTRIM(RTRIM(@ComponentPartNumber))
              AND LTRIM(RTRIM(ri.IgaReceiptNumber)) = LTRIM(RTRIM(@IgaReceiptNumber))
              AND LTRIM(RTRIM(ri.LotNumber)) = LTRIM(RTRIM(@LotNumber))
              AND LTRIM(RTRIM(ri.ManufacturerDateCode)) = LTRIM(RTRIM(@ManufacturerDateCode))
            ORDER BY ri.RunItemID DESC"

        Dim relinkSql As String = "
            DELETE l
            FROM PP_TraceabilityLinkNew l
            INNER JOIN PP_RunItems ri ON ri.RunItemID = l.RunItemID
            INNER JOIN PP_Run r ON r.RunID = ri.RunID
            WHERE l.PcbaSerialNumber = @Serial
              AND r.TraceabilityNumber = @TraceabilityNumber
              AND ri.ComponentPartNumber = @ComponentPartNumber
              AND l.RunItemID <> @TargetRunItemID;

            IF NOT EXISTS (SELECT 1 FROM PP_TraceabilityLinkNew WHERE RunItemID = @TargetRunItemID AND PcbaSerialNumber = @Serial)
                INSERT INTO PP_TraceabilityLinkNew (PcbaSerialNumber, RunItemID) VALUES (@Serial, @TargetRunItemID);"

        Using tx As SqlTransaction = SigmaEmsConn.BeginTransaction()
            Try
                For Each row As DataRow In uploadRows.Rows
                    Dim traceNb As String = row("TraceabilityNumber").ToString()
                    Dim serial As String = row("SerialNumber").ToString()
                    Dim cpn As String = row("ComponentPartNumber").ToString()
                    Dim receipt As String = row("IgaReceiptNumber").ToString()
                    Dim lot As String = row("LotNumber").ToString()
                    Dim dateCode As String = row("ManufacturerDateCode").ToString()

                    Dim runItemId As Integer = 0
                    Using findCmd As New SqlCommand(findSql, SigmaEmsConn, tx)
                        findCmd.Parameters.AddWithValue("@TraceabilityNumber", traceNb)
                        findCmd.Parameters.AddWithValue("@ComponentPartNumber", cpn)
                        findCmd.Parameters.AddWithValue("@IgaReceiptNumber", receipt)
                        findCmd.Parameters.AddWithValue("@LotNumber", lot)
                        findCmd.Parameters.AddWithValue("@ManufacturerDateCode", dateCode)
                        Dim found = findCmd.ExecuteScalar()
                        If found IsNot Nothing AndAlso Not IsDBNull(found) Then runItemId = CInt(found)
                    End Using

                    Dim status As String
                    If runItemId = 0 Then
                        status = "Not Found - combination does not exist for this Traceability Number"
                    Else
                        Using relinkCmd As New SqlCommand(relinkSql, SigmaEmsConn, tx)
                            relinkCmd.Parameters.AddWithValue("@Serial", serial)
                            relinkCmd.Parameters.AddWithValue("@TraceabilityNumber", traceNb)
                            relinkCmd.Parameters.AddWithValue("@ComponentPartNumber", cpn)
                            relinkCmd.Parameters.AddWithValue("@TargetRunItemID", runItemId)
                            relinkCmd.ExecuteNonQuery()
                        End Using
                        status = "Linked to RunItemID " & runItemId
                    End If

                    result.Rows.Add(traceNb, serial, cpn, receipt, lot, dateCode, status)
                Next
                tx.Commit()
            Catch ex As Exception
                tx.Rollback()
                errMsg = ex.Message
                Return New DataTable()
            End Try
        End Using

        Return result
    End Function

    ' Serial Number Failure Analysis (FrmSerialNbFailureAnalysis). From one scanned serial, returns:
    '   Context            - the serial's current WO / product / WipStage (0 rows = serial not found)
    '   PreviousWorkOrders - the product's 3 most recent OTHER work orders (by WorkOrderDate)
    '   Inspected          - every stage-out / lot entry at a section's stages (for the counts lines)
    '   Failures           - one row per defect (or per failed booking with no defect logged)
    ' Section 1 = the scanned serial's OWN failures at the stages in FailureSection1Stages (on whichever
    '             WO it was booked) - from normal stage-outs AND from the rejection flow
    '             (TblRejectionFlow / TblRejectionFlowRejections), where re-inspection / retest
    '             failures are written and never reach WorkOrderOpSerialNbRejections.
    ' Section 2 = the 3 previous WOs at FQA (FINAL VISUAL INSPECTION*) and DOCK AUDIT stage-outs, plus
    '             the FQA lot (LotInspection*) and Dock Audit lot (DockAuditLot*) defect tables. The lot
    '             tables have no work-order column, so they are reached through each WO's serials.
    ' A re-test after rework flips the same booking back to 'P', so a failure is RejectCount > 0, 'F',
    ' or a rejection row. Bookings unlinked by Clear Last Operation ('(ULK)', WorkOrderOperationID -1)
    ' match neither the serial nor an operation and are left out.
    ' WorkOrderOpSerialNbs is indexed only by SerialNumber, so every lookup goes WO -> its serials
    ' (VARCHAR, to keep the seek) -> bookings; never WorkOrderOperationID -> bookings.
    ' includePreviousWorkOrders = False (FrmFailureAnalysisBySerialNb) leaves @PrevWos empty, so every
    ' Section 2 query joins to nothing and the lot tables are never touched.
    Public Function GetWoFailureAnalysisForSerial(serialNumber As String, Optional includePreviousWorkOrders As Boolean = True) As DataSet
        Dim query As String = "
            SET NOCOUNT ON;

            DECLARE @WorkOrderID INT, @ProductCode VARCHAR(200);
            SELECT TOP 1 @WorkOrderID = wsn.WorkOrderID, @ProductCode = wo.ProductCode
            FROM WorkOrderSerialNos wsn
            INNER JOIN WorkOrder wo ON wo.WorkOrderID = wsn.WorkOrderID
            WHERE wsn.SerialNumber = @SerialNumber
            ORDER BY wsn.WorkOrderSerialNbID DESC;

            SELECT TOP 1 wsn.SerialNumber, wsn.WipStage, wo.WorkOrderID, wo.WorkOrderNumber, wo.WorkOrderDate,
                   wo.ProductCode, wo.ProductDescription, wo.Project
            FROM WorkOrderSerialNos wsn
            INNER JOIN WorkOrder wo ON wo.WorkOrderID = wsn.WorkOrderID
            WHERE wsn.SerialNumber = @SerialNumber
            ORDER BY wsn.WorkOrderSerialNbID DESC;

            DECLARE @PrevWos TABLE (WorkOrderID INT NOT NULL PRIMARY KEY);
            IF @IncludePreviousWorkOrders = 1
                INSERT INTO @PrevWos (WorkOrderID)
                SELECT TOP 3 WorkOrderID FROM WorkOrder
                WHERE ProductCode = @ProductCode AND WorkOrderID <> @WorkOrderID
                ORDER BY WorkOrderDate DESC, WorkOrderID DESC;

            SELECT wo.WorkOrderID, wo.WorkOrderNumber, wo.WorkOrderDate, wo.WorkOrderQty
            FROM WorkOrder wo
            INNER JOIN @PrevWos p ON p.WorkOrderID = wo.WorkOrderID
            ORDER BY wo.WorkOrderDate DESC, wo.WorkOrderID DESC;

            DECLARE @Serials TABLE (SerialNumber VARCHAR(200) NOT NULL, WorkOrderID INT NOT NULL, PRIMARY KEY (SerialNumber, WorkOrderID));
            INSERT INTO @Serials (SerialNumber, WorkOrderID)
            SELECT DISTINCT w.SerialNumber, w.WorkOrderID FROM WorkOrderSerialNos w
            INNER JOIN @PrevWos p ON p.WorkOrderID = w.WorkOrderID
            WHERE w.SerialNumber IS NOT NULL;

            DECLARE @Ops TABLE (WorkOrderOperationID INT NOT NULL PRIMARY KEY, Section TINYINT NOT NULL);
            INSERT INTO @Ops (WorkOrderOperationID, Section)
            SELECT op.WorkOrderOperationID, 2 FROM WorkOrderOperations op
            INNER JOIN @PrevWos p ON p.WorkOrderID = op.WorkOrderID
            WHERE (" & FailureSection2Stages & ");

            SELECT 1 AS Section, op.WorkOrderID, s.SerialNumber, op.Stage
            FROM WorkOrderOpSerialNbs s
            INNER JOIN WorkOrderOperations op ON op.WorkOrderOperationID = s.WorkOrderOperationID
            WHERE s.SerialNumber = @SerialNumber AND (" & FailureSection1Stages & ")
            UNION ALL
            SELECT 1, wop.WorkOrderID, rf.SerialNumber, op.Stage
            FROM TblRejectionFlow rf
            CROSS APPLY (SELECT " & RejectionFlowStageColumns & ") op
            LEFT JOIN WorkOrderOpSerialNbs rs ON rs.WorkOrderOpSerialNbID = rf.WorkOrderOpSerialNbID
            LEFT JOIN WorkOrderOperations wop ON wop.WorkOrderOperationID = rs.WorkOrderOperationID
            WHERE rf.SerialNumber = @SerialNumber AND rf.PassFail IS NOT NULL AND (" & FailureSection1Stages & ")
            UNION ALL
            SELECT o.Section, op.WorkOrderID, s.SerialNumber, op.Stage
            FROM @Serials x
            INNER JOIN WorkOrderOpSerialNbs s ON s.SerialNumber = x.SerialNumber
            INNER JOIN @Ops o ON o.WorkOrderOperationID = s.WorkOrderOperationID
            INNER JOIN WorkOrderOperations op ON op.WorkOrderOperationID = s.WorkOrderOperationID
            UNION ALL
            SELECT 2, x.WorkOrderID, ls.SerialNumber, 'FQA LOT'
            FROM @Serials x
            INNER JOIN @PrevWos p ON p.WorkOrderID = x.WorkOrderID
            INNER JOIN LotInspectionSerialNos ls ON ls.SerialNumber = x.SerialNumber
            UNION ALL
            SELECT 2, x.WorkOrderID, ds.SerialNumber, 'DOCK AUDIT LOT'
            FROM @Serials x
            INNER JOIN @PrevWos p ON p.WorkOrderID = x.WorkOrderID
            INNER JOIN DockAuditLotSerialNos ds ON ds.SerialNumber = x.SerialNumber;

            SELECT 1 AS Section, wo.WorkOrderNumber, wo.WorkOrderDate, 'Stage-out' AS Source,
                   op.Stage, s.SerialNumber,
                   CASE WHEN r.WoOpSlNbRejectID IS NULL THEN '(not recorded)' ELSE r.DefectCode END AS DefectCode,
                   r.ComponentLocation AS Location,
                   COALESCE(r.RejectedDate, s.OriginalOutDateTime, s.OutDateTime) AS FailDate,
                   r.DebugAction, r.DebugDescription,
                   r.RepairAction, r.ReworkDoneBy, r.ReworkDoneDate,
                   op.OperationSequenceNumber
            FROM WorkOrderOpSerialNbs s
            INNER JOIN WorkOrderOperations wop ON wop.WorkOrderOperationID = s.WorkOrderOperationID
            INNER JOIN WorkOrder wo ON wo.WorkOrderID = wop.WorkOrderID
            LEFT JOIN WorkOrderOpSerialNbRejections r ON r.WorkOrderOpSerialNbID = s.WorkOrderOpSerialNbID
            CROSS APPLY (SELECT " & FailedAtStageColumns & ") fa
            CROSS APPLY (SELECT ISNULL(fa.Stage, wop.Stage) AS Stage,
                                ISNULL(fa.OperationSequenceNumber, wop.OperationSequenceNumber) AS OperationSequenceNumber) op
            WHERE s.SerialNumber = @SerialNumber AND (" & FailureSection1Stages & ")
              AND (ISNULL(s.RejectCount, 0) > 0 OR s.PassFail = 'F' OR r.WoOpSlNbRejectID IS NOT NULL)
            UNION ALL
            SELECT 1, wo.WorkOrderNumber, wo.WorkOrderDate, 'Rejection flow',
                   op.Stage, rf.SerialNumber,
                   CASE WHEN rr.RejectionId IS NULL THEN '(not recorded)' ELSE rr.DefectCode END,
                   rr.ComponentLocation,
                   COALESCE(rr.RejectedDate, rf.OriginalOutDateTime, rf.OutDateTime),
                   rr.DebugAction, rr.DebugDescription,
                   rr.RepairAction, rr.ReworkDoneBy, rr.ReworkDoneDate,
                   op.OperationSequenceNumber
            FROM TblRejectionFlow rf
            CROSS APPLY (SELECT " & RejectionFlowStageColumns & ") op
            LEFT JOIN WorkOrderOpSerialNbs rs ON rs.WorkOrderOpSerialNbID = rf.WorkOrderOpSerialNbID
            LEFT JOIN WorkOrderOperations wop ON wop.WorkOrderOperationID = rs.WorkOrderOperationID
            LEFT JOIN WorkOrder wo ON wo.WorkOrderID = wop.WorkOrderID
            LEFT JOIN TblRejectionFlowRejections rr ON rr.RejectionFlowId = rf.RejectionFlowId
            WHERE rf.SerialNumber = @SerialNumber AND (" & FailureSection1Stages & ")
              AND (rf.PassFail = 'F' OR ISNULL(rf.RejectCount, 0) > 0 OR rr.RejectionId IS NOT NULL)
            UNION ALL
            SELECT o.Section, wo.WorkOrderNumber, wo.WorkOrderDate,
                   CASE WHEN op.Stage LIKE '%DOCK AUDIT%' THEN 'Dock Audit' ELSE 'FQA' END,
                   op.Stage, s.SerialNumber,
                   CASE WHEN r.WoOpSlNbRejectID IS NULL THEN '(not recorded)' ELSE r.DefectCode END,
                   r.ComponentLocation,
                   COALESCE(r.RejectedDate, s.OriginalOutDateTime, s.OutDateTime),
                   r.DebugAction, r.DebugDescription,
                   r.RepairAction, r.ReworkDoneBy, r.ReworkDoneDate,
                   op.OperationSequenceNumber
            FROM @Serials x
            INNER JOIN WorkOrderOpSerialNbs s ON s.SerialNumber = x.SerialNumber
            INNER JOIN @Ops o ON o.WorkOrderOperationID = s.WorkOrderOperationID
            INNER JOIN WorkOrderOperations op ON op.WorkOrderOperationID = s.WorkOrderOperationID
            INNER JOIN WorkOrder wo ON wo.WorkOrderID = op.WorkOrderID
            LEFT JOIN WorkOrderOpSerialNbRejections r ON r.WorkOrderOpSerialNbID = s.WorkOrderOpSerialNbID
            WHERE ISNULL(s.RejectCount, 0) > 0 OR s.PassFail = 'F' OR r.WoOpSlNbRejectID IS NOT NULL
            UNION ALL
            SELECT 2, wo.WorkOrderNumber, wo.WorkOrderDate, 'FQA Lot', 'FQA LOT ' + CAST(l.LotNumber AS VARCHAR(20)), ls.SerialNumber,
                   d.DefectCode, d.LocationReference, l.LotInspectedDate, NULL, NULL, NULL, NULL, NULL, NULL
            FROM @Serials x
            INNER JOIN @PrevWos p ON p.WorkOrderID = x.WorkOrderID
            INNER JOIN WorkOrder wo ON wo.WorkOrderID = x.WorkOrderID
            INNER JOIN LotInspectionSerialNos ls ON ls.SerialNumber = x.SerialNumber
            INNER JOIN LotInspection l ON l.LotID = ls.LotID
            INNER JOIN LotInspectionSerialNbDefects d ON d.LotSerialNumberID = ls.LotSerialNumberID
            UNION ALL
            SELECT 2, wo.WorkOrderNumber, wo.WorkOrderDate, 'Dock Audit Lot', 'DOCK AUDIT #' + CAST(da.DockAuditID AS VARCHAR(20)), ds.SerialNumber,
                   dd.DefectCode, NULL, da.DockAuditDate, NULL, NULL, NULL, NULL, NULL, NULL
            FROM @Serials x
            INNER JOIN @PrevWos p ON p.WorkOrderID = x.WorkOrderID
            INNER JOIN WorkOrder wo ON wo.WorkOrderID = x.WorkOrderID
            INNER JOIN DockAuditLotSerialNos ds ON ds.SerialNumber = x.SerialNumber
            INNER JOIN DockAuditLot da ON da.DockAuditID = ds.DockAuditID
            INNER JOIN DockAuditLotSerialNosDefects dd ON dd.DockAuditLotSerialNbID = ds.DockAuditLotSerialNbID
            ORDER BY Section, WorkOrderDate DESC, OperationSequenceNumber, SerialNumber, FailDate;"

        Dim ds As New DataSet()
        Using cmd As New SqlCommand(query, SigmaEmsConn)
            cmd.CommandTimeout = 300
            cmd.Parameters.Add(New SqlParameter("@SerialNumber", SqlDbType.VarChar, 200) With {.Value = serialNumber})
            cmd.Parameters.AddWithValue("@IncludePreviousWorkOrders", If(includePreviousWorkOrders, 1, 0))
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.TableMappings.Add("Table", "Context")
                da.TableMappings.Add("Table1", "PreviousWorkOrders")
                da.TableMappings.Add("Table2", "Inspected")
                da.TableMappings.Add("Table3", "Failures")
                da.Fill(ds)
            End Using
        End Using
        Return ds
    End Function

    ' Section 1 stages - the scanned serial's own failures. Built from the users' stage lists (Oct-2026);
    ' every name on them is covered (checked on LocalDB). Exact names where the user gave one form;
    ' patterns where the plant has variants ('X- RAY', 'HI POT', 'FPT TOP', 'COLD TEST 2', ...).
    ' Short codes (PLI / FPT / ICT / FCT / AXI / SPI) and RE INSPECTION are matched as whole words, so
    ' 'SUPPLIER', 'STRICT', 'AXIAL INSERTION' or 'PRE INSPECTION' can't hit.
    ' Keep FrmSerialNbFailureAnalysis.SerialSectionStages (the on-screen list) in step with this.
    Private Shared ReadOnly FailureSection1Stages As String = String.Join(" OR ", {
        "op.Stage IN ('AOI TOP', 'AOI BOTTOM', 'AOI BOT', 'AOI PTH-TOP', 'AOI PTH-BOTTOM'," &
            " 'PRI TOP', 'PRI BOT', 'PRI BOTTOM', 'HAND LOADING 1', 'FINAL VISUAL INSPECTION')",
        StageHasWord("AXI"),
        "REPLACE(REPLACE(op.Stage, ' ', ''), '-', '') LIKE '%XRAY%'",
        "op.Stage LIKE '%SOLDER PASTE INSPECTION%'",
        StageHasWord("SPI"),
        "op.Stage LIKE '%WAVE%INSPECTION%'",
        "op.Stage LIKE '%WAVE SOLDERING%'",
        "op.Stage LIKE '%SELECTIVE%INSPECTION%'",
        "op.Stage LIKE '%POST LOAD INSPECTION%'",
        "op.Stage LIKE 'PLI%'",
        StageHasWord("PLI"),
        StageHasWord("RE INSPECTION"),
        StageHasWord("REINSPECTION"),
        "op.Stage LIKE '%DOCK AUDIT%'",
        StageHasWord("FPT"),
        "op.Stage LIKE '%FLYING PROBE%'",
        StageHasWord("ICT"),
        "op.Stage LIKE '%FUNCTIONAL TEST%'",
        StageHasWord("FCT"),
        "op.Stage LIKE '%HIPOT%'",
        "op.Stage LIKE '%HI-POT%'",
        "op.Stage LIKE '%HI POT%'",
        "op.Stage LIKE '%ONLINE PROGRAM%'",
        "op.Stage LIKE '%COLD TEST%'"})

    ' TblRejectionFlow.Stage is stored with its op-seq prefix ('300-ICT', from GetStageForRejectionFlow),
    ' so the prefix is split off before the Section 1 stage list is applied. Only an all-digit prefix
    ' is treated as one - 'AOI PTH-TOP' keeps its hyphen.
    Private Const RejectionFlowStageColumns As String =
        "CASE WHEN CHARINDEX('-', rf.Stage) BETWEEN 2 AND 10 AND LEFT(rf.Stage, CHARINDEX('-', rf.Stage) - 1) NOT LIKE '%[^0-9]%'" &
        " THEN LTRIM(SUBSTRING(rf.Stage, CHARINDEX('-', rf.Stage) + 1, 200)) ELSE rf.Stage END AS Stage," &
        " CASE WHEN CHARINDEX('-', rf.Stage) BETWEEN 2 AND 10 AND LEFT(rf.Stage, CHARINDEX('-', rf.Stage) - 1) NOT LIKE '%[^0-9]%'" &
        " THEN CAST(LEFT(rf.Stage, CHARINDEX('-', rf.Stage) - 1) AS INT) END AS OperationSequenceNumber"

    ' Same split for WorkOrderOpSerialNbRejections.FailedAtStage (a failure found at a rejection-flow retest stage,
    ' recorded on the original booking): yields NULL Stage / OperationSequenceNumber when FailedAtStage is NULL.
    Private Shared ReadOnly FailedAtStageColumns As String = RejectionFlowStageColumns.Replace("rf.Stage", "r.FailedAtStage")

    ' True when the stage name has the code (or phrase) as separate word(s); '-' and '_' count as spaces.
    Private Shared Function StageHasWord(code As String) As String
        Return "' ' + REPLACE(REPLACE(op.Stage, '-', ' '), '_', ' ') + ' ' LIKE '% " & code & " %'"
    End Function

    ' Section 2 stages: FQA is staged out at FINAL VISUAL INSPECTION (n) - same definition as the
    ' FQAStagesForAProduct query in DataSetQa - plus the DOCK AUDIT routing stage.
    Private Const FailureSection2Stages As String =
        "op.Stage LIKE '%FINAL VISUAL INSPECTION%' OR op.Stage LIKE '%FQA%' OR op.Stage LIKE '%DOCK AUDIT%'"

    ' FailureAnalysisApproval (sql/FailureAnalysisApproval.sql) - the "Validate" button on
    ' FrmFailureAnalysisBySerialNb. Returns the existing approval (EmployeeID, ValidatedDate), or
    ' Nothing if the serial has not been validated yet.
    Public Function GetFailureAnalysisApproval(serialNumber As String) As DataRow
        Dim dt As New DataTable()
        Using cmd As New SqlCommand("SELECT TOP 1 EmployeeID, ValidatedDate FROM FailureAnalysisApproval WHERE SerialNumber = @SerialNumber", SigmaEmsConn)
            cmd.Parameters.Add(New SqlParameter("@SerialNumber", SqlDbType.VarChar, 200) With {.Value = serialNumber})
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Using da As New SqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
        End Using
        Return If(dt.Rows.Count = 0, Nothing, dt.Rows(0))
    End Function

    ' Saves the approval with the server's time. The date is written here, not left to the column
    ' default: a table that already existed when sql/FailureAnalysisApproval.sql ran (the script
    ' skips an existing table) has no default, and the date stayed NULL.
    ' Returns False if the serial is already validated - the unique constraint on SerialNumber is the
    ' real check (2627/2601), so two people validating the same serial at once can't both succeed.
    Public Function InsertFailureAnalysisApproval(serialNumber As String, employeeId As String) As Boolean
        Using cmd As New SqlCommand("INSERT INTO FailureAnalysisApproval (SerialNumber, EmployeeID, ValidatedDate) VALUES (@SerialNumber, @EmployeeID, GETDATE())", SigmaEmsConn)
            cmd.Parameters.Add(New SqlParameter("@SerialNumber", SqlDbType.VarChar, 200) With {.Value = serialNumber})
            cmd.Parameters.Add(New SqlParameter("@EmployeeID", SqlDbType.VarChar, 50) With {.Value = employeeId})
            If SigmaEmsConn.State <> ConnectionState.Open Then SigmaEmsConn.Open()
            Try
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
                Return False
            End Try
        End Using
    End Function

End Class



