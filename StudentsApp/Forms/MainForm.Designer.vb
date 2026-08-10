<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        Me.lblMajor = New System.Windows.Forms.Label()
        Me.cmbMajor = New System.Windows.Forms.ComboBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.btnMajors = New System.Windows.Forms.Button()
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        Me.colNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNim = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBornDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMajor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnPrev = New System.Windows.Forms.Button()
        Me.lblPage = New System.Windows.Forms.Label()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'lblMajor
        '
        Me.lblMajor.AutoSize = True
        Me.lblMajor.Location = New System.Drawing.Point(337, 16)
        Me.lblMajor.Name = "lblMajor"
        Me.lblMajor.Size = New System.Drawing.Size(57, 20)
        Me.lblMajor.TabIndex = 2
        Me.lblMajor.Text = "Jurusan:"
        '
        'cmbMajor
        '
        Me.cmbMajor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMajor.Location = New System.Drawing.Point(400, 12)
        Me.cmbMajor.Name = "cmbMajor"
        Me.cmbMajor.Size = New System.Drawing.Size(180, 28)
        Me.cmbMajor.TabIndex = 3
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(590, 10)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 30)
        Me.btnRefresh.TabIndex = 4
        Me.btnRefresh.Text = "Muat Ulang"
        Me.btnRefresh.UseVisualStyleBackColor = True
        '
        'btnMajors
        '
        Me.btnMajors.Location = New System.Drawing.Point(690, 10)
        Me.btnMajors.Name = "btnMajors"
        Me.btnMajors.Size = New System.Drawing.Size(130, 30)
        Me.btnMajors.TabIndex = 5
        Me.btnMajors.Text = "Kelola Jurusan"
        Me.btnMajors.UseVisualStyleBackColor = True
        '
        'dgvStudents
        '
        Me.dgvStudents.AllowUserToAddRows = False
        Me.dgvStudents.AllowUserToDeleteRows = False
        Me.dgvStudents.AutoGenerateColumns = False
        Me.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvStudents.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNama, Me.colNim, Me.colBornDate, Me.colAddress, Me.colMajor})
        Me.dgvStudents.Location = New System.Drawing.Point(20, 55)
        Me.dgvStudents.MultiSelect = False
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.ReadOnly = True
        Me.dgvStudents.RowHeadersVisible = False
        Me.dgvStudents.RowTemplate.Height = 28
        Me.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStudents.Size = New System.Drawing.Size(800, 440)
        Me.dgvStudents.TabIndex = 6
        '
        'colNama
        '
        Me.colNama.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colNama.DataPropertyName = "Name"
        Me.colNama.FillWeight = 30.0!
        Me.colNama.HeaderText = "Nama"
        Me.colNama.MinimumWidth = 120
        Me.colNama.Name = "colNama"
        Me.colNama.ReadOnly = True
        '
        'colNim
        '
        Me.colNim.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colNim.DataPropertyName = "Nim"
        Me.colNim.FillWeight = 15.0!
        Me.colNim.HeaderText = "NIM"
        Me.colNim.MinimumWidth = 80
        Me.colNim.Name = "colNim"
        Me.colNim.ReadOnly = True
        '
        'colBornDate
        '
        Me.colBornDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colBornDate.DataPropertyName = "BornDate"
        Me.colBornDate.FillWeight = 15.0!
        Me.colBornDate.HeaderText = "Tanggal Lahir"
        Me.colBornDate.MinimumWidth = 90
        Me.colBornDate.Name = "colBornDate"
        Me.colBornDate.ReadOnly = True
        '
        'colAddress
        '
        Me.colAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colAddress.DataPropertyName = "Address"
        Me.colAddress.FillWeight = 30.0!
        Me.colAddress.HeaderText = "Alamat"
        Me.colAddress.MinimumWidth = 120
        Me.colAddress.Name = "colAddress"
        Me.colAddress.ReadOnly = True
        '
        'colMajor
        '
        Me.colMajor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.colMajor.DataPropertyName = "Major.MajorName"
        Me.colMajor.FillWeight = 15.0!
        Me.colMajor.HeaderText = "Jurusan"
        Me.colMajor.MinimumWidth = 90
        Me.colMajor.Name = "colMajor"
        Me.colMajor.ReadOnly = True
        '
        'btnPrev
        '
        Me.btnPrev.Location = New System.Drawing.Point(20, 510)
        Me.btnPrev.Name = "btnPrev"
        Me.btnPrev.Size = New System.Drawing.Size(100, 30)
        Me.btnPrev.TabIndex = 7
        Me.btnPrev.Text = "< Sebelumnya"
        Me.btnPrev.UseVisualStyleBackColor = True
        '
        'lblPage
        '
        Me.lblPage.AutoSize = True
        Me.lblPage.Location = New System.Drawing.Point(130, 515)
        Me.lblPage.Name = "lblPage"
        Me.lblPage.Size = New System.Drawing.Size(55, 20)
        Me.lblPage.TabIndex = 8
        Me.lblPage.Text = "Halaman 1"
        '
        'btnNext
        '
        Me.btnNext.Location = New System.Drawing.Point(200, 510)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(100, 30)
        Me.btnNext.TabIndex = 9
        Me.btnNext.Text = "Berikutnya >"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(545, 510)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(85, 30)
        Me.btnAdd.TabIndex = 10
        Me.btnAdd.Text = "Tambah"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnEdit
        '
        Me.btnEdit.Location = New System.Drawing.Point(635, 510)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(85, 30)
        Me.btnEdit.TabIndex = 11
        Me.btnEdit.Text = "Ubah"
        Me.btnEdit.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(725, 510)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(95, 30)
        Me.btnDelete.TabIndex = 12
        Me.btnDelete.Text = "Hapus"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(840, 555)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.lblPage)
        Me.Controls.Add(Me.btnPrev)
        Me.Controls.Add(Me.dgvStudents)
        Me.Controls.Add(Me.btnMajors)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.cmbMajor)
        Me.Controls.Add(Me.lblMajor)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Name = "MainForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Data Mahasiswa"
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents lblMajor As Label
    Friend WithEvents cmbMajor As ComboBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnMajors As Button
    Friend WithEvents dgvStudents As DataGridView
    Friend WithEvents btnPrev As Button
    Friend WithEvents lblPage As Label
    Friend WithEvents btnNext As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colNim As DataGridViewTextBoxColumn
    Friend WithEvents colBornDate As DataGridViewTextBoxColumn
    Friend WithEvents colAddress As DataGridViewTextBoxColumn
    Friend WithEvents colMajor As DataGridViewTextBoxColumn

End Class
