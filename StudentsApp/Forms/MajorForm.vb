' Form untuk mengelola data jurusan (CRUD).
Public Class MajorForm
    Private ReadOnly _majorController As New MajorController()

    Private _currentPage As Integer = 1
    Private _pageSize As Integer = 10
    Private _totalPages As Integer = 1

    Private Sub MajorForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMajors()
    End Sub

    Private Async Sub LoadMajors()
        Try
            Dim result As PagedResult(Of Major) = Await _majorController.LoadAsync(txtSearch.Text.Trim(), _currentPage, _pageSize)

            dgvMajors.DataSource = result.Content
            _totalPages = Math.Max(1, result.TotalPages)
            lblPage.Text = $"Halaman {result.CurrentPage} dari {_totalPages}"

            btnPrev.Enabled = _currentPage > 1
            btnNext.Enabled = _currentPage < _totalPages
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        _currentPage = 1
        LoadMajors()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Using dialog As New MajorDialogForm()
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                _currentPage = 1
                LoadMajors()
            End If
        End Using
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim major As Major = GetSelectedMajor()
        If major Is Nothing Then
            MessageBox.Show("Pilih jurusan terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Using dialog As New MajorDialogForm(major)
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                LoadMajors()
            End If
        End Using
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim major As Major = GetSelectedMajor()
        If major Is Nothing Then
            MessageBox.Show("Pilih jurusan terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show($"Hapus jurusan '{major.MajorName}'?", "Konfirmasi",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            DeleteMajor(major)
        End If
    End Sub

    Private Async Sub DeleteMajor(major As Major)
        Try
            Await _majorController.DeleteAsync(major.Id)
            LoadMajors()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetSelectedMajor() As Major
        If dgvMajors.SelectedRows.Count = 0 Then
            Return Nothing
        End If
        Return TryCast(dgvMajors.SelectedRows(0).DataBoundItem, Major)
    End Function

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If _currentPage > 1 Then
            _currentPage -= 1
            LoadMajors()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If _currentPage < _totalPages Then
            _currentPage += 1
            LoadMajors()
        End If
    End Sub
End Class
