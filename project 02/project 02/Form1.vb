Public Class Form1

    Private Sub Calculate(operation As Char)
        Dim num1 As Double
        Dim num2 As Double
        Dim result As Double = 0.0


        If Double.TryParse(txtNumber1.Text, num1) And Double.TryParse(txtNumber2.Text, num2) Then
            Select Case operation
                Case "+"c
                    result = num1 + num2
                Case "-"c
                    result = num1 - num2
                Case "*"c
                    result = num1 * num2
                Case "/"c

                    If num2 <> 0 Then
                        result = num1 / num2
                    Else
                        txtTotal.Text = "Error: Div by Zero"
                        Exit Sub
                    End If
            End Select


            txtTotal.Text = result.ToString()

        Else

            txtTotal.Text = "Invalid Input"
        End If
    End Sub



    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Calculate("+"c)
    End Sub

    Private Sub btnSubtract_Click(sender As Object, e As EventArgs) Handles btnSubtract.Click
        Calculate("-"c)
    End Sub

    Private Sub btnMultiply_Click(sender As Object, e As EventArgs) Handles btnMultiply.Click
        Calculate("*"c)
    End Sub

    Private Sub btnDivide_Click(sender As Object, e As EventArgs) Handles btnDivide.Click
        Calculate("/"c)
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click


        txtNumber1.Clear()
        txtNumber2.Clear()
        txtTotal.Clear()
        txtNumber1.Focus()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub

End Class
