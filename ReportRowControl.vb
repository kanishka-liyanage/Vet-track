Imports System.Drawing
Imports System.Windows.Forms

Public Class ReportRowControl
    Inherits UserControl

    Private lblIcon As Label
    Private lblReportName As Label
    Private btnType As RoundedButton
    Private lblGeneratedDate As Label
    Private btnStatus As RoundedButton

    Public Sub New()
        Me.Size = New Size(1000, 70)
        Me.BackColor = Color.White
        Me.Margin = New Padding(0)
        Me.Padding = New Padding(0)

        ' Divider
        Dim divider As New Panel()
        divider.BackColor = Color.FromArgb(240, 240, 240)
        divider.Height = 1
        divider.Dock = DockStyle.Bottom
        Me.Controls.Add(divider)

        ' Icon
        lblIcon = New Label()
        lblIcon.Text = "📄"
        lblIcon.Font = New Font("Segoe UI", 14)
        lblIcon.ForeColor = Color.FromArgb(45, 110, 75)
        lblIcon.Location = New Point(25, 20)
        lblIcon.AutoSize = True
        Me.Controls.Add(lblIcon)

        ' Report Name
        lblReportName = New Label()
        lblReportName.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblReportName.ForeColor = Color.Black
        lblReportName.Location = New Point(75, 25)
        lblReportName.AutoSize = True
        Me.Controls.Add(lblReportName)

        ' Type Pill
        btnType = New RoundedButton()
        btnType.Size = New Size(120, 24)
        btnType.Location = New Point(450, 23)
        btnType.CornerRadius = 12
        btnType.Enabled = False
        btnType.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        btnType.FlatStyle = FlatStyle.Flat
        btnType.FlatAppearance.BorderSize = 0
        Me.Controls.Add(btnType)

        ' Generated Date
        lblGeneratedDate = New Label()
        lblGeneratedDate.Font = New Font("Segoe UI", 9)
        lblGeneratedDate.ForeColor = Color.FromArgb(100, 100, 100)
        lblGeneratedDate.Location = New Point(650, 25)
        lblGeneratedDate.AutoSize = True
        Me.Controls.Add(lblGeneratedDate)

        ' Status Pill
        btnStatus = New RoundedButton()
        btnStatus.Size = New Size(120, 24)
        btnStatus.Location = New Point(850, 23)
        btnStatus.CornerRadius = 12
        btnStatus.Enabled = False
        btnStatus.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        btnStatus.FlatStyle = FlatStyle.Flat
        btnStatus.FlatAppearance.BorderSize = 0
        Me.Controls.Add(btnStatus)
    End Sub

    Public Sub SetData(name As String, iconStr As String, type As String, gDate As String, status As String)
        lblReportName.Text = name
        lblIcon.Text = iconStr

        btnType.Text = type
        Select Case type.ToLower()
            Case "medical history", "medical visit"
                btnType.BackColor = Color.FromArgb(235, 245, 240)
                btnType.ForeColor = Color.FromArgb(45, 110, 75)
            Case "financials", "vaccination"
                btnType.BackColor = Color.FromArgb(230, 250, 250)
                btnType.ForeColor = Color.Teal
            Case "strategic"
                btnType.BackColor = Color.FromArgb(255, 240, 230)
                btnType.ForeColor = Color.FromArgb(180, 100, 0)
            Case Else
                btnType.BackColor = Color.FromArgb(240, 240, 240)
                btnType.ForeColor = Color.DimGray
        End Select

        lblGeneratedDate.Text = gDate

        btnStatus.Text = "● " & status
        Select Case status.ToLower()
            Case "ready", "completed"
                btnStatus.BackColor = Color.FromArgb(200, 240, 220)
                btnStatus.ForeColor = Color.FromArgb(20, 80, 50)
            Case "expired", "overdue"
                btnStatus.BackColor = Color.FromArgb(255, 230, 230)
                btnStatus.ForeColor = Color.DarkRed
            Case "due soon"
                btnStatus.BackColor = Color.FromArgb(255, 240, 200)
                btnStatus.ForeColor = Color.FromArgb(180, 100, 0)
            Case Else
                btnStatus.BackColor = Color.FromArgb(240, 240, 240)
                btnStatus.ForeColor = Color.DimGray
        End Select
    End Sub

    Private Sub ReportRowControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If lblReportName Is Nothing Then Return
        
        Dim w = Me.Width
        lblReportName.Location = New Point(75, 25)
        
        btnType.Location = New Point(CInt(w * 0.45), 23)
        lblGeneratedDate.Location = New Point(CInt(w * 0.65), 25)
        btnStatus.Location = New Point(CInt(w * 0.82), 23)
    End Sub
End Class
