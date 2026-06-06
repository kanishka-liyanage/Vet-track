<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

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
        Me.SidebarPanel = New System.Windows.Forms.Panel()
        Me.btnAddRecord = New RoundedButton()
        Me.btnReports = New RoundedButton()
        Me.btnMedicalVisits = New RoundedButton()
        Me.btnVaccinations = New RoundedButton()
        Me.btnVeterinarians = New RoundedButton()
        Me.btnPets = New RoundedButton()
        Me.btnDashboard = New RoundedButton()
        Me.LogoPanel = New System.Windows.Forms.Panel()
        Me.lblLogoSubtitle = New System.Windows.Forms.Label()
        Me.lblLogoText = New System.Windows.Forms.Label()
        Me.HeaderPanel = New System.Windows.Forms.Panel()
        Me.lblUserProfile = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.MainPanel = New System.Windows.Forms.Panel()
        Me.panelUpcoming = New RoundedPanel()
        Me.lblUpcomingTitle = New System.Windows.Forms.Label()
        Me.dgvUpcoming = New System.Windows.Forms.DataGridView()
        Me.panelRecent = New RoundedPanel()
        Me.lblRecentTitle = New System.Windows.Forms.Label()
        Me.lblRecentContent = New System.Windows.Forms.Label()
        Me.panelChart = New RoundedPanel()
        Me.lblChartTitle = New System.Windows.Forms.Label()
        Me.card4 = New RoundedPanel()
        Me.lblCard4Val = New System.Windows.Forms.Label()
        Me.lblCard4Title = New System.Windows.Forms.Label()
        Me.card3 = New RoundedPanel()
        Me.lblCard3Val = New System.Windows.Forms.Label()
        Me.lblCard3Title = New System.Windows.Forms.Label()
        Me.card2 = New RoundedPanel()
        Me.lblCard2Val = New System.Windows.Forms.Label()
        Me.lblCard2Title = New System.Windows.Forms.Label()
        Me.card1 = New RoundedPanel()
        Me.lblCard1Val = New System.Windows.Forms.Label()
        Me.lblCard1Title = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblWelcome = New System.Windows.Forms.Label()
        
        Me.SidebarPanel.SuspendLayout()
        Me.LogoPanel.SuspendLayout()
        Me.HeaderPanel.SuspendLayout()
        Me.MainPanel.SuspendLayout()
        Me.panelUpcoming.SuspendLayout()
        CType(Me.dgvUpcoming, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelRecent.SuspendLayout()
        Me.panelChart.SuspendLayout()
        Me.card4.SuspendLayout()
        Me.card3.SuspendLayout()
        Me.card2.SuspendLayout()
        Me.card1.SuspendLayout()
        Me.SuspendLayout()
        
        ' SidebarPanel
        Me.SidebarPanel.BackColor = System.Drawing.Color.FromArgb(245, 247, 246)
        Me.SidebarPanel.Controls.Add(Me.btnAddRecord)
        Me.SidebarPanel.Controls.Add(Me.btnReports)
        Me.SidebarPanel.Controls.Add(Me.btnMedicalVisits)
        Me.SidebarPanel.Controls.Add(Me.btnVaccinations)
        Me.SidebarPanel.Controls.Add(Me.btnVeterinarians)
        Me.SidebarPanel.Controls.Add(Me.btnPets)
        Me.SidebarPanel.Controls.Add(Me.btnDashboard)
        Me.SidebarPanel.Controls.Add(Me.LogoPanel)
        Me.SidebarPanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.SidebarPanel.Location = New System.Drawing.Point(0, 0)
        Me.SidebarPanel.Name = "SidebarPanel"
        Me.SidebarPanel.Size = New System.Drawing.Size(220, 800)
        
        ' LogoPanel
        Me.LogoPanel.Controls.Add(Me.lblLogoSubtitle)
        Me.LogoPanel.Controls.Add(Me.lblLogoText)
        Me.LogoPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.LogoPanel.Location = New System.Drawing.Point(0, 0)
        Me.LogoPanel.Name = "LogoPanel"
        Me.LogoPanel.Size = New System.Drawing.Size(220, 80)
        
        ' lblLogoText
        Me.lblLogoText.AutoSize = True
        Me.lblLogoText.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLogoText.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.lblLogoText.Location = New System.Drawing.Point(40, 20)
        Me.lblLogoText.Name = "lblLogoText"
        Me.lblLogoText.Text = "🐾 VetTrack"
        
        ' lblLogoSubtitle
        Me.lblLogoSubtitle.AutoSize = True
        Me.lblLogoSubtitle.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblLogoSubtitle.ForeColor = System.Drawing.Color.Gray
        Me.lblLogoSubtitle.Location = New System.Drawing.Point(45, 50)
        Me.lblLogoSubtitle.Name = "lblLogoSubtitle"
        Me.lblLogoSubtitle.Text = "Management Suite"
        
        ' Sidebar Buttons
        Dim btnFont As New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = btnFont
        Me.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(220, 235, 225)
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnDashboard.Height = 50
        Me.btnDashboard.Text = "📊  Dashboard"

        Me.btnPets.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnPets.FlatAppearance.BorderSize = 0
        Me.btnPets.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPets.Font = btnFont
        Me.btnPets.ForeColor = System.Drawing.Color.DimGray
        Me.btnPets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPets.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnPets.Height = 50
        Me.btnPets.Text = "🐕  Pets"

        Me.btnVeterinarians.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnVeterinarians.FlatAppearance.BorderSize = 0
        Me.btnVeterinarians.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVeterinarians.Font = btnFont
        Me.btnVeterinarians.ForeColor = System.Drawing.Color.DimGray
        Me.btnVeterinarians.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnVeterinarians.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnVeterinarians.Height = 50
        Me.btnVeterinarians.Text = "🩺  Veterinarians"

        Me.btnVaccinations.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnVaccinations.FlatAppearance.BorderSize = 0
        Me.btnVaccinations.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVaccinations.Font = btnFont
        Me.btnVaccinations.ForeColor = System.Drawing.Color.DimGray
        Me.btnVaccinations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnVaccinations.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnVaccinations.Height = 50
        Me.btnVaccinations.Text = "💉  Vaccinations"

        Me.btnMedicalVisits.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMedicalVisits.FlatAppearance.BorderSize = 0
        Me.btnMedicalVisits.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMedicalVisits.Font = btnFont
        Me.btnMedicalVisits.ForeColor = System.Drawing.Color.DimGray
        Me.btnMedicalVisits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMedicalVisits.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMedicalVisits.Height = 50
        Me.btnMedicalVisits.Text = "📅  Medical Visits"

        Me.btnReports.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnReports.FlatAppearance.BorderSize = 0
        Me.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReports.Font = btnFont
        Me.btnReports.ForeColor = System.Drawing.Color.DimGray
        Me.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReports.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnReports.Height = 50
        Me.btnReports.Text = "📈  Reports"

        Me.btnAddRecord.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.btnAddRecord.BackColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.btnAddRecord.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddRecord.FlatAppearance.BorderSize = 0
        Me.btnAddRecord.ForeColor = System.Drawing.Color.White
        Me.btnAddRecord.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddRecord.Location = New System.Drawing.Point(20, 720)
        Me.btnAddRecord.Size = New System.Drawing.Size(180, 45)
        Me.btnAddRecord.Text = "+ Add New Record"
        
        ' HeaderPanel
        Me.HeaderPanel.BackColor = System.Drawing.Color.White
        Me.HeaderPanel.Controls.Add(Me.lblUserProfile)
        Me.HeaderPanel.Controls.Add(Me.txtSearch)
        Me.HeaderPanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.HeaderPanel.Location = New System.Drawing.Point(220, 0)
        Me.HeaderPanel.Height = 70
        
        ' txtSearch
        Me.txtSearch.Location = New System.Drawing.Point(30, 22)
        Me.txtSearch.Size = New System.Drawing.Size(300, 25)
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.Text = "🔍 Search pets, records..."
        Me.txtSearch.ForeColor = System.Drawing.Color.Gray
        
        ' lblUserProfile
        Me.lblUserProfile.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.lblUserProfile.AutoSize = True
        Me.lblUserProfile.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblUserProfile.Location = New System.Drawing.Point(760, 25)
        Me.lblUserProfile.Text = "🔔 | Dr. Amila Silva"

        ' MainPanel
        Me.MainPanel.BackColor = System.Drawing.Color.FromArgb(248, 250, 252)
        Me.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MainPanel.Location = New System.Drawing.Point(220, 70)
        Me.MainPanel.Controls.Add(Me.panelUpcoming)
        Me.MainPanel.Controls.Add(Me.panelRecent)
        Me.MainPanel.Controls.Add(Me.panelChart)
        Me.MainPanel.Controls.Add(Me.card4)
        Me.MainPanel.Controls.Add(Me.card3)
        Me.MainPanel.Controls.Add(Me.card2)
        Me.MainPanel.Controls.Add(Me.card1)
        Me.MainPanel.Controls.Add(Me.lblSubtitle)
        Me.MainPanel.Controls.Add(Me.lblWelcome)

        ' lblWelcome
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(20, 80, 50)
        Me.lblWelcome.Location = New System.Drawing.Point(30, 20)
        Me.lblWelcome.Text = "Welcome back, VetTrack Clinic!"

        ' lblSubtitle
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.Color.DimGray
        Me.lblSubtitle.Location = New System.Drawing.Point(35, 65)
        Me.lblSubtitle.Text = "Here is an overview of your clinic's activity for today."

        ' Card Settings
        Dim cardSize As New System.Drawing.Size(200, 100)
        Dim valFont As New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Dim titleFont As New System.Drawing.Font("Segoe UI", 10.0!)

        ' card1
        Me.card1.BackColor = System.Drawing.Color.White
        Me.card1.Location = New System.Drawing.Point(30, 120)
        Me.card1.Size = cardSize
        Me.lblCard1Title.Text = "🐾 Total Pets"
        Me.lblCard1Title.Font = titleFont
        Me.lblCard1Title.Location = New System.Drawing.Point(20, 20)
        Me.lblCard1Title.AutoSize = True
        Me.lblCard1Val.Text = "1,284"
        Me.lblCard1Val.Font = valFont
        Me.lblCard1Val.Location = New System.Drawing.Point(20, 45)
        Me.lblCard1Val.AutoSize = True
        Me.card1.Controls.Add(Me.lblCard1Title)
        Me.card1.Controls.Add(Me.lblCard1Val)

        ' card2
        Me.card2.BackColor = System.Drawing.Color.White
        Me.card2.Location = New System.Drawing.Point(250, 120)
        Me.card2.Size = cardSize
        Me.lblCard2Title.Text = "⚠️ Due Vaccinations"
        Me.lblCard2Title.Font = titleFont
        Me.lblCard2Title.Location = New System.Drawing.Point(20, 20)
        Me.lblCard2Title.AutoSize = True
        Me.lblCard2Val.Text = "14"
        Me.lblCard2Val.Font = valFont
        Me.lblCard2Val.Location = New System.Drawing.Point(20, 45)
        Me.lblCard2Val.AutoSize = True
        Me.lblCard2Val.ForeColor = System.Drawing.Color.DarkOrange
        Me.card2.Controls.Add(Me.lblCard2Title)
        Me.card2.Controls.Add(Me.lblCard2Val)

        ' card3
        Me.card3.BackColor = System.Drawing.Color.White
        Me.card3.Location = New System.Drawing.Point(470, 120)
        Me.card3.Size = cardSize
        Me.lblCard3Title.Text = "📅 Appointments"
        Me.lblCard3Title.Font = titleFont
        Me.lblCard3Title.Location = New System.Drawing.Point(20, 20)
        Me.lblCard3Title.AutoSize = True
        Me.lblCard3Val.Text = "28"
        Me.lblCard3Val.Font = valFont
        Me.lblCard3Val.Location = New System.Drawing.Point(20, 45)
        Me.lblCard3Val.AutoSize = True
        Me.card3.Controls.Add(Me.lblCard3Title)
        Me.card3.Controls.Add(Me.lblCard3Val)

        ' card4
        Me.card4.BackColor = System.Drawing.Color.White
        Me.card4.Location = New System.Drawing.Point(690, 120)
        Me.card4.Size = cardSize
        Me.lblCard4Title.Text = "🕒 Medical Visits"
        Me.lblCard4Title.Font = titleFont
        Me.lblCard4Title.Location = New System.Drawing.Point(20, 20)
        Me.lblCard4Title.AutoSize = True
        Me.lblCard4Val.Text = "52"
        Me.lblCard4Val.Font = valFont
        Me.lblCard4Val.Location = New System.Drawing.Point(20, 45)
        Me.lblCard4Val.AutoSize = True
        Me.card4.Controls.Add(Me.lblCard4Title)
        Me.card4.Controls.Add(Me.lblCard4Val)

        ' panelChart
        Me.panelChart.BackColor = System.Drawing.Color.White
        Me.panelChart.Location = New System.Drawing.Point(30, 250)
        Me.panelChart.Size = New System.Drawing.Size(600, 250)
        Me.lblChartTitle.Text = "Monthly Visits Trend"
        Me.lblChartTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblChartTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblChartTitle.AutoSize = True
        Me.panelChart.Controls.Add(Me.lblChartTitle)

        ' panelRecent
        Me.panelRecent.BackColor = System.Drawing.Color.White
        Me.panelRecent.Location = New System.Drawing.Point(650, 250)
        Me.panelRecent.Size = New System.Drawing.Size(240, 450)
        Me.lblRecentTitle.Text = "Recently Added"
        Me.lblRecentTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblRecentTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblRecentTitle.AutoSize = True
        Me.lblRecentContent.Text = "🐕 Luna - Golden Retriever" & vbCrLf & "🐈 Max - Domestic Shorthair" & vbCrLf & "🐕 Bella - Welsh Corgi"
        Me.lblRecentContent.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblRecentContent.Location = New System.Drawing.Point(20, 60)
        Me.lblRecentContent.AutoSize = True
        Me.panelRecent.Controls.Add(Me.lblRecentTitle)
        Me.panelRecent.Controls.Add(Me.lblRecentContent)

        ' panelUpcoming
        Me.panelUpcoming.BackColor = System.Drawing.Color.White
        Me.panelUpcoming.Location = New System.Drawing.Point(30, 520)
        Me.panelUpcoming.Size = New System.Drawing.Size(600, 180)
        Me.lblUpcomingTitle.Text = "🔔 Upcoming Vaccinations"
        Me.lblUpcomingTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblUpcomingTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblUpcomingTitle.AutoSize = True
        Me.dgvUpcoming.Location = New System.Drawing.Point(20, 60)
        Me.dgvUpcoming.Size = New System.Drawing.Size(560, 100)
        Me.dgvUpcoming.BackgroundColor = System.Drawing.Color.White
        Me.dgvUpcoming.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.panelUpcoming.Controls.Add(Me.lblUpcomingTitle)
        Me.panelUpcoming.Controls.Add(Me.dgvUpcoming)

        ' Form1
        Me.ClientSize = New System.Drawing.Size(1200, 800)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.HeaderPanel)
        Me.Controls.Add(Me.SidebarPanel)
        Me.Name = "Form1"
        Me.Text = "VetTrack - Dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        
        Me.SidebarPanel.ResumeLayout(False)
        Me.LogoPanel.ResumeLayout(False)
        Me.LogoPanel.PerformLayout()
        Me.HeaderPanel.ResumeLayout(False)
        Me.HeaderPanel.PerformLayout()
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.panelUpcoming.ResumeLayout(False)
        Me.panelUpcoming.PerformLayout()
        CType(Me.dgvUpcoming, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelRecent.ResumeLayout(False)
        Me.panelRecent.PerformLayout()
        Me.panelChart.ResumeLayout(False)
        Me.panelChart.PerformLayout()
        Me.card4.ResumeLayout(False)
        Me.card4.PerformLayout()
        Me.card3.ResumeLayout(False)
        Me.card3.PerformLayout()
        Me.card2.ResumeLayout(False)
        Me.card2.PerformLayout()
        Me.card1.ResumeLayout(False)
        Me.card1.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents SidebarPanel As System.Windows.Forms.Panel
    Friend WithEvents HeaderPanel As System.Windows.Forms.Panel
    Friend WithEvents MainPanel As System.Windows.Forms.Panel
    Friend WithEvents LogoPanel As System.Windows.Forms.Panel
    Friend WithEvents lblLogoText As System.Windows.Forms.Label
    Friend WithEvents lblLogoSubtitle As System.Windows.Forms.Label
    Friend WithEvents btnDashboard As RoundedButton
    Friend WithEvents btnPets As RoundedButton
    Friend WithEvents btnVeterinarians As RoundedButton
    Friend WithEvents btnVaccinations As RoundedButton
    Friend WithEvents btnMedicalVisits As RoundedButton
    Friend WithEvents btnReports As RoundedButton
    Friend WithEvents btnAddRecord As RoundedButton
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents lblUserProfile As System.Windows.Forms.Label
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents card1 As RoundedPanel
    Friend WithEvents lblCard1Val As System.Windows.Forms.Label
    Friend WithEvents lblCard1Title As System.Windows.Forms.Label
    Friend WithEvents card2 As RoundedPanel
    Friend WithEvents lblCard2Val As System.Windows.Forms.Label
    Friend WithEvents lblCard2Title As System.Windows.Forms.Label
    Friend WithEvents card3 As RoundedPanel
    Friend WithEvents lblCard3Val As System.Windows.Forms.Label
    Friend WithEvents lblCard3Title As System.Windows.Forms.Label
    Friend WithEvents card4 As RoundedPanel
    Friend WithEvents lblCard4Val As System.Windows.Forms.Label
    Friend WithEvents lblCard4Title As System.Windows.Forms.Label
    Friend WithEvents panelChart As RoundedPanel
    Friend WithEvents lblChartTitle As System.Windows.Forms.Label
    Friend WithEvents panelRecent As RoundedPanel
    Friend WithEvents lblRecentTitle As System.Windows.Forms.Label
    Friend WithEvents lblRecentContent As System.Windows.Forms.Label
    Friend WithEvents panelUpcoming As RoundedPanel
    Friend WithEvents lblUpcomingTitle As System.Windows.Forms.Label
    Friend WithEvents dgvUpcoming As System.Windows.Forms.DataGridView

End Class
