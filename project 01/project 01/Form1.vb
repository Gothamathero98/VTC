Public Class Form1



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        lblDisplayCourse.Text = txtCourseName.Text
        lblDisplayBatch.Text = txtCourseBatch.Text

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        lblDisplayBatch.Text = " "
        lblDisplayCourse.Text = " "
        txtCourseName.Clear()
        txtCourseBatch.Clear()

    End Sub

    Private Sub btnexit_Click(sender As Object, e As EventArgs) Handles btnexit.Click
        Close()
    End Sub
End Class
