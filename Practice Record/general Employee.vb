Public Class general_Employee
    Inherits Employee
    Private _position As String
    Public Property Position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property

    Public Sub New()
        MyBase.New()
        Me.Position = ""
    End Sub

    Public Sub New(theDepartmentId As department, theFullName As String, theUsername As String, theHireDate As Date, thePosition As String)
        MyBase.New(theDepartmentId, theFullName, theUsername, theHireDate)
        Me.Position = thePosition
    End Sub

    Public Overrides Function ToString() As String
        Return MyBase.ToString() & $", Position: {Position}"
    End Function
End Class
