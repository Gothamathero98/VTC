Public Class Form1
    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click

        Dim totalBill As Double
        Dim taxRate As Double = 0.0
        Dim taxAmount As Double
        Dim grandTotal As Double


        If Not Double.TryParse(txtTotalBillInput.Text, totalBill) Or totalBill < 0 Then
            MessageBox.Show("Please enter a valid Total Bill amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtTotalBillInput.Focus()
            Exit Sub
        End If

        Select Case totalBill
            Case Is >= 50000
                taxRate = 0.1
            Case Is >= 20000
                taxRate = 0.07
            Case Is >= 10000
                taxRate = 0.05
            Case Is >= 5000
                taxRate = 0.02
            Case Else
                taxRate = 0.00
        End Select

        taxAmount = totalBill * taxRate


        grandTotal = totalBill + taxAmount

        txtTax.Text = taxAmount.ToString("N2")
        txtGrandTotal.Text = grandTotal.ToString("N2")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click


        txtTotalBillInput.Clear()
        txtTax.Clear()
        txtGrandTotal.Clear()


        txtTotalBillInput.Focus()
    End Sub
End Class
