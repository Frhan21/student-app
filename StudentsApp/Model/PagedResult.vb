Public Class PagedResult(Of T)
    Public Property Content As List(Of T)
    Public Property CurrentPage As Integer
    Public Property PageSize As Integer
    Public Property TotalElements As Long
    Public Property TotalPages As Integer
End Class
