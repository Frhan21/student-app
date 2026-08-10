<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MajorForm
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
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.dgvMajors = New System.Windows.Forms.DataGridView()
        Me.colMajorName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFaculty = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colLevel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnPrev = New System.Windows.Forms.Button()
        Me.lblPage = New System.Windows.Forms.Label()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        CType(Me.dgvMajors, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtSearch
        '
        Me.txtSearch.Location = New System.Drawing.Point(20, 12)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(220, 27)
        Me.txtSearch.TabIndex = 0
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(246, 10)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 30)
        Me.btnSearch.TabIndex = 1
        Me.btnSearch.Text = "Cari"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'dgvMajors
        '
        Me.dgvMajors.AllowUserToAddRows = False
        Me.dgvMajors.AllowUserToDeleteRows = False
        Me.dgvMajors.AutoGenerateColumns = False
        Me.dgvMajors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMajors.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colMajorName, Me.colFaculty, Me.colLevel})
        Me.dgvMajors.Location = New System.Drawing.Point(20, 55)
        Me.dgvMajors.MultiSelect = False
        Me.dgvMajors.Name = "dgvMajors"
        Me.dgvMajors.ReadOnly = True
        Me.dgvMajors.RowHeadersVisible = False
        Me.dgvMajors.RowTemplate.Height = 28
        Me.dgvMajors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMajors.Size = New System.Drawing.Size(710, 380)
        Me.dgvMajors.TabIndex = 2
        '
        'colMajorName
        '
        Me.colMajorName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colMajorName.DataPropertyName = "MajorName"
        Me.colMajorName.FillWeight = 40.0!
        Me.colMajorName.HeaderText = "Nama Jurusan"
        Me.colMajorName.MinimumWidth = 140
        Me.colMajorName.Name = "colMajorName"
        Me.colMajorName.ReadOnly = True
        '
        'colFaculty
        '
        Me.colFaculty.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colFaculty.DataPropertyName = "Faculty"
        Me.colFaculty.FillWeight = 30.0!
        Me.colFaculty.HeaderText = "Fakultas"
        Me.colFaculty.MinimumWidth = 120
        Me.colFaculty.Name = "colFaculty"
        Me.colFaculty.ReadOnly = True
        '
        'colLevel
        '
        Me.colLevel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colLevel.DataPropertyName = "Level"
        Me.colLevel.FillWeight = 15.0!
        Me.colLevel.HeaderText = "Jenjang"
        Me.colLevel.MinimumWidth = 80
        Me.colLevel.Name = "colLevel"
        Me.colLevel.ReadOnly = True
        '
        'btnPrev
        '
        Me.btnPrev.Location = New System.Drawing.Point(20, 450)
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.Size = New System.Drawing.Size(100, 30)
        Me.btnPrev.TabIndex = 3
        Me.btnPrev.Text = "< Sebelumnya"
        Me.btnPrev.UseVisualStyleBackColor = True
        '
        'lblPage
        '
        Me.lblPage.AutoSize = True
        Me.lblPage.Location = New System.Drawing.Point(130, 455)
        Me.lblPage.Name = "lblPage"
        Me.lblPage.Size = New System.Drawing.Size(55, 20)
        Me.lblPage.TabIndex = 4
        Me.lblPage.Text = "Halaman 1"
        '
        'btnNext
        '
        Me.btnNext.Location = New System.Drawing.Point(200, 450)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(100, 30)
        Me.btnNext.TabIndex = 5
        Me.btnNext.Text = "Berikutnya >"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(480, 450)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(80, 30)
        Me.btnAdd.TabIndex = 6
        Me.btnAdd.Text = "Tambah"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(565, 450)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(80, 30)
        Me.btnEdit.TabIndex = 7
        Me.btnEdit.Text = "Ubah"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(650, 450)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(80, 30)
        Me.btnDelete.TabIndex = 8
        Me.btnDelete.Text = "Hapus"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'MajorForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(750, 495)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.lblPage)
        Me.Controls.Add(Me.btnPrev)
        Me.Controls.Add(Me.dgvMajors)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Name = "MajorForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Kelola Jurusan"
        CType(Me.dgvMajors, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents dgvMajors As DataGridView
    Friend WithEvents btnPrev As Button
    Friend WithEvents lblPage As Label
    Friend WithEvents btnNext As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents colMajorName As DataGridViewTextBoxColumn
    Friend WithEvents colFaculty As DataGridViewTextBoxColumn
    Friend WithEvents colLevel As DataGridViewTextBoxColumn

End Class
