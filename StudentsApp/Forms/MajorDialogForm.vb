' Form dialog untuk menambah / mengubah data jurusan.
Public Class MajorDialogForm
    Private ReadOnly _majorController As New MajorController()

    Private _editingId As Guid?

    Public Sub New()
        InitializeComponent()
    End Sub

    ' Overload khusus mode edit: isi form dengan data jurusan yang dipilih.
    Public Sub New(major As Major)
        Me.New()
        _editingId = major.Id
        txtMajorName.Text = major.MajorName
        txtFaculty.Text = major.Faculty
        txtLevel.Text = major.Level
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim request As MajorRequest = BuildRequest()
        If request Is Nothing Then
            Return
        End If

        Try
            If _editingId.HasValue Then
                Await _majorController.UpdateAsync(_editingId.Value, request)
            Else
                Await _majorController.CreateAsync(request)
            End If

            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Baca isi form lalu ubah menjadi objek yang dikirim ke backend.
    Private Function BuildRequest() As MajorRequest
        If txtMajorName.Text.Trim() = "" Then
            MessageBox.Show("Nama jurusan tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        If txtFaculty.Text.Trim() = "" Then
            MessageBox.Show("Fakultas tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        If txtLevel.Text.Trim() = "" Then
            MessageBox.Show("Jenjang tidak boleh kosong.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If

        Return New MajorRequest With {
            .MajorName = txtMajorName.Text.Trim(),
            .Faculty = txtFaculty.Text.Trim(),
            .Level = txtLevel.Text.Trim()
        }
    End Function
End Class
