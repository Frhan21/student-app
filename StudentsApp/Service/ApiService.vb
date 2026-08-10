Imports System.Net.Http
Imports System.Net.Http.Json
Imports System.Text.Json

' ApiService adalah "tukang antar surat": satu-satunya tempat yang berurusan
' langsung dengan HTTP + JSON. Form & Controller cukup memanggil method di sini.
Public Class ApiService

    ' Ganti di sini jika backend berjalan di port atau alamat lain.
    Private Const BaseUrl As String = "http://localhost:8080"

    Private Shared ReadOnly Client As New HttpClient()
    Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {
        .PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        .PropertyNameCaseInsensitive = True
    }

    ' ====================== MAHASISWA (Students) ======================

    Public Async Function GetStudentsAsync(search As String, majorId As Guid?, page As Integer, pageSize As Integer) As Task(Of PagedResult(Of Student))
        Dim url As String = $"{BaseUrl}/api/v1/students?page={page}&page_size={pageSize}"

        If Not String.IsNullOrWhiteSpace(search) Then
            url &= "&search=" & Uri.EscapeDataString(search)
        End If
        If majorId.HasValue Then
            url &= "&major_id=" & majorId.Value.ToString()
        End If

        Using response As HttpResponseMessage = Await Client.GetAsync(url)
            Await EnsureSuccess(response)
            Return Await response.Content.ReadFromJsonAsync(Of PagedResult(Of Student))(JsonOptions)
        End Using
    End Function

    Public Async Function CreateStudentAsync(request As StudentRequest) As Task(Of Student)
        Using response As HttpResponseMessage = Await Client.PostAsJsonAsync($"{BaseUrl}/api/v1/students", request, JsonOptions)
            Await EnsureSuccess(response)
            Return Await response.Content.ReadFromJsonAsync(Of Student)(JsonOptions)
        End Using
    End Function

    Public Async Function UpdateStudentAsync(id As Guid, request As StudentRequest) As Task(Of Student)
        Using response As HttpResponseMessage = Await Client.PutAsJsonAsync($"{BaseUrl}/api/v1/students/{id}", request, JsonOptions)
            Await EnsureSuccess(response)
            Return Await response.Content.ReadFromJsonAsync(Of Student)(JsonOptions)
        End Using
    End Function

    Public Async Function DeleteStudentAsync(id As Guid) As Task
        Using response As HttpResponseMessage = Await Client.DeleteAsync($"{BaseUrl}/api/v1/students/{id}")
            Await EnsureSuccess(response)
        End Using
    End Function

    ' ====================== JURUSAN (Majors) ======================

    Public Async Function GetMajorsAsync(search As String, page As Integer, pageSize As Integer) As Task(Of PagedResult(Of Major))
        Dim url As String = $"{BaseUrl}/api/v1/majors?page={page}&page_size={pageSize}"

        If Not String.IsNullOrWhiteSpace(search) Then
            url &= "&search=" & Uri.EscapeDataString(search)
        End If

        Using response As HttpResponseMessage = Await Client.GetAsync(url)
            Await EnsureSuccess(response)
            Return Await response.Content.ReadFromJsonAsync(Of PagedResult(Of Major))(JsonOptions)
        End Using
    End Function

    Public Async Function CreateMajorAsync(request As MajorRequest) As Task(Of Major)
        Using response As HttpResponseMessage = Await Client.PostAsJsonAsync($"{BaseUrl}/api/v1/majors", request, JsonOptions)
            Await EnsureSuccess(response)
            Return Await response.Content.ReadFromJsonAsync(Of Major)(JsonOptions)
        End Using
    End Function

    Public Async Function UpdateMajorAsync(id As Guid, request As MajorRequest) As Task(Of Major)
        Using response As HttpResponseMessage = Await Client.PutAsJsonAsync($"{BaseUrl}/api/v1/majors/{id}", request, JsonOptions)
            Await EnsureSuccess(response)
            Return Await response.Content.ReadFromJsonAsync(Of Major)(JsonOptions)
        End Using
    End Function

    Public Async Function DeleteMajorAsync(id As Guid) As Task
        Using response As HttpResponseMessage = Await Client.DeleteAsync($"{BaseUrl}/api/v1/majors/{id}")
            Await EnsureSuccess(response)
        End Using
    End Function

    ' Jika backend menjawab bukan 2xx, ambil pesan error dari body JSON-nya.
    Private Shared Async Function EnsureSuccess(response As HttpResponseMessage) As Task
        If response.IsSuccessStatusCode Then
            Return
        End If

        Dim message As String = $"Permintaan gagal ({CInt(response.StatusCode)})"

        Try
            Dim errorBody As JsonElement = Await response.Content.ReadFromJsonAsync(Of JsonElement)()
            Dim errMessage As JsonElement
            If errorBody.TryGetProperty("message", errMessage) AndAlso errMessage.ValueKind = JsonValueKind.String Then
                message = errMessage.GetString()
            End If
        Catch
            ' Body error tidak bisa dibaca -> pakai pesan default di atas.
        End Try

        Throw New ApplicationException(message)
    End Function

End Class
