Public Class Form1

    Dim validusername As String = "jam"
    Dim validPassword As String = "123"
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click


        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        Try
            ' Check for empty fields
            If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
                Throw New ApplicationException("Username and password cannot be empty.")
            End If

            If username = validUsername AndAlso password = validPassword Then
                lblMessage.Text = "Login successful!"
                lblMessage.ForeColor = Color.Green
            Else
                lblMessage.Text = "Invalid username or password."
                lblMessage.ForeColor = Color.Red
            End If

        Catch ex As ApplicationException
            lblMessage.Text = "Empty!"
            lblMessage.ForeColor = Color.Red


        Catch ex As Exception
            lblMessage.Text = "An unexpected error occurred."
            lblMessage.ForeColor = Color.Red
        End Try
    End Sub
End Class
