Public Class department
    Private _departmentId As String
    Public Property DepartmentId() As String
        Get
            Return _departmentId
        End Get
        Set(ByVal value As String)
            _departmentId = value
        End Set
    End Property
    Private _departmentName As String
    Public Property DepartmentName() As String
        Get
            Return _departmentName
        End Get
        Set(ByVal value As String)
            _departmentName = value
        End Set
    End Property

    Private _employees As New List(Of Employee)
    Public Property Employees() As List(Of Employee)
        Get
            Return _employees
        End Get
        Set(ByVal value As List(Of Employee))
            _employees = value
        End Set
    End Property
    Public Sub New()
        Me.DepartmentId = ""
        Me.DepartmentName = ""
    End Sub
    Public Sub New(theDepartmentId As String, theDepartmentName As String)
        Me.DepartmentId = theDepartmentId
        Me.DepartmentName = theDepartmentName
    End Sub

    Public Sub AddEmployee(employee As Employee)
        _employees.Add(employee)
    End Sub
    Public Overrides Function ToString() As String
        Return DepartmentId & "," & DepartmentName
    End Function
End Class
