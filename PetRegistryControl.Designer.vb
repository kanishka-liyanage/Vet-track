<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PetRegistryControl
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.btnAddNewPet = New System.Windows.Forms.Button()
        Me.pnlFilters = New System.Windows.Forms.Panel()
        Me.lblSpecies = New System.Windows.Forms.Label()
        Me.btnAll = New System.Windows.Forms.Button()
        Me.btnDog = New System.Windows.Forms.Button()
        Me.btnCat = New System.Windows.Forms.Button()
        Me.btnBird = New System.Windows.Forms.Button()
        Me.btnCow = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnHealthy = New System.Windows.Forms.Button()
        Me.btnVaccineDue = New System.Windows.Forms.Button()
        Me.btnAdvancedFilters = New System.Windows.Forms.Button()
        Me.flpPets = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlFilters.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(30, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(201, 45)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Pet Registry"
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblSubtitle.Location = New System.Drawing.Point(35, 70)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(437, 20)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Manage and monitor the health status of all registered patients."
        '
        'btnAddNewPet
        '
        Me.btnAddNewPet.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAddNewPet.BackColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnAddNewPet.FlatAppearance.BorderSize = 0
        Me.btnAddNewPet.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddNewPet.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddNewPet.ForeColor = System.Drawing.Color.White
        Me.btnAddNewPet.Location = New System.Drawing.Point(700, 30)
        Me.btnAddNewPet.Name = "btnAddNewPet"
        Me.btnAddNewPet.Size = New System.Drawing.Size(180, 45)
        Me.btnAddNewPet.TabIndex = 2
        Me.btnAddNewPet.Text = "🐾 Add New Pet"
        Me.btnAddNewPet.UseVisualStyleBackColor = False
        '
        'pnlFilters
        '
        Me.pnlFilters.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFilters.BackColor = System.Drawing.Color.White
        Me.pnlFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlFilters.Controls.Add(Me.btnAdvancedFilters)
        Me.pnlFilters.Controls.Add(Me.btnVaccineDue)
        Me.pnlFilters.Controls.Add(Me.btnHealthy)
        Me.pnlFilters.Controls.Add(Me.lblStatus)
        Me.pnlFilters.Controls.Add(Me.btnBird)
        Me.pnlFilters.Controls.Add(Me.btnCow)
        Me.pnlFilters.Controls.Add(Me.btnCat)
        Me.pnlFilters.Controls.Add(Me.btnDog)
        Me.pnlFilters.Controls.Add(Me.btnAll)
        Me.pnlFilters.Controls.Add(Me.lblSpecies)
        Me.pnlFilters.Location = New System.Drawing.Point(30, 110)
        Me.pnlFilters.Name = "pnlFilters"
        Me.pnlFilters.Size = New System.Drawing.Size(850, 100)
        Me.pnlFilters.TabIndex = 3
        '
        'lblSpecies
        '
        Me.lblSpecies.AutoSize = True
        Me.lblSpecies.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSpecies.Location = New System.Drawing.Point(20, 25)
        Me.lblSpecies.Name = "lblSpecies"
        Me.lblSpecies.Size = New System.Drawing.Size(55, 15)
        Me.lblSpecies.TabIndex = 0
        Me.lblSpecies.Text = "SPECIES:"
        '
        'btnAll
        '
        Me.btnAll.BackColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnAll.FlatAppearance.BorderSize = 0
        Me.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAll.ForeColor = System.Drawing.Color.White
        Me.btnAll.Location = New System.Drawing.Point(90, 20)
        Me.btnAll.Name = "btnAll"
        Me.btnAll.Size = New System.Drawing.Size(60, 25)
        Me.btnAll.TabIndex = 1
        Me.btnAll.Text = "All"
        Me.btnAll.UseVisualStyleBackColor = False
        '
        'btnDog
        '
        Me.btnDog.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnDog.FlatAppearance.BorderSize = 0
        Me.btnDog.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDog.Location = New System.Drawing.Point(160, 20)
        Me.btnDog.Name = "btnDog"
        Me.btnDog.Size = New System.Drawing.Size(60, 25)
        Me.btnDog.TabIndex = 2
        Me.btnDog.Text = "Dog"
        Me.btnDog.UseVisualStyleBackColor = False
        '
        'btnCat
        '
        Me.btnCat.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnCat.FlatAppearance.BorderSize = 0
        Me.btnCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCat.Location = New System.Drawing.Point(230, 20)
        Me.btnCat.Name = "btnCat"
        Me.btnCat.Size = New System.Drawing.Size(60, 25)
        Me.btnCat.TabIndex = 3
        Me.btnCat.Text = "Cat"
        Me.btnCat.UseVisualStyleBackColor = False
        '
        'btnBird
        '
        Me.btnBird.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnBird.FlatAppearance.BorderSize = 0
        Me.btnBird.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBird.Location = New System.Drawing.Point(300, 20)
        Me.btnBird.Name = "btnBird"
        Me.btnBird.Size = New System.Drawing.Size(60, 25)
        Me.btnBird.TabIndex = 4
        Me.btnBird.Text = "Bird"
        Me.btnBird.UseVisualStyleBackColor = False
        '
        'btnCow
        '
        Me.btnCow.BackColor = System.Drawing.Color.WhiteSmoke
        Me.btnCow.FlatAppearance.BorderSize = 0
        Me.btnCow.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCow.Location = New System.Drawing.Point(370, 20)
        Me.btnCow.Name = "btnCow"
        Me.btnCow.Size = New System.Drawing.Size(60, 25)
        Me.btnCow.TabIndex = 9
        Me.btnCow.Text = "Cow"
        Me.btnCow.UseVisualStyleBackColor = False
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(460, 25)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(54, 15)
        Me.lblStatus.TabIndex = 5
        Me.lblStatus.Text = "STATUS:"
        '
        'btnHealthy
        '
        Me.btnHealthy.BackColor = System.Drawing.Color.FromArgb(220, 245, 230)
        Me.btnHealthy.FlatAppearance.BorderSize = 0
        Me.btnHealthy.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHealthy.Location = New System.Drawing.Point(530, 20)
        Me.btnHealthy.Name = "btnHealthy"
        Me.btnHealthy.Size = New System.Drawing.Size(80, 25)
        Me.btnHealthy.TabIndex = 6
        Me.btnHealthy.Text = "Healthy"
        Me.btnHealthy.UseVisualStyleBackColor = False
        '
        'btnVaccineDue
        '
        Me.btnVaccineDue.BackColor = System.Drawing.Color.FromArgb(245, 235, 220)
        Me.btnVaccineDue.FlatAppearance.BorderSize = 0
        Me.btnVaccineDue.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVaccineDue.Location = New System.Drawing.Point(620, 20)
        Me.btnVaccineDue.Name = "btnVaccineDue"
        Me.btnVaccineDue.Size = New System.Drawing.Size(120, 25)
        Me.btnVaccineDue.TabIndex = 7
        Me.btnVaccineDue.Text = "Vaccination Due"
        Me.btnVaccineDue.UseVisualStyleBackColor = False
        '
        'btnAdvancedFilters
        '
        Me.btnAdvancedFilters.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAdvancedFilters.FlatAppearance.BorderSize = 0
        Me.btnAdvancedFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdvancedFilters.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdvancedFilters.ForeColor = System.Drawing.Color.Teal
        Me.btnAdvancedFilters.Location = New System.Drawing.Point(700, 60)
        Me.btnAdvancedFilters.Name = "btnAdvancedFilters"
        Me.btnAdvancedFilters.Size = New System.Drawing.Size(140, 25)
        Me.btnAdvancedFilters.TabIndex = 8
        Me.btnAdvancedFilters.Text = "Advanced Filters"
        Me.btnAdvancedFilters.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnAdvancedFilters.UseVisualStyleBackColor = True
        '
        'flpPets
        '
        Me.flpPets.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpPets.AutoScroll = True
        Me.flpPets.Location = New System.Drawing.Point(30, 230)
        Me.flpPets.Name = "flpPets"
        Me.flpPets.Size = New System.Drawing.Size(850, 480)
        Me.flpPets.TabIndex = 4
        '
        'PetRegistryControl
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        Me.Controls.Add(Me.flpPets)
        Me.Controls.Add(Me.pnlFilters)
        Me.Controls.Add(Me.btnAddNewPet)
        Me.Controls.Add(Me.lblSubtitle)
        Me.Controls.Add(Me.lblTitle)
        Me.Name = "PetRegistryControl"
        Me.Size = New System.Drawing.Size(900, 730)
        Me.pnlFilters.ResumeLayout(False)
        Me.pnlFilters.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents btnAddNewPet As System.Windows.Forms.Button
    Friend WithEvents pnlFilters As System.Windows.Forms.Panel
    Friend WithEvents lblSpecies As System.Windows.Forms.Label
    Friend WithEvents btnAll As System.Windows.Forms.Button
    Friend WithEvents btnDog As System.Windows.Forms.Button
    Friend WithEvents btnCat As System.Windows.Forms.Button
    Friend WithEvents btnBird As System.Windows.Forms.Button
    Friend WithEvents btnCow As System.Windows.Forms.Button
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents btnHealthy As System.Windows.Forms.Button
    Friend WithEvents btnVaccineDue As System.Windows.Forms.Button
    Friend WithEvents btnAdvancedFilters As System.Windows.Forms.Button
    Friend WithEvents flpPets As System.Windows.Forms.FlowLayoutPanel

End Class
