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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        txtTotalBillInput = New TextBox()
        txtTax = New TextBox()
        txtGrandTotal = New TextBox()
        btnOK = New Button()
        btnClear = New Button()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        Label1.Location = New Point(27, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(256, 35)
        Label1.TabIndex = 0
        Label1.Text = "Enter the Total Bill"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        Label2.Location = New Point(27, 55)
        Label2.Name = "Label2"
        Label2.Size = New Size(60, 35)
        Label2.TabIndex = 1
        Label2.Text = "Tax"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        Label3.Location = New Point(27, 99)
        Label3.Name = "Label3"
        Label3.Size = New Size(168, 35)
        Label3.TabIndex = 2
        Label3.Text = "Grand Total"
        ' 
        ' txtTotalBillInput
        ' 
        txtTotalBillInput.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        txtTotalBillInput.Location = New Point(289, 9)
        txtTotalBillInput.Name = "txtTotalBillInput"
        txtTotalBillInput.Size = New Size(343, 42)
        txtTotalBillInput.TabIndex = 3
        ' 
        ' txtTax
        ' 
        txtTax.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        txtTax.Location = New Point(289, 57)
        txtTax.Name = "txtTax"
        txtTax.Size = New Size(343, 42)
        txtTax.TabIndex = 4
        ' 
        ' txtGrandTotal
        ' 
        txtGrandTotal.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        txtGrandTotal.Location = New Point(289, 113)
        txtGrandTotal.Name = "txtGrandTotal"
        txtGrandTotal.Size = New Size(343, 42)
        txtGrandTotal.TabIndex = 5
        ' 
        ' btnOK
        ' 
        btnOK.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        btnOK.Location = New Point(25, 173)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(254, 47)
        btnOK.TabIndex = 6
        btnOK.Text = "Ok"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 18F, FontStyle.Bold)
        btnClear.Location = New Point(378, 173)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(254, 47)
        btnClear.TabIndex = 7
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Teal
        ClientSize = New Size(661, 262)
        Controls.Add(btnClear)
        Controls.Add(btnOK)
        Controls.Add(txtGrandTotal)
        Controls.Add(txtTax)
        Controls.Add(txtTotalBillInput)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtTotalBillInput As TextBox
    Friend WithEvents txtTax As TextBox
    Friend WithEvents txtGrandTotal As TextBox
    Friend WithEvents btnOK As Button
    Friend WithEvents btnClear As Button

End Class
