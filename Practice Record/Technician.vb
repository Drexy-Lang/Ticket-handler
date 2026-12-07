Public Class Technician
    Private _techId As String
    Public Property TechId() As String
        Get
            Return _techId
        End Get
        Set(ByVal value As String)
            _techId = value
        End Set
    End Property
    Private _fullName As String
    Public Property Fullname() As String
        Get
            Return _fullName
        End Get
        Set(ByVal value As String)
            _fullName = value
        End Set
    End Property
    Private _departmentsHandled As Integer
    Public Property DepartmentsHandled As Integer
        Get
            Return _departmentsHandled
        End Get
        Set(ByVal value As Integer)
            _departmentsHandled = value
        End Set
    End Property

    Public Sub New()
        Me.TechId = ""
        Me.Fullname = ""
        Me.DepartmentsHandled = 0
    End Sub
    Public Sub New(theTechId As String, theFullName As String, theDepartments As Integer)
        Me.TechId = theTechId
        Me.Fullname = theFullName
        Me.DepartmentsHandled = theDepartments
    End Sub
    Public Overrides Function ToString() As String
        Return TechId & "," & Fullname & "," & DepartmentsHandled.ToString
    End Function
End Class
