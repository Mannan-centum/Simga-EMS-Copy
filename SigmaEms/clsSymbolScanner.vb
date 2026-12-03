Imports System.IO
Imports System.IO.Ports

Imports CoreScanner 'MotorolaCoreScanner
Imports System.Collections.Generic
Imports System.Text

Public Class clsSymbolScanner

    Public Event ScanCompleted(ByVal ScannedStr As String)
    Dim _port As New SerialPort

    Public WithEvents scnCls As CoreScanner.CCoreScanner 'MotorolaCoreScanner
    Dim status As Integer
    Dim coreScannerOpened As Boolean = False

    Public Sub OpenPort(_portName As String)
        If _portName = "COM-1" Then 'If AppConfig ScannerComPortNb is '-1' then use MotorolaCoreScanner
            scnCls = New CoreScanner.CCoreScanner
            Dim scannertypes(1) As Short
            scannertypes(0) = 1
            Dim numberOfScannerTypes As Short = 1

            scnCls.Open(0, scannertypes, numberOfScannerTypes, status)
            coreScannerOpened = True
            claimScanner() 'Try to claim scanner
            If status = 10 Then 'If status = 10 (STATUS_LOCKED) then the scanner is exclusively claimed by another application. Close the scanner
                Logger.WriteEntry("Scanner is opened by another application")
                MsgBox("Scanner is opened by another application", MsgBoxStyle.Information)
                scnCls.Close(0, status)
                coreScannerOpened = False
                Exit Sub
            End If

            AddHandler scnCls.IOEvent, AddressOf onIoEvent
            AddHandler scnCls.BarcodeEvent, AddressOf OnBarcodeEvent

            Dim opcode As Integer = 1001
            Dim outXML As String
            Dim inXML = "<inArgs>" +
                           "<cmdArgs>" +
                               "<arg-int>2</arg-int>" +
                               "<arg-int>1,32</arg-int>" +
                           "</cmdArgs>" +
                        "</inArgs>"

            scnCls.ExecCommand(opcode, inXML, outXML, status)
            coreScannerOpened = True
            Exit Sub
        End If


        Try
            With _port 'Symbol Scanner
                .PortName = _portName
                .BaudRate = 9600
                .Parity = Parity.None
                .StopBits = StopBits.One
                .DataBits = 8
                .Handshake = Handshake.None

                AddHandler .DataReceived, AddressOf DataReceivedHandler
                If Not .IsOpen Then .Open()
            End With
        Catch ex As Exception
            Logger.WriteException(ex.Message, "Error opening Scanner COM port number " & _portName)
            MsgBox(ex.Message & " - Error opening Scanner COM port " & _portName)
        End Try
    End Sub

    Public Sub ClosePort()
        If _port.IsOpen Then _port.Close()
        If coreScannerOpened = True Then scnCls.Close(0, status)
    End Sub

    Private Sub DataReceivedHandler(
                    sender As Object,
                    e As SerialDataReceivedEventArgs)
        Dim sp As SerialPort = CType(sender, SerialPort)
        Dim indata As String = sp.ReadLine
        indata = indata.Replace(ControlChars.Lf, "").Replace(ControlChars.Cr, "")
        RaiseEvent ScanCompleted(indata)
        indata = ""
    End Sub

    'MotorolaCoreScanner
    Public Sub OnBarcodeEvent(eventType As Short, ByRef pscanData As String) Handles scnCls.BarcodeEvent
        If pscanData.Length > 0 Then RaiseEvent ScanCompleted(asciiFromRawXml(pscanData))
        pscanData = ""
    End Sub

    'MotorolaCoreScanner
    Public Sub onIoEvent(type As Short, data As Byte) Handles scnCls.IOEvent
        'SCANNER SDK API 4 - 15
        'IOEvent
        'Received when an exclusively claimed device is accessed by another client application. To receive IOEvents,
        'an application needs to execute the REGISTER_FOR_EVENTS method with the SUBSCRIBE_OTHER event
        'type. Standard practice is that an application handles these IO Events once it has claimed a scanner. While
        'that application has the scanner claimed, other applications get STATUS_LOCKED when they try to execute
        'commands directed toward the claimed scanner.
        Logger.WriteEntry("scnCls.IOEvent fired")
    End Sub

    'MotorolaCoreScanner
    Private Function asciiFromRawXml(ByVal xmlStr As String) As String
        Dim rawStr As String = xmlStr
        Dim rawDataStartPos As Integer = InStr(rawStr, "<datalabel>")
        Dim rawDataEndPos As Integer = InStr(rawStr, "</datalabel>")
        rawStr = rawStr.Substring(rawDataStartPos + 10, rawDataEndPos - rawDataStartPos - 11)
        Dim hexArr() As String = Split(Replace(rawStr, "0x", ""), " ")
        Dim ascStr As String = ""
        For i = 0 To UBound(hexArr)
            ascStr = ascStr & Chr("&H" & hexArr(i))
        Next
        asciiFromRawXml = ascStr
    End Function

    'MotorolaCoreScanner
    Public Sub beepScanner()
        Dim opcode As Integer = 6000
        Dim outXML As String
        Dim inXML = "<inArgs>" +
                       "<scannerID>1</scannerID>" +
                       "<cmdArgs>" +
                           "<arg-int>10</arg-int>" +
                       "</cmdArgs>" +
                    "</inArgs>"

        scnCls.ExecCommand(opcode, inXML, outXML, status)
    End Sub

    'MotorolaCoreScanner
    Public Sub claimScanner()
        Dim opcode As Integer = 1500
        Dim outXML As String
        Dim inXML = "<inArgs>" +
                       "<scannerID>1</scannerID>" +
                    "</inArgs>"
        scnCls.ExecCommand(opcode, inXML, outXML, status)
    End Sub

End Class
