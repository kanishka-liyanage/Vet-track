Imports System.Drawing
Imports System.Windows.Forms

Public Class MedicalVisitRowControl
    Inherits UserControl

    Private picAvatar As CircularPictureBox
    Private lblPetName As Label
    Private lblBreed As Label
    Private lblVisitDate As Label
    Private lblVeterinarian As Label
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

        ' Avatar
        picAvatar = New CircularPictureBox()
        picAvatar.Size = New Size(40, 40)
        picAvatar.Location = New Point(20, 15)
        picAvatar.BackColor = Color.LightGray
        picAvatar.SizeMode = PictureBoxSizeMode.Zoom
        Me.Controls.Add(picAvatar)

        ' Pet Info
        lblPetName = New Label()
        lblPetName.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblPetName.ForeColor = Color.Black
        lblPetName.Location = New Point(70, 15)
        lblPetName.AutoSize = True
        Me.Controls.Add(lblPetName)

        lblBreed = New Label()
        lblBreed.Font = New Font("Segoe UI", 8)
        lblBreed.ForeColor = Color.DimGray
        lblBreed.Location = New Point(70, 35)
        lblBreed.AutoSize = True
        Me.Controls.Add(lblBreed)

        ' Visit Date
        lblVisitDate = New Label()
        lblVisitDate.Font = New Font("Segoe UI", 9)
        lblVisitDate.ForeColor = Color.FromArgb(60, 60, 60)
        lblVisitDate.Location = New Point(250, 25)
        lblVisitDate.AutoSize = True
        Me.Controls.Add(lblVisitDate)

        ' Veterinarian
        lblVeterinarian = New Label()
        lblVeterinarian.Font = New Font("Segoe UI", 9)
        lblVeterinarian.ForeColor = Color.FromArgb(60, 60, 60)
        lblVeterinarian.Location = New Point(550, 25)
        lblVeterinarian.AutoSize = True
        Me.Controls.Add(lblVeterinarian)

        ' Status Pill
        btnStatus = New RoundedButton()
        btnStatus.Size = New Size(110, 24)
        btnStatus.Location = New Point(750, 23)
        btnStatus.CornerRadius = 12
        btnStatus.Enabled = False
        btnStatus.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        btnStatus.FlatStyle = FlatStyle.Flat
        btnStatus.FlatAppearance.BorderSize = 0
        Me.Controls.Add(btnStatus)

    End Sub

    Public Sub SetData(name As String, breed As String, vDate As String, vet As String, status As String, Optional imgPath As String = "")
        lblPetName.Text = name
        lblBreed.Text = breed
        lblVisitDate.Text = vDate
        lblVeterinarian.Text = "👨‍⚕️ " & vet

        btnStatus.Text = status
        Select Case status.ToLower()
            Case "in progress"
                btnStatus.BackColor = Color.FromArgb(255, 230, 180)
                btnStatus.ForeColor = Color.FromArgb(180, 100, 0)
            Case "completed"
                btnStatus.BackColor = Color.FromArgb(235, 235, 235)
                btnStatus.ForeColor = Color.DimGray
            Case "scheduled"
                btnStatus.BackColor = Color.FromArgb(160, 240, 240)
                btnStatus.ForeColor = Color.Teal
        End Select

        If Not String.IsNullOrEmpty(imgPath) AndAlso System.IO.File.Exists(imgPath) Then
            Try
                picAvatar.Image = Image.FromFile(imgPath)
            Catch ex As Exception
                ' Ignore if image load fails
            End Try
        End If
    End Sub

    Private Sub MedicalVisitRowControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If lblPetName Is Nothing Then Return
        
        Dim w = Me.Width
        lblPetName.Location = New Point(70, 15)
        lblBreed.Location = New Point(70, 35)
        
        lblVisitDate.Location = New Point(CInt(w * 0.35), 25)
        lblVeterinarian.Location = New Point(CInt(w * 0.60), 25)
        btnStatus.Location = New Point(CInt(w * 0.80), 23)
    End Sub
End Class
