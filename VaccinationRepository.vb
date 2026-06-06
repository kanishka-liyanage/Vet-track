Imports Microsoft.Data.Sqlite

Public Class VaccinationDisplayInfo
    Public Property VaccinationID As Integer
    Public Property PetName As String
    Public Property PetBreed As String
    Public Property PetSpecies As String
    Public Property ImagePath As String
    Public Property VaccineName As String
    Public Property DateAdministered As DateTime
    Public Property NextDueDate As DateTime
    Public Property Status As String
    Public Property OwnerName As String
    Public Property OwnerContact As String
End Class

Public Class VaccinationRepository

    Public Shared Function AddVaccination(petId As Integer, vetId As Integer, vaccineName As String, dateAdministered As DateTime, nextDueDate As DateTime) As Boolean
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "INSERT INTO Vaccination (PetID, VetID, VaccineName, DateAdministered, NextDueDate) " &
                            "VALUES (@PetID, @VetID, @VaccineName, @DateAdministered, @NextDueDate)"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@PetID", petId)
                    cmd.Parameters.AddWithValue("@VetID", vetId)
                    cmd.Parameters.AddWithValue("@VaccineName", vaccineName)
                    cmd.Parameters.AddWithValue("@DateAdministered", dateAdministered)
                    cmd.Parameters.AddWithValue("@NextDueDate", nextDueDate)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Shared Function GetAllVaccinations() As List(Of VaccinationDisplayInfo)
        Dim list As New List(Of VaccinationDisplayInfo)
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "SELECT v.VaccinationID, v.VaccineName, v.DateAdministered, v.NextDueDate, " &
                            "p.PetName, p.Breed, p.Species, p.DateOfBirth, p.ImagePath, " &
                            "o.FullName, o.ContactNumber " &
                            "FROM Vaccination v " &
                            "JOIN Pet p ON v.PetID = p.PetID " &
                            "JOIN Owner o ON p.OwnerID = o.OwnerID " &
                            "ORDER BY v.DateAdministered DESC"
                Using cmd As New SqliteCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim dob = Convert.ToDateTime(reader("DateOfBirth"))
                            Dim age = DateTime.Now.Year - dob.Year
                            If DateTime.Now.DayOfYear < dob.DayOfYear Then age -= 1
                            If age < 0 Then age = 0
                            
                            Dim nextDue = Convert.ToDateTime(reader("NextDueDate"))
                            Dim status As String
                            If nextDue < DateTime.Now Then
                                status = "Overdue"
                            ElseIf (nextDue - DateTime.Now).TotalDays <= 30 Then
                                status = "Due Soon"
                            Else
                                status = "Completed"
                            End If

                            list.Add(New VaccinationDisplayInfo With {
                                .VaccinationID = Convert.ToInt32(reader("VaccinationID")),
                                .VaccineName = reader("VaccineName").ToString(),
                                .DateAdministered = Convert.ToDateTime(reader("DateAdministered")),
                                .NextDueDate = nextDue,
                                .PetName = reader("PetName").ToString(),
                                .PetBreed = reader("Breed").ToString() & " • " & age & "y",
                                .PetSpecies = reader("Species").ToString(),
                                .ImagePath = If(IsDBNull(reader("ImagePath")), "", reader("ImagePath").ToString()),
                                .OwnerName = reader("FullName").ToString(),
                                .OwnerContact = reader("ContactNumber").ToString(),
                                .Status = status
                            })
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
        End Try
        Return list
    End Function

End Class
