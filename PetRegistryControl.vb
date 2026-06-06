Public Class PetRegistryControl

    Private Sub PetRegistryControl_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPets()
    End Sub

    Private _allPets As List(Of Pet)

    Public Sub LoadPets()
        If Program.CurrentUserRole = "Veterinarian" Then
            _allPets = PetRepository.GetAllPets()
            btnAddNewPet.Visible = True
        Else
            Dim ownerId As Integer = If(Program.CurrentUserId > 0, Program.CurrentUserId, 1)
            _allPets = PetRepository.GetPetsByOwner(ownerId)
            btnAddNewPet.Visible = False
        End If
        
        DisplayPets(_allPets)
        FilterBySpecies("All", btnAll) ' Reset filters on load
    End Sub
    
    Private Sub DisplayPets(petsToDisplay As List(Of Pet))
        flpPets.Controls.Clear()
        If petsToDisplay Is Nothing Then Return

        For Each pet In petsToDisplay
            Dim card As New PetCardControl()
            Dim initials As String = String.Join("", pet.PetName.Split(" ").Select(Function(s) If(s.Length > 0, s(0), "")))
            If initials.Length > 2 Then initials = initials.Substring(0, 2)
            If String.IsNullOrWhiteSpace(initials) Then initials = "P"

            Dim color1 As Color = Color.Turquoise
            Dim color2 As Color = Color.FromArgb(160, 240, 200)
            
            Dim imgPath As String = pet.ImagePath

            If String.IsNullOrEmpty(imgPath) OrElse Not System.IO.File.Exists(imgPath) Then
                Dim appData As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\.gemini\antigravity-ide\brain\2e9de07f-c320-4294-8755-77e5abae055d\"
                If pet.Species = "Cat" Then
                    color1 = Color.LightGreen
                    color2 = Color.Bisque
                    imgPath = appData & "pet_cat_tabby_1780688474709.png"
                ElseIf pet.Species = "Bird" Then
                    color1 = Color.SkyBlue
                    color2 = Color.AliceBlue
                    imgPath = appData & "pet_bird_parrot_1780688486631.png"
                ElseIf pet.Species = "Cow" Then
                    color1 = Color.Goldenrod
                    color2 = Color.LightYellow
                    imgPath = appData & "pet_cow_dairy_1780688534996.png"
                Else
                    ' Default to Dog
                    imgPath = appData & "pet_dog_golden_1780688463577.png"
                End If
            Else
                If pet.Species = "Cat" Then
                    color1 = Color.LightGreen
                    color2 = Color.Bisque
                ElseIf pet.Species = "Bird" Then
                    color1 = Color.SkyBlue
                    color2 = Color.AliceBlue
                ElseIf pet.Species = "Cow" Then
                    color1 = Color.Goldenrod
                    color2 = Color.LightYellow
                End If
            End If

            card.SetData(pet.PetID, pet.PetName, "#VT-" & pet.PetID.ToString("D4"), pet.Breed, "Owner ID: " & pet.OwnerID, "Healthy", initials.ToUpper(), color1, color2, imgPath)
            flpPets.Controls.Add(card)
        Next
    End Sub
    
    Private Sub PetRegistryControl_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If btnAddNewPet IsNot Nothing Then
            btnAddNewPet.Location = New Point(Me.Width - btnAddNewPet.Width - 30, 30)
            pnlFilters.Width = Me.Width - 60
            flpPets.Width = Me.Width - 60
            flpPets.Height = Me.Height - flpPets.Top - 30
        End If
    End Sub



    Private Sub btnAddNewPet_Click(sender As Object, e As EventArgs) Handles btnAddNewPet.Click
        Dim mainForm As Form1 = CType(Me.FindForm(), Form1)
        If mainForm IsNot Nothing Then
            mainForm.ShowAddPet()
        End If
    End Sub

    Public Sub FilterPets(term As String)
        If _allPets Is Nothing Then Return
        If String.IsNullOrWhiteSpace(term) Then
            DisplayPets(_allPets)
            Return
        End If
        
        Dim filtered = _allPets.Where(Function(p) p.PetName.ToLower().Contains(term.ToLower()) OrElse p.Breed.ToLower().Contains(term.ToLower())).ToList()
        DisplayPets(filtered)
    End Sub

    Private Sub FilterBySpecies(species As String, activeBtn As Button)
        ' Reset all button styles
        Dim defaultBg = Color.FromArgb(245, 247, 246)
        Dim defaultFg = Color.DimGray
        Dim activeBg = Color.FromArgb(20, 80, 50)
        Dim activeFg = Color.White
        
        btnAll.BackColor = defaultBg
        btnAll.ForeColor = defaultFg
        btnDog.BackColor = defaultBg
        btnDog.ForeColor = defaultFg
        btnCat.BackColor = defaultBg
        btnCat.ForeColor = defaultFg
        btnBird.BackColor = defaultBg
        btnBird.ForeColor = defaultFg
        btnCow.BackColor = defaultBg
        btnCow.ForeColor = defaultFg
        
        activeBtn.BackColor = activeBg
        activeBtn.ForeColor = activeFg
        
        If _allPets Is Nothing Then Return
        
        If species = "All" Then
            DisplayPets(_allPets)
        Else
            DisplayPets(_allPets.Where(Function(p) p.Species = species).ToList())
        End If
    End Sub

    Private Sub btnAll_Click(sender As Object, e As EventArgs) Handles btnAll.Click
        FilterBySpecies("All", btnAll)
    End Sub

    Private Sub btnDog_Click(sender As Object, e As EventArgs) Handles btnDog.Click
        FilterBySpecies("Dog", btnDog)
    End Sub

    Private Sub btnCat_Click(sender As Object, e As EventArgs) Handles btnCat.Click
        FilterBySpecies("Cat", btnCat)
    End Sub

    Private Sub btnBird_Click(sender As Object, e As EventArgs) Handles btnBird.Click
        FilterBySpecies("Bird", btnBird)
    End Sub

    Private Sub btnCow_Click(sender As Object, e As EventArgs) Handles btnCow.Click
        FilterBySpecies("Cow", btnCow)
    End Sub

End Class
