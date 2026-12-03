Imports System.IO
Imports System
Imports System.Text
Imports DomainLoginInAppication
Imports System.Text.RegularExpressions
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.parser
Imports System.Configuration
Imports System.Data.OleDb
Imports OfficeOpenXml

Public Class TestFormforcleaningserialnumbers

    Dim mySig As New SigmaDataHandler


    Dim SNbdata As New List(Of String)()
    Private Sub btngetdata_Click(sender As Object, e As EventArgs) Handles btngetdata.Click


        DataGridView1.Columns.Add("WorkOrderOpSerialNbID", "WorkOrderOpSerialNbID")
        DataGridView1.Columns.Add("Header", "Header")
        DataGridView1.Columns.Add("Value", "Value")
        Dim dictionaryofserialnumbers = mySig.getlinkedserialnumbers()

        For Each item In dictionaryofserialnumbers
            txtserialnumber.Text = item.Key()
            Dim slNbsList As List(Of String) = mySig.GetCleaningSerialNumbers(txtserialnumber.Text, "MACHINE D1 WATER CLEANING 4")

            Dim folderpath As String = "\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

            Dim filepath As String = ""
            Dim overallLatestFile As FileInfo = Nothing
            Dim filefound As Boolean = False


            Dim directoryInfo As New IO.DirectoryInfo(folderpath)


            Dim matchingFiles As New Dictionary(Of String, IO.FileInfo)
            'For Each item1 As String In slNbsList
            '    For Each file In directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories)
            '        If Now.Subtract(file.LastWriteTime).Hours < 900 Then
            '            If file.Name.ToString.ToUpper().Contains(item1.ToUpper()) Then
            '                If overallLatestFile Is Nothing OrElse file.LastWriteTime > overallLatestFile.LastWriteTime Then
            '                    overallLatestFile = file
            '                    filefound = True
            '                End If
            '            End If
            '        End If
            '    Next
            'Next 
            Dim WorkOrderOpSerialNbID = item.Value.Item2
            If filefound Then
                filepath = overallLatestFile.FullName
                filefound = True
            End If
            Dim dataDictionary As New Dictionary(Of String, String)
            If filefound Then
                Dim lines() As String = File.ReadAllLines(filepath)
                Dim headers() As String = lines(0).Split(","c)
                Dim values() As String = lines(1).Split(","c)
                If DataGridView1.Columns.Count = 0 Then
                    DataGridView1.Columns.Add("Workorderopserialnbid", "Workorderopserialnbid")
                    DataGridView1.Columns.Add("Header", "Header")
                    DataGridView1.Columns.Add("Value", "Value")
                End If
                For i As Integer = 0 To headers.Length - 1

                    Dim value = values(i).Trim().ToString()
                    If headers(i).Trim().Contains("Barcode") Then
                        value = txtserialnumber.Text
                    End If

                    DataGridView1.Rows.Add(WorkOrderOpSerialNbID, headers(i).Trim(), value)
                Next
            End If

        Next



        'Dim dictionaryofserialnumbers = mySig.getlinkedserialnumbers()

        'DataGridView1.Columns.Add("WorkOrderOpSerialNbID", "WorkOrderOpSerialNbID")
        'DataGridView1.Columns.Add("Parametername", "ParameterName")
        'DataGridView1.Columns.Add("Parametervalue", "Parametervalue")
        'DataGridView1.Columns.Add("SerialNumber", "SerialNumber")

        'For Each item In dictionaryofserialnumbers

        '    txtserialnumber.Text = item.Key()
        '    Dim updatetime As String = item.Value.Item1
        '    Dim WorkOrderOpSerialNbID = item.Value.Item2
        '    Dim originalutdatetime = item.Value.Item3
        '    Using dvImpersonator As New dvImpersonator()
        '        dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
        '        Dim panelnumber = mySig.GetpanelnumberforsSN(txtserialnumber.Text)

        '        Dim filtereddate As Date = DateTime.Parse(updatetime)
        '        'serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(cmbWoNb.SelectedValue)

        '        SNbdata = mySig.getSNbdata(txtserialnumber.Text)

        '        Dim slNbsList As List(Of String) = mySig.GetCleaningSerialNumbers(txtserialnumber.Text, "MACHINE D1 WATER CLEANING 4")
        '        'serialnumbersforapanelnumber(panelnumber)

        '        Dim folderpath As String = "\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

        '        Dim filepath As String = ""

        '        Dim filefound As Boolean = False
        '        Dim overallLatestFile As FileInfo = Nothing
        '        Dim directoryInfo As New IO.DirectoryInfo(folderpath)

        '        For Each item1 As String In slNbsList
        '            Dim latestFile As FileInfo = Nothing

        '            For Each file In directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories)
        '                If file.Name.ToUpper().ToString.Contains(item1.ToUpper()) Then
        '                    If file.LastWriteTime > filtereddate Then
        '                        If latestFile Is Nothing OrElse file.LastWriteTime > latestFile.LastWriteTime Then
        '                            latestFile = file
        '                        End If
        '                    End If
        '                End If
        '            Next

        '            If Not latestFile Is Nothing Then
        '                filepath = latestFile.FullName
        '                filefound = True
        '            End If

        '        Next


        '        Dim dataDictionary As New Dictionary(Of String, String)
        '        If filefound Then
        '            Dim lines() As String = File.ReadAllLines(filepath)
        '            Dim headers() As String = lines(0).Split(","c)
        '            Dim values() As String = lines(1).Split(","c)



        '            For i As Integer = 0 To headers.Length - 1

        '                If headers(i).Trim().Contains("Date") Then
        '                    Dim dateString As String = values(i)
        '                    Dim format As String = "MM/dd/yy"
        '                    Dim dateValue As DateTime = DateTime.ParseExact(dateString, format, Nothing)

        '                    Dim outdate As DateTime = originalutdatetime.Date

        '                    If dateValue > outdate Then
        '                        Dim a = originalutdatetime.Date
        '                        values(i) = a.ToString("MM/dd/yy").Replace("-", "/")
        '                    End If
        '                End If

        '                If headers(i).Trim().Contains("Time") Then
        '                    Dim timeString As String = headers(i).Trim()
        '                    Dim timeValue As DateTime = Convert.ToDateTime(values(i))
        '                    Dim time24HourString As String = timeValue.ToString("HH:mm:ss")
        '                    Dim a As String = originalutdatetime.ToString("HH:mm:ss")

        '                    Dim timeOnly As TimeSpan = TimeSpan.Parse(a)
        '                    Dim timeValueOnly As TimeSpan = TimeSpan.Parse(time24HourString)

        '                    If timeValueOnly > timeOnly Then
        '                        Dim newTime As DateTime = originalutdatetime.AddMinutes(-12)
        '                        values(i) = newTime.ToString("HH:mm:ss")
        '                    End If


        '                End If


        '                DataGridView1.Rows.Add(WorkOrderOpSerialNbID, headers(i).Trim(), values(i).Trim(), txtserialnumber.Text)

        '                'dataDictionary(headers(i).Trim()) = values(i).Trim()
        '            Next
        '        End If

        '    End Using
        'Next


        'Using dvImpersonator As New dvImpersonator()
        '    dvImpersonator.CrossDomainLogOn(DomainLoginName, "CENTUM", DomainLoginPassword)
        '    Dim panelnumber = mySig.GetpanelnumberforsSN(txtserialnumber.Text)

        '    'serialnumbersforapanelnumber = mySig.getserialNumbersAndLinkedPanelNumbers(cmbWoNb.SelectedValue)

        '    SNbdata = mySig.getSNbdata(txtserialnumber.Text)

        '    Dim slNbsList As List(Of String) = mySig.GetCleaningSerialNumbers(txtserialnumber.Text, "MACHINE D1 WATER CLEANING 1")
        '    'serialnumbersforapanelnumber(panelnumber)

        '    Dim folderpath As String = "\\prod-fs\EMS-BACKEND\2025\AQUASTORM 200 3rd Gen"

        '    Dim filepath As String = ""

        '    Dim filefound As Boolean = False

        '    Dim directoryInfo As New IO.DirectoryInfo(folderpath)

        '    For Each item As String In slNbsList
        '        Dim latestFile As FileInfo = Nothing

        '        For Each file In directoryInfo.GetFiles("*.txt", IO.SearchOption.AllDirectories)

        '            If Now.Subtract(file.LastWriteTime).Hours < 5000 Then
        '                If file.Name.ToUpper().ToString.Contains(item.ToUpper()) Then
        '                    ' If this is the first match or newer than the current latest
        '                    If latestFile Is Nothing OrElse file.LastWriteTime > latestFile.LastWriteTime Then
        '                        latestFile = file
        '                    End If
        '                End If
        '            End If

        '        Next

        '        If Not latestFile Is Nothing Then
        '            filepath = latestFile.FullName
        '            filefound = True
        '        End If

        '    Next


        '    DataGridView1.Columns.Add("Parametername", "ParameterName")
        '    DataGridView1.Columns.Add("Parametervalue", "Parametervalue")
        '    DataGridView1.Columns.Add("SerialNumber", "SerialNumber")


        '    Dim dataDictionary As New Dictionary(Of String, String)
        '    If filefound Then
        '        Dim lines() As String = File.ReadAllLines(filepath)
        '        Dim headers() As String = lines(0).Split(","c)
        '        Dim values() As String = lines(1).Split(","c)

        '        For i As Integer = 0 To headers.Length - 1

        '            DataGridView1.Rows.Add(headers(i).Trim(), values(i).Trim(), txtserialnumber.Text)

        '            'dataDictionary(headers(i).Trim()) = values(i).Trim()
        '        Next
        '    End If



        'End Using

    End Sub
End Class

