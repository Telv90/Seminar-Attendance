Imports System.Drawing.Drawing2D

Module Scenery

    Public Sub DrawBackground(g As Graphics, area As Rectangle)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim w As Double = area.Width
        Dim h As Double = area.Height

        ' sky: deep blue on top, warm sunrise glow at the bottom
        Using sky As New LinearGradientBrush(area,
                                             Color.FromArgb(18, 28, 70),
                                             Color.FromArgb(255, 170, 110), 90.0F)
            g.FillRectangle(sky, area)
        End Using

        Using glow As New SolidBrush(Color.FromArgb(60, 255, 230, 160))
            g.FillEllipse(glow, CSng(w * 0.66), CSng(h * 0.28), 190.0F, 190.0F)
        End Using

        Dim starX() As Double = {0.08, 0.2, 0.33, 0.47, 0.6, 0.75, 0.9, 0.14, 0.82}
        Dim starY() As Double = {0.1, 0.05, 0.14, 0.07, 0.12, 0.06, 0.15, 0.2, 0.22}
        For i As Integer = 0 To starX.Length - 1
            g.FillEllipse(Brushes.White, CSng(w * starX(i)), CSng(h * starY(i)), 3.0F, 3.0F)
        Next

        Dim back As Color = Color.FromArgb(120, 105, 175)
        Dim mid As Color = Color.FromArgb(75, 65, 135)
        Dim front As Color = Color.FromArgb(28, 33, 80)

        DrawMountain(g, w * 0.2, h * 0.34, w * 0.3, h, back, True)
        DrawMountain(g, w * 0.55, h * 0.24, w * 0.34, h, back, True)
        DrawMountain(g, w * 0.88, h * 0.38, w * 0.28, h, back, True)

        DrawMountain(g, w * 0.06, h * 0.5, w * 0.28, h, mid, False)
        DrawMountain(g, w * 0.38, h * 0.42, w * 0.3, h, mid, True)
        DrawMountain(g, w * 0.72, h * 0.48, w * 0.3, h, mid, False)

        DrawMountain(g, w * 0.18, h * 0.72, w * 0.3, h, front, False)
        DrawMountain(g, w * 0.5, h * 0.66, w * 0.32, h, front, False)
        DrawMountain(g, w * 0.85, h * 0.7, w * 0.32, h, front, False)
    End Sub

    ' One mountain = one triangle. The snow cap is the top slice of the same
    ' triangle, so it always fits the slopes exactly.
    Private Sub DrawMountain(g As Graphics, cx As Double, peakY As Double, halfW As Double,
                             baseY As Double, body As Color, snow As Boolean)
        Dim tri() As PointF = {
            New PointF(CSng(cx), CSng(peakY)),
            New PointF(CSng(cx + halfW), CSng(baseY)),
            New PointF(CSng(cx - halfW), CSng(baseY))}
        Using br As New SolidBrush(body)
            g.FillPolygon(br, tri)
        End Using

        If snow Then
            Dim t As Double = 0.3
            Dim y As Double = peakY + (baseY - peakY) * t
            Dim hw As Double = halfW * t
            Dim d As Double = (baseY - peakY) * 0.04
            Dim cap() As PointF = {
                New PointF(CSng(cx), CSng(peakY)),
                New PointF(CSng(cx + hw), CSng(y)),
                New PointF(CSng(cx + hw * 0.5), CSng(y - d)),
                New PointF(CSng(cx), CSng(y + d * 0.5)),
                New PointF(CSng(cx - hw * 0.5), CSng(y - d)),
                New PointF(CSng(cx - hw), CSng(y))}
            Using sn As New SolidBrush(Color.FromArgb(235, 245, 255))
                g.FillPolygon(sn, cap)
            End Using
        End If
    End Sub

    Public Function RoundedRegion(w As Integer, h As Integer, radius As Integer) As Region
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        path.AddArc(0, 0, d, d, 180, 90)
        path.AddArc(w - d, 0, d, d, 270, 90)
        path.AddArc(w - d, h - d, d, d, 0, 90)
        path.AddArc(0, h - d, d, d, 90, 90)
        path.CloseFigure()
        Return New Region(path)
    End Function

End Module