Public Class Ticket
    Private _ticketId As String
    Public Property TicketId() As String
        Get
            Return _ticketId
        End Get
        Set(ByVal value As String)
            _ticketId = value
        End Set
    End Property
    Private _description As String
    Public Property Description() As String
        Get
            Return _description
        End Get
        Set(ByVal value As String)
            _description = value
        End Set
    End Property
    Private _state As String
    Public Property State() As String
        Get
            Return _state
        End Get
        Set(ByVal value As String)
            _state = value
        End Set
    End Property
    Private _employeeUsername As String
    Public Property EmployeeUsername() As String
        Get
            Return _employeeUsername
        End Get
        Set(ByVal value As String)
            _employeeUsername = value
        End Set
    End Property
    Private _techId As String
    Public Property TechId() As String
        Get
            Return _techId
        End Get
        Set(ByVal value As String)
            _techId = value
        End Set
    End Property
    Public Sub New()
        Me.TicketId = ""
        Me.Description = ""
        Me.State = ""
        Me.EmployeeUsername = ""
        Me.TechId = ""
    End Sub

    Public Sub New(theTicketId As String, theDescription As String, theState As String, theEmployeeUsername As String, theTechId As String)
        Me.TicketId = theTicketId
        Me.Description = theDescription
        Me.State = theState
        Me.EmployeeUsername = theEmployeeUsername
        Me.TechId = theTechId
    End Sub

    Public Overrides Function ToString() As String
        Return TicketId & "," & EmployeeUsername & "," & TechId & "," & Description & "," & State
    End Function
End Class
