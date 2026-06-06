Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class VaccinationControl
    Inherits UserControl

    Private lblTitle As Label
    
    Private cardCompleted As RoundedPanel
    Private cardUpcoming As RoundedPanel
    Private cardOverdue As RoundedPanel

    Private pnlFilters As Panel
    Private btnRecord As RoundedButton

    Private pnlGrid As RoundedPanel
    Private flpRows As FlowLayoutPanel
    Private pnlPagination As Panel
    
    Private pnlAlert As RoundedPanel
    Private pnlTip As RoundedPanel

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.AutoScroll = True
        Me.Dock = DockStyle.Fill

        lblTitle = New Label()
        lblTitle.Text = "Vaccination Tracking"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 80, 50)
        lblTitle.Location = New Point(30, 20)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        SetupSummaryCards()
        SetupFilters()
        SetupGrid()
        SetupAlerts()

        Dim spacer = New Label()
        spacer.Location = New Point(30, 1050)
        spacer.Height = 50
        Me.Controls.Add(spacer)
    End Sub

    Private Function CreateSummaryCard(title As String, val As String, subVal As String, highlight As Color, iconStr As String, iconBg As Color) As RoundedPanel
        Dim p = New RoundedPanel()
        p.BackColor = Color.White
        p.Size = New Size(300, 140)
        p.CornerRadius = 15
        p.HighlightColor = highlight
        p.HighlightWidth = 6
        p.BorderSize = 1
        p.BorderColor = Color.FromArgb(230, 230, 230)

        Dim lblT = New Label()
        lblT.Text = title.ToUpper()
        lblT.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblT.ForeColor = Color.DimGray
        lblT.Location = New Point(25, 25)
        lblT.AutoSize = True
        p.Controls.Add(lblT)

        Dim pnlIcon = New RoundedPanel()
        pnlIcon.BackColor = iconBg
        pnlIcon.Size = New Size(36, 36)
        pnlIcon.Location = New Point(240, 20)
        pnlIcon.CornerRadius = 18
        p.Controls.Add(pnlIcon)
        
        Dim lblI = New Label()
        lblI.Text = iconStr
        lblI.Font = New Font("Segoe UI", 12)
        lblI.ForeColor = highlight
        lblI.AutoSize = True
        lblI.Location = New Point(5, 5)
        pnlIcon.Controls.Add(lblI)

        Dim lblV = New Label()
        lblV.Name = "lblValue"
        lblV.Text = val
        lblV.Font = New Font("Segoe UI", 28, FontStyle.Bold)
        lblV.ForeColor = highlight
        lblV.Location = New Point(20, 45)
        lblV.AutoSize = True
        lblV.Padding = New Padding(0, 0, 0, 10)
        p.Controls.Add(lblV)

        Dim lblS = New Label()
        lblS.Text = subVal
        lblS.Font = New Font("Segoe UI", 9)
        lblS.ForeColor = Color.DimGray
        lblS.Location = New Point(25, 110)
        lblS.AutoSize = True
        p.Controls.Add(lblS)

        Me.Controls.Add(p)
        Return p
    End Function

    Private Sub SetupSummaryCards()
        cardCompleted = CreateSummaryCard("Completed", "124", "Vaccinations This Month", Color.FromArgb(20, 80, 50), "✓", Color.FromArgb(180, 240, 210))
        cardCompleted.Location = New Point(30, 80)
        
        cardUpcoming = CreateSummaryCard("Upcoming", "42", "In Next 7 Days", Color.Teal, "📅", Color.FromArgb(200, 240, 240))
        cardUpcoming.Location = New Point(350, 80)

        cardOverdue = CreateSummaryCard("Overdue", "08", "Immediate Action Required", Color.DarkRed, "!", Color.FromArgb(255, 200, 200))
        cardOverdue.Location = New Point(670, 80)
    End Sub

    Private Sub SetupFilters()
        pnlFilters = New Panel()
        pnlFilters.Location = New Point(30, 240)
        pnlFilters.Size = New Size(1000, 50)
        Me.Controls.Add(pnlFilters)

        CreateDropdown(pnlFilters, "All Species", 0)
        CreateDropdown(pnlFilters, "All Types", 130)
        CreateDropdown(pnlFilters, "Any Status", 260)

        Dim btnFilter = New RoundedButton()
        btnFilter.Text = "⚡"
        btnFilter.Size = New Size(40, 36)
        btnFilter.Location = New Point(390, 7)
        btnFilter.CornerRadius = 8
        btnFilter.BackColor = Color.FromArgb(235, 240, 238)
        btnFilter.ForeColor = Color.DimGray
        pnlFilters.Controls.Add(btnFilter)

        btnRecord = New RoundedButton()
        btnRecord.Text = "💉 Record New Vaccination"
        btnRecord.Size = New Size(220, 40)
        btnRecord.Location = New Point(pnlFilters.Width - 220, 10)
        btnRecord.CornerRadius = 10
        btnRecord.BackColor = Color.FromArgb(20, 80, 50)
        btnRecord.ForeColor = Color.White
        btnRecord.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        AddHandler btnRecord.Click, AddressOf btnRecord_Click
        pnlFilters.Controls.Add(btnRecord)
    End Sub

    Private Sub btnRecord_Click(sender As Object, e As EventArgs)
        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowRecordVaccination()
        End If
    End Sub

    Private Sub CreateDropdown(parent As Control, valStr As String, x As Integer)
        Dim p = New RoundedPanel()
        p.BackColor = Color.White
        p.Size = New Size(115, 36)
        p.Location = New Point(x, 7)
        p.CornerRadius = 8
        p.BorderSize = 1
        p.BorderColor = Color.Silver
        parent.Controls.Add(p)

        Dim lV = New Label()
        lV.Text = valStr & "  ˅"
        lV.Font = New Font("Segoe UI", 9)
        lV.ForeColor = Color.FromArgb(60, 60, 60)
        lV.Location = New Point(10, 10)
        lV.AutoSize = True
        p.Controls.Add(lV)
    End Sub

    Private Sub SetupGrid()
        pnlGrid = New RoundedPanel()
        pnlGrid.BackColor = Color.White
        pnlGrid.Location = New Point(30, 300)
        pnlGrid.Size = New Size(1000, 500)
        pnlGrid.CornerRadius = 15
        pnlGrid.BorderSize = 1
        pnlGrid.BorderColor = Color.FromArgb(230, 230, 230)
        Me.Controls.Add(pnlGrid)

        ' Header
        Dim pnlHeader = New Panel()
        pnlHeader.BackColor = Color.FromArgb(245, 247, 246)
        pnlHeader.Size = New Size(1000, 50)
        pnlHeader.Location = New Point(0, 0)
        pnlGrid.Controls.Add(pnlHeader)
        
        Dim headers = {"Pet Name", "Vaccine Type", "Administered", "Next Due", "Status", "Owner Contact", "Actions"}
        Dim headerX = {70, 220, 380, 520, 650, 780, 900}
        
        For i = 0 To 6
            Dim l = New Label()
            l.Text = headers(i)
            l.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            l.ForeColor = Color.DimGray
            l.Location = New Point(headerX(i), 15)
            l.AutoSize = True
            l.Name = "hdr" & i
            pnlHeader.Controls.Add(l)
        Next

        flpRows = New FlowLayoutPanel()
        flpRows.Location = New Point(0, 50)
        flpRows.Size = New Size(1000, 400)
        flpRows.AutoScroll = False
        pnlGrid.Controls.Add(flpRows)

        ' Load actual data
        LoadVaccinations()

        ' Pagination
        pnlPagination = New Panel()
        pnlPagination.Size = New Size(1000, 50)
        pnlPagination.Location = New Point(0, 450)
        pnlGrid.Controls.Add(pnlPagination)

        Dim lblPag = New Label()
        lblPag.Text = "Showing 1-10 of 24 vaccinations"
        lblPag.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblPag.ForeColor = Color.DimGray
        lblPag.Location = New Point(25, 15)
        lblPag.AutoSize = True
        pnlPagination.Controls.Add(lblPag)
        
        Dim btnGroup = New RoundedPanel()
        btnGroup.BackColor = Color.White
        btnGroup.Size = New Size(200, 30)
        btnGroup.Name = "pnlPagBtns"
        btnGroup.Location = New Point(770, 10)
        pnlPagination.Controls.Add(btnGroup)
    End Sub

    Private Sub SetupAlerts()
        pnlAlert = New RoundedPanel()
        pnlAlert.BackColor = Color.FromArgb(45, 110, 75)
        pnlAlert.Size = New Size(490, 100)
        pnlAlert.Location = New Point(30, 830)
        pnlAlert.CornerRadius = 15
        Me.Controls.Add(pnlAlert)
        
        Dim lA = New Label()
        lA.Text = "CLINIC ALERT" & vbCrLf & "Seasonal influenza cases are rising in your area." & vbCrLf & "Consider recommending canine flu boosters to" & vbCrLf & "all high-risk patients."
        lA.Font = New Font("Segoe UI", 9)
        lA.ForeColor = Color.White
        lA.Location = New Point(90, 20)
        lA.AutoSize = True
        pnlAlert.Controls.Add(lA)

        pnlTip = New RoundedPanel()
        pnlTip.BackColor = Color.FromArgb(160, 240, 240)
        pnlTip.Size = New Size(490, 100)
        pnlTip.Location = New Point(540, 830)
        pnlTip.CornerRadius = 15
        Me.Controls.Add(pnlTip)
        
        Dim lT = New Label()
        lT.Text = "MANAGEMENT TIP" & vbCrLf & "Automated text reminders have increased" & vbCrLf & "vaccination compliance by 32% this quarter." & vbCrLf & "Check settings for new templates."
        lT.Font = New Font("Segoe UI", 9)
        lT.ForeColor = Color.FromArgb(10, 80, 80)
        lT.Location = New Point(90, 20)
        lT.AutoSize = True
        pnlTip.Controls.Add(lT)
    End Sub

    Private Sub VaccinationControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If cardCompleted Is Nothing Then Return
        
        Dim mainW = Me.Width - 60
        Dim cardW = (mainW - 40) \ 3
        
        If cardW < 200 Then cardW = 200
        
        cardCompleted.Width = cardW
        cardUpcoming.Width = cardW
        cardUpcoming.Location = New Point(cardCompleted.Right + 20, 80)
        cardOverdue.Width = cardW
        cardOverdue.Location = New Point(cardUpcoming.Right + 20, 80)
        
        pnlFilters.Width = mainW
        btnRecord.Location = New Point(pnlFilters.Width - btnRecord.Width, 10)
        
        pnlGrid.Width = mainW
        pnlGrid.Controls(0).Width = mainW ' Header
        flpRows.Width = mainW
        pnlPagination.Width = mainW
        
        For Each row As Control In flpRows.Controls
            row.Width = mainW
        Next
        
        Dim pnlPagBtns = pnlPagination.Controls("pnlPagBtns")
        If pnlPagBtns IsNot Nothing Then
            pnlPagBtns.Location = New Point(pnlPagination.Width - pnlPagBtns.Width - 20, 10)
        End If

        ' Distribute Headers inside pnlHeader
        Dim hdr = pnlGrid.Controls(0)
        Dim w = mainW
        For Each c As Control In hdr.Controls
            If c.Name = "hdr0" Then c.Location = New Point(70, 15)
            If c.Name = "hdr1" Then c.Location = New Point(CInt(w * 0.22), 15)
            If c.Name = "hdr2" Then c.Location = New Point(CInt(w * 0.38), 15)
            If c.Name = "hdr3" Then c.Location = New Point(CInt(w * 0.52), 15)
            If c.Name = "hdr4" Then c.Location = New Point(CInt(w * 0.65), 15)
            If c.Name = "hdr5" Then c.Location = New Point(CInt(w * 0.78), 15)
            If c.Name = "hdr6" Then c.Location = New Point(w - 90, 15)
        Next

        Dim alertW = (mainW - 20) \ 2
        pnlAlert.Width = alertW
        pnlTip.Width = alertW
        pnlTip.Location = New Point(pnlAlert.Right + 20, pnlAlert.Top)
    End Sub

    Public Sub LoadVaccinations()
        If flpRows Is Nothing Then Return
        
        If Program.CurrentUserRole = "Owner" Then
            btnRecord.Visible = False
        End If

        flpRows.Controls.Clear()
        
        Dim list = VaccinationRepository.GetAllVaccinations()
        
        Dim compCount = list.Where(Function(v) v.DateAdministered.Month = DateTime.Now.Month AndAlso v.DateAdministered.Year = DateTime.Now.Year).Count()
        Dim upcCount = list.Where(Function(v) v.Status = "Due Soon").Count()
        Dim ovdCount = list.Where(Function(v) v.Status = "Overdue").Count()

        If cardCompleted IsNot Nothing AndAlso cardCompleted.Controls.ContainsKey("lblValue") Then
            cardCompleted.Controls("lblValue").Text = compCount.ToString("D2")
        End If
        If cardUpcoming IsNot Nothing AndAlso cardUpcoming.Controls.ContainsKey("lblValue") Then
            cardUpcoming.Controls("lblValue").Text = upcCount.ToString("D2")
        End If
        If cardOverdue IsNot Nothing AndAlso cardOverdue.Controls.ContainsKey("lblValue") Then
            cardOverdue.Controls("lblValue").Text = ovdCount.ToString("D2")
        End If

        For Each v In list
            Dim row = New VaccinationRowControl()
            Dim cStatus As Color
            If v.Status = "Overdue" Then
                cStatus = Color.DarkRed
            ElseIf v.Status = "Due Soon" Then
                cStatus = Color.FromArgb(180, 100, 0)
            Else
                cStatus = Color.FromArgb(20, 80, 50)
            End If
            
            Dim vNameParts = v.VaccineName.Split(New Char() {" "c}, 2)
            Dim v1 = vNameParts(0)
            Dim v2 = If(vNameParts.Length > 1, vNameParts(1), "")
            
            Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\.gemini\antigravity-ide\brain\2e9de07f-c320-4294-8755-77e5abae055d\"
            Dim imgPath As String = v.ImagePath
            If String.IsNullOrEmpty(imgPath) OrElse Not System.IO.File.Exists(imgPath) Then
                If v.PetSpecies = "Cat" Then
                    imgPath = appData & "pet_cat_tabby_1780688474709.png"
                ElseIf v.PetSpecies = "Bird" Then
                    imgPath = appData & "pet_bird_parrot_1780688486631.png"
                ElseIf v.PetSpecies = "Cow" Then
                    imgPath = appData & "pet_cow_dairy_1780688534996.png"
                Else
                    imgPath = appData & "pet_dog_golden_1780688463577.png"
                End If
            End If
            
            row.SetData(v.PetName, v.PetBreed, v1, v2, v.DateAdministered.ToString("MMM dd, yyyy"), v.NextDueDate.ToString("MMM dd"), v.NextDueDate.ToString("yyyy"), v.Status, v.OwnerName, v.OwnerContact, cStatus, imgPath)
            row.Width = flpRows.Width - 10 ' Ensure width matches on load
            flpRows.Controls.Add(row)
        Next
    End Sub
End Class
