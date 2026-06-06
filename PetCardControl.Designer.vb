<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PetCardControl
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

        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblBreed = New System.Windows.Forms.Label()
        Me.pnlOwner = New System.Windows.Forms.Panel()
        Me.lblOwnerInitials = New System.Windows.Forms.Label()
        Me.lblOwnerLabel = New System.Windows.Forms.Label()
        Me.lblOwnerName = New System.Windows.Forms.Label()
        Me.btnHistory = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.lblPetID = New System.Windows.Forms.Label()
        Me.pnlOwner.SuspendLayout()
        Me.SuspendLayout()

        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.BackColor = System.Drawing.Color.FromArgb(160, 240, 200)
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.Location = New System.Drawing.Point(300, 15)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(5, 2, 5, 2)
        Me.lblStatus.Size = New System.Drawing.Size(59, 17)
        Me.lblStatus.TabIndex = 1
        Me.lblStatus.Text = "Healthy"
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblName.Location = New System.Drawing.Point(20, 20)
        Me.lblName.Name = "lblName"
        Me.lblName.Padding = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.lblName.Size = New System.Drawing.Size(81, 35)
        Me.lblName.TabIndex = 2
        Me.lblName.Text = "Buddy"
        '
        'lblBreed
        '
        Me.lblBreed.AutoSize = True
        Me.lblBreed.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblBreed.ForeColor = System.Drawing.Color.DimGray
        Me.lblBreed.Location = New System.Drawing.Point(22, 60)
        Me.lblBreed.Name = "lblBreed"
        Me.lblBreed.Padding = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.lblBreed.Size = New System.Drawing.Size(95, 20)
        Me.lblBreed.TabIndex = 3
        Me.lblBreed.Text = "Golden Retriever"
        '
        'lblPetID
        '
        Me.lblPetID.AutoSize = True
        Me.lblPetID.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblPetID.ForeColor = System.Drawing.Color.Gray
        Me.lblPetID.Location = New System.Drawing.Point(280, 60)
        Me.lblPetID.Name = "lblPetID"
        Me.lblPetID.Size = New System.Drawing.Size(80, 15)
        Me.lblPetID.TabIndex = 7
        Me.lblPetID.Text = "#VT-1234-A"
        Me.lblPetID.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblPetID.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlOwner
        '
        Me.pnlOwner.BackColor = System.Drawing.Color.FromArgb(245, 247, 246)
        Me.pnlOwner.Controls.Add(Me.lblOwnerName)
        Me.pnlOwner.Controls.Add(Me.lblOwnerLabel)
        Me.pnlOwner.Controls.Add(Me.lblOwnerInitials)
        Me.pnlOwner.Location = New System.Drawing.Point(20, 95)
        Me.pnlOwner.Name = "pnlOwner"
        Me.pnlOwner.Size = New System.Drawing.Size(340, 50)
        Me.pnlOwner.TabIndex = 4
        '
        'lblOwnerInitials
        '
        Me.lblOwnerInitials.BackColor = System.Drawing.Color.Turquoise
        Me.lblOwnerInitials.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblOwnerInitials.Location = New System.Drawing.Point(10, 10)
        Me.lblOwnerInitials.Name = "lblOwnerInitials"
        Me.lblOwnerInitials.Size = New System.Drawing.Size(25, 25)
        Me.lblOwnerInitials.TabIndex = 0
        Me.lblOwnerInitials.Text = "KM"
        Me.lblOwnerInitials.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblOwnerLabel
        '
        Me.lblOwnerLabel.AutoSize = True
        Me.lblOwnerLabel.Font = New System.Drawing.Font("Segoe UI", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblOwnerLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblOwnerLabel.Location = New System.Drawing.Point(45, 10)
        Me.lblOwnerLabel.Name = "lblOwnerLabel"
        Me.lblOwnerLabel.Size = New System.Drawing.Size(43, 12)
        Me.lblOwnerLabel.TabIndex = 1
        Me.lblOwnerLabel.Text = "OWNER"
        '
        'lblOwnerName
        '
        Me.lblOwnerName.AutoSize = True
        Me.lblOwnerName.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblOwnerName.Location = New System.Drawing.Point(45, 22)
        Me.lblOwnerName.Name = "lblOwnerName"
        Me.lblOwnerName.Size = New System.Drawing.Size(107, 15)
        Me.lblOwnerName.TabIndex = 2
        Me.lblOwnerName.Text = "Kaveesha Malinda"
        '
        'btnHistory
        '
        Me.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHistory.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnHistory.ForeColor = System.Drawing.Color.Teal
        Me.btnHistory.Location = New System.Drawing.Point(20, 160)
        Me.btnHistory.Name = "btnHistory"
        Me.btnHistory.Size = New System.Drawing.Size(100, 35)
        Me.btnHistory.TabIndex = 5
        Me.btnHistory.Text = "History"
        Me.btnHistory.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnEdit.ForeColor = System.Drawing.Color.Gray
        Me.btnEdit.Location = New System.Drawing.Point(260, 160)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(100, 35)
        Me.btnEdit.TabIndex = 6
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'PetCardControl
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.lblPetID)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnHistory)
        Me.Controls.Add(Me.pnlOwner)
        Me.Controls.Add(Me.lblBreed)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblStatus)
        Me.Size = New System.Drawing.Size(380, 215)
        Me.pnlOwner.ResumeLayout(False)
        Me.pnlOwner.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub


    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents lblBreed As System.Windows.Forms.Label
    Friend WithEvents pnlOwner As System.Windows.Forms.Panel
    Friend WithEvents lblOwnerInitials As System.Windows.Forms.Label
    Friend WithEvents lblOwnerLabel As System.Windows.Forms.Label
    Friend WithEvents lblOwnerName As System.Windows.Forms.Label
    Friend WithEvents btnHistory As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents lblPetID As System.Windows.Forms.Label

End Class
