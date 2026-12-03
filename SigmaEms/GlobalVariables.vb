Module GlobalVariables

    Public AppConfigLookup As New Dictionary(Of String, String)

    'User variables
    Public currentUserName As String
    Public currentUserDbRoles As String

    'Clear Batch variables
    Public OperationName As String
    Public BatchOperationID As Long
    Public BatchOpInQty As Long
    Public ClearingBatchID As Long

    'Scanner com port number default to '-1' to make use of Motorola core scanner SDK
    Public ScannerComPortNb As Integer = -1

    'App close span
    Public AppCloseDateTime As Date
    Public Const AppCloseMinutes As Double = 60

    Public MaxRecycleCount As Integer = 10
    Public findInDgv As DataGridView
    Public isBeforeAgeingBatch As Boolean
    Public isRecycleBatch As Boolean
    Public bookingStage As String
    Public lastEpbWoNb As String


    Public ReadOnly DomainLoginName As String = "emsweb"
    Public ReadOnly DomainLoginPassword As String = "P@$4w0rD"



End Module

