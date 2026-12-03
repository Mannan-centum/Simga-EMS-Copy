Imports System.Data
Imports System.Data.SqlClient

Public Class clsAutoStageOut

    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)
    Public autoSigmaInfo As String = ""
    Dim moveToDebugOrRework As String = ""
    Dim _tech As String = ""

    Public Sub New(ByVal Move_To_Debug_Or_Rework As String, ByVal _technology As String)
        moveToDebugOrRework = Move_To_Debug_Or_Rework
        _tech = _technology
    End Sub

    Public Sub openConnection()
        SigmaEmsConn.Open()
    End Sub

    Public Sub closeConnection()
        SigmaEmsConn.Close()
    End Sub

    Public Function getWipStage(ByVal slNb As String) As String
        If SigmaEmsConn.State <> ConnectionState.Open Then
            SigmaEmsConn.Open()
        End If
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT WipStage FROM WorkOrderSerialNos WHERE (SerialNumber = '" & slNb & "')"
        cmd.Connection = SigmaEmsConn
        cmd.CommandType = CommandType.Text

        Dim wipStg As String = ""
        Try
            wipStg = TryCast(cmd.ExecuteScalar, String)
            If wipStg Is Nothing Then wipStg = ""
        Catch ex As Exception
            autoSigmaInfo = "Error in getWipStage() => " & ex.Message
            getWipStage = ""
            Exit Function
        End Try

        If wipStg.Contains("-") Then
            Dim selectedStageList As New List(Of String)
            selectedStageList = Split(wipStg, "-").ToList
            Dim selectedOpSeqNb As String = selectedStageList(0)
            Dim selectedStage As String = wipStg.Replace(selectedOpSeqNb & "-", "")
            getWipStage = selectedStage
        Else
            autoSigmaInfo = "Serial number '" & slNb & "' not found in database"
            getWipStage = ""
        End If

    End Function


    Public Sub updatePassFail(ByVal slNb As String, ByVal passFail As String,
                              Optional ByVal defectCode As List(Of String) = Nothing,
                              Optional ByVal componentLocation As List(Of String) = Nothing,
                              Optional ByVal defectDetail As List(Of String) = Nothing)

        Dim lastRejectGroupNb As Long = 0
        'Check if the serial number is already available in the selected operation (occurs for pieces declared as fail)
        Dim woOpSlNbId As Long = getWoOpSerialNbIdForASerialNb(slNb)
        If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
            If passFail = "P" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slNb), slNb, "P")
            End If
            If passFail = "F" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slNb), slNb, "F")
                lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
                For i = 0 To defectCode.Count - 1

                    appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i))
                Next
            End If

        Else 'Declared as fail already. Update only the new declaration status
            If isPendingForDebug(slNb) = True Then
                autoSigmaInfo = "Serial number " & slNb & " is pending for debug"
                Exit Sub
            End If
            If isPendingForRework(woOpSlNbId) = True Then
                autoSigmaInfo = "Serial number " & slNb & " is pending for rework"
                Exit Sub
            Else
                If isScrapDeclared(woOpSlNbId) = True Then
                    autoSigmaInfo = "Serial number " & slNb & " is declared as scrap"
                    Exit Sub
                End If
            End If
            lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
            If passFail = "F" Then
                changeWoOpSerialNbStatus(woOpSlNbId, "F", lastRejectGroupNb + 1)
                For i = 0 To defectCode.Count - 1
                    appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i))
                Next
            Else
                changeWoOpSerialNbStatus(woOpSlNbId, "P", lastRejectGroupNb)
            End If
        End If

        Dim currentStageGroup As String = ""
        Dim currentStage As String = getCurrentStageForASerialNb(getWorkOrderIdForASerialNb(slNb), slNb, currentStageGroup)

        If currentStage = "" Then
            currentStage = "Closed"
            currentStageGroup = "Closed"
        End If

        If passFail = "F" Then
            currentStage = currentStage & " (" & moveToDebugOrRework & ")"
        End If


        updateWipStageForASerialNb(slNb, currentStage, currentStageGroup)
        autoSigmaInfo = "Serial number " & slNb & " moved in Sigma"

    End Sub

    Public Sub updatePassFailInitoNG(slnb As String, passFail As String, remarks As String, Optional subassemblies As Dictionary(Of String, String) = Nothing,
                              Optional ByVal defectCode As List(Of String) = Nothing,
                              Optional ByVal componentLocation As List(Of String) = Nothing,
                              Optional ByVal defectDetail As List(Of String) = Nothing)
        Dim woOpSlNbId As Long = getWoOpSerialNbIdForASerialNb(slnb)
        Dim lastRejectGroupNb As Long
        If woOpSlNbId = -1 Then
            If passFail = "P" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slnb), slnb, passFail, remarks)
                If subassemblies IsNot Nothing Then
                    For Each subassy In subassemblies
                        appendSubAssemblySerialNbs(woOpSlNbId, subassy.Key, subassy.Value)
                    Next
                End If
            End If
            If passFail = "F" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slnb), slnb, passFail, remarks)
                lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
                If defectCode IsNot Nothing Then
                    For i = 0 To defectCode.Count - 1
                        appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i))
                    Next
                End If
            End If
        Else
            lastRejectGroupNb = getLastRejectGroupNbInitoNG(woOpSlNbId)
            If passFail = "F" Then
                changeWoOpSerialNbStatus(woOpSlNbId, passFail, lastRejectGroupNb + 1)
                lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
                If defectCode IsNot Nothing Then
                    For i = 0 To defectCode.Count - 1
                        appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i))
                    Next
                End If
            Else
                changeWoOpSerialNbStatus(woOpSlNbId, passFail, lastRejectGroupNb)
                If subassemblies IsNot Nothing Then
                    For Each subassy In subassemblies
                        appendSubAssemblySerialNbs(woOpSlNbId, subassy.Key, subassy.Value)
                    Next
                End If
            End If
        End If
        Dim currentStageGroup As String = ""
        Dim currentStage As String = getCurrentStageForASerialNb(getWorkOrderIdForASerialNb(slnb), slnb, currentStageGroup)
        If currentStage = "" Then
            currentStage = "Closed"
            currentStageGroup = "Closed"
        End If
        If passFail = "F" And moveToDebugOrRework <> "" Then
            currentStage = currentStage & " (" & moveToDebugOrRework & ")"
        End If
        updateWipStageForASerialNb(slnb, currentStage, currentStageGroup)
    End Sub
    Public Sub appendSubAssemblySerialNbs(ByVal woOpSerialNbID As Long, ByVal subAssyPrdCode As String, ByVal subAssySerialNb As String)
        Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbSubAssemblies (WorkOrderOpSerialNbID, SubAssemblyProductCode, SubAssemblySerialNb) " &
                                "VALUES (" & woOpSerialNbID & ", '" & subAssyPrdCode & "', '" & subAssySerialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub
    Public Function getsubassembilesList(productid As String, OperationSequenceNumber As Integer) As List(Of String)
        Dim subassylist As New List(Of String)
        Dim sqlStr As String = "SELECT        OperationSubAssemblies.SubAssemblyProductCode
FROM            Operation INNER JOIN
                         OperationSubAssemblies ON Operation.OperationID = OperationSubAssemblies.OperationID
WHERE        (Operation.ProductID = @ProductID) AND (Operation.OperationSequenceNumber = @OperationSequenceNumber) AND (OperationSubAssemblies.SubAssemblyProductCode <> 'Process Parameter')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ProductID", productid)
        cmd.Parameters.AddWithValue("@OperationSequenceNumber", OperationSequenceNumber)
        subassylist.Clear()
        Dim MyReader As SqlDataReader = cmd.ExecuteReader()
        If MyReader.HasRows Then
            Do While MyReader.Read()
                subassylist.Add(MyReader.GetValue(0))
            Loop
        End If
        MyReader.Close()
        getsubassembilesList = subassylist
    End Function

    Public Sub updatePassFailForAutoAOI(ByVal slNb As String, ByVal passFail As String,
                                    Optional ByVal defectCode As List(Of String) = Nothing,
                                    Optional ByVal componentLocation As List(Of String) = Nothing,
                                    Optional ByVal defectDetail As List(Of String) = Nothing,
                                    Optional ByVal compPrtNbList As List(Of String) = Nothing,
                                    Optional ByVal compDescList As List(Of String) = Nothing,
                                    Optional ByVal compPackageList As List(Of String) = Nothing)

        Dim lastRejectGroupNb As Long = 0
        'Check if the serial number is already available in the selected operation (occurs for pieces declared as fail)
        Dim woOpSlNbId As Long = getWoOpSerialNbIdForASerialNb(slNb)
        If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
            If passFail = "P" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slNb), slNb, "P")
            End If
            If passFail = "F" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slNb), slNb, "F")
                lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
                For i = 0 To defectCode.Count - 1

                    Dim repairAction = String.Empty

                    If defectCode(i).ToUpper = "COMPONENT MISSING" Then
                        repairAction = "Place"
                    ElseIf defectCode(i).ToUpper = "COMPONENT KNOCK OFF" Or defectCode(i).ToUpper = "WRONG COMPONENT" Or defectCode(i).ToUpper = "COMPONENT DAMAGE" Or
                         defectCode(i).ToUpper = "BGA MISALIGN" Then 'Or defectCode(i).ToUpper = ""
                        repairAction = "Replace"
                    Else
                        repairAction = "Touch-Up"
                    End If

                    appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i),
                                    compPrtNbList(i), compDescList(i), compPackageList(i), repairAction)
                Next
            End If

        Else 'Declared as fail already. Update only the new declaration status
            If isPendingForDebug(slNb) = True Then
                autoSigmaInfo = "Serial number " & slNb & " is pending for debug"
                Exit Sub
            End If
            If isPendingForRework(woOpSlNbId) = True Then
                autoSigmaInfo = "Serial number " & slNb & " is pending for rework"
                Exit Sub
            Else
                If isScrapDeclared(woOpSlNbId) = True Then
                    autoSigmaInfo = "Serial number " & slNb & " is declared as scrap"
                    Exit Sub
                End If
            End If
            lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
            If passFail = "F" Then
                changeWoOpSerialNbStatus(woOpSlNbId, "F", lastRejectGroupNb + 1)
                For i = 0 To defectCode.Count - 1

                    Dim repairAction = String.Empty

                    If defectCode(i).ToUpper = "COMPONENT MISSING" Then
                        repairAction = "Place"
                    ElseIf defectCode(i).ToUpper = "COMPONENT KNOCK OFF" Or defectCode(i).ToUpper = "WRONG COMPONENT" Or defectCode(i).ToUpper = "COMPONENT DAMAGE" Or
                         defectCode(i).ToUpper = "BGA MISALIGN" Then 'Or defectCode(i).ToUpper = ""
                        repairAction = "Replace"
                    Else
                        repairAction = "Touch-Up"
                    End If

                    appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i),
                                    compPrtNbList(i), compDescList(i), compPackageList(i), repairAction)

                Next
            Else
                changeWoOpSerialNbStatus(woOpSlNbId, "P", lastRejectGroupNb)
            End If
        End If

        Dim currentStageGroup As String = ""
        Dim currentStage As String = getCurrentStageForASerialNb(getWorkOrderIdForASerialNb(slNb), slNb, currentStageGroup)
        If currentStage = "" Then
            currentStage = "Closed"
            currentStageGroup = "Closed"
        End If
        If passFail = "F" Then
            currentStage = currentStage & " (" & moveToDebugOrRework & ")"
        End If
        updateWipStageForASerialNb(slNb, currentStage, currentStageGroup)
        autoSigmaInfo = "Serial number " & slNb & " moved in Sigma"

    End Sub
    Public Sub updatePassFailForAutoAOINew(ByVal slNb As String, ByVal passFail As String,
                                   Optional ByVal defectCode As List(Of String) = Nothing,
                                    Optional ByVal componentLocation As List(Of String) = Nothing,
                                    Optional ByVal defectDetail As List(Of String) = Nothing,
                                    Optional ByVal compPrtNbList As List(Of String) = Nothing,
                                    Optional ByVal compDescList As List(Of String) = Nothing,
                                    Optional ByVal compPackageList As List(Of String) = Nothing)
        'Optional ByVal defectCode As HashSet(Of String) = Nothing,)

        Dim lastRejectGroupNb As Long = 0
        'Check if the serial number is already available in the selected operation (occurs for pieces declared as fail)
        Dim woOpSlNbId As Long = getWoOpSerialNbIdForASerialNb(slNb)
        If woOpSlNbId = -1 Then 'Not declared as fail already. Create new entry
            If passFail = "P" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slNb), slNb, "P")
            End If
            If passFail = "F" Then
                woOpSlNbId = appendWoOpSerialNb(getWoOpIdForASerialNb(slNb), slNb, "F")
                lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)


                For i = 0 To Math.Min(defectCode.Count - 1, componentLocation.Count - 1)
                    Dim repairAction = String.Empty

                    If defectCode(i).ToUpper = "COMPONENT MISSING" Then
                        repairAction = "Place"
                    ElseIf defectCode(i).ToUpper = "COMPONENT KNOCK OFF" Or defectCode(i).ToUpper = "WRONG COMPONENT" Or defectCode(i).ToUpper = "COMPONENT DAMAGE" Or
     defectCode(i).ToUpper = "BGA MISALIGN" Then
                        repairAction = "Replace"
                    Else
                        repairAction = "Touch-Up"
                    End If

                    appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i),
                                   compPrtNbList(i), compDescList(i), compPackageList(i), repairAction)
                Next




            End If

        Else 'Declared as fail already. Update only the new declaration status
            If isPendingForDebug(slNb) = True Then
                autoSigmaInfo = "Serial number " & slNb & " is pending for debug"
                Exit Sub
            End If
            If isPendingForRework(woOpSlNbId) = True Then
                autoSigmaInfo = "Serial number " & slNb & " is pending for rework"
                Exit Sub
            Else
                If isScrapDeclared(woOpSlNbId) = True Then
                    autoSigmaInfo = "Serial number " & slNb & " is declared as scrap"
                    Exit Sub
                End If
            End If
            lastRejectGroupNb = getLastRejectGroupNb(woOpSlNbId)
            If passFail = "F" Then
                changeWoOpSerialNbStatus(woOpSlNbId, "F", lastRejectGroupNb + 1)

                For i = 0 To Math.Min(defectCode.Count - 1, componentLocation.Count - 1)
                    Dim repairAction = String.Empty

                    If defectCode(i).ToUpper = "COMPONENT MISSING" Then
                        repairAction = "Place"
                    ElseIf defectCode(i).ToUpper = "COMPONENT KNOCK OFF" Or defectCode(i).ToUpper = "WRONG COMPONENT" Or defectCode(i).ToUpper = "COMPONENT DAMAGE" Or
         defectCode(i).ToUpper = "BGA MISALIGN" Then
                        repairAction = "Replace"
                    Else
                        repairAction = "Touch-Up"
                    End If

                    appendRejection(woOpSlNbId, lastRejectGroupNb + 1, defectCode(i), componentLocation(i), defectDetail(i),
                    compPrtNbList(i), compDescList(i), compPackageList(i), repairAction)
                Next

            Else
                changeWoOpSerialNbStatus(woOpSlNbId, "P", lastRejectGroupNb)
            End If
        End If

        Dim currentStageGroup As String = ""
        Dim currentStage As String = getCurrentStageForASerialNb(getWorkOrderIdForASerialNb(slNb), slNb, currentStageGroup)
        If currentStage = "" Then
            currentStage = "Closed"
            currentStageGroup = "Closed"
        End If
        If passFail = "F" Then
            currentStage = currentStage & " (" & moveToDebugOrRework & ")"
        End If
        updateWipStageForASerialNb(slNb, currentStage, currentStageGroup)
        autoSigmaInfo = "Serial number " & slNb & " moved in Sigma"

    End Sub
    Private Function getWoOpSerialNbIdForASerialNb(ByVal slNb As String) As Long
        Dim sqlStr As String = "eSig_ICTStageOutGetWorkOrderOpSerialNbID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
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

    Private Function getWoOpIdForASerialNb(ByVal slNb As String) As Long
        Dim sqlStr As String = "eSig_ICTStageOutGetWorkOrderOperationID"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@SerialNumber", slNb)
        Try
            Dim tempId As Long = CLng(cmd.ExecuteScalar)
            If tempId = 0 Then
                getWoOpIdForASerialNb = -1
            Else
                getWoOpIdForASerialNb = tempId
            End If
        Catch ex As Exception
            getWoOpIdForASerialNb = -1
        End Try
    End Function

    Private Function appendWoOpSerialNb(ByVal woOpId As Long, ByVal slNb As String, ByVal passFail As String, Optional ByVal remarks As String = "") As Integer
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


    Private Function isPendingForRework(ByVal woOpSlNbId As Long) As Boolean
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

    Private Function isPendingForDebug(ByVal slNb As String) As Boolean
        Dim sqlStr As String = "SELECT WipStage FROM WorkOrderSerialNos WHERE (SerialNumber = '" & slNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        Dim wipStg As String = cmd.ExecuteScalar
        If wipStg.Contains("Debug") Then
            isPendingForDebug = True
        Else
            isPendingForDebug = False
        End If
    End Function

    Private Function isScrapDeclared(ByVal woOpSlNbId As Long) As Boolean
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

    Private Function getLastRejectGroupNb(ByVal woOpSlNbId As Long) As Long
        Dim sqlStr As String = "SELECT COALESCE (MAX(RejectGroupNumber), 0) AS LastRejectGroupNumber " +
                                "FROM WorkOrderOpSerialNbRejections " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastRejectGroupNb = CLng(cmd.ExecuteScalar)
    End Function
    Private Function getLastRejectGroupNbInitoNG(ByVal woOpSlNbId As Long) As Long
        Dim sqlStr As String = "SELECT COALESCE (RejectCount, 0) AS LastRejectGroupNumber " +
                                "FROM [SigmaEms].[dbo].[WorkOrderOpSerialNbs] " +
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getLastRejectGroupNbInitoNG = CLng(cmd.ExecuteScalar)
    End Function
    Private Sub changeWoOpSerialNbStatus(ByVal woOpSlNbId As Long, ByVal passFail As String, ByVal rejectCount As Long)
        Dim sqlStr As String = "UPDATE WorkOrderOpSerialNbs " &
                                "SET Operator = '" & currentUserName & "', OutDateTime = '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "', PassFail = '" & passFail & "', RejectCount = " & rejectCount &
                                "WHERE (WorkOrderOpSerialNbID = " & woOpSlNbId & ")"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    'Private Sub appendRejection(ByVal woOpSlNbId As Long, ByVal rejectGrpNb As Long, ByVal defectCode As String, ByVal compLocation As String, Optional ByVal defectDetails As String = "",
    '                            Optional componentPartNumber As String = "", Optional componentDescription As String = "", Optional componentPackage As String = "", Optional repairAction As String = "")
    '    defectDetails = Strings.Left(defectDetails, 200)
    '    Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbRejections " &
    '                            "(WorkOrderOpSerialNbID, RejectGroupNumber, DefectCode, Quantity, Technology, RejectedBy, RejectedDate, ComponentLocation, DefectDetails,ComponentPartNumber,ComponentDescription,ComponentPackage,RepairAction) " &
    '                            "VALUES ('" & woOpSlNbId & "', '" & rejectGrpNb & "', '" & defectCode & "', 1, '" & _tech & "', '" & currentUserName & "', '" & Format(Now, "yyyy-MM-dd hh:mm:ss tt") & "', '" & compLocation & "','" & defectDetails & "','" & componentPartNumber & "','" & componentDescription & "','" & componentPackage & "','" & repairAction & "')"
    '    Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
    '    cmd.CommandType = CommandType.Text
    '    cmd.ExecuteNonQuery()
    'End Sub

    Private Sub appendRejection(ByVal woOpSlNbId As Long, ByVal rejectGrpNb As Long, ByVal defectCode As String, ByVal compLocation As String, Optional ByVal defectDetails As String = "",
                            Optional componentPartNumber As String = "", Optional componentDescription As String = "", Optional componentPackage As String = "", Optional repairAction As String = "")
        defectDetails = Strings.Left(defectDetails, 200)

        Dim sqlStr As String = "INSERT INTO WorkOrderOpSerialNbRejections " &
                           "(WorkOrderOpSerialNbID, RejectGroupNumber, DefectCode, Quantity, Technology, RejectedBy, RejectedDate, ComponentLocation, DefectDetails, ComponentPartNumber, ComponentDescription, ComponentPackage, RepairAction) " &
                           "VALUES (@woOpSlNbId, @rejectGrpNb, @defectCode, @quantity, @tech, @currentUserName, @rejectedDate, @compLocation, @defectDetails, @componentPartNumber, @componentDescription, @componentPackage, @repairAction)"

        Using cmd As New SqlCommand(sqlStr, SigmaEmsConn)
            cmd.Parameters.AddWithValue("@woOpSlNbId", woOpSlNbId)
            cmd.Parameters.AddWithValue("@rejectGrpNb", rejectGrpNb)
            cmd.Parameters.AddWithValue("@defectCode", defectCode)
            cmd.Parameters.AddWithValue("@quantity", 1)
            cmd.Parameters.AddWithValue("@tech", _tech)
            cmd.Parameters.AddWithValue("@currentUserName", currentUserName)
            cmd.Parameters.AddWithValue("@rejectedDate", Format(Now, "yyyy-MM-dd hh:mm:ss tt"))
            cmd.Parameters.AddWithValue("@compLocation", compLocation)
            cmd.Parameters.AddWithValue("@defectDetails", defectDetails)
            cmd.Parameters.AddWithValue("@componentPartNumber", componentPartNumber)
            cmd.Parameters.AddWithValue("@componentDescription", componentDescription)
            cmd.Parameters.AddWithValue("@componentPackage", componentPackage)
            cmd.Parameters.AddWithValue("@repairAction", repairAction)

            cmd.CommandType = CommandType.Text

            If SigmaEmsConn.State <> ConnectionState.Open Then
                SigmaEmsConn.Open()
            End If

            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Function getWorkOrderIdForASerialNb(ByVal serialNb As String) As Long
        Dim sqlStr As String = "SELECT WorkOrderID FROM WorkOrderSerialNos WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getWorkOrderIdForASerialNb = cmd.ExecuteScalar()
    End Function

    Private Function getCurrentStageForASerialNb(ByVal woId As Long, ByVal serialNb As String, ByRef currentStageGroup As String) As String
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

    Private Sub updateWipStageForASerialNb(ByVal serialNb As String, ByVal wipStage As String, ByVal wipStageGroup As String)
        Dim sqlStr As String = "UPDATE WorkOrderSerialNos SET WipStage = '" & wipStage & "', WipStageGroup = '" & wipStageGroup & "' WHERE (SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub


    Public Function getCompDetailsForACompLocationRef(ByVal prdId As Long, ByVal locationRef As String,
                                                      ByRef compPrtNb As String, ByRef compDesc As String, ByRef compPackage As String) As Boolean
        Dim sqlStr As String = "SELECT ComponentPartNb, CompDescription, Package, LTRIM(RTRIM(Item)) AS Item
                                FROM (SELECT pb.ComponentPartNb, pb.CompDescription, pb.Package, fs.Item
                                      FROM ProductBom pb
                                      CROSS APPLY dbo.FUNC_string_split(pb.CompLocation, ';') fs
                                      WHERE pb.ProductID = @ProductID AND pb.CompLocation LIKE '%' + @CompLocation + '%') a
                                WHERE LTRIM(RTRIM(Item)) = @CompLocation"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("@ProductID", prdId)
        cmd.Parameters.AddWithValue("@CompLocation", locationRef.Trim())
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                compPrtNb = myReader.GetValue(0)
                compDesc = myReader.GetValue(1)
                compPackage = myReader.GetValue(2)
                Exit Do 'read only first row even if multiple records retrieved
            Loop
            getCompDetailsForACompLocationRef = True
        Else
            getCompDetailsForACompLocationRef = False
        End If
        myReader.Close()
    End Function

    Public Function GetProductIdForASerialNumber(ByVal serialNumber As String) As Long

        Using dbCommand As New SqlCommand("SELECT WorkOrder.ProductID 
                                            FROM WorkOrder INNER JOIN WorkOrderSerialNos ON WorkOrder.WorkOrderID = WorkOrderSerialNos.WorkOrderID  
                                            WHERE (WorkOrderSerialNos.SerialNumber = @SerialNumber)", SigmaEmsConn)


            dbCommand.Parameters.AddWithValue("@SerialNumber", serialNumber)

            If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

            Return Convert.ToInt64(dbCommand.ExecuteScalar())
        End Using

    End Function

    Public Function IsAoiBlockedForThisRafaelPartNumber(ByVal productCode As String, side As String) As Boolean
        Try
            Using dbCommand As New SqlCommand("SELECT CASE WHEN COUNT(ProductCode) = 1 THEN 1 ELSE 0 END AS ProductCode
                                               FROM TblAoiBlockedRafaelPartNumbers
                                               WHERE (ProductCode = @ProductCode) AND (Side = @Side)", SigmaEmsConn)

                dbCommand.Parameters.AddWithValue("@ProductCode", productCode)
                dbCommand.Parameters.AddWithValue("@Side", side)

                If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()

                Return Convert.ToBoolean(dbCommand.ExecuteScalar())
            End Using
        Catch ex As Exception
            If MessageBox.Show(String.Format("Error occured in getting part number.{0}Do you want to retry?", vbLf), "Sigma Ems", MessageBoxButtons.YesNo) = DialogResult.Yes Then
                Return IsAoiBlockedForThisRafaelPartNumber(productCode, side)
            End If

            Return True

        End Try

    End Function


    Public Function getProductCodeForASerialNb(ByVal serialNb As String) As String

        Dim sqlStr As String = "SELECT WorkOrder.ProductCode " +
                                "FROM WorkOrderSerialNos INNER JOIN " +
                                "WorkOrder ON WorkOrderSerialNos.WorkOrderID = WorkOrder.WorkOrderID " +
                                "WHERE (WorkOrderSerialNos.SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        getProductCodeForASerialNb = Convert.ToString(cmd.ExecuteScalar())
    End Function

    Public Function getCTQ(ByVal serialNb As String, ByVal AOI As String) As String
        '   openConnection()

        Dim sqlStr As String = "SELECT        WorkOrderOperations.CTQs
                                FROM            WorkOrderSerialNos INNER JOIN
                                            WorkOrderOperations ON WorkOrderSerialNos.WorkOrderID = WorkOrderOperations.WorkOrderID
                                WHERE        (WorkOrderSerialNos.SerialNumber = '" & serialNb & "' and WorkOrderOperations.Stage ='" & AOI & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        getCTQ = Convert.ToString(cmd.ExecuteScalar())

    End Function
    Public Function GetProjectName(ByVal serialNb As String) As String
        '   openConnection()

        Dim sqlStr As String = "Select Project from Workorder 
    inner join WorkOrderSerialNos on Workorder.WorkOrderID=WorkOrderSerialNos.WorkOrderID
                                  WHERE        (WorkOrderSerialNos.SerialNumber = '" & serialNb & "')"
        Dim cmd As New SqlCommand(sqlStr, SigmaEmsConn)
        cmd.CommandType = CommandType.Text
        If Not SigmaEmsConn.State = ConnectionState.Open Then SigmaEmsConn.Open()
        GetProjectName = Convert.ToString(cmd.ExecuteScalar())

    End Function

End Class

