Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        For i As Integer = 1 To 100
            cboPrevious.Items.Add(i.ToString())
            cboCurrent.Items.Add(i.ToString())
        Next
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOk.Click


        Dim previousRead As Integer
        Dim currentRead As Integer
        Dim unitsUsed As Integer
        Dim rate As Integer
        Dim billAmount As Double


        If Not Integer.TryParse(cboPrevious.Text, previousRead) Or Not Integer.TryParse(cboCurrent.Text, currentRead) Then
            MessageBox.Show("Please select valid Previous and Current readings.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If currentRead < previousRead Then
            MessageBox.Show("Current Reading cannot be less than Previous Reading.", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If


        unitsUsed = currentRead - previousRead
        txtUnitsUsed.Text = unitsUsed.ToString()
        txtSummaryName.Text = txtName.Text




        Select Case unitsUsed
            Case Is > 75
                rate = 100
            Case Is >= 65
                rate = 75
            Case Is >= 55
                rate = 65
            Case Is >= 45
                rate = 55
            Case Is >= 35
                rate = 45
            Case Else
                rate = 40
        End Select


        billAmount = unitsUsed * rate


        txtBillAmount.Text = billAmount.ToString("C")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click



        txtAccountNum.Clear()
        txtName.Clear()


        cboPrevious.SelectedIndex = -1
        cboCurrent.SelectedIndex = -1
        cboPrevious.Text = ""
        cboCurrent.Text = ""


        txtUnitsUsed.Clear()
        txtBillAmount.Clear()
        txtSummaryName.Clear()


        txtAccountNum.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub


End Class
