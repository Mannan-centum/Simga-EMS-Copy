''' <summary>
''' Failure Analysis Based on Serial Number - scan a serial and see its own failures at Wave /
''' Selective Inspection, AOI Top / Bottom, PRI Top / Bottom and PLI: Section 1 of
''' FrmSerialNbFailureAnalysis on its own, without the previous-work-order section.
'''
''' Everything (layout, query) is inherited, so the two screens cannot drift apart; this class
''' switches Section 2 off, sets the title, and turns on the Validate button, which saves the serial,
''' the logged-in user's ID and the server date to FailureAnalysisApproval (sql/FailureAnalysisApproval.sql),
''' once per serial. Code-only form (no designer); opened from FrmSigmaEmsMain: Operation > Failure
''' Analysis Based on Serial Number.
''' </summary>
Public Class FrmFailureAnalysisBySerialNb
    Inherits FrmSerialNbFailureAnalysis

    ' Read by the base constructor, before this class is initialised - keep these constants.
    Protected Overrides ReadOnly Property ShowPreviousWorkOrders As Boolean
        Get
            Return False
        End Get
    End Property

    Protected Overrides ReadOnly Property Caption As String
        Get
            Return "Failure Analysis Based on Serial Number"
        End Get
    End Property

    ' Validate button (saves to FailureAnalysisApproval) - this form only.
    Protected Overrides ReadOnly Property ShowValidate As Boolean
        Get
            Return True
        End Get
    End Property

End Class
