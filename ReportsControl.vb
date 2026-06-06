Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class ReportsControl
    Inherits UserControl

    Private lblTitle As Label
    Private lblSubtitle As Label
    Private btnGenerate As RoundedButton
    
    Private cardPatients As RoundedPanel
    Private cardRevenue As RoundedPanel
    Private cardDuration As RoundedPanel

    Private pnlGrid As RoundedPanel
    Private flpRows As FlowLayoutPanel
    
    Private printFeed As List(Of Tuple(Of DateTime, String, String, String, String))
    Private printIndex As Integer

    Public Sub New()
        Me.BackColor = Color.FromArgb(248, 250, 252)
        Me.AutoScroll = True
        Me.Dock = DockStyle.Fill

        lblTitle = New Label()
        lblTitle.Text = "Clinic Reports & Analytics"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 20, 20)
        lblTitle.Location = New Point(30, 20)
        lblTitle.AutoSize = True
        Me.Controls.Add(lblTitle)

        lblSubtitle = New Label()
        lblSubtitle.Text = "Analyze total vaccinations, medical visits, and total pet records across the clinic."
        lblSubtitle.Font = New Font("Segoe UI", 11)
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(35, 65)
        lblSubtitle.AutoSize = True
        Me.Controls.Add(lblSubtitle)

        btnGenerate = New RoundedButton()
        btnGenerate.Text = "📊 Download Report"
        btnGenerate.Size = New Size(160, 35)
        btnGenerate.Location = New Point(800, 25)
        btnGenerate.CornerRadius = 10
        btnGenerate.BackColor = Color.FromArgb(20, 80, 50)
        btnGenerate.ForeColor = Color.White
        btnGenerate.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        Me.Controls.Add(btnGenerate)
        AddHandler btnGenerate.Click, AddressOf btnGenerate_Click

        SetupSummaryCards()
        SetupGrid()

        Dim spacer = New Label()
        spacer.Location = New Point(30, 950)
        spacer.Height = 50
        Me.Controls.Add(spacer)
    End Sub

    Private Function CreateSummaryCard(title As String, val As String, stat As String, iconStr As String, iconBg As Color, iconFg As Color, Optional statRed As Boolean = False) As RoundedPanel
        Dim p = New RoundedPanel()
        p.BackColor = Color.White
        p.Size = New Size(230, 120)
        p.CornerRadius = 10
        p.BorderSize = 1
        p.BorderColor = Color.FromArgb(230, 230, 230)

        Dim pnlIcon = New RoundedPanel()
        pnlIcon.BackColor = iconBg
        pnlIcon.Size = New Size(32, 32)
        pnlIcon.Location = New Point(20, 20)
        pnlIcon.CornerRadius = 8
        p.Controls.Add(pnlIcon)
        
        Dim lblI = New Label()
        lblI.Text = iconStr
        lblI.Font = New Font("Segoe UI", 12)
        lblI.ForeColor = iconFg
        lblI.AutoSize = True
        lblI.Location = New Point(4, 4)
        pnlIcon.Controls.Add(lblI)
        
        Dim lblStat = New Label()
        lblStat.Text = stat
        lblStat.Font = New Font("Segoe UI", 9)
        If statRed Then
            lblStat.ForeColor = Color.DarkRed
        Else
            lblStat.ForeColor = Color.DimGray
        End If
        lblStat.Location = New Point(120, 25)
        lblStat.AutoSize = True
        lblStat.Name = "lblStat"
        p.Controls.Add(lblStat)

        Dim lblT = New Label()
        lblT.Text = title
        lblT.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblT.ForeColor = Color.DimGray
        lblT.Location = New Point(20, 65)
        lblT.AutoSize = True
        p.Controls.Add(lblT)

        Dim lblV = New Label()
        lblV.Text = val
        lblV.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        lblV.ForeColor = Color.Black
        lblV.Location = New Point(15, 80)
        lblV.AutoSize = True
        p.Controls.Add(lblV)

        Me.Controls.Add(p)
        Return p
    End Function

    Private Sub SetupSummaryCards()
        Dim totalPets = PetRepository.GetAllPets().Count
        Dim totalVaccinations = VaccinationRepository.GetAllVaccinations().Count
        Dim totalVisits = MedicalVisitRepository.GetAllMedicalVisits().Count

        cardPatients = CreateSummaryCard("Total Pet Records", totalPets.ToString(), "All Time", "👥", Color.FromArgb(45, 110, 75), Color.White)
        cardPatients.Location = New Point(30, 110)
        
        cardRevenue = CreateSummaryCard("Total Vaccinations", totalVaccinations.ToString(), "All Time", "💉", Color.FromArgb(160, 240, 255), Color.Teal)
        cardRevenue.Location = New Point(280, 110)

        cardDuration = CreateSummaryCard("Total Medical Visits", totalVisits.ToString(), "All Time", "🏥", Color.FromArgb(255, 230, 210), Color.DarkRed, False)
        cardDuration.Location = New Point(530, 110)
    End Sub

    Private Sub SetupGrid()
        pnlGrid = New RoundedPanel()
        pnlGrid.BackColor = Color.White
        pnlGrid.Location = New Point(30, 260)
        pnlGrid.Size = New Size(1000, 420)
        pnlGrid.CornerRadius = 15
        pnlGrid.BorderSize = 1
        pnlGrid.BorderColor = Color.FromArgb(230, 230, 230)
        Me.Controls.Add(pnlGrid)

        ' Header Area
        Dim lblH = New Label()
        lblH.Text = "Recent Activity"
        lblH.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblH.Location = New Point(25, 20)
        lblH.AutoSize = True
        pnlGrid.Controls.Add(lblH)
        
        Dim lblLink = New Label()
        lblLink.Text = "View Archive ↗"
        lblLink.Font = New Font("Segoe UI", 10)
        lblLink.ForeColor = Color.Teal
        lblLink.Location = New Point(850, 25)
        lblLink.AutoSize = True
        lblLink.Name = "lblLink"
        pnlGrid.Controls.Add(lblLink)

        Dim pnlHeader = New Panel()
        pnlHeader.BackColor = Color.FromArgb(245, 247, 246)
        pnlHeader.Size = New Size(1000, 40)
        pnlHeader.Location = New Point(0, 60)
        pnlGrid.Controls.Add(pnlHeader)
        
        Dim headers = {"Record Name", "Type", "Date", "Status"}
        Dim headerX = {25, 450, 650, 820}
        
        For i = 0 To 3
            Dim l = New Label()
            l.Text = headers(i)
            l.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            l.ForeColor = Color.DimGray
            l.Location = New Point(headerX(i), 12)
            l.AutoSize = True
            l.Name = "hdr" & i
            pnlHeader.Controls.Add(l)
        Next

        flpRows = New FlowLayoutPanel()
        flpRows.Location = New Point(0, 100)
        flpRows.Size = New Size(1000, 310)
        flpRows.AutoScroll = True
        pnlGrid.Controls.Add(flpRows)

        ' Fetch Data
        Dim visits = MedicalVisitRepository.GetAllMedicalVisits()
        Dim vaccinations = VaccinationRepository.GetAllVaccinations()

        Dim feed As New List(Of Tuple(Of DateTime, String, String, String, String))

        For Each v In visits
            feed.Add(New Tuple(Of DateTime, String, String, String, String)(v.VisitDate, "Visit: " & v.PetName & " - " & v.Treatment, "🏥", "Medical Visit", "Completed"))
        Next

        For Each v In vaccinations
            feed.Add(New Tuple(Of DateTime, String, String, String, String)(v.DateAdministered, "Vaccine: " & v.PetName & " - " & v.VaccineName, "💉", "Vaccination", v.Status))
        Next

        feed = feed.OrderByDescending(Function(x) x.Item1).ToList()

        For Each item In feed
            Dim row = New ReportRowControl()
            row.SetData(item.Item2, item.Item3, item.Item4, item.Item1.ToString("MMM dd, yyyy"), item.Item5)
            flpRows.Controls.Add(row)
        Next
    End Sub


    Private Sub ReportsControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If cardPatients Is Nothing Then Return
        
        Dim mainW = Me.Width - 60
        btnGenerate.Location = New Point(mainW + 30 - btnGenerate.Width, 25)
        
        Dim cardGap = 20
        Dim cardW = (mainW - (cardGap * 2)) \ 3
        
        If cardW < 200 Then cardW = 200
        
        cardPatients.Width = cardW
        Dim stat1 = cardPatients.Controls("lblStat")
        If stat1 IsNot Nothing Then stat1.Location = New Point(cardW - stat1.Width - 15, 25)

        cardRevenue.Width = cardW
        cardRevenue.Location = New Point(cardPatients.Right + cardGap, 110)
        Dim stat2 = cardRevenue.Controls("lblStat")
        If stat2 IsNot Nothing Then stat2.Location = New Point(cardW - stat2.Width - 15, 25)

        cardDuration.Width = cardW
        cardDuration.Location = New Point(cardRevenue.Right + cardGap, 110)
        Dim stat3 = cardDuration.Controls("lblStat")
        If stat3 IsNot Nothing Then stat3.Location = New Point(cardW - stat3.Width - 15, 25)
        
        pnlGrid.Width = mainW
        pnlGrid.Controls(2).Width = mainW ' Header panel
        flpRows.Width = mainW
        
        Dim lblLink = pnlGrid.Controls("lblLink")
        If lblLink IsNot Nothing Then
            lblLink.Location = New Point(pnlGrid.Width - lblLink.Width - 25, 25)
        End If
        
        For Each row As Control In flpRows.Controls
            row.Width = mainW - 25
        Next

        Dim hdr = pnlGrid.Controls(2) ' pnlHeader is index 2, (0 is lblH, 1 is lblLink)
        Dim w = mainW
        For Each c As Control In hdr.Controls
            If c.Name = "hdr0" Then c.Location = New Point(25, 12)
            If c.Name = "hdr1" Then c.Location = New Point(CInt(w * 0.45), 12)
            If c.Name = "hdr2" Then c.Location = New Point(CInt(w * 0.65), 12)
            If c.Name = "hdr3" Then c.Location = New Point(CInt(w * 0.82), 12)
        Next

    End Sub
    Private Sub btnGenerate_Click(sender As Object, e As EventArgs)
        Dim visits = MedicalVisitRepository.GetAllMedicalVisits()
        Dim vaccinations = VaccinationRepository.GetAllVaccinations()

        printFeed = New List(Of Tuple(Of DateTime, String, String, String, String))
        For Each v In visits
            printFeed.Add(New Tuple(Of DateTime, String, String, String, String)(v.VisitDate, "Visit: " & v.PetName & " - " & v.Treatment, "🏥", "Medical Visit", "Completed"))
        Next
        For Each v In vaccinations
            printFeed.Add(New Tuple(Of DateTime, String, String, String, String)(v.DateAdministered, "Vaccine: " & v.PetName & " - " & v.VaccineName, "💉", "Vaccination", v.Status))
        Next
        printFeed = printFeed.OrderByDescending(Function(x) x.Item1).ToList()
        printIndex = 0

        Dim pd As New System.Drawing.Printing.PrintDocument()
        AddHandler pd.PrintPage, AddressOf PrintDocument_PrintPage
        
        Dim ppd As New PrintPreviewDialog()
        ppd.Document = pd
        ppd.Width = 800
        ppd.Height = 600
        ppd.ShowDialog()
    End Sub

    Private Sub PrintDocument_PrintPage(sender As Object, e As System.Drawing.Printing.PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim fontTitle As New Font("Segoe UI", 20, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 12, FontStyle.Bold)
        Dim fontBody As New Font("Segoe UI", 10)
        Dim fontSub As New Font("Segoe UI", 9, FontStyle.Italic)
        
        Dim y As Integer = 50
        
        If printIndex = 0 Then
            g.DrawString("Clinic Activity Report", fontTitle, Brushes.Black, 50, y)
            y += 40
            g.DrawString("Generated: " & DateTime.Now.ToString("MMM dd, yyyy HH:mm"), fontSub, Brushes.Gray, 50, y)
            y += 40
        End If
        
        g.DrawLine(Pens.Black, 50, y, e.MarginBounds.Right, y)
        y += 20
        
        g.DrawString("Date", fontHeader, Brushes.Black, 50, y)
        g.DrawString("Type", fontHeader, Brushes.Black, 200, y)
        g.DrawString("Record", fontHeader, Brushes.Black, 350, y)
        g.DrawString("Status", fontHeader, Brushes.Black, 680, y)
        y += 30
        
        g.DrawLine(Pens.LightGray, 50, y, e.MarginBounds.Right, y)
        y += 20

        While printIndex < printFeed.Count
            Dim item = printFeed(printIndex)
            g.DrawString(item.Item1.ToString("MMM dd, yyyy"), fontBody, Brushes.Black, 50, y)
            g.DrawString(item.Item4, fontBody, Brushes.Black, 200, y)
            
            Dim rectRecord = New RectangleF(350, y, 320, 40)
            g.DrawString(item.Item2, fontBody, Brushes.Black, rectRecord)
            
            g.DrawString(item.Item5, fontBody, Brushes.Black, 680, y)
            
            y += 35
            printIndex += 1
            
            If y > e.MarginBounds.Bottom - 50 Then
                e.HasMorePages = True
                Return
            End If
        End While
        
        e.HasMorePages = False
    End Sub
End Class
