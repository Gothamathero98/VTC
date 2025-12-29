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
        chkFestival = New CheckBox()
        chkSalary = New CheckBox()
        GroupBox2 = New GroupBox()
        rdoAdmin = New RadioButton()
        rdoAccount = New RadioButton()
        rdoHR = New RadioButton()
        rdoIT = New RadioButton()
        GroupBox3 = New GroupBox()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txtNetSalary = New TextBox()
        txtDeduction = New TextBox()
        txtAllowance = New TextBox()
        txtEPF = New TextBox()
        txtBasicSalary = New TextBox()
        Label1 = New Label()
        txtBasicSalaryInput = New TextBox()
        btnCalculate = New Button()
        btnClear = New Button()
        btnExit = New Button()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(chkFestival)
        GroupBox1.Controls.Add(chkSalary)
        GroupBox1.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        GroupBox1.Location = New Point(295, 59)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(259, 149)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Deduction"
        ' 
        ' chkFestival
        ' 
        chkFestival.AutoSize = True
        chkFestival.Location = New Point(25, 41)
        chkFestival.Name = "chkFestival"
        chkFestival.Size = New Size(98, 27)
        chkFestival.TabIndex = 2
        chkFestival.Text = "Festival"
        chkFestival.UseVisualStyleBackColor = True
        ' 
        ' chkSalary
        ' 
        chkSalary.AutoSize = True
        chkSalary.Location = New Point(25, 90)
        chkSalary.Name = "chkSalary"
        chkSalary.Size = New Size(86, 27)
        chkSalary.TabIndex = 3
        chkSalary.Text = "Salary"
        chkSalary.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(rdoAdmin)
        GroupBox2.Controls.Add(rdoAccount)
        GroupBox2.Controls.Add(rdoHR)
        GroupBox2.Controls.Add(rdoIT)
        GroupBox2.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        GroupBox2.Location = New Point(12, 59)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(250, 149)
        GroupBox2.TabIndex = 0
        GroupBox2.TabStop = False
        GroupBox2.Text = "Department"
        ' 
        ' rdoAdmin
        ' 
        rdoAdmin.AutoSize = True
        rdoAdmin.Location = New Point(26, 119)
        rdoAdmin.Name = "rdoAdmin"
        rdoAdmin.Size = New Size(85, 27)
        rdoAdmin.TabIndex = 3
        rdoAdmin.TabStop = True
        rdoAdmin.Text = "Admin"
        rdoAdmin.UseVisualStyleBackColor = True
        ' 
        ' rdoAccount
        ' 
        rdoAccount.AutoSize = True
        rdoAccount.Location = New Point(26, 89)
        rdoAccount.Name = "rdoAccount"
        rdoAccount.Size = New Size(100, 27)
        rdoAccount.TabIndex = 2
        rdoAccount.TabStop = True
        rdoAccount.Text = "Account"
        rdoAccount.UseVisualStyleBackColor = True
        ' 
        ' rdoHR
        ' 
        rdoHR.AutoSize = True
        rdoHR.Location = New Point(26, 59)
        rdoHR.Name = "rdoHR"
        rdoHR.Size = New Size(60, 27)
        rdoHR.TabIndex = 1
        rdoHR.TabStop = True
        rdoHR.Text = "HR"
        rdoHR.UseVisualStyleBackColor = True
        ' 
        ' rdoIT
        ' 
        rdoIT.AutoSize = True
        rdoIT.Location = New Point(26, 26)
        rdoIT.Name = "rdoIT"
        rdoIT.Size = New Size(51, 27)
        rdoIT.TabIndex = 0
        rdoIT.TabStop = True
        rdoIT.Text = "IT"
        rdoIT.UseVisualStyleBackColor = True
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(Label5)
        GroupBox3.Controls.Add(Label4)
        GroupBox3.Controls.Add(Label3)
        GroupBox3.Controls.Add(Label2)
        GroupBox3.Controls.Add(txtNetSalary)
        GroupBox3.Controls.Add(txtDeduction)
        GroupBox3.Controls.Add(txtAllowance)
        GroupBox3.Controls.Add(txtEPF)
        GroupBox3.Controls.Add(txtBasicSalary)
        GroupBox3.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        GroupBox3.Location = New Point(12, 227)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(407, 200)
        GroupBox3.TabIndex = 0
        GroupBox3.TabStop = False
        GroupBox3.Text = "Summery"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(19, 157)
        Label6.Name = "Label6"
        Label6.Size = New Size(100, 23)
        Label6.TabIndex = 15
        Label6.Text = "Net Salary"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(19, 124)
        Label5.Name = "Label5"
        Label5.Size = New Size(95, 23)
        Label5.TabIndex = 14
        Label5.Text = "Deduction"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(19, 91)
        Label4.Name = "Label4"
        Label4.Size = New Size(97, 23)
        Label4.TabIndex = 13
        Label4.Text = "Allowance"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(19, 58)
        Label3.Name = "Label3"
        Label3.Size = New Size(46, 23)
        Label3.TabIndex = 12
        Label3.Text = "EPF"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(19, 25)
        Label2.Name = "Label2"
        Label2.Size = New Size(114, 23)
        Label2.TabIndex = 11
        Label2.Text = "Basic Salary"
        ' 
        ' txtNetSalary
        ' 
        txtNetSalary.Location = New Point(137, 157)
        txtNetSalary.Name = "txtNetSalary"
        txtNetSalary.Size = New Size(255, 30)
        txtNetSalary.TabIndex = 6
        ' 
        ' txtDeduction
        ' 
        txtDeduction.Location = New Point(137, 124)
        txtDeduction.Name = "txtDeduction"
        txtDeduction.Size = New Size(255, 30)
        txtDeduction.TabIndex = 7
        ' 
        ' txtAllowance
        ' 
        txtAllowance.Location = New Point(137, 91)
        txtAllowance.Name = "txtAllowance"
        txtAllowance.Size = New Size(255, 30)
        txtAllowance.TabIndex = 8
        ' 
        ' txtEPF
        ' 
        txtEPF.Location = New Point(137, 58)
        txtEPF.Name = "txtEPF"
        txtEPF.Size = New Size(255, 30)
        txtEPF.TabIndex = 9
        ' 
        ' txtBasicSalary
        ' 
        txtBasicSalary.Location = New Point(137, 25)
        txtBasicSalary.Name = "txtBasicSalary"
        txtBasicSalary.Size = New Size(255, 30)
        txtBasicSalary.TabIndex = 10
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        Label1.Location = New Point(18, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(114, 23)
        Label1.TabIndex = 0
        Label1.Text = "Basic Salary"
        ' 
        ' txtBasicSalaryInput
        ' 
        txtBasicSalaryInput.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtBasicSalaryInput.Location = New Point(149, 9)
        txtBasicSalaryInput.Name = "txtBasicSalaryInput"
        txtBasicSalaryInput.Size = New Size(396, 30)
        txtBasicSalaryInput.TabIndex = 1
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnCalculate.Location = New Point(440, 238)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(114, 48)
        btnCalculate.TabIndex = 2
        btnCalculate.Text = "calculation"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnClear.Location = New Point(440, 313)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(114, 45)
        btnClear.TabIndex = 3
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnExit.Location = New Point(440, 384)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(114, 41)
        btnExit.TabIndex = 4
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Teal
        ClientSize = New Size(582, 445)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnCalculate)
        Controls.Add(txtBasicSalaryInput)
        Controls.Add(Label1)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents chkFestival As CheckBox
    Friend WithEvents chkSalary As CheckBox
    Friend WithEvents rdoAdmin As RadioButton
    Friend WithEvents rdoAccount As RadioButton
    Friend WithEvents rdoHR As RadioButton
    Friend WithEvents rdoIT As RadioButton
    Friend WithEvents txtBasicSalaryInput As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNetSalary As TextBox
    Friend WithEvents txtDeduction As TextBox
    Friend WithEvents txtAllowance As TextBox
    Friend WithEvents txtEPF As TextBox
    Friend WithEvents txtBasicSalary As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

End Class
