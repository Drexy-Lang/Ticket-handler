Public Class Employee
    Private _department As String
    Public Property Department() As String
        Get
            Return _department
        End Get
        Set(ByVal value As String)
            _department = value
        End Set
    End Property
    Private _fullName As String
    Public Property FullName() As String
        Get
            Return _fullName
        End Get
        Set(ByVal value As String)
            _fullName = value
        End Set
    End Property
    Private _username As String
    Public Property Username() As String
        Get
            Return _username
        End Get
        Set(ByVal value As String)
            _username = value
        End Set
    End Property
    Private _hireDate As DateTime
    Public Property HireDate() As DateTime
        Get
            Return _hireDate
        End Get
        Set(ByVal value As DateTime)
            _hireDate = value
        End Set
    End Property

    Public Sub New()
        Me.Department = ""
        Me.FullName = ""
        Me.Username = ""
        Me.HireDate = DateTime.MinValue
    End Sub
    Public Sub New(theDepartment As String, theFullName As String, theUsername As String, theHireDate As DateTime)
        Me.Department = theDepartment
        Me.FullName = theFullName
        Me.Username = theUsername
        Me.HireDate = theHireDate
    End Sub

    Public Function nameFunc(name) As String
        Dim theUsername As String
        Dim randGen As New Random
        theUsername = Department.Substring(0, 2) + randGen.Next(1, 1000).ToString("D3")
        Return theUsername
    End Function

    Public Overrides Function ToString() As String
        Return $"Full Name: {FullName}, Department: {Department}, Username: {Username}, Hire Date: {HireDate}"
    End Function
End Class
