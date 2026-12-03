<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSigmaEmsMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim TreeNode1 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Product Master")
        Dim TreeNode2 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Component Master")
        Dim TreeNode3 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("CT Master")
        Dim TreeNode4 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Machines and Cells")
        Dim TreeNode5 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Operation Timings")
        Dim TreeNode6 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("PCBA BOM")
        Dim TreeNode7 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Defect List")
        Dim TreeNode8 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Employee List")
        Dim TreeNode9 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Skill Levels")
        Dim TreeNode10 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("IGI Master")
        Dim TreeNode11 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Employee Training Certification")
        Dim TreeNode12 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Product Expirey")
        Dim TreeNode13 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("UnBlock PreBakking")
        Dim TreeNode14 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("MPN Block")
        Dim TreeNode15 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Concession Serial Number Block")
        Dim TreeNode16 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Hitachi TOF Tracker")
        Dim TreeNode17 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("PM Schedule Tracker for backend machines")
        Dim TreeNode18 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Hitachi Order Details")
        Dim TreeNode19 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Master", New System.Windows.Forms.TreeNode() {TreeNode1, TreeNode2, TreeNode3, TreeNode4, TreeNode5, TreeNode6, TreeNode7, TreeNode8, TreeNode9, TreeNode10, TreeNode11, TreeNode12, TreeNode13, TreeNode14, TreeNode15, TreeNode16, TreeNode17, TreeNode18})
        Dim TreeNode20 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Stencil Master List")
        Dim TreeNode21 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Squeegee Master List")
        Dim TreeNode22 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Stage-In Idle Unblock")
        Dim TreeNode23 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Process", New System.Windows.Forms.TreeNode() {TreeNode20, TreeNode21, TreeNode22})
        Dim TreeNode24 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Purchase Order")
        Dim TreeNode25 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Pack Plan")
        Dim TreeNode26 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Production Plan")
        Dim TreeNode27 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Update Production Plan")
        Dim TreeNode28 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Material Planning")
        Dim TreeNode29 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Material Planning With LT")
        Dim TreeNode30 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Work Order")
        Dim TreeNode31 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Forecast Analysis")
        Dim TreeNode32 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Lead Time Matrix")
        Dim TreeNode33 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("RMA Summary")
        Dim TreeNode34 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Kitting Plan vs Actual")
        Dim TreeNode35 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Thales Serial Number")
        Dim TreeNode36 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("EMS Pack Plan")
        Dim TreeNode37 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("EMS Chemical Plan")
        Dim TreeNode38 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("FG Wise(EDC,ECS,ECM) Stock Details")
        Dim TreeNode110 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Credit Plan Upload")
        Dim TreeNode39 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Planning", New System.Windows.Forms.TreeNode() {TreeNode24, TreeNode25, TreeNode26, TreeNode27, TreeNode28, TreeNode29, TreeNode30, TreeNode31, TreeNode32, TreeNode33, TreeNode34, TreeNode35, TreeNode36, TreeNode37, TreeNode38, TreeNode110})
        Dim TreeNode40 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Purchase KPI")
        Dim TreeNode41 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Stock Transfer Tool")
        Dim TreeNode42 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Purchase", New System.Windows.Forms.TreeNode() {TreeNode40, TreeNode41})
        Dim TreeNode43 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Label Print")
        Dim TreeNode44 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Kit Preparation")
        Dim TreeNode45 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Kitting", New System.Windows.Forms.TreeNode() {TreeNode43, TreeNode44})
        Dim TreeNode46 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Traceability")
        Dim TreeNode47 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Treaceability Serial Number Linking")
        Dim TreeNode48 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("MSL Component Tracking")
        Dim TreeNode49 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Feeders")
        Dim TreeNode50 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("SMT", New System.Windows.Forms.TreeNode() {TreeNode46, TreeNode47, TreeNode48, TreeNode49})
        Dim TreeNode51 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Debug Acceptance")
        Dim TreeNode52 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Debug")
        Dim TreeNode53 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Rework")
        Dim TreeNode54 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Manual Test")
        Dim TreeNode55 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Backend Traceability")
        Dim TreeNode56 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Create FQA Lot")
        Dim TreeNode57 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Lot Inspection")
        Dim TreeNode58 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Dock Audit")
        Dim TreeNode59 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Despatch")
        Dim TreeNode60 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Packing Label Print")
        Dim TreeNode61 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Shopfloor Final Gate")
        Dim TreeNode62 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Bulk Stage Out")
        Dim TreeNode63 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("FG Ageing Tracker")
        Dim TreeNode64 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Label Print For T08")
        Dim TreeNode65 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Cycle Count")
        Dim TreeNode66 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Operator Efficiency")
        Dim TreeNode67 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Mark Elephant Chart")
        Dim TreeNode68 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Re-Inspection")
        Dim TreeNode69 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Block/UnBlock Units")
        Dim TreeNode70 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Serial Number Short Close")
        Dim TreeNode71 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Work Order Operation Change")
        Dim TreeNode72 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Marry Correction")
        Dim TreeNode73 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("PQE-ECN & ESC Approval")
        Dim TreeNode74 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Lot Code Varification")
        Dim TreeNode75 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Un Stop Line")
        Dim TreeNode76 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Inito Strip Data")
        Dim TreeNode77 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("FQA Check list")
        Dim TreeNode78 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Component Baking")
        Dim TreeNode79 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Serial Number Duplicates Verification")
        Dim TreeNode80 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Link Cleaning Serial Numbers")
        Dim TreeNode81 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("INITO SN Data For DeviceCode")
        Dim TreeNode82 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Validate Panel Numbers")
        Dim TreeNode83 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("ETL_ReportFileRename")
        Dim TreeNode84 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Inito NG Log Capture and Validation")
        Dim TreeNode85 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Inito Laser Etch")
        Dim TreeNode86 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Inito Daily Tracker")
        Dim TreeNode87 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("COC Signatures")
        Dim TreeNode88 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Inito Laser Etch Planning")
        Dim TreeNode89 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Humidity Chamber Tracker")
        Dim TreeNode90 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("RMA")
        Dim TreeNode91 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Face Auth Stage Rules")
        Dim TreeNode92 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("DANA Auto Label Printing")
        Dim TreeNode93 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Stage Revert Request")
        Dim TreeNode94 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Backend Trace Manual Linking")
        Dim TreeNode95 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("NiceLabel Print Setup")
        Dim TreeNode111 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("PP Traceability Relink")
        Dim TreeNode112 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Customer Approval")
        Dim TreeNode113 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Serial Number Failure Analysis")
        Dim TreeNode114 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Failure Analysis Based on Serial Number")
        Dim TreeNode96 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Operation", New System.Windows.Forms.TreeNode() {TreeNode51, TreeNode52, TreeNode53, TreeNode54, TreeNode55, TreeNode56, TreeNode57, TreeNode58, TreeNode59, TreeNode60, TreeNode61, TreeNode62, TreeNode63, TreeNode64, TreeNode65, TreeNode66, TreeNode67, TreeNode68, TreeNode69, TreeNode70, TreeNode71, TreeNode72, TreeNode73, TreeNode74, TreeNode75, TreeNode76, TreeNode77, TreeNode78, TreeNode79, TreeNode80, TreeNode81, TreeNode82, TreeNode83, TreeNode84, TreeNode85, TreeNode86, TreeNode87, TreeNode88, TreeNode89, TreeNode90, TreeNode91, TreeNode92, TreeNode93, TreeNode94, TreeNode95, TreeNode111, TreeNode112, TreeNode113, TreeNode114})
        Dim TreeNode97 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("ABB PACT 800 X")
        Dim TreeNode98 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("TRI AOI")
        Dim TreeNode99 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("TRI PTH AOI")
        Dim TreeNode100 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Trixell MIMO")
        Dim TreeNode101 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Thales JTAG")
        Dim TreeNode102 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("KOHYOUNG AOI")
        Dim TreeNode103 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("PTH AOI-2")
        Dim TreeNode104 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Auto Stage Out", New System.Windows.Forms.TreeNode() {TreeNode97, TreeNode98, TreeNode99, TreeNode100, TreeNode101, TreeNode102, TreeNode103})
        Dim TreeNode105 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Admin Master List")
        Dim TreeNode106 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Change Sub Assembly Serial No.")
        Dim TreeNode107 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Admin", New System.Windows.Forms.TreeNode() {TreeNode105, TreeNode106})
        Dim TreeNode108 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("Change Password")
        Dim TreeNode109 As System.Windows.Forms.TreeNode = New System.Windows.Forms.TreeNode("My Account", New System.Windows.Forms.TreeNode() {TreeNode108})
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSigmaEmsMain))
        Me.LblYear = New System.Windows.Forms.Label()
        Me.LblMonth = New System.Windows.Forms.Label()
        Me.LblDate = New System.Windows.Forms.Label()
        Me.BtnExit = New System.Windows.Forms.Button()
        Me.treeSigma = New System.Windows.Forms.TreeView()
        Me.LblUser = New System.Windows.Forms.Label()
        Me.LnkExpand = New System.Windows.Forms.LinkLabel()
        Me.LinkCollapse = New System.Windows.Forms.LinkLabel()
        Me.LblVersion = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'LblYear
        '
        Me.LblYear.AutoSize = True
        Me.LblYear.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblYear.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblYear.Location = New System.Drawing.Point(418, 45)
        Me.LblYear.MinimumSize = New System.Drawing.Size(40, 0)
        Me.LblYear.Name = "LblYear"
        Me.LblYear.Size = New System.Drawing.Size(41, 17)
        Me.LblYear.TabIndex = 14
        Me.LblYear.Text = "YYYY"
        Me.LblYear.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblMonth
        '
        Me.LblMonth.AutoSize = True
        Me.LblMonth.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMonth.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMonth.Location = New System.Drawing.Point(367, 45)
        Me.LblMonth.MinimumSize = New System.Drawing.Size(35, 0)
        Me.LblMonth.Name = "LblMonth"
        Me.LblMonth.Size = New System.Drawing.Size(45, 17)
        Me.LblMonth.TabIndex = 13
        Me.LblMonth.Text = "MMM"
        Me.LblMonth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblDate
        '
        Me.LblDate.AutoSize = True
        Me.LblDate.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblDate.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDate.Location = New System.Drawing.Point(330, 45)
        Me.LblDate.MinimumSize = New System.Drawing.Size(30, 0)
        Me.LblDate.Name = "LblDate"
        Me.LblDate.Size = New System.Drawing.Size(30, 17)
        Me.LblDate.TabIndex = 12
        Me.LblDate.Text = "DD"
        Me.LblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'BtnExit
        '
        Me.BtnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnExit.Location = New System.Drawing.Point(384, 460)
        Me.BtnExit.Name = "BtnExit"
        Me.BtnExit.Size = New System.Drawing.Size(75, 23)
        Me.BtnExit.TabIndex = 15
        Me.BtnExit.Text = "E&xit"
        Me.BtnExit.UseVisualStyleBackColor = True
        '
        'treeSigma
        '
        Me.treeSigma.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.treeSigma.ItemHeight = 24
        Me.treeSigma.Location = New System.Drawing.Point(19, 82)
        Me.treeSigma.Name = "treeSigma"
        TreeNode1.Name = "nodePrdMaster"
        TreeNode1.Text = "Product Master"
        TreeNode2.Name = "nodeCompMaster"
        TreeNode2.Text = "Component Master"
        TreeNode3.Name = "NodeCTMaster"
        TreeNode3.Text = "CT Master"
        TreeNode4.Name = "nodeMcAndCells"
        TreeNode4.Text = "Machines and Cells"
        TreeNode5.Name = "nodeOperationTimings"
        TreeNode5.Text = "Operation Timings"
        TreeNode6.Name = "nodePcbaBom"
        TreeNode6.Text = "PCBA BOM"
        TreeNode7.Name = "nodeDefectsMaster"
        TreeNode7.Text = "Defect List"
        TreeNode8.Name = "nodeEmpList"
        TreeNode8.Text = "Employee List"
        TreeNode9.Name = "nodeSkillLevels"
        TreeNode9.Text = "Skill Levels"
        TreeNode10.Name = "nodeIgiMaster"
        TreeNode10.Text = "IGI Master"
        TreeNode11.Name = "NodeEmployeeTrainingCertification"
        TreeNode11.Text = "Employee Training Certification"
        TreeNode12.Name = "NodeProductExpirey"
        TreeNode12.Text = "Product Expirey"
        TreeNode13.Name = "NodePreBakkingUnblock"
        TreeNode13.Text = "UnBlock PreBakking"
        TreeNode14.Name = "NodeMPN"
        TreeNode14.Text = "MPN Block"
        TreeNode15.Name = "NodeConcessionSerialNumberBlock"
        TreeNode15.Text = "Concession Serial Number Block"
        TreeNode16.Name = "NodeTOFTracker"
        TreeNode16.Text = "Hitachi TOF Tracker"
        TreeNode17.Name = "NodePMScheduleTracker"
        TreeNode17.Text = "PM Schedule Tracker for backend machines"
        TreeNode18.Name = "NodeHitachiOrderDetails"
        TreeNode18.Text = "Hitachi Order Details"
        TreeNode19.Name = "nodeMaster"
        TreeNode19.Text = "Master"
        TreeNode20.Name = "NodeStencilMasterList"
        TreeNode20.Text = "Stencil Master List"
        TreeNode21.Name = "NodeSqueegeeMasterList"
        TreeNode21.Text = "Squeegee Master List"
        TreeNode22.Name = "NodeStageInIdleUnblock"
        TreeNode22.Text = "Stage-In Idle Unblock"
        TreeNode23.Name = "NodeProcess"
        TreeNode23.Text = "Process"
        TreeNode24.Name = "nodePurchaseOrder"
        TreeNode24.Text = "Purchase Order"
        TreeNode25.Name = "nodePackPlan"
        TreeNode25.Text = "Pack Plan"
        TreeNode26.Name = "nodeProductionPlan"
        TreeNode26.Text = "Production Plan"
        TreeNode27.Name = "nodeUpdatePrdPlan"
        TreeNode27.Text = "Update Production Plan"
        TreeNode28.Name = "nodeMaterialPlan"
        TreeNode28.Text = "Material Planning"
        TreeNode29.Name = "NodeFrmMaterialPlanningWithLT"
        TreeNode29.Text = "Material Planning With LT"
        TreeNode30.Name = "nodeWorkOrder"
        TreeNode30.Text = "Work Order"
        TreeNode31.Name = "nodeForecastAnalysis"
        TreeNode31.Text = "Forecast Analysis"
        TreeNode32.Name = "NodeLeadTimeMatrix"
        TreeNode32.Text = "Lead Time Matrix"
        TreeNode33.Name = "NodeRMA"
        TreeNode33.Text = "RMA Summary"
        TreeNode34.Name = "NodeKittingPlanvActual"
        TreeNode34.Text = "Kitting Plan vs Actual"
        TreeNode35.Name = "NodeThalesSerialNumber"
        TreeNode35.Text = "Thales Serial Number"
        TreeNode36.Name = "NodeEMSMonthPlanDetails"
        TreeNode36.Text = "EMS Pack Plan"
        TreeNode37.Name = "EMSChemicalPlan"
        TreeNode37.Text = "EMS Chemical Plan"
        TreeNode38.Name = "nodeStockDetails"
        TreeNode38.Text = "FG Wise(EDC,ECS,ECM) Stock Details"
        TreeNode39.Name = "FG Wise(EDC,ECS,ECM) Stock Details"
        TreeNode39.Text = "Planning"
        TreeNode40.Name = "nodePurchaseKPI"
        TreeNode40.Text = "Purchase KPI"
        TreeNode41.Name = "NodeStockTransfer"
        TreeNode41.Text = "Stock Transfer Tool"
        TreeNode42.Name = "nodePurchase"
        TreeNode42.Text = "Purchase"
        TreeNode43.Name = "nodeLabelPrint"
        TreeNode43.Text = "Label Print"
        TreeNode44.Name = "nodeKitPreparation"
        TreeNode44.Text = "Kit Preparation"
        TreeNode45.Name = "nodeKitting"
        TreeNode45.Text = "Kitting"
        TreeNode46.Name = "NodeTraceVal"
        TreeNode46.Text = "Traceability"
        TreeNode47.Name = "nodeTraceSlNbLink"
        TreeNode47.Text = "Treaceability Serial Number Linking"
        TreeNode48.Name = "NodeMSLComponentTracking"
        TreeNode48.Text = "MSL Component Tracking"
        TreeNode49.Name = "nodeFeeders"
        TreeNode49.Text = "Feeders"
        TreeNode50.Name = "nodeSMT"
        TreeNode50.Text = "SMT"
        TreeNode51.Name = "nodeDebugAcceptance"
        TreeNode51.Text = "Debug Acceptance"
        TreeNode52.Name = "nodeDebug"
        TreeNode52.Text = "Debug"
        TreeNode53.Name = "nodeRework"
        TreeNode53.Text = "Rework"
        TreeNode54.Name = "nodeManualTest"
        TreeNode54.Text = "Manual Test"
        TreeNode55.Name = "nodeBackendTrace"
        TreeNode55.Text = "Backend Traceability"
        TreeNode56.Name = "nodeCreateLot"
        TreeNode56.Text = "Create FQA Lot"
        TreeNode57.Name = "nodeLotInspection"
        TreeNode57.Text = "Lot Inspection"
        TreeNode58.Name = "nodeDockAudit"
        TreeNode58.Text = "Dock Audit"
        TreeNode59.Name = "nodeDespatch"
        TreeNode59.Text = "Despatch"
        TreeNode60.Name = "NodePackingLabelPrint"
        TreeNode60.Text = "Packing Label Print"
        TreeNode61.Name = "NodeShopfloorFinalGate"
        TreeNode61.Text = "Shopfloor Final Gate"
        TreeNode62.Name = "NodeBulkStageOut"
        TreeNode62.Text = "Bulk Stage Out"
        TreeNode63.Name = "NodeFGAgeingTracker"
        TreeNode63.Text = "FG Ageing Tracker"
        TreeNode64.Name = "NodeLabelPrintT08"
        TreeNode64.Text = "Label Print For T08"
        TreeNode65.Name = "NodeCycleCount"
        TreeNode65.Text = "Cycle Count"
        TreeNode66.Name = "NodeOperatorEfficiency"
        TreeNode66.Text = "Operator Efficiency"
        TreeNode67.Name = "NodeUnitLocation"
        TreeNode67.Text = "Mark Elephant Chart"
        TreeNode68.Name = "NodeReInspection"
        TreeNode68.Text = "Re-Inspection"
        TreeNode69.Name = "NodeBlockUnblock"
        TreeNode69.Text = "Block/UnBlock Units"
        TreeNode70.Name = "nodeSLShortClose"
        TreeNode70.Text = "Serial Number Short Close"
        TreeNode71.Name = "NodeWorkOrderOperationChanges"
        TreeNode71.Text = "Work Order Operation Change"
        TreeNode72.Name = "NodeMarryCorrection"
        TreeNode72.Text = "Marry Correction"
        TreeNode73.Name = "PQEfileapproaval"
        TreeNode73.Text = "PQE-ECN & ESC Approval"
        TreeNode74.Name = "NodeLotVerification"
        TreeNode74.Text = "Lot Code Varification"
        TreeNode75.Name = "NodeUnStopLine"
        TreeNode75.Text = "Un Stop Line"
        TreeNode76.Name = "NodeInitoStrip"
        TreeNode76.Text = "Inito Strip Data"
        TreeNode77.Name = "NodeFqaCheckList"
        TreeNode77.Text = "FQA Check list"
        TreeNode78.Name = "NodeComponentBaking"
        TreeNode78.Text = "Component Baking"
        TreeNode79.Name = "NodeSNVerification"
        TreeNode79.Text = "Serial Number Duplicates Verification"
        TreeNode80.Name = "nodelinkcleaningsns"
        TreeNode80.Text = "Link Cleaning Serial Numbers"
        TreeNode81.Name = "NodeInitoSNData"
        TreeNode81.Text = "INITO SN Data For DeviceCode"
        TreeNode82.Name = "NodevalPanelNum"
        TreeNode82.Text = "Validate Panel Numbers"
        TreeNode83.Name = "ETLTestReports"
        TreeNode83.Text = "ETL_ReportFileRename"
        TreeNode84.Name = "NodeInitoNGLog"
        TreeNode84.Text = "Inito NG Log Capture and Validation"
        TreeNode85.Name = "NodeInitoLaserEtch"
        TreeNode85.Text = "Inito Laser Etch"
        TreeNode86.Name = "InitoDailyTracker"
        TreeNode86.Text = "Inito Daily Tracker"
        TreeNode87.Name = "nodeCocSignatures"
        TreeNode87.Text = "COC Signatures"
        TreeNode88.Name = "NodeInitoLaserEtchPlanning"
        TreeNode88.Text = "Inito Laser Etch Planning"
        TreeNode89.Name = "NodeHumidityChamberLog"
        TreeNode89.Text = "Humidity Chamber Tracker"
        TreeNode90.Name = "NodeRmaTracker"
        TreeNode90.Text = "RMA"
        TreeNode91.Name = "NodeFaceAuthStageRules"
        TreeNode91.Text = "Face Auth Stage Rules"
        TreeNode92.Name = "NodeDanaAutoLabelPrinting"
        TreeNode92.Text = "DANA Auto Label Printing"
        TreeNode93.Name = "NodeStageRevertBulk"
        TreeNode93.Text = "Stage Revert Request"
        TreeNode94.Name = "NodeBackendTraceManualLink"
        TreeNode94.Text = "Backend Trace Manual Linking"
        TreeNode95.Name = "NodeNiceLabelPrintSetup"
        TreeNode95.Text = "NiceLabel Print Setup"
        TreeNode110.Name = "NodeCreditPlanUpload"
        TreeNode110.Text = "Credit Plan Upload"
        TreeNode111.Name = "NodePpTraceabilityRelink"
        TreeNode111.Text = "PP Traceability Relink"
        TreeNode112.Name = "NodeCustomerApproval"
        TreeNode112.Text = "Customer Approval"
        TreeNode113.Name = "NodeSerialNbFailureAnalysis"
        TreeNode113.Text = "Serial Number Failure Analysis"
        TreeNode114.Name = "NodeFailureAnalysisBySerialNb"
        TreeNode114.Text = "Failure Analysis Based on Serial Number"
        TreeNode96.Name = "nodeOperation"
        TreeNode96.Text = "Operation"
        TreeNode97.Name = "nodeAbb800x"
        TreeNode97.Text = "ABB PACT 800 X"
        TreeNode98.Name = "nodeTriAoi"
        TreeNode98.Text = "TRI AOI"
        TreeNode99.Name = "NodeFrmAutoStageOutTriPTHAoi"
        TreeNode99.Text = "TRI PTH AOI"
        TreeNode100.Name = "nodeTrixellMimo"
        TreeNode100.Text = "Trixell MIMO"
        TreeNode101.Name = "nodeThalesJTAG"
        TreeNode101.Text = "Thales JTAG"
        TreeNode102.Name = "NodeFormAutoStageOutAOINew"
        TreeNode102.Text = "KOHYOUNG AOI"
        TreeNode103.Name = "NodePTHAOI2"
        TreeNode103.Text = "PTH AOI-2"
        TreeNode104.Name = "nodeAutoStageOut"
        TreeNode104.Text = "Auto Stage Out"
        TreeNode105.Name = "nodeAdminMaster"
        TreeNode105.Text = "Admin Master List"
        TreeNode106.Name = "nodeChangeSubAssySerialNb"
        TreeNode106.Text = "Change Sub Assembly Serial No."
        TreeNode107.Name = "nodeAdmin"
        TreeNode107.Text = "Admin"
        TreeNode108.Name = "ndChangePw"
        TreeNode108.Text = "Change Password"
        TreeNode109.Name = "Node0"
        TreeNode109.Text = "My Account"
        Me.treeSigma.Nodes.AddRange(New System.Windows.Forms.TreeNode() {TreeNode19, TreeNode23, TreeNode39, TreeNode42, TreeNode45, TreeNode50, TreeNode96, TreeNode104, TreeNode107, TreeNode109})
        Me.treeSigma.Size = New System.Drawing.Size(443, 373)
        Me.treeSigma.TabIndex = 17
        '
        'LblUser
        '
        Me.LblUser.AutoSize = True
        Me.LblUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUser.Location = New System.Drawing.Point(13, 45)
        Me.LblUser.Name = "LblUser"
        Me.LblUser.Size = New System.Drawing.Size(35, 13)
        Me.LblUser.TabIndex = 18
        Me.LblUser.Text = "User: "
        '
        'LnkExpand
        '
        Me.LnkExpand.AutoSize = True
        Me.LnkExpand.Location = New System.Drawing.Point(377, 82)
        Me.LnkExpand.Name = "LnkExpand"
        Me.LnkExpand.Size = New System.Drawing.Size(57, 13)
        Me.LnkExpand.TabIndex = 21
        Me.LnkExpand.TabStop = True
        Me.LnkExpand.Text = "Expand All"
        '
        'LinkCollapse
        '
        Me.LinkCollapse.AutoSize = True
        Me.LinkCollapse.Location = New System.Drawing.Point(377, 110)
        Me.LinkCollapse.Name = "LinkCollapse"
        Me.LinkCollapse.Size = New System.Drawing.Size(61, 13)
        Me.LinkCollapse.TabIndex = 22
        Me.LinkCollapse.TabStop = True
        Me.LinkCollapse.Text = "Collapse All"
        '
        'LblVersion
        '
        Me.LblVersion.AutoSize = True
        Me.LblVersion.Location = New System.Drawing.Point(13, 465)
        Me.LblVersion.Name = "LblVersion"
        Me.LblVersion.Size = New System.Drawing.Size(45, 13)
        Me.LblVersion.TabIndex = 23
        Me.LblVersion.Text = "Version:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(446, 15)
        Me.Label1.TabIndex = 24
        Me.Label1.Text = "                        Shop floor Inventory Guide && Material Administration    " &
    "                        "
        '
        'FrmSigmaEmsMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnExit
        Me.ClientSize = New System.Drawing.Size(474, 499)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.LblVersion)
        Me.Controls.Add(Me.LinkCollapse)
        Me.Controls.Add(Me.LnkExpand)
        Me.Controls.Add(Me.LblUser)
        Me.Controls.Add(Me.treeSigma)
        Me.Controls.Add(Me.BtnExit)
        Me.Controls.Add(Me.LblYear)
        Me.Controls.Add(Me.LblMonth)
        Me.Controls.Add(Me.LblDate)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(20, 20)
        Me.Name = "FrmSigmaEmsMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SIGMA EMS"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LblYear As System.Windows.Forms.Label
    Friend WithEvents LblMonth As System.Windows.Forms.Label
    Friend WithEvents LblDate As System.Windows.Forms.Label
    Friend WithEvents BtnExit As System.Windows.Forms.Button
    Friend WithEvents treeSigma As System.Windows.Forms.TreeView
    Friend WithEvents LblUser As System.Windows.Forms.Label
    Friend WithEvents LnkExpand As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkCollapse As System.Windows.Forms.LinkLabel
    Friend WithEvents LblVersion As System.Windows.Forms.Label
    Friend WithEvents Label1 As Label
End Class
