Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim userName As String = TextBox1.Text.Trim()
            Dim userPassword As String = TextBox2.Text.Trim()

            'Check for empty fields and throw an exception
            If userName = "" OrElse userPassword = "" Then
                Throw New Exception("Username and Password are required.")
            End If

            Dim correctUserName As String = "Lester"
            Dim correctPassword As String = "1234567890"

            'Validate credentials
            If userName = correctUserName AndAlso userPassword = correctPassword Then
                Label1.ForeColor = Color.Green
                Label1.Text = "Login Successful!"
            Else
                'If credentials are wrong, also throw an exception to reuse Catch block
                Throw New Exception("Invalid username or password.")
            End If

        Catch ex As Exception
            Label1.ForeColor = Color.Red
            Label1.Text = ex.Message
        End Try
    End Sub
End Class
