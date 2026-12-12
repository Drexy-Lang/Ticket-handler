Public Class base
    Private Sub TicketManagementToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TicketManagementToolStripMenuItem.Click

    End Sub

    Private Sub TicketCreateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles TicketCreateToolStripMenuItem.Click
        Dim frmTicketCreate As New TicketCreate()
        frmTicketCreate.Show()
    End Sub
End Class