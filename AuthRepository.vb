Imports Microsoft.Data.Sqlite

Public Class AuthRepository

    ' Authenticates a Veterinarian by their VetID and Password.
    ' Returns True if successful, False otherwise.
    Public Shared Function AuthenticateVeterinarian(vetIdText As String, password As String) As Boolean
        ' Example ID format might be "DOC-001" or just "1"
        Dim vetId As Integer = ExtractId(vetIdText)
        If vetId <= 0 Then Return False

        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "SELECT COUNT(*) FROM Veterinarian WHERE VetID = @VetID AND Password = @Password"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@VetID", vetId)
                    cmd.Parameters.AddWithValue("@Password", password)
                    Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function

    ' Authenticates an Owner by their OwnerID and Password.
    ' Returns True if successful, False otherwise.
    Public Shared Function AuthenticateOwner(ownerIdText As String, password As String) As Boolean
        ' Example ID format might be "VT-8829" or just "1"
        Dim ownerId As Integer = ExtractId(ownerIdText)
        If ownerId <= 0 Then Return False

        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "SELECT COUNT(*) FROM Owner WHERE OwnerID = @OwnerID AND Password = @Password"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@OwnerID", ownerId)
                    cmd.Parameters.AddWithValue("@Password", password)
                    Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                    Return count > 0
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function

    ' Helper method to extract the numeric ID from text inputs like "DOC-001" or "VT-8829"
    Public Shared Function ExtractId(inputText As String) As Integer
        If String.IsNullOrWhiteSpace(inputText) Then Return 0
        
        ' Just extract all digits from the string
        Dim digitsOnly As String = New String(inputText.Where(AddressOf Char.IsDigit).ToArray())
        
        Dim parsedId As Integer
        If Integer.TryParse(digitsOnly, parsedId) Then
            Return parsedId
        End If
        
        Return 0
    End Function

    Public Shared Function SetVeterinarianPassword(vetIdText As String, password As String) As Boolean
        Dim vetId As Integer = ExtractId(vetIdText)
        If vetId <= 0 OrElse String.IsNullOrWhiteSpace(password) OrElse password.Length < 4 Then Return False

        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim checkQuery = "SELECT Password FROM Veterinarian WHERE VetID = @VetID"
                Using checkCmd As New SqliteCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@VetID", vetId)
                    Dim existingPassword = checkCmd.ExecuteScalar()
                    If existingPassword Is Nothing Then
                        Return False ' User doesn't exist
                    End If
                    If Not existingPassword Is DBNull.Value AndAlso Not String.IsNullOrEmpty(Convert.ToString(existingPassword)) Then
                        Return False ' Password already set
                    End If
                End Using

                Dim query = "UPDATE Veterinarian SET Password = @Password WHERE VetID = @VetID"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@VetID", vetId)
                    cmd.Parameters.AddWithValue("@Password", password)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function

    Public Shared Function SetOwnerPassword(ownerIdText As String, password As String) As Boolean
        Dim ownerId As Integer = ExtractId(ownerIdText)
        If ownerId <= 0 OrElse String.IsNullOrWhiteSpace(password) OrElse password.Length < 4 Then Return False

        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim checkQuery = "SELECT Password FROM Owner WHERE OwnerID = @OwnerID"
                Using checkCmd As New SqliteCommand(checkQuery, conn)
                    checkCmd.Parameters.AddWithValue("@OwnerID", ownerId)
                    Dim existingPassword = checkCmd.ExecuteScalar()
                    If existingPassword Is Nothing Then
                        Return False ' User doesn't exist
                    End If
                    If Not existingPassword Is DBNull.Value AndAlso Not String.IsNullOrEmpty(Convert.ToString(existingPassword)) Then
                        Return False ' Password already set
                    End If
                End Using

                Dim query = "UPDATE Owner SET Password = @Password WHERE OwnerID = @OwnerID"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@OwnerID", ownerId)
                    cmd.Parameters.AddWithValue("@Password", password)
                    Return cmd.ExecuteNonQuery() > 0
                End Using
            End Using
        Catch
            Return False
        End Try
    End Function

    Public Shared Function GetAllVeterinarians() As Dictionary(Of Integer, String)
        Dim vets As New Dictionary(Of Integer, String)()
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "SELECT VetID, FullName FROM Veterinarian ORDER BY FullName"
                Using cmd As New SqliteCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            vets.Add(Convert.ToInt32(reader("VetID")), reader("FullName").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
        End Try
        Return vets
    End Function

End Class
