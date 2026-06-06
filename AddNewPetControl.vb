Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class AddNewPetControl
    Inherits UserControl

    Private lblTitle As Label
    Private lblSubtitle As Label
    Private WithEvents lblCancel As Label
    Private WithEvents btnSave As RoundedButton

    Private pnlUpload As RoundedPanel
    Private pnlBasic As RoundedPanel
    Private pnlSpecies As RoundedPanel
    Private pnlPhysical As RoundedPanel
    Private pnlOwner As RoundedPanel

    Private txtPetName As TextBox
    Private txtPetID As TextBox
    Private txtBreed As TextBox
    Private txtDateOfBirth As TextBox
    Private txtWeight As TextBox
    Private txtOwnerName As TextBox
    Private txtOwnerPhone As TextBox
    Private txtOwnerEmail As TextBox
    Private selectedGender As String = "Male"
    Private selectedSpecies As String = "Dog"
    
    Private _editPetId As Integer = 0
    Private _btnMale As RoundedButton
    Private _btnFemale As RoundedButton
    Private _flpSpecies As FlowLayoutPanel
    Private _uploadedImagePath As String = ""
    Private _picUpload As CircularPictureBox
    Private _lblUploadIcon As Label
    Private WithEvents _btnRemove As RoundedButton

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.AutoScroll = True
        Me.Dock = DockStyle.Fill

        lblTitle = New Label()
        lblTitle.Text = "Add New Pet"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 80, 50)
        lblTitle.Location = New Point(30, 20)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        lblSubtitle = New Label()
        lblSubtitle.Text = "Register a new patient to the VetTrack clinic management system."
        lblSubtitle.Font = New Font("Segoe UI", 11)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(35, 70)
        lblSubtitle.AutoSize = True
        Me.Controls.Add(lblSubtitle)

        lblCancel = New Label()
        lblCancel.Text = "Cancel"
        lblCancel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblCancel.ForeColor = Color.DimGray
        lblCancel.Cursor = Cursors.Hand
        lblCancel.AutoSize = True
        Me.Controls.Add(lblCancel)

        btnSave = New RoundedButton()
        btnSave.Text = "Save Pet Record"
        btnSave.BackColor = Color.FromArgb(20, 80, 50)
        btnSave.ForeColor = Color.White
        btnSave.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSave.Size = New Size(160, 40)
        btnSave.CornerRadius = 10
        Me.Controls.Add(btnSave)
        
        _btnRemove = New RoundedButton()
        _btnRemove.Text = "🗑 Remove Pet"
        _btnRemove.Size = New Size(150, 40)
        _btnRemove.BackColor = Color.FromArgb(255, 200, 200)
        _btnRemove.ForeColor = Color.DarkRed
        _btnRemove.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        _btnRemove.CornerRadius = 10
        _btnRemove.Visible = False
        Me.Controls.Add(_btnRemove)

        pnlUpload = CreatePanel(Color.White, 350, 280)
        pnlUpload.BorderDashStyle = DashStyle.Dash
        pnlUpload.BorderColor = Color.Silver
        pnlUpload.BorderSize = 2
        pnlUpload.Location = New Point(30, 120)
        SetupUploadPanel()

        pnlBasic = CreatePanel(Color.White, 550, 280)
        pnlBasic.Location = New Point(400, 120)
        SetupBasicPanel()

        pnlSpecies = CreatePanel(Color.White, 920, 130)
        pnlSpecies.Location = New Point(30, 420)
        SetupSpeciesPanel()

        pnlPhysical = CreatePanel(Color.White, 350, 250)
        pnlPhysical.Location = New Point(30, 570)
        SetupPhysicalPanel()

        pnlOwner = CreatePanel(Color.FromArgb(242, 250, 247), 550, 250)
        pnlOwner.Location = New Point(400, 570)
        pnlOwner.BorderColor = Color.Transparent
        SetupOwnerPanel()

        Dim spacer = New Label()
        spacer.Location = New Point(30, 850)
        spacer.Height = 50
        Me.Controls.Add(spacer)
    End Sub

    Private Function CreatePanel(bg As Color, w As Integer, h As Integer) As RoundedPanel
        Dim p As New RoundedPanel()
        p.BackColor = bg
        p.Size = New Size(w, h)
        p.CornerRadius = 15
        p.BorderSize = 1
        p.BorderColor = Color.FromArgb(230, 230, 230)
        Me.Controls.Add(p)
        Return p
    End Function

    Private Function CreateInputGroup(parent As Control, label As String, placeholder As String, x As Integer, y As Integer, w As Integer) As TextBox
        Dim lbl = New Label()
        lbl.Text = label
        lbl.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lbl.Location = New Point(x, y)
        lbl.AutoSize = True
        parent.Controls.Add(lbl)

        Dim bg = New RoundedPanel()
        bg.BackColor = Color.White
        bg.Location = New Point(x, y + 20)
        bg.Size = New Size(w, 40)
        bg.CornerRadius = 8
        bg.BorderSize = 1
        bg.BorderColor = Color.Silver
        parent.Controls.Add(bg)

        Dim txt = New TextBox()
        txt.Text = placeholder
        txt.ForeColor = Color.Gray
        txt.BorderStyle = BorderStyle.None
        txt.Location = New Point(10, 10)
        txt.Width = w - 20
        txt.Font = New Font("Segoe UI", 10)
        AddHandler txt.Enter, Sub() If txt.Text = placeholder Then txt.Text = "": txt.ForeColor = Color.Black
        AddHandler txt.Leave, Sub() If String.IsNullOrWhiteSpace(txt.Text) Then txt.Text = placeholder: txt.ForeColor = Color.Gray
        bg.Controls.Add(txt)

        Return txt
    End Function

    Private Sub SetupUploadPanel()
        _picUpload = New CircularPictureBox()
        _picUpload.Size = New Size(100, 100)
        _picUpload.Location = New Point(125, 50)
        _picUpload.BackColor = Color.FromArgb(240, 240, 240)
        pnlUpload.Controls.Add(_picUpload)
        
        _lblUploadIcon = New Label()
        _lblUploadIcon.Text = "📷+"
        _lblUploadIcon.Font = New Font("Segoe UI", 18)
        _lblUploadIcon.ForeColor = Color.Gray
        _lblUploadIcon.AutoSize = True
        _lblUploadIcon.Location = New Point(30, 30)
        _lblUploadIcon.BackColor = Color.Transparent
        _picUpload.Controls.Add(_lblUploadIcon)

        Dim title = New Label()
        title.Text = "Upload Pet Photo"
        title.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        title.ForeColor = Color.FromArgb(20, 80, 50)
        title.AutoSize = True
        title.Location = New Point(115, 170)
        pnlUpload.Controls.Add(title)

        Dim desc = New Label()
        desc.Text = "PNG or JPG up to 10MB." & vbCrLf & "800x800px recommended."
        desc.Font = New Font("Segoe UI", 9)
        desc.ForeColor = Color.DimGray
        desc.TextAlign = ContentAlignment.MiddleCenter
        desc.AutoSize = True
        desc.Location = New Point(95, 195)
        pnlUpload.Controls.Add(desc)

        ' Make elements clickable and change cursor
        _picUpload.Cursor = Cursors.Hand
        _lblUploadIcon.Cursor = Cursors.Hand
        title.Cursor = Cursors.Hand
        pnlUpload.Cursor = Cursors.Hand
        desc.Cursor = Cursors.Hand

        Dim uploadHandler = Sub()
                                Using ofd As New OpenFileDialog()
                                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All files|*.*"
                                    If ofd.ShowDialog() = DialogResult.OK Then
                                        Try
                                            Dim dir = IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PetImages")
                                            If Not IO.Directory.Exists(dir) Then IO.Directory.CreateDirectory(dir)
                                            Dim newFileName = Guid.NewGuid().ToString() & IO.Path.GetExtension(ofd.FileName)
                                            Dim newFilePath = IO.Path.Combine(dir, newFileName)
                                            IO.File.Copy(ofd.FileName, newFilePath)
                                            
                                            _picUpload.Image = Image.FromFile(newFilePath)
                                            _picUpload.SizeMode = PictureBoxSizeMode.Zoom
                                            _lblUploadIcon.Visible = False
                                            _uploadedImagePath = newFilePath
                                        Catch ex As Exception
                                            MessageBox.Show("Could not load image: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        End Try
                                    End If
                                End Using
                            End Sub

        AddHandler _picUpload.Click, uploadHandler
        AddHandler _lblUploadIcon.Click, uploadHandler
        AddHandler title.Click, uploadHandler
        AddHandler desc.Click, uploadHandler
        AddHandler pnlUpload.Click, uploadHandler
    End Sub

    Private Sub SetupBasicPanel()
        Dim icon = New Label()
        icon.Text = "ℹ️"
        icon.Font = New Font("Segoe UI", 14)
        icon.Location = New Point(20, 20)
        icon.AutoSize = True
        pnlBasic.Controls.Add(icon)

        Dim title = New Label()
        title.Text = "Basic Information"
        title.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        title.Location = New Point(65, 20)
        title.AutoSize = True
        title.AutoSize = True
        pnlBasic.Controls.Add(title)

        txtPetName = CreateInputGroup(pnlBasic, "PET NAME", "e.g. Luna", 25, 70, 300)
        
        txtPetID = CreateInputGroup(pnlBasic, "PET ID", "Auto-generated", 345, 70, 180)
        Dim random As New Random()
        txtPetID.Text = "#VT-" & random.Next(1000, 9999).ToString() & "-" & Chr(random.Next(65, 91))
        txtPetID.ForeColor = Color.Black
        txtPetID.ReadOnly = True
        
        txtBreed = CreateInputGroup(pnlBasic, "BREED", "e.g. Golden Retriever", 25, 150, 240)

        Dim lblGender = New Label()
        lblGender.Text = "GENDER"
        lblGender.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblGender.Location = New Point(285, 150)
        lblGender.AutoSize = True
        pnlBasic.Controls.Add(lblGender)

        Dim bgToggle = New RoundedPanel()
        bgToggle.BackColor = Color.FromArgb(235, 240, 238)
        bgToggle.Location = New Point(285, 170)
        bgToggle.Size = New Size(240, 40)
        bgToggle.CornerRadius = 8
        pnlBasic.Controls.Add(bgToggle)

        _btnMale = New RoundedButton()
        _btnMale.Text = "Male"
        _btnMale.Size = New Size(115, 34)
        _btnMale.Location = New Point(3, 3)
        _btnMale.CornerRadius = 8
        _btnMale.BackColor = Color.White
        _btnMale.ForeColor = Color.FromArgb(20, 80, 50)
        bgToggle.Controls.Add(_btnMale)
        
        _btnFemale = New RoundedButton()
        _btnFemale.Text = "Female"
        _btnFemale.Size = New Size(115, 34)
        _btnFemale.Location = New Point(122, 3)
        _btnFemale.CornerRadius = 8
        _btnFemale.BackColor = Color.Transparent
        _btnFemale.ForeColor = Color.DimGray
        bgToggle.Controls.Add(_btnFemale)

        AddHandler _btnMale.Click, Sub()
            selectedGender = "Male"
            _btnMale.BackColor = Color.White
            _btnMale.ForeColor = Color.FromArgb(20, 80, 50)
            _btnFemale.BackColor = Color.Transparent
            _btnFemale.ForeColor = Color.DimGray
        End Sub

        AddHandler _btnFemale.Click, Sub()
            selectedGender = "Female"
            _btnFemale.BackColor = Color.White
            _btnFemale.ForeColor = Color.FromArgb(20, 80, 50)
            _btnMale.BackColor = Color.Transparent
            _btnMale.ForeColor = Color.DimGray
        End Sub
    End Sub

    Private Sub SetupSpeciesPanel()
        Dim lblTitle = New Label()
        lblTitle.Text = "SPECIES SELECTION"
        lblTitle.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblTitle.Location = New Point(25, 20)
        lblTitle.AutoSize = True
        pnlSpecies.Controls.Add(lblTitle)
        
        _flpSpecies = New FlowLayoutPanel()
        _flpSpecies.Location = New Point(25, 45)
        _flpSpecies.Size = New Size(800, 80)
        pnlSpecies.Controls.Add(_flpSpecies)
        
        Dim species = {"Dog", "Cat", "Bird", "Cow", "Horse"}
        Dim icons = {"🐶", "🐱", "🐦", "🐮", "🐴"}
        
        For i = 0 To 4
            Dim btn = New RoundedButton()
            btn.Size = New Size(80, 70)
            btn.CornerRadius = 15
            btn.Text = icons(i) & vbCrLf & species(i)
            btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            btn.Margin = New Padding(0, 0, 15, 0)
            
            If i = 0 Then
                btn.BackColor = Color.FromArgb(160, 240, 200)
                btn.ForeColor = Color.FromArgb(20, 80, 50)
                btn.FlatAppearance.BorderSize = 2
                btn.FlatAppearance.BorderColor = Color.FromArgb(20, 80, 50)
            Else
                btn.BackColor = Color.White
                btn.ForeColor = Color.DimGray
                btn.FlatAppearance.BorderSize = 1
                btn.FlatAppearance.BorderColor = Color.Silver
            End If
            
            Dim currentSpecies = species(i)
            AddHandler btn.Click, Sub()
                selectedSpecies = currentSpecies
                For Each c As Control In _flpSpecies.Controls
                    If TypeOf c Is RoundedButton Then
                        Dim b As RoundedButton = DirectCast(c, RoundedButton)
                        If b Is btn Then
                            b.BackColor = Color.FromArgb(160, 240, 200)
                            b.ForeColor = Color.FromArgb(20, 80, 50)
                            b.FlatAppearance.BorderSize = 2
                            b.FlatAppearance.BorderColor = Color.FromArgb(20, 80, 50)
                        Else
                            b.BackColor = Color.White
                            b.ForeColor = Color.DimGray
                            b.FlatAppearance.BorderSize = 1
                            b.FlatAppearance.BorderColor = Color.Silver
                        End If
                    End If
                Next
            End Sub

            _flpSpecies.Controls.Add(btn)
        Next
        
        Dim btnPlus = New RoundedPanel()
        btnPlus.Size = New Size(80, 70)
        btnPlus.CornerRadius = 15
        btnPlus.BorderDashStyle = DashStyle.Dash
        btnPlus.BorderSize = 2
        btnPlus.BorderColor = Color.Silver
        btnPlus.BackColor = Color.White
        
        Dim lblPlus = New Label()
        lblPlus.Text = "+"
        lblPlus.Font = New Font("Segoe UI", 16)
        lblPlus.ForeColor = Color.Gray
        lblPlus.Location = New Point(28, 20)
        lblPlus.AutoSize = True
        btnPlus.Controls.Add(lblPlus)
        
        _flpSpecies.Controls.Add(btnPlus)
    End Sub

    Private Sub SetupPhysicalPanel()
        Dim icon = New Label()
        icon.Text = "📋"
        icon.Font = New Font("Segoe UI", 14)
        icon.Location = New Point(20, 20)
        icon.AutoSize = True
        pnlPhysical.Controls.Add(icon)

        Dim title = New Label()
        title.Text = "Physical Data"
        title.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        title.Location = New Point(65, 20)
        title.AutoSize = True
        pnlPhysical.Controls.Add(title)

        txtDateOfBirth = CreateInputGroup(pnlPhysical, "DATE OF BIRTH", "2020-01-01", 25, 70, 300)
        txtWeight = CreateInputGroup(pnlPhysical, "CURRENT WEIGHT (KG)", "0.0", 25, 150, 300)
    End Sub

    Private Sub SetupOwnerPanel()
        Dim icon = New Label()
        icon.Text = "👤"
        icon.Font = New Font("Segoe UI", 14)
        icon.Location = New Point(20, 20)
        icon.AutoSize = True
        pnlOwner.Controls.Add(icon)

        Dim title = New Label()
        title.Text = "Owner Information"
        title.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        title.Location = New Point(65, 20)
        title.AutoSize = True
        pnlOwner.Controls.Add(title)
        
        Dim link = New Label()
        link.Name = "lblLinkExisting"
        link.Text = "🔍 Link Existing"
        link.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        link.ForeColor = Color.Teal
        link.Location = New Point(400, 25)
        link.AutoSize = True
        link.Cursor = Cursors.Hand
        pnlOwner.Controls.Add(link)

        txtOwnerName = CreateInputGroup(pnlOwner, "FULL NAME", "e.g. Robert Smith", 25, 70, 500)
        txtOwnerPhone = CreateInputGroup(pnlOwner, "PHONE NUMBER", "+1 (555) 000-0000", 25, 150, 240)
        txtOwnerEmail = CreateInputGroup(pnlOwner, "EMAIL ADDRESS", "owner@example.com", 285, 150, 240)
    End Sub

    Public Sub LoadPetData(petId As Integer)
        _editPetId = petId
        lblTitle.Text = "Edit Pet Profile"
        lblSubtitle.Text = "Update the details for this pet."
        _btnRemove.Visible = (_editPetId > 0)
        
        Dim pet = PetRepository.GetPetById(petId)
        If pet Is Nothing Then Return
        
        txtPetName.Text = pet.PetName
        txtPetName.ForeColor = Color.Black
        
        txtPetID.Text = "#VT-" & pet.PetID.ToString("D4")
        txtPetID.ForeColor = Color.Black
        
        txtBreed.Text = pet.Breed
        txtBreed.ForeColor = Color.Black
        
        txtDateOfBirth.Text = pet.DateOfBirth.ToString("yyyy-MM-dd")
        txtDateOfBirth.ForeColor = Color.Black
        
        txtWeight.Text = pet.Weight.ToString("0.0")
        txtWeight.ForeColor = Color.Black
        
        selectedGender = pet.Gender
        If selectedGender = "Female" Then
            _btnFemale.BackColor = Color.White
            _btnFemale.ForeColor = Color.FromArgb(20, 80, 50)
            _btnMale.BackColor = Color.Transparent
            _btnMale.ForeColor = Color.DimGray
        Else
            _btnMale.BackColor = Color.White
            _btnMale.ForeColor = Color.FromArgb(20, 80, 50)
            _btnFemale.BackColor = Color.Transparent
            _btnFemale.ForeColor = Color.DimGray
        End If
        
        selectedSpecies = pet.Species
        If _flpSpecies IsNot Nothing Then
            For Each c As Control In _flpSpecies.Controls
                If TypeOf c Is RoundedButton Then
                    Dim b As RoundedButton = DirectCast(c, RoundedButton)
                    If b.Text.Contains(selectedSpecies) Then
                        b.BackColor = Color.FromArgb(160, 240, 200)
                        b.ForeColor = Color.FromArgb(20, 80, 50)
                        b.FlatAppearance.BorderSize = 2
                        b.FlatAppearance.BorderColor = Color.FromArgb(20, 80, 50)
                    Else
                        b.BackColor = Color.White
                        b.ForeColor = Color.DimGray
                        b.FlatAppearance.BorderSize = 1
                        b.FlatAppearance.BorderColor = Color.Silver
                    End If
                End If
            Next
        End If
        
        Dim ownerName = OwnerRepository.GetOwnerById(pet.OwnerID)
        If ownerName IsNot Nothing Then
            txtOwnerName.Text = ownerName
            txtOwnerName.ForeColor = Color.Black
            txtOwnerName.ReadOnly = True
        End If

        If Not String.IsNullOrEmpty(pet.ImagePath) AndAlso IO.File.Exists(pet.ImagePath) Then
            Try
                _picUpload.Image = Image.FromFile(pet.ImagePath)
                _picUpload.SizeMode = PictureBoxSizeMode.Zoom
                _lblUploadIcon.Visible = False
                _uploadedImagePath = pet.ImagePath
            Catch
            End Try
        End If
    End Sub

    Private Sub AddNewPetControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If btnSave Is Nothing Then Return
        
        btnSave.Location = New Point(Me.Width - btnSave.Width - 30, 30)
        lblCancel.Location = New Point(btnSave.Left - lblCancel.Width - 20, 40)
        If _btnRemove IsNot Nothing Then
            _btnRemove.Location = New Point(lblCancel.Left - _btnRemove.Width - 30, 30)
        End If
        
        Dim mainW = Me.Width - 60
        Dim uploadW = 350
        Dim basicW = mainW - uploadW - 20
        
        If basicW < 300 Then basicW = 300
        
        pnlUpload.Width = uploadW
        pnlBasic.Width = basicW
        pnlBasic.Location = New Point(pnlUpload.Right + 20, pnlUpload.Top)
        
        For Each ctrl As Control In pnlBasic.Controls
            If TypeOf ctrl Is RoundedPanel AndAlso ctrl.Top = 90 Then
                ctrl.Width = basicW - 50
                ctrl.Controls(0).Width = ctrl.Width - 20
            End If
        Next
        
        pnlSpecies.Width = mainW
        pnlSpecies.Location = New Point(30, pnlBasic.Bottom + 20)
        
        pnlPhysical.Width = uploadW
        pnlPhysical.Location = New Point(30, pnlSpecies.Bottom + 20)
        
        pnlOwner.Width = basicW
        pnlOwner.Location = New Point(pnlPhysical.Right + 20, pnlSpecies.Bottom + 20)
        
        Dim lblLink = pnlOwner.Controls("lblLinkExisting")
        If lblLink IsNot Nothing Then
            lblLink.Location = New Point(pnlOwner.Width - lblLink.Width - 25, 25)
        End If
        
        For Each ctrl As Control In pnlOwner.Controls
            If TypeOf ctrl Is RoundedPanel AndAlso ctrl.Top = 90 Then
                ctrl.Width = basicW - 50
                ctrl.Controls(0).Width = ctrl.Width - 20
            End If
        Next
    End Sub

    Private Sub lblCancel_Click(sender As Object, e As EventArgs) Handles lblCancel.Click
        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowPets()
        End If
    End Sub

    Private Sub _btnRemove_Click(sender As Object, e As EventArgs) Handles _btnRemove.Click
        If MessageBox.Show("Are you sure you want to permanently delete this pet and all associated medical records? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            If PetRepository.DeletePet(_editPetId) Then
                MessageBox.Show("Pet removed successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
                If mainForm IsNot Nothing Then
                    mainForm.ShowPets()
                End If
            Else
                MessageBox.Show("Failed to remove pet.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            ' Basic Validation
            If txtPetName.Text = "e.g. Luna" OrElse String.IsNullOrWhiteSpace(txtPetName.Text) Then
                MessageBox.Show("Please enter a pet name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Insert Owner first if this isn't a logged-in owner
            Dim ownerId As Integer = Program.CurrentUserId
            
            If _editPetId > 0 Then
                Dim existingPet = PetRepository.GetPetById(_editPetId)
                If existingPet IsNot Nothing Then
                    ownerId = existingPet.OwnerID
                End If
            ElseIf Program.CurrentUserRole <> "Owner" OrElse ownerId = 0 Then
                ' The veterinarian is adding a new pet and owner
                Dim oName = If(txtOwnerName.Text = "e.g. Robert Smith", "Unknown Owner", txtOwnerName.Text)
                Dim oPhone = If(txtOwnerPhone.Text = "+1 (555) 000-0000", "555-0000", txtOwnerPhone.Text)
                Dim oEmail = If(txtOwnerEmail.Text = "owner@example.com", "", txtOwnerEmail.Text)
                ownerId = OwnerRepository.AddOwner(oName, oPhone, oEmail)
            End If

            ' Parse Weight and DOB
            Dim w As Double = 0
            Double.TryParse(txtWeight.Text, w)

            Dim dob As DateTime = DateTime.Now
            DateTime.TryParse(txtDateOfBirth.Text, dob)

            Dim newPet As New Pet With {
                .PetID = If(_editPetId > 0, _editPetId, 0),
                .OwnerID = ownerId,
                .PetName = txtPetName.Text,
                .Species = selectedSpecies,
                .Breed = If(txtBreed.Text = "e.g. Golden Retriever", "Unknown", txtBreed.Text),
                .Gender = selectedGender,
                .DateOfBirth = dob,
                .Weight = w,
                .ImagePath = _uploadedImagePath,
                .AddedByVetID = If(Program.CurrentUserRole = "Veterinarian", Program.CurrentUserId, 1)
            }

            Dim success As Boolean = False
            If _editPetId > 0 Then
                success = PetRepository.UpdatePet(newPet)
            Else
                success = PetRepository.AddPet(newPet)
            End If

            If success Then
                MessageBox.Show("Pet record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
                If mainForm IsNot Nothing Then
                    If _editPetId > 0 Then
                        mainForm.ShowPetProfile(_editPetId)
                    Else
                        mainForm.ShowPets()
                    End If
                End If
            Else
                MessageBox.Show("Failed to save the pet to the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
