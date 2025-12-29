<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        GroupBox1 = New GroupBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        lblCostSummary = New Label()
        lblTypeSummary = New Label()
        lblNumberSummary = New Label()
        lblNameSummary = New Label()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtCustomerNameInput = New TextBox()
        txtVehicleNumberInput = New TextBox()
        cboVehicleType = New ComboBox()
        cboServiceType = New ComboBox()
        btnClear = New Button()
        btnOK = New Button()
        btnExit = New Button()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(lblCostSummary)
        GroupBox1.Controls.Add(lblTypeSummary)
        GroupBox1.Controls.Add(lblNumberSummary)
        GroupBox1.Controls.Add(lblNameSummary)
        GroupBox1.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        GroupBox1.Location = New Point(19, 226)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(489, 275)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Summery"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(26, 208)
        Label5.Name = "Label5"
        Label5.Size = New Size(150, 25)
        Label5.TabIndex = 4
        Label5.Text = "Service Cost :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(26, 151)
        Label6.Name = "Label6"
        Label6.Size = New Size(152, 25)
        Label6.TabIndex = 5
        Label6.Text = "Service Type :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(26, 100)
        Label7.Name = "Label7"
        Label7.Size = New Size(186, 25)
        Label7.TabIndex = 6
        Label7.Text = "Vehical Number :"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(26, 52)
        Label8.Name = "Label8"
        Label8.Size = New Size(85, 25)
        Label8.TabIndex = 7
        Label8.Text = "Name :"
        ' 
        ' lblCostSummary
        ' 
        lblCostSummary.AutoSize = True
        lblCostSummary.Location = New Point(290, 208)
        lblCostSummary.Name = "lblCostSummary"
        lblCostSummary.Size = New Size(18, 25)
        lblCostSummary.TabIndex = 3
        lblCostSummary.Text = "."
        ' 
        ' lblTypeSummary
        ' 
        lblTypeSummary.AutoSize = True
        lblTypeSummary.Location = New Point(290, 151)
        lblTypeSummary.Name = "lblTypeSummary"
        lblTypeSummary.Size = New Size(18, 25)
        lblTypeSummary.TabIndex = 2
        lblTypeSummary.Text = "."
        ' 
        ' lblNumberSummary
        ' 
        lblNumberSummary.AutoSize = True
        lblNumberSummary.Location = New Point(290, 100)
        lblNumberSummary.Name = "lblNumberSummary"
        lblNumberSummary.Size = New Size(18, 25)
        lblNumberSummary.TabIndex = 1
        lblNumberSummary.Text = "."
        ' 
        ' lblNameSummary
        ' 
        lblNameSummary.AutoSize = True
        lblNameSummary.Location = New Point(290, 52)
        lblNameSummary.Name = "lblNameSummary"
        lblNameSummary.Size = New Size(18, 25)
        lblNameSummary.TabIndex = 0
        lblNameSummary.Text = "."
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Label1.Location = New Point(68, 20)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 25)
        Label1.TabIndex = 0
        Label1.Text = "Customer Name :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Label2.Location = New Point(68, 59)
        Label2.Name = "Label2"
        Label2.Size = New Size(162, 25)
        Label2.TabIndex = 1
        Label2.Text = "Vehical Name :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Label3.Location = New Point(68, 124)
        Label3.Name = "Label3"
        Label3.Size = New Size(151, 25)
        Label3.TabIndex = 2
        Label3.Text = "Vehical Type :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        Label4.Location = New Point(68, 169)
        Label4.Name = "Label4"
        Label4.Size = New Size(152, 25)
        Label4.TabIndex = 3
        Label4.Text = "Service Type :"
        ' 
        ' txtCustomerNameInput
        ' 
        txtCustomerNameInput.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        txtCustomerNameInput.Location = New Point(309, 12)
        txtCustomerNameInput.Name = "txtCustomerNameInput"
        txtCustomerNameInput.Size = New Size(359, 34)
        txtCustomerNameInput.TabIndex = 4
        ' 
        ' txtVehicleNumberInput
        ' 
        txtVehicleNumberInput.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        txtVehicleNumberInput.Location = New Point(309, 60)
        txtVehicleNumberInput.Name = "txtVehicleNumberInput"
        txtVehicleNumberInput.Size = New Size(359, 34)
        txtVehicleNumberInput.TabIndex = 5
        ' 
        ' cboVehicleType
        ' 
        cboVehicleType.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        cboVehicleType.FormattingEnabled = True
        cboVehicleType.Location = New Point(309, 121)
        cboVehicleType.Name = "cboVehicleType"
        cboVehicleType.Size = New Size(359, 33)
        cboVehicleType.TabIndex = 6
        ' 
        ' cboServiceType
        ' 
        cboServiceType.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        cboServiceType.FormattingEnabled = True
        cboServiceType.Location = New Point(309, 169)
        cboServiceType.Name = "cboServiceType"
        cboServiceType.Size = New Size(359, 33)
        cboServiceType.TabIndex = 7
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        btnClear.Location = New Point(514, 342)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(154, 51)
        btnClear.TabIndex = 8
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnOK
        ' 
        btnOK.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        btnOK.Location = New Point(514, 243)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(154, 51)
        btnOK.TabIndex = 9
        btnOK.Text = "OK"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Times New Roman", 13.8F, FontStyle.Bold)
        btnExit.Location = New Point(514, 450)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(154, 51)
        btnExit.TabIndex = 10
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Red
        ClientSize = New Size(680, 524)
        Controls.Add(btnClear)
        Controls.Add(btnOK)
        Controls.Add(btnExit)
        Controls.Add(cboServiceType)
        Controls.Add(cboVehicleType)
        Controls.Add(txtVehicleNumberInput)
        Controls.Add(txtCustomerNameInput)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "ABC Service Station"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblCostSummary As Label
    Friend WithEvents lblTypeSummary As Label
    Friend WithEvents lblNumberSummary As Label
    Friend WithEvents lblNameSummary As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtCustomerNameInput As TextBox
    Friend WithEvents txtVehicleNumberInput As TextBox
    Friend WithEvents cboVehicleType As ComboBox
    Friend WithEvents cboServiceType As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnOK As Button
    Friend WithEvents btnExit As Button

End Class
