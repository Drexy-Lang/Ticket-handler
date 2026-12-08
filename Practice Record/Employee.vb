Public Class Employee
    Private _departmentId As department
    Public Property DepartmentId() As department
        Get
            Return _departmentId
        End Get
        Set(ByVal value As department)
            _departmentId = value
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
    Private _hireDate As Date
    Public Property HireDate() As Date
        Get
            Return _hireDate
        End Get
        Set(ByVal value As Date)
            _hireDate = value
        End Set
    End Property

    Public Sub New()
        Me.DepartmentId = Nothing
        Me.FullName = ""
        Me.Username = ""
        Me.HireDate = Date.MinValue
    End Sub
    Public Sub New(theDepartmentId As department, theFullName As String, theUsername As String, theHireDate As Date)
        Me.DepartmentId = theDepartmentId
        Me.FullName = theFullName
        Me.Username = theUsername
        Me.HireDate = theHireDate
    End Sub

    Public Function nameFunc(theUsername As String) As String
        'Dim theUsername As String
        Dim randGen As New Random
        theUsername = DepartmentId.ToString().Substring(0, 2) + randGen.Next(1, 1000).ToString("D3")
        Return theUsername
    End Function

    Public Overrides Function ToString() As String
        Return $"Full Name: {FullName}, Department ID: {DepartmentId}, Username: {Username}, Hire Date: {HireDate}"
    End Function
End Class
