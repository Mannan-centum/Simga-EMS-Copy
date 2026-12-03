Module Logger

    Public Sub ConstructLogger()
        'Application log file configuration
        With My.Application.Log.DefaultFileLogWriter
            .Location = Logging.LogFileLocation.Custom
            .CustomLocation = My.Computer.FileSystem.SpecialDirectories.MyDocuments
            .Delimiter = " | "
            .MaxFileSize = 3145728 '3MB
            .ReserveDiskSpace = 10485760 '10MB
            .DiskSpaceExhaustedBehavior = Logging.DiskSpaceExhaustedOption.ThrowException
        End With
    End Sub

    Public Sub WriteEntry(ByVal Entry As String)
        Try
            My.Application.Log.WriteEntry(Format(Now(), "dd-MMM-yyyy hh:mm:ss.fff tt") & " | " & Entry)
        Catch ex As Exception
            My.Application.Log.DefaultFileLogWriter.Append = False
            ArchiveCurrentLogFile()
            My.Application.Log.DefaultFileLogWriter.Append = True
            My.Application.Log.WriteEntry(Format(Now(), "dd-MMM-yyyy hh:mm:ss.fff tt") & " | " & Entry)
        End Try
        My.Application.Log.DefaultFileLogWriter.Close()
    End Sub

    Public Sub WriteException(ByVal ExceptionMessage As String, Optional ByVal AdditionalInfo As String = "")
        WriteEntry("<<< Exception >>> | " & AdditionalInfo & " | " & ExceptionMessage)
    End Sub

    Private Sub ArchiveCurrentLogFile()
        Dim FileToArchive As String
        Dim ArchivePathAndNewFileName As String

        FileToArchive = My.Application.Log.DefaultFileLogWriter.CustomLocation & "\" & My.Application.Log.DefaultFileLogWriter.BaseFileName & ".log"
        ArchivePathAndNewFileName = My.Application.Log.DefaultFileLogWriter.CustomLocation & "\" & Format(Now(), "yyyyMMdd_hhmmtt") & "_" & System.Environment.MachineName & "_" & My.Application.Log.DefaultFileLogWriter.BaseFileName & ".log"

        If System.IO.File.Exists(FileToArchive) = True Then
            System.IO.File.Copy(FileToArchive, ArchivePathAndNewFileName)
            My.Application.Log.WriteEntry(Format(Now(), "dd-MMM-yyyy hh:mm:ss.fff tt") & " | " & "Old Log File Archived : " & ArchivePathAndNewFileName)
            DeleteFilesModifiedXHoursBefore(My.Application.Log.DefaultFileLogWriter.CustomLocation, 240) 'delete log files older than 10 days
        End If
    End Sub

    Private Sub DeleteFilesModifiedXHoursBefore(ByVal FolderPath As String, ByVal NbHours As Long)
        Try
            Dim MyDir As New System.IO.DirectoryInfo(FolderPath)
            Dim FileInfoArray As IO.FileInfo() = MyDir.GetFiles("*.log")
            Dim MyFile As IO.FileInfo

            Dim span As TimeSpan
            For Each MyFile In FileInfoArray
                span = Now().Subtract(MyFile.LastWriteTime)
                If ((span.Days * 24) + (span.Hours)) > NbHours Then
                    MyFile.Delete()
                End If
            Next
        Catch ex As Exception
        End Try
    End Sub


End Module
