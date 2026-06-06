Imports System.Drawing
Imports System.Windows.Forms

Public Class VetCardControl
    Inherits UserControl

    Private pnlMain As RoundedPanel
    Private picAvatar As CircularPictureBox
    Private btnStatus As RoundedButton
    Private lblName As Label
    Private lblTitle As Label
    Private lblSpecialty As Label
    Private lblPhone As Label
    Private lblEmail As Label
    Private btnEdit As RoundedButton
    Private btnView As RoundedButton

    Public Sub New()
        Me.Size = New Size(260, 320)
        Me.BackColor = Color.FromArgb(248, 250, 252)

        pnlMain = New RoundedPanel()
        pnlMain.Dock = DockStyle.Fill
        pnlMain.BackColor = Color.White
        pnlMain.CornerRadius = 15
        pnlMain.BorderSize = 1
        pnlMain.BorderColor = Color.FromArgb(230, 230, 230)
        Me.Controls.Add(pnlMain)

        picAvatar = New CircularPictureBox()
        picAvatar.Size = New Size(70, 70)
        picAvatar.Location = New Point(20, 20)
        picAvatar.BackColor = Color.LightGray
        picAvatar.SizeMode = PictureBoxSizeMode.Zoom
        pnlMain.Controls.Add(picAvatar)

        btnStatus = New RoundedButton()
        btnStatus.Size = New Size(95, 25)
        btnStatus.Location = New Point(145, 20)
        btnStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnStatus.CornerRadius = 12
        btnStatus.Enabled = False
        btnStatus.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        btnStatus.FlatStyle = FlatStyle.Flat
        btnStatus.FlatAppearance.BorderSize = 0
        pnlMain.Controls.Add(btnStatus)

        lblName = New Label()
        lblName.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblName.Location = New Point(15, 105)
        lblName.AutoSize = True
        pnlMain.Controls.Add(lblName)

        lblTitle = New Label()
        lblTitle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 100, 70)
        lblTitle.Location = New Point(17, 135)
        lblTitle.AutoSize = True
        pnlMain.Controls.Add(lblTitle)

        lblSpecialty = New Label()
        lblSpecialty.Font = New Font("Segoe UI", 9)
        lblSpecialty.ForeColor = Color.DimGray
        lblSpecialty.Location = New Point(17, 155)
        lblSpecialty.AutoSize = True
        pnlMain.Controls.Add(lblSpecialty)
        
        Dim divider As New Panel()
        divider.BackColor = Color.FromArgb(240, 240, 240)
        divider.Size = New Size(220, 1)
        divider.Location = New Point(20, 185)
        divider.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlMain.Controls.Add(divider)

        lblPhone = New Label()
        lblPhone.Font = New Font("Segoe UI", 9)
        lblPhone.ForeColor = Color.DimGray
        lblPhone.Location = New Point(17, 200)
        lblPhone.AutoSize = True
        pnlMain.Controls.Add(lblPhone)

        lblEmail = New Label()
        lblEmail.Font = New Font("Segoe UI", 9)
        lblEmail.ForeColor = Color.DimGray
        lblEmail.Location = New Point(17, 225)
        lblEmail.AutoSize = True
        pnlMain.Controls.Add(lblEmail)

        btnEdit = New RoundedButton()
        btnEdit.Text = "Edit"
        btnEdit.Size = New Size(70, 35)
        btnEdit.Location = New Point(20, 265)
        btnEdit.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnEdit.CornerRadius = 10
        btnEdit.BackColor = Color.White
        btnEdit.ForeColor = Color.FromArgb(20, 80, 50)
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.FlatAppearance.BorderSize = 0
        btnEdit.FlatAppearance.BorderColor = Color.FromArgb(20, 80, 50)
        pnlMain.Controls.Add(btnEdit)

        btnView = New RoundedButton()
        btnView.Text = "View Profile"
        btnView.Size = New Size(130, 35)
        btnView.Location = New Point(110, 265)
        btnView.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnView.CornerRadius = 10
        btnView.BackColor = Color.FromArgb(20, 80, 50)
        btnView.ForeColor = Color.White
        btnView.FlatStyle = FlatStyle.Flat
        btnView.FlatAppearance.BorderSize = 0
        pnlMain.Controls.Add(btnView)
    End Sub

    Public Sub SetData(name As String, title As String, specialty As String, phone As String, email As String, isDuty As Boolean, Optional imgPath As String = "")
        lblName.Text = name
        lblTitle.Text = title
        lblSpecialty.Text = specialty
        lblPhone.Text = "📞  " & phone
        lblEmail.Text = "✉️  " & email
        
        If isDuty Then
            btnStatus.Text = "● On Duty"
            btnStatus.BackColor = Color.FromArgb(220, 245, 230)
            btnStatus.ForeColor = Color.DarkGreen
        Else
            btnStatus.Text = "● Off Duty"
            btnStatus.BackColor = Color.FromArgb(235, 235, 235)
            btnStatus.ForeColor = Color.DimGray
        End If
        
        If Not String.IsNullOrEmpty(imgPath) AndAlso System.IO.File.Exists(imgPath) Then
            Try
                picAvatar.Image = Image.FromFile(imgPath)
            Catch ex As Exception
                ' Ignore if image fails to load
            End Try
        End If
    End Sub
End Class
