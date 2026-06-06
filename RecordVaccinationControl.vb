Imports System.Drawing
Imports System.Windows.Forms

Public Class RecordVaccinationControl
    Inherits UserControl

    Private pnlIdentity As RoundedPanel
    Private pnlMedical As RoundedPanel
    Private txtNotes As TextBox
    Private btnCancel As Button
    Private btnSave As RoundedButton

    Private txtSearch As TextBox
    Private lblPetName As Label
    Private lblPetBreed As Label
    Private lblOwnerName As Label
    Private lblContactInfo As Label
    Private picPet As CircularPictureBox

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.AutoScroll = True
        Me.Dock = DockStyle.Fill

        ' Header
        Dim lblBreadcrumb = New Label()
        lblBreadcrumb.Text = "PET REGISTRY > PET PROFILE > VACCINATION RECORD"
        lblBreadcrumb.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblBreadcrumb.ForeColor = Color.DimGray
        lblBreadcrumb.Location = New Point(30, 20)
        lblBreadcrumb.AutoSize = True
        Me.Controls.Add(lblBreadcrumb)

        Dim lblTitle = New Label()
        lblTitle.Text = "Record New Vaccination"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 20, 20)
        lblTitle.Location = New Point(25, 40)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        Dim lblSubtitle = New Label()
        lblSubtitle.Text = "Update a pet's immunization history with professional precision."
        lblSubtitle.Font = New Font("Segoe UI", 10)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(30, 90)
        lblSubtitle.AutoSize = True
        Me.Controls.Add(lblSubtitle)

        ' Left Panel: Identity
        pnlIdentity = New RoundedPanel()
        pnlIdentity.BackColor = Color.White
        pnlIdentity.Size = New Size(300, 520)
        pnlIdentity.Location = New Point(30, 140)
        pnlIdentity.CornerRadius = 15
        pnlIdentity.BorderSize = 1
        pnlIdentity.BorderColor = Color.FromArgb(220, 220, 220)
        Me.Controls.Add(pnlIdentity)

        Dim lblIdentityTitle = New Label()
        lblIdentityTitle.Text = "Identity"
        lblIdentityTitle.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblIdentityTitle.Location = New Point(20, 20)
        lblIdentityTitle.AutoSize = True
        pnlIdentity.Controls.Add(lblIdentityTitle)

        Dim lblSearch = New Label()
        lblSearch.Text = "PET ID / SEARCH"
        lblSearch.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblSearch.ForeColor = Color.DimGray
        lblSearch.Location = New Point(20, 70)
        lblSearch.AutoSize = True
        pnlIdentity.Controls.Add(lblSearch)

        txtSearch = New TextBox()
        txtSearch.Text = "#VT-0002"
        txtSearch.Font = New Font("Segoe UI", 10)
        txtSearch.Location = New Point(20, 95)
        txtSearch.Size = New Size(260, 25)
        
        AddHandler txtSearch.KeyDown, Sub(s, e)
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                SearchPet()
            End If
        End Sub
        pnlIdentity.Controls.Add(txtSearch)

        Dim pnlPetInfo = New RoundedPanel()
        pnlPetInfo.BackColor = Color.White
        pnlPetInfo.Size = New Size(260, 80)
        pnlPetInfo.Location = New Point(20, 140)
        pnlPetInfo.CornerRadius = 10
        pnlPetInfo.BorderSize = 1
        pnlPetInfo.BorderColor = Color.FromArgb(220, 220, 220)
        pnlIdentity.Controls.Add(pnlPetInfo)

        picPet = New CircularPictureBox()
        picPet.BackColor = Color.LightGray
        picPet.Size = New Size(50, 50)
        picPet.Location = New Point(15, 15)
        pnlPetInfo.Controls.Add(picPet)

        lblPetName = New Label()
        lblPetName.Text = "Luna"
        lblPetName.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblPetName.Location = New Point(75, 15)
        lblPetName.AutoSize = True
        pnlPetInfo.Controls.Add(lblPetName)

        lblPetBreed = New Label()
        lblPetBreed.Text = "Golden Retriever • Canine"
        lblPetBreed.Font = New Font("Segoe UI", 9)
        lblPetBreed.ForeColor = Color.DimGray
        lblPetBreed.Location = New Point(78, 45)
        lblPetBreed.AutoSize = True
        pnlPetInfo.Controls.Add(lblPetBreed)

        Dim lblOwnerLabel = New Label()
        lblOwnerLabel.Text = "OWNER"
        lblOwnerLabel.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblOwnerLabel.ForeColor = Color.DimGray
        lblOwnerLabel.Location = New Point(20, 240)
        lblOwnerLabel.AutoSize = True
        pnlIdentity.Controls.Add(lblOwnerLabel)

        lblOwnerName = New Label()
        lblOwnerName.Text = "Sarah Jenkins"
        lblOwnerName.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblOwnerName.Location = New Point(20, 260)
        lblOwnerName.AutoSize = True
        pnlIdentity.Controls.Add(lblOwnerName)

        Dim lblContactLabel = New Label()
        lblContactLabel.Text = "CONTACT"
        lblContactLabel.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblContactLabel.ForeColor = Color.DimGray
        lblContactLabel.Location = New Point(20, 290)
        lblContactLabel.AutoSize = True
        pnlIdentity.Controls.Add(lblContactLabel)

        lblContactInfo = New Label()
        lblContactInfo.Text = "(555) 012-3456" & vbCrLf & "s.jenkins@example.com"
        lblContactInfo.Font = New Font("Segoe UI", 9)
        lblContactInfo.ForeColor = Color.DimGray
        lblContactInfo.Location = New Point(20, 310)
        lblContactInfo.AutoSize = True
        pnlIdentity.Controls.Add(lblContactInfo)

        Dim pnlReminder = New RoundedPanel()
        pnlReminder.Name = "pnlReminder"
        pnlReminder.BackColor = Color.FromArgb(235, 245, 240)
        pnlReminder.Size = New Size(260, 100)
        pnlReminder.Location = New Point(20, 390)
        pnlReminder.CornerRadius = 10
        pnlReminder.BorderSize = 1
        pnlReminder.BorderColor = Color.FromArgb(180, 210, 190)
        pnlIdentity.Controls.Add(pnlReminder)

        Dim lblReminder = New Label()
        lblReminder.Text = "Reminder" & vbCrLf & "Ensure the batch number is verified against the physical vial before saving the record."
        lblReminder.Font = New Font("Segoe UI", 9)
        lblReminder.ForeColor = Color.FromArgb(20, 80, 50)
        lblReminder.Location = New Point(15, 15)
        lblReminder.Size = New Size(230, 80)
        pnlReminder.Controls.Add(lblReminder)

        ' Right Panel: Medical Specifics
        pnlMedical = New RoundedPanel()
        pnlMedical.BackColor = Color.White
        pnlMedical.Size = New Size(650, 520)
        pnlMedical.Location = New Point(350, 140)
        pnlMedical.CornerRadius = 15
        pnlMedical.BorderSize = 1
        pnlMedical.BorderColor = Color.FromArgb(220, 220, 220)
        Me.Controls.Add(pnlMedical)

        Dim lblMedTitle = New Label()
        lblMedTitle.Text = "Medical Specifics"
        lblMedTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblMedTitle.Location = New Point(60, 25)
        lblMedTitle.AutoSize = True
        pnlMedical.Controls.Add(lblMedTitle)

        Dim picIcon = New RoundedPanel()
        picIcon.BackColor = Color.FromArgb(160, 240, 200)
        picIcon.Size = New Size(30, 30)
        picIcon.Location = New Point(20, 25)
        picIcon.CornerRadius = 8
        pnlMedical.Controls.Add(picIcon)

        ' Form Fields
        CreateFormField(pnlMedical, "VACCINE TYPE", "Rabies (3-Year)", 20, 80, 300, True, False)
        CreateFormField(pnlMedical, "ADMINISTRATION DATE", "06/05/2026", 340, 80, 290, False, True)

        CreateFormField(pnlMedical, "MANUFACTURER", "e.g. Zoetis, Boehringer Ingelhei", 20, 150, 300, False, False)
        CreateFormField(pnlMedical, "NEXT DUE DATE", "mm/dd/yyyy", 340, 150, 290, False, True)

        CreateFormField(pnlMedical, "BATCH / LOT NUMBER", "BN-9920-XJ", 20, 220, 300, False, False)
        CreateFormField(pnlMedical, "ASSIGNED DOCTOR", "", 340, 220, 290, True, True)
        Dim cmbDoctor = CType(pnlMedical.Controls("cmb_ASSIGNEDDOCTOR_Right"), ComboBox)
        If cmbDoctor IsNot Nothing Then
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList
            Dim vets = AuthRepository.GetAllVeterinarians()
            cmbDoctor.DataSource = New BindingSource(vets, Nothing)
            cmbDoctor.DisplayMember = "Value"
            cmbDoctor.ValueMember = "Key"
        End If

        Dim lblNotes = New Label()
        lblNotes.Text = "CLINICAL OBSERVATIONS & NOTES"
        lblNotes.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblNotes.ForeColor = Color.DimGray
        lblNotes.Location = New Point(20, 290)
        lblNotes.AutoSize = True
        pnlMedical.Controls.Add(lblNotes)

        txtNotes = New TextBox()
        txtNotes.Name = "txtNotes"
        txtNotes.Multiline = True
        txtNotes.Text = "Note any adverse reactions, weight at time of administration, or follow-up instructions..."
        txtNotes.Font = New Font("Segoe UI", 10)
        txtNotes.ForeColor = Color.Gray
        txtNotes.Location = New Point(20, 315)
        txtNotes.Size = New Size(610, 100)
        pnlMedical.Controls.Add(txtNotes)

        btnCancel = New Button()
        btnCancel.Text = "Cancel"
        btnCancel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.Size = New Size(100, 40)
        btnCancel.Location = New Point(380, 450)
        btnCancel.Cursor = Cursors.Hand
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
        pnlMedical.Controls.Add(btnCancel)

        btnSave = New RoundedButton()
        btnSave.Text = "💾 Save Record"
        btnSave.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSave.BackColor = Color.FromArgb(20, 80, 50)
        btnSave.ForeColor = Color.White
        btnSave.Size = New Size(140, 40)
        btnSave.Location = New Point(490, 450)
        btnSave.CornerRadius = 10
        AddHandler btnSave.Click, AddressOf btnSave_Click
        pnlMedical.Controls.Add(btnSave)

        Dim spacer = New Label()
        spacer.Location = New Point(30, 700)
        spacer.Height = 50
        Me.Controls.Add(spacer)
    End Sub

    Private Sub CreateFormField(parent As Control, labelStr As String, valStr As String, x As Integer, y As Integer, width As Integer, isCombo As Boolean, isRight As Boolean)
        Dim lbl = New Label()
        lbl.Text = labelStr
        lbl.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lbl.ForeColor = Color.DimGray
        lbl.Location = New Point(x, y)
        lbl.AutoSize = True
        If isRight Then lbl.Name = "lbl_" & labelStr.Replace(" ", "").Replace("/", "") & "_Right"
        parent.Controls.Add(lbl)

        If isCombo Then
            Dim cmb = New ComboBox()
            cmb.Text = valStr
            cmb.Font = New Font("Segoe UI", 10)
            cmb.Location = New Point(x, y + 25)
            cmb.Size = New Size(width, 25)
            If isRight Then cmb.Name = "cmb_" & labelStr.Replace(" ", "").Replace("/", "") & "_Right" Else cmb.Name = "cmb_" & labelStr.Replace(" ", "").Replace("/", "")
            parent.Controls.Add(cmb)
        Else
            Dim txt = New TextBox()
            txt.Text = valStr
            txt.Font = New Font("Segoe UI", 10)
            txt.Location = New Point(x, y + 25)
            txt.Size = New Size(width, 25)
            If isRight Then txt.Name = "txt_" & labelStr.Replace(" ", "").Replace("/", "") & "_Right" Else txt.Name = "txt_" & labelStr.Replace(" ", "").Replace("/", "")
            parent.Controls.Add(txt)
        End If
    End Sub

    Private Sub SearchPet()
        Dim id = AuthRepository.ExtractId(txtSearch.Text)
        If id <= 0 Then
            MessageBox.Show("Please enter a valid Pet ID.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim pet = PetRepository.GetPetById(id)
        If pet Is Nothing Then
            MessageBox.Show("Please add the pet first.", "Pet Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            
            lblPetName.Text = "Unknown"
            lblPetBreed.Text = "Unknown"
            lblOwnerName.Text = "Unknown"
            lblContactInfo.Text = "Unknown"
        Else
            lblPetName.Text = pet.PetName
            lblPetBreed.Text = pet.Breed & " • " & pet.Species
            
            lblOwnerName.Text = OwnerRepository.GetOwnerById(pet.OwnerID)
            lblContactInfo.Text = "Contact info on file"
            
            Dim cmbDoctor = CType(pnlMedical.Controls("cmb_ASSIGNEDDOCTOR_Right"), ComboBox)
            If cmbDoctor IsNot Nothing Then
                cmbDoctor.SelectedValue = pet.AddedByVetID
            End If
            
            Dim imgPath As String = pet.ImagePath
            Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\.gemini\antigravity-ide\brain\2e9de07f-c320-4294-8755-77e5abae055d\"
            If String.IsNullOrEmpty(imgPath) OrElse Not System.IO.File.Exists(imgPath) Then
                If pet.Species = "Cat" Then
                    imgPath = appData & "pet_cat_tabby_1780688474709.png"
                ElseIf pet.Species = "Bird" Then
                    imgPath = appData & "pet_bird_parrot_1780688486631.png"
                ElseIf pet.Species = "Cow" Then
                    imgPath = appData & "pet_cow_dairy_1780688534996.png"
                Else
                    imgPath = appData & "pet_dog_golden_1780688463577.png"
                End If
            End If
            
            If System.IO.File.Exists(imgPath) Then
                Try
                    picPet.Image = Image.FromFile(imgPath)
                    picPet.SizeMode = PictureBoxSizeMode.Zoom
                Catch
                End Try
            End If
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs)
        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowVaccination()
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Dim id = AuthRepository.ExtractId(txtSearch.Text)
        If id <= 0 Then
            MessageBox.Show("Please select a valid pet first.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim cmbType = CType(pnlMedical.Controls("cmb_VACCINETYPE"), ComboBox)
        Dim txtAdminDate = CType(pnlMedical.Controls("txt_ADMINISTRATIONDATE_Right"), TextBox)
        Dim txtDueDate = CType(pnlMedical.Controls("txt_NEXTDUEDATE_Right"), TextBox)
        
        Dim adminDate As DateTime
        Dim dueDate As DateTime
        
        If Not DateTime.TryParse(txtAdminDate.Text, adminDate) Then
            adminDate = DateTime.Now
        End If
        If Not DateTime.TryParse(txtDueDate.Text, dueDate) Then
            dueDate = DateTime.Now.AddYears(1)
        End If
        
        Dim vetId As Integer = 1
        Dim cmbDoctor = CType(pnlMedical.Controls("cmb_ASSIGNEDDOCTOR_Right"), ComboBox)
        If cmbDoctor IsNot Nothing AndAlso cmbDoctor.SelectedValue IsNot Nothing Then
            vetId = Convert.ToInt32(cmbDoctor.SelectedValue)
        End If
        
        VaccinationRepository.AddVaccination(id, vetId, cmbType.Text, adminDate, dueDate)

        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowVaccination()
        End If
    End Sub

    Private Sub RecordVaccinationControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If pnlMedical Is Nothing Then Return
        
        Dim mainW = Me.Width - 60
        Dim mainH = Me.Height - 160
        If mainH < 520 Then mainH = 520
        
        ' Identity stays 300 wide. Medical takes the rest.
        Dim medW = mainW - 300 - 20
        If medW < 500 Then medW = 500
        
        pnlIdentity.Height = mainH
        pnlMedical.Width = medW
        pnlMedical.Height = mainH
        
        ' Move Reminder in Identity Panel to bottom
        Dim reminderPnl = pnlIdentity.Controls("pnlReminder")
        If reminderPnl IsNot Nothing Then
            reminderPnl.Location = New Point(20, mainH - reminderPnl.Height - 20)
        End If
        
        ' Adjust inside pnlMedical:
        Dim halfW As Integer = (medW - 60) \ 2
        Dim rightX As Integer = 20 + halfW + 20
        
        For Each ctrl As Control In pnlMedical.Controls
            If TypeOf ctrl Is TextBox OrElse TypeOf ctrl Is ComboBox Then
                If ctrl.Name <> "txtNotes" Then
                    ctrl.Width = halfW
                    If ctrl.Name.EndsWith("_Right") Then
                        ctrl.Left = rightX
                    End If
                End If
            ElseIf TypeOf ctrl Is Label Then
                If ctrl.Name.EndsWith("_Right") Then
                    ctrl.Left = rightX
                End If
            End If
        Next
        
        txtNotes.Width = medW - 40
        txtNotes.Height = mainH - 315 - 80
        
        btnSave.Location = New Point(medW - btnSave.Width - 20, mainH - btnSave.Height - 20)
        btnCancel.Location = New Point(btnSave.Left - btnCancel.Width - 10, btnSave.Top)
    End Sub

End Class
