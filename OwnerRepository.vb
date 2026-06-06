Imports Microsoft.Data.Sqlite

Public Class OwnerRepository

    Public Shared Function AddOwner(fullName As String, phone As String, email As String) As Integer
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "INSERT INTO Owner (FullName, ContactNumber, Email, Password) VALUES (@FullName, @Phone, @Email, 'password'); SELECT last_insert_rowid();"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@FullName", fullName)
                    cmd.Parameters.AddWithValue("@Phone", phone)
                    cmd.Parameters.AddWithValue("@Email", email)
                    Return Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Shared Function GetOwnerById(ownerId As Integer) As String
        Dim ownerName As String = "Unknown Owner"
        Try
            Using conn = DatabaseManager.GetConnection()
                conn.Open()
                Dim query = "SELECT FullName FROM Owner WHERE OwnerID = @OwnerID"
                Using cmd As New SqliteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@OwnerID", ownerId)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                        ownerName = result.ToString()
                    End If
                End Using
            End Using
        Catch ex As Exception
        End Try
        Return ownerName
    End Function

End Class
