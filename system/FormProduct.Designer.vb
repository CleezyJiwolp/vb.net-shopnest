<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormProducts
    Inherits system.Windows.Forms.Form

    Private components As system.ComponentModel.IContainer

    <system.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtName = New system.Windows.Forms.TextBox()
        Me.txtDescription = New system.Windows.Forms.TextBox()
        Me.txtPrice = New system.Windows.Forms.TextBox()
        Me.txtQuantity = New system.Windows.Forms.TextBox()
        Me.txtImagePath = New system.Windows.Forms.TextBox()
        Me.btnAdd = New system.Windows.Forms.Button()
        Me.btnUpdate = New system.Windows.Forms.Button()
        Me.btnDelete = New system.Windows.Forms.Button()
        Me.btnClear = New system.Windows.Forms.Button()
        Me.btnBrowse = New system.Windows.Forms.Button()
        Me.dgvProducts = New system.Windows.Forms.DataGridView()
        Me.ofdImage = New system.Windows.Forms.OpenFileDialog()
        Me.lblName = New system.Windows.Forms.Label()
        Me.lblDescription = New system.Windows.Forms.Label()
        Me.lblPrice = New system.Windows.Forms.Label()
        Me.lblQuantity = New system.Windows.Forms.Label()
        Me.lblImage = New system.Windows.Forms.Label()
        CType(Me.dgvProducts, system.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtName
        '
        Me.txtName.Location = New system.Drawing.Point(20, 20)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New system.Drawing.Size(200, 22)
        Me.txtName.TabIndex = 5
        '
        'txtDescription
        '
        Me.txtDescription.Location = New system.Drawing.Point(20, 70)
        Me.txtDescription.Multiline = True
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New system.Drawing.Size(200, 60)
        Me.txtDescription.TabIndex = 6
        '
        'txtPrice
        '
        Me.txtPrice.Location = New system.Drawing.Point(20, 155)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New system.Drawing.Size(200, 22)
        Me.txtPrice.TabIndex = 7
        '
        'txtQuantity
        '
        Me.txtQuantity.Location = New system.Drawing.Point(20, 205)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New system.Drawing.Size(200, 22)
        Me.txtQuantity.TabIndex = 8
        '
        'txtImagePath
        '
        Me.txtImagePath.Location = New system.Drawing.Point(20, 255)
        Me.txtImagePath.Name = "txtImagePath"
        Me.txtImagePath.Size = New system.Drawing.Size(200, 22)
        Me.txtImagePath.TabIndex = 9
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = system.Drawing.Color.Cyan
        Me.btnAdd.Location = New system.Drawing.Point(20, 300)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New system.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 11
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = system.Drawing.Color.Cyan
        Me.btnUpdate.Location = New system.Drawing.Point(100, 300)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New system.Drawing.Size(75, 23)
        Me.btnUpdate.TabIndex = 12
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = system.Drawing.Color.Cyan
        Me.btnDelete.Location = New system.Drawing.Point(180, 300)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New system.Drawing.Size(75, 23)
        Me.btnDelete.TabIndex = 13
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = system.Drawing.Color.Cyan
        Me.btnClear.Location = New system.Drawing.Point(260, 300)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New system.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 14
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnBrowse
        '
        Me.btnBrowse.BackColor = system.Drawing.Color.Cyan
        Me.btnBrowse.Location = New system.Drawing.Point(230, 255)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New system.Drawing.Size(75, 23)
        Me.btnBrowse.TabIndex = 10
        Me.btnBrowse.Text = "Browse"
        Me.btnBrowse.UseVisualStyleBackColor = False
        '
        'dgvProducts
        '
        Me.dgvProducts.ColumnHeadersHeight = 29
        Me.dgvProducts.Location = New system.Drawing.Point(20, 340)
        Me.dgvProducts.Name = "dgvProducts"
        Me.dgvProducts.ReadOnly = True
        Me.dgvProducts.RowHeadersWidth = 51
        Me.dgvProducts.SelectionMode = system.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvProducts.Size = New system.Drawing.Size(550, 200)
        Me.dgvProducts.TabIndex = 15
        '
        'lblName
        '
        Me.lblName.BackColor = system.Drawing.Color.Transparent
        Me.lblName.Location = New system.Drawing.Point(20, 0)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New system.Drawing.Size(100, 20)
        Me.lblName.TabIndex = 0
        Me.lblName.Text = "Product Name:"
        '
        'lblDescription
        '
        Me.lblDescription.BackColor = system.Drawing.Color.Transparent
        Me.lblDescription.Location = New system.Drawing.Point(20, 50)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New system.Drawing.Size(100, 20)
        Me.lblDescription.TabIndex = 1
        Me.lblDescription.Text = "Description:"
        '
        'lblPrice
        '
        Me.lblPrice.BackColor = system.Drawing.Color.Transparent
        Me.lblPrice.Location = New system.Drawing.Point(20, 135)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New system.Drawing.Size(100, 20)
        Me.lblPrice.TabIndex = 2
        Me.lblPrice.Text = "Price:"
        '
        'lblQuantity
        '
        Me.lblQuantity.BackColor = system.Drawing.Color.Transparent
        Me.lblQuantity.Location = New system.Drawing.Point(20, 185)
        Me.lblQuantity.Name = "lblQuantity"
        Me.lblQuantity.Size = New system.Drawing.Size(100, 20)
        Me.lblQuantity.TabIndex = 3
        Me.lblQuantity.Text = "Quantity:"
        '
        'lblImage
        '
        Me.lblImage.BackColor = system.Drawing.Color.Transparent
        Me.lblImage.Location = New system.Drawing.Point(20, 235)
        Me.lblImage.Name = "lblImage"
        Me.lblImage.Size = New system.Drawing.Size(100, 20)
        Me.lblImage.TabIndex = 4
        Me.lblImage.Text = "Image Path:"
        '
        'FormProducts
        '
        Me.BackgroundImage = Global.system.My.Resources.Resources.back
        Me.ClientSize = New system.Drawing.Size(600, 570)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.lblDescription)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.lblQuantity)
        Me.Controls.Add(Me.lblImage)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.txtPrice)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.txtImagePath)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvProducts)
        Me.Name = "FormProducts"
        Me.Text = "Product Management"
        CType(Me.dgvProducts, system.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtName As TextBox
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents txtImagePath As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBrowse As Button
    Friend WithEvents dgvProducts As DataGridView
    Friend WithEvents ofdImage As OpenFileDialog
    Friend WithEvents lblName As Label
    Friend WithEvents lblDescription As Label
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblQuantity As Label
    Friend WithEvents lblImage As Label
End Class
