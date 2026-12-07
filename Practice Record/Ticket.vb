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
    Private _createdBy As Employee
    Public Property CreatedBy() As Employee
        Get
            Return _createdBy
        End Get
        Set(ByVal value As Employee)
            _createdBy = value
        End Set
    End Property
    Private _assignedTo As Technician
    Public Property AssignedTo() As Technician
        Get
            Return _assignedTo
        End Get
        Set(ByVal value As Technician)
            _assignedTo = value
        End Set
    End Property
    Public Sub New()
        Me.TicketId = ""
        Me.Description = ""
        Me.State = ""
        Me.CreatedBy = Nothing
        Me.AssignedTo = Nothing
    End Sub

    Public Sub New(theTicketId As String, theDescription As String, theState As String, theEmployeeUsername As String, theTechId As String)
        Me.TicketId = theTicketId
        Me.Description = theDescription
        Me.State = theState
        Me.CreatedBy = Nothing
        Me.AssignedTo = Nothing
    End Sub

    Public Overrides Function ToString() As String
        Return $"Ticket ID: {TicketId}, Description: {Description}, State: {State}, Created By: {CreatedBy?.Username}, Assigned To: {AssignedTo?.Username}"
    End Function
End Class
