Public Class frmPizzaBase
    Private Sub btnBaseSelect_Click(sender As Object, e As EventArgs) Handles btnBaseSelect.Click
        Dim baseCost As Integer = 0

        If rdoStandard.Checked Then
            baseCost = 500
        ElseIf rdoThin.Checked Then
            baseCost = 350
        ElseIf rdoStuffed.Checked Then
            baseCost = 200
        Else
            MessageBox.Show("Please select a Pizza Base.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        txtBaseCost.Text = baseCost.ToString("N0")
    End Sub

    Private Sub btnSauceSelect_Click(sender As Object, e As EventArgs) Handles btnSauceSelect.Click
        Dim sauceCost As Integer = 0

        If rdoTomato.Checked Then
            sauceCost = 100
        ElseIf rdoBarbeque.Checked Then
            sauceCost = 200
        Else
            MessageBox.Show("Please select a Sauce.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        txtSauceCost.Text = sauceCost.ToString("N0")
    End Sub

    Private Sub btnToppingSelect_Click(sender As Object, e As EventArgs) Handles btnToppingSelect.Click
        Dim toppingCost As Integer = 0

        If chkHam.Checked Then toppingCost += 150
        If chkCheese.Checked Then toppingCost += 150
        If chkBacon.Checked Then toppingCost += 250
        If chkCapsicum.Checked Then toppingCost += 100
        If chkTree.Checked Then toppingCost += 20
        If chkGarlic.Checked Then toppingCost += 20
        If chkChicken.Checked Then toppingCost += 100
        If chkMushrooms.Checked Then toppingCost += 175
        If chkBeef.Checked Then toppingCost += 2000

        txtToppingCost.Text = toppingCost.ToString("N0")
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click
        Dim baseCost As Double = 0
        Dim sauceCost As Double = 0
        Dim toppingCost As Double = 0
        Dim total As Double
        Dim tax As Double
        Dim netValue As Double


        If Not Double.TryParse(txtBaseCost.Text, baseCost) Then
            MessageBox.Show("Please select a Base first.", "Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If
        If Not Double.TryParse(txtSauceCost.Text, sauceCost) Then

        End If
        If Not Double.TryParse(txtToppingCost.Text, toppingCost) Then

        End If


        total = baseCost + sauceCost + toppingCost
        txtTotal.Text = total.ToString("N2")


        tax = total * 0.02
        txtTax.Text = tax.ToString("N2")


        netValue = total + tax
        txtNetValue.Text = netValue.ToString("N2")

    End Sub


End Class
