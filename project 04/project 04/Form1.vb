Public Class Form1

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOk.Click

        lblDisplayName.Text = "Name Is : " & txtNameInput.Text
        lblDisplayCourse.Text = "Course Is : " & txtCourseInput.Text

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtNameInput.Clear()
        txtCourseInput.Clear()

        lblDisplayName.Text = ""
        lblDisplayCourse.Text = ""

        txtNameInput.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub


End Class
