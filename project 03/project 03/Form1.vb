Public Class Form1
    Private Sub btnTotal_Click(sender As Object, e As EventArgs) Handles btnTotal.Click
        Dim mark1 As Double
        Dim mark2 As Double
        Dim totalMarks As Double

        If Double.TryParse(txtSubject1.Text, mark1) And Double.TryParse(txtSubject2.Text, mark2) Then
            totalMarks = mark1 + mark2

            txtTotal.Text = totalMarks.ToString()
        Else

            txtTotal.Text = "Invalid Input"
            txtAverage.Clear()
            txtGrade.Clear()
        End If
    End Sub

    Private Sub btnAverage_Click(sender As Object, e As EventArgs) Handles btnAverage.Click
        Dim totalMarks As Double
        Dim averageMark As Double


        If Double.TryParse(txtTotal.Text, totalMarks) Then

            averageMark = totalMarks / 2


            txtAverage.Text = averageMark.ToString("N2")
        Else

            txtAverage.Text = "Calc Total First"
            txtGrade.Clear()
        End If
    End Sub

    Private Sub btnGrade_Click(sender As Object, e As EventArgs) Handles btnGrade.Click
        Dim averageMark As Double
        Dim grade As String = ""


        If Double.TryParse(txtAverage.Text, averageMark) Then
            Select Case averageMark
                Case Is >= 90
                    grade = "A+"
                Case Is >= 80
                    grade = "A"
                Case Is >= 70
                    grade = "B"
                Case Is >= 60
                    grade = "C"
                Case Is >= 50
                    grade = "D"
                Case Else
                    grade = "F"
            End Select


            txtGrade.Text = grade
        Else

            txtGrade.Text = "Calc Average First"
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click


        txtSubject1.Clear()
        txtSubject2.Clear()
        txtTotal.Clear()
        txtAverage.Clear()
        txtGrade.Clear()


        txtSubject1.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub

End Class
