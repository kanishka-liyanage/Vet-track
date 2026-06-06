Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedPanel
    Inherits Panel

    Public Property CornerRadius As Integer = 20
    Public Property BorderColor As Color = Color.Transparent
    Public Property BorderSize As Integer = 0
    Public Property HighlightColor As Color = Color.Transparent
    Public Property HighlightWidth As Integer = 0
    Public Property BorderDashStyle As DashStyle = DashStyle.Solid

    Public Sub New()
        Me.DoubleBuffered = True
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        Dim path As GraphicsPath = GetRoundPath(rect, CornerRadius)
        Me.Region = New Region(path)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        Dim path As GraphicsPath = GetRoundPath(rect, CornerRadius)

        ' Smooth edges by drawing border
        If BorderSize > 0 AndAlso BorderColor <> Color.Transparent Then
            Using pen As New Pen(BorderColor, BorderSize)
                pen.DashStyle = BorderDashStyle
                e.Graphics.DrawPath(pen, path)
            End Using
        End If

        ' Highlight left border if needed
        If HighlightWidth > 0 AndAlso HighlightColor <> Color.Transparent Then
            Using brush As New SolidBrush(HighlightColor)
                e.Graphics.FillRectangle(brush, 0, 0, HighlightWidth, Me.Height)
            End Using
        End If
    End Sub

    Private Function GetRoundPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim curveSize As Single = radius * 2.0F
        path.StartFigure()
        path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90)
        path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90)
        path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90)
        path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class

Public Class RoundedButton
    Inherits Button

    Public Property CornerRadius As Integer = 20

    Public Sub New()
        Me.FlatStyle = FlatStyle.Flat
        Me.FlatAppearance.BorderSize = 0
        Me.Cursor = Cursors.Hand
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        Dim path As GraphicsPath = GetRoundPath(rect, CornerRadius)
        Me.Region = New Region(path)
    End Sub

    Private Function GetRoundPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim curveSize As Single = radius * 2.0F
        path.StartFigure()
        path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90)
        path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90)
        path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90)
        path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class

Public Class CircularPictureBox
    Inherits PictureBox

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        Dim path As New GraphicsPath()
        path.AddEllipse(0, 0, Me.Width, Me.Height)
        Me.Region = New Region(path)
    End Sub
End Class
