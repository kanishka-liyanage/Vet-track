Imports System.Drawing
Imports System.Windows.Forms

Public Class LandingControl
    Inherits UserControl

    Public Event LoginAsVeterinarian As EventHandler
    Public Event LoginAsPetOwner As EventHandler

    Private pnlContent As Panel
    Private cardVet As RoundedPanel
    Private cardOwner As RoundedPanel

    Public Sub New()
        Me.BackColor = Color.FromArgb(245, 252, 250)
        Me.Dock = DockStyle.Fill
        
        ' Top Header
        Dim pnlHeader = New Panel()
        pnlHeader.Height = 80
        pnlHeader.Dock = DockStyle.Top
        Me.Controls.Add(pnlHeader)

        Dim lblLogo = New Label()
        lblLogo.Text = "🐾 VetTrack"
        lblLogo.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblLogo.ForeColor = Color.FromArgb(20, 80, 50)
        lblLogo.Location = New Point(50, 25)
        lblLogo.AutoSize = True
        pnlHeader.Controls.Add(lblLogo)

        Dim pnlLinks = New Panel()
        pnlLinks.Width = 350
        pnlLinks.Height = 80
        pnlLinks.Dock = DockStyle.Right
        pnlHeader.Controls.Add(pnlLinks)

        Dim lblHome = New Label() : lblHome.Text = "Home" : lblHome.Font = New Font("Segoe UI", 10, FontStyle.Bold) : lblHome.ForeColor = Color.FromArgb(20, 80, 50) : lblHome.Location = New Point(0, 30) : lblHome.AutoSize = True
        Dim lblServices = New Label() : lblServices.Text = "Our Services" : lblServices.Font = New Font("Segoe UI", 10, FontStyle.Bold) : lblServices.ForeColor = Color.DimGray : lblServices.Location = New Point(70, 30) : lblServices.AutoSize = True
        Dim lblHelp = New Label() : lblHelp.Text = "Help" : lblHelp.Font = New Font("Segoe UI", 10, FontStyle.Bold) : lblHelp.ForeColor = Color.DimGray : lblHelp.Location = New Point(180, 30) : lblHelp.AutoSize = True
        
        pnlLinks.Controls.Add(lblHome)
        pnlLinks.Controls.Add(lblServices)
        pnlLinks.Controls.Add(lblHelp)

        ' Content Area
        pnlContent = New Panel()
        pnlContent.Dock = DockStyle.Fill
        Me.Controls.Add(pnlContent)
        pnlContent.BringToFront()

        Dim lblTitle = New Label()
        lblTitle.Text = "Your Pet's Health, Simplified."
        lblTitle.Font = New Font("Segoe UI", 36, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(20, 80, 50)
        lblTitle.AutoSize = True
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Name = "lblTitle"
        pnlContent.Controls.Add(lblTitle)

        Dim lblSub = New Label()
        lblSub.Text = "The integrated clinical management suite for veterinarians and the ultimate" & vbCrLf & "health companion for pet owners."
        lblSub.Font = New Font("Segoe UI", 14)
        lblSub.ForeColor = Color.FromArgb(80, 80, 80)
        lblSub.AutoSize = True
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        lblSub.Name = "lblSub"
        pnlContent.Controls.Add(lblSub)

        ' Vet Card
        cardVet = CreateCard("Login as Veterinarian", 
                             "Manage your clinic workflow, access patient histories, and streamline staff schedules in one professional dashboard.", 
                             "Proceed to Clinic Portal ->", 
                             Color.FromArgb(170, 240, 200), "📋")
        pnlContent.Controls.Add(cardVet)
        AddHandler cardVet.Click, AddressOf VetClicked
        For Each c As Control In cardVet.Controls
            AddHandler c.Click, AddressOf VetClicked
            For Each cc As Control In c.Controls
                AddHandler cc.Click, AddressOf VetClicked
            Next
        Next

        ' Owner Card
        cardOwner = CreateCard("Login as Pet Owner", 
                               "Track vaccinations, book appointments, and store your pet's digital health cards all in one friendly place.", 
                               "Access My Pet's Records ->", 
                               Color.FromArgb(130, 240, 250), "🏠")
        pnlContent.Controls.Add(cardOwner)
        AddHandler cardOwner.Click, AddressOf OwnerClicked
        For Each c As Control In cardOwner.Controls
            AddHandler c.Click, AddressOf OwnerClicked
            For Each cc As Control In c.Controls
                AddHandler cc.Click, AddressOf OwnerClicked
            Next
        Next

        ' Footer
        Dim pnlFooter = New Panel()
        pnlFooter.Height = 100
        pnlFooter.Dock = DockStyle.Bottom
        Me.Controls.Add(pnlFooter)

        Dim lblCopy = New Label()
        lblCopy.Text = "VetTrack   © 2024 VetTrack Management Systems. All rights reserved."
        lblCopy.Font = New Font("Segoe UI", 10)
        lblCopy.ForeColor = Color.FromArgb(20, 80, 50)
        lblCopy.AutoSize = True
        lblCopy.Name = "lblCopy"
        pnlFooter.Controls.Add(lblCopy)

        Dim lblFooterLinks = New Label()
        lblFooterLinks.Text = "Privacy Policy     Terms of Service     Clinic Support     Owner FAQ"
        lblFooterLinks.Font = New Font("Segoe UI", 9)
        lblFooterLinks.ForeColor = Color.DimGray
        lblFooterLinks.AutoSize = True
        lblFooterLinks.Name = "lblFooterLinks"
        pnlFooter.Controls.Add(lblFooterLinks)
        
        AddHandler pnlContent.Resize, AddressOf CenterContent
        AddHandler pnlFooter.Resize, Sub(s, e)
            lblCopy.Location = New Point((pnlFooter.Width - lblCopy.Width) \ 2, 20)
            lblFooterLinks.Location = New Point((pnlFooter.Width - lblFooterLinks.Width) \ 2, 50)
        End Sub
    End Sub

    Private Function CreateCard(title As String, desc As String, link As String, iconBg As Color, iconChar As String) As RoundedPanel
        Dim p = New RoundedPanel()
        p.BackColor = Color.White
        p.Size = New Size(400, 350)
        p.CornerRadius = 20
        p.Cursor = Cursors.Hand

        Dim pnlIcon = New RoundedPanel()
        pnlIcon.BackColor = iconBg
        pnlIcon.Size = New Size(100, 100)
        pnlIcon.Location = New Point(150, 40)
        pnlIcon.CornerRadius = 50
        p.Controls.Add(pnlIcon)

        Dim lblIcon = New Label()
        lblIcon.Text = iconChar
        lblIcon.Font = New Font("Segoe UI", 36)
        lblIcon.ForeColor = Color.FromArgb(20, 80, 50)
        lblIcon.AutoSize = False
        lblIcon.Size = pnlIcon.Size
        lblIcon.Location = New Point(0, 0)
        lblIcon.TextAlign = ContentAlignment.MiddleCenter
        pnlIcon.Controls.Add(lblIcon)

        Dim lblTitle = New Label()
        lblTitle.Text = title
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.Black
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(0, 160)
        lblTitle.MinimumSize = New Size(400, 0)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        p.Controls.Add(lblTitle)

        Dim lblDesc = New Label()
        lblDesc.Text = desc
        lblDesc.Font = New Font("Segoe UI", 10)
        lblDesc.ForeColor = Color.DimGray
        lblDesc.AutoSize = False
        lblDesc.Size = New Size(340, 60)
        lblDesc.Location = New Point(30, 210)
        lblDesc.TextAlign = ContentAlignment.MiddleCenter
        p.Controls.Add(lblDesc)

        Dim lblLink = New Label()
        lblLink.Text = link
        lblLink.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblLink.ForeColor = Color.FromArgb(30, 110, 80)
        lblLink.AutoSize = True
        lblLink.Location = New Point(0, 290)
        lblLink.MinimumSize = New Size(400, 0)
        lblLink.TextAlign = ContentAlignment.MiddleCenter
        p.Controls.Add(lblLink)

        Return p
    End Function

    Private Sub CenterContent(sender As Object, e As EventArgs)
        If pnlContent Is Nothing Then Return
        
        Dim w = pnlContent.Width
        Dim h = pnlContent.Height
        
        Dim lblTitle = pnlContent.Controls("lblTitle")
        Dim lblSub = pnlContent.Controls("lblSub")
        
        If lblTitle IsNot Nothing Then
            lblTitle.Location = New Point((w - lblTitle.Width) \ 2, 40)
        End If
        If lblSub IsNot Nothing Then
            lblSub.Location = New Point((w - lblSub.Width) \ 2, 120)
        End If
        
        If cardVet IsNot Nothing AndAlso cardOwner IsNot Nothing Then
            Dim totalCardsW = 840 ' 400 + 40 + 400
            Dim startX = (w - totalCardsW) \ 2
            cardVet.Location = New Point(startX, 220)
            cardOwner.Location = New Point(startX + 440, 220)
        End If
    End Sub

    Private Sub VetClicked(sender As Object, e As EventArgs)
        RaiseEvent LoginAsVeterinarian(Me, EventArgs.Empty)
    End Sub

    Private Sub OwnerClicked(sender As Object, e As EventArgs)
        RaiseEvent LoginAsPetOwner(Me, EventArgs.Empty)
    End Sub

End Class
