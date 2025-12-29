Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cboItem.Items.Add("Lemon")
        cboItem.Items.Add("Avocado")
        cboItem.Items.Add("Apple")
        cboItem.Items.Add("Pineapple")
        cboItem.Items.Add("Ice")
        cboItem.Items.Add("Snobbery")
        cboItem.Items.Add("Wood apple")


        For i As Integer = 1 To 25
            cboAmount.Items.Add(i.ToString())
        Next
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click


        Dim basePrice As Integer = 0
        Dim quantity As Integer
        Dim totalCost As Integer


        If cboItem.SelectedItem Is Nothing Then
            MessageBox.Show("Please select an Item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not Integer.TryParse(cboAmount.Text, quantity) Then
            MessageBox.Show("Please select a valid Amount (1-25).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        txtSelectedItem.Text = cboItem.SelectedItem.ToString()
        txtSelectedAmount.Text = quantity.ToString()


        Select Case cboItem.SelectedItem.ToString()
            Case "Lemon" : basePrice = 100
            Case "Avocado" : basePrice = 160
            Case "Apple" : basePrice = 95
            Case "Pineapple" : basePrice = 110
            Case "Ice" : basePrice = 120
            Case "Snobbery" : basePrice = 130
            Case "Wood apple" : basePrice = 80
            Case Else : basePrice = 0
        End Select


        totalCost = basePrice * quantity


        txtCost.Text = totalCost.ToString("C")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click



        cboItem.SelectedIndex = -1
        cboAmount.SelectedIndex = -1


        txtSelectedItem.Clear()
        txtSelectedAmount.Clear()
        txtCost.Clear()


        cboItem.Text = ""
        cboAmount.Text = ""


        cboItem.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub
End Class

