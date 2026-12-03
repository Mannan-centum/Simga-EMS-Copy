Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.IO

Public Class clsSigmaLocalDbHandler_New

    Dim sigLocalConn As New OleDbConnection
    Dim CentumEmsConn As New SqlConnection(SigmaEms.My.Settings.CentumConnectionString)

    Public Sub New()
        Try

            Dim myDocPath As String = My.Computer.FileSystem.SpecialDirectories.MyDocuments
            'Dim file = System.IO.Directory.GetFiles(myDocPath & "\SigmaLocalDb")
            'If System.IO.Directory.Exists(myDocPath & "\SigmaLocalDb") Then
            '    For Each deletefile In Directory.GetFiles(myDocPath & "\SigmaLocalDb")
            '        'File.Delete(deletefile)
            '        My.Computer.FileSystem.DeleteFile(deletefile)               'Delete the existing file
            '        My.Computer.FileSystem.CopyDirectory("\\centumfileshare.file.core.windows.net\emsfs\Software\Sigma EMS\SigmaLocalDb", myDocPath & "\SigmaLocalDb")
            '    Next
            'End If
            If Not System.IO.Directory.Exists(myDocPath & "\SigmaLocalDb") Then
                My.Computer.FileSystem.CopyDirectory("\\centumfileshare.file.core.windows.net\emsfs\Software\Trial Apps\Gokul\Sigma EMS LN\SigmaLocalDb_New", myDocPath & "\SigmaLocalDb")
                'System.Threading.Thread.Sleep(5000)
            End If

            Dim sigLocalDbConnStr As String = Replace(SigmaEms.My.Settings.SigmaLocalDB_NewConnectionString.ToString, "C:\Users\vallarasur\Documents", myDocPath)
            My.Settings.Item("SigmaLocalDB_NewConnectionString") = sigLocalDbConnStr
            My.Settings.Save()

            sigLocalConn.ConnectionString = SigmaEms.My.Settings.SigmaLocalDB_NewConnectionString
        Catch ex As Exception

        End Try
    End Sub


    Public Sub OpenConnection()
        sigLocalConn.Open()
    End Sub

    Public Sub CloseConnection()
        sigLocalConn.Close()
    End Sub

    Public Sub deleteBom()
        Dim sqlStr As String = "DELETE MP_BOM.* FROM MP_BOM;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendBom(ByVal fgPartNb As String, ByVal cpn As String, ByVal qtyPerUnit As Double)
        Dim sqlStr As String = "INSERT INTO MP_BOM (FG_Part_Number, ComponentPartNumber, QtyPerUnit)
                                SELECT '" & fgPartNb & "', '" & cpn & "', " & qtyPerUnit
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub deleteStock()
        Dim sqlStr As String = "DELETE MP_Stock.* FROM MP_Stock;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendStock(ByVal partNb As String, ByVal descript As String, ByVal itmType As String, ByVal stockQty As Double)
        Dim sqlStr As String = "INSERT INTO MP_Stock (ItemPartNumber, ItemDescription, ItemType, QtyOnHand)
                                SELECT '" & Replace(partNb, "'", "") & "', '" & descript & "', '" & itmType & "', " & stockQty
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub deletePED()
        Dim sqlStr As String = "DELETE Baan_PED.* FROM Baan_PED;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendPED(ByVal itm As String, ByVal descript As String, ByVal buyFromBp As String, ByVal orderedQty As Double,
                         ByVal confirmedDelDate As Date)
        Dim sqlStr As String = "INSERT INTO Baan_PED (t_item, Description, BuyFromBP, OrderedQty, ConfirmedDeliveryDate)
                                SELECT '" & Replace(itm, "'", "") & "', '" & Replace(descript, "'", "") & "', '" & buyFromBp & "', " & orderedQty & ", '" & Format(confirmedDelDate, "yyyy-MM-dd hh:mm:ss tt") & "'"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateErmOnHold(ByVal partNb As String, ByVal qty As Double)
        Dim sqlStr As String = "UPDATE MP_Stock SET MP_Stock.ERM_On_Hold = " & qty & " WHERE (((MP_Stock.ItemPartNumber)='" & partNb & "'));"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateEdcOnHold(ByVal partNb As String, ByVal qty As Double)
        Dim sqlStr As String = "UPDATE MP_Stock SET MP_Stock.EDC_On_Hold = " & qty & " WHERE (((MP_Stock.ItemPartNumber)='" & partNb & "'));"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateEcmOnHold(ByVal partNb As String, ByVal qty As Double)
        Dim sqlStr As String = "UPDATE MP_Stock SET MP_Stock.ECM_On_Hold = " & qty & " WHERE (((MP_Stock.ItemPartNumber)='" & partNb & "'));"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub deleteShortages()
        Dim sqlStr As String = "DELETE MP_Shortages.* FROM MP_Shortages;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub appendShortages()
        Dim sqlStr As String = "MP_Append_Demand"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateStockInShortages()
        Dim sqlStr As String = "MP_Update_Stock"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getPriorityDemand(ByVal priorityNb As Integer) As Dictionary(Of String, Double)
        Dim sqlStr As String = "SELECT MP_Demand1.ComponentPartNumber, Sum(MP_Demand1.Demand) AS PriorityDemand
                                FROM MP_Demand1
                                WHERE (((MP_Demand1.Priority)=" & priorityNb & "))
                                GROUP BY MP_Demand1.ComponentPartNumber;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As OleDbDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, Double)
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempDic.Add(myReader.GetValue(0), myReader.GetValue(1))
            Loop
        End If
        myReader.Close()
        getPriorityDemand = tempDic
    End Function

    Public Function getExpectedDeliveries() As Dictionary(Of String, SortedDictionary(Of Date, Double))
        Dim sqlStr As String = "SELECT ExpectedDeliveries4.CPN, ExpectedDeliveries4.ExpectedDate, ExpectedDeliveries4.Qty
                                    FROM ExpectedDeliveries4 
                                    ORDER BY ExpectedDeliveries4.CPN, ExpectedDeliveries4.ExpectedDate;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As OleDbDataReader = cmd.ExecuteReader()
        'Dim tempDic As New Dictionary(Of String, Dictionary(Of Date, Double))
        Dim tempDic As New Dictionary(Of String, SortedDictionary(Of Date, Double))
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                Dim cpn As String = myReader.GetValue(0)
                Dim expDate As Date = myReader.GetValue(1)
                Dim expQty As Double = myReader.GetValue(2)

                If Not tempDic.ContainsKey(cpn) Then
                    'tempDic.Add(cpn, New Dictionary(Of Date, Double))
                    tempDic.Add(cpn, New SortedDictionary(Of Date, Double))
                End If
                Try
                    tempDic.Item(cpn).Add(expDate, expQty)

                Catch ex As Exception

                End Try

            Loop
        End If
        myReader.Close()
        getExpectedDeliveries = tempDic
    End Function

    Public Function getBom(ByVal fgPartNb As String, ByVal demandQty As Double) As Dictionary(Of String, Double)
        Dim sqlStr As String = "SELECT MP_BOM.ComponentPartNumber, MP_BOM.QtyPerUnit
                                FROM MP_BOM
                                WHERE (((MP_BOM.FG_Part_Number)='" & fgPartNb & "'));"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As OleDbDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of String, Double)
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempDic.Add(myReader.GetValue(0), myReader.GetValue(1) * demandQty)
            Loop
        End If
        myReader.Close()
        getBom = tempDic
    End Function

    Public Sub deleteCtbDates()
        Dim sqlStr As String = "DELETE CTB_Dates.* FROM CTB_Dates;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub deleteCtbCanDoSummary()
        Dim sqlStr As String = "DELETE CTB_CanDo_Summary.* FROM CTB_CanDo_Summary;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub deletectbbycpn()
        Dim sqlStr As String = "DELETE dbo_CTB_By_CPN.* FROM dbo_CTB_By_CPN;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub updateManufacturedItemsInBom()
        Dim sqlStr As String = "Update_Manufactured_Items_In_BOM"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.ExecuteNonQuery()
    End Sub

    Public Sub pruneBom()
        Dim sqlStr As String = "DELETE MP_BOM.* FROM MP_BOM WHERE MP_BOM.ComponentPartNumber Like '%GEN%' OR MP_BOM.ItemType = 2;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
        'Delete only excluded items (not all GEN items). To be enabled after creating excluded items master list
        'Exclude other items in the list
    End Sub

    Public Sub pruneBomManufact()
        'Delete only excluded items (not all GEN items). To be enabled after creating excluded items master list
        'Exclude other items in the list
        Dim sqlStr2 As String = "DELETE MP_BOM.* FROM MP_BOM WHERE MP_BOM.ItemType = 2 OR MP_BOM.ComponentPartNumber In (SELECT ExcludedCPN FROM CTB_Excluded_CPNs;);"
        Dim cmd2 As New OleDbCommand(sqlStr2, sigLocalConn)
        cmd2.CommandType = CommandType.Text
        cmd2.ExecuteNonQuery()

    End Sub

    Public Sub appendCtbDates(ByVal fgPartId As Long, ByVal cpn As String, ByVal qty As Double, ByVal dtAvailable As Date)
        Dim sqlStr As String = "INSERT INTO CTB_Dates (FG_Part_ID, ComponentPartNumber, Quantity, DateAvailable)
                                SELECT " & fgPartId & ", '" & cpn & "', " & qty & ", '" & Format(dtAvailable, "yyyy-MM-dd") & "'"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getCanDo(ByVal demandID As Long) As Dictionary(Of Date, Dictionary(Of String, Double))
        Dim sqlStr As String = "SELECT CTB3.ComponentPartNumber, CTB3.DateAvailable, CTB3.CanDo
                                FROM CTB3
                                WHERE (((CTB3.FG_Part_ID)=" & demandID & ")) 
                                ORDER BY CTB3.ComponentPartNumber, CTB3.DateAvailable;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As OleDbDataReader = cmd.ExecuteReader()
        Dim tempDic As New Dictionary(Of Date, Dictionary(Of String, Double))
        tempDic.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                Dim cpn As String = myReader.GetValue(0)
                Dim dateAvailable As Date = myReader.GetValue(1)
                Dim canDoQty As Double = myReader.GetValue(2)

                If Not tempDic.ContainsKey(dateAvailable) Then
                    tempDic.Add(dateAvailable, New Dictionary(Of String, Double))
                End If
                If Not tempDic.Item(dateAvailable).ContainsKey(cpn) Then
                    tempDic.Item(dateAvailable).Add(cpn, canDoQty)
                End If
            Loop
        End If
        myReader.Close()
        getCanDo = tempDic
    End Function

    Public Function getctbbycpnssrs()

        For Each Val As String In getDistictProjectPrefix()

            'Dim dt As DataTable = New DataTable()
            Dim cmd As New System.Data.OleDb.OleDbCommand("SELECT * FROM CTB_By_CPN_SSRS WHERE CTB_By_CPN_SSRS.Prefix = '" & Val & "';", sigLocalConn)
            cmd.CommandType = CommandType.Text

            'Dim oda As OleDbDataAdapter = New OleDbDataAdapter(cmd)
            Dim oda As New System.Data.OleDb.OleDbDataAdapter(cmd)
            Dim dt As New System.Data.DataTable
            dt.Columns.Add()
            oda.Fill(dt)

            'Using con As New SqlConnection(sigLocalConn.ConnectionString)
            Using sqlBulkCopy As New SqlBulkCopy(CentumEmsConn)
                CentumEmsConn.Open()
                sqlBulkCopy.BatchSize = 4000
                sqlBulkCopy.DestinationTableName = "dbo.CTB_By_CPN"
                sqlBulkCopy.WriteToServer(dt)
                CentumEmsConn.Close()
            End Using
            'End Using
        Next

    End Function

    Public Function getctbbycpnsummary()

        'Dim dt As DataTable = New DataTable()
        Dim cmd As New System.Data.OleDb.OleDbCommand("SELECT * FROM CTB_Summary1;", sigLocalConn)
        cmd.CommandType = CommandType.Text

        'Dim oda As OleDbDataAdapter = New OleDbDataAdapter(cmd)
        Dim oda As New System.Data.OleDb.OleDbDataAdapter(cmd)
        Dim dt As New System.Data.DataTable
        dt.Columns.Add()
        oda.Fill(dt)

        'Using con As New SqlConnection(sigLocalConn.ConnectionString)
        Using sqlBulkCopy As New SqlBulkCopy(CentumEmsConn)
            CentumEmsConn.Open()
            sqlBulkCopy.DestinationTableName = "dbo.CTB_Summary"
            sqlBulkCopy.WriteToServer(dt)
            CentumEmsConn.Close()
        End Using
        'End Using

    End Function

    Public Sub appendCtbCanDoSummary(ByVal fgPartId As Long, ByVal ctbDate As Date, ByVal canDoQty As Double)
        Dim sqlStr As String = "INSERT INTO CTB_CanDo_Summary (FG_Part_ID, CTB_Date, CanDo)
                                SELECT " & fgPartId & ", '" & Format(ctbDate, "yyyy-MM-dd") & "', " & canDoQty
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text
        cmd.ExecuteNonQuery()
    End Sub

    Public Function getDistictProjectPrefix() As List(Of String)

        Dim sqlStr As String = "SELECT DISTINCT MP_FG_Plan_Qty.Prefix FROM MP_FG_Plan_Qty;"
        Dim cmd As New OleDbCommand(sqlStr, sigLocalConn)
        cmd.CommandType = CommandType.Text

        Dim myReader As OleDbDataReader = cmd.ExecuteReader()


        Dim tempList As New List(Of String)
        tempList.Clear()
        If myReader.HasRows Then
            Do While myReader.Read()
                tempList.Add(myReader.GetValue(0))
            Loop
        End If
        myReader.Close()
        getDistictProjectPrefix = tempList
    End Function

End Class
