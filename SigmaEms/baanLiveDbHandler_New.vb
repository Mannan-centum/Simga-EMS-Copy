Imports System.Data
Imports System.Data.SqlClient

Public Class baanLiveDbHandler_New

    ''Dim baanLiveDbConn As New SqlConnection(SigmaEms.My.Settings.baandbConnectionString)
    Dim baanLiveDbConn As New SqlConnection(SigmaEms.My.Settings.LNdbConnectionString)


    Public Sub OpenConnection()
        baanLiveDbConn.Open()
    End Sub

    Public Sub CloseConnection()
        baanLiveDbConn.Close()
    End Sub

    Public Function getShelfLifeDays(ByVal partNb As String) As Double
        Dim sqlStr As String = "SELECT t_kpsl, t_npsl FROM dbo.twhwmd400101 WHERE (LTRIM(RTRIM(t_item)) = '" & partNb & "')"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text

        Dim shelfLifePeriod As Long = 0
        Dim shelfLifeDuration As Long = 0

        If baanLiveDbConn.State <> ConnectionState.Open Then baanLiveDbConn.Open()

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                shelfLifePeriod = myReader.GetValue(0)
                shelfLifeDuration = myReader.GetValue(1)
            Loop
        Else
            getShelfLifeDays = -999
        End If
        myReader.Close()

        If getShelfLifeDays = -999 Then Exit Function

        Select Case shelfLifePeriod
            Case 1 'days
                getShelfLifeDays = shelfLifeDuration
            Case 2 'months
                getShelfLifeDays = shelfLifeDuration * 30
            Case 3 'years
                getShelfLifeDays = shelfLifeDuration * 365
            Case 4 'not applicable
                getShelfLifeDays = -888
            Case Else
                getShelfLifeDays = -999
        End Select

    End Function

    Public Function getStorageLocationForPartNb(ByVal partNb As String) As String
        Dim sqlStr As String = "SELECT t_loca FROM dbo.twhwmd302101 WHERE (LTRIM(RTRIM(t_item)) = '" & partNb & "')"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        Dim s As String = TryCast(cmd.ExecuteScalar, String)
        If s Is Nothing Then s = ""
        getStorageLocationForPartNb = s
    End Function

    Public Function GetLotExpirey(ByVal partNb As String, ByVal Lot As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "SELECT    DATEADD(MI,330,t_ldat) AS LotDate,t_cert
                                FROM            twhltc100101
                               WHERE        (LTRIM(RTRIM(t_item)) = '" + partNb + "') AND (LTRIM(RTRIM(t_clot)) = '" + Lot + "')"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function getBom(ByVal FG_Part_Nb As String) As Dictionary(Of String, Double)
        'Dim sqlStr As String = "WITH bom AS (SELECT t_mitm, t_sitm, t_qana, 1 AS BOMLevel
        '                                      FROM  dbo.ttibom010120 AS bm
        '                                      WHERE (LTRIM(RTRIM(t_mitm)) = '" & FG_Part_Nb & "') AND 
        '                                   (t_exdt = '1970-01-01' OR t_exdt > CURRENT_TIMESTAMP) AND 
        '                                   (t_qana > 0)
        '                                      UNION ALL
        '                                      SELECT ba.t_mitm, bb.t_sitm, bb.t_qana, ba.BOMLevel + 1 AS BOMLevel
        '                                      FROM  bom AS ba INNER JOIN
        '                                            dbo.ttibom010120 AS bb ON ba.t_sitm = bb.t_mitm
        '                                      WHERE (bb.t_exdt = '1970-01-01' OR bb.t_exdt > CURRENT_TIMESTAMP) AND (bb.t_qana > 0)
        '                                      )
        '                        SELECT  LTRIM(RTRIM(t_sitm)) AS SubItem, SUM(t_qana) AS Qty
        '                        FROM   bom AS bom_1
        '                        GROUP BY t_sitm"

        'Some manufactured items are converted as purchased item in BOM if it is sub-sontracted. But the sub level components
        'are not removed from BOM in Baan. If a main item has sub items in BOM and if that main item is declared as 
        'purchased item, then those sub items should be removed from multi level BOM - 11/08/2017
        'Also condition added to exclude parts which will be effective in a future date (t_indt < CURRENT_TIMESTAMP)
        Dim sqlStr As String = "WITH bom AS (SELECT t_mitm, t_sitm, t_qana, 1 AS BOMLevel
											  FROM  dbo.ttibom010101 AS bm
											 	  WHERE (LTRIM(RTRIM(t_mitm)) = '" & FG_Part_Nb & "') AND 
													(t_indt < CURRENT_TIMESTAMP) AND
													(t_exdt = '2038-01-01' OR t_exdt > CURRENT_TIMESTAMP) AND 
													(t_qana > 0)
											  UNION ALL
											  SELECT bb.t_mitm, bb.t_sitm, bb.t_qana, ba.BOMLevel + 1 AS BOMLevel
											  FROM  bom AS ba INNER JOIN
													dbo.ttibom010101 AS bb ON ba.t_sitm = bb.t_mitm
											  WHERE (bb.t_exdt = '2038-01-01' OR bb.t_exdt > CURRENT_TIMESTAMP) AND (t_indt < CURRENT_TIMESTAMP) AND (bb.t_qana > 0)
											  )
								SELECT a.SubItem, SUM(a.BomQty) AS Qty
								FROM
									(
									SELECT  LTRIM(RTRIM(t_mitm)) AS MainItem, LTRIM(RTRIM(t_sitm)) AS SubItem, t_qana AS TempQty, 
											CASE
WHEN (lnproddb.dbo.ttcibd001101.t_kitm = 1 and lnproddb.dbo.ttcibd001101.t_subc = 1) THEN t_qana
WHEN lnproddb.dbo.ttcibd001101.t_kitm = 1 THEN 0
ELSE t_qana END AS BomQty
									FROM   bom AS bom_1 INNER JOIN dbo.ttcibd001101 ON
											bom_1.t_mitm = dbo.ttcibd001101.t_item
									) AS a
								WHERE a.BomQty > 0
								GROUP BY a.SubItem"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, Double)
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempDic.Add(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        getBom = tempDic
    End Function

    Public Function getTransferOrder() As Dictionary(Of String, Double)
        Dim sqlStr As String = "SELECT  LTRIM(RTRIM(t_item)) AS Item, SUM(t_qana) AS PlannedQuantity
								FROM    dbo.twhinp100101
								WHERE   (t_kotr = 2) AND (t_cwar = 'EWP') AND (t_koor = 36)
								GROUP BY LTRIM(RTRIM(t_item))"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, Double)
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempDic.Add(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        getTransferOrder = tempDic
    End Function

    Public Sub getStockAndAppendToLocalDb(ByVal excludeEwpAllocatedStock As Boolean)

        Dim transferOrderQty As New Dictionary(Of String, Double)
        transferOrderQty.Clear()
        transferOrderQty = getTransferOrder()

        Dim sqlStr As String = ""

        If excludeEwpAllocatedStock = True Then
            sqlStr = "SELECT a.t_item, a.t_dsca, a.t_kitm, SUM(a.t_qhnd + a.t_qint) AS TotalStock
						FROM
							(
							SELECT  LTRIM(RTRIM(dbo.ttcibd001101.t_item)) AS t_item, dbo.ttcibd001101.t_dsca, dbo.ttcibd001101.t_kitm, dbo.twhwmd215101.t_cwar, dbo.twhwmd215101.t_qhnd, dbo.twhwmd215101.t_qint
							FROM    dbo.ttcibd001101 INNER JOIN
									dbo.twhwmd215101 ON dbo.ttcibd001101.t_item = dbo.twhwmd215101.t_item
							WHERE dbo.twhwmd215101.t_cwar = 'ERM' OR dbo.twhwmd215101.t_cwar = 'EWP' OR dbo.twhwmd215101.t_cwar = 'ECM' OR dbo.twhwmd215101.t_cwar = 'ESB' OR dbo.twhwmd215101.t_cwar = 'EDC'

							UNION

							SELECT  LTRIM(RTRIM(dbo.ttcibd001101.t_item)) AS t_item, dbo.ttcibd001101.t_dsca, dbo.ttcibd001101.t_kitm, dbo.twhwmd215101.t_cwar, dbo.twhwmd215101.t_qall * -1 AS t_stoc, dbo.twhwmd215101.t_qint
							FROM    dbo.ttcibd001101 INNER JOIN
									dbo.twhwmd215101 ON dbo.ttcibd001101.t_item = dbo.twhwmd215101.t_item
							WHERE dbo.twhwmd215101.t_cwar = 'EWP'

							) AS a
						GROUP BY a.t_item, a.t_dsca, a.t_kitm"
        Else

            sqlStr = "SELECT a.t_item, a.t_dsca, a.t_kitm, SUM(a.t_qhnd + a.t_qint) AS TotalStock
						FROM
							(
							SELECT  LTRIM(RTRIM(dbo.ttcibd001101.t_item)) AS t_item, dbo.ttcibd001101.t_dsca, dbo.ttcibd001101.t_kitm, dbo.twhwmd215101.t_cwar, dbo.twhwmd215101.t_qhnd, dbo.twhwmd215101.t_qint
							FROM    dbo.ttcibd001101 INNER JOIN
									dbo.twhwmd215101 ON dbo.ttcibd001101.t_item = dbo.twhwmd215101.t_item
							WHERE dbo.twhwmd215101.t_cwar = 'ERM' OR dbo.twhwmd215101.t_cwar = 'EWP' OR dbo.twhwmd215101.t_cwar = 'ECM' OR dbo.twhwmd215101.t_cwar = 'ESB' OR dbo.twhwmd215101.t_cwar = 'EDC'
							) AS a
						GROUP BY a.t_item, a.t_dsca, a.t_kitm"

        End If

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        cmd.CommandTimeout = 300

        Dim myLocalDb As New clsSigmaLocalDbHandler_New
        myLocalDb.OpenConnection()
        myLocalDb.deleteStock()
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                Dim partNb As String = myReader.GetValue(0)
                Dim stockQty As Double = myReader.GetValue(3)
                If transferOrderQty.ContainsKey(partNb) Then
                    stockQty = stockQty + transferOrderQty(partNb)
                End If
                Dim Desc = myReader.GetString(1).Replace("'", "")
                If Desc = "" Then
                    Desc = "ZZZ"
                End If
                'myLocalDb.appendStock(myReader.GetValue(0), myReader.GetString(1).Replace("'", ""), myReader.GetValue(2), myReader.GetValue(3))
                myLocalDb.appendStock(partNb, Desc, myReader.GetValue(2), stockQty)
            Loop
        End If
        myReader.Close()
        myLocalDb.CloseConnection()
    End Sub

    Public Sub getErmOnHoldAndUpdateToLocalDb()
        Dim sqlStr As String = "SELECT LTRIM(RTRIM(t_item)) AS t_item, t_qblk
								FROM dbo.twhwmd215101
								WHERE (t_cwar = 'ERM') AND (t_qblk > 0)"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text

        Dim myLocalDb As New clsSigmaLocalDbHandler_New
        myLocalDb.OpenConnection()
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                myLocalDb.updateErmOnHold(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        myLocalDb.CloseConnection()
    End Sub

    Public Sub getEdcOnHoldAndUpdateToLocalDb()
        Dim sqlStr As String = "SELECT LTRIM(RTRIM(t_item)) AS t_item, t_qhnd
								FROM dbo.twhwmd215101
								WHERE (t_cwar = 'EDC')"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text

        Dim myLocalDb As New clsSigmaLocalDbHandler_New
        myLocalDb.OpenConnection()
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                myLocalDb.updateEdcOnHold(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        myLocalDb.CloseConnection()
    End Sub
    Public Sub getECMOnHoldAndUpdateToLocalDb()
        Dim sqlStr As String = "SELECT LTRIM(RTRIM(t_item)) AS t_item, t_qhnd
								FROM dbo.twhwmd215101
								WHERE (t_cwar = 'ECM')"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text

        Dim myLocalDb As New clsSigmaLocalDbHandler_New
        myLocalDb.OpenConnection()
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                myLocalDb.updateEcmOnHold(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        myLocalDb.CloseConnection()
    End Sub

    Public Sub getExpectedDeliveriesAndAppendToLocalDb()
        Dim sqlStr As String = ""
        'sqlStr = "SELECT dbo.ttdpur401120.t_item, dbo.ttcibd001120.t_dsca AS Description, dbo.ttdpur401120.t_otbp AS BuyFromBP, dbo.ttdpur401120.t_oqua AS OrderedQty, dbo.ttdpur401120.t_ddtc AS ConfirmedDeliveryDate
        '            FROM dbo.ttdpur401120 INNER JOIN
        '                    dbo.ttcibd001120 ON dbo.ttdpur401120.t_item = dbo.ttcibd001120.t_item
        '            WHERE   (dbo.ttdpur401120.t_ddtc <> CONVERT(DATETIME, '1970-01-01 00:00:00', 102))"

        sqlStr = "SELECT dbo.ttdpur401101.t_item, dbo.ttcibd001101.t_dsca AS Description, dbo.ttdpur401101.t_otbp AS BuyFromBP, dbo.ttdpur401101.t_qoor AS OrderedQty, dbo.ttdpur401101.t_ddtc AS ConfirmedDeliveryDate
					FROM dbo.ttdpur401101 INNER JOIN
							dbo.ttcibd001101 ON dbo.ttdpur401101.t_item = dbo.ttcibd001101.t_item
					WHERE (dbo.ttdpur401101.t_ddtc <> CONVERT(DATETIME, '1970-01-01 00:00:00', 102)) AND (dbo.ttdpur401101.t_ddte = CONVERT(DATETIME, '1970-01-01 00:00:00', 102)) AND (dbo.ttdpur401101.t_qidl = 0) AND 
						 (dbo.ttdpur401101.t_clyn = 2)"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        cmd.CommandTimeout = 120

        Dim myLocalDb As New clsSigmaLocalDbHandler_New
        myLocalDb.OpenConnection()
        myLocalDb.deletePED()
        Dim myReader As SqlDataReader = cmd.ExecuteReader()
        If myReader.HasRows Then
            Do While myReader.Read()
                myLocalDb.appendPED(myReader.GetString(0).Replace("'", ""), myReader.GetString(1), myReader.GetValue(2), myReader.GetValue(3), myReader.GetValue(4))
            Loop
        End If
        myReader.Close()
        myLocalDb.CloseConnection()
    End Sub

    Function GetLeadTimeMatrixForFg(fg As String, p As String, m As String) As DataTable

        Dim dataTable As New DataTable()

        Using dbCommand As New SqlCommand("WITH bom AS (SELECT        t_mitm, t_sitm, t_qana, 1 AS BOMLevel
											FROM            dbo.ttibom010101 AS bm
											WHERE        (LTRIM(RTRIM(t_mitm)) = @FG) AND (t_indt < CURRENT_TIMESTAMP) AND (t_exdt = '2038-01-01' OR
											t_exdt > CURRENT_TIMESTAMP) AND (t_qana > 0)
											UNION ALL
											SELECT        bb.t_mitm, bb.t_sitm, bb.t_qana, ba.BOMLevel + 1 AS BOMLevel
											FROM            bom AS ba INNER JOIN
											dbo.ttibom010101 AS bb ON ba.t_sitm = bb.t_mitm
											WHERE        (bb.t_exdt = '2038-01-01' OR
											bb.t_exdt > CURRENT_TIMESTAMP) AND (bb.t_indt < CURRENT_TIMESTAMP) AND (bb.t_qana > 0))
											SELECT     SUBSTRING(MainItem,0,4) as Project,   @FG AS FG, SubItem, ItemDesc, BpCode, BpName, ItemType, SUM(BomQty) AS Qty, UOM, case when PorM=1 then COALESCE (CLT, 75) else 0 end AS CLT,
											case when PorM=1 then (SELECT        t_oltm
											FROM            dbo.ttiipd001101
											WHERE        (LTRIM(RTRIM(t_item)) = @FG)) else 0 end AS MLT, case when PorM=1 then COALESCE (CLT, 75) else 0 end  +
											case when PorM=1 then (SELECT        t_oltm
											FROM            dbo.ttiipd001101
											WHERE        (LTRIM(RTRIM(t_item)) = @FG)) else 0 end AS TotalDays, CEILING((case when PorM=1 then COALESCE (CLT, 75) else 0 end  +
											case when PorM=1 then (SELECT        t_oltm
											FROM            dbo.ttiipd001101
											WHERE        (LTRIM(RTRIM(t_item)) = @FG)) else 0 end) / 6.0) AS TotalWeeks

											FROM            (SELECT        dbo.ttcibd001101.t_item AS temp, LTRIM(RTRIM(bom_1.t_mitm)) AS MainItem, LTRIM(RTRIM(bom_1.t_sitm)) AS SubItem, bom_1.t_qana AS TempQty, 
											CASE WHEN dbo.ttcibd001101.t_kitm = 1 THEN 0 ELSE t_qana END AS BomQty, CltTable.CLT, I.ItemType, I.ItemDesc, I.UOM, CltTable.BpCode, CltTable.BpName,I.PorM

											FROM            bom AS bom_1 INNER JOIN
											dbo.ttcibd001101 ON bom_1.t_mitm = dbo.ttcibd001101.t_item LEFT OUTER JOIN
											(SELECT        t_item, t_cldt AS CLT, t_otbp AS BpCode,
											(SELECT        t_nama
											FROM            dbo.ttccom100101
											WHERE        (t_bpid = dbo.ttdipu010101.t_otbp)) AS BpName
											FROM            dbo.ttdipu010101
											WHERE        (DATEADD(day, - 1, DATEADD(DAY, 2 - DATEPART(WEEKDAY, GETDATE()), CAST(DATEDIFF(dd, 0, GETDATE()) AS DATETIME))) BETWEEN t_efdt AND t_exdt)) AS CltTable ON 
											CltTable.t_item = bom_1.t_sitm LEFT OUTER JOIN
											(SELECT        t_item, t_dsca AS ItemDesc, CASE WHEN t_kitm = 1 THEN 'Purchased' ELSE 'Manufactured' END AS ItemType, t_cuni AS UOM,t_kitm as PorM
											FROM            dbo.ttcibd001101) AS I ON I.t_item = bom_1.t_sitm) AS a
											WHERE        (BomQty > 0) and PorM =@P or PorM=@M
											GROUP BY MainItem, SubItem, UOM, CLT, ItemType, ItemDesc, BpCode, BpName,PorM
											ORDER BY CLT DESC", baanLiveDbConn)

            dbCommand.Parameters.AddWithValue("@FG", fg)
            dbCommand.Parameters.AddWithValue("@P", p)
            dbCommand.Parameters.AddWithValue("@M", m)


            Using dataAdapter As New SqlDataAdapter(dbCommand)
                dataAdapter.Fill(dataTable)
            End Using
        End Using


        Return dataTable
    End Function

    Public Function GetBodyMark(mpn As String, cpn As String) As String
        Using dbCommand As New SqlCommand("SELECT t_mch4  AS BodyMark FROM dbo.ttdipu045101 inner join  dbo.ttdipu049101 
                                          on dbo.ttdipu045101.t_mpnr = dbo.ttdipu049101.t_mpnr
                                          WHERE (LTRIM(RTRIM(dbo.ttdipu045101.t_mpnr)) = @mpn ) AND (LTRIM(RTRIM(dbo.ttdipu049101.t_item)) = @cpn)", baanLiveDbConn)

            dbCommand.Parameters.AddWithValue("@mpn", mpn)
            dbCommand.Parameters.AddWithValue("@cpn", cpn)

            If baanLiveDbConn.State <> ConnectionState.Open Then baanLiveDbConn.Open()

            Return Convert.ToString(dbCommand.ExecuteScalar())
        End Using
    End Function
    Public Function GetMSLComponents(ByVal Item As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = " select Ltrim(Rtrim(t_item)) AS Item,t_cpcl
                                from ttcibd001101
                             where   (Ltrim(Rtrim(t_item))='" + Item + "' and t_cpcl='MSL' and t_cpcl<>'')"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetMSLRatings(ByVal Item As String, ByVal MPN As String) As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select  Ltrim(Rtrim(A.t_item)) AS Item, Ltrim(Rtrim(A.t_mpnr)) AS MPN,min(Ltrim(Rtrim(t_mch1))) AS MSLRatings from ttdipu049101 A
                                left join ttdipu045101 B on  upper(LTRIM(RTRIM(A.t_mpnr)))=upper(LTRIM(RTRIM(B.t_mpnr)))
                                where(A.t_mpnr <>''and  Ltrim(Rtrim(A.t_item))='" + Item + "') and  upper(LTRIM(RTRIM(A.t_mpnr)))='" + MPN + "'
                                group by A.t_item, A.t_mpnr"

        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function
    Public Function GetWOAgingReport() As DataTable
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "cen_mis.dbo.CRP_Report_EMS_Work_Order_Aging_Detailed_Report"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.StoredProcedure
        Dim sda As SqlDataAdapter = New SqlDataAdapter(cmd)
        sda.Fill(dt)
        Return dt
    End Function

    Public Function GetWOdetails(wonumber As String) As String
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select concat(replace(replace(trim(t_mitm),'_SMT',''),'_PTH',''),'!',t_qrdr)  from ttisfc001101 where t_pdno = @wonumber"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("wonumber", wonumber)
        Return cmd.ExecuteScalar()
    End Function
    Public Function GetCustPONumberForAWorkOrder(wonumber As String) As String
        Dim dt As DataTable = New DataTable()
        Dim sqlStr As String = "select * from 
(
               SELECT PrdOrdr.t_pdno AS [Production Order], TRIM(PrdOrdr.t_mitm) AS [FG Item], -- CAST(PrdOdrTxt.t_text AS VARCHAR(240)) AS [Prodution Order Text],
               CASE WHEN A.startPos > 0 AND A.endPos > A.startPos THEN SUBSTRING( CAST(PrdOdrTxt.t_text AS VARCHAR(240)),  A.startPos + 3, A.endPos - (A.startPos + 3) )  ELSE NULL END AS [Customer Order No]
               FROM ttisfc001101 PrdOrdr
               LEFT JOIN ttttxt010100 PrdOdrTxt  ON PrdOrdr.t_txta = PrdOdrTxt.t_ctxt
               CROSS APPLY ( SELECT  CHARINDEX('//&', PrdOdrTxt.t_text) AS startPos, CHARINDEX('&//', PrdOdrTxt.t_text) AS endPos ) A
) as ProdOrdrTxtExtract
WHERE [Production Order] = @wonumber"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.CommandType = CommandType.Text
        cmd.Parameters.AddWithValue("wonumber", wonumber)
        Dim str As String = ""
        Using myReader As SqlDataReader = cmd.ExecuteReader()
            If myReader.HasRows Then
                Do While myReader.Read()
                    str = str + "," + myReader.GetString(2)
                Loop
            End If
        End Using
        Return str
    End Function
    Public Function getCPNAndNetQuantity(wonb As String) As Dictionary(Of String, Double)

        Dim CPNAndNetQuantity As New Dictionary(Of String, Double)
        Dim sqlStr As String = "select trim(t_sitm),sum(t_qune) from tticst001101 where t_pdno = @wonb and t_qune>0 group by trim(t_sitm)"
        Dim cmd As New SqlCommand(sqlStr, baanLiveDbConn)
        cmd.Parameters.AddWithValue("@wonb", wonb)
        cmd.CommandType = CommandType.Text
        Using myReader As SqlDataReader = cmd.ExecuteReader()
            If myReader.HasRows Then
                Do While myReader.Read()
                    Dim cpn = myReader.GetString(0).Replace(" ", "")
                    If Not cpn.StartsWith("GEN") Then
                        cpn = cpn.Substring(3)
                    End If
                    CPNAndNetQuantity.Add(cpn, myReader(1))
                Loop
            End If
        End Using


        Return CPNAndNetQuantity

    End Function
End Class
