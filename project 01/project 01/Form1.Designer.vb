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
        GroupBox1 = New GroupBox()
        lblDisplayBatch = New Label()
        lblDisplayCourse = New Label()
        Label3 = New Label()
        Label4 = New Label()
        btnOK = New Button()
        btnClear = New Button()
        btnexit = New Button()
        txtCourseName = New TextBox()
        txtCourseBatch = New TextBox()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ButtonFace
        Label1.Location = New Point(49, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(138, 28)
        Label1.TabIndex = 0
        Label1.Text = "Course Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.ButtonFace
        Label2.Location = New Point(49, 96)
        Label2.Name = "Label2"
        Label2.Size = New Size(66, 28)
        Label2.TabIndex = 1
        Label2.Text = "Batch"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lblDisplayBatch)
        GroupBox1.Controls.Add(lblDisplayCourse)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Location = New Point(49, 167)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(575, 194)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        GroupBox1.Text = "Course Date"
        ' 
        ' lblDisplayBatch
        ' 
        lblDisplayBatch.AccessibleName = ""
        lblDisplayBatch.AutoSize = True
        lblDisplayBatch.BackColor = SystemColors.ButtonFace
        lblDisplayBatch.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblDisplayBatch.Location = New Point(252, 136)
        lblDisplayBatch.Name = "lblDisplayBatch"
        lblDisplayBatch.Size = New Size(17, 28)
        lblDisplayBatch.TabIndex = 6
        lblDisplayBatch.Text = ":"
        ' 
        ' lblDisplayCourse
        ' 
        lblDisplayCourse.AccessibleName = ""
        lblDisplayCourse.AutoSize = True
        lblDisplayCourse.BackColor = SystemColors.ButtonFace
        lblDisplayCourse.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        lblDisplayCourse.Location = New Point(252, 69)
        lblDisplayCourse.Name = "lblDisplayCourse"
        lblDisplayCourse.Size = New Size(17, 28)
        lblDisplayCourse.TabIndex = 5
        lblDisplayCourse.Text = ":"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.ButtonFace
        Label3.Location = New Point(33, 62)
        Label3.Name = "Label3"
        Label3.Size = New Size(159, 28)
        Label3.TabIndex = 3
        Label3.Text = "Course Name is"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Label4.ForeColor = SystemColors.ButtonFace
        Label4.Location = New Point(33, 128)
        Label4.Name = "Label4"
        Label4.Size = New Size(157, 28)
        Label4.TabIndex = 4
        Label4.Text = "Course Batch is"
        ' 
        ' btnOK
        ' 
        btnOK.AccessibleName = ""
        btnOK.Location = New Point(49, 376)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(119, 41)
        btnOK.TabIndex = 5
        btnOK.Text = "ok"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.AccessibleName = ""
        btnClear.Location = New Point(279, 376)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(119, 41)
        btnClear.TabIndex = 6
        btnClear.Text = "clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' btnexit
        ' 
        btnexit.AccessibleName = ""
        btnexit.Location = New Point(505, 376)
        btnexit.Name = "btnexit"
        btnexit.Size = New Size(119, 41)
        btnexit.TabIndex = 7
        btnexit.Text = "exit"
        btnexit.UseVisualStyleBackColor = True
        ' 
        ' txtCourseName
        ' 
        txtCourseName.AccessibleName = ""
        txtCourseName.Location = New Point(212, 29)
        txtCourseName.Name = "txtCourseName"
        txtCourseName.Size = New Size(372, 27)
        txtCourseName.TabIndex = 5
        ' 
        ' txtCourseBatch
        ' 
        txtCourseBatch.AccessibleName = ""
        txtCourseBatch.Location = New Point(212, 96)
        txtCourseBatch.Name = "txtCourseBatch"
        txtCourseBatch.Size = New Size(372, 27)
        txtCourseBatch.TabIndex = 6
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.GrayText
        ClientSize = New Size(677, 450)
        Controls.Add(btnOK)
        Controls.Add(btnClear)
        Controls.Add(txtCourseName)
        Controls.Add(txtCourseBatch)
        Controls.Add(btnexit)
        Controls.Add(GroupBox1)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "My Course Name"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnOK As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnexit As Button
    Friend WithEvents txtCourseName As TextBox
    Friend WithEvents txtCourseBatch As TextBox
    Friend WithEvents lblDisplayBatch As Label
    Friend WithEvents lblDisplayCourse As Label

End Class
