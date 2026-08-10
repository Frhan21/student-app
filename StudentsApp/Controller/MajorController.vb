' MajorController = "jembatan" antara Form dan ApiService untuk data jurusan.
Public Class MajorController
    Private ReadOnly _api As New ApiService()

    Public Async Function LoadAsync(search As String, page As Integer, pageSize As Integer) As Task(Of PagedResult(Of Major))
        Return Await _api.GetMajorsAsync(search, page, pageSize)
    End Function

    ' Ambil semua jurusan (dipakai untuk ComboBox filter / pilihan di form).
    Public Async Function LoadAllAsync() As Task(Of List(Of Major))
        Dim result As PagedResult(Of Major) = Await _api.GetMajorsAsync("", 1, 100)
        Return result.Content
    End Function

    Public Async Function CreateAsync(request As MajorRequest) As Task(Of Major)
        Return Await _api.CreateMajorAsync(request)
    End Function

    Public Async Function UpdateAsync(id As Guid, request As MajorRequest) As Task(Of Major)
        Return Await _api.UpdateMajorAsync(id, request)
    End Function

    Public Async Function DeleteAsync(id As Guid) As Task
        Await _api.DeleteMajorAsync(id)
    End Function
End Class
