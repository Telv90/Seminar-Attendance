<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblTitle = New Label()
        lblTagline = New Label()
        picSpinner = New PictureBox()
        lblStatus = New Label()
        tmrSpin = New Timer(components)
        tmrNext = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(333, 70)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(55, 21)
        lblTitle.TabIndex = 0
        lblTitle.Text = "SummitSync"
        ' 
        ' lblTagline
        ' 
        lblTagline.BackColor = Color.Transparent
        lblTagline.ForeColor = Color.Transparent
        lblTagline.Location = New Point(233, 119)
        lblTagline.Name = "lblTagline"
        lblTagline.Size = New Size(55, 21)
        lblTagline.TabIndex = 1
        lblTagline.Text = "Sessions · Speakers · Attendees"
        ' 
        ' picSpinner
        ' 
        picSpinner.BackColor = Color.Transparent
        picSpinner.Location = New Point(346, 212)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(64, 64)
        picSpinner.TabIndex = 2
        picSpinner.TabStop = False
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.Transparent
        lblStatus.ForeColor = Color.White
        lblStatus.Location = New Point(361, 321)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(55, 21)
        lblStatus.TabIndex = 3
        lblStatus.Text = "Connecting to database..."
        ' 
        ' tmrSpin
        ' 
        tmrSpin.Enabled = True
        ' 
        ' tmrNext
        ' 
        tmrNext.Interval = 2500
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 19.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblStatus)
        Controls.Add(picSpinner)
        Controls.Add(lblTagline)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmSplash"
        CType(picSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblTagline As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents tmrSpin As Timer
    Friend WithEvents tmrNext As Timer
End Class
