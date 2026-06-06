Imports System.Drawing
Imports System.Windows.Forms

Public Class VeterinariansControl
    Inherits UserControl

    Private lblTitle As Label
    Private lblSubtitle As Label
    Private btnAdd As RoundedButton
    Private searchBg As RoundedPanel
    Private txtSearch As TextBox
    Private btnFilters As RoundedButton
    Private btnSort As RoundedButton
    Private pnlFilters As RoundedPanel
    Private WithEvents flpStaff As FlowLayoutPanel
    Private pnlFooter As Panel
    Private lblFooter As Label
    Private btnLoadMore As RoundedButton
    Private btnFAB As RoundedButton

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.Dock = DockStyle.Fill

        lblTitle = New Label()
        lblTitle.Text = "Clinic Veterinarians"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.Location = New Point(30, 20)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        lblSubtitle = New Label()
        lblSubtitle.Text = "Manage professional staff and specializations."
        lblSubtitle.Font = New Font("Segoe UI", 11)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(35, 70)
        lblSubtitle.AutoSize = True
        Me.Controls.Add(lblSubtitle)

        btnAdd = New RoundedButton()
        btnAdd.Text = "👤+ Add New Veterinarian"
        btnAdd.BackColor = Color.FromArgb(20, 80, 50)
        btnAdd.ForeColor = Color.White
        btnAdd.Size = New Size(220, 40)
        btnAdd.CornerRadius = 15
        Me.Controls.Add(btnAdd)

        pnlFilters = New RoundedPanel()
        pnlFilters.BackColor = Color.White
        pnlFilters.CornerRadius = 15
        pnlFilters.BorderSize = 1
        pnlFilters.BorderColor = Color.FromArgb(230, 230, 230)
        pnlFilters.Location = New Point(30, 110)
        pnlFilters.Height = 80
        Me.Controls.Add(pnlFilters)

        searchBg = New RoundedPanel()
        searchBg.BackColor = Color.FromArgb(245, 247, 246)
        searchBg.CornerRadius = 10
        searchBg.Size = New Size(400, 40)
        searchBg.Location = New Point(20, 20)
        
        txtSearch = New TextBox()
        txtSearch.BackColor = Color.FromArgb(245, 247, 246)
        txtSearch.BorderStyle = BorderStyle.None
        txtSearch.Font = New Font("Segoe UI", 10)
        txtSearch.Text = "🔍 Search by name, specialty, or department..."
        txtSearch.ForeColor = Color.Gray
        txtSearch.Location = New Point(15, 10)
        txtSearch.Width = 370
        searchBg.Controls.Add(txtSearch)
        pnlFilters.Controls.Add(searchBg)

        btnFilters = New RoundedButton()
        btnFilters.Text = "≡ Filters"
        btnFilters.Size = New Size(100, 40)
        btnFilters.BackColor = Color.White
        btnFilters.ForeColor = Color.DimGray
        btnFilters.FlatAppearance.BorderSize = 1
        btnFilters.FlatAppearance.BorderColor = Color.LightGray
        btnFilters.CornerRadius = 10
        pnlFilters.Controls.Add(btnFilters)

        btnSort = New RoundedButton()
        btnSort.Text = "⇅ Sort"
        btnSort.Size = New Size(100, 40)
        btnSort.BackColor = Color.White
        btnSort.ForeColor = Color.DimGray
        btnSort.FlatAppearance.BorderSize = 1
        btnSort.FlatAppearance.BorderColor = Color.LightGray
        btnSort.CornerRadius = 10
        pnlFilters.Controls.Add(btnSort)

        flpStaff = New FlowLayoutPanel()
        flpStaff.Location = New Point(30, 210)
        flpStaff.AutoScroll = True
        Me.Controls.Add(flpStaff)
        
        pnlFooter = New Panel()
        pnlFooter.Height = 100
        Me.Controls.Add(pnlFooter)
        
        lblFooter = New Label()
        lblFooter.Text = "Showing 4 of 12 registered veterinarians"
        lblFooter.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblFooter.ForeColor = Color.DimGray
        lblFooter.AutoSize = True
        pnlFooter.Controls.Add(lblFooter)
        
        btnLoadMore = New RoundedButton()
        btnLoadMore.Text = "Load More Staff   v"
        btnLoadMore.Size = New Size(200, 40)
        btnLoadMore.BackColor = Color.White
        btnLoadMore.ForeColor = Color.DimGray
        btnLoadMore.FlatAppearance.BorderSize = 1
        btnLoadMore.FlatAppearance.BorderColor = Color.Gray
        btnLoadMore.CornerRadius = 20
        pnlFooter.Controls.Add(btnLoadMore)
        
        btnFAB = New RoundedButton()
        btnFAB.Text = "+"
        btnFAB.Font = New Font("Segoe UI", 20)
        btnFAB.Size = New Size(60, 60)
        btnFAB.CornerRadius = 30
        btnFAB.BackColor = Color.FromArgb(0, 100, 100)
        btnFAB.ForeColor = Color.White
        Me.Controls.Add(btnFAB)

        AddDummyData()
    End Sub

    Private Sub AddDummyData()
        Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\.gemini\antigravity-ide\brain\2e9de07f-c320-4294-8755-77e5abae055d\"
        
        Dim v1 As New VetCardControl()
        v1.SetData("Dr. Amila Silva", "Senior Veterinarian", "Internal Medicine", "(555) 123-4567", "a.silva@vettrack.com", True, appData & "vet_sarah_miller_1780688049022.png")
        flpStaff.Controls.Add(v1)
        
        Dim v2 As New VetCardControl()
        v2.SetData("Dr. Ruwan Bandara", "Veterinary Surgeon", "Orthopedics", "(555) 234-5678", "r.bandara@vettrack.com", True, appData & "vet_james_aris_1780688066946.png")
        flpStaff.Controls.Add(v2)
        
        Dim v3 As New VetCardControl()
        v3.SetData("Dr. Tharushi Fernando", "General Practitioner", "Wellness & Vaccinations", "(555) 345-6789", "t.fernando@vettrack.com", False, appData & "vet_elena_sterling_1780688079020.png")
        flpStaff.Controls.Add(v3)
        
        Dim v4 As New VetCardControl()
        v4.SetData("Dr. Nuwan Jayawardena", "Exotic Specialist", "Avian & Reptile", "(555) 456-7890", "n.jayawardena@vettrack.com", True, appData & "vet_michael_chen_1780688091017.png")
        flpStaff.Controls.Add(v4)
        
        For Each c As Control In flpStaff.Controls
            c.Margin = New Padding(0, 0, 20, 20)
        Next
    End Sub

    Private Sub VeterinariansControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If btnAdd Is Nothing Then Return
        
        btnAdd.Location = New Point(Me.Width - btnAdd.Width - 30, 30)
        pnlFilters.Width = Me.Width - 60
        
        searchBg.Width = pnlFilters.Width - 250
        txtSearch.Width = searchBg.Width - 30
        
        btnSort.Location = New Point(pnlFilters.Width - btnSort.Width - 20, 20)
        btnFilters.Location = New Point(btnSort.Left - btnFilters.Width - 10, 20)
        
        pnlFooter.Width = Me.Width - 60
        pnlFooter.Location = New Point(30, Me.Height - pnlFooter.Height)
        
        lblFooter.Location = New Point((pnlFooter.Width - lblFooter.Width) \ 2, 10)
        btnLoadMore.Location = New Point((pnlFooter.Width - btnLoadMore.Width) \ 2, 40)
        
        flpStaff.Width = Me.Width - 60
        flpStaff.Height = pnlFooter.Top - flpStaff.Top
        
        btnFAB.Location = New Point(Me.Width - btnFAB.Width - 30, Me.Height - btnFAB.Height - 30)
        btnFAB.BringToFront()
    End Sub
    Private Sub flpStaff_Resize(sender As Object, e As EventArgs) Handles flpStaff.Resize
        If flpStaff.Controls.Count = 0 Then Return
        
        Dim cols = 4
        Dim marginX = 20
        Dim availableWidth = flpStaff.Width - 30
        Dim desiredCardWidth = (availableWidth \ cols) - marginX
        
        If desiredCardWidth < 260 Then desiredCardWidth = 260
        
        For Each c As Control In flpStaff.Controls
            c.Width = desiredCardWidth
        Next
    End Sub

End Class
