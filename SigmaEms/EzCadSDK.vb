Imports System.Runtime.InteropServices

''' <summary>
''' P/Invoke wrappers for EzCadGold's MarkEzd.dll (JCZ laser controller SDK).
''' The DLL is a 32-bit native module — the host project must be built with
''' PlatformTarget = x86 (existing Debug|x86 / Release|x86 configurations).
''' Drop MarkEzd.dll (and the .cor correction file) into the application folder
''' or alongside the .exe in bin\Debug|Release before running.
''' </summary>
Module EzCadSDK

    ' ----- Lifecycle -----

    ''' <summary>
    ''' Initialise the laser controller. strPath = folder containing MarkEzd.dll
    ''' and the .cor correction file. Call once per session.
    ''' </summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall, CharSet:=CharSet.Ansi)>
    Public Function lmc1_Initial(ByVal strPath As String, ByVal bTestMode As Boolean) As Integer
    End Function

    ''' <summary>Close / release the laser controller. Always pair with lmc1_Initial.</summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall)>
    Public Function lmc1_Close() As Integer
    End Function

    ''' <summary>Returns the last error code raised by the DLL.</summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall)>
    Public Function lmc1_GetLastError() As Integer
    End Function

    ' ----- Job control -----

    ''' <summary>Load an .ezd job file into the controller.</summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall, CharSet:=CharSet.Ansi)>
    Public Function lmc1_LoadEzdFile(ByVal strFileName As String) As Integer
    End Function

    ''' <summary>
    ''' Replace the contents of a named text object in the loaded job.
    ''' strName must match the object's name configured inside the .ezd file.
    ''' </summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall, CharSet:=CharSet.Ansi)>
    Public Function lmc1_ChangeTextByName(ByVal strName As String, ByVal strText As String) As Integer
    End Function

    ''' <summary>Start marking. bFlyMark = False for static marking.</summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall)>
    Public Function lmc1_Mark(ByVal bFlyMark As Boolean) As Integer
    End Function

    ''' <summary>Mark only the named entity in the loaded job.</summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall, CharSet:=CharSet.Ansi)>
    Public Function lmc1_MarkEntity(ByVal strName As String, ByVal bFlyMark As Boolean) As Integer
    End Function

    ''' <summary>Abort the currently running mark cycle.</summary>
    <DllImport("MarkEzd.dll", CallingConvention:=CallingConvention.StdCall)>
    Public Function lmc1_StopMark() As Integer
    End Function

    ' ----- Helpers -----

    ''' <summary>Friendly description for the common return codes documented by JCZ.</summary>
    Public Function DescribeError(ByVal code As Integer) As String
        Select Case code
            Case 0 : Return "Success"
            Case -1 : Return "No dongle / board not found"
            Case -2 : Return "File not found"
            Case -3 : Return "Invalid parameter"
            Case -4 : Return "Marking error"
            Case -5 : Return "User cancelled"
            Case -6 : Return "Hardware not initialised"
            Case -7 : Return "Object name not found"
            Case -8 : Return "Device busy"
            Case Else : Return "Unknown error (" & code & ")"
        End Select
    End Function

End Module
