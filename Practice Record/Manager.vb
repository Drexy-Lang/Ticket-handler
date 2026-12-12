Public Class Manager
    Inherits Employee
    Private _teamSize As Integer
    Public Property TeamSize() As Integer
        Get
            Return _teamSize
        End Get
        Set(ByVal value As Integer)
            _teamSize = value
        End Set
    End Property
    Public Sub New()
        MyBase.New()
        Me.TeamSize = 0
    End Sub

    Public Sub New(theDepartmentId As department, theFullName As String, theUsername As String, theHireDate As Date, theTeamSize As Integer)
        MyBase.New(theDepartmentId, theFullName, theUsername, theHireDate)
        Me.TeamSize = theTeamSize
    End Sub

    Public Overrides Function ToString() As String
        Return MyBase.ToString() & $", Team Size: {TeamSize}"
    End Function
End Class
