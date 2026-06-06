<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PetProfileControl
    Inherits System.Windows.Forms.UserControl

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    Private Sub InitializeComponent()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.picPet = New System.Windows.Forms.PictureBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblSpeciesBreedLabel = New System.Windows.Forms.Label()
        Me.lblSpeciesBreedValue = New System.Windows.Forms.Label()
        Me.lblAgeSexLabel = New System.Windows.Forms.Label()
        Me.lblAgeSexValue = New System.Windows.Forms.Label()
        Me.lblOwnerLabel = New System.Windows.Forms.Label()
        Me.lblOwnerValue = New System.Windows.Forms.Label()
        Me.lblIDLabel = New System.Windows.Forms.Label()
        Me.lblIDValue = New System.Windows.Forms.Label()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        
        Me.pnlVaccination = New System.Windows.Forms.Panel()
        Me.lblVacTitle = New System.Windows.Forms.Label()
        Me.btnRecordVac = New System.Windows.Forms.Button()
        Me.dgvVaccinations = New System.Windows.Forms.DataGridView()
        
        Me.pnlVisits = New System.Windows.Forms.Panel()
        Me.lblVisitsTitle = New System.Windows.Forms.Label()
        Me.btnLogVisit = New System.Windows.Forms.Button()
        Me.flpVisits = New System.Windows.Forms.FlowLayoutPanel()
        
        Me.pnlWeight = New System.Windows.Forms.Panel()
        Me.lblWeightTitle = New System.Windows.Forms.Label()
        Me.lblWeightValue = New System.Windows.Forms.Label()
        Me.lblWeightDate = New System.Windows.Forms.Label()
        
        Me.pnlAllergies = New System.Windows.Forms.Panel()
        Me.lblAllergiesTitle = New System.Windows.Forms.Label()
        Me.lblAllergiesWarning = New System.Windows.Forms.Label()
        Me.flpAllergyBadges = New System.Windows.Forms.FlowLayoutPanel()
        Me.lblAllergiesDesc = New System.Windows.Forms.Label()
        
        Me.pnlHeader.SuspendLayout()
        CType(Me.picPet, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlVaccination.SuspendLayout()
        CType(Me.dgvVaccinations, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlVisits.SuspendLayout()
        Me.pnlWeight.SuspendLayout()
        Me.pnlAllergies.SuspendLayout()
        Me.SuspendLayout()
        
        ' pnlHeader
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Location = New System.Drawing.Point(30, 20)
        Me.pnlHeader.Size = New System.Drawing.Size(850, 200)
        Me.pnlHeader.Controls.Add(Me.btnEdit)
        Me.pnlHeader.Controls.Add(Me.btnExport)
        Me.pnlHeader.Controls.Add(Me.lblIDValue)
        Me.pnlHeader.Controls.Add(Me.lblIDLabel)
        Me.pnlHeader.Controls.Add(Me.lblOwnerValue)
        Me.pnlHeader.Controls.Add(Me.lblOwnerLabel)
        Me.pnlHeader.Controls.Add(Me.lblAgeSexValue)
        Me.pnlHeader.Controls.Add(Me.lblAgeSexLabel)
        Me.pnlHeader.Controls.Add(Me.lblSpeciesBreedValue)
        Me.pnlHeader.Controls.Add(Me.lblSpeciesBreedLabel)
        Me.pnlHeader.Controls.Add(Me.lblStatus)
        Me.pnlHeader.Controls.Add(Me.lblName)
        Me.pnlHeader.Controls.Add(Me.picPet)

        ' picPet
        Me.picPet.BackColor = System.Drawing.Color.LightGray
        Me.picPet.Location = New System.Drawing.Point(20, 20)
        Me.picPet.Size = New System.Drawing.Size(160, 160)
        
        ' lblName
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblName.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.lblName.Location = New System.Drawing.Point(200, 20)
        Me.lblName.Text = "Luna"
        
        ' lblStatus
        Me.lblStatus.AutoSize = True
        Me.lblStatus.BackColor = System.Drawing.Color.FromArgb(160, 240, 200)
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(320, 35)
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(5)
        Me.lblStatus.Text = "HEALTHY"
        
        Dim lblTitleFont As New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Dim lblValueFont As New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        
        ' Species Breed
        Me.lblSpeciesBreedLabel.AutoSize = True
        Me.lblSpeciesBreedLabel.Font = lblTitleFont
        Me.lblSpeciesBreedLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblSpeciesBreedLabel.Location = New System.Drawing.Point(205, 90)
        Me.lblSpeciesBreedLabel.Text = "SPECIES / BREED"
        
        Me.lblSpeciesBreedValue.AutoSize = True
        Me.lblSpeciesBreedValue.Font = lblValueFont
        Me.lblSpeciesBreedValue.Location = New System.Drawing.Point(205, 110)
        Me.lblSpeciesBreedValue.Text = "Feline • Persian Cat"
        
        ' Age Sex
        Me.lblAgeSexLabel.AutoSize = True
        Me.lblAgeSexLabel.Font = lblTitleFont
        Me.lblAgeSexLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblAgeSexLabel.Location = New System.Drawing.Point(405, 90)
        Me.lblAgeSexLabel.Text = "AGE / SEX"
        
        Me.lblAgeSexValue.AutoSize = True
        Me.lblAgeSexValue.Font = lblValueFont
        Me.lblAgeSexValue.Location = New System.Drawing.Point(405, 110)
        Me.lblAgeSexValue.Text = "3 Years • Female"
        
        ' Owner
        Me.lblOwnerLabel.AutoSize = True
        Me.lblOwnerLabel.Font = lblTitleFont
        Me.lblOwnerLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblOwnerLabel.Location = New System.Drawing.Point(205, 150)
        Me.lblOwnerLabel.Text = "OWNER"
        
        Me.lblOwnerValue.AutoSize = True
        Me.lblOwnerValue.Font = lblValueFont
        Me.lblOwnerValue.Location = New System.Drawing.Point(205, 170)
        Me.lblOwnerValue.Text = "Eleanor Vance"
        
        ' ID Microchip
        Me.lblIDLabel.AutoSize = True
        Me.lblIDLabel.Font = lblTitleFont
        Me.lblIDLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblIDLabel.Location = New System.Drawing.Point(405, 150)
        Me.lblIDLabel.Text = "ID / MICROCHIP"
        
        Me.lblIDValue.AutoSize = True
        Me.lblIDValue.Font = lblValueFont
        Me.lblIDValue.Location = New System.Drawing.Point(405, 170)
        Me.lblIDValue.Text = "#VT-9921-X"
        
        ' Buttons
        Me.btnExport.BackColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnExport.FlatAppearance.BorderSize = 0
        Me.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnExport.ForeColor = System.Drawing.Color.White
        Me.btnExport.Location = New System.Drawing.Point(620, 60)
        Me.btnExport.Size = New System.Drawing.Size(200, 40)
        Me.btnExport.Text = "🖨️ Export Health Report"
        
        Me.btnEdit.BackColor = System.Drawing.Color.White
        Me.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnEdit.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnEdit.Location = New System.Drawing.Point(620, 110)
        Me.btnEdit.Size = New System.Drawing.Size(200, 40)
        Me.btnEdit.Text = "Edit Profile"
        
        ' pnlVaccination
        Me.pnlVaccination.BackColor = System.Drawing.Color.White
        Me.pnlVaccination.Location = New System.Drawing.Point(30, 240)
        Me.pnlVaccination.Size = New System.Drawing.Size(530, 250)
        Me.pnlVaccination.Controls.Add(Me.dgvVaccinations)
        Me.pnlVaccination.Controls.Add(Me.btnRecordVac)
        Me.pnlVaccination.Controls.Add(Me.lblVacTitle)
        
        Me.lblVacTitle.AutoSize = True
        Me.lblVacTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblVacTitle.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.lblVacTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblVacTitle.Text = "💉 Vaccination History"
        
        Me.btnRecordVac.FlatAppearance.BorderSize = 0
        Me.btnRecordVac.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRecordVac.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnRecordVac.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnRecordVac.Location = New System.Drawing.Point(390, 20)
        Me.btnRecordVac.Size = New System.Drawing.Size(120, 30)
        Me.btnRecordVac.Text = "⊕ Record New"
        
        Me.dgvVaccinations.Location = New System.Drawing.Point(20, 60)
        Me.dgvVaccinations.Size = New System.Drawing.Size(490, 170)
        Me.dgvVaccinations.BackgroundColor = System.Drawing.Color.White
        Me.dgvVaccinations.BorderStyle = System.Windows.Forms.BorderStyle.None
        
        ' pnlVisits
        Me.pnlVisits.BackColor = System.Drawing.Color.White
        Me.pnlVisits.Location = New System.Drawing.Point(30, 510)
        Me.pnlVisits.Size = New System.Drawing.Size(530, 250)
        Me.pnlVisits.Controls.Add(Me.flpVisits)
        Me.pnlVisits.Controls.Add(Me.btnLogVisit)
        Me.pnlVisits.Controls.Add(Me.lblVisitsTitle)
        
        Me.lblVisitsTitle.AutoSize = True
        Me.lblVisitsTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblVisitsTitle.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.lblVisitsTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblVisitsTitle.Text = "📅 Medical Visits"
        
        Me.btnLogVisit.FlatAppearance.BorderSize = 0
        Me.btnLogVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogVisit.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnLogVisit.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnLogVisit.Location = New System.Drawing.Point(390, 20)
        Me.btnLogVisit.Size = New System.Drawing.Size(120, 30)
        Me.btnLogVisit.Text = "⊕ Log Visit"
        
        Me.flpVisits.Location = New System.Drawing.Point(20, 60)
        Me.flpVisits.Size = New System.Drawing.Size(490, 170)
        Me.flpVisits.AutoScroll = True
        
        ' pnlWeight
        Me.pnlWeight.BackColor = System.Drawing.Color.White
        Me.pnlWeight.Location = New System.Drawing.Point(580, 240)
        Me.pnlWeight.Size = New System.Drawing.Size(300, 250)
        Me.pnlWeight.Controls.Add(Me.lblWeightDate)
        Me.pnlWeight.Controls.Add(Me.lblWeightValue)
        Me.pnlWeight.Controls.Add(Me.lblWeightTitle)
        
        Me.lblWeightTitle.AutoSize = True
        Me.lblWeightTitle.Font = lblTitleFont
        Me.lblWeightTitle.ForeColor = System.Drawing.Color.Gray
        Me.lblWeightTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblWeightTitle.Text = "LATEST WEIGHT"
        
        Me.lblWeightValue.AutoSize = True
        Me.lblWeightValue.Font = New System.Drawing.Font("Segoe UI", 36.0!, System.Drawing.FontStyle.Bold)
        Me.lblWeightValue.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.lblWeightValue.Location = New System.Drawing.Point(20, 60)
        Me.lblWeightValue.Padding = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.lblWeightValue.Text = "4.2 kg"
        
        Me.lblWeightDate.AutoSize = True
        Me.lblWeightDate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblWeightDate.ForeColor = System.Drawing.Color.Gray
        Me.lblWeightDate.Location = New System.Drawing.Point(25, 145)
        Me.lblWeightDate.Text = "Recorded on Sep 15, 2024"
        
        ' pnlAllergies
        Me.pnlAllergies.BackColor = System.Drawing.Color.White
        Me.pnlAllergies.Location = New System.Drawing.Point(580, 510)
        Me.pnlAllergies.Size = New System.Drawing.Size(300, 250)
        Me.pnlAllergies.Controls.Add(Me.lblAllergiesDesc)
        Me.pnlAllergies.Controls.Add(Me.flpAllergyBadges)
        Me.pnlAllergies.Controls.Add(Me.lblAllergiesWarning)
        Me.pnlAllergies.Controls.Add(Me.lblAllergiesTitle)
        
        Me.lblAllergiesTitle.AutoSize = True
        Me.lblAllergiesTitle.Font = lblTitleFont
        Me.lblAllergiesTitle.ForeColor = System.Drawing.Color.Gray
        Me.lblAllergiesTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblAllergiesTitle.Text = "ALLERGIES"
        
        Me.lblAllergiesWarning.AutoSize = True
        Me.lblAllergiesWarning.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblAllergiesWarning.ForeColor = System.Drawing.Color.Red
        Me.lblAllergiesWarning.Location = New System.Drawing.Point(260, 15)
        Me.lblAllergiesWarning.Text = "⚠️"
        
        Me.flpAllergyBadges.Location = New System.Drawing.Point(20, 50)
        Me.flpAllergyBadges.Size = New System.Drawing.Size(260, 80)
        
        Me.lblAllergiesDesc.Location = New System.Drawing.Point(20, 150)
        Me.lblAllergiesDesc.Size = New System.Drawing.Size(260, 80)
        Me.lblAllergiesDesc.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAllergiesDesc.ForeColor = System.Drawing.Color.DimGray
        Me.lblAllergiesDesc.Text = "Sensitive to certain poultry-based dry foods. Strict prescription diet recommended."
        
        ' PetProfileControl
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        Me.Controls.Add(Me.pnlAllergies)
        Me.Controls.Add(Me.pnlWeight)
        Me.Controls.Add(Me.pnlVisits)
        Me.Controls.Add(Me.pnlVaccination)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "PetProfileControl"
        Me.Size = New System.Drawing.Size(900, 800)
        Me.AutoScroll = True
        
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        CType(Me.picPet, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlVaccination.ResumeLayout(False)
        Me.pnlVaccination.PerformLayout()
        CType(Me.dgvVaccinations, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlVisits.ResumeLayout(False)
        Me.pnlVisits.PerformLayout()
        Me.pnlWeight.ResumeLayout(False)
        Me.pnlWeight.PerformLayout()
        Me.pnlAllergies.ResumeLayout(False)
        Me.pnlAllergies.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents picPet As System.Windows.Forms.PictureBox
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblSpeciesBreedLabel As System.Windows.Forms.Label
    Friend WithEvents lblSpeciesBreedValue As System.Windows.Forms.Label
    Friend WithEvents lblAgeSexLabel As System.Windows.Forms.Label
    Friend WithEvents lblAgeSexValue As System.Windows.Forms.Label
    Friend WithEvents lblOwnerLabel As System.Windows.Forms.Label
    Friend WithEvents lblOwnerValue As System.Windows.Forms.Label
    Friend WithEvents lblIDLabel As System.Windows.Forms.Label
    Friend WithEvents lblIDValue As System.Windows.Forms.Label
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    
    Friend WithEvents pnlVaccination As System.Windows.Forms.Panel
    Friend WithEvents lblVacTitle As System.Windows.Forms.Label
    Friend WithEvents btnRecordVac As System.Windows.Forms.Button
    Friend WithEvents dgvVaccinations As System.Windows.Forms.DataGridView
    
    Friend WithEvents pnlVisits As System.Windows.Forms.Panel
    Friend WithEvents lblVisitsTitle As System.Windows.Forms.Label
    Friend WithEvents btnLogVisit As System.Windows.Forms.Button
    Friend WithEvents flpVisits As System.Windows.Forms.FlowLayoutPanel
    
    Friend WithEvents pnlWeight As System.Windows.Forms.Panel
    Friend WithEvents lblWeightTitle As System.Windows.Forms.Label
    Friend WithEvents lblWeightValue As System.Windows.Forms.Label
    Friend WithEvents lblWeightDate As System.Windows.Forms.Label
    
    Friend WithEvents pnlAllergies As System.Windows.Forms.Panel
    Friend WithEvents lblAllergiesTitle As System.Windows.Forms.Label
    Friend WithEvents lblAllergiesWarning As System.Windows.Forms.Label
    Friend WithEvents flpAllergyBadges As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents lblAllergiesDesc As System.Windows.Forms.Label

End Class
