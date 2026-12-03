Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' RMA Tracker Details - designer-backed (RMATrackerDetails.Designer.vb). Hosts the Thales
''' tracker table built from ThalesTrackerRMAtemplete.xltx.
'''
''' The grid is created in code in BuildTable() and dropped into the Thales Tracker tab, so the
''' stays as Visual Studio generated it - 30 hand-maintained columns in InitializeComponent would
''' be rewritten every time the form is opened in the designer.
'''
''' Distinct from FrmRmaTrackerDetails, which is a separate Thales/Industrial tracker screen.
''' </summary>
Public Class RMATrackerDetails

    ''' <summary>Grid column name of the per-row Save button.</summary>
    Private Const SaveColumnName As String = "SaveAction"

    ''' <summary>
    ''' RMA_TrackerDetails.RMAID for the row - the key everything typed on that row is saved
    ''' against. Carried in the DataTable but not shown: it is a database id, not tracker data,
    ''' and putting it on screen invites someone to treat it as the Sl no.
    '''
    ''' Note this is the consignment, not the unit. A consignment with several units shows several
    ''' grid rows that all share one RMAID, so they all save to the same record and the last Save
    ''' wins. That is the specified behaviour - key on RMAID, not RMAID_Items.
    ''' </summary>
    Private Const KeyColumnName As String = "RMAID"

    Private ReadOnly mySig As New SigmaDataHandler

    Private paneThales As TrackerPane
    Private paneIndustrial As TrackerPane

    ''' <summary>
    ''' One column of the tracker table: the template's header text, the backing DataTable column
    ''' it binds to, and its on-screen width.
    ''' </summary>
    ''' <summary>
    ''' How a column behaves. Locked by default - a column is only opened for input where the
    ''' operator is the source of the value, either as free text or a calendar drop-down.
    ''' </summary>
    Private Enum ColKind
        LockedText = 0
        TextEntry = 1
        DateEntry = 2
        ChoiceEntry = 3
        ''' <summary>A per-row button. Carries no value, so it binds to nothing and stores nothing.</summary>
        Action = 4
    End Enum

    Private NotInheritable Class ColSpec
        Public ReadOnly Header As String
        Public ReadOnly Field As String
        Public ReadOnly Width As Integer
        Public ReadOnly Kind As ColKind
        ''' <summary>The drop-down options, for ChoiceEntry only. Empty for every other kind.</summary>
        Public ReadOnly Choices As String()
        Public Sub New(ByVal header As String, ByVal field As String, ByVal width As Integer,
                       Optional ByVal kind As ColKind = ColKind.LockedText,
                       Optional ByVal choices As String() = Nothing)
            Me.Header = header
            Me.Field = field
            Me.Width = width
            Me.Kind = kind
            If choices Is Nothing Then
                Me.Choices = New String() {}
            Else
                Me.Choices = choices
            End If
        End Sub
    End Class

    ''' <summary>
    ''' The 30 columns of ThalesTrackerRMAtemplete.xltx, in sheet order - Header is row 2 cell
    ''' A2 through AD2, one spec per cell, no gaps and no reordering, so the screen reads
    ''' left-to-right the same as the customer's sheet.
    '''
    ''' Stage and Ageing are additions, not template columns - they sit after Shipment Date and
    ''' are the reason this list is 32 entries rather than the sheet's 30. Anything exporting to
    ''' the customer's sheet has to drop them, or the columns will not line up.
    '''
    ''' Header text is the template's verbatim, including its "Shppied" typo, so a value can be
    ''' traced from screen to sheet without a translation step. The only change is whitespace:
    ''' the template stores a line break inside "Centum Received Date" and non-breaking spaces in
    ''' Warranty Details, Responsible, Charge To customer and Overall aging - all normalised to
    ''' ordinary spaces, which render as intended in a grid header.
    '''
    ''' Field names deliberately match the ones FrmRmaTrackerDetails expects from the RMATracker /
    ''' RMA_TrackerDetails tables, so a real query can be dropped into LoadData() later without
    ''' renaming anything. CoPQ Month is the exception - no month column is known to exist in any
    ''' of those tables, so CoPQMonth here is this form's own DataTable column and will need a
    ''' source deciding before it can show anything.
    ''' </summary>
    Private Shared Function ThalesTemplateColumns() As ColSpec()
        Return New ColSpec() {
            New ColSpec("Sl no.", "RmId", 70),
            New ColSpec("Customer", "Customer", 180),
            New ColSpec("Project code", "ProjectCode", 100),
            New ColSpec("Product code", "ProductPartNo", 130),
            New ColSpec("Product description", "ModelName", 200),
            New ColSpec("ERO number", "ERONo", 110),
            New ColSpec("BOE", "BOENo", 100),
            New ColSpec("Centum Received Date", "CentumReceivedDate", 130),
            New ColSpec("Goods Invoice Date", "InitialInvoiceDate", 120, ColKind.DateEntry),
            New ColSpec("Warranty Details (Under Warranty/out of Warranty )", "WarrantyDetails", 260,
                        ColKind.ChoiceEntry, New String() {"Under Warranty", "Out OF Warranty"}),
            New ColSpec("RPB W/O", "RPBWO", 120, ColKind.LockedText),
            New ColSpec("Customer serial number", "CustomerSerialNumber", 170),
            New ColSpec("RMA centum serial number", "SIGMASerialNo", 180),
            New ColSpec("Incoming Inspection result", "FirstLevelInspectionResult", 190, ColKind.TextEntry),
            New ColSpec("Customer Reported Failure details", "CustomerReportedFailure", 240, ColKind.TextEntry),
            New ColSpec("Type of failure", "TypeOfFailure", 140, ColKind.TextEntry),
            New ColSpec("Centum Induced/Non Centum Induced", "CentumInduced", 200,
                        ColKind.ChoiceEntry, New String() {"Centum Induced", "Non Centum Induced"}),
            New ColSpec("Responsible (Centum / Customer)", "ResponsiblePerson", 170,
                        ColKind.ChoiceEntry, New String() {"Centum", "Customer"}),
            New ColSpec("RMA actions(Repair / rework component details)", "ReworkComponentDetails", 260, ColKind.TextEntry),
            New ColSpec("Root Cause", "RootCause", 220, ColKind.TextEntry),
            New ColSpec("Corrective Action", "CorrectiveAction", 220, ColKind.TextEntry),
            New ColSpec("Unit Price", "UnitPriceinUSD", 100, ColKind.TextEntry),
            New ColSpec("Charge To customer (Yes/No)", "ChargeToCustomer", 150, ColKind.TextEntry),
            New ColSpec("Whether CoPQ or not", "CoPQforCentuminduced", 140, ColKind.TextEntry),
            New ColSpec("CoPQ Month", "CoPQMonth", 110, ColKind.TextEntry),
            New ColSpec("Overall aging", "Overallagingbyconsideringinvoicedate", 110, ColKind.TextEntry),
            New ColSpec("Present board stage(Open/FG/Shppied)", "PresentBoardStage", 200, ColKind.TextEntry),
            New ColSpec("Handover to FG @date", "FGhandedoverdate", 130, ColKind.TextEntry),
            New ColSpec("Shipment Date", "ShippedDate", 120, ColKind.DateEntry),
            New ColSpec("Stage", "Stage", 160, ColKind.LockedText),
            New ColSpec("Ageing", "Ageing", 100, ColKind.TextEntry),
            New ColSpec("Shipped Ref No(Invoice no.)", "ShippedRef", 170, ColKind.TextEntry),
            New ColSpec("Status", "Status", 130, ColKind.ChoiceEntry,
                        New String() {"Ongoing", "Not Completed", "Completed"}),
            New ColSpec("", SaveColumnName, 70, ColKind.Action)
        }
    End Function

    ''' <summary>
    ''' The 16 columns of the "Tracker format" sheet in RMA Flow.xlsx - row 2, cells B2 through
    ''' Q2, in sheet order. Header text is the sheet's verbatim, lower-case "stage" and "ageing"
    ''' included, so a value can be traced from screen to sheet without a translation step.
    '''
    ''' Every one is also a Thales column, and each keeps the same Field, width and ColKind it has
    ''' there - so the same query, the same save mapping and the same drop-down lists serve both
    ''' tabs. The Industrial sheet is a narrower view of the same data, not a different dataset.
    '''
    ''' Missing relative to Thales: everything from Incoming Inspection result onwards - the
    ''' failure analysis, CoPQ, pricing and shipment-reference columns. The Industrial sheet does
    ''' not ask for them.
    ''' </summary>
    Private Shared Function IndustrialTemplateColumns() As ColSpec()
        Return New ColSpec() {
            New ColSpec("Sl no.", "RmId", 70),
            New ColSpec("Customer", "Customer", 180),
            New ColSpec("Project code", "ProjectCode", 100),
            New ColSpec("Product code", "ProductPartNo", 130),
            New ColSpec("Product description", "ModelName", 200),
            New ColSpec("ERO number", "ERONo", 110),
            New ColSpec("BOE", "BOENo", 100),
            New ColSpec("Centum Received Date", "CentumReceivedDate", 130),
            New ColSpec("Goods Invoice Date", "InitialInvoiceDate", 120, ColKind.DateEntry),
            New ColSpec("Warranty Details (Under Warranty/ out of Warranty )", "WarrantyDetails", 260,
                        ColKind.ChoiceEntry, New String() {"Under Warranty", "Out OF Warranty"}),
            New ColSpec("RPB W/O", "RPBWO", 120),
            New ColSpec("Customer serial number", "CustomerSerialNumber", 170),
            New ColSpec("RMA centum serial number", "SIGMASerialNo", 180),
            New ColSpec("stage", "Stage", 160),
            New ColSpec("ageing", "Ageing", 100, ColKind.TextEntry),
            New ColSpec("Shipment date", "ShippedDate", 120, ColKind.DateEntry),
            New ColSpec("", SaveColumnName, 70, ColKind.Action)
        }
    End Function

    ''' <summary>
    ''' One tab: its grid, the columns that tab shows, and which records it loads.
    '''
    ''' Everything below works against a pane rather than against a specific grid, so the two tabs
    ''' share one implementation. Adding a third tracker is a column list and one more pane.
    ''' </summary>
    Private NotInheritable Class TrackerPane
        Public Grid As DataGridView
        ''' <summary>The columns this tab shows, in display order.</summary>
        Public ReadOnly Specs As ColSpec()
        ''' <summary>True to load Thales records only; False to load every customer.</summary>
        Public ReadOnly ThalesOnly As Boolean
        ''' <summary>What the tab is called, for status messages.</summary>
        Public ReadOnly Title As String
        ''' <summary>Which grid column maps to which column of this tab's own table.</summary>
        Public ReadOnly SavedCols As SavedCol()
        ''' <summary>The table this tab reads saved values from and writes them back to.</summary>
        Public ReadOnly SaveTable As String
        Public Sub New(ByVal specs As ColSpec(), ByVal thalesOnly As Boolean, ByVal title As String,
                       ByVal savedCols As SavedCol(), ByVal saveTable As String)
            Me.Specs = specs
            Me.ThalesOnly = thalesOnly
            Me.Title = title
            Me.SavedCols = savedCols
            Me.SaveTable = saveTable
        End Sub
    End Class

    ''' <summary>
    ''' One saved column: the grid/DataTable column it comes from, and the
    ''' RMA_TrackerDetails_Thales column it is written to. The two names differ almost everywhere,
    ''' so they are paired here rather than assumed equal.
    ''' </summary>
    Private NotInheritable Class SavedCol
        ''' <summary>Name in the grid's DataTable - matches a ColSpec Field.</summary>
        Public ReadOnly Field As String
        ''' <summary>Name in dbo.RMA_TrackerDetails_Thales.</summary>
        Public ReadOnly Column As String
        Public Sub New(ByVal field As String, ByVal column As String)
            Me.Field = field
            Me.Column = column
        End Sub
    End Class

    ''' <summary>
    ''' What Save writes, and where each value lands in dbo.RMA_TrackerDetails_Thales.
    '''
    ''' The table's column names are not the grid's, so every pair is spelled out. Getting one
    ''' wrong produces "Invalid column name" on the first Save, not a silent mis-save - but it is
    ''' still the one place to check when a column stops persisting.
    '''
    ''' Two columns are deliberately absent:
    '''
    '''   Overall aging (Overallagingbyconsideringinvoicedate) has no column in the table. It stays
    '''   editable on screen but is NOT saved - anything typed there is lost when the form closes.
    '''   Add an Overallaging column to the table and a pair here if it needs keeping.
    '''
    '''   RMA centum serial number IS saved, into RMAcentumserialnumber, even though the grid shows
    '''   it read-only: the value resolved from the sub-assembly marriage is snapshotted onto the
    '''   record so the tracker still reads correctly if that marriage later changes.
    '''
    ''' The table has no ModifiedBy/ModifiedOn, so nothing here records who saved a row.
    ''' </summary>
    Private Shared Function ThalesSavedColumns() As SavedCol()
        Return New SavedCol() {
            New SavedCol("InitialInvoiceDate", "GoodsInvoiceDate"),
            New SavedCol("WarrantyDetails", "WarrantyDetails"),
            New SavedCol("RPBWO", "RPBWO"),
            New SavedCol("SIGMASerialNo", "RMAcentumserialnumber"),
            New SavedCol("FirstLevelInspectionResult", "IncomingInspectionresult"),
            New SavedCol("CustomerReportedFailure", "CustomerReportedFailuredetails"),
            New SavedCol("TypeOfFailure", "Typeoffailure"),
            New SavedCol("CentumInduced", "CentumInducedNonCentumInduced"),
            New SavedCol("ResponsiblePerson", "ResponsibleCentumCustomer"),
            New SavedCol("ReworkComponentDetails", "RMAActions"),
            New SavedCol("RootCause", "RootCause"),
            New SavedCol("CorrectiveAction", "CorrectiveAction"),
            New SavedCol("UnitPriceinUSD", "UnitPrice"),
            New SavedCol("ChargeToCustomer", "ChargeTocustomer"),
            New SavedCol("CoPQforCentuminduced", "WhetherCoPQornot"),
            New SavedCol("CoPQMonth", "CoPQMonth"),
            New SavedCol("PresentBoardStage", "Presentboardstage"),
            New SavedCol("FGhandedoverdate", "HandovertoFGdate"),
            New SavedCol("ShippedDate", "ShipmentDate"),
            New SavedCol("Stage", "Stages"),
            New SavedCol("Ageing", "Ageing"),
            New SavedCol("ShippedRef", "ShippedRefNo"),
            New SavedCol("Status", "Status")
        }
    End Function

    ''' <summary>
    ''' What Save writes on the Industrial tab, and where each value lands in
    ''' dbo.RMA_TrackerDetails_Industrial.
    '''
    ''' Seven columns - the Industrial sheet's editable and derived ones. Note the column names
    ''' are NOT the Thales table's: Aging here is Ageing there, and RMACentumSerialNumber here is
    ''' RMAcentumserialnumber there. The two tables were created separately and their spellings
    ''' drifted, so the mappings are kept separate rather than shared.
    '''
    ''' Stage and RMA centum serial number are saved even though the grid shows them read-only -
    ''' the resolved WipStage and marriage serial are snapshotted onto the record, so it still
    ''' reads correctly later if the board moves on or the marriage changes.
    ''' </summary>
    Private Shared Function IndustrialSavedColumns() As SavedCol()
        Return New SavedCol() {
            New SavedCol("InitialInvoiceDate", "GoodsInvoiceDate"),
            New SavedCol("WarrantyDetails", "WarrantyDetails"),
            New SavedCol("RPBWO", "RPBWO"),
            New SavedCol("SIGMASerialNo", "RMACentumSerialNumber"),
            New SavedCol("Stage", "Stage"),
            New SavedCol("Ageing", "Aging"),
            New SavedCol("ShippedDate", "ShipmentDate")
        }
    End Function


    Public Sub New()
        InitializeComponent()
        paneThales = New TrackerPane(ThalesTemplateColumns(), True, "Thales",
                                     ThalesSavedColumns(), "RMA_TrackerDetails_Thales")
        paneIndustrial = New TrackerPane(IndustrialTemplateColumns(), False, "Industrial",
                                         IndustrialSavedColumns(), "RMA_TrackerDetails_Industrial")
        BuildGrid(paneThales, tabThales)
        BuildGrid(paneIndustrial, tabIndustrial)
        mySig.OpenConnection()
    End Sub

    Protected Overrides Sub OnShown(ByVal e As EventArgs)
        MyBase.OnShown(e)
        LoadPane(paneThales)
        LoadPane(paneIndustrial)
    End Sub

    Protected Overrides Sub OnFormClosing(ByVal e As FormClosingEventArgs)
        mySig.CloseConnection()
        MyBase.OnFormClosing(e)
    End Sub

    ''' <summary>
    ''' Builds the tracker grid inside the Thales Tracker tab.
    '''
    ''' AutoGenerateColumns is off and every column is declared, so order and headings follow the
    ''' template rather than whatever order a future query returns its columns in.
    ''' Widths are explicit and AutoSizeColumnsMode is None: 30 columns will not fit on any screen,
    ''' so the grid scrolls horizontally instead of squeezing every heading into an unreadable stub.
    '''
    ''' The grid itself is not ReadOnly, because some columns are operator-entered (see ColKind);
    ''' every other column is locked individually instead. SelectionMode is CellSelect so a single
    ''' click lands on the cell being filled in rather than selecting the whole row first.
    ''' </summary>
    Private Sub BuildGrid(ByVal pane As TrackerPane, ByVal host As Control)
        pane.Grid = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AutoGenerateColumns = False,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .ReadOnly = False,
            .SelectionMode = DataGridViewSelectionMode.CellSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            .RowHeadersVisible = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None
        }
        pane.Grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        pane.Grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True
        pane.Grid.DefaultCellStyle.Font = New Font("Segoe UI", 8.5F)

        For Each spec As ColSpec In pane.Specs
            Dim col As DataGridViewColumn
            Select Case spec.Kind
                Case ColKind.DateEntry
                    ' Picked from a calendar rather than typed, so a date cannot be entered in a
                    ' format the grid then rejects - the same treatment Closed date gets on the
                    ' inwarding screen. CalendarCell holds a Date, so the bound DataTable column
                    ' has to be a Date too or the first edit fails on the type.
                    col = New CalendarColumn() With {
                        .DefaultCellStyle = New DataGridViewCellStyle() With {.Format = "dd-MMM-yyyy"}
                    }

                Case ColKind.ChoiceEntry
                    ' A fixed list, so the sheet cannot end up with "completed", "Complete" and
                    ' "COMPLETED" all meaning the same thing.
                    Dim combo As New DataGridViewComboBoxColumn()
                    combo.Items.AddRange(spec.Choices)
                    combo.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
                    combo.FlatStyle = FlatStyle.Flat
                    col = combo

                Case ColKind.Action
                    col = New DataGridViewButtonColumn() With {
                        .Text = "Save", .UseColumnTextForButtonValue = True,
                        .FlatStyle = FlatStyle.Standard
                    }

                Case Else
                    col = New DataGridViewTextBoxColumn()
            End Select
            col.HeaderText = spec.Header
            col.Name = spec.Field
            ' A button column holds no value - binding it to a column that does not exist is what
            ' makes the grid throw on the first paint.
            If spec.Kind <> ColKind.Action Then col.DataPropertyName = spec.Field
            col.Width = spec.Width
            col.SortMode = DataGridViewColumnSortMode.Automatic
            ' One place decides locked vs open, so a new ColKind cannot be added and then
            ' silently left editable because a branch forgot to set this.
            col.ReadOnly = (spec.Kind = ColKind.LockedText)
            pane.Grid.Columns.Add(col)
        Next

        AddHandler pane.Grid.CellContentClick, AddressOf GridCellContentClick

        host.Controls.Add(pane.Grid)
    End Sub

    ''' <summary>
    ''' Gives every operator-entered column somewhere to store what is typed into it.
    '''
    ''' The ColKind list above is the single source of truth for which columns are editable, so
    ''' this walks it instead of repeating the names in the query - a column opened for input
    ''' whose DataPropertyName has no backing column looks fine until someone types in it.
    '''
    ''' Columns the query already returned are skipped, so a column that later gains a real DB
    ''' source needs nothing changed here beyond its ColKind.
    ''' </summary>
    Private Shared Sub AddEntryColumns(ByVal specs As ColSpec(), ByVal dt As DataTable)
        For Each spec As ColSpec In specs
            If spec.Kind = ColKind.LockedText OrElse spec.Kind = ColKind.Action Then Continue For
            If dt.Columns.Contains(spec.Field) Then Continue For
            If spec.Kind = ColKind.DateEntry Then
                ' CalendarCell holds a Date, so the bound column has to be a Date or the first
                ' edit fails on the type.
                dt.Columns.Add(spec.Field, GetType(Date))
            Else
                dt.Columns.Add(spec.Field, GetType(String))
            End If
        Next
    End Sub

    ''' <summary>
    ''' Fills the grid from RMA_TrackerDetails joined to RMA_TrackerDetails_Items on RMAID,
    ''' Thales records only, so a row is one received Thales unit rather than one inwarding
    ''' record. Most columns come from the database - see GetRmaTrackerRows for which
    ''' table each comes from and how the Thales filter is applied. The rest are filled in on
    ''' screen, so the count label reports rows rather than implying the sheet is complete.
    '''
    ''' Keep the Try/Catch - a load failure has to surface in the status label as well as a
    ''' message box, or a connection or permissions problem looks the same as having no records.
    ''' </summary>
    Private Sub LoadPane(ByVal pane As TrackerPane)
        Try
            Dim dt As DataTable = mySig.GetRmaTrackerRows(pane.ThalesOnly)
            AddEntryColumns(pane.Specs, dt)
            Dim note As String = MergeSaved(pane, dt)
            AbsorbUnlistedChoices(pane, dt)
            pane.Grid.DataSource = dt

            Dim count As String
            If dt.Rows.Count = 1 Then
                count = pane.Title & ": 1 record"
            ElseIf dt.Rows.Count > 1 Then
                count = pane.Title & ": " & dt.Rows.Count & " records"
            Else
                count = pane.Title & ": no RMA records found."
            End If
            If note.Length > 0 Then count &= "  -  " & note
            lblStatus.Text = count
        Catch ex As Exception
            lblStatus.Text = "Could not load the " & pane.Title & " tracker - " & ex.Message
            MsgBox("Could not load the " & pane.Title & " tracker: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ''' <summary>
    ''' Adds any stored value a drop-down column does not already offer to that column's list.
    '''
    ''' A DataGridViewComboBoxColumn raises DataError for a bound value that is not one of its
    ''' Items, and an unhandled DataError puts a message box in front of the operator - once per
    ''' offending cell. Warranty Details was a free text box before it became a drop-down, so
    ''' anything already saved through it ("under warranty", "N/A", a typo) would do exactly that
    ''' on load.
    '''
    ''' Absorbing the value instead of dropping it means the cell shows what is really stored,
    ''' the operator can see it is off-list and pick a proper option, and nothing is silently
    ''' rewritten behind their back.
    ''' </summary>
    Private Sub AbsorbUnlistedChoices(ByVal pane As TrackerPane, ByVal dt As DataTable)
        For Each spec As ColSpec In pane.Specs
            If spec.Kind <> ColKind.ChoiceEntry Then Continue For
            If Not dt.Columns.Contains(spec.Field) Then Continue For

            Dim col As DataGridViewComboBoxColumn =
                TryCast(pane.Grid.Columns(spec.Field), DataGridViewComboBoxColumn)
            If col Is Nothing Then Continue For

            For Each row As DataRow In dt.Rows
                If IsDBNull(row(spec.Field)) Then Continue For
                Dim value As String = Convert.ToString(row(spec.Field))
                If value.Length = 0 Then Continue For
                If Not col.Items.Contains(value) Then col.Items.Add(value)
            Next
        Next
    End Sub

    ''' <summary>
    ''' Lays previously saved values over the query result.
    '''
    ''' Only columns that exist on both sides are copied, so RMA_TrackerDetails_Thales can carry a column
    ''' the grid has not got yet, or vice versa, without either end breaking. A unit with nothing
    ''' saved keeps whatever the query gave it.
    '''
    ''' A saved NULL is skipped rather than copied - overwriting a value the query supplied with a
    ''' NULL from the tracker table would blank out data that is not the tracker's to blank.
    ''' </summary>
    Private Function MergeSaved(ByVal pane As TrackerPane, ByVal dt As DataTable) As String
        If Not dt.Columns.Contains(KeyColumnName) Then Return ""

        Dim saved As DataTable
        Try
            saved = mySig.GetRmaTrackerSaved(pane.SaveTable)
        Catch ex As Exception
            ' Deliberately not fatal. The saved values are an overlay on top of the query; if they
            ' cannot be read, the tracker still has real data to show and the operator is told why
            ' the typed-in columns are blank. Letting this reach LoadData's Catch would throw away
            ' a grid that loaded perfectly well.
            Return SavedValuesUnavailable(ex, pane.SaveTable)
        End Try
        If saved Is Nothing OrElse saved.Rows.Count = 0 Then Return ""

        ' Index the saved rows once - a lookup per grid row per column would be quadratic.
        Dim byKey As New Dictionary(Of Integer, DataRow)
        For Each srow As DataRow In saved.Rows
            If Not IsDBNull(srow(KeyColumnName)) Then
                byKey(Convert.ToInt32(srow(KeyColumnName))) = srow
            End If
        Next

        ' Only operator-entered columns are merged back. A column the query supplies - Stage's
        ' live WipStage, RMA centum serial number's resolved marriage - is saved as a snapshot but
        ' must NOT be overwritten by that snapshot on load, or the screen shows what was true when
        ' someone last pressed Save instead of what is true now.
        Dim entryFields As New List(Of String)
        For Each spec As ColSpec In pane.Specs
            If spec.Kind = ColKind.TextEntry OrElse spec.Kind = ColKind.DateEntry _
               OrElse spec.Kind = ColKind.ChoiceEntry Then
                entryFields.Add(spec.Field)
            End If
        Next

        Dim shared_ As New List(Of SavedCol)
        For Each pair As SavedCol In pane.SavedCols
            If Not entryFields.Contains(pair.Field) Then Continue For
            If dt.Columns.Contains(pair.Field) AndAlso saved.Columns.Contains(pair.Column) Then
                shared_.Add(pair)
            End If
        Next

        For Each row As DataRow In dt.Rows
            If IsDBNull(row(KeyColumnName)) Then Continue For
            Dim srow As DataRow = Nothing
            If Not byKey.TryGetValue(Convert.ToInt32(row(KeyColumnName)), srow) Then Continue For
            For Each pair As SavedCol In shared_
                If Not IsDBNull(srow(pair.Column)) Then row(pair.Field) = srow(pair.Column)
            Next
        Next

        Return ""
    End Function

    ''' <summary>
    ''' True when the failure is simply that RMA_TrackerDetails_Thales has not been created on
    ''' server. SQL Server error 208 is "Invalid object name" - the table is created by hand from
    ''' sql/RMA_TrackerDetails_Thales.sql, so until that has been run this is the error every read and
    ''' every save produces.
    ''' </summary>
    ''' <summary>
    ''' True when the save was rejected by a foreign key - SQL Server error 547. For this table
    ''' that means the RMAID has no row in RMA_TrackerDetails.
    ''' </summary>
    Private Shared Function ForeignKeyViolation(ByVal ex As Exception) As Boolean
        Dim sqlEx As SqlClient.SqlException = TryCast(ex, SqlClient.SqlException)
        Return sqlEx IsNot Nothing AndAlso sqlEx.Number = 547
    End Function

    Private Shared Function TrackerTableMissing(ByVal ex As Exception) As Boolean
        Dim sqlEx As SqlClient.SqlException = TryCast(ex, SqlClient.SqlException)
        Return sqlEx IsNot Nothing AndAlso sqlEx.Number = 208
    End Function

    ''' <summary>
    ''' Why the saved columns are empty, in words an operator can act on rather than a raw SQL
    ''' error.
    ''' </summary>
    Private Shared Function SavedValuesUnavailable(ByVal ex As Exception, ByVal table As String) As String
        If TrackerTableMissing(ex) Then
            Return "saved entries unavailable - dbo." & table & " does not exist on this server yet"
        End If
        Return "saved entries unavailable - " & ex.Message
    End Function

    ''' <summary>
    ''' Handles the per-row Save button. Every other cell click falls through untouched.
    ''' </summary>
    Private Sub GridCellContentClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        ' Both tabs share this handler, so the pane comes from whichever grid was clicked.
        Dim pane As TrackerPane = Nothing
        If sender Is paneThales.Grid Then
            pane = paneThales
        ElseIf sender Is paneIndustrial.Grid Then
            pane = paneIndustrial
        End If
        If pane Is Nothing Then Exit Sub

        If pane.Grid.Columns(e.ColumnIndex).Name <> SaveColumnName Then Exit Sub
        SaveRow(pane, e.RowIndex)
    End Sub

    ''' <summary>
    ''' Pushes the freshly resolved RMA centum serial onto both trackers.
    '''
    ''' The serial is derived, not typed, so it can change between one save and the next - a board
    ''' re-married to a different parent resolves to a new value. When that happens the copy stored
    ''' in each tracker is stale, and not only on the tab being saved: the same RMAID can have a
    ''' row in both tables. Both are corrected.
    '''
    ''' The column is spelled differently in each table, which is why each is named explicitly.
    ''' </summary>
    Private Sub SyncCentumSerial(ByVal rmaId As Integer, ByVal serial As String)
        SyncCentumSerialInto("RMA_TrackerDetails_Thales", "RMAcentumserialnumber", rmaId, serial)
        SyncCentumSerialInto("RMA_TrackerDetails_Industrial", "RMACentumSerialNumber", rmaId, serial)
    End Sub

    ''' <summary>
    ''' One tracker's copy. A table that does not exist on this server is not a save failure - the
    ''' row just written is fine and the operator should not be told otherwise. Anything else is
    ''' a real problem and is allowed to surface.
    ''' </summary>
    Private Sub SyncCentumSerialInto(ByVal table As String, ByVal column As String,
                                     ByVal rmaId As Integer, ByVal serial As String)
        Try
            mySig.UpdateTrackerCentumSerial(table, column, rmaId, serial)
        Catch ex As Exception
            If Not TrackerTableMissing(ex) Then Throw
        End Try
    End Sub

    ''' <summary>
    ''' Saves one row's operator-entered columns.
    '''
    ''' EndEdit first, or the cell the operator is still sitting in is not yet in the DataTable and
    ''' the save silently misses the edit that prompted it.
    ''' </summary>
    Private Sub SaveRow(ByVal pane As TrackerPane, ByVal rowIndex As Integer)
        ' Declared outside the Try so the Catch can name it in the message.
        Dim savingRmaId As Integer = 0
        Try
            pane.Grid.EndEdit()

            Dim view As DataRowView = TryCast(pane.Grid.Rows(rowIndex).DataBoundItem, DataRowView)
            If view Is Nothing Then Exit Sub
            Dim row As DataRow = view.Row

            If IsDBNull(row(KeyColumnName)) Then
                lblStatus.Text = "That row has no RMAID - it cannot be saved."
                Exit Sub
            End If

            Dim rmaId As Integer = Convert.ToInt32(row(KeyColumnName))
            savingRmaId = rmaId
            If rmaId <= 0 Then
                ' RMA_TrackerDetails_Thales has a foreign key to RMA_TrackerDetails.RMAID, so a
                ' zero or negative key can only fail. Say which row and which value rather than
                ' letting SQL Server report a constraint name the operator cannot act on.
                lblStatus.Text = "Row " & Convert.ToString(row("RmId")) &
                                 " has RMAID " & rmaId & ", which is not a real inwarding record."
                Exit Sub
            End If

            ' Keyed by the table's column name, not the grid's - the two differ almost everywhere.
            Dim values As New Dictionary(Of String, Object)
            For Each pair As SavedCol In pane.SavedCols
                If row.Table.Columns.Contains(pair.Field) Then values(pair.Column) = row(pair.Field)
            Next

            mySig.SaveRmaTrackerRow(pane.SaveTable, rmaId, values)

            ' The serial is derived and may have moved on since either tracker last stored it, so
            ' both are brought up to date - not just the table this tab saves to.
            Dim centum As String = ""
            If row.Table.Columns.Contains("SIGMASerialNo") AndAlso Not IsDBNull(row("SIGMASerialNo")) Then
                centum = Convert.ToString(row("SIGMASerialNo")).Trim()
            End If
            If centum.Length > 0 Then SyncCentumSerial(rmaId, centum)

            lblStatus.Text = "Row " & Convert.ToString(row("RmId")) & " saved under RMAID " & rmaId & "."
        Catch ex As Exception
            Dim reason As String
            If TrackerTableMissing(ex) Then
                reason = "dbo." & pane.SaveTable & " does not exist on this server yet." & vbCrLf &
                         "Run the table's creation script against this database, then try again."
            ElseIf ForeignKeyViolation(ex) Then
                ' The RMAID being saved has no row in RMA_TrackerDetails. Name it - the constraint
                ' name in SQL Server's own message says nothing about which value was rejected.
                reason = "RMAID " & savingRmaId & " has no matching row in RMA_TrackerDetails," & vbCrLf &
                         "so RMA_TrackerDetails_Thales will not accept it." & vbCrLf & vbCrLf &
                         "Check with:" & vbCrLf &
                         "  SELECT * FROM RMA_TrackerDetails WHERE RMAID = " & savingRmaId
            Else
                reason = ex.Message
            End If
            lblStatus.Text = "Could not save the row - " & reason.Replace(vbCrLf, " ")
            MsgBox("Could not save the row:" & vbCrLf & vbCrLf & reason, MsgBoxStyle.Critical)
        End Try
    End Sub

End Class
