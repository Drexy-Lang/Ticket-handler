Public Class Technician
    Inherits Employee

    Private _soecialization As String
    Public Property Specialization() As String
        Get
            Return _soecialization
        End Get
        Set(ByVal value As String)
            _soecialization = value
        End Set
    End Property


    Public Overrides Function ToString() As String
        Return MyBase.ToString() & $", Specialization: {Specialization}"
    End Function
End Class
