Imports Microsoft.Data.Sqlite

Public Class PetRepository

    ' Fetch all pets belonging to a specific Owner
    Public Shared Function GetPetsByOwner(ownerId As Integer) As List(Of Pet)
        Dim pets As New List(Of Pet)
        Using conn = DatabaseManager.GetConnection()
            conn.Open()
            Dim query = "SELECT PetID, OwnerID, PetName, Species, Breed, Gender, DateOfBirth, Weight, ImagePath, AddedByVetID FROM Pet WHERE OwnerID = @OwnerID"
            Using cmd As New SqliteCommand(query, conn)
                cmd.Parameters.AddWithValue("@OwnerID", ownerId)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        pets.Add(New Pet With {
                            .PetID = Convert.ToInt32(reader("PetID")),
                            .OwnerID = Convert.ToInt32(reader("OwnerID")),
                            .PetName = reader("PetName").ToString(),
                            .Species = reader("Species").ToString(),
                            .Breed = reader("Breed").ToString(),
                            .Gender = reader("Gender").ToString(),
                            .DateOfBirth = Convert.ToDateTime(reader("DateOfBirth")),
                            .Weight = Convert.ToDouble(reader("Weight")),
                            .ImagePath = If(IsDBNull(reader("ImagePath")), "", reader("ImagePath").ToString()),
                            .AddedByVetID = If(IsDBNull(reader("AddedByVetID")), 1, Convert.ToInt32(reader("AddedByVetID")))
                        })
                    End While
                End Using
            End Using
        End Using
        Return pets
    End Function

    ' Fetch all pets in the system (for Veterinarians)
    Public Shared Function GetAllPets() As List(Of Pet)
        Dim pets As New List(Of Pet)
        Using conn = DatabaseManager.GetConnection()
            conn.Open()
            Dim query = "SELECT PetID, OwnerID, PetName, Species, Breed, Gender, DateOfBirth, Weight, ImagePath, AddedByVetID FROM Pet"
            Using cmd As New SqliteCommand(query, conn)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        pets.Add(New Pet With {
                            .PetID = Convert.ToInt32(reader("PetID")),
                            .OwnerID = Convert.ToInt32(reader("OwnerID")),
                            .PetName = reader("PetName").ToString(),
                            .Species = reader("Species").ToString(),
                            .Breed = reader("Breed").ToString(),
                            .Gender = reader("Gender").ToString(),
                            .DateOfBirth = Convert.ToDateTime(reader("DateOfBirth")),
                            .Weight = Convert.ToDouble(reader("Weight")),
                            .ImagePath = If(IsDBNull(reader("ImagePath")), "", reader("ImagePath").ToString()),
                            .AddedByVetID = If(IsDBNull(reader("AddedByVetID")), 1, Convert.ToInt32(reader("AddedByVetID")))
                        })
                    End While
                End Using
            End Using
        End Using
        Return pets
    End Function

    ' Add a new pet to the database
    Public Shared Function AddPet(pet As Pet) As Boolean
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "INSERT INTO Pet (OwnerID, PetName, Species, Breed, Gender, DateOfBirth, Weight, ImagePath, AddedByVetID) " &
                            "VALUES (@OwnerID, @PetName, @Species, @Breed, @Gender, @DateOfBirth, @Weight, @ImagePath, @AddedByVetID)"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@OwnerID", pet.OwnerID)
                    cmd.Parameters.AddWithValue("@PetName", pet.PetName)
                    cmd.Parameters.AddWithValue("@Species", pet.Species)
                    cmd.Parameters.AddWithValue("@Breed", pet.Breed)
                    cmd.Parameters.AddWithValue("@Gender", pet.Gender)
                    cmd.Parameters.AddWithValue("@DateOfBirth", pet.DateOfBirth)
                    cmd.Parameters.AddWithValue("@Weight", pet.Weight)
                    cmd.Parameters.AddWithValue("@ImagePath", If(pet.ImagePath, ""))
                    cmd.Parameters.AddWithValue("@AddedByVetID", If(pet.AddedByVetID > 0, pet.AddedByVetID, 1))
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Update an existing pet in the database
    Public Shared Function UpdatePet(pet As Pet) As Boolean
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "UPDATE Pet SET OwnerID = @OwnerID, PetName = @PetName, Species = @Species, Breed = @Breed, Gender = @Gender, DateOfBirth = @DateOfBirth, Weight = @Weight, ImagePath = @ImagePath, AddedByVetID = @AddedByVetID WHERE PetID = @PetID"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@PetID", pet.PetID)
                    cmd.Parameters.AddWithValue("@OwnerID", pet.OwnerID)
                    cmd.Parameters.AddWithValue("@PetName", pet.PetName)
                    cmd.Parameters.AddWithValue("@Species", pet.Species)
                    cmd.Parameters.AddWithValue("@Breed", pet.Breed)
                    cmd.Parameters.AddWithValue("@Gender", pet.Gender)
                    cmd.Parameters.AddWithValue("@DateOfBirth", pet.DateOfBirth)
                    cmd.Parameters.AddWithValue("@Weight", pet.Weight)
                    cmd.Parameters.AddWithValue("@ImagePath", If(pet.ImagePath, ""))
                    cmd.Parameters.AddWithValue("@AddedByVetID", If(pet.AddedByVetID > 0, pet.AddedByVetID, 1))
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    ' Delete a pet and its associated records
    Public Shared Function DeletePet(petId As Integer) As Boolean
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                
                Using cmd As New SqliteCommand("DELETE FROM Vaccination WHERE PetID = @PetID", conn)
                    cmd.Parameters.AddWithValue("@PetID", petId)
                    cmd.ExecuteNonQuery()
                End Using
                
                Using cmd As New SqliteCommand("DELETE FROM MedicalVisit WHERE PetID = @PetID", conn)
                    cmd.Parameters.AddWithValue("@PetID", petId)
                    cmd.ExecuteNonQuery()
                End Using
                
                Using cmd As New SqliteCommand("DELETE FROM HealthReport WHERE PetID = @PetID", conn)
                    cmd.Parameters.AddWithValue("@PetID", petId)
                    cmd.ExecuteNonQuery()
                End Using
                
                Using cmd As New SqliteCommand("DELETE FROM Pet WHERE PetID = @PetID", conn)
                    cmd.Parameters.AddWithValue("@PetID", petId)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Shared Function GetPetById(petId As Integer) As Pet
        Dim p As Pet = Nothing
        Using conn = DatabaseManager.GetConnection()
            conn.Open()
            Dim query = "SELECT PetID, OwnerID, PetName, Species, Breed, Gender, DateOfBirth, Weight, ImagePath, AddedByVetID FROM Pet WHERE PetID = @PetID"
            Using cmd As New SqliteCommand(query, conn)
                cmd.Parameters.AddWithValue("@PetID", petId)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        p = New Pet With {
                            .PetID = Convert.ToInt32(reader("PetID")),
                            .OwnerID = Convert.ToInt32(reader("OwnerID")),
                            .PetName = reader("PetName").ToString(),
                            .Species = reader("Species").ToString(),
                            .Breed = reader("Breed").ToString(),
                            .Gender = reader("Gender").ToString(),
                            .DateOfBirth = Convert.ToDateTime(reader("DateOfBirth")),
                            .Weight = Convert.ToDouble(reader("Weight")),
                            .ImagePath = If(IsDBNull(reader("ImagePath")), "", reader("ImagePath").ToString()),
                            .AddedByVetID = If(IsDBNull(reader("AddedByVetID")), 1, Convert.ToInt32(reader("AddedByVetID")))
                        }
                    End If
                End Using
            End Using
        End Using
        Return p
    End Function

End Class

Public Class Pet
    Public Property PetID As Integer
    Public Property OwnerID As Integer
    Public Property PetName As String
    Public Property Species As String
    Public Property Breed As String
    Public Property Gender As String
    Public Property DateOfBirth As DateTime
    Public Property Weight As Double
    Public Property ImagePath As String
    Public Property AddedByVetID As Integer
End Class
