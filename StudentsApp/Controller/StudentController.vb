' StudentController = "jembatan" antara Form dan ApiService.
' Form tidak pernah berurusan langsung dengan HttpClient.
Public Class StudentController
    Private ReadOnly _api As New ApiService()

    Public Async Function LoadAsync(search As String, majorId As Guid?, page As Integer, pageSize As Integer) As Task(Of PagedResult(Of Student))
        Return Await _api.GetStudentsAsync(search, majorId, page, pageSize)
    End Function

    Public Async Function CreateAsync(request As StudentRequest) As Task(Of Student)
        Return Await _api.CreateStudentAsync(request)
    End Function

    Public Async Function UpdateAsync(id As Guid, request As StudentRequest) As Task(Of Student)
        Return Await _api.UpdateStudentAsync(id, request)
    End Function

    Public Async Function DeleteAsync(id As Guid) As Task
        Await _api.DeleteStudentAsync(id)
    End Function
End Class
