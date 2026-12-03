Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Face-auth status pill for FrmStageOut: dark rounded capsule with a
''' pulsing glow dot in the state color (green/amber/red) and status text.
''' Owner-drawn, double-buffered; the pulse animation runs only while the
''' control is visible.
''' </summary>
Public Class FaceAuthIndicator
    Inherits Control

    Private _state As clsFaceAuth.FaceState = clsFaceAuth.FaceState.Amber
    Private _statusText As String = "STARTING..."
    Private _pulsePhase As Double = 0
    Private WithEvents pulseTimer As New System.Windows.Forms.Timer

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Size = New Size(300, 38)
        Font = New Font("Segoe UI", 9.75F, FontStyle.Bold)
        pulseTimer.Interval = 90
    End Sub

    ''' <summary>Update the pill from the current auth state.</summary>
    Public Sub SetState(ByVal state As clsFaceAuth.FaceState, ByVal statusText As String)
        _state = state
        _statusText = statusText.ToUpper()
        Invalidate()
    End Sub

    Private ReadOnly Property accentColor() As Color
        Get
            Select Case _state
                Case clsFaceAuth.FaceState.Green : Return Color.FromArgb(46, 204, 113)
                Case clsFaceAuth.FaceState.Amber : Return Color.FromArgb(241, 196, 15)
                Case Else : Return Color.FromArgb(231, 76, 60)
            End Select
        End Get
    End Property

    Protected Overrides Sub OnVisibleChanged(ByVal e As EventArgs)
        MyBase.OnVisibleChanged(e)
        pulseTimer.Enabled = Me.Visible 'no animation cost while hidden
    End Sub

    Private Sub pulseTimer_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles pulseTimer.Tick
        _pulsePhase += 0.18
        If _pulsePhase > Math.PI * 2 Then _pulsePhase -= Math.PI * 2
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        'Blend the capsule into whatever sits behind it
        If Parent IsNot Nothing Then g.Clear(Parent.BackColor)

        Dim accent As Color = accentColor()
        Dim pulse As Double = (Math.Sin(_pulsePhase) + 1) / 2 '0..1

        'Capsule: dark rounded body + thin accent border
        Dim rect As New Rectangle(1, 1, Width - 3, Height - 3)
        Using path As GraphicsPath = capsulePath(rect)
            Using bodyBrush As New SolidBrush(Color.FromArgb(30, 34, 42))
                g.FillPath(bodyBrush, path)
            End Using
            Using borderPen As New Pen(Color.FromArgb(150, accent), 1.5F)
                g.DrawPath(borderPen, path)
            End Using
        End Using

        'Status dot with a breathing glow halo
        Dim dotCx As Integer = 19
        Dim dotCy As Integer = Height \ 2
        Dim glowR As Integer = CInt(7 + 4 * pulse)
        Using glowBrush As New SolidBrush(Color.FromArgb(CInt(70 - 40 * pulse), accent))
            g.FillEllipse(glowBrush, dotCx - glowR, dotCy - glowR, glowR * 2, glowR * 2)
        End Using
        Using dotBrush As New SolidBrush(accent)
            g.FillEllipse(dotBrush, dotCx - 5, dotCy - 5, 10, 10)
        End Using
        Using dotHighlight As New SolidBrush(Color.FromArgb(120, Color.White))
            g.FillEllipse(dotHighlight, dotCx - 3, dotCy - 4, 4, 3)
        End Using

        'Status text
        Dim textRect As New Rectangle(34, 0, Width - 40, Height)
        TextRenderer.DrawText(g, _statusText, Font, textRect, Color.FromArgb(232, 234, 237),
                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or
                              TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPadding)
    End Sub

    Private Function capsulePath(ByVal rect As Rectangle) As GraphicsPath
        Dim radius As Integer = rect.Height 'full round ends
        Dim path As New GraphicsPath()
        path.AddArc(rect.X, rect.Y, radius, radius, 90, 180)
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 180)
        path.CloseFigure()
        Return path
    End Function

End Class
