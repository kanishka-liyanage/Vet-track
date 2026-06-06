Imports System.Drawing
Imports System.Windows.Forms

Public Class VaccinationRowControl
    Inherits UserControl

    Private picAvatar As CircularPictureBox
    Private lblPetName As Label
    Private lblBreedAge As Label
    Private lblVaccineType As Label
    Private lblAdministered As Label
    Private lblNextDue As Label
    Private btnStatus As RoundedButton ' Pill badge
    Private lblOwnerName As Label
    Private lblOwnerContact As Label
    Private lblAction1 As Label
    Private lblAction2 As Label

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

        lblBreedAge = New Label()
        lblBreedAge.Font = New Font("Segoe UI", 8)
        lblBreedAge.ForeColor = Color.DimGray
        lblBreedAge.Location = New Point(70, 35)
        lblBreedAge.AutoSize = True
        Me.Controls.Add(lblBreedAge)

        ' Vaccine Type
        lblVaccineType = New Label()
        lblVaccineType.Font = New Font("Segoe UI", 10)
        lblVaccineType.ForeColor = Color.FromArgb(60, 60, 60)
        lblVaccineType.Location = New Point(200, 15)
        lblVaccineType.AutoSize = True
        Me.Controls.Add(lblVaccineType)

        ' Administered
        lblAdministered = New Label()
        lblAdministered.Font = New Font("Segoe UI", 10)
        lblAdministered.ForeColor = Color.FromArgb(60, 60, 60)
        lblAdministered.Location = New Point(350, 25)
        lblAdministered.AutoSize = True
        Me.Controls.Add(lblAdministered)

        ' Next Due
        lblNextDue = New Label()
        lblNextDue.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblNextDue.ForeColor = Color.FromArgb(60, 60, 60)
        lblNextDue.Location = New Point(500, 25)
        lblNextDue.AutoSize = True
        Me.Controls.Add(lblNextDue)

        ' Status Pill
        btnStatus = New RoundedButton()
        btnStatus.Size = New Size(80, 24)
        btnStatus.Location = New Point(600, 23)
        btnStatus.CornerRadius = 12
        btnStatus.Enabled = False
        btnStatus.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        btnStatus.FlatStyle = FlatStyle.Flat
        btnStatus.FlatAppearance.BorderSize = 0
        Me.Controls.Add(btnStatus)

        ' Owner
        lblOwnerName = New Label()
        lblOwnerName.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblOwnerName.ForeColor = Color.Black
        lblOwnerName.Location = New Point(720, 15)
        lblOwnerName.AutoSize = True
        Me.Controls.Add(lblOwnerName)

        lblOwnerContact = New Label()
        lblOwnerContact.Font = New Font("Segoe UI", 8)
        lblOwnerContact.ForeColor = Color.DimGray
        lblOwnerContact.Location = New Point(720, 35)
        lblOwnerContact.AutoSize = True
        Me.Controls.Add(lblOwnerContact)

        ' Actions
        lblAction1 = New Label()
        lblAction1.Text = "📄"
        lblAction1.Font = New Font("Segoe UI", 12)
        lblAction1.ForeColor = Color.Gray
        lblAction1.Location = New Point(900, 25)
        lblAction1.AutoSize = True
        lblAction1.Cursor = Cursors.Hand
        Me.Controls.Add(lblAction1)

        lblAction2 = New Label()
        lblAction2.Text = "↗️"
        lblAction2.Font = New Font("Segoe UI", 12)
        lblAction2.ForeColor = Color.Gray
        lblAction2.Location = New Point(940, 25)
        lblAction2.AutoSize = True
        lblAction2.Cursor = Cursors.Hand
        Me.Controls.Add(lblAction2)
    End Sub

    Public Sub SetData(name As String, breedAge As String, vType As String, vSub As String, admin As String, due1 As String, due2 As String, status As String, ownerName As String, ownerContact As String, Optional dueColor As Color = Nothing, Optional imgPath As String = "")
        lblPetName.Text = name
        lblBreedAge.Text = breedAge
        lblVaccineType.Text = vType & vbCrLf & vSub
        lblAdministered.Text = admin
        lblNextDue.Text = due1 & vbCrLf & due2
        If dueColor <> Nothing Then
            lblNextDue.ForeColor = dueColor
        End If

        lblOwnerName.Text = ownerName
        lblOwnerContact.Text = ownerContact

        btnStatus.Text = status
        Select Case status.ToLower()
            Case "completed"
                btnStatus.BackColor = Color.FromArgb(160, 240, 200)
                btnStatus.ForeColor = Color.FromArgb(20, 80, 50)
            Case "overdue"
                btnStatus.BackColor = Color.FromArgb(255, 200, 200)
                btnStatus.ForeColor = Color.DarkRed
            Case "due soon"
                btnStatus.BackColor = Color.FromArgb(255, 230, 180)
                btnStatus.ForeColor = Color.FromArgb(180, 100, 0)
        End Select

        If Not String.IsNullOrEmpty(imgPath) AndAlso System.IO.File.Exists(imgPath) Then
            Try
                picAvatar.Image = Image.FromFile(imgPath)
            Catch ex As Exception
                ' Ignore if image load fails
            End Try
        End If
    End Sub

    Private Sub VaccinationRowControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If lblPetName Is Nothing Then Return
        
        ' Distribute columns
        Dim w = Me.Width
        lblPetName.Location = New Point(70, 15)
        lblBreedAge.Location = New Point(70, 35)
        
        lblVaccineType.Location = New Point(CInt(w * 0.22), 15)
        lblAdministered.Location = New Point(CInt(w * 0.38), 25)
        lblNextDue.Location = New Point(CInt(w * 0.52), 15)
        btnStatus.Location = New Point(CInt(w * 0.65), 23)
        
        lblOwnerName.Location = New Point(CInt(w * 0.78), 15)
        lblOwnerContact.Location = New Point(CInt(w * 0.78), 35)

        lblAction1.Location = New Point(w - 90, 25)
        lblAction2.Location = New Point(w - 50, 25)
    End Sub
End Class
