Public Class Form1
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click


        Dim basicSalary As Double
        Dim epfAmount As Double
        Dim allowance As Double = 0.0
        Dim deductionAmount As Double = 0.0
        Dim netSalary As Double

        If Not Double.TryParse(txtBasicSalaryInput.Text, basicSalary) Or basicSalary <= 0 Then
            MessageBox.Show("Please enter a valid Basic Salary.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtBasicSalaryInput.Focus()
            Exit Sub
        End If


        txtBasicSalary.Text = basicSalary.ToString("N2")


        epfAmount = basicSalary * 0.08
        txtEPF.Text = epfAmount.ToString("N2")


        If rdoIT.Checked Then
            allowance = 3000
        ElseIf rdoHR.Checked Then
            allowance = 3500
        ElseIf rdoAccount.Checked Then
            allowance = 4000
        ElseIf rdoAdmin.Checked Then
            allowance = 5500
        Else
            MessageBox.Show("Please select a Department.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            txtAllowance.Clear()
            txtDeduction.Clear()
            txtNetSalary.Clear()
            Exit Sub
        End If
        txtAllowance.Text = allowance.ToString("N2")


        If chkFestival.Checked Then
            deductionAmount += 2000
        End If
        If chkSalary.Checked Then
            deductionAmount += 3000
        End If
        txtDeduction.Text = deductionAmount.ToString("N2")


        netSalary = (basicSalary + allowance) - (epfAmount + deductionAmount)
        txtNetSalary.Text = netSalary.ToString("N2")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click


        txtBasicSalaryInput.Clear()

        txtBasicSalary.Clear()
        txtEPF.Clear()
        txtAllowance.Clear()
        txtDeduction.Clear()
        txtNetSalary.Clear()


        rdoIT.Checked = False
        rdoHR.Checked = False
        rdoAccount.Checked = False
        rdoAdmin.Checked = False


        chkFestival.Checked = False
        chkSalary.Checked = False

        txtBasicSalaryInput.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub

End Class
