Module moduleGlobalRoutines
    Private ReadOnly sigmaDataHandler As New SigmaDataHandler

    Public Function trimProjectPrefix(ByVal compPartNb As String) As String
        If compPartNb.StartsWith("OC1") Or compPartNb.StartsWith("C01") Or compPartNb.StartsWith("GEN") Then
            trimProjectPrefix = compPartNb 'Some customer provided reels and general items will not have project prefix (eg. reels from CRI)
        ElseIf compPartNb.StartsWith("AE01") Then
            trimProjectPrefix = Strings.Right(compPartNb, compPartNb.Length - 4) 'Remove first 4 characters project prefix for specific projects
        Else
            trimProjectPrefix = Strings.Right(compPartNb, compPartNb.Length - 3) 'Remove first 3 characters project prefix in BAAN part number
        End If
    End Function


    'Public Function RejectionFlow(serialNumber As String, selectedStage As String,
    '                              wipstage As String, passfail As String,
    '                              Optional defectDetails As DataTable = Nothing) As ReturnTypes


    '    Dim tempStage = wipstage.Substring(wipstage.IndexOf("[") + 1,
    '                        wipstage.Substring(wipstage.IndexOf("[")).Length - 2)


    '    If tempStage <> selectedStage Then
    '        MsgBox($"Serial number { serialNumber } belongs to stage '{ tempStage }'. Check if this is a duplicate serial number.",
    '               MsgBoxStyle.Exclamation)
    '        Return ReturnTypes.NotAvailableForSelectedStage
    '    End If

    '    Dim rejectionFlowId As Long = sigmaDataHandler.GetRejectionFlowId(serialNumber)

    '    If rejectionFlowId = 0 Or rejectionFlowId = -1 Then
    '        MsgBox("Network related error occured in getting data. please try again later")
    '        Return ReturnTypes.NetworkFailure
    '    End If

    '    Dim tempStage2 = sigmaDataHandler.GetRejectionFlowStageForId(rejectionFlowId)

    '    If tempStage2 <> selectedStage Then
    '        MsgBox($"Serial number { serialNumber } belongs to stage '{ tempStage2 }'. Check if this is a duplicate serial number.",
    '               MsgBoxStyle.Exclamation)
    '        Return ReturnTypes.NotAvailableForSelectedStage
    '    End If

    '    Dim rejectCount = sigmaDataHandler.GetRejectionFlowRejectCount(rejectionFlowId)

    '    If passfail = "P" Then

    '        sigmaDataHandler.DoPassStageOutForRejectionFlow(rejectionFlowId, rejectCount)

    '        Dim nextIdForRejectionFlow = sigmaDataHandler.GetRejectionFlowId(serialNumber)

    '        If nextIdForRejectionFlow = -1 Then
    '            Dim newStage = sigmaDataHandler.getStageForWoOpSlNumId(
    '                    sigmaDataHandler.GetRejectionFlowWorkOrderOpSlNumIdForId(rejectionFlowId))

    '            sigmaDataHandler.UpdateWipStageToExitRejectionFlow(serialNumber, newStage)

    '        ElseIf nextIdForRejectionFlow <> 0 Then
    '            Dim newStage = sigmaDataHandler.GetRejectionFlowStageForId(nextIdForRejectionFlow)
    '            sigmaDataHandler.UpdateWipStageForRejectionFlow(serialNumber, newStage)

    '        End If

    '        Return ReturnTypes.Passed

    '    ElseIf passfail = "F" Then

    '        If sigmaDataHandler.DoFailStageOutForRejectionFlow(rejectionFlowId, rejectCount + 1, defectDetails) Then

    '            Dim reworkOrDebug As String = IIf(sigmaDataHandler.GetStageGroupForStage(tempStage2) = "04-TEST", "Debug", "Rework")

    '            Dim failStage = $"{tempStage2} ({reworkOrDebug})"

    '            sigmaDataHandler.UpdateWipStageForRejectionFlow(serialNumber, failStage)

    '            Return ReturnTypes.Failed
    '        End If
    '    End If

    '    Return ReturnTypes.NA
    'End Function

    'Public Function CreateDefectsDetailsDataTable() As DataTable
    '    Dim defectDetails = New DataTable()
    '    defectDetails.Columns.Add("DefectCode", GetType(String))
    '    defectDetails.Columns.Add("ComponentLocation", GetType(String))
    '    defectDetails.Columns.Add("DefectDetails", GetType(String))
    '    defectDetails.Columns.Add("Cpn", GetType(String))
    '    defectDetails.Columns.Add("CpnDesc", GetType(String))
    '    defectDetails.Columns.Add("Package", GetType(String))
    '    defectDetails.Columns.Add("Technology", GetType(String))
    '    defectDetails.Columns.Add("RepairAction", GetType(String))
    '    Return defectDetails
    'End Function

End Module

Public Enum ReturnTypes
    NotAvailableForSelectedStage
    NetworkFailure
    Passed
    Failed
    NA
End Enum
