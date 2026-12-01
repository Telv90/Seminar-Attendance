Imports System.Drawing.Drawing2D
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Partial Public Class frmSplash
    Inherits System.Windows.Forms.Form

    Private angle As Integer = 0
    Private state As Integer = 0      ' 0 = connecting, 1 = connected, 2 = failed

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.Size = New Size(760, 420)

        lblTitle.Font = New Font("Segoe UI", 34, FontStyle.Bold)
        lblTitle.Size = New Size(Me.Width, 70)
        lblTitle.Location = New Point(0, 40)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter

        lblTagline.Font = New Font("Segoe UI", 13)
        lblTagline.Size = New Size(Me.Width, 32)
        lblTagline.Location = New Point(0, 112)
        lblTagline.TextAlign = ContentAlignment.MiddleCenter

        picSpinner.Location = New Point((Me.Width - picSpinner.Width) \ 2, 245)

        lblStatus.Font = New Font("Segoe UI", 12)
        lblStatus.Size = New Size(Me.Width, 32)
        lblStatus.Location = New Point(0, 330)
        lblStatus.TextAlign = ContentAlignment.MiddleCenter

        ' rounded corners must be created AFTER the size is set
        Me.Region = RoundedRegion(Me.Width, Me.Height, 28)
        Me.Opacity = 0      ' start invisible, fade in
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        Scenery.DrawBackground(e.Graphics, Me.ClientRectangle)
    End Sub

    ' Draw the spinner, the green tick, or the warning icon
    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim r As New Rectangle(6, 6, picSpinner.Width - 12, picSpinner.Height - 12)
        Dim cx As Integer = picSpinner.Width \ 2
        Dim cy As Integer = picSpinner.Height \ 2

        Select Case state
            Case 0   ' spinning ring
                Using track As New Pen(Color.FromArgb(70, 255, 255, 255), 5)
                    g.DrawEllipse(track, r)
                End Using
                Using arc As New Pen(Color.White, 5)
                    arc.StartCap = LineCap.Round
                    arc.EndCap = LineCap.Round
                    g.DrawArc(arc, r, angle, 100)
                End Using

            Case 1   ' green circle with a white tick
                Using fill As New SolidBrush(Color.FromArgb(46, 204, 113))
                    g.FillEllipse(fill, r)
                End Using
                Using tick As New Pen(Color.White, 5)
                    tick.StartCap = LineCap.Round
                    tick.EndCap = LineCap.Round
                    tick.LineJoin = LineJoin.Round
                    g.DrawLines(tick, New Point() {
                        New Point(cx - 14, cy),
                        New Point(cx - 4, cy + 10),
                        New Point(cx + 14, cy - 10)})
                End Using

            Case 2   ' orange circle with an exclamation mark
                Using fill As New SolidBrush(Color.FromArgb(243, 156, 18))
                    g.FillEllipse(fill, r)
                End Using
                Using f As New Font("Segoe UI", 24, FontStyle.Bold)
                    Dim sf As New StringFormat()
                    sf.Alignment = StringAlignment.Center
                    sf.LineAlignment = StringAlignment.Center
                    g.DrawString("!", f, Brushes.White,
                                 New RectangleF(0, 0, picSpinner.Width, picSpinner.Height), sf)
                End Using
        End Select
    End Sub

    ' Runs every 30 ms: turn the ring and fade the form in
    Private Sub tmrSpin_Tick(sender As Object, e As EventArgs) Handles tmrSpin.Tick
        angle = (angle + 12) Mod 360
        If Me.Opacity < 1 Then Me.Opacity = Math.Min(1.0, Me.Opacity + 0.07)
        picSpinner.Invalidate()
    End Sub

    ' Check the database in the background so the spinner never freezes
    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Dim started As DateTime = DateTime.Now

        Dim ok As Boolean = Await Task.Run(Function() CheckDatabase())

        ' keep the spinner on screen for at least 3 seconds
        Dim elapsed As Integer = CInt((DateTime.Now - started).TotalMilliseconds)
        If elapsed < 3000 Then Await Task.Delay(3000 - elapsed)

        If ok Then
            state = 1
            lblStatus.Text = "Connected"
        Else
            state = 2
            lblStatus.Text = "Experiencing problems connecting to the database"
        End If
        picSpinner.Invalidate()

        tmrNext.Start()   ' hold the result for 2.5 s, then open the login form
    End Sub

    Private Function CheckDatabase() As Boolean
        Try
            Using conn As MySqlConnection = Db.GetConnection()
                conn.Open()
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Private Sub tmrNext_Tick(sender As Object, e As EventArgs) Handles tmrNext.Tick
        tmrNext.Stop()
        tmrSpin.Stop()
        Dim login As New frmLogin()
        login.Show()
        Me.Hide()
    End Sub

End Class