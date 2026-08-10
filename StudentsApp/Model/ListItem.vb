Public Class ListItem
    Public Sub New(text As String, value As Guid)
        Me.Text = text
        Me.Value = value
    End Sub

    Public Property Text As String
    Public Property Value As Guid

    Public Overrides Function ToString() As String
        Return Text
    End Function
End Class
