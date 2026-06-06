Friend Module Program
    Public CurrentUserId As Integer = 0
    Public CurrentUserRole As String = ""

    ' Start and set HighDpiMode, Styles and TextRenderingDefault.
    <STAThread()>
    Friend Sub Main(args As String())
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        
        Try
            DatabaseManager.InitializeDatabase()
        Catch ex As Exception
            Dim errorMsg As String = "Database Initialization Error: " & ex.Message
            If ex.InnerException IsNot Nothing Then
                errorMsg &= vbCrLf & "Inner Exception: " & ex.InnerException.Message
            End If
            System.IO.File.WriteAllText("error.log", errorMsg & vbCrLf & ex.StackTrace)
            MessageBox.Show(errorMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Environment.Exit(1)
        End Try

        Application.Run(New Form1)
    End Sub

End Module
