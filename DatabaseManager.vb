Imports Microsoft.Data.Sqlite
Imports System.IO

Public Class DatabaseManager
    ' Path to the SQLite database file
    Private Shared ReadOnly dbPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "VetTrack.sqlite")

    ' Method to get a new connection
    Public Shared Function GetConnection() As SqliteConnection
        Dim connString As String = $"Data Source={dbPath};"
        Return New SqliteConnection(connString)
    End Function

    ' Method to initialize database tables
    Public Shared Sub InitializeDatabase()
        Try
            Using conn As SqliteConnection = GetConnection()
                conn.Open()

                Dim commands As String() = {
                    "CREATE TABLE IF NOT EXISTS Owner (OwnerID INTEGER PRIMARY KEY AUTOINCREMENT, FullName VARCHAR(255), ContactNumber VARCHAR(50), Email VARCHAR(255), Address VARCHAR(255), Password VARCHAR(255));",
                    "CREATE TABLE IF NOT EXISTS Pet (PetID INTEGER PRIMARY KEY AUTOINCREMENT, OwnerID INTEGER, PetName VARCHAR(255), Species VARCHAR(100), Breed VARCHAR(100), Gender VARCHAR(50), DateOfBirth DATETIME, Weight DOUBLE, FOREIGN KEY (OwnerID) REFERENCES Owner(OwnerID));",
                    "CREATE TABLE IF NOT EXISTS Veterinarian (VetID INTEGER PRIMARY KEY AUTOINCREMENT, FullName VARCHAR(255), ContactNumber VARCHAR(50), Specialization VARCHAR(255), Password VARCHAR(255));",
                    "CREATE TABLE IF NOT EXISTS Vaccination (VaccinationID INTEGER PRIMARY KEY AUTOINCREMENT, PetID INTEGER, VetID INTEGER, VaccineName VARCHAR(255), DateAdministered DATETIME, NextDueDate DATETIME, FOREIGN KEY (PetID) REFERENCES Pet(PetID), FOREIGN KEY (VetID) REFERENCES Veterinarian(VetID));",
                    "CREATE TABLE IF NOT EXISTS MedicalVisit (VisitID INTEGER PRIMARY KEY AUTOINCREMENT, PetID INTEGER, VetID INTEGER, VisitDate DATETIME, Treatment VARCHAR(255), FOREIGN KEY (PetID) REFERENCES Pet(PetID), FOREIGN KEY (VetID) REFERENCES Veterinarian(VetID));",
                    "CREATE TABLE IF NOT EXISTS HealthReport (ReportID INTEGER PRIMARY KEY AUTOINCREMENT, PetID INTEGER, ReportContact VARCHAR(50), GeneratedDate DATETIME, FOREIGN KEY (PetID) REFERENCES Pet(PetID));"
                }

                For Each cmdText In commands
                    Using cmd As New SqliteCommand(cmdText, conn)
                        cmd.ExecuteNonQuery()
                    End Using
                Next
                
                ' Add Password columns if they don't exist (Migration for existing DBs)
                Try
                    Using cmd As New SqliteCommand("ALTER TABLE Owner ADD COLUMN Password VARCHAR(255);", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                    Using cmd As New SqliteCommand("UPDATE Owner SET Password = 'password' WHERE Password IS NULL;", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                    ' Column might already exist
                End Try
                
                Try
                    Using cmd As New SqliteCommand("ALTER TABLE Veterinarian ADD COLUMN Password VARCHAR(255);", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                    Using cmd As New SqliteCommand("UPDATE Veterinarian SET Password = 'password' WHERE Password IS NULL;", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                    ' Column might already exist
                End Try

                Try
                    Using cmd As New SqliteCommand("ALTER TABLE Pet ADD COLUMN ImagePath VARCHAR(500);", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                    ' Column might already exist
                End Try

                Try
                    Using cmd As New SqliteCommand("ALTER TABLE Pet ADD COLUMN AddedByVetID INTEGER;", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                    Using cmd As New SqliteCommand("UPDATE Pet SET AddedByVetID = 1 WHERE AddedByVetID IS NULL;", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                    ' Column might already exist
                End Try

                Try
                    Using cmd As New SqliteCommand("UPDATE Veterinarian SET FullName = 'Dr. Amila Silva' WHERE VetID = 1 AND FullName = 'Dr. Sarah Jenkins';", conn)
                        cmd.ExecuteNonQuery()
                    End Using
                Catch
                End Try

                ' Check if Owner table is empty to seed dummy data
                Using checkCmd As New SqliteCommand("SELECT COUNT(*) FROM Owner", conn)
                    Dim count As Long = Convert.ToInt64(checkCmd.ExecuteScalar())
                    If count = 0 Then
                        SeedDummyData(conn)
                    End If
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Failed to initialize database tables.", ex)
        End Try
    End Sub
    
    Private Shared Sub SeedDummyData(conn As SqliteConnection)
        Dim seedCommands As String() = {
            "INSERT INTO Owner (FullName, ContactNumber, Email, Address, Password) VALUES ('Jane Doe', '555-0100', 'jane.doe@example.com', '123 Pet Lane', 'password');",
            "INSERT INTO Veterinarian (FullName, ContactNumber, Specialization, Password) VALUES ('Dr. Amila Silva', '555-0200', 'General Surgery', 'password');",
            "INSERT INTO Pet (OwnerID, PetName, Species, Breed, Gender, DateOfBirth, Weight) VALUES (1, 'Luna', 'Dog', 'Golden Retriever', 'Female', '2020-05-15', 25.5);"
        }
        For Each cmdText In seedCommands
            Using cmd As New SqliteCommand(cmdText, conn)
                cmd.ExecuteNonQuery()
            End Using
        Next
        
        ' Seed historical visits for trend chart
        Dim rnd As New Random()
        For i = 0 To 15
            Dim randomDays = rnd.Next(0, 150)
            Dim vDate = DateTime.Now.AddDays(-randomDays).ToString("yyyy-MM-dd HH:mm:ss")
            Dim cmdText = $"INSERT INTO MedicalVisit (PetID, VetID, VisitDate, Treatment) VALUES (1, 1, '{vDate}', 'General Checkup');"
            Using cmd As New SqliteCommand(cmdText, conn)
                cmd.ExecuteNonQuery()
            End Using
        Next
    End Sub
End Class
