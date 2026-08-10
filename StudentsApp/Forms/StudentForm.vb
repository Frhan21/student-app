' Form dialog untuk menambah / mengubah data mahasiswa.
Public Class StudentForm
    Private ReadOnly _studentController As New StudentController()
    Private ReadOnly _majorController As New MajorController()

    Private _editingId As Guid?
    Private _editingMajorId As Guid?

    Public Sub New()
        InitializeComponent()
    End Sub

    ' Overload khusus mode edit: isi form dengan data mahasiswa yang dipilih.
    Public Sub New(student As Student)
        Me.New()
        _editingId = student.Id
        txtName.Text = student.Name
        txtNim.Text = student.Nim.ToString()
        If student.BornDate <> DateOnly.MinValue Then
            dtpBornDate.Value = student.BornDate.ToDateTime(TimeOnly.MinValue)
        End If
        txtAddress.Text = student.Address
        _editingMajorId = student.MajorId
    End Sub

    Private Async Sub StudentForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim majors As List(Of Major) = Await _majorController.LoadAllAsync()

            cmbMajor.Items.Clear()
            For Each m As Major In majors
                cmbMajor.Items.Add(New ListItem(m.MajorName, m.Id))
            Next

            SelectCurrentMajor()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub SelectCurrentMajor()
        If cmbMajor.Items.Count = 0 Then
            Return
        End If

        For Each item As ListItem In cmbMajor.Items
            If item.Value = _editingMajorId Then
                cmbMajor.SelectedItem = item
                Return
            End If
        Next
        cmbMajor.SelectedIndex = 0
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim request As StudentRequest = BuildRequest()
        If request Is Nothing Then
            Return
        End If

        Try
            If _editingId.HasValue Then
                Await _studentController.UpdateAsync(_editingId.Value, request)
            Else
                Await _studentController.CreateAsync(request)
            End If

            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Baca isi form lalu ubah menjadi objek yang dikirim ke backend.
    Private Function BuildRequest() As StudentRequest
        Dim name As String = txtName.Text.Trim()
        Dim nim As Long
        Dim majorItem As ListItem = TryCast(cmbMajor.SelectedItem, ListItem)

        If name = "" Then
            MessageBox.Show("Nama tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        If Not Long.TryParse(txtNim.Text.Trim(), nim) Then
            MessageBox.Show("NIM harus berupa angka.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        If majorItem Is Nothing Then
            MessageBox.Show("Pilih jurusan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If

        Return New StudentRequest With {
            .Name = name,
            .Nim = nim,
            .BornDate = DateOnly.FromDateTime(dtpBornDate.Value),
            .Address = txtAddress.Text.Trim(),
            .MajorId = majorItem.Value
        }
    End Function
End Class
