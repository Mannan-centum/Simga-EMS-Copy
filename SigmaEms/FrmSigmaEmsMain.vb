Public Class FrmSigmaEmsMain

    Dim mySig As New SigmaDataHandler

    Private Sub FrmSigmaEmsMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        If My.Application.IsNetworkDeployed Then
            Logger.WriteEntry("Version : " & My.Application.Deployment.CurrentVersion.ToString)
            Me.LblVersion.Text = "Version: " & My.Application.Deployment.CurrentVersion.ToString
        End If

        mySig.OpenConnection()
        mySig.UpdateLastLoginTime(currentUserName)
        currentUserDbRoles = mySig.GetCommaSeperatedDbRoles()
        mySig.CloseConnection()
        Logger.WriteEntry("User : " & currentUserName & "  |  DB Roles : " & currentUserDbRoles)

        Me.LblUser.Text = "User: " & currentUserName
        Me.LblDate.Text = Format(Now(), "dd")
        Me.LblMonth.Text = Format(Now(), "MMM")
        Me.LblYear.Text = Format(Now(), "yyyy")

    End Sub

    Private Sub treeSigma_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles treeSigma.AfterSelect

        If My.Application.IsNetworkDeployed Then
            Try
                If My.Application.Deployment.CheckForUpdate = True Then
                    MsgBox("An updated version available for this software. Close and open the software for the changes to take effect.", MsgBoxStyle.Information)
                    Exit Sub
                End If
            Catch ex As Exception
                Logger.WriteException(ex.Message, "Error in checking update")
            End Try
        End If

        Select Case e.Node.Name

            Case "nodePcbaBom"
                If currentUserDbRoles.Contains("Sig_PCBA_BOM") Then
                    FrmPpBom.Close()
                    FrmPpBom.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If



            Case "nodeTraceSlNbLink"
                If currentUserDbRoles.Contains("Sig_PCBA_Traceability") Then
                    FrmPpRunSerialNbLinkNew.Close()
                    FrmPpRunSerialNbLinkNew.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeSLShortClose"
                If currentUserDbRoles.Contains("Sig_SLShortClose") OrElse currentUserDbRoles.Contains("Sig_PlanningShortClose") Then
                    SerialNumberShortClose.Close()
                    SerialNumberShortClose.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeETLTestReports"
                'ETLTestReports.Close()
                'ETLTestReports.ShowDialog()

            Case "NodePTHAOI2"

                If currentUserDbRoles.Contains("Sig_AutoStageOutTRIPTHAOI") Then
                    FrmPTHAOI2.Close()
                    FrmPTHAOI2.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodePrdMaster"
                If currentUserDbRoles.Contains("Sig_Product_Master") Then
                    FrmProductMaster.Close()
                    FrmProductMaster.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeCTMaster"
                If currentUserDbRoles.Contains("Sig_CTMaster") Then
                    FormCTMaster.Close()
                    FormCTMaster.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeEMSMonthPlanDetails"
                If currentUserDbRoles.Contains("Sig_EMSPackPlan") Then
                    FormEmsMonthPlanDetails.Close()
                    FormEmsMonthPlanDetails.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "ETLTestReports"
                ETLReportsProcessing.Close()
                ETLReportsProcessing.ShowDialog()


            Case "NodeMPN"
                If currentUserDbRoles.Contains("Sig_MPNBlock") Then
                    FormMPNBlock.Close()
                    FormMPNBlock.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "PQEfileapproaval"
                'If currentUserDbRoles.Contains("Sig_MachineAndCellsMaster") Then
                FormPQEFileApproval.Close()
                FormPQEFileApproval.ShowDialog()
            Case "EMSChemicalPlan"
                FormEMSChemicalPlanDetails.Close()
                FormEMSChemicalPlanDetails.ShowDialog()

            Case "nodeStockDetails"
                FormEDCandMLC.Close()
                FormEDCandMLC.ShowDialog()


            Case "nodelinkcleaningsns"

                LinkeCleaningSerialNumbers.Close()
                LinkeCleaningSerialNumbers.ShowDialog()

            Case "NodePMScheduleTracker"
                If currentUserDbRoles.Contains("Sig_PMScheduletracker") Then
                    PM_Schedules_For_Backend_Machines.Close()
                    PM_Schedules_For_Backend_Machines.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "nodeCompMaster"
                If currentUserDbRoles.Contains("Sig_Component_Master") Then
                    FrmComponentMaster.Close()
                    FrmComponentMaster.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodevalPanelNum"
                If currentUserDbRoles.Contains("Sig_ValidatePanelNumbers") Then
                    FormValidatePanelNumbers.Close()
                    FormValidatePanelNumbers.ShowDialog()
                Else
                MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If


            Case "NodeInitoStrip"
                If currentUserDbRoles.Contains("Sig_InitoStripUpdate") Then
                    InitoStripLotvalidation.Close()
                    InitoStripLotvalidation.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeSNVerification"
                DuplicateSerialNumberValidation.Close()
                DuplicateSerialNumberValidation.ShowDialog()

            Case "nodeMcAndCells"
                If currentUserDbRoles.Contains("Sig_MachineAndCellsMaster") Then
                    FrmMachinesAndCells.Close()
                    FrmMachinesAndCells.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeInitoSNData"
                'If currentUserDbRoles.Contains("Sig_Rework") Or currentUserDbRoles.Contains("Sig_InspectionAfterRework") Then
                FrmInitoLogData.Close()
                FrmInitoLogData.ShowDialog()
                'Else

            Case "NodeMSLComponentTracking"
                If currentUserDbRoles.Contains("Sig_PCBA_Traceability") Then
                    FrmPpRunMSLComponentClosingTracker.Close()
                    FrmPpRunMSLComponentClosingTracker.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeAdminMaster"
                If currentUserDbRoles.Contains("Sig_Admin") Then
                    FrmMasterList.Close()
                    FrmMasterList.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "nodeCocSignatures"
                If currentUserDbRoles.Contains("Sig_Admin") Then
                    FrmCocSignatureUpload.Close()
                    FrmCocSignatureUpload.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeWorkOrderOperationChanges"

                FormWorkOrderOperationChange.Close()
                    FormWorkOrderOperationChange.ShowDialog()

            Case "nodeWorkOrder"
                If currentUserDbRoles.Contains("Sig_WorkOrder") Then
                    FrmWorkOrder.Close()
                    FrmWorkOrder.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeLabelPrint"
                If currentUserDbRoles.Contains("Sig_LabelPrint") Then
                    'FrmLabelPrint.Close()
                    FrmLabelPrint.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeStockTransfer"
                If currentUserDbRoles.Contains("Sig_StockTransfer") Or currentUserDbRoles.Contains("Sig_StockApprover") Then
                    FrmStockTransfer.Close()
                    FrmStockTransfer.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeKitPreparation"
                If currentUserDbRoles.Contains("Sig_Kit_Preparation") Then
                    FrmKitting.Close()
                    FrmKitting.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeDefectsMaster"
                If currentUserDbRoles.Contains("Sig_DefectsMaster") Then
                    FrmDefectsMaster.Close()
                    FrmDefectsMaster.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

                'Case "nodeStageOut"
                '    If currentUserDbRoles.Contains("Sig_User") Then
                '        FrmStageOut.Close()
                '        FrmStageOut.ShowDialog()
                '    Else
                '        MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                '    End If

            Case "nodeDebug"
                If currentUserDbRoles.Contains("Sig_Debug") Then
                    FormCookBook.Close()
                    FormCookBook.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeRework"
                If currentUserDbRoles.Contains("Sig_Rework") Or currentUserDbRoles.Contains("Sig_InspectionAfterRework") Then
                    FrmRework.Close()
                    FrmRework.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeManualTest"
                If currentUserDbRoles.Contains("Sig_MT") Then
                    FrmManualTest.Close()
                    FrmManualTest.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeBackendTrace"
                If currentUserDbRoles.Contains("Sig_Backend_Trace") Then
                    FrmBackEndTrace.Close()
                    FrmBackEndTrace.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeStencilMasterList"
                If currentUserDbRoles.Contains("Sig_StencilTechnician") Then
                    FormSigStencilMasterList.Close()
                    FormSigStencilMasterList.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeSqueegeeMasterList"
                If currentUserDbRoles.Contains("Sig_SqueegeeTech") Then
                    FormSigSqueegeemasterList.Close()
                    FormSigSqueegeemasterList.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeStageInIdleUnblock"
                If currentUserDbRoles.Contains("Sig_StageInIdleUnblock") Then
                    FrmStageInIdleUnblock.Close()
                    FrmStageInIdleUnblock.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeOperationTimings"
                If currentUserDbRoles.Contains("Sig_Operation_Timings") Then
                    FrmOperationTimings.Close()
                    FrmOperationTimings.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeProductionPlan"
                If currentUserDbRoles.Contains("Sig_Production_Plan") Then
                    FrmProductionPlan.Close()
                    FrmProductionPlan.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeUpdatePrdPlan"
                If currentUserDbRoles.Contains("Sig_Production_Plan") Then
                    FrmUpdatePlan.Close()
                    FrmUpdatePlan.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodePackPlan"
                If currentUserDbRoles.Contains("Sig_Production_Plan") Then
                    FrmPackPlan.Close()
                    FrmPackPlan.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeEmpList"
                If currentUserDbRoles.Contains("Sig_Employee_Master") Then
                    FrmEmployeeList.Close()
                    FrmEmployeeList.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeSkillLevels"
                If currentUserDbRoles.Contains("Sig_Skill_Levels") Then
                    FrmSkillLevels.Close()
                    FrmSkillLevels.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeFeeders"
                FrmFeeders.Close()
                FrmFeeders.ShowDialog()

            Case "nodeChangeSubAssySerialNb"
                If currentUserDbRoles.Contains("Sig_ChangeSubAssemblySerialNo") Then
                    FrmChangeSubAssyLink.Close()
                    FrmChangeSubAssyLink.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeCreateLot"
                FrmCreateLot.Close()
                FrmCreateLot.ShowDialog()

            Case "nodeLotInspection"
                FrmLotInspection.Close()
                FrmLotInspection.ShowDialog()

            Case "nodeDespatch"
                If currentUserDbRoles.Contains("Sig_Despatch") Then
                    FrmDespatch.Close()
                    FrmDespatch.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodePurchaseOrder"
                If currentUserDbRoles.Contains("Sig_PurchaseOrder") Then
                    FrmPurchaseOrder.Close()
                    FrmPurchaseOrder.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeAbb800x"
                If currentUserDbRoles.Contains("Sig_AutoStageOut_ABB800X") Then
                    FrmAbb800AutoStageOut.Close()
                    FrmAbb800AutoStageOut.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeTriAoi"
                If currentUserDbRoles.Contains("Sig_AutoStageOut_AOI") Then
                    FrmAutoStageOutTriAoi.Close()
                    FrmAutoStageOutTriAoi.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeTrixellMimo"
                If currentUserDbRoles.Contains("Sig_AutoStageOut_Trixell_MIMO") Then
                    FrmAutoStageOutTrixellMimo.Close()
                    FrmAutoStageOutTrixellMimo.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeThalesJTAG"
                If currentUserDbRoles.Contains("Sig_AutoStageOut_Thales_JTAG") Then
                    FrmAutoStageOutThalesJTAG.Close()
                    FrmAutoStageOutThalesJTAG.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeIgiMaster"
                If currentUserDbRoles.Contains("Sig_IGI_Master") Then
                    FrmIgiMaster.Close()
                    FrmIgiMaster.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeComponentBaking"
                If currentUserDbRoles.Contains("Sig_ComponentBaking") Then
                    ComponentBakingCheckSheet.Close()
                    ComponentBakingCheckSheet.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeMaterialPlan"
                If currentUserDbRoles.Contains("Sig_MaterialPlanning") Then
                    FrmMaterialPlanning.Close()
                    FrmMaterialPlanning.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeFrmMaterialPlanningWithLT"
                If currentUserDbRoles.Contains("Sig_MaterialPlanning") Then
                    FrmMaterialPlanningWithLT.Close()
                    FrmMaterialPlanningWithLT.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeFrmNetOffAndCTB"
                If currentUserDbRoles.Contains("Sig_MaterialPlanning") Then
                    FrmNetOffAndCTB.Close()
                    FrmNetOffAndCTB.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeDockAudit"
                If currentUserDbRoles.Contains("Sig_DockAudit") Then
                    FrmDockAudit.Close()
                    FrmDockAudit.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodePurchaseKPI"
                If currentUserDbRoles.Contains("Sig_Purchase_KPI") Then
                    FrmPurchaseKPI.Close()
                    FrmPurchaseKPI.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeDebugAcceptance"
                If currentUserDbRoles.Contains("Sig_Debug_Acceptance") Then
                    FrmDebugAcceptance.Close()
                    FrmDebugAcceptance.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "nodeForecastAnalysis"
                If currentUserDbRoles.Contains("Sig_Forecast_Analysis") Then
                    FrmForecastAnalysis.Close()
                    FrmForecastAnalysis.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If


            Case "NodePackingLabelPrint"
                If currentUserDbRoles.Contains("Sig_User") Then
                    FrmLabelPrintForFG.Close()
                    FrmLabelPrintForFG.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If


            Case "NodeShopfloorFinalGate"
                If currentUserDbRoles.Contains("Sig_User") Then
                    FormFgSentSerialNumbers.Close()
                    FormFgSentSerialNumbers.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeLeadTimeMatrix"
                If currentUserDbRoles.Contains("Sig_User") Then
                    FormLeadTimeMatrixForFg.Close()
                    FormLeadTimeMatrixForFg.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeEmployeeTrainingCertification"
                If currentUserDbRoles.Contains("Sig_TraainingCertificationForEmployee") Then
                    FormEmployeeTraningSheet.Close()
                    FormEmployeeTraningSheet.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeBulkStageOut"
                If currentUserDbRoles.Contains("Sig_BulkStageOut") Then
                    FormStageOutBulk.Close()
                    FormStageOutBulk.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeProductExpirey"
                If currentUserDbRoles.Contains("Sig_ProductExpirey") Then
                    FrmProductExpiry.Close()
                    FrmProductExpiry.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeFGAgeingTracker"
                FrmFGAgeingTracker.Close()
                FrmFGAgeingTracker.ShowDialog()

            Case "NodeFqaCheckList"
                FormFQACheckList.Close()
                FormFQACheckList.ShowDialog()

            Case "ndChangePw"
                FrmChangePw.Close()
                FrmChangePw.ShowDialog()
            Case "NodePreBakkingUnblock"
                If currentUserDbRoles.Contains("Sig_PreBakking_UnBlock") Then
                    FormPreBakking_UnBlock.Close()
                    FormPreBakking_UnBlock.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If


            Case "NodeLabelPrintT08"
                If currentUserDbRoles.Contains("Sig_T08LabelPrintAccess") Then
                    FormLabelPrintT08.Close()
                    FormLabelPrintT08.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeFrmAutoStageOutTriPTHAoi"
                If currentUserDbRoles.Contains("Sig_AutoStageOutTRIPTHAOI") Then
                    FrmAutoStageOutTriPTHAoi.Close()
                    FrmAutoStageOutTriPTHAoi.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeFormAutoStageOutAOINew"
                If currentUserDbRoles.Contains("Sig_FormAutoSigmaAOINew") Then
                    FrmAutoStageAOINew.Close()
                    FrmAutoStageAOINew.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeConcessionSerialNumberBlock"
                If currentUserDbRoles.Contains("Sig_ConcessionSerialNBBlock") Then
                    FrmConcessionSerialNumberBlock.Close()
                    FrmConcessionSerialNumberBlock.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeTraceVal"
                If currentUserDbRoles.Contains("Sig_PCBA_Traceability") Then
                    FrmPpRunVal.Close()
                    FrmPpRunVal.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeCycleCount"
                If currentUserDbRoles.Contains("Sig_CycleCount") Then
                    FormCycleCount.Close()
                    FormCycleCount.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeOperatorEfficiency"

                FormOperatorEfficiency.Close()
                FormOperatorEfficiency.ShowDialog()

            Case "NodeReInspection"
                If currentUserDbRoles.Contains("Sig_ReInspection") Then
                    FormReInspection.Close()
                    FormReInspection.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeTOFTracker"
                If currentUserDbRoles.Contains("Sig_TOFTracker") Then
                    TOFTracker.Close()
                    TOFTracker.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeHitachiOrderDetails"
                If currentUserDbRoles.Contains("Sig_TOFTracker") Then
                    FormHitachiOrderDetails.Close()
                    FormHitachiOrderDetails.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeUnitLocation"
                If currentUserDbRoles.Contains("Sig_ElephantMarker") Then
                    FrmViewUnitLocation.Close()
                    FrmViewUnitLocation.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeThalesSerialNumber"

                FormThalesSerialNumbers.Close()
                    FormThalesSerialNumbers.ShowDialog()

            Case "NodeKittingPlanvActual"
                FormKittingStatus.Close()
                FormKittingStatus.ShowDialog()
            Case "NodeBlockUnblock"
                FrmBlockUnblock.Close()
                FrmBlockUnblock.ShowDialog()
            Case "NodeMarryCorrection"
                If currentUserDbRoles.Contains("Sig_ReworkQualityApprover") Then
                    FormMarryChange.Close()
                    FormMarryChange.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeUnStopLine"
                If currentUserDbRoles.Contains("Sig_LineStart") Then
                    FormUnblockLineStop.Close()
                    FormUnblockLineStop.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeLotVerification"
                FrmLotVerification.Close()
                FrmLotVerification.ShowDialog()
            Case "NodeInitoNGLog"
                InitoTestLogCapture.Close()
                InitoTestLogCapture.ShowDialog()
            Case "NodeInitoLaserEtch"
                If currentUserDbRoles.Contains("Sig_LabelPrint") Then
                    InitoLaserEtching.Close()
                    InitoLaserEtching.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "NodeInitoLaserEtchPlanning"
                If currentUserDbRoles.Contains("Sig_LaserEtchPlanner") OrElse currentUserDbRoles.Contains("Sig_Admin") Then
                    FrmInitoLaserEtchPlanning.Close()
                    FrmInitoLaserEtchPlanning.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If
            Case "InitoDailyTracker"
                InitoDailyTracker.Close()
                InitoDailyTracker.ShowDialog()

            Case "NodeHumidityChamberLog"
                FrmHumidityChamberLog.Close()
                FrmHumidityChamberLog.ShowDialog()

            Case "NodeRmaTracker"
                FrmRmaTracker.Close()
                FrmRmaTracker.ShowDialog()

            Case "NodeFaceAuthStageRules"
                If currentUserDbRoles.Contains("Sig_FaceAuthAdmin") OrElse currentUserDbRoles.Contains("Sig_Admin") Then
                    FrmFaceAuthStageRules.Close()
                    FrmFaceAuthStageRules.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeDanaAutoLabelPrinting"
                FrmDANA_Auto_Lable_Printing.Close()
                FrmDANA_Auto_Lable_Printing.ShowDialog()

            Case "NodeCreditPlanUpload"
                If currentUserDbRoles.Contains("Sig_CreditPlanUpload") Then
                    FrmCTBInput.Close()
                    FrmCTBInput.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodePpTraceabilityRelink"
                If currentUserDbRoles.Contains("Sig_Admin") Then
                    FrmPpTraceabilityRelink.Close()
                    FrmPpTraceabilityRelink.ShowDialog()
                Else
                    MsgBox("Access Denied", MsgBoxStyle.Exclamation)
                End If

            Case "NodeCustomerApproval"
                ' Index lists every record; New / Details / Approval open CustomerApproval from there.
                CustomerApprovalIndex.Close()
                CustomerApprovalIndex.ShowDialog()

            Case "NodeStageRevertBulk"
                ' No role check here - any user can open this to SUBMIT a revert
                ' request. The "Pending Approvals" tab inside only appears for users
                ' holding Sig_QualityRevertApproval/Sig_Admin, and only they can revert.
                FrmStageRevertBulk.Close()
                FrmStageRevertBulk.ShowDialog()

            Case "NodeSerialNbFailureAnalysis"
                ' Read-only report - no role check, same as its Reports page entry.
                FrmSerialNbFailureAnalysis.Close()
                FrmSerialNbFailureAnalysis.ShowDialog()

            Case "NodeFailureAnalysisBySerialNb"
                ' Read-only report (the serial's own failures only) - no role check.
                FrmFailureAnalysisBySerialNb.Close()
                FrmFailureAnalysisBySerialNb.ShowDialog()

            Case "NodeBackendTraceManualLink"
                ' No role check here - the screen opens read-only so anyone can inspect
                ' what a work order is linked to. The two write actions inside are
                ' enabled only for Sig_BackendTraceLink/Sig_Admin.
                FrmBackendTraceManualLink.Close()
                FrmBackendTraceManualLink.ShowDialog()

            Case "NodeNiceLabelPrintSetup"
                If currentUserDbRoles.Contains("Sig_NiceLabelPrint") OrElse currentUserDbRoles.Contains("Sig_Admin") Then
                    FrmNiceLabelPrintSetup.Close()
                    FrmNiceLabelPrintSetup.ShowDialog()
                Else
                    MessageBox.Show("Access Denied. Contact your administrator to get NiceLabel Print access.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

        End Select

        treeSigma.SelectedNode = e.Node.Parent
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        Application.Exit()
    End Sub

    Private Sub LnkExpand_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LnkExpand.LinkClicked
        treeSigma.ExpandAll()
        For Each nd As TreeNode In treeSigma.Nodes
            If nd.GetNodeCount(True) > 0 Then
                nd.BackColor = Color.Silver
            End If
        Next
    End Sub

    Private Sub LinkCollapse_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkCollapse.LinkClicked
        treeSigma.CollapseAll()
        For Each nd As TreeNode In treeSigma.Nodes
            nd.BackColor = Color.Transparent
        Next
    End Sub


End Class