Imports Microsoft.Data.Sqlite

Public Class MedicalVisitDisplayInfo
    Public Property VisitID As Integer
    Public Property PetName As String
    Public Property PetBreed As String
    Public Property Species As String
    Public Property Reason As String
    Public Property Treatment As String
    Public Property VisitDate As DateTime
    Public Property Doctor As String
    Public Property OwnerContact As String
    Public Property ImagePath As String
End Class

Public Class MedicalVisitRepository
    Public Shared Function AddMedicalVisit(petId As Integer, vetId As Integer, visitDate As DateTime, treatment As String) As Boolean
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "INSERT INTO MedicalVisit (PetID, VetID, VisitDate, Treatment) " &
                            "VALUES (@PetID, @VetID, @VisitDate, @Treatment)"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@PetID", petId)
                    cmd.Parameters.AddWithValue("@VetID", vetId)
                    cmd.Parameters.AddWithValue("@VisitDate", visitDate)
                    cmd.Parameters.AddWithValue("@Treatment", treatment)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Shared Function GetAllMedicalVisits() As List(Of MedicalVisitDisplayInfo)
        Dim list As New List(Of MedicalVisitDisplayInfo)
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "SELECT v.VisitID, v.VisitDate, v.Treatment, " &
                            "p.PetName, p.Breed, p.Species, p.DateOfBirth, p.ImagePath, " &
                            "o.FullName, o.ContactNumber, " &
                            "vet.FullName AS VetName " &
                            "FROM MedicalVisit v " &
                            "JOIN Pet p ON v.PetID = p.PetID " &
                            "JOIN Owner o ON p.OwnerID = o.OwnerID " &
                            "LEFT JOIN Veterinarian vet ON v.VetID = vet.VetID " &
                            "ORDER BY v.VisitDate DESC"
                Using cmd As New SqliteCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim dob = Convert.ToDateTime(reader("DateOfBirth"))
                            Dim age = DateTime.Now.Year - dob.Year
                            If DateTime.Now.DayOfYear < dob.DayOfYear Then age -= 1
                            If age < 0 Then age = 0

                            list.Add(New MedicalVisitDisplayInfo With {
                                .VisitID = Convert.ToInt32(reader("VisitID")),
                                .VisitDate = Convert.ToDateTime(reader("VisitDate")),
                                .Treatment = reader("Treatment").ToString(),
                                .PetName = reader("PetName").ToString(),
                                .PetBreed = reader("Breed").ToString() & " • " & age & "y",
                                .Species = reader("Species").ToString(),
                                .OwnerContact = reader("ContactNumber").ToString(),
                                .Doctor = If(Not DBNull.Value.Equals(reader("VetName")), reader("VetName").ToString(), "Dr. Silva"),
                                .Reason = "Checkup",
                                .ImagePath = If(Not DBNull.Value.Equals(reader("ImagePath")), reader("ImagePath").ToString(), "")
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
