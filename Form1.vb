Imports Microsoft.Data.Sqlite

Public Class Form1
    Private picAvatar As CircularPictureBox
    Private monthlyVisits As New List(Of Integer)
    Private monthNames As New List(Of String)
    
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Attempt database connection on load
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                
                ' Auto-seed historical visits if empty
                Using checkCmd As New SqliteCommand("SELECT COUNT(*) FROM MedicalVisit", conn)
                    Dim count As Long = Convert.ToInt64(checkCmd.ExecuteScalar())
                    If count = 0 Then
                        Dim rnd As New Random()
                        For i = 0 To 25
                            Dim randomDays = rnd.Next(0, 150)
                            Dim vDate = DateTime.Now.AddDays(-randomDays).ToString("yyyy-MM-dd HH:mm:ss")
                            Dim cmdText = $"INSERT INTO MedicalVisit (PetID, VetID, VisitDate, Treatment) VALUES (1, 1, '{vDate}', 'General Checkup');"
                            Using cmd As New SqliteCommand(cmdText, conn)
                                cmd.ExecuteNonQuery()
                            End Using
                        Next
                    End If
                End Using
            End Using
            ' We can load actual counts here later
        Catch ex As Exception
            MessageBox.Show("Could not connect to the database. Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        
        ' Setup DataGridView dummy data for the visual
        dgvUpcoming.Columns.Add("PetName", "PET NAME")
        dgvUpcoming.Columns.Add("Vaccine", "VACCINE NAME")
        dgvUpcoming.Columns.Add("DueDate", "DUE DATE")
        dgvUpcoming.Columns.Add("Owner", "OWNER CONTACT")
        
        ' Removed dummy DGV rows. We will load real data.
        
        dgvUpcoming.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUpcoming.RowHeadersVisible = False
        dgvUpcoming.AllowUserToAddRows = False
        dgvUpcoming.ReadOnly = True
        dgvUpcoming.BackgroundColor = Color.White
        dgvUpcoming.GridColor = Color.WhiteSmoke
        dgvUpcoming.BorderStyle = BorderStyle.None
        dgvUpcoming.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvUpcoming.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        dgvUpcoming.RowTemplate.Height = 40
        dgvUpcoming.EnableHeadersVisualStyles = False
        dgvUpcoming.ColumnHeadersDefaultCellStyle.BackColor = Color.White
        dgvUpcoming.ColumnHeadersDefaultCellStyle.ForeColor = Color.DimGray
        dgvUpcoming.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvUpcoming.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 250, 245)
        dgvUpcoming.DefaultCellStyle.SelectionForeColor = Color.Black
        
        ' Configure Cards
        Dim bColor = Color.FromArgb(230, 230, 230)
        card1.CornerRadius = 15 : card1.BorderSize = 1 : card1.BorderColor = bColor
        card2.CornerRadius = 15 : card2.BorderSize = 1 : card2.BorderColor = bColor
        card2.HighlightColor = Color.FromArgb(245, 166, 35) : card2.HighlightWidth = 5
        card3.CornerRadius = 15 : card3.BorderSize = 1 : card3.BorderColor = bColor
        card4.CornerRadius = 15 : card4.BorderSize = 1 : card4.BorderColor = bColor

        panelChart.CornerRadius = 15 : panelChart.BorderSize = 1 : panelChart.BorderColor = bColor
        panelRecent.CornerRadius = 15 : panelRecent.BorderSize = 1 : panelRecent.BorderColor = bColor
        panelUpcoming.CornerRadius = 15 : panelUpcoming.BorderSize = 1 : panelUpcoming.BorderColor = bColor

        ' Configure Sidebar Buttons
        Dim r = 10
        btnDashboard.CornerRadius = r : btnPets.CornerRadius = r : btnVeterinarians.CornerRadius = r
        btnVaccinations.CornerRadius = r : btnMedicalVisits.CornerRadius = r : btnReports.CornerRadius = r
        btnAddRecord.CornerRadius = r
        
        btnAddRecord.BackColor = Color.FromArgb(20, 80, 50)
        btnAddRecord.ForeColor = Color.White
        
        lblUserProfile.Location = New Point(HeaderPanel.Width - 140, 25)
        lblUserProfile.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        
        ' Add Avatar
        picAvatar = New CircularPictureBox()
        picAvatar.Size = New Size(35, 35)
        picAvatar.BackColor = Color.LightGray
        HeaderPanel.Controls.Add(picAvatar)
        
        ' Style Search
        Dim searchBg As New RoundedPanel()
        searchBg.CornerRadius = 15
        searchBg.BackColor = Color.FromArgb(245, 247, 246)
        searchBg.Size = New Size(400, 35)
        searchBg.Location = New Point(30, 15)
        
        txtSearch.BackColor = Color.FromArgb(245, 247, 246)
        txtSearch.BorderStyle = BorderStyle.None
        txtSearch.Location = New Point(10, 8)
        txtSearch.Width = 380
        searchBg.Controls.Add(txtSearch)
        HeaderPanel.Controls.Add(searchBg)
        
        ' Fix Recent Panel
        panelRecent.Controls.Remove(lblRecentContent)
        
        Dim lblViewAll As New Label()
        lblViewAll.Text = "View All"
        lblViewAll.ForeColor = Color.DarkGreen
        lblViewAll.Font = New Font("Segoe UI", 9)
        panelRecent.Controls.Add(lblViewAll)
        Dim flpRecent As New FlowLayoutPanel()
        flpRecent.Location = New Point(20, 60)
        flpRecent.AutoScroll = True
        panelRecent.Controls.Add(flpRecent)
        
        AddHandler panelRecent.Resize, Sub(s, ev) 
            lblViewAll.Location = New Point(panelRecent.Width - 80, 20)
            flpRecent.Size = New Size(panelRecent.Width - 40, panelRecent.Height - 80)
        End Sub
        
        AddHandler flpRecent.Resize, Sub(s, ev)
            For Each c As Control In flpRecent.Controls
                c.Width = flpRecent.Width - 25
            Next
        End Sub
        
        Dim AddPet = Sub(n As String, d As String, s As String, i As Boolean)
            Dim rp As New RoundedPanel()
            rp.Size = New Size(flpRecent.Width - 25, 70)
            rp.Margin = New Padding(0, 0, 0, 10)
            rp.CornerRadius = 10
            rp.BorderSize = 1
            rp.BorderColor = Color.FromArgb(230, 230, 230)
            rp.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            
            Dim pic As New CircularPictureBox()
            pic.Size = New Size(40, 40)
            pic.Location = New Point(10, 15)
            pic.BackColor = Color.LightGray
            
            Dim lblN As New Label()
            lblN.Text = n
            lblN.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            lblN.Location = New Point(60, 12)
            lblN.AutoSize = True
            
            Dim lblD As New Label()
            lblD.Text = d
            lblD.Font = New Font("Segoe UI", 8)
            lblD.ForeColor = Color.DimGray
            lblD.Location = New Point(60, 35)
            lblD.AutoSize = True
            
            Dim lblS As New RoundedButton()
            lblS.Text = s
            lblS.CornerRadius = 10
            lblS.Size = New Size(60, 22)
            lblS.Location = New Point(rp.Width - 70, 24)
            lblS.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblS.Enabled = False
            lblS.Font = New Font("Segoe UI", 8, FontStyle.Bold)
            If i Then
                lblS.BackColor = Color.FromArgb(255, 230, 210)
                lblS.ForeColor = Color.DarkOrange
            Else
                lblS.BackColor = Color.FromArgb(210, 245, 225)
                lblS.ForeColor = Color.DarkGreen
            End If
            
            rp.Controls.Add(pic)
            rp.Controls.Add(lblN)
            rp.Controls.Add(lblD)
            rp.Controls.Add(lblS)
            flpRecent.Controls.Add(rp)
        End Sub
        ' Removed dummy AddPet calls. We will load real data.
        Dim btnExport As New RoundedButton()
        btnExport.Text = "🖨️ Export List"
        btnExport.BackColor = Color.FromArgb(160, 240, 200)
        btnExport.ForeColor = Color.DarkGreen
        btnExport.Size = New Size(100, 30)
        btnExport.Location = New Point(panelUpcoming.Width - 120, 10)
        btnExport.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnExport.CornerRadius = 15
        panelUpcoming.Controls.Add(btnExport)
        
        Me.WindowState = FormWindowState.Maximized
        
        ' Initialize Landing Screen
        SidebarPanel.Visible = False
        HeaderPanel.Visible = False
        MainPanel.Visible = False
        
        Dim landing = New LandingControl()
        landing.Name = "LandingControl"
        landing.Dock = DockStyle.Fill
        Me.Controls.Add(landing)
        landing.BringToFront()
        
        AddHandler landing.LoginAsVeterinarian, AddressOf ShowVetLogin
        AddHandler landing.LoginAsPetOwner, AddressOf ShowOwnerLogin
    End Sub
    
    Private Sub ShowVetLogin(sender As Object, e As EventArgs)
        Dim landing = Me.Controls("LandingControl")
        If landing IsNot Nothing Then landing.Visible = False

        Dim vetLogin = New VetLoginControl()
        vetLogin.Name = "VetLoginControl"
        vetLogin.Dock = DockStyle.Fill
        Me.Controls.Add(vetLogin)
        vetLogin.BringToFront()

        AddHandler vetLogin.BackToPortal, Sub(s, ev)
                                              Me.Controls.Remove(vetLogin)
                                              If landing IsNot Nothing Then landing.Visible = True
                                          End Sub
        AddHandler vetLogin.LoginSuccess, AddressOf OnLoginAsVeterinarian
    End Sub

    Private Sub ShowOwnerLogin(sender As Object, e As EventArgs)
        Dim landing = Me.Controls("LandingControl")
        If landing IsNot Nothing Then landing.Visible = False

        Dim ownerLogin = New OwnerLoginControl()
        ownerLogin.Name = "OwnerLoginControl"
        ownerLogin.Dock = DockStyle.Fill
        Me.Controls.Add(ownerLogin)
        ownerLogin.BringToFront()

        AddHandler ownerLogin.BackToPortal, Sub(s, ev)
                                                Me.Controls.Remove(ownerLogin)
                                                If landing IsNot Nothing Then landing.Visible = True
                                            End Sub
        AddHandler ownerLogin.LoginSuccess, AddressOf OnLoginAsPetOwner
    End Sub
    
    Private Sub OnLoginAsVeterinarian(sender As Object, e As EventArgs)
        For Each cName In {"LandingControl", "VetLoginControl", "OwnerLoginControl"}
            Dim c = Me.Controls(cName)
            If c IsNot Nothing Then Me.Controls.Remove(c)
        Next
        
        SidebarPanel.Visible = True
        HeaderPanel.Visible = True
        MainPanel.Visible = True
        
        btnDashboard.Visible = True
        btnVeterinarians.Visible = True
        btnVaccinations.Visible = True
        btnMedicalVisits.Visible = True
        btnReports.Visible = True
        
        btnDashboard_Click(btnDashboard, EventArgs.Empty)
    End Sub
    
    Private Sub OnLoginAsPetOwner(sender As Object, e As EventArgs)
        For Each cName In {"LandingControl", "VetLoginControl", "OwnerLoginControl"}
            Dim c = Me.Controls(cName)
            If c IsNot Nothing Then Me.Controls.Remove(c)
        Next
        
        SidebarPanel.Visible = True
        HeaderPanel.Visible = True
        MainPanel.Visible = True
        
        btnDashboard.Visible = False
        btnVeterinarians.Visible = False
        btnVaccinations.Visible = False
        btnMedicalVisits.Visible = False
        btnReports.Visible = False
        
        btnPets_Click(btnPets, EventArgs.Empty)
    End Sub
    
    Private Sub HeaderPanel_Resize(sender As Object, e As EventArgs) Handles HeaderPanel.Resize
        If picAvatar IsNot Nothing Then
            picAvatar.Location = New Point(HeaderPanel.Width - 60, 15)
            lblUserProfile.Location = New Point(picAvatar.Left - lblUserProfile.Width - 10, 25)
        End If
    End Sub

    Private Sub MainPanel_Resize(sender As Object, e As EventArgs) Handles MainPanel.Resize
        If panelUpcoming Is Nothing Then Return
        
        Dim gap = 20
        Dim cardW = (MainPanel.Width - 60 - (3 * gap)) \ 4
        If cardW < 100 Then cardW = 100
        
        card1.Location = New Point(30, 120)
        card1.Width = cardW
        card2.Location = New Point(card1.Right + gap, 120)
        card2.Width = cardW
        card3.Location = New Point(card2.Right + gap, 120)
        card3.Width = cardW
        card4.Location = New Point(card3.Right + gap, 120)
        card4.Width = cardW
        
        panelRecent.Width = 350
        panelRecent.Location = New Point(MainPanel.Width - 30 - panelRecent.Width, 250)
        panelRecent.Height = MainPanel.Height - 280
        
        panelChart.Location = New Point(30, 250)
        panelChart.Width = panelRecent.Left - 30 - gap
        panelChart.Height = 350
        
        panelUpcoming.Location = New Point(30, panelChart.Bottom + gap)
        panelUpcoming.Width = panelChart.Width
        panelUpcoming.Height = MainPanel.Height - panelUpcoming.Top - 30
        
        dgvUpcoming.Size = New Size(panelUpcoming.Width - 40, panelUpcoming.Height - 70)
    End Sub

    Private Sub ResetNavButtons()
        btnDashboard.BackColor = Color.FromArgb(245, 247, 246)
        btnPets.BackColor = Color.FromArgb(245, 247, 246)
        btnVeterinarians.BackColor = Color.FromArgb(245, 247, 246)
        btnVaccinations.BackColor = Color.FromArgb(245, 247, 246)
        btnMedicalVisits.BackColor = Color.FromArgb(245, 247, 246)
        btnReports.BackColor = Color.FromArgb(245, 247, 246)
        
        btnDashboard.ForeColor = Color.DimGray
        btnPets.ForeColor = Color.DimGray
        btnVeterinarians.ForeColor = Color.DimGray
        btnVaccinations.ForeColor = Color.DimGray
        btnMedicalVisits.ForeColor = Color.DimGray
        btnReports.ForeColor = Color.DimGray
    End Sub

    Private petRegistry As PetRegistryControl
    Private vetControl As VeterinariansControl
    Private vacControl As VaccinationControl
    Private medVisitsControl As MedicalVisitsControl
    Private reportsControl As ReportsControl

    Private Sub SetActiveButton(btn As Button)
        ResetNavButtons()
        btn.BackColor = Color.FromArgb(220, 235, 225)
        btn.ForeColor = Color.FromArgb(20, 80, 50)
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        SetActiveButton(btnDashboard)
        
        LoadDashboardData()
        
        ' Show dashboard controls (which are native Panels/DataGrids), hide UserControls
        For Each ctrl As Control In MainPanel.Controls
            If TypeOf ctrl Is UserControl Then
                ctrl.Visible = False
            Else
                ctrl.Visible = True
            End If
        Next
    End Sub
    
    Private Sub LoadDashboardData()
        Try
            Dim allPets = PetRepository.GetAllPets()
            lblCard1Val.Text = allPets.Count.ToString("N0")

            Dim allVaccinations = VaccinationRepository.GetAllVaccinations()
            Dim dueVaxCount = allVaccinations.Where(Function(v) v.Status = "Due Soon" OrElse v.Status = "Overdue").Count()
            lblCard2Val.Text = dueVaxCount.ToString("N0")

            Dim allVisits = MedicalVisitRepository.GetAllMedicalVisits()
            Dim upcomingVisitsCount = allVisits.Where(Function(v) v.VisitDate.Date > DateTime.Today).Count()
            lblCard3Val.Text = upcomingVisitsCount.ToString("N0")

            Dim totalVisitsCount = allVisits.Count()
            lblCard4Val.Text = totalVisitsCount.ToString("N0")

            Dim flpRecent As FlowLayoutPanel = Nothing
            For Each c As Control In panelRecent.Controls
                If TypeOf c Is FlowLayoutPanel Then
                    flpRecent = CType(c, FlowLayoutPanel)
                    Exit For
                End If
            Next
            If flpRecent IsNot Nothing Then
                flpRecent.Controls.Clear()
                
                For Each p In allPets.OrderByDescending(Function(x) x.PetID).Take(3)
                    Dim vaxStatus = allVaccinations.Where(Function(v) v.PetName = p.PetName).FirstOrDefault()
                    Dim statusStr = "Healthy"
                    Dim isWarn = False
                    If vaxStatus IsNot Nothing AndAlso (vaxStatus.Status = "Overdue" OrElse vaxStatus.Status = "Due Soon") Then
                        statusStr = "Due"
                        isWarn = True
                    End If
                    Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\.gemini\antigravity-ide\brain\2e9de07f-c320-4294-8755-77e5abae055d\"
                    Dim imgPath As String = p.ImagePath
                    If String.IsNullOrEmpty(imgPath) OrElse Not System.IO.File.Exists(imgPath) Then
                        If p.Species = "Cat" Then
                            imgPath = appData & "pet_cat_tabby_1780688474709.png"
                        ElseIf p.Species = "Bird" Then
                            imgPath = appData & "pet_bird_parrot_1780688486631.png"
                        ElseIf p.Species = "Cow" Then
                            imgPath = appData & "pet_cow_dairy_1780688534996.png"
                        Else
                            imgPath = appData & "pet_dog_golden_1780688463577.png"
                        End If
                    End If
                    AddRecentPetCard(flpRecent, p.PetName, p.Species & " • " & p.Breed, statusStr, isWarn, imgPath)
                Next
            End If

            dgvUpcoming.Rows.Clear()
            Dim upcomingVax = allVaccinations.Where(Function(v) v.NextDueDate.Date >= DateTime.Today).OrderBy(Function(v) v.NextDueDate).Take(10).ToList()
            For Each v In upcomingVax
                Dim dueStr = If(v.NextDueDate.Date = DateTime.Today.AddDays(1), "Tomorrow", If(v.NextDueDate.Date = DateTime.Today, "Today", v.NextDueDate.ToString("MMM dd, yyyy")))
                dgvUpcoming.Rows.Add(v.PetName, v.VaccineName, dueStr, v.OwnerContact)
            Next

            ' Load Chart Data
            monthlyVisits.Clear()
            monthNames.Clear()
            For i = 5 To 0 Step -1
                Dim m = DateTime.Today.AddMonths(-i)
                monthNames.Add(m.ToString("MMM"))
                Dim count = allVisits.Where(Function(v) v.VisitDate.Month = m.Month AndAlso v.VisitDate.Year = m.Year).Count()
                monthlyVisits.Add(count)
            Next
            panelChart.Invalidate()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub AddRecentPetCard(flp As FlowLayoutPanel, n As String, d As String, s As String, isWarn As Boolean, Optional imgPath As String = "")
        Dim rp As New RoundedPanel()
        rp.Size = New Size(flp.Width - 25, 70)
        rp.Margin = New Padding(0, 0, 0, 10)
        rp.CornerRadius = 10
        rp.BorderSize = 1
        rp.BorderColor = Color.FromArgb(230, 230, 230)
        rp.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        
        Dim pic As New CircularPictureBox()
        pic.Size = New Size(40, 40)
        pic.Location = New Point(10, 15)
        pic.BackColor = Color.LightGray
        pic.SizeMode = PictureBoxSizeMode.Zoom
        If Not String.IsNullOrEmpty(imgPath) AndAlso IO.File.Exists(imgPath) Then
            Try
                pic.Image = Image.FromFile(imgPath)
            Catch ex As Exception
            End Try
        End If
        
        Dim lblN As New Label()
        lblN.Text = n
        lblN.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblN.Location = New Point(60, 12)
        lblN.AutoSize = True
        
        Dim lblD As New Label()
        lblD.Text = d
        lblD.Font = New Font("Segoe UI", 8)
        lblD.ForeColor = Color.DimGray
        lblD.Location = New Point(60, 35)
        lblD.AutoSize = True
        
        Dim lblS As New RoundedButton()
        lblS.Text = s
        lblS.CornerRadius = 10
        lblS.Size = New Size(60, 22)
        lblS.Location = New Point(rp.Width - 70, 24)
        lblS.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblS.Enabled = False
        lblS.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        If isWarn Then
            lblS.BackColor = Color.FromArgb(255, 230, 210)
            lblS.ForeColor = Color.DarkOrange
        Else
            lblS.BackColor = Color.FromArgb(210, 245, 225)
            lblS.ForeColor = Color.DarkGreen
        End If
        
        rp.Controls.Add(pic)
        rp.Controls.Add(lblN)
        rp.Controls.Add(lblD)
        rp.Controls.Add(lblS)
        flp.Controls.Add(rp)
    End Sub

    Private Sub panelChart_Paint(sender As Object, e As PaintEventArgs) Handles panelChart.Paint
        If monthlyVisits.Count = 0 Then Return
        
        Dim g = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        
        Dim w = panelChart.Width
        Dim h = panelChart.Height
        
        ' Chart bounds
        Dim leftMargin = 50
        Dim rightMargin = 30
        Dim topMargin = 60
        Dim bottomMargin = 40
        
        Dim chartW = w - leftMargin - rightMargin
        Dim chartH = h - topMargin - bottomMargin
        
        ' Draw axes
        Dim penAxis As New Pen(Color.LightGray, 1)
        g.DrawLine(penAxis, leftMargin, topMargin, leftMargin, h - bottomMargin) ' Y axis
        g.DrawLine(penAxis, leftMargin, h - bottomMargin, w - rightMargin, h - bottomMargin) ' X axis
        
        ' Find max value for scaling
        Dim maxVal = monthlyVisits.Max()
        If maxVal < 5 Then maxVal = 5
        Dim yRange = maxVal * 1.2 ' Add 20% padding to top
        
        ' Draw Y axis labels and grid lines
        Dim fontAxis As New Font("Segoe UI", 8)
        Dim brushAxis As New SolidBrush(Color.Gray)
        
        For i = 0 To 4
            Dim val = CInt((yRange / 4) * i)
            Dim y = CSng((h - bottomMargin) - (i * (chartH / 4)))
            
            g.DrawString(val.ToString(), fontAxis, brushAxis, leftMargin - 30, CSng(y - 6))
            If i > 0 Then
                Dim penGrid As New Pen(Color.FromArgb(240, 240, 240), 1)
                g.DrawLine(penGrid, leftMargin, y, w - rightMargin, y)
            End If
        Next
        
        ' Draw data points and line
        Dim penLine As New Pen(Color.FromArgb(45, 110, 75), 3)
        Dim points(5) As PointF
        
        For i = 0 To 5
            Dim x = leftMargin + (i * (chartW / 5))
            Dim y = CSng((h - bottomMargin) - ((monthlyVisits(i) / yRange) * chartH))
            points(i) = New PointF(CSng(x), y)
            
            ' X axis labels
            Dim sf As New StringFormat()
            sf.Alignment = StringAlignment.Center
            g.DrawString(monthNames(i), fontAxis, brushAxis, CSng(x), h - bottomMargin + 10, sf)
        Next
        
        ' Draw line
        g.DrawLines(penLine, points)
        
        ' Fill area under line
        Dim gp As New Drawing2D.GraphicsPath()
        gp.AddLines(points)
        gp.AddLine(points(5).X, h - bottomMargin, points(0).X, h - bottomMargin)
        gp.CloseFigure()
        Dim brushFill As New SolidBrush(Color.FromArgb(30, 45, 110, 75))
        g.FillPath(brushFill, gp)

        ' Draw points and labels
        Dim brushPoint As New SolidBrush(Color.White)
        Dim penPoint As New Pen(Color.FromArgb(45, 110, 75), 2)
        Dim fontVal As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim brushVal As New SolidBrush(Color.FromArgb(20, 80, 50))
        
        For i = 0 To 5
            Dim p = points(i)
            g.FillEllipse(brushPoint, p.X - 4, p.Y - 4, 8, 8)
            g.DrawEllipse(penPoint, p.X - 4, p.Y - 4, 8, 8)
            
            ' Draw actual data value above the point
            Dim valStr = monthlyVisits(i).ToString()
            Dim sfVal As New StringFormat()
            sfVal.Alignment = StringAlignment.Center
            g.DrawString(valStr, fontVal, brushVal, p.X, p.Y - 20, sfVal)
        Next
    End Sub

    Private Sub panelChart_Resize(sender As Object, e As EventArgs) Handles panelChart.Resize
        panelChart.Invalidate()
    End Sub

    Private Sub btnPets_Click(sender As Object, e As EventArgs) Handles btnPets.Click
        SetActiveButton(btnPets)
        
        If petRegistry Is Nothing Then
            petRegistry = New PetRegistryControl()
            petRegistry.Dock = DockStyle.Fill
            MainPanel.Controls.Add(petRegistry)
        End If
        
        For Each ctrl As Control In MainPanel.Controls
            If ctrl IsNot petRegistry Then ctrl.Visible = False
        Next
        
        petRegistry.LoadPets()
        petRegistry.Visible = True
        petRegistry.BringToFront()
    End Sub

    Private Sub btnVeterinarians_Click(sender As Object, e As EventArgs) Handles btnVeterinarians.Click
        SetActiveButton(btnVeterinarians)
        
        If vetControl Is Nothing Then
            vetControl = New VeterinariansControl()
            vetControl.Dock = DockStyle.Fill
            MainPanel.Controls.Add(vetControl)
        End If
        
        For Each ctrl As Control In MainPanel.Controls
            If ctrl IsNot vetControl Then ctrl.Visible = False
        Next
        
        vetControl.Visible = True
        vetControl.BringToFront()
    End Sub

    Private Sub HideAllModules()
        For Each ctrl As Control In MainPanel.Controls
            If TypeOf ctrl Is UserControl Then ctrl.Visible = False
        Next
    End Sub

    Private Sub btnVaccinations_Click(sender As Object, e As EventArgs) Handles btnVaccinations.Click
        SetActiveButton(btnVaccinations)
        
        If vacControl Is Nothing Then
            vacControl = New VaccinationControl()
            vacControl.Dock = DockStyle.Fill
            MainPanel.Controls.Add(vacControl)
        End If
        
        For Each ctrl As Control In MainPanel.Controls
            If ctrl IsNot vacControl Then ctrl.Visible = False
        Next
        
        vacControl.LoadVaccinations()
        vacControl.Visible = True
        vacControl.BringToFront()
    End Sub

    Private Sub btnMedicalVisits_Click(sender As Object, e As EventArgs) Handles btnMedicalVisits.Click
        SetActiveButton(btnMedicalVisits)
        
        If medVisitsControl Is Nothing Then
            medVisitsControl = New MedicalVisitsControl()
            medVisitsControl.Dock = DockStyle.Fill
            MainPanel.Controls.Add(medVisitsControl)
        End If
        
        For Each ctrl As Control In MainPanel.Controls
            If ctrl IsNot medVisitsControl Then ctrl.Visible = False
        Next
        
        medVisitsControl.LoadMedicalVisits()
        medVisitsControl.Visible = True
        medVisitsControl.BringToFront()
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        SetActiveButton(btnReports)
        
        If reportsControl Is Nothing Then
            reportsControl = New ReportsControl()
            reportsControl.Dock = DockStyle.Fill
            MainPanel.Controls.Add(reportsControl)
        End If
        
        For Each ctrl As Control In MainPanel.Controls
            If ctrl IsNot reportsControl Then ctrl.Visible = False
        Next
        
        reportsControl.Visible = True
        reportsControl.BringToFront()
    End Sub

    Public Sub ShowPetProfile(petId As Integer)
        ' Hide all current controls
        For Each ctrl As Control In MainPanel.Controls
            ctrl.Visible = False
        Next
        
        Dim profile As New PetProfileControl()
        profile.Dock = DockStyle.Fill
        MainPanel.Controls.Add(profile)
        profile.BringToFront()
        
        profile.LoadPetProfile(petId)
    End Sub

    Public Sub ShowPets()
        btnPets_Click(btnPets, EventArgs.Empty)
    End Sub

    Private Sub btnAddRecord_Click(sender As Object, e As EventArgs) Handles btnAddRecord.Click
        ShowAddPet()
    End Sub

    Public Sub ShowAddPet()
        SetActiveButton(btnPets)
        
        For Each ctrl As Control In MainPanel.Controls
            ctrl.Visible = False
        Next
        
        Dim addPet As New AddNewPetControl()
        addPet.Dock = DockStyle.Fill
        MainPanel.Controls.Add(addPet)
        addPet.BringToFront()
    End Sub

    Public Sub ShowEditPet(petId As Integer)
        SetActiveButton(btnPets)
        
        For Each ctrl As Control In MainPanel.Controls
            ctrl.Visible = False
        Next
        
        Dim editPet As New AddNewPetControl()
        editPet.Dock = DockStyle.Fill
        MainPanel.Controls.Add(editPet)
        editPet.BringToFront()
        
        editPet.LoadPetData(petId)
    End Sub

    Public Sub ShowVaccination()
        btnVaccinations_Click(btnVaccinations, EventArgs.Empty)
    End Sub

    Public Sub ShowRecordVaccination()
        SetActiveButton(btnVaccinations)
        
        For Each ctrl As Control In MainPanel.Controls
            ctrl.Visible = False
        Next
        
        Dim recordVac As New RecordVaccinationControl()
        recordVac.Dock = DockStyle.Fill
        MainPanel.Controls.Add(recordVac)
        recordVac.BringToFront()
    End Sub

    Public Sub ShowMedicalVisits()
        btnMedicalVisits_Click(btnMedicalVisits, EventArgs.Empty)
    End Sub

    Public Sub ShowRecordMedicalVisit()
        SetActiveButton(btnMedicalVisits)
        
        For Each ctrl As Control In MainPanel.Controls
            ctrl.Visible = False
        Next
        
        Dim recordMed As New RecordMedicalVisitControl()
        recordMed.Dock = DockStyle.Fill
        MainPanel.Controls.Add(recordMed)
        recordMed.BringToFront()
    End Sub

    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        If txtSearch.Text = "🔍 Search pets, records..." Then
            txtSearch.Text = ""
            txtSearch.ForeColor = Color.Black
        End If
    End Sub

    Private Sub txtSearch_Leave(sender As Object, e As EventArgs) Handles txtSearch.Leave
        If String.IsNullOrWhiteSpace(txtSearch.Text) Then
            txtSearch.Text = "🔍 Search pets, records..."
            txtSearch.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            
            Dim searchTerm As String = txtSearch.Text.Trim()
            If searchTerm = "🔍 Search pets, records..." Then searchTerm = ""
            
            ShowPets()
            If petRegistry IsNot Nothing Then
                petRegistry.FilterPets(searchTerm)
            End If
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Dim searchTerm As String = txtSearch.Text.Trim()
        If searchTerm = "🔍 Search pets, records..." Then searchTerm = ""
        
        If petRegistry IsNot Nothing AndAlso petRegistry.Visible Then
            petRegistry.FilterPets(searchTerm)
        End If
    End Sub
End Class
