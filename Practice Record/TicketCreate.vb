Public Class TicketCreate
    Private Sub panelDashoard()
        pnlCreate.Visible = False
        pnlDash.Visible = True
        pnlTrack.Visible = False
    End Sub
    Public Sub panelCreate()
        pnlDash.Visible = False
        pnlTrack.Visible = False
        pnlCreate.Visible = True
    End Sub
    Public Sub panelload()
        pnlDash.Visible = False
        pnlCreate.Visible = False
        pnlTrack.Visible = False
    End Sub
    Public Sub panelTrack()
        pnlDash.Visible = False
        pnlCreate.Visible = False
        pnlTrack.Visible = True
    End Sub
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        panelCreate()
    End Sub

    Private Sub TicketCreate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        panelload()
    End Sub

    Private Sub btnDash_Click(sender As Object, e As EventArgs) Handles btnDash.Click
        panelDashoard()
    End Sub

    Private Sub btnTrack_Click(sender As Object, e As EventArgs) Handles btnTrack.Click

    End Sub
End Class