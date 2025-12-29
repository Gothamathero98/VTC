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
        lblNAme = New Label()
        Label2 = New Label()
        txtNameInput = New TextBox()
        txtCourseInput = New TextBox()
        btnOk = New Button()
        btnClear = New Button()
        btnExit = New Button()
        lblDisplayName = New Label()
        lblDisplayCourse = New Label()
        SuspendLayout()
        ' 
        ' lblNAme
        ' 
        lblNAme.AutoSize = True
        lblNAme.Font = New Font("Times New Roman", 12F)
        lblNAme.Location = New Point(12, 37)
        lblNAme.Name = "lblNAme"
        lblNAme.Size = New Size(98, 22)
        lblNAme.TabIndex = 0
        lblNAme.Text = "My Name: "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 12F)
        Label2.Location = New Point(12, 100)
        Label2.Name = "Label2"
        Label2.Size = New Size(128, 22)
        Label2.TabIndex = 1
        Label2.Text = "Course Name: "
        ' 
        ' txtNameInput
        ' 
        txtNameInput.Font = New Font("Times New Roman", 12F)
        txtNameInput.Location = New Point(146, 37)
        txtNameInput.Name = "txtNameInput"
        txtNameInput.Size = New Size(259, 30)
        txtNameInput.TabIndex = 2
        ' 
        ' txtCourseInput
        ' 
        txtCourseInput.Font = New Font("Times New Roman", 12F)
        txtCourseInput.Location = New Point(146, 100)
        txtCourseInput.Name = "txtCourseInput"
        txtCourseInput.Size = New Size(259, 30)
        txtCourseInput.TabIndex = 3
        ' 
        ' btnOk
        ' 
        btnOk.Font = New Font("Times New Roman", 12F)
        btnOk.Location = New Point(12, 272)
        btnOk.Name = "btnOk"
        btnOk.Size = New Size(115, 44)
        btnOk.TabIndex = 4
        btnOk.Text = "ok"
        btnOk.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Font = New Font("Times New Roman", 12F)
        btnClear.Location = New Point(149, 272)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(115, 44)
        btnClear.TabIndex = 5
        btnClear.Text = "clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Font = New Font("Times New Roman", 12F)
        btnExit.Location = New Point(290, 272)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(115, 44)
        btnExit.TabIndex = 6
        btnExit.Text = "exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblDisplayName
        ' 
        lblDisplayName.AutoSize = True
        lblDisplayName.Location = New Point(112, 181)
        lblDisplayName.Name = "lblDisplayName"
        lblDisplayName.Size = New Size(0, 20)
        lblDisplayName.TabIndex = 7
        ' 
        ' lblDisplayCourse
        ' 
        lblDisplayCourse.AutoSize = True
        lblDisplayCourse.Location = New Point(112, 222)
        lblDisplayCourse.Name = "lblDisplayCourse"
        lblDisplayCourse.Size = New Size(0, 20)
        lblDisplayCourse.TabIndex = 8
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(442, 369)
        Controls.Add(lblDisplayCourse)
        Controls.Add(lblDisplayName)
        Controls.Add(btnExit)
        Controls.Add(btnClear)
        Controls.Add(btnOk)
        Controls.Add(txtCourseInput)
        Controls.Add(txtNameInput)
        Controls.Add(Label2)
        Controls.Add(lblNAme)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblNAme As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtNameInput As TextBox
    Friend WithEvents txtCourseInput As TextBox
    Friend WithEvents btnOk As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblDisplayName As Label
    Friend WithEvents lblDisplayCourse As Label

End Class
