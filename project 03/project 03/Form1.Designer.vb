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
        lblSubject1 = New Label()
        lblsubject2 = New Label()
        btnTotal = New Button()
        btnAverage = New Button()
        btnGrade = New Button()
        btnClear = New Button()
        btnExit = New Button()
        txtSubject1 = New TextBox()
        txtSubject2 = New TextBox()
        txtTotal = New TextBox()
        txtAverage = New TextBox()
        txtGrade = New TextBox()
        SuspendLayout()
        ' 
        ' lblSubject1
        ' 
        lblSubject1.AutoSize = True
        lblSubject1.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblSubject1.Location = New Point(18, 25)
        lblSubject1.Name = "lblSubject1"
        lblSubject1.Size = New Size(111, 23)
        lblSubject1.TabIndex = 0
        lblSubject1.Text = "Subject 01: "
        ' 
        ' lblsubject2
        ' 
        lblsubject2.AutoSize = True
        lblsubject2.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        lblsubject2.Location = New Point(18, 70)
        lblsubject2.Name = "lblsubject2"
        lblsubject2.Size = New Size(111, 23)
        lblsubject2.TabIndex = 1
        lblsubject2.Text = "Subject 02: "
        ' 
        ' btnTotal
        ' 
        btnTotal.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnTotal.Location = New Point(65, 115)
        btnTotal.Name = "btnTotal"
        btnTotal.Size = New Size(94, 43)
        btnTotal.TabIndex = 2
        btnTotal.Text = "total"
        btnTotal.UseVisualStyleBackColor = True
        ' 
        ' btnAverage
        ' 
        btnAverage.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnAverage.Location = New Point(65, 164)
        btnAverage.Name = "btnAverage"
        btnAverage.Size = New Size(94, 44)
        btnAverage.TabIndex = 3
        btnAverage.Text = "average"
        btnAverage.UseVisualStyleBackColor = True
        ' 
        ' btnGrade
        ' 
        btnGrade.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnGrade.Location = New Point(65, 214)
        btnGrade.Name = "btnGrade"
        btnGrade.Size = New Size(94, 44)
        btnGrade.TabIndex = 4
        btnGrade.Text = "grade"
        btnGrade.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnClear.Location = New Point(65, 286)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(130, 46)
        btnClear.TabIndex = 5
        btnClear.Text = "clean"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        btnExit.Location = New Point(269, 286)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(130, 46)
        btnExit.TabIndex = 6
        btnExit.Text = "exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' txtSubject1
        ' 
        txtSubject1.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtSubject1.Location = New Point(133, 22)
        txtSubject1.Name = "txtSubject1"
        txtSubject1.Size = New Size(266, 30)
        txtSubject1.TabIndex = 7
        txtSubject1.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtSubject2
        ' 
        txtSubject2.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtSubject2.Location = New Point(133, 58)
        txtSubject2.Name = "txtSubject2"
        txtSubject2.Size = New Size(266, 30)
        txtSubject2.TabIndex = 8
        txtSubject2.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtTotal
        ' 
        txtTotal.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtTotal.Location = New Point(190, 128)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(209, 30)
        txtTotal.TabIndex = 9
        txtTotal.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtAverage
        ' 
        txtAverage.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtAverage.Location = New Point(190, 178)
        txtAverage.Name = "txtAverage"
        txtAverage.Size = New Size(209, 30)
        txtAverage.TabIndex = 10
        txtAverage.TextAlign = HorizontalAlignment.Center
        ' 
        ' txtGrade
        ' 
        txtGrade.Font = New Font("Times New Roman", 12F, FontStyle.Bold)
        txtGrade.Location = New Point(190, 228)
        txtGrade.Name = "txtGrade"
        txtGrade.Size = New Size(209, 30)
        txtGrade.TabIndex = 11
        txtGrade.TextAlign = HorizontalAlignment.Center
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlDarkDark
        ClientSize = New Size(442, 380)
        Controls.Add(txtGrade)
        Controls.Add(txtAverage)
        Controls.Add(txtTotal)
        Controls.Add(txtSubject2)
        Controls.Add(txtSubject1)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnGrade)
        Controls.Add(btnAverage)
        Controls.Add(btnTotal)
        Controls.Add(lblsubject2)
        Controls.Add(lblSubject1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblSubject1 As Label
    Friend WithEvents lblsubject2 As Label
    Friend WithEvents btnTotal As Button
    Friend WithEvents btnAverage As Button
    Friend WithEvents btnGrade As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtSubject1 As TextBox
    Friend WithEvents txtSubject2 As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtAverage As TextBox
    Friend WithEvents txtGrade As TextBox

End Class
