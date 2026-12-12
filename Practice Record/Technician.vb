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
    Private _availabilityStatus As String
    Public Property AvailabilityStatus() As String
        Get
            Return _availabilityStatus
        End Get
        Set(ByVal value As String)
            _availabilityStatus = value
        End Set
    End Property
    Public Sub New()
        MyBase.New()
        Me.Specialization = ""
        Me.AvailabilityStatus = ""
    End Sub

    Public Sub New(theDepartmentId As department, theFullName As String, theUsername As String, theHireDate As Date, theSpecialization As String, theAvailabilityStatus As String)
        MyBase.New(theDepartmentId, theFullName, theUsername, theHireDate)
        Me.Specialization = theSpecialization
        Me.AvailabilityStatus = theAvailabilityStatus
    End Sub

    Public Overrides Function ToString() As String
        Return MyBase.ToString() & $", Specialization: {Specialization}"
    End Function
End Class
