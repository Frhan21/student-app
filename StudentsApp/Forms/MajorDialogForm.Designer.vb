<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MajorDialogForm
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
        Me.lblMajorName = New System.Windows.Forms.Label()
        Me.txtMajorName = New System.Windows.Forms.TextBox()
        Me.lblFaculty = New System.Windows.Forms.Label()
        Me.txtFaculty = New System.Windows.Forms.TextBox()
        Me.lblLevel = New System.Windows.Forms.Label()
        Me.txtLevel = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblMajorName
        '
        Me.lblMajorName.AutoSize = True
        Me.lblMajorName.Location = New System.Drawing.Point(25, 25)
        Me.lblMajorName.Name = "lblMajorName"
        Me.lblMajorName.Size = New System.Drawing.Size(92, 20)
        Me.lblMajorName.TabIndex = 0
        Me.lblMajorName.Text = "Nama Jurusan:"
        '
        'txtMajorName
        '
        Me.txtMajorName.Location = New System.Drawing.Point(130, 22)
        Me.txtMajorName.Name = "txtMajorName"
        Me.txtMajorName.Size = New System.Drawing.Size(225, 27)
        Me.txtMajorName.TabIndex = 1
        '
        'lblFaculty
        '
        Me.lblFaculty.AutoSize = True
        Me.lblFaculty.Location = New System.Drawing.Point(25, 65)
        Me.lblFaculty.Name = "lblFaculty"
        Me.lblFaculty.Size = New System.Drawing.Size(64, 20)
        Me.lblFaculty.TabIndex = 2
        Me.lblFaculty.Text = "Fakultas:"
        '
        'txtFaculty
        '
        Me.txtFaculty.Location = New System.Drawing.Point(130, 62)
        Me.txtFaculty.Name = "txtFaculty"
        Me.txtFaculty.Size = New System.Drawing.Size(225, 27)
        Me.txtFaculty.TabIndex = 3
        '
        'lblLevel
        '
        Me.lblLevel.AutoSize = True
        Me.lblLevel.Location = New System.Drawing.Point(25, 105)
        Me.lblLevel.Name = "lblLevel"
        Me.lblLevel.Size = New System.Drawing.Size(61, 20)
        Me.lblLevel.TabIndex = 4
        Me.lblLevel.Text = "Jenjang:"
        '
        'txtLevel
        '
        Me.txtLevel.Location = New System.Drawing.Point(130, 102)
        Me.txtLevel.Name = "txtLevel"
        Me.txtLevel.Size = New System.Drawing.Size(225, 27)
        Me.txtLevel.TabIndex = 5
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(180, 150)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(85, 30)
        Me.btnSave.TabIndex = 6
        Me.btnSave.Text = "Simpan"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(270, 150)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(85, 30)
        Me.btnCancel.TabIndex = 7
        Me.btnCancel.Text = "Batal"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'MajorDialogForm
        '
        Me.AcceptButton = Me.btnSave
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(384, 200)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtLevel)
        Me.Controls.Add(Me.lblLevel)
        Me.Controls.Add(Me.txtFaculty)
        Me.Controls.Add(Me.lblFaculty)
        Me.Controls.Add(Me.txtMajorName)
        Me.Controls.Add(Me.lblMajorName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "MajorDialogForm"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Data Jurusan"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblMajorName As Label
    Friend WithEvents txtMajorName As TextBox
    Friend WithEvents lblFaculty As Label
    Friend WithEvents txtFaculty As TextBox
    Friend WithEvents lblLevel As Label
    Friend WithEvents txtLevel As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button

End Class
