Public Class MainForm
    Private ReadOnly _studentController As New StudentController()
    Private ReadOnly _majorController As New MajorController()

    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 10
    Private _totalPages As Integer = 1

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMajorsFilter()
        LoadStudents()
    End Sub

    ' Isi ComboBox filter jurusan dengan data dari backend.
    Private Async Sub LoadMajorsFilter()
        Try
            Dim majors As List(Of Major) = Await _majorController.LoadAllAsync()

            cmbMajor.Items.Clear()
            cmbMajor.Items.Add(New ListItem("(Semua)", Guid.Empty))
            For Each m As Major In majors
                cmbMajor.Items.Add(New ListItem(m.MajorName, m.Id))
            Next
            cmbMajor.SelectedIndex = 0
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Ambil daftar mahasiswa dari backend dan tampilkan di grid.
    Private Async Sub LoadStudents()
        Try
            Dim result As PagedResult(Of Student) = Await _studentController.LoadAsync(
                txtSearch.Text.Trim(), GetSelectedMajorId(), _currentPage, _pageSize)

            For Each s As Student In result.Content
                If s.Major IsNot Nothing Then
                    s.MajorId = s.Major.Id
                End If
            Next

            dgvStudents.DataSource = result.Content
            _totalPages = Math.Max(1, result.TotalPages)
            lblPage.Text = $"Halaman {result.CurrentPage} dari {_totalPages}"

            btnPrev.Enabled = _currentPage > 1
            btnNext.Enabled = _currentPage < _totalPages
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetSelectedMajorId() As Guid?
        Dim item As ListItem = TryCast(cmbMajor.SelectedItem, ListItem)
        If item IsNot Nothing AndAlso item.Value <> Guid.Empty Then
            Return item.Value
        End If
        Return Nothing
    End Function

    ' Cari & Muat Ulang: mulai dari halaman pertama lagi.
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click, btnRefresh.Click
        _currentPage = 1
        LoadStudents()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Using dialog As New StudentForm()
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                _currentPage = 1
                LoadStudents()
            End If
        End Using
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim student As Student = GetSelectedStudent()
        If student Is Nothing Then
            MessageBox.Show("Pilih mahasiswa terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using dialog As New StudentForm(student)
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                LoadStudents()
            End If
        End Using
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim student As Student = GetSelectedStudent()
        If student Is Nothing Then
            MessageBox.Show("Pilih mahasiswa terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show($"Hapus mahasiswa '{student.Name}'?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            DeleteStudent(student)
        End If
    End Sub

    Private Async Sub DeleteStudent(student As Student)
        Try
            Await _studentController.DeleteAsync(student.Id)
            LoadStudents()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetSelectedStudent() As Student
        If dgvStudents.SelectedRows.Count = 0 Then
            Return Nothing
        End If
        Return TryCast(dgvStudents.SelectedRows(0).DataBoundItem, Student)
    End Function

    Private Sub btnMajors_Click(sender As Object, e As EventArgs) Handles btnMajors.Click
        Using form As New MajorForm()
            form.ShowDialog(Me)
            LoadMajorsFilter()
        End Using
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If _currentPage > 1 Then
            _currentPage -= 1
            LoadStudents()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If _currentPage < _totalPages Then
            _currentPage += 1
            LoadStudents()
        End If
    End Sub
End Class
