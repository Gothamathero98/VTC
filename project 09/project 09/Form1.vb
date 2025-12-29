Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cboVehicleType.Items.Add("Car")
        cboVehicleType.Items.Add("Van")
        cboVehicleType.Items.Add("Bus")
        cboVehicleType.Items.Add("Lorry")
        cboVehicleType.Items.Add("Truck")
        cboVehicleType.Items.Add("Motorbike")


        cboServiceType.Items.Add("Full")
        cboServiceType.Items.Add("Wash")
    End Sub

    Private Sub btnOK_Click(sender As Object, e As EventArgs) Handles btnOK.Click


        Dim vehicleType As String = ""
        Dim serviceType As String = ""
        Dim serviceCost As Integer = 0


        If cboVehicleType.SelectedItem Is Nothing Or cboServiceType.SelectedItem Is Nothing Then
            MessageBox.Show("Please select both Vehicle Type and Service Type.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        vehicleType = cboVehicleType.SelectedItem.ToString()
        serviceType = cboServiceType.SelectedItem.ToString()


        Select Case vehicleType
            Case "Car"
                Select Case serviceType
                    Case "Full" : serviceCost = 5000
                    Case "Wash" : serviceCost = 3000
                End Select
            Case "Van"
                Select Case serviceType
                    Case "Full" : serviceCost = 7000
                    Case "Wash" : serviceCost = 5000
                End Select
            Case "Bus"
                Select Case serviceType
                    Case "Full" : serviceCost = 12000
                    Case "Wash" : serviceCost = 8000
                End Select
            Case "Lorry"
                Select Case serviceType
                    Case "Full" : serviceCost = 15000
                    Case "Wash" : serviceCost = 10000
                End Select
            Case "Truck"
                Select Case serviceType
                    Case "Full" : serviceCost = 15000
                    Case "Wash" : serviceCost = 12500
                End Select
            Case "Motorbike"
                Select Case serviceType
                    Case "Full" : serviceCost = 1500
                    Case "Wash" : serviceCost = 750
                End Select
        End Select

        lblNameSummary.Text = txtCustomerNameInput.Text
        lblNumberSummary.Text = txtVehicleNumberInput.Text
        lblTypeSummary.Text = serviceType
        lblCostSummary.Text = serviceCost.ToString("C")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click



        txtCustomerNameInput.Clear()
        txtVehicleNumberInput.Clear()


        cboVehicleType.SelectedIndex = -1
        cboServiceType.SelectedIndex = -1
        cboVehicleType.Text = ""
        cboServiceType.Text = ""


        lblNameSummary.Text = ""
        lblNumberSummary.Text = ""
        lblTypeSummary.Text = ""
        lblCostSummary.Text = ""


        txtCustomerNameInput.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Me.Close()
    End Sub
End Class
