<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TicketCreate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(TicketCreate))
        Panel1 = New Panel()
        pnlTrack = New Panel()
        Button3 = New Button()
        Button2 = New Button()
        btnDash = New Button()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        PictureBox2 = New PictureBox()
        pnlDash = New Panel()
        pnlCreate = New Panel()
        Label1 = New Label()
        btnTrack = New Button()
        btnCreate = New Button()
        GroupBox1 = New GroupBox()
        Label2 = New Label()
        btnDonesend = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        pnlDash.SuspendLayout()
        pnlCreate.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.HotTrack
        Panel1.Controls.Add(pnlTrack)
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(btnDash)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(222, 564)
        Panel1.TabIndex = 0
        ' 
        ' pnlTrack
        ' 
        pnlTrack.Location = New Point(62, 514)
        pnlTrack.Name = "pnlTrack"
        pnlTrack.Size = New Size(885, 400)
        pnlTrack.TabIndex = 4
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(38, 319)
        Button3.Name = "Button3"
        Button3.Size = New Size(173, 32)
        Button3.TabIndex = 3
        Button3.Text = "Log out"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(38, 252)
        Button2.Name = "Button2"
        Button2.Size = New Size(173, 32)
        Button2.TabIndex = 2
        Button2.Text = "Reports"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' btnDash
        ' 
        btnDash.Location = New Point(38, 187)
        btnDash.Name = "btnDash"
        btnDash.Size = New Size(173, 32)
        btnDash.TabIndex = 1
        btnDash.Text = "Dashboard"
        btnDash.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(3, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(208, 131)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(PictureBox2)
        Panel2.Location = New Point(258, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(896, 125)
        Panel2.TabIndex = 1
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(0, 0)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(893, 119)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 2
        PictureBox2.TabStop = False
        ' 
        ' pnlDash
        ' 
        pnlDash.Controls.Add(pnlCreate)
        pnlDash.Controls.Add(Label1)
        pnlDash.Controls.Add(btnTrack)
        pnlDash.Controls.Add(btnCreate)
        pnlDash.Location = New Point(258, 158)
        pnlDash.Name = "pnlDash"
        pnlDash.Size = New Size(885, 403)
        pnlDash.TabIndex = 2
        ' 
        ' pnlCreate
        ' 
        pnlCreate.Controls.Add(GroupBox1)
        pnlCreate.Location = New Point(0, 3)
        pnlCreate.Name = "pnlCreate"
        pnlCreate.Size = New Size(885, 400)
        pnlCreate.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.RoyalBlue
        Label1.BorderStyle = BorderStyle.Fixed3D
        Label1.Font = New Font("Segoe UI Semibold", 16.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(37, 18)
        Label1.Name = "Label1"
        Label1.Size = New Size(159, 40)
        Label1.TabIndex = 2
        Label1.Text = "Dashboard"
        ' 
        ' btnTrack
        ' 
        btnTrack.Location = New Point(475, 145)
        btnTrack.Name = "btnTrack"
        btnTrack.Size = New Size(304, 89)
        btnTrack.TabIndex = 1
        btnTrack.Text = "Track Tickets"
        btnTrack.UseVisualStyleBackColor = True
        ' 
        ' btnCreate
        ' 
        btnCreate.Location = New Point(37, 145)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(304, 89)
        btnCreate.TabIndex = 0
        btnCreate.Text = "Create Ticket"
        btnCreate.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(btnDonesend)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Location = New Point(632, 3)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(250, 394)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Ticket Action"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.ActiveCaption
        Label2.Font = New Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(64, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(130, 28)
        Label2.TabIndex = 0
        Label2.Text = "Ticket Action"
        ' 
        ' btnDonesend
        ' 
        btnDonesend.BackColor = SystemColors.Highlight
        btnDonesend.Location = New Point(9, 51)
        btnDonesend.Name = "btnDonesend"
        btnDonesend.Size = New Size(241, 65)
        btnDonesend.TabIndex = 1
        btnDonesend.Text = "Create Ticlet"
        btnDonesend.UseVisualStyleBackColor = False
        btnDonesend.UseWaitCursor = True
        ' 
        ' TicketCreate
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1155, 573)
        Controls.Add(pnlDash)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "TicketCreate"
        Text = "TicketCreate"
        Panel1.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        pnlDash.ResumeLayout(False)
        pnlDash.PerformLayout()
        pnlCreate.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents btnDash As Button
    Friend WithEvents pnlDash As Panel
    Friend WithEvents btnCreate As Button
    Friend WithEvents pnlCreate As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTrack As Button
    Friend WithEvents pnlTrack As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnDonesend As Button
    Friend WithEvents Label2 As Label
End Class
