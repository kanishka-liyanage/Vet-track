Public Class PetProfileControl

    Private Sub PetProfileControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Setup DataGridView for Vaccinations
        dgvVaccinations.Columns.Add("Vaccine", "VACCINE NAME")
        dgvVaccinations.Columns.Add("Date", "DATE")
        dgvVaccinations.Columns.Add("Due", "NEXT DUE")
        dgvVaccinations.Columns.Add("Vet", "VET")
        
        dgvVaccinations.Rows.Add("Rabies (3yr)", "Jan 12, 2024", "Jan 12, 2027", "Dr. Fernando")
        dgvVaccinations.Rows.Add("FVRCP Booster", "Oct 05, 2023", "Oct 05, 2024", "Dr. Bandara")
        dgvVaccinations.Rows.Add("FeLV", "Aug 20, 2024", "Aug 20, 2025", "Dr. Fernando")
        
        dgvVaccinations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvVaccinations.RowHeadersVisible = False
        dgvVaccinations.AllowUserToAddRows = False
        dgvVaccinations.ReadOnly = True
        dgvVaccinations.BackgroundColor = Color.White
        dgvVaccinations.GridColor = Color.WhiteSmoke
        
        ' Setup fake visit log
        Dim lblVisit1 As New Label()
        lblVisit1.Text = "AUG 20, 2024" & vbCrLf & "Annual Wellness Checkup" & vbCrLf & "Treatment: Deworming, Weight verification." & vbCrLf & "Notes: Luna is in excellent health."
        lblVisit1.AutoSize = True
        lblVisit1.Font = New Font("Segoe UI", 10.0!)
        lblVisit1.Margin = New Padding(10, 10, 10, 20)
        flpVisits.Controls.Add(lblVisit1)
        
        ' Setup allergy badges
        Dim lblPoultry As New Label()
        lblPoultry.Text = "Poultry"
        lblPoultry.BackColor = Color.MistyRose
        lblPoultry.ForeColor = Color.DarkRed
        lblPoultry.AutoSize = True
        lblPoultry.Padding = New Padding(5)
        lblPoultry.Margin = New Padding(0, 0, 10, 0)
        
        Dim lblDairy As New Label()
        lblDairy.Text = "Dairy"
        lblDairy.BackColor = Color.MistyRose
        lblDairy.ForeColor = Color.DarkRed
        lblDairy.AutoSize = True
        lblDairy.Padding = New Padding(5)
        lblDairy.Margin = New Padding(0, 0, 10, 0)
        
        Dim lblDust As New Label()
        lblDust.Text = "Dust Mites (Suspected)"
        lblDust.BackColor = Color.WhiteSmoke
        lblDust.ForeColor = Color.DimGray
        lblDust.AutoSize = True
        lblDust.Padding = New Padding(5)
        
        flpAllergyBadges.Controls.Add(lblPoultry)
        flpAllergyBadges.Controls.Add(lblDairy)
        flpAllergyBadges.Controls.Add(lblDust)
        
        ' Handled dynamically by Resize event
    End Sub

    Private Sub PetProfileControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If pnlHeader Is Nothing Then Return
        
        Dim gap As Integer = 20
        Dim rightPanelWidth As Integer = 350
        
        pnlHeader.Width = Me.Width - 60
        btnExport.Location = New Point(pnlHeader.Width - btnExport.Width - 20, 20)
        btnEdit.Location = New Point(pnlHeader.Width - btnEdit.Width - 20, btnExport.Bottom + 10)
        
        pnlAllergies.Width = rightPanelWidth
        pnlAllergies.Height = 250
        pnlAllergies.Location = New Point(Me.Width - pnlAllergies.Width - 30, Me.Height - pnlAllergies.Height - 30)
        lblAllergiesWarning.Location = New Point(pnlAllergies.Width - 40, 15)
        
        pnlWeight.Width = rightPanelWidth
        pnlWeight.Location = New Point(Me.Width - pnlWeight.Width - 30, pnlHeader.Bottom + gap)
        pnlWeight.Height = pnlAllergies.Top - gap - pnlWeight.Top
        
        pnlVisits.Height = 250
        pnlVisits.Location = New Point(30, Me.Height - pnlVisits.Height - 30)
        pnlVisits.Width = pnlAllergies.Left - gap - 30
        
        pnlVaccination.Location = New Point(30, pnlHeader.Bottom + gap)
        pnlVaccination.Width = pnlWeight.Left - gap - 30
        pnlVaccination.Height = pnlVisits.Top - gap - pnlVaccination.Top
        
        dgvVaccinations.Size = New Size(pnlVaccination.Width - 40, pnlVaccination.Height - 80)
        btnRecordVac.Location = New Point(pnlVaccination.Width - btnRecordVac.Width - 20, 20)
        
        flpVisits.Size = New Size(pnlVisits.Width - 40, pnlVisits.Height - 80)
        btnLogVisit.Location = New Point(pnlVisits.Width - btnLogVisit.Width - 20, 20)
    End Sub

    Private _currentPetId As Integer

    Public Sub LoadPetProfile(petId As Integer)
        _currentPetId = petId
        
        If Program.CurrentUserRole = "Owner" Then
            If btnEdit IsNot Nothing Then btnEdit.Visible = False
            If btnRecordVac IsNot Nothing Then btnRecordVac.Visible = False
            If btnLogVisit IsNot Nothing Then btnLogVisit.Visible = False
        End If
        
        Dim pet = PetRepository.GetPetById(petId)
        If pet Is Nothing Then Return

        lblName.Text = pet.PetName
        lblSpeciesBreedValue.Text = pet.Species & " • " & pet.Breed
        
        Dim age As Integer = DateTime.Now.Year - pet.DateOfBirth.Year
        If DateTime.Now.DayOfYear < pet.DateOfBirth.DayOfYear Then age -= 1
        If age < 0 Then age = 0
        
        lblAgeSexValue.Text = age.ToString() & " Years • " & pet.Gender
        
        Dim ownerName = OwnerRepository.GetOwnerById(pet.OwnerID)
        lblOwnerValue.Text = ownerName
        
        lblIDValue.Text = "#VT-" & pet.PetID.ToString("D4")
        lblWeightValue.Text = pet.Weight.ToString("0.0") & " kg"
        
        ' Optionally, reset status or allergies based on actual data if available
        lblStatus.Text = "HEALTHY"
        lblStatus.BackColor = Color.FromArgb(160, 240, 200)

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
                picPet.Image = System.Drawing.Image.FromFile(imgPath)
                picPet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Catch
            End Try
        End If
    End Sub

    ' Weight logic can go here later

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim mainForm As Form1 = TryCast(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowEditPet(_currentPetId)
        End If
    End Sub

End Class
