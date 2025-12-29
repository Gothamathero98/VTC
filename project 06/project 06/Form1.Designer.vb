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
        txtUnitsUsed = New TextBox()
        txtBillAmount = New TextBox()
        txtSummaryName = New TextBox()
        lblName = New Label()
        lblBillAmount = New Label()
        lblUnitUsed = New Label()
        lblAccountNumber = New Label()
        lblCustomerName = New Label()
        lblReading = New Label()
        lblRead2 = New Label()
        txtName = New TextBox()
        txtAccountNum = New TextBox()
        cboPrevious = New ComboBox()
        cboCurrent = New ComboBox()
        btnExit = New Button()
        btnClear = New Button()
        btnOk = New Button()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtUnitsUsed)
        GroupBox1.Controls.Add(txtBillAmount)
        GroupBox1.Controls.Add(txtSummaryName)
        GroupBox1.Controls.Add(lblName)
        GroupBox1.Controls.Add(lblBillAmount)
        GroupBox1.Controls.Add(lblUnitUsed)
        GroupBox1.Location = New Point(31, 255)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(394, 158)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "GroupBox1"
        ' 
        ' txtUnitsUsed
        ' 
        txtUnitsUsed.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtUnitsUsed.Location = New Point(170, 36)
        txtUnitsUsed.Name = "txtUnitsUsed"
        txtUnitsUsed.Size = New Size(125, 30)
        txtUnitsUsed.TabIndex = 6
        ' 
        ' txtBillAmount
        ' 
        txtBillAmount.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtBillAmount.Location = New Point(170, 73)
        txtBillAmount.Name = "txtBillAmount"
        txtBillAmount.Size = New Size(125, 30)
        txtBillAmount.TabIndex = 7
        ' 
        ' txtSummaryName
        ' 
        txtSummaryName.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtSummaryName.Location = New Point(170, 111)
        txtSummaryName.Name = "txtSummaryName"
        txtSummaryName.Size = New Size(125, 30)
        txtSummaryName.TabIndex = 8
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblName.Location = New Point(31, 118)
        lblName.Name = "lblName"
        lblName.Size = New Size(71, 23)
        lblName.TabIndex = 6
        lblName.Text = "Name :"
        ' 
        ' lblBillAmount
        ' 
        lblBillAmount.AutoSize = True
        lblBillAmount.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblBillAmount.Location = New Point(31, 76)
        lblBillAmount.Name = "lblBillAmount"
        lblBillAmount.Size = New Size(120, 23)
        lblBillAmount.TabIndex = 5
        lblBillAmount.Text = "Bill Amount :"
        ' 
        ' lblUnitUsed
        ' 
        lblUnitUsed.AutoSize = True
        lblUnitUsed.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblUnitUsed.Location = New Point(31, 39)
        lblUnitUsed.Name = "lblUnitUsed"
        lblUnitUsed.Size = New Size(105, 23)
        lblUnitUsed.TabIndex = 4
        lblUnitUsed.Text = "Unit Used :"
        ' 
        ' lblAccountNumber
        ' 
        lblAccountNumber.AutoSize = True
        lblAccountNumber.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblAccountNumber.Location = New Point(31, 62)
        lblAccountNumber.Name = "lblAccountNumber"
        lblAccountNumber.Size = New Size(249, 23)
        lblAccountNumber.TabIndex = 0
        lblAccountNumber.Text = "Customer Account Number: "
        ' 
        ' lblCustomerName
        ' 
        lblCustomerName.AutoSize = True
        lblCustomerName.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblCustomerName.Location = New Point(31, 102)
        lblCustomerName.Name = "lblCustomerName"
        lblCustomerName.Size = New Size(153, 23)
        lblCustomerName.TabIndex = 1
        lblCustomerName.Text = "Customer Name:"
        ' 
        ' lblReading
        ' 
        lblReading.AutoSize = True
        lblReading.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblReading.Location = New Point(31, 143)
        lblReading.Name = "lblReading"
        lblReading.Size = New Size(169, 23)
        lblReading.TabIndex = 2
        lblReading.Text = "Previous Reading :"
        ' 
        ' lblRead2
        ' 
        lblRead2.AutoSize = True
        lblRead2.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblRead2.Location = New Point(31, 188)
        lblRead2.Name = "lblRead2"
        lblRead2.Size = New Size(168, 23)
        lblRead2.TabIndex = 3
        lblRead2.Text = "Current Reading : "
        ' 
        ' txtName
        ' 
        txtName.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtName.Location = New Point(281, 95)
        txtName.Name = "txtName"
        txtName.Size = New Size(277, 30)
        txtName.TabIndex = 4
        ' 
        ' txtAccountNum
        ' 
        txtAccountNum.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtAccountNum.Location = New Point(281, 55)
        txtAccountNum.Name = "txtAccountNum"
        txtAccountNum.Size = New Size(277, 30)
        txtAccountNum.TabIndex = 5
        ' 
        ' cboPrevious
        ' 
        cboPrevious.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        cboPrevious.FormattingEnabled = True
        cboPrevious.Location = New Point(281, 140)
        cboPrevious.Name = "cboPrevious"
        cboPrevious.Size = New Size(277, 31)
        cboPrevious.TabIndex = 6
        ' 
        ' cboCurrent
        ' 
        cboCurrent.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        cboCurrent.FormattingEnabled = True
        cboCurrent.Location = New Point(281, 188)
        cboCurrent.Name = "cboCurrent"
        cboCurrent.Size = New Size(277, 31)
        cboCurrent.TabIndex = 7
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnExit.Location = New Point(464, 368)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 45)
        btnExit.TabIndex = 8
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnClear.Location = New Point(464, 317)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 45)
        btnClear.TabIndex = 9
        btnClear.Text = "clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnOk
        ' 
        btnOk.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnOk.Location = New Point(464, 266)
        btnOk.Name = "btnOk"
        btnOk.Size = New Size(94, 45)
        btnOk.TabIndex = 10
        btnOk.Text = "ok"
        btnOk.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Tomato
        ClientSize = New Size(591, 450)
        Controls.Add(btnOk)
        Controls.Add(btnClear)
        Controls.Add(btnExit)
        Controls.Add(cboCurrent)
        Controls.Add(cboPrevious)
        Controls.Add(txtAccountNum)
        Controls.Add(txtName)
        Controls.Add(GroupBox1)
        Controls.Add(lblRead2)
        Controls.Add(lblReading)
        Controls.Add(lblAccountNumber)
        Controls.Add(lblCustomerName)
        Name = "Form1"
        Text = "Electricity Bill Calculation"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblName As Label
    Friend WithEvents lblBillAmount As Label
    Friend WithEvents lblUnitUsed As Label
    Friend WithEvents lblCustomerName As Label
    Friend WithEvents lblAccountNumber As Label
    Friend WithEvents lblReading As Label
    Friend WithEvents lblRead2 As Label
    Friend WithEvents txtUnitsUsed As TextBox
    Friend WithEvents txtBillAmount As TextBox
    Friend WithEvents txtSummaryName As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtAccountNum As TextBox
    Friend WithEvents cboPrevious As ComboBox
    Friend WithEvents cboCurrent As ComboBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnOk As Button

End Class
