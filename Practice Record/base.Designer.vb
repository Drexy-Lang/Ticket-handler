<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class base
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        MenuStrip1 = New MenuStrip()
        FILEToolStripMenuItem = New ToolStripMenuItem()
        TicketManagementToolStripMenuItem = New ToolStripMenuItem()
        TicketCreateToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {FILEToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 28)
        MenuStrip1.TabIndex = 0
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' FILEToolStripMenuItem
        ' 
        FILEToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {TicketManagementToolStripMenuItem, TicketCreateToolStripMenuItem})
        FILEToolStripMenuItem.Name = "FILEToolStripMenuItem"
        FILEToolStripMenuItem.Size = New Size(49, 24)
        FILEToolStripMenuItem.Text = "FILE"
        ' 
        ' TicketManagementToolStripMenuItem
        ' 
        TicketManagementToolStripMenuItem.Name = "TicketManagementToolStripMenuItem"
        TicketManagementToolStripMenuItem.Size = New Size(224, 26)
        TicketManagementToolStripMenuItem.Text = "Ticket Management"
        ' 
        ' TicketCreateToolStripMenuItem
        ' 
        TicketCreateToolStripMenuItem.Name = "TicketCreateToolStripMenuItem"
        TicketCreateToolStripMenuItem.Size = New Size(224, 26)
        TicketCreateToolStripMenuItem.Text = "Ticket Create"
        ' 
        ' base
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(MenuStrip1)
        MainMenuStrip = MenuStrip1
        Name = "base"
        Text = "base"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FILEToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TicketManagementToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TicketCreateToolStripMenuItem As ToolStripMenuItem
End Class
