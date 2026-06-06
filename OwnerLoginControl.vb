Imports System.Drawing
Imports System.Windows.Forms

Public Class OwnerLoginControl
    Inherits UserControl

    Public Event LoginSuccess As EventHandler
    Public Event BackToPortal As EventHandler

    Private pnlCard As RoundedPanel

    Public Sub New()
        Me.BackColor = Color.FromArgb(245, 252, 250)
        Me.Dock = DockStyle.Fill

        ' Header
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

        Dim lblHelp = New Label() : lblHelp.Text = "Help" : lblHelp.Font = New Font("Segoe UI", 10, FontStyle.Bold) : lblHelp.ForeColor = Color.DimGray : lblHelp.Location = New Point(180, 30) : lblHelp.AutoSize = True
        pnlLinks.Controls.Add(lblHelp)

        ' Main Card
        pnlCard = New RoundedPanel()
        pnlCard.BackColor = Color.White
        pnlCard.Size = New Size(560, 520)
        pnlCard.CornerRadius = 15
        pnlCard.BorderSize = 1
        pnlCard.BorderColor = Color.FromArgb(220, 220, 220)
        Me.Controls.Add(pnlCard)

        ' Title
        Dim lblTitle = New Label()
        lblTitle.Text = "Welcome Back"
        lblTitle.Font = New Font("Segoe UI", 24, FontStyle.Bold)
        lblTitle.ForeColor = Color.Black
        lblTitle.Location = New Point(0, 40)
        lblTitle.MinimumSize = New Size(560, 0)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.AutoSize = True
        pnlCard.Controls.Add(lblTitle)

        Dim lblSub = New Label()
        lblSub.Text = "Access your pet's medical records and health" & vbCrLf & "tracking."
        lblSub.Font = New Font("Segoe UI", 12)
        lblSub.ForeColor = Color.DimGray
        lblSub.Location = New Point(0, 90)
        lblSub.MinimumSize = New Size(560, 0)
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        lblSub.AutoSize = True
        pnlCard.Controls.Add(lblSub)

        ' Inputs
        Dim lblDocID = New Label()
        lblDocID.Text = "Pet ID"
        lblDocID.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblDocID.ForeColor = Color.DimGray
        lblDocID.Location = New Point(60, 160)
        lblDocID.AutoSize = True
        pnlCard.Controls.Add(lblDocID)

        Dim pnlDocID = New RoundedPanel()
        pnlDocID.BackColor = Color.White
        pnlDocID.Size = New Size(440, 45)
        pnlDocID.Location = New Point(60, 190)
        pnlDocID.CornerRadius = 8
        pnlDocID.BorderSize = 1
        pnlDocID.BorderColor = Color.FromArgb(180, 180, 180)
        pnlCard.Controls.Add(pnlDocID)

        Dim txtDocID = New TextBox()
        txtDocID.Text = "Enter Pet ID (e.g. VT-8829)"
        txtDocID.ForeColor = Color.Gray
        txtDocID.Font = New Font("Segoe UI", 14)
        txtDocID.BorderStyle = BorderStyle.None
        txtDocID.Location = New Point(10, 8)
        txtDocID.Width = 420
        pnlDocID.Controls.Add(txtDocID)



        ' Password Input
        Dim lblPassword = New Label()
        lblPassword.Text = "Password"
        lblPassword.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblPassword.ForeColor = Color.DimGray
        lblPassword.Location = New Point(60, 250)
        lblPassword.AutoSize = True
        pnlCard.Controls.Add(lblPassword)

        Dim pnlPassword = New RoundedPanel()
        pnlPassword.BackColor = Color.White
        pnlPassword.Size = New Size(440, 45)
        pnlPassword.Location = New Point(60, 280)
        pnlPassword.CornerRadius = 8
        pnlPassword.BorderSize = 1
        pnlPassword.BorderColor = Color.FromArgb(180, 180, 180)
        pnlCard.Controls.Add(pnlPassword)

        Dim txtPassword = New TextBox()
        txtPassword.UseSystemPasswordChar = True
        txtPassword.Font = New Font("Segoe UI", 14)
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Location = New Point(10, 8)
        txtPassword.Width = 420
        pnlPassword.Controls.Add(txtPassword)

        ' Confirm Password Input
        Dim lblConfirmPassword = New Label()
        lblConfirmPassword.Text = "Confirm Password"
        lblConfirmPassword.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblConfirmPassword.ForeColor = Color.DimGray
        lblConfirmPassword.Location = New Point(60, 340)
        lblConfirmPassword.AutoSize = True
        lblConfirmPassword.Visible = False
        pnlCard.Controls.Add(lblConfirmPassword)

        Dim pnlConfirmPassword = New RoundedPanel()
        pnlConfirmPassword.BackColor = Color.White
        pnlConfirmPassword.Size = New Size(440, 45)
        pnlConfirmPassword.Location = New Point(60, 370)
        pnlConfirmPassword.CornerRadius = 8
        pnlConfirmPassword.BorderSize = 1
        pnlConfirmPassword.BorderColor = Color.FromArgb(180, 180, 180)
        pnlConfirmPassword.Visible = False
        pnlCard.Controls.Add(pnlConfirmPassword)

        Dim txtConfirmPassword = New TextBox()
        txtConfirmPassword.UseSystemPasswordChar = True
        txtConfirmPassword.Font = New Font("Segoe UI", 14)
        txtConfirmPassword.BorderStyle = BorderStyle.None
        txtConfirmPassword.Location = New Point(10, 8)
        txtConfirmPassword.Width = 420
        pnlConfirmPassword.Controls.Add(txtConfirmPassword)

        Dim isSetupMode As Boolean = False
        Dim lblCreatePassword = New Label()

        ' Login Button
        Dim btnLogin = New RoundedButton()
        btnLogin.Text = "Login as Pet Owner"
        btnLogin.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        btnLogin.BackColor = Color.FromArgb(20, 80, 50)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(60, 350)
        btnLogin.Size = New Size(440, 55)
        btnLogin.CornerRadius = 10
        AddHandler btnLogin.Click, Sub(s, e)
                                       If isSetupMode Then
                                           If txtPassword.Text <> txtConfirmPassword.Text Then
                                               MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                               Return
                                           End If
                                           If AuthRepository.SetOwnerPassword(txtDocID.Text, txtPassword.Text) Then
                                               MessageBox.Show("Password set successfully! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                               ' Simulate click to toggle back to login
                                               isSetupMode = False
                                               lblTitle.Text = "Welcome Back"
                                               lblSub.Text = "Access your pet's medical records and health" & vbCrLf & "tracking."
                                               btnLogin.Text = "Login as Pet Owner"
                                               lblCreatePassword.Text = "No password? Create one now"
                                               txtPassword.Text = ""
                                               txtConfirmPassword.Text = ""
                                               lblConfirmPassword.Visible = False
                                               pnlConfirmPassword.Visible = False
                                               btnLogin.Location = New Point(60, 350)
                                               lblCreatePassword.Location = New Point(0, 420)
                                               
                                               Dim lblForgotIDControl = pnlCard.Controls.OfType(Of Label)().FirstOrDefault(Function(c) c.Text = "? Forgot Pet ID?")
                                               If lblForgotIDControl IsNot Nothing Then lblForgotIDControl.Location = New Point(0, 450)
                                               Dim lblBackControl = pnlCard.Controls.OfType(Of Label)().FirstOrDefault(Function(c) c.Text = "<- Back to Portal")
                                               If lblBackControl IsNot Nothing Then lblBackControl.Location = New Point(0, 480)
                                               pnlCard.Size = New Size(560, 520)
                                               CenterCards(Nothing, Nothing)
                                           Else
                                               MessageBox.Show("Failed to set password. Ensure Pet ID exists and password is at least 4 characters. If a password is already set, you cannot overwrite it here.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                           End If
                                       Else
                                           If AuthRepository.AuthenticateOwner(txtDocID.Text, txtPassword.Text) Then
                                               Program.CurrentUserId = AuthRepository.ExtractId(txtDocID.Text)
                                               Program.CurrentUserRole = "Owner"
                                               RaiseEvent LoginSuccess(Me, EventArgs.Empty)
                                           Else
                                               MessageBox.Show("Invalid Pet ID or Password.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                           End If
                                       End If
                                   End Sub
        pnlCard.Controls.Add(btnLogin)

        lblCreatePassword.Text = "No password? Create one now"
        lblCreatePassword.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblCreatePassword.ForeColor = Color.FromArgb(20, 120, 120)
        lblCreatePassword.Location = New Point(0, 420)
        lblCreatePassword.MinimumSize = New Size(560, 0)
        lblCreatePassword.TextAlign = ContentAlignment.MiddleCenter
        lblCreatePassword.AutoSize = True
        lblCreatePassword.Cursor = Cursors.Hand
        AddHandler lblCreatePassword.Click, Sub(s, e)
                                                isSetupMode = Not isSetupMode
                                                If isSetupMode Then
                                                    lblTitle.Text = "Create Password"
                                                    lblSub.Text = "Set up a new password for your Pet ID."
                                                    btnLogin.Text = "Set Password"
                                                    lblCreatePassword.Text = "Already have a password? Login"
                                                    lblConfirmPassword.Visible = True
                                                    pnlConfirmPassword.Visible = True
                                                    btnLogin.Location = New Point(60, 440)
                                                    lblCreatePassword.Location = New Point(0, 510)
                                                    
                                                    Dim lblForgotIDControl = pnlCard.Controls.OfType(Of Label)().FirstOrDefault(Function(c) c.Text = "? Forgot Pet ID?")
                                                    If lblForgotIDControl IsNot Nothing Then lblForgotIDControl.Location = New Point(0, 540)
                                                    Dim lblBackControl = pnlCard.Controls.OfType(Of Label)().FirstOrDefault(Function(c) c.Text = "<- Back to Portal")
                                                    If lblBackControl IsNot Nothing Then lblBackControl.Location = New Point(0, 570)
                                                    pnlCard.Size = New Size(560, 610)
                                                    CenterCards(Nothing, Nothing)
                                                Else
                                                    lblTitle.Text = "Welcome Back"
                                                    lblSub.Text = "Access your pet's medical records and health" & vbCrLf & "tracking."
                                                    btnLogin.Text = "Login as Pet Owner"
                                                    lblCreatePassword.Text = "No password? Create one now"
                                                    lblConfirmPassword.Visible = False
                                                    pnlConfirmPassword.Visible = False
                                                    btnLogin.Location = New Point(60, 350)
                                                    lblCreatePassword.Location = New Point(0, 420)
                                                    
                                                    Dim lblForgotIDControl = pnlCard.Controls.OfType(Of Label)().FirstOrDefault(Function(c) c.Text = "? Forgot Pet ID?")
                                                    If lblForgotIDControl IsNot Nothing Then lblForgotIDControl.Location = New Point(0, 450)
                                                    Dim lblBackControl = pnlCard.Controls.OfType(Of Label)().FirstOrDefault(Function(c) c.Text = "<- Back to Portal")
                                                    If lblBackControl IsNot Nothing Then lblBackControl.Location = New Point(0, 480)
                                                    pnlCard.Size = New Size(560, 520)
                                                    CenterCards(Nothing, Nothing)
                                                End If
                                            End Sub
        pnlCard.Controls.Add(lblCreatePassword)

        ' Forgot ID
        Dim lblForgotID = New Label()
        lblForgotID.Text = "? Forgot Pet ID?"
        lblForgotID.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblForgotID.ForeColor = Color.DimGray
        lblForgotID.Location = New Point(0, 450)
        lblForgotID.MinimumSize = New Size(560, 0)
        lblForgotID.TextAlign = ContentAlignment.MiddleCenter
        lblForgotID.AutoSize = True
        lblForgotID.Cursor = Cursors.Hand
        pnlCard.Controls.Add(lblForgotID)

        ' Back
        Dim lblBack = New Label()
        lblBack.Text = "<- Back to Portal"
        lblBack.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblBack.ForeColor = Color.FromArgb(20, 120, 120)
        lblBack.Location = New Point(0, 480)
        lblBack.MinimumSize = New Size(560, 0)
        lblBack.TextAlign = ContentAlignment.MiddleCenter
        lblBack.AutoSize = True
        lblBack.Cursor = Cursors.Hand
        AddHandler lblBack.Click, Sub(s, e) RaiseEvent BackToPortal(Me, EventArgs.Empty)
        pnlCard.Controls.Add(lblBack)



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
        
        AddHandler pnlFooter.Resize, Sub(s, e)
            lblCopy.Location = New Point(30, 40)
            lblFooterLinks.Location = New Point(pnlFooter.Width - lblFooterLinks.Width - 30, 40)
        End Sub

        AddHandler Me.Resize, AddressOf CenterCards
    End Sub

    Private Sub CenterCards(sender As Object, e As EventArgs)
        If pnlCard Is Nothing Then Return
        
        Dim startY = (Me.Height - pnlCard.Height) \ 2 - 20
        pnlCard.Location = New Point((Me.Width - pnlCard.Width) \ 2, startY)
    End Sub

End Class
