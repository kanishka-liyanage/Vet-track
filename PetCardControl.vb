Public Class PetCardControl

    Private _petId As Integer
    Private picPet As CircularPictureBox

    Public Sub SetData(petId As Integer, name As String, id As String, breed As String, ownerName As String, status As String, ownerInitials As String, initialsColor As Color, statusColor As Color, Optional imgPath As String = "")
        _petId = petId
        lblName.Text = name
        lblPetID.Text = id
        lblBreed.Text = breed
        lblOwnerName.Text = ownerName
        lblOwnerInitials.Text = ownerInitials
        lblOwnerInitials.BackColor = initialsColor
        
        If Program.CurrentUserRole = "Owner" Then
            If btnEdit IsNot Nothing Then btnEdit.Visible = False
        End If
        
        lblStatus.Text = status
        lblStatus.BackColor = statusColor

        If picPet Is Nothing Then
            picPet = New CircularPictureBox()
            picPet.Size = New Size(60, 60)
            picPet.Location = New Point(20, 20)
            picPet.BackColor = Color.LightGray
            picPet.SizeMode = PictureBoxSizeMode.Zoom
            Me.Controls.Add(picPet)

            lblName.Location = New Point(90, 20)
            lblBreed.Location = New Point(92, 60)
        End If

        If Not String.IsNullOrEmpty(imgPath) AndAlso System.IO.File.Exists(imgPath) Then
            Try
                picPet.Image = Image.FromFile(imgPath)
            Catch ex As Exception
                ' Ignore if image load fails
            End Try
        End If
    End Sub

    Private Sub btnHistory_Click(sender As Object, e As EventArgs) Handles btnHistory.Click
        Dim mainForm As Form1 = TryCast(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowPetProfile(_petId)
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim mainForm As Form1 = TryCast(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowEditPet(_petId)
        End If
    End Sub

    Public Function MatchesSearch(term As String) As Boolean
        If String.IsNullOrWhiteSpace(term) Then Return True
        term = term.ToLower()
        Return lblName.Text.ToLower().Contains(term) OrElse 
               lblPetID.Text.ToLower().Contains(term) OrElse 
               lblBreed.Text.ToLower().Contains(term) OrElse
               lblOwnerName.Text.ToLower().Contains(term)
    End Function

End Class
