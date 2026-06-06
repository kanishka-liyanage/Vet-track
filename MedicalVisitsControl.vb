Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class MedicalVisitsControl
    Inherits UserControl

    Private lblTitle As Label
    Private lblSubtitle As Label
    Private btnRecord As RoundedButton
    
    Private cardScheduled As RoundedPanel
    Private cardInProgress As RoundedPanel
    Private cardSurgeries As RoundedPanel
    Private cardTotal As RoundedPanel

    Private pnlFilters As Panel
    Private pnlGrid As RoundedPanel
    Private flpRows As FlowLayoutPanel
    Private pnlPagination As Panel
    
    Private pnlTrends As RoundedPanel
    Private pnlLab As RoundedPanel

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.AutoScroll = True
        Me.Dock = DockStyle.Fill

        lblTitle = New Label()
        lblTitle.Text = "Medical Visits"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 20, 20)
        lblTitle.Location = New Point(30, 20)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        lblSubtitle = New Label()
        lblSubtitle.Text = "Manage and track all patient appointments and history."
        lblSubtitle.Font = New Font("Segoe UI", 11)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(35, 75)
        lblSubtitle.AutoSize = True
        Me.Controls.Add(lblSubtitle)

        btnRecord = New RoundedButton()
        btnRecord.Text = "⊕ Record New Visit"
        btnRecord.Size = New Size(180, 40)
        btnRecord.Location = New Point(850, 25)
        btnRecord.CornerRadius = 10
        btnRecord.BackColor = Color.FromArgb(45, 110, 75)
        btnRecord.ForeColor = Color.White
        btnRecord.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        AddHandler btnRecord.Click, AddressOf btnRecord_Click
        Me.Controls.Add(btnRecord)

        SetupSummaryCards()
        SetupFilters()
        SetupGrid()
        SetupBottomWidgets()

        Dim spacer = New Label()
        spacer.Location = New Point(30, 1050)
        spacer.Height = 50
        Me.Controls.Add(spacer)
    End Sub

    Private Function CreateSummaryCard(title As String, val As String, iconStr As String, iconBg As Color, iconFg As Color) As RoundedPanel
        Dim p = New RoundedPanel()
        p.BackColor = Color.White
        p.Size = New Size(240, 100)
        p.CornerRadius = 10
        p.BorderSize = 1
        p.BorderColor = Color.FromArgb(230, 230, 230)

        Dim pnlIcon = New RoundedPanel()
        pnlIcon.BackColor = iconBg
        pnlIcon.Size = New Size(40, 40)
        pnlIcon.Location = New Point(20, 30)
        pnlIcon.CornerRadius = 20
        p.Controls.Add(pnlIcon)
        
        Dim lblI = New Label()
        lblI.Text = iconStr
        lblI.Font = New Font("Segoe UI", 12)
        lblI.ForeColor = iconFg
        lblI.AutoSize = True
        lblI.Location = New Point(8, 8)
        pnlIcon.Controls.Add(lblI)

        Dim lblT = New Label()
        lblT.Text = title
        lblT.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblT.ForeColor = Color.FromArgb(60, 60, 60)
        lblT.Location = New Point(75, 30)
        lblT.AutoSize = True
        p.Controls.Add(lblT)

        Dim lblV = New Label()
        lblV.Name = "lblValue"
        lblV.Text = val
        lblV.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblV.ForeColor = Color.Black
        lblV.Location = New Point(70, 45)
        lblV.AutoSize = True
        p.Controls.Add(lblV)

        Me.Controls.Add(p)
        Return p
    End Function

    Private Sub btnRecord_Click(sender As Object, e As EventArgs)
        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowRecordMedicalVisit()
        End If
    End Sub

    Private Sub SetupSummaryCards()
        cardScheduled = CreateSummaryCard("Scheduled Today", "12", "📅", Color.FromArgb(180, 240, 210), Color.FromArgb(20, 80, 50))
        cardScheduled.Location = New Point(30, 110)
        
        cardInProgress = CreateSummaryCard("In Progress", "3", "⏱", Color.FromArgb(160, 240, 255), Color.Teal)
        cardInProgress.Location = New Point(290, 110)

        cardSurgeries = CreateSummaryCard("Surgeries", "5", "✂", Color.FromArgb(255, 220, 180), Color.FromArgb(180, 80, 0))
        cardSurgeries.Location = New Point(550, 110)
        
        cardTotal = CreateSummaryCard("Total Visits", "148", "🕒", Color.FromArgb(230, 230, 230), Color.FromArgb(60, 60, 60))
        cardTotal.Location = New Point(810, 110)
    End Sub

    Private Sub SetupFilters()
        pnlFilters = New Panel()
        pnlFilters.Location = New Point(30, 230)
        pnlFilters.Size = New Size(1000, 50)
        pnlFilters.BackColor = Color.FromArgb(245, 247, 246)
        Me.Controls.Add(pnlFilters)

        Dim lblIcon = New Label()
        lblIcon.Text = "≡ Filters:"
        lblIcon.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblIcon.ForeColor = Color.DimGray
        lblIcon.Location = New Point(15, 15)
        lblIcon.AutoSize = True
        pnlFilters.Controls.Add(lblIcon)

        CreateDropdown(pnlFilters, "All Statuses", 90)
        CreateDropdown(pnlFilters, "Any Reason", 220)
        CreateDropdown(pnlFilters, "Date: Newest First", 350)

        Dim btnDownload = New Label()
        btnDownload.Text = "🖨️ Export"
        btnDownload.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnDownload.ForeColor = Color.DimGray
        btnDownload.Location = New Point(900, 15)
        btnDownload.AutoSize = True
        btnDownload.Name = "btnDownload"
        pnlFilters.Controls.Add(btnDownload)
    End Sub

    Private Sub CreateDropdown(parent As Control, valStr As String, x As Integer)
        Dim lV = New Label()
        lV.Text = valStr & "  ˅"
        lV.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lV.ForeColor = Color.FromArgb(45, 110, 75)
        lV.Location = New Point(x, 15)
        lV.AutoSize = True
        parent.Controls.Add(lV)
    End Sub

    Private Sub SetupGrid()
        pnlGrid = New RoundedPanel()
        pnlGrid.BackColor = Color.White
        pnlGrid.Location = New Point(30, 280)
        pnlGrid.Size = New Size(1000, 460)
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
        
        Dim headers = {"Patient", "Visit Date", "Veterinarian", "Status"}
        Dim headerX = {70, 350, 600, 800}
        
        For i = 0 To 3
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
        flpRows.Size = New Size(1000, 350)
        flpRows.AutoScroll = False
        pnlGrid.Controls.Add(flpRows)
        ' Pagination
        pnlPagination = New Panel()
        pnlPagination.Size = New Size(1000, 50)
        pnlPagination.Location = New Point(0, 410)
        pnlGrid.Controls.Add(pnlPagination)

        Dim lblPag = New Label()
        lblPag.Name = "lblPagination"
        lblPag.Text = "Loading visits..."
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

        ' Load actual data
        LoadMedicalVisits()
    End Sub

    Private Sub SetupBottomWidgets()
        pnlTrends = New RoundedPanel()
        pnlTrends.BackColor = Color.White
        pnlTrends.Size = New Size(650, 250)
        pnlTrends.Location = New Point(30, 760)
        pnlTrends.CornerRadius = 15
        pnlTrends.BorderSize = 1
        pnlTrends.BorderColor = Color.FromArgb(230, 230, 230)
        Me.Controls.Add(pnlTrends)
        
        Dim lT = New Label()
        lT.Text = "📊 Clinical Trends"
        lT.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lT.ForeColor = Color.Black
        lT.Location = New Point(20, 20)
        lT.AutoSize = True
        pnlTrends.Controls.Add(lT)
        
        Dim lP = New Label()
        lP.Text = "(Chart visualization will appear here)"
        lP.Font = New Font("Segoe UI", 10)
        lP.ForeColor = Color.Silver
        lP.Location = New Point(200, 120)
        lP.AutoSize = True
        pnlTrends.Controls.Add(lP)

        pnlLab = New RoundedPanel()
        pnlLab.BackColor = Color.FromArgb(255, 235, 235)
        pnlLab.Size = New Size(330, 250)
        pnlLab.Location = New Point(700, 760)
        pnlLab.CornerRadius = 15
        pnlLab.BorderSize = 1
        pnlLab.BorderColor = Color.FromArgb(250, 210, 210)
        Me.Controls.Add(pnlLab)
        
        Dim lL = New Label()
        lL.Text = "⚠ Pending Lab Results"
        lL.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lL.ForeColor = Color.DarkRed
        lL.Location = New Point(20, 20)
        lL.AutoSize = True
        pnlLab.Controls.Add(lL)
        
        Dim item1 = New RoundedPanel()
        item1.BackColor = Color.FromArgb(255, 245, 245)
        item1.Size = New Size(290, 60)
        item1.Location = New Point(20, 60)
        item1.CornerRadius = 8
        pnlLab.Controls.Add(item1)
        
        Dim li1 = New Label()
        li1.Text = "Cooper (Labrador)" & vbCrLf & "Blood Work - Urgent"
        li1.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        li1.ForeColor = Color.DarkRed
        li1.Location = New Point(10, 10)
        li1.AutoSize = True
        item1.Controls.Add(li1)
    End Sub

    Private Sub MedicalVisitsControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If cardScheduled Is Nothing Then Return
        
        Dim mainW = Me.Width - 60
        btnRecord.Location = New Point(mainW + 30 - btnRecord.Width, 25)
        
        Dim cardGap = 20
        Dim cardW = (mainW - (cardGap * 3)) \ 4
        
        If cardW < 180 Then cardW = 180
        
        cardScheduled.Width = cardW
        cardInProgress.Width = cardW
        cardInProgress.Location = New Point(cardScheduled.Right + cardGap, 110)
        cardSurgeries.Width = cardW
        cardSurgeries.Location = New Point(cardInProgress.Right + cardGap, 110)
        cardTotal.Width = cardW
        cardTotal.Location = New Point(cardSurgeries.Right + cardGap, 110)
        
        pnlFilters.Width = mainW
        Dim btnDownload = pnlFilters.Controls("btnDownload")
        If btnDownload IsNot Nothing Then
            btnDownload.Location = New Point(pnlFilters.Width - 40, 15)
        End If
        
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

        Dim hdr = pnlGrid.Controls(0)
        Dim w = mainW
        For Each c As Control In hdr.Controls
            If c.Name = "hdr0" Then c.Location = New Point(70, 15)
            If c.Name = "hdr1" Then c.Location = New Point(CInt(w * 0.35), 15)
            If c.Name = "hdr2" Then c.Location = New Point(CInt(w * 0.60), 15)
            If c.Name = "hdr3" Then c.Location = New Point(CInt(w * 0.80), 15)
        Next

        Dim labW = 330
        Dim trendsW = mainW - labW - 20
        If trendsW < 300 Then trendsW = 300
        
        pnlTrends.Width = trendsW
        pnlLab.Location = New Point(pnlTrends.Right + 20, 760)
    End Sub
    Public Sub LoadMedicalVisits()
        If flpRows Is Nothing Then Return
        
        If Program.CurrentUserRole = "Owner" Then
            btnRecord.Visible = False
        End If
        
        flpRows.Controls.Clear()
        
        Dim list = MedicalVisitRepository.GetAllMedicalVisits()
        
        Try
            Dim schedCount = list.Where(Function(v) v.VisitDate.Date > DateTime.Today).Count()
            Dim progCount = list.Where(Function(v) v.VisitDate.Date = DateTime.Today).Count()
            
            Dim surgCount = 0
            For Each v In list
                If Not String.IsNullOrEmpty(v.Treatment) AndAlso v.Treatment.IndexOf("Surgery", StringComparison.OrdinalIgnoreCase) >= 0 Then
                    surgCount += 1
                End If
            Next

            Dim totalCount = list.Count()

            If pnlPagination IsNot Nothing AndAlso pnlPagination.Controls.ContainsKey("lblPagination") Then
                pnlPagination.Controls("lblPagination").Text = $"Showing {list.Count} of {list.Count} visits"
            End If

            If cardScheduled IsNot Nothing Then
                Dim lbl = cardScheduled.Controls.OfType(Of Label).FirstOrDefault(Function(l) l.Font.Size = 18)
                If lbl IsNot Nothing Then lbl.Text = schedCount.ToString()
            End If
            If cardInProgress IsNot Nothing Then
                Dim lbl = cardInProgress.Controls.OfType(Of Label).FirstOrDefault(Function(l) l.Font.Size = 18)
                If lbl IsNot Nothing Then lbl.Text = progCount.ToString()
            End If
            If cardSurgeries IsNot Nothing Then
                Dim lbl = cardSurgeries.Controls.OfType(Of Label).FirstOrDefault(Function(l) l.Font.Size = 18)
                If lbl IsNot Nothing Then lbl.Text = surgCount.ToString()
            End If
            If cardTotal IsNot Nothing Then
                Dim lbl = cardTotal.Controls.OfType(Of Label).FirstOrDefault(Function(l) l.Font.Size = 18)
                If lbl IsNot Nothing Then lbl.Text = totalCount.ToString()
            End If
        Catch ex As Exception
            If cardTotal IsNot Nothing Then
                Dim lbl = cardTotal.Controls.OfType(Of Label).FirstOrDefault(Function(l) l.Font.Size = 18)
                If lbl IsNot Nothing Then lbl.Text = "ERR"
            End If
        End Try

        For Each v In list
            Dim row = New MedicalVisitRowControl()
            Dim status = "Completed"
            If v.VisitDate.Date = DateTime.Today Then
                status = "In Progress"
            ElseIf v.VisitDate.Date > DateTime.Today Then
                status = "Scheduled"
            End If
            
            Dim dateStr = v.VisitDate.ToString("MMM dd, yyyy, hh:mm tt")
            
            Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\.gemini\antigravity-ide\brain\2e9de07f-c320-4294-8755-77e5abae055d\"
            Dim imgPath As String = v.ImagePath
            If String.IsNullOrEmpty(imgPath) OrElse Not System.IO.File.Exists(imgPath) Then
                If Not String.IsNullOrEmpty(v.Species) Then
                    If v.Species = "Cat" Then
                        imgPath = appData & "pet_cat_tabby_1780688474709.png"
                    ElseIf v.Species = "Bird" Then
                        imgPath = appData & "pet_bird_parrot_1780688486631.png"
                    ElseIf v.Species = "Cow" Then
                        imgPath = appData & "pet_cow_dairy_1780688534996.png"
                    Else
                        imgPath = appData & "pet_dog_golden_1780688463577.png"
                    End If
                End If
            End If
            
            row.SetData(v.PetName, v.PetBreed, dateStr, v.Doctor, status, imgPath)
            row.Width = flpRows.Width - 10 ' Ensure width matches on load
            flpRows.Controls.Add(row)
        Next
    End Sub
End Class
