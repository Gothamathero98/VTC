<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPizzaBase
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
        grpPizzaBase = New GroupBox()
        btnBaseSelect = New Button()
        rdoStuffed = New RadioButton()
        rdoThin = New RadioButton()
        rdoStandard = New RadioButton()
        grpsauce = New GroupBox()
        btnSauceSelect = New Button()
        rdoBarbeque = New RadioButton()
        rdoTomato = New RadioButton()
        GroupBox3 = New GroupBox()
        btnToppingSelect = New Button()
        chkBeef = New CheckBox()
        chkMushrooms = New CheckBox()
        chkChicken = New CheckBox()
        chkGarlic = New CheckBox()
        chkTree = New CheckBox()
        chkCapsicum = New CheckBox()
        chkBacon = New CheckBox()
        chkCheese = New CheckBox()
        chkHam = New CheckBox()
        grpCost = New GroupBox()
        lblNatValue = New Label()
        lblTax = New Label()
        lblTotal = New Label()
        lblTipping = New Label()
        lblSauce = New Label()
        lblBase = New Label()
        txtNetValue = New TextBox()
        txtTax = New TextBox()
        txtTotal = New TextBox()
        txtToppingCost = New TextBox()
        txtSauceCost = New TextBox()
        txtBaseCost = New TextBox()
        btnOK = New Button()
        grpPizzaBase.SuspendLayout()
        grpsauce.SuspendLayout()
        GroupBox3.SuspendLayout()
        grpCost.SuspendLayout()
        SuspendLayout()
        ' 
        ' grpPizzaBase
        ' 
        grpPizzaBase.Controls.Add(btnBaseSelect)
        grpPizzaBase.Controls.Add(rdoStuffed)
        grpPizzaBase.Controls.Add(rdoThin)
        grpPizzaBase.Controls.Add(rdoStandard)
        grpPizzaBase.Location = New Point(12, 12)
        grpPizzaBase.Name = "grpPizzaBase"
        grpPizzaBase.Size = New Size(162, 184)
        grpPizzaBase.TabIndex = 0
        grpPizzaBase.TabStop = False
        grpPizzaBase.Text = "Pizza Base"
        ' 
        ' btnBaseSelect
        ' 
        btnBaseSelect.Location = New Point(32, 142)
        btnBaseSelect.Name = "btnBaseSelect"
        btnBaseSelect.Size = New Size(94, 29)
        btnBaseSelect.TabIndex = 3
        btnBaseSelect.Text = "Select"
        btnBaseSelect.UseVisualStyleBackColor = True
        ' 
        ' rdoStuffed
        ' 
        rdoStuffed.AutoSize = True
        rdoStuffed.Location = New Point(32, 109)
        rdoStuffed.Name = "rdoStuffed"
        rdoStuffed.Size = New Size(105, 24)
        rdoStuffed.TabIndex = 2
        rdoStuffed.TabStop = True
        rdoStuffed.Text = "Suffed Cust"
        rdoStuffed.UseVisualStyleBackColor = True
        ' 
        ' rdoThin
        ' 
        rdoThin.AutoSize = True
        rdoThin.Location = New Point(32, 76)
        rdoThin.Name = "rdoThin"
        rdoThin.Size = New Size(58, 24)
        rdoThin.TabIndex = 1
        rdoThin.TabStop = True
        rdoThin.Text = "Thin"
        rdoThin.UseVisualStyleBackColor = True
        ' 
        ' rdoStandard
        ' 
        rdoStandard.AutoSize = True
        rdoStandard.Location = New Point(32, 42)
        rdoStandard.Name = "rdoStandard"
        rdoStandard.Size = New Size(90, 24)
        rdoStandard.TabIndex = 0
        rdoStandard.TabStop = True
        rdoStandard.Text = "Standard"
        rdoStandard.UseVisualStyleBackColor = True
        ' 
        ' grpsauce
        ' 
        grpsauce.Controls.Add(btnSauceSelect)
        grpsauce.Controls.Add(rdoBarbeque)
        grpsauce.Controls.Add(rdoTomato)
        grpsauce.Location = New Point(191, 12)
        grpsauce.Name = "grpsauce"
        grpsauce.Size = New Size(162, 184)
        grpsauce.TabIndex = 0
        grpsauce.TabStop = False
        grpsauce.Text = "Sauce"
        ' 
        ' btnSauceSelect
        ' 
        btnSauceSelect.Location = New Point(34, 146)
        btnSauceSelect.Name = "btnSauceSelect"
        btnSauceSelect.Size = New Size(94, 29)
        btnSauceSelect.TabIndex = 4
        btnSauceSelect.Text = "Select"
        btnSauceSelect.UseVisualStyleBackColor = True
        ' 
        ' rdoBarbeque
        ' 
        rdoBarbeque.AutoSize = True
        rdoBarbeque.Location = New Point(17, 104)
        rdoBarbeque.Name = "rdoBarbeque"
        rdoBarbeque.Size = New Size(94, 24)
        rdoBarbeque.TabIndex = 1
        rdoBarbeque.TabStop = True
        rdoBarbeque.Text = "Barbeque"
        rdoBarbeque.UseVisualStyleBackColor = True
        ' 
        ' rdoTomato
        ' 
        rdoTomato.AutoSize = True
        rdoTomato.Location = New Point(17, 60)
        rdoTomato.Name = "rdoTomato"
        rdoTomato.Size = New Size(81, 24)
        rdoTomato.TabIndex = 0
        rdoTomato.TabStop = True
        rdoTomato.Text = "Tomato"
        rdoTomato.UseVisualStyleBackColor = True
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(btnToppingSelect)
        GroupBox3.Controls.Add(chkBeef)
        GroupBox3.Controls.Add(chkMushrooms)
        GroupBox3.Controls.Add(chkChicken)
        GroupBox3.Controls.Add(chkGarlic)
        GroupBox3.Controls.Add(chkTree)
        GroupBox3.Controls.Add(chkCapsicum)
        GroupBox3.Controls.Add(chkBacon)
        GroupBox3.Controls.Add(chkCheese)
        GroupBox3.Controls.Add(chkHam)
        GroupBox3.Location = New Point(12, 202)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(341, 222)
        GroupBox3.TabIndex = 0
        GroupBox3.TabStop = False
        GroupBox3.Text = "GroupBox3"
        ' 
        ' btnToppingSelect
        ' 
        btnToppingSelect.Location = New Point(94, 165)
        btnToppingSelect.Name = "btnToppingSelect"
        btnToppingSelect.Size = New Size(144, 38)
        btnToppingSelect.TabIndex = 9
        btnToppingSelect.Text = "Select"
        btnToppingSelect.UseVisualStyleBackColor = True
        ' 
        ' chkBeef
        ' 
        chkBeef.AutoSize = True
        chkBeef.Location = New Point(235, 118)
        chkBeef.Name = "chkBeef"
        chkBeef.Size = New Size(61, 24)
        chkBeef.TabIndex = 8
        chkBeef.Text = "Beef"
        chkBeef.UseVisualStyleBackColor = True
        ' 
        ' chkMushrooms
        ' 
        chkMushrooms.AutoSize = True
        chkMushrooms.Location = New Point(121, 118)
        chkMushrooms.Name = "chkMushrooms"
        chkMushrooms.Size = New Size(108, 24)
        chkMushrooms.TabIndex = 7
        chkMushrooms.Text = "Mushrooms"
        chkMushrooms.UseVisualStyleBackColor = True
        ' 
        ' chkChicken
        ' 
        chkChicken.AutoSize = True
        chkChicken.Location = New Point(18, 118)
        chkChicken.Name = "chkChicken"
        chkChicken.Size = New Size(82, 24)
        chkChicken.TabIndex = 6
        chkChicken.Text = "Chicken"
        chkChicken.UseVisualStyleBackColor = True
        ' 
        ' chkGarlic
        ' 
        chkGarlic.AutoSize = True
        chkGarlic.Location = New Point(235, 70)
        chkGarlic.Name = "chkGarlic"
        chkGarlic.Size = New Size(69, 24)
        chkGarlic.TabIndex = 5
        chkGarlic.Text = "Garlic"
        chkGarlic.UseVisualStyleBackColor = True
        ' 
        ' chkTree
        ' 
        chkTree.AutoSize = True
        chkTree.Location = New Point(121, 70)
        chkTree.Name = "chkTree"
        chkTree.Size = New Size(59, 24)
        chkTree.TabIndex = 4
        chkTree.Text = "Tree"
        chkTree.UseVisualStyleBackColor = True
        ' 
        ' chkCapsicum
        ' 
        chkCapsicum.AutoSize = True
        chkCapsicum.Location = New Point(18, 70)
        chkCapsicum.Name = "chkCapsicum"
        chkCapsicum.Size = New Size(95, 24)
        chkCapsicum.TabIndex = 3
        chkCapsicum.Text = "Capsicum"
        chkCapsicum.UseVisualStyleBackColor = True
        ' 
        ' chkBacon
        ' 
        chkBacon.AutoSize = True
        chkBacon.Location = New Point(235, 26)
        chkBacon.Name = "chkBacon"
        chkBacon.Size = New Size(72, 24)
        chkBacon.TabIndex = 2
        chkBacon.Text = "Bacon"
        chkBacon.UseVisualStyleBackColor = True
        ' 
        ' chkCheese
        ' 
        chkCheese.AutoSize = True
        chkCheese.Location = New Point(121, 26)
        chkCheese.Name = "chkCheese"
        chkCheese.Size = New Size(78, 24)
        chkCheese.TabIndex = 1
        chkCheese.Text = "Cheese"
        chkCheese.UseVisualStyleBackColor = True
        ' 
        ' chkHam
        ' 
        chkHam.AutoSize = True
        chkHam.Location = New Point(18, 26)
        chkHam.Name = "chkHam"
        chkHam.Size = New Size(63, 24)
        chkHam.TabIndex = 0
        chkHam.Text = "Ham"
        chkHam.UseVisualStyleBackColor = True
        ' 
        ' grpCost
        ' 
        grpCost.Controls.Add(lblNatValue)
        grpCost.Controls.Add(lblTax)
        grpCost.Controls.Add(lblTotal)
        grpCost.Controls.Add(lblTipping)
        grpCost.Controls.Add(lblSauce)
        grpCost.Controls.Add(lblBase)
        grpCost.Controls.Add(txtNetValue)
        grpCost.Controls.Add(txtTax)
        grpCost.Controls.Add(txtTotal)
        grpCost.Controls.Add(txtToppingCost)
        grpCost.Controls.Add(txtSauceCost)
        grpCost.Controls.Add(txtBaseCost)
        grpCost.Location = New Point(359, 12)
        grpCost.Name = "grpCost"
        grpCost.Size = New Size(350, 332)
        grpCost.TabIndex = 1
        grpCost.TabStop = False
        grpCost.Text = "Cost"
        ' 
        ' lblNatValue
        ' 
        lblNatValue.AutoSize = True
        lblNatValue.Location = New Point(19, 269)
        lblNatValue.Name = "lblNatValue"
        lblNatValue.Size = New Size(73, 20)
        lblNatValue.TabIndex = 11
        lblNatValue.Text = "Nat Value"
        ' 
        ' lblTax
        ' 
        lblTax.AutoSize = True
        lblTax.Location = New Point(19, 228)
        lblTax.Name = "lblTax"
        lblTax.Size = New Size(30, 20)
        lblTax.TabIndex = 10
        lblTax.Text = "Tax"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.Location = New Point(19, 187)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(42, 20)
        lblTotal.TabIndex = 9
        lblTotal.Text = "Total"
        ' 
        ' lblTipping
        ' 
        lblTipping.AutoSize = True
        lblTipping.Location = New Point(19, 146)
        lblTipping.Name = "lblTipping"
        lblTipping.Size = New Size(64, 20)
        lblTipping.TabIndex = 8
        lblTipping.Text = "Topping"
        ' 
        ' lblSauce
        ' 
        lblSauce.AutoSize = True
        lblSauce.Location = New Point(19, 105)
        lblSauce.Name = "lblSauce"
        lblSauce.Size = New Size(48, 20)
        lblSauce.TabIndex = 7
        lblSauce.Text = "Sauce"
        ' 
        ' lblBase
        ' 
        lblBase.AutoSize = True
        lblBase.Location = New Point(19, 64)
        lblBase.Name = "lblBase"
        lblBase.Size = New Size(40, 20)
        lblBase.TabIndex = 6
        lblBase.Text = "Base"
        ' 
        ' txtNetValue
        ' 
        txtNetValue.Location = New Point(150, 262)
        txtNetValue.Name = "txtNetValue"
        txtNetValue.Size = New Size(176, 27)
        txtNetValue.TabIndex = 5
        ' 
        ' txtTax
        ' 
        txtTax.Location = New Point(150, 221)
        txtTax.Name = "txtTax"
        txtTax.Size = New Size(176, 27)
        txtTax.TabIndex = 4
        ' 
        ' txtTotal
        ' 
        txtTotal.Location = New Point(150, 180)
        txtTotal.Name = "txtTotal"
        txtTotal.Size = New Size(176, 27)
        txtTotal.TabIndex = 3
        ' 
        ' txtToppingCost
        ' 
        txtToppingCost.Location = New Point(150, 139)
        txtToppingCost.Name = "txtToppingCost"
        txtToppingCost.Size = New Size(176, 27)
        txtToppingCost.TabIndex = 2
        ' 
        ' txtSauceCost
        ' 
        txtSauceCost.Location = New Point(150, 98)
        txtSauceCost.Name = "txtSauceCost"
        txtSauceCost.Size = New Size(176, 27)
        txtSauceCost.TabIndex = 1
        ' 
        ' txtBaseCost
        ' 
        txtBaseCost.Location = New Point(150, 57)
        txtBaseCost.Name = "txtBaseCost"
        txtBaseCost.Size = New Size(176, 27)
        txtBaseCost.TabIndex = 0
        ' 
        ' btnOK
        ' 
        btnOK.Location = New Point(459, 367)
        btnOK.Name = "btnOK"
        btnOK.Size = New Size(155, 46)
        btnOK.TabIndex = 2
        btnOK.Text = "Ok"
        btnOK.UseVisualStyleBackColor = True
        ' 
        ' frmPizzaBase
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(721, 434)
        Controls.Add(btnOK)
        Controls.Add(grpCost)
        Controls.Add(grpsauce)
        Controls.Add(GroupBox3)
        Controls.Add(grpPizzaBase)
        Name = "frmPizzaBase"
        Text = "Pizza Base"
        grpPizzaBase.ResumeLayout(False)
        grpPizzaBase.PerformLayout()
        grpsauce.ResumeLayout(False)
        grpsauce.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        grpCost.ResumeLayout(False)
        grpCost.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents grpPizzaBase As GroupBox
    Friend WithEvents rdoStuffed As RadioButton
    Friend WithEvents rdoThin As RadioButton
    Friend WithEvents rdoStandard As RadioButton
    Friend WithEvents grpsauce As GroupBox
    Friend WithEvents rdoBarbeque As RadioButton
    Friend WithEvents rdoTomato As RadioButton
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents chkBeef As CheckBox
    Friend WithEvents chkMushrooms As CheckBox
    Friend WithEvents chkChicken As CheckBox
    Friend WithEvents chkGarlic As CheckBox
    Friend WithEvents chkTree As CheckBox
    Friend WithEvents chkCapsicum As CheckBox
    Friend WithEvents chkBacon As CheckBox
    Friend WithEvents chkCheese As CheckBox
    Friend WithEvents chkHam As CheckBox
    Friend WithEvents btnToppingSelect As Button
    Friend WithEvents grpCost As GroupBox
    Friend WithEvents txtNetValue As TextBox
    Friend WithEvents txtTax As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents txtToppingCost As TextBox
    Friend WithEvents txtSauceCost As TextBox
    Friend WithEvents txtBaseCost As TextBox
    Friend WithEvents btnOK As Button
    Friend WithEvents lblNatValue As Label
    Friend WithEvents lblTax As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblTipping As Label
    Friend WithEvents lblSauce As Label
    Friend WithEvents lblBase As Label
    Friend WithEvents btnBaseSelect As Button
    Friend WithEvents btnSauceSelect As Button

End Class
