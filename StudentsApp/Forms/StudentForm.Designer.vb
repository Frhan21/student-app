<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class StudentForm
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
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblNim = New System.Windows.Forms.Label()
        Me.txtNim = New System.Windows.Forms.TextBox()
        Me.lblBornDate = New System.Windows.Forms.Label()
        Me.dtpBornDate = New System.Windows.Forms.DateTimePicker()
        Me.lblMajor = New System.Windows.Forms.Label()
        Me.cmbMajor = New System.Windows.Forms.ComboBox()
        Me.lblAddress = New System.Windows.Forms.Label()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Location = New System.Drawing.Point(25, 25)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(46, 20)
        Me.lblName.TabIndex = 0
        Me.lblName.Text = "Nama:"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(120, 22)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(270, 27)
        Me.txtName.TabIndex = 1
        '
        'lblNim
        '
        Me.lblNim.AutoSize = True
        Me.lblNim.Location = New System.Drawing.Point(25, 65)
        Me.lblNim.Name = "lblNim"
        Me.lblNim.Size = New System.Drawing.Size(35, 20)
        Me.lblNim.TabIndex = 2
        Me.lblNim.Text = "NIM:"
        '
        'txtNim
        '
        Me.txtNim.Location = New System.Drawing.Point(120, 62)
        Me.txtNim.Name = "txtNim"
        Me.txtNim.Size = New System.Drawing.Size(270, 27)
        Me.txtNim.TabIndex = 3
        '
        'lblBornDate
        '
        Me.lblBornDate.AutoSize = True
        Me.lblBornDate.Location = New System.Drawing.Point(25, 105)
        Me.lblBornDate.Name = "lblBornDate"
        Me.lblBornDate.Size = New System.Drawing.Size(90, 20)
        Me.lblBornDate.TabIndex = 4
        Me.lblBornDate.Text = "Tanggal Lahir:"
        '
        'dtpBornDate
        '
        Me.dtpBornDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpBornDate.Location = New System.Drawing.Point(120, 102)
        Me.dtpBornDate.Name = "dtpBornDate"
        Me.dtpBornDate.Size = New System.Drawing.Size(270, 27)
        Me.dtpBornDate.TabIndex = 5
        '
        'lblMajor
        '
        Me.lblMajor.AutoSize = True
        Me.lblMajor.Location = New System.Drawing.Point(25, 145)
        Me.lblMajor.Name = "lblMajor"
        Me.lblMajor.Size = New System.Drawing.Size(57, 20)
        Me.lblMajor.TabIndex = 6
        Me.lblMajor.Text = "Jurusan:"
        '
        'cmbMajor
        '
        Me.cmbMajor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMajor.Location = New System.Drawing.Point(120, 142)
        Me.cmbMajor.Name = "cmbMajor"
        Me.cmbMajor.Size = New System.Drawing.Size(270, 28)
        Me.cmbMajor.TabIndex = 7
        '
        'lblAddress
        '
        Me.lblAddress.AutoSize = True
        Me.lblAddress.Location = New System.Drawing.Point(25, 190)
        Me.lblAddress.Name = "lblAddress"
        Me.lblAddress.Size = New System.Drawing.Size(54, 20)
        Me.lblAddress.TabIndex = 8
        Me.lblAddress.Text = "Alamat:"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(120, 185)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(270, 80)
        Me.txtAddress.TabIndex = 9
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(210, 285)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(85, 30)
        Me.btnSave.TabIndex = 10
        Me.btnSave.Text = "Simpan"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(305, 285)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(85, 30)
        Me.btnCancel.TabIndex = 11
        Me.btnCancel.Text = "Batal"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'StudentForm
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(420, 330)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.lblAddress)
        Me.Controls.Add(Me.cmbMajor)
        Me.Controls.Add(Me.lblMajor)
        Me.Controls.Add(Me.dtpBornDate)
        Me.Controls.Add(Me.lblBornDate)
        Me.Controls.Add(Me.txtNim)
        Me.Controls.Add(Me.lblNim)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "StudentForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Data Mahasiswa"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblNim As Label
    Friend WithEvents txtNim As TextBox
    Friend WithEvents lblBornDate As Label
    Friend WithEvents dtpBornDate As DateTimePicker
    Friend WithEvents lblMajor As Label
    Friend WithEvents cmbMajor As ComboBox
    Friend WithEvents lblAddress As Label
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
