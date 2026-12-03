
Imports System.Data.SqlClient
Imports System.Data
Imports System.Windows.Forms.DataVisualization.Charting
Public Class FailureAnalysisG09
    Dim sqlCmd As New SqlCommand
    Dim SigmaEmsConn As New SqlConnection(SigmaEms.My.Settings.SigmaEmsConnectionString)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'G09analysis.ProjectListDatasource' table. You can move, or remove it, as needed.
        Me.ProjectListDatasourceTableAdapter.Fill(Me.G09analysis.ProjectListDataSource)

        cmbProjects.SelectedIndex = -1
        cmbProducts.SelectedIndex = -1
        cmbWorkOrder.SelectedIndex = -1
        cmbStage.SelectedIndex = -1
        rb2.Checked = True

        Chart1.Legends("Legend1").Enabled = False
        With Chart1
            .BackColor = Color.FloralWhite
            .BorderSkin.SkinStyle = BorderSkinStyle.Emboss
            .BorderlineColor = Color.Maroon
            .BorderlineWidth = 1
            .BorderlineDashStyle = ChartDashStyle.Solid
        End With
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        ParameterValue.Visible = False
        'txtFromDate.Text = Format(Now.AddDays(-1), "dd-MMM-yyyy")
        'txtToDate.Text = Format(Now, "dd-MMM-yyyy")
        cmbShift.SelectedIndex = 0



    End Sub

    Private Sub Chart1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub cmbProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProducts.SelectedIndexChanged
        If cmbProducts.SelectedIndex = -1 Then Exit Sub
        Me.WorkOrderDatasourceTableAdapter.Fill(Me.G09analysis.WorkOrderDatasource, cmbProducts.SelectedValue)
        Me.StageDatasourceTableAdapter.Fill(Me.G09analysis.StageDatasource, cmbWorkOrder.SelectedValue, cmbProducts.SelectedValue)

    End Sub

    Private Sub cmbProjects_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProjects.SelectedIndexChanged
        If cmbProjects.SelectedIndex = -1 Then Exit Sub
        Me.ProductListDatasourceTableAdapter.Fill(Me.G09analysis.ProductListDatasource, cmbProjects.SelectedValue)
        Me.WorkOrderDatasourceTableAdapter.Fill(Me.G09analysis.WorkOrderDatasource, cmbProducts.SelectedValue)
        Me.StageDatasourceTableAdapter.Fill(Me.G09analysis.StageDatasource, cmbWorkOrder.SelectedValue, cmbProducts.SelectedValue)
        If cmbProjects.Text.Contains("G09") Then
            Defectcode.Visible = True
        Else
            Defectcode.Visible = False
        End If

    End Sub

    Private Sub cmbWorkOrder_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbWorkOrder.SelectedIndexChanged
        If cmbWorkOrder.SelectedIndex = -1 Then Exit Sub
        Me.StageDatasourceTableAdapter.Fill(Me.G09analysis.StageDatasource, cmbWorkOrder.SelectedValue, cmbProducts.SelectedValue)
    End Sub

    Private Sub updateYieldData()

        Application.DoEvents()
        'Dim sqlConn As New SqlConnection("Data Source=centumts2012;Initial Catalog=SigmaEms;Integrated Security=True")
        'Dim cmdTxt As String = "FailureAnalysisYieldData"
        'Dim dataTable As DataTable = FailureAnalysisYieldData(cmbProjects.SelectedValue, cmbProducts.SelectedValue, cmbWorkOrder.SelectedValue, cmbStage.SelectedValue, txtTimeFrom.Text, txtTimeFrom.Text)
        'dgvYield.DataSource = dataTable
        Application.DoEvents()
        Dim cmdTxt As String = ""

        If chkShowDetails.Checked = True Then
            cmdTxt = "with FirstTestedData as (
    SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage, 
		                    SUM(c.TotalTestedQty) AS StageOutQty, SUM(c.TotalFirstPassQty) AS FirstPassQty,
		                    SUM(c.TotalTestedQty) - SUM(c.TotalFirstPassQty) AS Defectives, 
                            1e0 * SUM(c.TotalFirstPassQty) / SUM(c.TotalTestedQty) AS FirstPassYield,
                            SUM(c.TotalFinalPassQty) AS FinalPassQty,Isnull(sum(RetestedPassQty),0) as Retestpassqty,
                            1e0 * SUM(c.TotalFinalPassQty) / SUM(c.TotalTestedQty) AS FinalYield,sum(RetestedFailedQty) as RetestedFailedQty
                    FROM WorkOrder

                    INNER JOIN
	                    (
	                    SELECT WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage,
			                    WorkOrderOperations.StageGroup, SUM(a.TestedQty) AS TotalTestedQty, 
			                    COALESCE(SUM(b.FirstPassQty), 0) AS TotalFirstPassQty, COALESCE(SUM(b1.FinalPassQty), 0) AS TotalFinalPassQty,
								Sum(RetestedPassQty) as RetestedPassQty,sum(RetestedFailedQty) as RetestedFailedQty

	                    FROM WorkOrderOperations

	                    INNER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE   OriginalOutDateTime BETWEEN @FromDate AND @ToDate and   
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS a
		                    ON WorkOrderOperations.WorkOrderOperationID = a.WorkOrderOperationID

	                    LEFT OUTER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS FirstPassQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE   (RejectCount = 0) AND (OriginalOutDateTime BETWEEN @FromDate AND @ToDate) and   
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS b
		                    ON WorkOrderOperations.WorkOrderOperationID = b.WorkOrderOperationID

						LEFT OUTER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedPassQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE  PassFail = 'P' and (RejectCount >0) AND OriginalOutDateTime BETWEEN @FromDate AND @ToDate  
							and OutDateTime <> OriginalOutDateTime
							and   
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS F
		                    ON WorkOrderOperations.WorkOrderOperationID = F.WorkOrderOperationID
													LEFT OUTER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedFailedQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE  PassFail = 'F' and (RejectCount >0) AND OriginalOutDateTime BETWEEN @FromDate AND @ToDate  
							and OutDateTime <> OriginalOutDateTime
							and   
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS G
		                    ON WorkOrderOperations.WorkOrderOperationID = G.WorkOrderOperationID
	                    LEFT OUTER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS FinalPassQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE   (PassFail = 'P') AND (OriginalOutDateTime BETWEEN @FromDate AND @ToDate) and  
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS b1
		                    ON WorkOrderOperations.WorkOrderOperationID = b1.WorkOrderOperationID

	                    GROUP BY WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage, 
			                    WorkOrderOperations.StageGroup
	                    ) AS c

                    ON WorkOrder.WorkOrderID = c.WorkOrderID 
                    GROUP BY WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage
                        		HAVING  (WorkOrder.Project LIKE '%' + @Project + '%') AND 
				(WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
				(WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
				(c.Stage LIKE '%' + @Stage + '%'))

,RetestedData as(

SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage, 
		                    SUM(c.TotalTestedQty) AS StageOutQty, SUM(c.RetestedPassQty) AS RetestedPassQty,
		                    SUM(c.TotalTestedQty) - SUM(c.RetestedPassQty) AS RetestedDefectives
                    FROM WorkOrder

                    INNER JOIN
	                    (
	                    SELECT WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage,
			                    WorkOrderOperations.StageGroup, SUM(a.TestedQty) AS TotalTestedQty, 
			                    COALESCE(SUM(b.RetestedPassQty), 0) AS RetestedPassQty, COALESCE(SUM(b1.RetestedFailedQty), 0) AS RetestedFailedQty

	                    FROM WorkOrderOperations

	                    INNER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE   OutDateTime BETWEEN @FromDate AND @ToDate and   OriginalOutDateTime <@FromDate and OutDateTime <> OriginalOutDateTime 
							and 
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS a
		                    ON WorkOrderOperations.WorkOrderOperationID = a.WorkOrderOperationID

	                    LEFT OUTER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedPassQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE  PassFail = 'P' and (RejectCount >0) AND OutDateTime BETWEEN @FromDate AND @ToDate and   OriginalOutDateTime <@FromDate 
							and OutDateTime <> OriginalOutDateTime
							and   
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS b
		                    ON WorkOrderOperations.WorkOrderOperationID = b.WorkOrderOperationID
		
	                    LEFT OUTER JOIN
		                    (
		                    SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedFailedQty
		                    FROM    WorkOrderOpSerialNbs
		                    left join WorkOrderOpSerialNbParameters_Autosigma on 
		                    WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                    WHERE   (PassFail = 'F')  AND OutDateTime BETWEEN @FromDate AND @ToDate and OutDateTime <> OriginalOutDateTime
							and   OriginalOutDateTime < @FromDate 
							and  
		                    WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                    GROUP BY WorkOrderOperationID
		                    ) AS b1
		                    ON WorkOrderOperations.WorkOrderOperationID = b1.WorkOrderOperationID

	                    GROUP BY WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage, 
			                    WorkOrderOperations.StageGroup
	                    ) AS c

                    ON WorkOrder.WorkOrderID = c.WorkOrderID 
                    GROUP BY WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage
                        		HAVING  (WorkOrder.Project LIKE '%' + @Project + '%') AND 
				(WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
				(WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
				(c.Stage LIKE '%' + @Stage + '%')
                    ) 


                    select A.Project,A.ProductCode,A.ProductDescription,A.WorkOrderNumber,A.Stage,
                    Sum(TotalStageoutQty) as TotalStageoutQty,
                    Sum(TotalFirstLoadedQty) TotalFirstLoadedQty,
                    sum(TotalRetestQty) TotalRetestQty,
                    sum(isnull(FirstPassQty,0)) as FirstPassQty,
                    sum(FirstFailQty) FirstFailQty,
                    sum(TotalRetestPassQty) TotalRetestPassQty,
                    sum(RetestedFailedQty) RetestedFailedQty,
                    1.0 * Sum(FirstPassQty) / sum(TotalFirstLoadedQty) AS FirstPassYield,
                    Sum(FinalPassQty) as FinalPassQty,
                    1.0 * Sum(FinalPassQty) / sum(TotalStageoutQty) AS FinalYield

                    from (Select
                    A.Project,A.ProductCode,A.ProductDescription,A.WorkOrderNumber,A.Stage,
                    Isnull(A.StageOutQty,0)+isnull(B.StageOutQty,0) as TotalStageoutQty,
                    Isnull(A.StageOutQty,0) as TotalFirstLoadedQty,
                    isnull(B.StageOutQty,0) as TotalRetestQty,
                    A.FirstPassQty,
                    A.Defectives as FirstFailQty,
                    isnull(A.Retestpassqty,0)+isnull(RetestedPassQty,0) as TotalRetestPassQty,
                    isnull(A.RetestedFailedQty,0)+isnull(RetestedDefectives,0) as RetestedFailedQty,
                    A.FirstPassYield,
                    ISNULL(A.FinalPassQty,0) as FinalPassQty
                    from FirstTestedData A
                    left join RetestedData  B on A.ProductCode = B.ProductCode and A.Stage = B.Stage and A.WorkOrderNumber = B.WorkOrderNumber )as A
                    Group by A.Project,A.ProductCode,A.ProductDescription,A.WorkOrderNumber,A.Stage"

        Else
            cmdTxt = "with FirstTestedData as (
            SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage, 
		                                SUM(c.TotalTestedQty) AS StageOutQty, SUM(c.TotalFirstPassQty) AS FirstPassQty,
		                                SUM(c.TotalTestedQty) - SUM(c.TotalFirstPassQty) AS Defectives, 
                                        1e0 * SUM(c.TotalFirstPassQty) / SUM(c.TotalTestedQty) AS FirstPassYield,
                                        SUM(c.TotalFinalPassQty) AS FinalPassQty,Isnull(sum(RetestedPassQty),0) as Retestpassqty,
                                        1e0 * SUM(c.TotalFinalPassQty) / SUM(c.TotalTestedQty) AS FinalYield,sum(RetestedFailedQty) as RetestedFailedQty
                                FROM WorkOrder

                                INNER JOIN
	                                (
	                                SELECT WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage,
			                                WorkOrderOperations.StageGroup, SUM(a.TestedQty) AS TotalTestedQty, 
			                                COALESCE(SUM(b.FirstPassQty), 0) AS TotalFirstPassQty, COALESCE(SUM(b1.FinalPassQty), 0) AS TotalFinalPassQty,
								            Sum(RetestedPassQty) as RetestedPassQty,sum(RetestedFailedQty) as RetestedFailedQty

	                                FROM WorkOrderOperations

	                                INNER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE   OriginalOutDateTime BETWEEN @FromDate AND @ToDate and   
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS a
		                                ON WorkOrderOperations.WorkOrderOperationID = a.WorkOrderOperationID

	                                LEFT OUTER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS FirstPassQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE   (RejectCount = 0) AND (OriginalOutDateTime BETWEEN @FromDate AND @ToDate) and   
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS b
		                                ON WorkOrderOperations.WorkOrderOperationID = b.WorkOrderOperationID

						            LEFT OUTER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedPassQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE  PassFail = 'P' and (RejectCount >0) AND OriginalOutDateTime BETWEEN @FromDate AND @ToDate  
							            and OutDateTime <> OriginalOutDateTime
							            and   
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS F
		                                ON WorkOrderOperations.WorkOrderOperationID = F.WorkOrderOperationID
													            LEFT OUTER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedFailedQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE  PassFail = 'F' and (RejectCount >0) AND OriginalOutDateTime BETWEEN @FromDate AND @ToDate  
							            and OutDateTime <> OriginalOutDateTime
							            and   
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS G
		                                ON WorkOrderOperations.WorkOrderOperationID = G.WorkOrderOperationID
	                                LEFT OUTER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS FinalPassQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE   (PassFail = 'P') AND (OriginalOutDateTime BETWEEN @FromDate AND @ToDate) and  
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS b1
		                                ON WorkOrderOperations.WorkOrderOperationID = b1.WorkOrderOperationID

	                                GROUP BY WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage, 
			                                WorkOrderOperations.StageGroup
	                                ) AS c

                                ON WorkOrder.WorkOrderID = c.WorkOrderID 
                                GROUP BY WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage
                        		            HAVING  (WorkOrder.Project LIKE '%' + @Project + '%') AND 
				            (WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
				            (WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
				            (c.Stage LIKE '%' + @Stage + '%'))
	 

 
            ,RetestedData as(

            SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage, 
		                                SUM(c.TotalTestedQty) AS StageOutQty, SUM(c.RetestedPassQty) AS RetestedPassQty,
		                                SUM(c.TotalTestedQty) - SUM(c.RetestedPassQty) AS RetestedDefectives
                                FROM WorkOrder

                                INNER JOIN
	                                (
	                                SELECT WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage,
			                                WorkOrderOperations.StageGroup, SUM(a.TestedQty) AS TotalTestedQty, 
			                                COALESCE(SUM(b.RetestedPassQty), 0) AS RetestedPassQty, COALESCE(SUM(b1.RetestedFailedQty), 0) AS RetestedFailedQty

	                                FROM WorkOrderOperations

	                                INNER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS TestedQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE   OutDateTime BETWEEN @FromDate AND @ToDate and   OriginalOutDateTime <@FromDate and OutDateTime <> OriginalOutDateTime 
							            and 
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS a
		                                ON WorkOrderOperations.WorkOrderOperationID = a.WorkOrderOperationID

	                                LEFT OUTER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedPassQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE  PassFail = 'P' and (RejectCount >0) AND OutDateTime BETWEEN @FromDate AND @ToDate and   OriginalOutDateTime <@FromDate 
							            and OutDateTime <> OriginalOutDateTime
							            and   
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS b
		                                ON WorkOrderOperations.WorkOrderOperationID = b.WorkOrderOperationID
		
	                                LEFT OUTER JOIN
		                                (
		                                SELECT  WorkOrderOperationID, COUNT(SerialNumber) AS RetestedFailedQty
		                                FROM    WorkOrderOpSerialNbs
		                                left join WorkOrderOpSerialNbParameters_Autosigma on 
		                                WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WorkOrderOpSerialNbID 
		                                WHERE   (PassFail = 'F')  AND OutDateTime BETWEEN @FromDate AND @ToDate and OutDateTime <> OriginalOutDateTime
							            and   OriginalOutDateTime < @FromDate 
							            and  
		                                WorkOrderOpSerialNbParameters_Autosigma.ParameterValue like '%' + @DefectCode  + '%'
		                                GROUP BY WorkOrderOperationID
		                                ) AS b1
		                                ON WorkOrderOperations.WorkOrderOperationID = b1.WorkOrderOperationID

	                                GROUP BY WorkOrderOperations.WorkOrderID, WorkOrderOperations.Stage, 
			                                WorkOrderOperations.StageGroup
	                                ) AS c

                                ON WorkOrder.WorkOrderID = c.WorkOrderID 
                                GROUP BY WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, c.Stage
                        		            HAVING  (WorkOrder.Project LIKE '%' + @Project + '%') AND 
				            (WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
				            (WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
				            (c.Stage LIKE '%' + @Stage + '%')
            ) 
            select  
            Sum(TotalStageoutQty) as TotalStageoutQty,
            Sum(TotalFirstLoadedQty) TotalFirstLoadedQty,
            sum(TotalRetestQty) TotalRetestQty,
            sum(isnull(FirstPassQty,0)) as FirstPassQty,
            sum(FirstFailQty) FirstFailQty,
            sum(TotalRetestPassQty) TotalRetestPassQty,
            sum(RetestedFailedQty) RetestedFailedQty,
            1.0 * Sum(FirstPassQty) / sum(TotalFirstLoadedQty) AS FirstPassYield,
            Sum(FinalPassQty) as FinalPassQty,
            1.0 * Sum(FinalPassQty) / sum(TotalStageoutQty) AS FinalYield

            from (Select
            A.Project,A.ProductCode,A.ProductDescription,A.WorkOrderNumber,A.Stage,
            Isnull(A.StageOutQty,0)+isnull(B.StageOutQty,0) as TotalStageoutQty,
            Isnull(A.StageOutQty,0) as TotalFirstLoadedQty,
            isnull(B.StageOutQty,0) as TotalRetestQty,
            A.FirstPassQty,
            A.Defectives as FirstFailQty,
            isnull(A.Retestpassqty,0)+isnull(RetestedPassQty,0) as TotalRetestPassQty,
            isnull(A.RetestedFailedQty,0)+isnull(RetestedDefectives,0) as RetestedFailedQty,
            A.FirstPassYield,
            ISNULL(A.FinalPassQty,0) as FinalPassQty
            from FirstTestedData A
            left join RetestedData  B on A.ProductCode = B.ProductCode and A.Stage = B.Stage and A.WorkOrderNumber = B.WorkOrderNumber  )as A"

        End If

        sqlCmd.CommandType = CommandType.Text
        sqlCmd.Connection = SigmaEmsConn
        sqlCmd.CommandText = cmdTxt
        sqlCmd.Parameters.Clear()


        If SigmaEmsConn.State <> ConnectionState.Open Then
            SigmaEmsConn.Open()
        End If

        'sqlCmd.Parameters.AddWithValue("@Project", cmbProjects.SelectedValue)
        'sqlCmd.Parameters.AddWithValue("@ProductCode", cmbProducts.SelectedValue)
        'sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", cmbWorkOrder.SelectedValue)
        'sqlCmd.Parameters.AddWithValue("@Stage", cmbStage.SelectedValue)
        'sqlCmd.Parameters.AddWithValue("@ParameterValue", If(ParameterValue.SelectedItem IsNot Nothing, DirectCast(ParameterValue.SelectedItem, DataRowView)("ParameterValue"), ""))
        ';sqlCmd.Parameters.AddWithValue("@ParameterValue", ParameterValue.SelectedValue)
        'sqlCmd.Parameters.AddWithValue("@ParameterValue", "%" + ParameterValue.SelectedItem.ToString() + "%")
        'sqlCmd.Parameters.AddWithValue("@Project", If(cmbProjects.SelectedItem IsNot Nothing, DirectCast(cmbProjects.SelectedItem, DataRowView)("Project"), ""))
        'sqlCmd.Parameters.AddWithValue("@ProductCode", If(cmbProducts.SelectedItem IsNot Nothing, DirectCast(cmbProducts.SelectedItem, DataRowView)("ProductCode"), ""))
        'sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", If(cmbWorkOrder.SelectedItem IsNot Nothing, DirectCast(cmbWorkOrder.SelectedItem, DataRowView)("WorkOrderNumber"), ""))
        'sqlCmd.Parameters.AddWithValue("@Stage", If(cmbStage.SelectedItem IsNot Nothing, DirectCast(cmbStage.SelectedItem, DataRowView)("Stage"), ""))

        sqlCmd.Parameters.AddWithValue("@DefectCode", Defectcode.Text.Trim())
        sqlCmd.Parameters.AddWithValue("@Project", cmbProjects.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@ProductCode", cmbProducts.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", cmbWorkOrder.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@Stage", cmbStage.SelectedValue)

        'sqlCmd.Parameters.AddWithValue("@ParameterValue", If(ParameterValue.SelectedValue IsNot Nothing, ParameterValue.SelectedValue.ToString(), DBNull.Value))
        'sqlCmd.Parameters.AddWithValue("@ParameterValue", If(ParameterValue.SelectedIndex <> -1, "%" & ParameterValue.SelectedValue.ToString() & "%", DBNull.Value))
        'If ParameterValue.SelectedIndex <> -1 Then
        '    'sqlCmd.Parameters.AddWithValue("@ParameterValue", "%" + ParameterValue.SelectedValue.ToString() + "%")
        '    sqlCmd.Parameters.AddWithValue("@ParameterValue", "%" + ParameterValue.SelectedValue.ToString() + "%")
        'Else
        '    sqlCmd.Parameters.AddWithValue("@ParameterValue", DBNull.Value)
        'End If
        If txtFromDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate("2016-01-01"), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        End If
        If txtToDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(CDate(txtToDate.Text), "yyyy-MM-dd") & " " & txtTimeTo.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(Now, "yyyy-MM-dd") & " " & txtTimeTo.Text))
        End If

        Dim da As New SqlDataAdapter(sqlCmd)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvYield.DataSource = dt
        SigmaEmsConn.Close()

        For Each col As DataGridViewColumn In dgvYield.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        Next

        dgvYield.Columns("FirstPassYield").DefaultCellStyle.Format = "P"
        dgvYield.Columns("FinalYield").DefaultCellStyle.Format = "P"


    End Sub

    Private Sub btnQuery_Click(sender As Object, e As EventArgs) Handles btnQuery.Click
        dgvQuery.DataSource = Nothing
        dgvQuery.Columns.Clear()

        dgvYield.DataSource = Nothing
        dgvYield.Columns.Clear()

        Chart1.Titles.Clear()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Application.DoEvents()
        runQuery()
        updateYieldData()
    End Sub

    Private Sub DateTimePickerFromDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFromDate.ValueChanged
        txtFromDate.Text = Format(DateTimePickerFromDate.Value, "dd-MMM-yyyy")

    End Sub

    Private Sub DateTimePickerToDate_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerToDate.ValueChanged
        txtToDate.Text = Format(DateTimePickerToDate.Value, "dd-MMM-yyyy")

    End Sub

    Private Sub cmbShift_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbShift.SelectedIndexChanged
        Select Case cmbShift.Text
            Case "(All)"
                txtTimeFrom.Text = "12:00 AM"
                txtTimeTo.Text = "11:59 PM"
            Case "First"
                txtTimeFrom.Text = "06:00 AM"
                txtTimeTo.Text = "02:00 PM"
            Case "Second"
                txtTimeFrom.Text = "02:00 PM"
                txtTimeTo.Text = "10:00 PM"
            Case "Night"
                txtTimeFrom.Text = "10:00 PM"
                txtTimeTo.Text = "06:00 AM"
        End Select
    End Sub


    Private Sub runQuery()
        'Dim sqlConn As New SqlConnection("Data Source=centumts2012;Initial Catalog=SigmaEms;Integrated Security=True")
        Dim cmdTxt As String = ""

        Dim checkedRb As RadioButton = GroupBox1.Controls.OfType(Of RadioButton).FirstOrDefault(Function(r) r.Checked = True)
        Dim checkedOption As Integer = CInt(Replace(checkedRb.Name, "rb", ""))
        Select Case checkedOption
            Case 1
                If chkShowDetails.Checked = True Then
                    cmdTxt = "SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                WorkOrderOpSerialNbRejections.ComponentLocation, SUM(WorkOrderOpSerialNbRejections.Quantity) AS RejectionQty
                FROM    WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
		                 
                WHERE   (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN @FromDate AND @ToDate)  and  (WorkOrderOpSerialNbRejections.DefectCode like  '%' + @DefectCode + '%')
                GROUP BY  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, WorkOrderOpSerialNbRejections.ComponentLocation
                    HAVING(WorkOrder.Project Like '%' + @Project+ '%') AND 
                    (WorkOrder.ProductCode Like '%' +@ProductCode+ '%') AND
	                (WorkOrder.WorkOrderNumber Like '%' + @WorkOrderNumber + '%') AND
                   (WorkOrderOperations.Stage Like '%' + @Stage + '%') 
                   
                ORDER BY RejectionQty DESC"
                Else
                    cmdTxt = "SELECT a.ComponentLocation, SUM(a.RejectionQty) AS RejectionQty
                            FROM
	                            (
	                            SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                            WorkOrderOpSerialNbRejections.ComponentLocation, SUM(WorkOrderOpSerialNbRejections.Quantity) AS RejectionQty
	                            FROM    WorkOrder INNER JOIN
			                             WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
			                             WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
			                             WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
		                            
	                            WHERE   (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN  @FromDate AND @ToDate)  and  (WorkOrderOpSerialNbRejections.DefectCode like  '%' + @DefectCode + '%')
	                            GROUP BY WorkOrderOpSerialNbRejections.ComponentLocation, WorkOrder.Project, WorkOrder.ProductCode, 
				                            WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage
	                            HAVING (WorkOrder.Project LIKE '%' +@Project + '%') AND 
			                                                        (WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
			                                                        (WorkOrder.WorkOrderNumber LIKE '%' +@WorkOrderNumber  + '%') AND
			                                                        (WorkOrderOperations.Stage LIKE '%' + @Stage + '%') 
	                            ) AS a	
                            GROUP BY a.ComponentLocation
                            ORDER BY RejectionQty DESC"
                End If
            Case 2
                If chkShowDetails.Checked = True Then
                    cmdTxt = "SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.DefectDetails,SUM(WorkOrderOpSerialNbRejections.Quantity) AS RejectionQty
                FROM    WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
		         
                WHERE   (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN @FromDate AND @ToDate)   and  (WorkOrderOpSerialNbRejections.DefectCode like  '%' + @DefectCode + '%')
                GROUP BY WorkOrderOpSerialNbRejections.DefectCode,WorkOrderOpSerialNbRejections.DefectDetails,WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, WorkOrderOpSerialNbRejections.DefectCode
                HAVING (WorkOrder.Project LIKE '%' +@Project  + '%') AND 
		                (WorkOrder.ProductCode LIKE '%' +@ProductCode + '%') AND
		                (WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
		                (WorkOrderOperations.Stage LIKE '%' + @Stage + '%') 
                ORDER BY RejectionQty DESC"
                Else
                    cmdTxt = "SELECT a.DefectCode, SUM(a.RejectionQty) AS RejectionQty
                    FROM
	                    (
	                    SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                    WorkOrderOpSerialNbRejections.DefectCode,WorkOrderOpSerialNbRejections.DefectDetails, SUM(WorkOrderOpSerialNbRejections.Quantity) AS RejectionQty
	                    FROM    WorkOrder INNER JOIN
			                     WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
			                     WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
			                     WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
		                 
 
	                    WHERE   (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN @FromDate AND @ToDate)    and (WorkOrderOpSerialNbRejections.DefectCode like '%' + @DefectCode + '%')
	                    GROUP BY  WorkOrderOpSerialNbRejections.DefectCode, WorkOrder.Project, WorkOrder.ProductCode, 
				                    WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage,WorkOrderOpSerialNbRejections.DefectDetails
	                    HAVING (WorkOrder.Project LIKE '%' + @Project + '%') AND 
			                    (WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
			                    (WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
			                    (WorkOrderOperations.Stage LIKE '%' + @Stage+ '%') 
                             
	                    ) AS a
	
                    GROUP BY a.DefectCode
                    ORDER BY RejectionQty DESC"
                End If
            Case 3
                If chkShowDetails.Checked = True Then
                    cmdTxt = "SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                            WorkOrderOpSerialNbRejections.DefectCode,WorkOrderOpSerialNbRejections.DefectDetails, WorkOrderOpSerialNbRejections.ComponentLocation, SUM(WorkOrderOpSerialNbRejections.Quantity) AS RejectionQty
                            FROM    WorkOrder INNER JOIN
                                     WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                                     WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                                     WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
		                           --  LEFT JOIN WorkOrderOpSerialNbParameters_Autosigma ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters_Autosigma.WoOpSlNbParameterID   

                            WHERE   (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN @FromDate AND @ToDate)   and (WorkOrderOpSerialNbRejections.DefectCode like '%' + @DefectCode + '%')
                            GROUP BY  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                            WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.ComponentLocation,WorkOrderOpSerialNbRejections.DefectDetails
                            HAVING 	(WorkOrder.Project LIKE '%' + @Project + '%') AND 
		                            (WorkOrder.ProductCode LIKE '%' + @ProductCode + '%') AND
		                            (WorkOrder.WorkOrderNumber LIKE '%' +  @WorkOrderNumber+ '%') AND
		                            (WorkOrderOperations.Stage LIKE '%' +@Stage + '%') 
                                   
                            ORDER BY RejectionQty DESC"
                Else
                    cmdTxt = "SELECT a.DefectCode,WorkOrderOpSerialNbRejections.DefectDetails, a.ComponentLocation, SUM(a.RejectionQty) AS RejectionQty
                        FROM
	                        (
	                        SELECT  WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage, 
		                        WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.ComponentLocation,  WorkOrderOpSerialNbRejections.DefectDetails,
		                        SUM(WorkOrderOpSerialNbRejections.Quantity) AS RejectionQty
	                        FROM    WorkOrder INNER JOIN
			                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
			                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
			                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
		                         
	                        WHERE   (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN @FromDate AND @ToDate)    and (WorkOrderOpSerialNbRejections.DefectCode like  '%' + @DefectCode + '%')
	                        GROUP BY  WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.ComponentLocation, 
			                        WorkOrder.Project, WorkOrder.ProductCode, WorkOrder.WorkOrderNumber, WorkOrderOperations.Stage
	                        HAVING (WorkOrder.Project LIKE '%' +  @Project + '%') AND 
			                        (WorkOrder.ProductCode LIKE '%' + @ProductCode+ '%') AND
			                        (WorkOrder.WorkOrderNumber LIKE '%' +@WorkOrderNumber+ '%') AND
			                        (WorkOrderOperations.Stage LIKE '%' + @Stage + '%')
                                    
	                        ) AS a
	
                        GROUP BY a.DefectCode, a.ComponentLocation,WorkOrderOpSerialNbRejections.DefectDetails
                        ORDER BY RejectionQty DESC"

                End If
        End Select
        If chkViewSerialNbDetails.Checked = True Then
            cmdTxt = "
                        SELECT  WorkOrder.WorkOrderNumber, WorkOrder.WorkOrderDate, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.Project, WorkOrderOperations.OperationName, 
						WorkOrderOperations.Stage, 
                         WorkOrderOpSerialNbs.SerialNumber,
							case when PassFail = 'P'  and RejectCount >=1 then 'RetestPass'
							  when PassFail = 'F'  and RejectCount >1 then 'RetestFail'
							  when PassFail = 'F'   and RejectCount = 1 then 'RetestNotDone' End as FailureBoardsstatus,PassFail,RejectCount, a.ParameterValue AS SMTLine, WorkOrderOpSerialNbRejections.Technology, 
                         WorkOrderOpSerialNbRejections.RejectedBy, WorkOrderOpSerialNbRejections.RejectedDate, WorkOrderOpSerialNbRejections.DebugAction, WorkOrderOpSerialNbRejections.DebugDescription, 
                         WorkOrderOpSerialNbRejections.DebugBy, WorkOrderOpSerialNbRejections.DebugDate, WorkOrderOpSerialNbRejections.RepairAction, WorkOrderOpSerialNbRejections.RepairDescription, 
                         WorkOrderOpSerialNbRejections.ComponentLocation, WorkOrderOpSerialNbRejections.ComponentPartNumber, WorkOrderOpSerialNbRejections.ComponentDescription, 
                         WorkOrderOpSerialNbRejections.ComponentManufacturer, WorkOrderOpSerialNbRejections.IgaReceiptNumber, WorkOrderOpSerialNbRejections.SupplierLotNumber, 
                         WorkOrderOpSerialNbRejections.ManufacturerPartNumber, WorkOrderOpSerialNbRejections.ManufacturerDateCode, WorkOrderOpSerialNbRejections.ReworkDescription, 
                         WorkOrderOpSerialNbRejections.ReworkDoneBy, WorkOrderOpSerialNbRejections.ReworkDoneDate, WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.Quantity
			
							
                FROM    WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
                        LEFT OUTER JOIN
		                (
		                SELECT  WorkOrderOpSerialNbs.SerialNumber, MAX(WorkOrderOpSerialNbParameters.ParameterValue) AS ParameterValue
		                FROM    WorkOrderOpSerialNbs INNER JOIN
				                WorkOrderOpSerialNbParameters ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters.WorkOrderOpSerialNbID
		                WHERE   (WorkOrderOpSerialNbParameters.ParameterName = 'SMT Line')
		                GROUP BY WorkOrderOpSerialNbs.SerialNumber
		                ) AS a
		                ON WorkOrderOpSerialNbs.SerialNumber = a.SerialNumber
		              
                WHERE   (WorkOrder.Project LIKE '%' + @Project + '%') AND 
		                (WorkOrder.ProductCode LIKE '%' + @ProductCode+ '%') AND
		                (WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
		                (WorkOrderOperations.Stage LIKE '%' + @Stage + '%') ANd
		                (WorkOrderOpSerialNbs.OriginalOutDateTime BETWEEN @FromDate AND @ToDate) and 
		                (WorkOrderOpSerialNbRejections.DefectCode like  '%' + @DefectCode + '%')
        union all

        SELECT  WorkOrder.WorkOrderNumber, WorkOrder.WorkOrderDate, WorkOrder.ProductCode, WorkOrder.ProductDescription, WorkOrder.Project, WorkOrderOperations.OperationName, 
						        WorkOrderOperations.Stage, 
                                 WorkOrderOpSerialNbs.SerialNumber,
							        case when PassFail = 'P'  and RejectCount >=1 then 'RetestPass'
							          when PassFail = 'F'  and RejectCount >1 then 'RetestFail'
							          when PassFail = 'F'   and RejectCount = 1 then 'RetestNotDone' End as FailureBoardsstatus,PassFail,RejectCount, a.ParameterValue AS SMTLine, WorkOrderOpSerialNbRejections.Technology, 
                                 WorkOrderOpSerialNbRejections.RejectedBy, WorkOrderOpSerialNbRejections.RejectedDate, WorkOrderOpSerialNbRejections.DebugAction, WorkOrderOpSerialNbRejections.DebugDescription, 
                                 WorkOrderOpSerialNbRejections.DebugBy, WorkOrderOpSerialNbRejections.DebugDate, WorkOrderOpSerialNbRejections.RepairAction, WorkOrderOpSerialNbRejections.RepairDescription, 
                                 WorkOrderOpSerialNbRejections.ComponentLocation, WorkOrderOpSerialNbRejections.ComponentPartNumber, WorkOrderOpSerialNbRejections.ComponentDescription, 
                                 WorkOrderOpSerialNbRejections.ComponentManufacturer, WorkOrderOpSerialNbRejections.IgaReceiptNumber, WorkOrderOpSerialNbRejections.SupplierLotNumber, 
                                 WorkOrderOpSerialNbRejections.ManufacturerPartNumber, WorkOrderOpSerialNbRejections.ManufacturerDateCode, WorkOrderOpSerialNbRejections.ReworkDescription, 
                                 WorkOrderOpSerialNbRejections.ReworkDoneBy, WorkOrderOpSerialNbRejections.ReworkDoneDate, WorkOrderOpSerialNbRejections.DefectCode, WorkOrderOpSerialNbRejections.Quantity
			
                FROM    WorkOrder INNER JOIN
                         WorkOrderOperations ON WorkOrder.WorkOrderID = WorkOrderOperations.WorkOrderID INNER JOIN
                         WorkOrderOpSerialNbs ON WorkOrderOperations.WorkOrderOperationID = WorkOrderOpSerialNbs.WorkOrderOperationID INNER JOIN
                         WorkOrderOpSerialNbRejections ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbRejections.WorkOrderOpSerialNbID
                        LEFT OUTER JOIN
		                (
		                SELECT  WorkOrderOpSerialNbs.SerialNumber, MAX(WorkOrderOpSerialNbParameters.ParameterValue) AS ParameterValue
		                FROM    WorkOrderOpSerialNbs INNER JOIN
				                WorkOrderOpSerialNbParameters ON WorkOrderOpSerialNbs.WorkOrderOpSerialNbID = WorkOrderOpSerialNbParameters.WorkOrderOpSerialNbID
		                WHERE   (WorkOrderOpSerialNbParameters.ParameterName = 'SMT Line')
		                GROUP BY WorkOrderOpSerialNbs.SerialNumber
		                ) AS a
		                ON WorkOrderOpSerialNbs.SerialNumber = a.SerialNumber
		              
                WHERE   (WorkOrder.Project LIKE '%' + @Project + '%') AND 
		                (WorkOrder.ProductCode LIKE '%' + @ProductCode+ '%') AND
		                (WorkOrder.WorkOrderNumber LIKE '%' + @WorkOrderNumber + '%') AND
		                (WorkOrderOperations.Stage LIKE '%' + @Stage + '%') ANd
		                (WorkOrderOpSerialNbs.OutDateTime BETWEEN @FromDate AND @ToDate) and WorkOrderOpSerialNbs.OriginalOutDateTime <@FromDate  and
		                (WorkOrderOpSerialNbRejections.DefectCode like  '%' + @DefectCode + '%')"

        End If

        sqlCmd.CommandType = CommandType.Text
        sqlCmd.Connection = SigmaEmsConn
        sqlCmd.CommandText = cmdTxt
        sqlCmd.CommandTimeout = 300
        sqlCmd.Parameters.Clear()

        If SigmaEmsConn.State <> ConnectionState.Open Then
            SigmaEmsConn.Open()

        End If
        'sqlCmd.Parameters.AddWithValue("@ParameterValue", "%" + ParameterValue.SelectedItem.ToString() + "%")
        'sqlCmd.Parameters.AddWithValue("@Project", If(cmbProjects.SelectedItem IsNot Nothing, DirectCast(cmbProjects.SelectedItem, DataRowView)("Project"), ""))
        'sqlCmd.Parameters.AddWithValue("@ProductCode", If(cmbProducts.SelectedItem IsNot Nothing, DirectCast(cmbProducts.SelectedItem, DataRowView)("ProductCode"), ""))
        'sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", If(cmbWorkOrder.SelectedItem IsNot Nothing, DirectCast(cmbWorkOrder.SelectedItem, DataRowView)("WorkOrderNumber"), ""))
        'sqlCmd.Parameters.AddWithValue("@Stage", If(cmbStage.SelectedItem IsNot Nothing, DirectCast(cmbStage.SelectedItem, DataRowView)("Stage"), ""))

        sqlCmd.Parameters.AddWithValue("@DefectCode", Defectcode.Text.Trim())
        sqlCmd.Parameters.AddWithValue("@Project", cmbProjects.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@ProductCode", cmbProducts.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@WorkOrderNumber", cmbWorkOrder.SelectedValue)
        sqlCmd.Parameters.AddWithValue("@Stage", cmbStage.SelectedValue)
        If txtFromDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate(txtFromDate.Text), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@FromDate", CDate(Format(CDate("2016-01-01"), "yyyy-MM-dd") & " " & txtTimeFrom.Text))
        End If
        If txtToDate.MaskCompleted = True Then
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(CDate(txtToDate.Text), "yyyy-MM-dd") & " " & txtTimeTo.Text))
        Else
            sqlCmd.Parameters.AddWithValue("@ToDate", CDate(Format(Now, "yyyy-MM-dd") & " " & txtTimeTo.Text))
        End If

        Dim da As New SqlDataAdapter(sqlCmd)
        Dim dt As New DataTable
        da.Fill(dt)
        dgvQuery.DataSource = dt
        SigmaEmsConn.Close()

        For Each col As DataGridViewColumn In dgvQuery.Columns
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells
        Next

        Dim xList As New List(Of String)
        Dim yList As New List(Of Long)
        For Each row As DataGridViewRow In dgvQuery.Rows
            If IsDBNull(row.Cells(dgvQuery.ColumnCount - 2).Value) Then
                xList.Add("")
            Else
                xList.Add(row.Cells(dgvQuery.ColumnCount - 2).Value)
            End If
            yList.Add(row.Cells(dgvQuery.ColumnCount - 1).Value)
            If yList.Count = 6 Then Exit For 'show only top 6
        Next

        Chart1.Titles.Clear()
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()
        Dim chartAreaName As String = "c1"
        Chart1.ChartAreas.Add(chartAreaName)
        Dim seriesName As String = chartAreaName & "_s"
        Chart1.Series.Add(seriesName)

        With Chart1.Series(seriesName)
            .ChartArea = chartAreaName
            .ChartType = DataVisualization.Charting.SeriesChartType.Column
            .Color = Color.Blue
            .Points.DataBindXY(xList, yList)
        End With
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        exportYieldData()
        exportQueryData()
    End Sub

    Private Sub exportYieldData()
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\Yield.txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In dgvYield.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.DataPropertyName.ToString & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In dgvYield.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In dgvYield.Columns
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).Value.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next
        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub

    Private Sub exportQueryData()
        Dim fileName As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments & "\Defect Details.txt"
        If System.IO.File.Exists(fileName) Then
            System.IO.File.Delete(fileName)
        End If

        Dim fs As New System.IO.FileStream(fileName, IO.FileMode.Append, IO.FileAccess.Write, IO.FileShare.ReadWrite)
        If fs.Length = 0 Then
            Dim titleStr As String = ""
            For Each _col As DataGridViewColumn In dgvQuery.Columns
                If _col.Visible = True Then titleStr = titleStr & _col.DataPropertyName.ToString & vbTab
            Next
            Dim title As Byte() = New System.Text.UTF8Encoding(True).GetBytes(titleStr & Environment.NewLine)
            fs.Write(title, 0, title.Length)
        End If

        For Each _row As DataGridViewRow In dgvQuery.Rows
            Dim infoStr As String = ""
            For Each _col As DataGridViewColumn In dgvQuery.Columns
                If _col.Visible = True Then infoStr = infoStr & _row.Cells(_col.Index).Value.ToString.Replace(vbTab, "_").Replace(vbCrLf, "_") & vbTab
            Next
            Dim info As Byte() = New System.Text.UTF8Encoding(True).GetBytes(infoStr & Environment.NewLine)
            fs.Write(info, 0, info.Length)
        Next

        fs.Flush()
        fs.Close()
        System.Diagnostics.Process.Start("excel.exe", Chr(34) & fileName & Chr(34)) 'File name should be within quotes => Chr(34) = double-quote
    End Sub


End Class
