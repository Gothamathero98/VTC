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
        lblName = New Label()
        lblItem = New Label()
        lblAmount = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        GroupBox1 = New GroupBox()
        btnOK = New Button()
        btnClear = New Button()
        btnExit = New Button()
        cboItem = New ComboBox()
        cboAmount = New ComboBox()
        txtSelectedItem = New TextBox()
        txtCost = New TextBox()
        txtSelectedAmount = New TextBox()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Font = New Font("Showcard Gothic", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblName.ForeColor = Color.Yellow
        lblName.Location = New Point(153, 18)
        lblName.Name = "lblName"
        lblName.Size = New Size(472, 43)
        lblName.TabIndex = 0
        lblName.Text = "Welcome Melan Juice Bar"
        ' 
        ' lblItem
        ' 
        lblItem.AutoSize = True
        lblItem.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblItem.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        lblItem.Location = New Point(88, 95)
        lblItem.Name = "lblItem"
        lblItem.Size = New Size(49, 23)
        lblItem.TabIndex = 1
        lblItem.Text = "Item"
        ' 
        ' lblAmount
        ' 
        lblAmount.AutoSize = True
        lblAmount.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblAmount.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        lblAmount.Location = New Point(88, 163)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(76, 23)
        lblAmount.TabIndex = 2
        lblAmount.Text = "Amount"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        Label3.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label3.Location = New Point(54, 87)
        Label3.Name = "Label3"
        Label3.Size = New Size(202, 23)
        Label3.TabIndex = 3
        Label3.Text = "You select amount is :  "
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        Label4.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label4.Location = New Point(54, 45)
        Label4.Name = "Label4"
        Label4.Size = New Size(172, 23)
        Label4.TabIndex = 4
        Label4.Text = "You select item is : "
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        Label5.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        Label5.Location = New Point(54, 133)
        Label5.Name = "Label5"
        Label5.Size = New Size(118, 23)
        Label5.TabIndex = 5
        Label5.Text = "Your cost is :"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtSelectedAmount)
        GroupBox1.Controls.Add(txtCost)
        GroupBox1.Controls.Add(txtSelectedItem)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(192))
        GroupBox1.Location = New Point(34, 206)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(639, 181)
        GroupBox1.TabIndex = 6
        GroupBox1.TabStop = False
        GroupBox1.Text = "Summery"
        ' 
        ' btnOK
        ' 
        btnOK.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnOK.Location = New Point(579, 86)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(94, 32)
        btnOK.TabIndex = 7
        btnOK.Text = "ok"
        btnOK.UseMnemonic = False
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnClear.Location = New Point(579, 124)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 34)
        btnClear.TabIndex = 8
        btnClear.Text = "clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnExit.Location = New Point(579, 164)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 36)
        btnExit.TabIndex = 9
        btnExit.Text = "exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' cboItem
        ' 
        cboItem.FormattingEnabled = True
        cboItem.Location = New Point(250, 87)
        cboItem.Name = "cboItem"
        cboItem.Size = New Size(278, 28)
        cboItem.TabIndex = 10
        ' 
        ' cboAmount
        ' 
        cboAmount.FormattingEnabled = True
        cboAmount.Location = New Point(250, 158)
        cboAmount.Name = "cboAmount"
        cboAmount.Size = New Size(278, 28)
        cboAmount.TabIndex = 11
        ' 
        ' txtSelectedItem
        ' 
        txtSelectedItem.Location = New Point(262, 41)
        txtSelectedItem.Name = "txtSelectedItem"
        txtSelectedItem.Size = New Size(284, 27)
        txtSelectedItem.TabIndex = 6
        ' 
        ' txtCost
        ' 
        txtCost.Location = New Point(262, 133)
        txtCost.Name = "txtCost"
        txtCost.Size = New Size(284, 27)
        txtCost.TabIndex = 7
        ' 
        ' txtSelectedAmount
        ' 
        txtSelectedAmount.Location = New Point(262, 87)
        txtSelectedAmount.Name = "txtSelectedAmount"
        txtSelectedAmount.Size = New Size(284, 27)
        txtSelectedAmount.TabIndex = 8
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GrayText
        ClientSize = New Size(703, 408)
        Controls.Add(cboAmount)
        Controls.Add(cboItem)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnOK)
        Controls.Add(GroupBox1)
        Controls.Add(lblAmount)
        Controls.Add(lblItem)
        Controls.Add(lblName)
        Name = "Form1"
        Text = "Form1"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As Label
    Friend WithEvents lblItem As Label
    Friend WithEvents lblAmount As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents cboItem As ComboBox
    Friend WithEvents cboAmount As ComboBox
    Friend WithEvents txtSelectedAmount As TextBox
    Friend WithEvents txtCost As TextBox
    Friend WithEvents txtSelectedItem As TextBox

End Class
