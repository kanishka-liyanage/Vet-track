Imports System.Drawing
Imports System.Windows.Forms

Public Class RecordMedicalVisitControl
    Inherits UserControl

    Private pnlIdentity As RoundedPanel
    Private pnlVisit As RoundedPanel
    Private txtNotes As TextBox
    Private btnCancel As Button
    Private btnSave As RoundedButton

    Private lblPetName As Label
    Private lblPetBreed As Label
    Private lblAgeVal As Label
    Private lblWeightVal As Label
    Private lblBadgeText As Label

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.AutoScroll = True
        Me.Dock = DockStyle.Fill

        ' Header
        Dim lblBreadcrumb = New Label()
        lblBreadcrumb.Text = "Pet Registry > Health Profile > Medical Visit"
        lblBreadcrumb.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblBreadcrumb.ForeColor = Color.DimGray
        lblBreadcrumb.Location = New Point(30, 20)
        lblBreadcrumb.AutoSize = True
        Me.Controls.Add(lblBreadcrumb)

        Dim lblTitle = New Label()
        lblTitle.Text = "Record Medical Visit"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 20, 20)
        lblTitle.Location = New Point(25, 40)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        ' Left Panel: Identity
        pnlIdentity = New RoundedPanel()
        pnlIdentity.BackColor = Color.White
        pnlIdentity.Size = New Size(300, 560)
        pnlIdentity.Location = New Point(30, 100)
        pnlIdentity.CornerRadius = 15
        pnlIdentity.BorderSize = 1
        pnlIdentity.BorderColor = Color.FromArgb(220, 220, 220)
        Me.Controls.Add(pnlIdentity)

        Dim lblVisitIdentity = New Label()
        lblVisitIdentity.Text = "VISIT IDENTITY"
        lblVisitIdentity.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblVisitIdentity.ForeColor = Color.DimGray
        lblVisitIdentity.Location = New Point(20, 20)
        lblVisitIdentity.AutoSize = True
        pnlIdentity.Controls.Add(lblVisitIdentity)

        ' Identity Inputs
        CreateFormField(pnlIdentity, "Pet ID", "#VET-88219", 20, 50, 260, False, False, True)
        CreateFormField(pnlIdentity, "Assigned Doctor", "", 20, 120, 260, True, False, True)
        Dim cmbDoctor = CType(pnlIdentity.Controls("cmb_AssignedDoctor"), ComboBox)
        If cmbDoctor IsNot Nothing Then
            cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList
            Dim vets = AuthRepository.GetAllVeterinarians()
            cmbDoctor.DataSource = New BindingSource(vets, Nothing)
            cmbDoctor.DisplayMember = "Value"
            cmbDoctor.ValueMember = "Key"
        End If
        CreateFormField(pnlIdentity, "Primary Contact (Owner)", "Sarah Jenkins", 20, 190, 260, False, False, True)

        ' Pet Card Panel
        Dim pnlPetCard = New RoundedPanel()
        pnlPetCard.Name = "pnlPetCard"
        pnlPetCard.BackColor = Color.White
        pnlPetCard.Size = New Size(260, 150)
        pnlPetCard.Location = New Point(20, 280)
        pnlPetCard.CornerRadius = 15
        pnlPetCard.BorderSize = 1
        pnlPetCard.BorderColor = Color.FromArgb(220, 220, 220)
        pnlIdentity.Controls.Add(pnlPetCard)

        Dim lblBadge = New RoundedPanel()
        lblBadge.BackColor = Color.FromArgb(40, 120, 80)
        lblBadge.Size = New Size(80, 25)
        lblBadge.Location = New Point(165, 20)
        lblBadge.CornerRadius = 12
        pnlPetCard.Controls.Add(lblBadge)
        lblBadge.BringToFront()

        lblBadgeText = New Label()
        lblBadgeText.Text = "✓ Healthy"
        lblBadgeText.Font = New Font("Segoe UI", 8)
        lblBadgeText.ForeColor = Color.White
        lblBadgeText.Location = New Point(10, 5)
        lblBadgeText.AutoSize = True
        lblBadge.Controls.Add(lblBadgeText)

        lblPetName = New Label()
        lblPetName.Text = "Luna"
        lblPetName.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblPetName.Location = New Point(15, 15)
        lblPetName.AutoSize = True
        lblPetName.Padding = New Padding(0, 0, 0, 5)
        pnlPetCard.Controls.Add(lblPetName)

        lblPetBreed = New Label()
        lblPetBreed.Text = "Golden Retriever • Canine"
        lblPetBreed.Font = New Font("Segoe UI", 9)
        lblPetBreed.ForeColor = Color.DimGray
        lblPetBreed.Location = New Point(18, 55)
        lblPetBreed.AutoSize = True
        pnlPetCard.Controls.Add(lblPetBreed)
        
        Dim divider = New Label()
        divider.BorderStyle = BorderStyle.Fixed3D
        divider.Location = New Point(20, 85)
        divider.Size = New Size(220, 2)
        pnlPetCard.Controls.Add(divider)

        Dim lblAge = New Label()
        lblAge.Text = "Age"
        lblAge.Font = New Font("Segoe UI", 9)
        lblAge.ForeColor = Color.DimGray
        lblAge.Location = New Point(18, 100)
        lblAge.AutoSize = True
        pnlPetCard.Controls.Add(lblAge)

        lblAgeVal = New Label()
        lblAgeVal.Text = "4 Years 2 Months"
        lblAgeVal.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblAgeVal.Location = New Point(120, 100)
        lblAgeVal.AutoSize = True
        pnlPetCard.Controls.Add(lblAgeVal)

        Dim lblWeight = New Label()
        lblWeight.Text = "Weight"
        lblWeight.Font = New Font("Segoe UI", 9)
        lblWeight.ForeColor = Color.DimGray
        lblWeight.Location = New Point(18, 125)
        lblWeight.AutoSize = True
        pnlPetCard.Controls.Add(lblWeight)

        lblWeightVal = New Label()
        lblWeightVal.Text = "28.4 kg"
        lblWeightVal.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblWeightVal.Location = New Point(190, 125)
        lblWeightVal.AutoSize = True
        pnlPetCard.Controls.Add(lblWeightVal)

        ' Right Panel: Visit Specifics
        pnlVisit = New RoundedPanel()
        pnlVisit.BackColor = Color.White
        pnlVisit.Size = New Size(650, 560)
        pnlVisit.Location = New Point(350, 100)
        pnlVisit.CornerRadius = 15
        pnlVisit.BorderSize = 1
        pnlVisit.BorderColor = Color.FromArgb(220, 220, 220)
        Me.Controls.Add(pnlVisit)

        ' Form Fields
        CreateFormField(pnlVisit, "Visit Date", "11/24/2023", 20, 20, 300, False, False, False)
        CreateFormField(pnlVisit, "Medical Status", "Checkup", 340, 20, 290, True, True, False)
        
        Dim cmbStatus = CType(pnlVisit.Controls("cmb_MedicalStatus_Right"), ComboBox)
        If cmbStatus IsNot Nothing Then
            cmbStatus.Items.AddRange(New String() {"Checkup", "Vaccination", "Surgery"})
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbStatus.SelectedIndex = 0
        End If
        
        CreateFormField(pnlVisit, "Next Scheduled Visit", "mm/dd/yyyy", 20, 90, 300, False, False, False)

        ' Vaccine Checkbox Panel
        Dim pnlVaccine = New RoundedPanel()
        pnlVaccine.Name = "pnlVaccine"
        pnlVaccine.BackColor = Color.FromArgb(240, 252, 252)
        pnlVaccine.Size = New Size(610, 80)
        pnlVaccine.Location = New Point(20, 160)
        pnlVaccine.CornerRadius = 10
        pnlVaccine.BorderSize = 1
        pnlVaccine.BorderColor = Color.FromArgb(210, 240, 240)
        pnlVisit.Controls.Add(pnlVaccine)

        Dim chkAdmin = New CheckBox()
        chkAdmin.Name = "chkAdmin"
        chkAdmin.Text = "Administer vaccine during this visit?"
        chkAdmin.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        chkAdmin.Location = New Point(15, 15)
        chkAdmin.AutoSize = True
        pnlVaccine.Controls.Add(chkAdmin)

        Dim lblVaccineSub = New Label()
        lblVaccineSub.Name = "lblVaccineSub"
        lblVaccineSub.Text = "Updating the vaccination schedule automatically triggers a notification for the pet owner via the VetTrack Mobile App."
        lblVaccineSub.Font = New Font("Segoe UI", 9)
        lblVaccineSub.ForeColor = Color.DimGray
        lblVaccineSub.Location = New Point(35, 40)
        lblVaccineSub.Size = New Size(550, 40)
        pnlVaccine.Controls.Add(lblVaccineSub)

        Dim lblNotes = New Label()
        lblNotes.Text = "Clinical Notes"
        lblNotes.Font = New Font("Segoe UI", 9)
        lblNotes.ForeColor = Color.DimGray
        lblNotes.Location = New Point(20, 260)
        lblNotes.AutoSize = True
        pnlVisit.Controls.Add(lblNotes)

        txtNotes = New TextBox()
        txtNotes.Name = "txtNotes"
        txtNotes.Multiline = True
        txtNotes.Text = "Enter detailed observations, symptoms, and prescribed treatments..."
        txtNotes.Font = New Font("Segoe UI", 10)
        txtNotes.ForeColor = Color.Gray
        txtNotes.Location = New Point(20, 280)
        txtNotes.Size = New Size(610, 150)
        pnlVisit.Controls.Add(txtNotes)

        Dim dividerBtn = New Label()
        dividerBtn.Name = "dividerBtn"
        dividerBtn.BorderStyle = BorderStyle.Fixed3D
        dividerBtn.Location = New Point(20, 470)
        dividerBtn.Size = New Size(610, 2)
        pnlVisit.Controls.Add(dividerBtn)

        btnCancel = New Button()
        btnCancel.Text = "CANCEL"
        btnCancel.Font = New Font("Segoe UI", 10)
        btnCancel.ForeColor = Color.DimGray
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.Size = New Size(100, 40)
        btnCancel.Location = New Point(380, 500)
        btnCancel.Cursor = Cursors.Hand
        AddHandler btnCancel.Click, AddressOf btnCancel_Click
        pnlVisit.Controls.Add(btnCancel)

        btnSave = New RoundedButton()
        btnSave.Text = "Save Visit Record"
        btnSave.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSave.BackColor = Color.FromArgb(15, 80, 50)
        btnSave.ForeColor = Color.White
        btnSave.Size = New Size(160, 40)
        btnSave.Location = New Point(470, 500)
        btnSave.CornerRadius = 10
        AddHandler btnSave.Click, AddressOf btnSave_Click
        pnlVisit.Controls.Add(btnSave)

        Dim spacer = New Label()
        spacer.Location = New Point(30, 700)
        spacer.Height = 50
        Me.Controls.Add(spacer)
    End Sub

    Private Sub CreateFormField(parent As Control, labelStr As String, valStr As String, x As Integer, y As Integer, width As Integer, isCombo As Boolean, isRight As Boolean, bgGray As Boolean)
        Dim lbl = New Label()
        lbl.Text = labelStr
        lbl.Font = New Font("Segoe UI", 9)
        lbl.ForeColor = Color.DimGray
        lbl.Location = New Point(x, y)
        lbl.AutoSize = True
        If isRight Then lbl.Name = "lbl_" & labelStr.Replace(" ", "").Replace("/", "") & "_Right" Else lbl.Name = "lbl_" & labelStr.Replace(" ", "").Replace("/", "")
        parent.Controls.Add(lbl)

        If isCombo Then
            Dim cmb = New ComboBox()
            cmb.Text = valStr
            cmb.Font = New Font("Segoe UI", 10)
            cmb.Location = New Point(x, y + 25)
            cmb.Size = New Size(width, 30)
            If bgGray Then cmb.BackColor = Color.FromArgb(240, 240, 240)
            If isRight Then cmb.Name = "cmb_" & labelStr.Replace(" ", "").Replace("/", "") & "_Right" Else cmb.Name = "cmb_" & labelStr.Replace(" ", "").Replace("/", "")
            parent.Controls.Add(cmb)
        Else
            Dim txt = New TextBox()
            txt.Text = valStr
            txt.Font = New Font("Segoe UI", 10)
            txt.Location = New Point(x, y + 25)
            txt.Size = New Size(width, 30)
            If bgGray Then
                txt.BackColor = Color.FromArgb(240, 240, 240)
                txt.BorderStyle = BorderStyle.FixedSingle
            End If
            If isRight Then txt.Name = "txt_" & labelStr.Replace(" ", "").Replace("/", "") & "_Right" Else txt.Name = "txt_" & labelStr.Replace(" ", "").Replace("/", "")
            
            If txt.Name = "txt_PetID" Then
                AddHandler txt.KeyDown, Sub(s, e)
                    If e.KeyCode = Keys.Enter Then
                        e.SuppressKeyPress = True
                        SearchPet()
                    End If
                End Sub
            End If
            
            parent.Controls.Add(txt)
        End If
    End Sub

    Private Sub SearchPet()
        Dim txtPetID = CType(pnlIdentity.Controls("txt_PetID"), TextBox)
        If txtPetID Is Nothing Then Return
        
        Dim id = AuthRepository.ExtractId(txtPetID.Text)
        If id <= 0 Then
            MessageBox.Show("Please enter a valid Pet ID.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim pet = PetRepository.GetPetById(id)
        If pet Is Nothing Then
            MessageBox.Show("Please add the pet first.", "Pet Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information)
            lblPetName.Text = "Unknown"
            lblPetBreed.Text = "Unknown"
            lblAgeVal.Text = "Unknown"
            lblWeightVal.Text = "Unknown"
            lblBadgeText.Text = "?"
        Else
            lblPetName.Text = pet.PetName
            lblPetBreed.Text = pet.Breed & " • " & pet.Species
            
            Dim age = DateTime.Now.Year - pet.DateOfBirth.Year
            If DateTime.Now.DayOfYear < pet.DateOfBirth.DayOfYear Then age -= 1
            If age < 0 Then age = 0
            lblAgeVal.Text = age & " Years"
            
            lblWeightVal.Text = pet.Weight & " kg"
            lblBadgeText.Text = "✓ Found"
            
            Dim txtOwner = CType(pnlIdentity.Controls("txt_PrimaryContact(Owner)"), TextBox)
            If txtOwner IsNot Nothing Then
                txtOwner.Text = OwnerRepository.GetOwnerById(pet.OwnerID)
            End If
            
            Dim cmbDoctor = CType(pnlIdentity.Controls("cmb_AssignedDoctor"), ComboBox)
            If cmbDoctor IsNot Nothing Then
                cmbDoctor.SelectedValue = pet.AddedByVetID
            End If
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs)
        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowMedicalVisits()
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        Dim txtPetID = CType(pnlIdentity.Controls("txt_PetID"), TextBox)
        If txtPetID Is Nothing Then Return
        
        Dim id = AuthRepository.ExtractId(txtPetID.Text)
        If id <= 0 Then
            MessageBox.Show("Please select a valid pet first.", "Invalid ID", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim txtDate = CType(pnlVisit.Controls("txt_VisitDate"), TextBox)
        Dim visitDate As DateTime
        If Not DateTime.TryParse(txtDate.Text, visitDate) Then
            visitDate = DateTime.Now
        End If
        
        Dim cmbStatus = CType(pnlVisit.Controls("cmb_MedicalStatus_Right"), ComboBox)
        Dim treatment = "Checkup"
        If cmbStatus IsNot Nothing Then treatment = cmbStatus.Text
        
        If txtNotes.Text.Length > 0 AndAlso txtNotes.Text <> "Enter detailed observations, symptoms, and prescribed treatments..." Then
            treatment &= " - " & txtNotes.Text
        End If

        Dim vetId As Integer = 1
        Dim cmbDoctor = CType(pnlIdentity.Controls("cmb_AssignedDoctor"), ComboBox)
        If cmbDoctor IsNot Nothing AndAlso cmbDoctor.SelectedValue IsNot Nothing Then
            vetId = Convert.ToInt32(cmbDoctor.SelectedValue)
        End If

        MedicalVisitRepository.AddMedicalVisit(id, vetId, visitDate, treatment)

        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowMedicalVisits()
        End If
    End Sub

    Private Sub RecordMedicalVisitControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If pnlVisit Is Nothing Then Return
        
        Dim mainW = Me.Width - 60
        Dim mainH = Me.Height - 140
        If mainH < 560 Then mainH = 560
        
        ' Identity stays 300 wide. Visit takes the rest.
        Dim medW = mainW - 300 - 20
        If medW < 500 Then medW = 500
        
        pnlIdentity.Height = mainH
        pnlVisit.Width = medW
        pnlVisit.Height = mainH
        
        ' Adjust inside pnlVisit:
        Dim halfW As Integer = (medW - 60) \ 2
        Dim rightX As Integer = 20 + halfW + 20
        
        For Each ctrl As Control In pnlVisit.Controls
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
        
        Dim pnlVaccine = pnlVisit.Controls("pnlVaccine")
        If pnlVaccine IsNot Nothing Then
            pnlVaccine.Width = medW - 40
            Dim lblSub = pnlVaccine.Controls("lblVaccineSub")
            If lblSub IsNot Nothing Then lblSub.Width = pnlVaccine.Width - 50
        End If

        Dim dividerBtn = pnlVisit.Controls("dividerBtn")
        If dividerBtn IsNot Nothing Then
            dividerBtn.Width = medW - 40
            dividerBtn.Location = New Point(20, mainH - btnSave.Height - 50)
        End If

        txtNotes.Width = medW - 40
        txtNotes.Height = mainH - 280 - 100 ' Adjust height to fill space above buttons
        
        btnSave.Location = New Point(medW - btnSave.Width - 20, mainH - btnSave.Height - 20)
        btnCancel.Location = New Point(btnSave.Left - btnCancel.Width - 10, btnSave.Top)
    End Sub

End Class
