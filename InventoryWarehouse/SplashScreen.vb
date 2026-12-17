Imports System.Drawing.Drawing2D

Public Class SplashScreen
    Private progressValue As Integer = 0

    Private Sub SplashScreen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer Or
                    ControlStyles.AllPaintingInWmPaint Or
                    ControlStyles.UserPaint, True)
        tmrLoad.Interval = 40
        tmrLoad.Start()
    End Sub

    Private Function GetHeroHeight() As Integer
        Return Math.Max(100, Math.Min(lblStatus.Top, lblBadge.Top) - 14)
    End Function

    Private Function GetFooterTop() As Integer
        Return Math.Max(GetHeroHeight() + 40, lblLicensed.Top - 9)
    End Function

    Private Function GetProgressRect() As Rectangle
        Dim barLeft As Integer = lblStatus.Left
        Dim barWidth As Integer = Math.Max(100, Me.ClientSize.Width - (barLeft * 2))
        Dim barHeight As Integer = Math.Max(10, CInt(Me.ClientSize.Height * 0.025))
        Dim rowBottom As Integer = Math.Max(lblStatus.Bottom, lblBadge.Bottom)
        Dim footerTop As Integer = GetFooterTop()
        Dim barTop As Integer = rowBottom + Math.Max(4, (footerTop - rowBottom - barHeight) \ 2)
        Return New Rectangle(barLeft, barTop, barWidth, barHeight)
    End Function

    Private Sub SplashScreen_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim navyBase As Color = Me.BackColor
        Dim heroH As Integer = GetHeroHeight()
        Dim footerY As Integer = GetFooterTop()
        Dim photoW As Integer = Math.Max(100, lblBrand.Left)

        ' 1. Left-side photo cropped proportionally (zero stretching)
        Dim src As Image = My.Resources.warehouse_bg
        Dim scale As Single = Math.Max(CSng(photoW) / src.Width, CSng(heroH) / src.Height)
        Dim cropW As Integer = CInt(photoW / scale)
        Dim cropH As Integer = CInt(heroH / scale)
        Dim srcX As Integer = Math.Max(0, (src.Width - cropW) \ 2)
        Dim srcY As Integer = Math.Max(0, (src.Height - cropH) \ 2)

        g.DrawImage(src, New Rectangle(0, 0, photoW, heroH),
                    New Rectangle(srcX, srcY, cropW, cropH), GraphicsUnit.Pixel)

        ' 2. Smooth horizontal fade from photo into the form's BackColor
        Dim fadeWidth As Integer = Math.Max(20, photoW \ 3)
        Dim fadeRect As New Rectangle(photoW - fadeWidth, 0, fadeWidth + 2, heroH)
        Using fadeBrush As New LinearGradientBrush(
            fadeRect,
            Color.FromArgb(0, navyBase),
            navyBase,
            LinearGradientMode.Horizontal)
            g.FillRectangle(fadeBrush, fadeRect)
        End Using

        ' Fill solid navy right side to prevent any 1px gap
        Using solidNavy As New SolidBrush(navyBase)
            g.FillRectangle(solidNavy, photoW, 0, Me.ClientSize.Width - photoW, heroH)
        End Using

        ' 3. Footer panel bands and subtle horizontal divider lines
        Using statusBg As New SolidBrush(Color.FromArgb(18, 48, 80))
            g.FillRectangle(statusBg, 0, heroH, Me.ClientSize.Width, footerY - heroH)
        End Using
        Using footerBg As New SolidBrush(Color.FromArgb(10, 32, 56))
            g.FillRectangle(footerBg, 0, footerY, Me.ClientSize.Width, Me.ClientSize.Height - footerY)
        End Using
        Using topRule As New Pen(Color.FromArgb(62, 98, 128), 1)
            g.DrawLine(topRule, 0, heroH, Me.ClientSize.Width, heroH)
        End Using
        Using midRule As New Pen(Color.FromArgb(42, 74, 102), 1)
            g.DrawLine(midRule, 0, footerY, Me.ClientSize.Width, footerY)
        End Using

        ' 4. Rounded pill outline around lblBadge
        Dim badgeRect As Rectangle = lblBadge.Bounds
        Using badgePath As GraphicsPath = GetRoundedPath(badgeRect, badgeRect.Height)
            Using badgeFill As New SolidBrush(Color.FromArgb(14, 38, 66))
                g.FillPath(badgeFill, badgePath)
            End Using
            Using badgePen As New Pen(Color.FromArgb(88, 120, 148), 1)
                g.DrawPath(badgePen, badgePath)
            End Using
        End Using

        ' 5. Rounded pill progress bar (track + cyan-to-teal fill)
        Dim progressRect As Rectangle = GetProgressRect()
        Using trackPath As GraphicsPath = GetRoundedPath(progressRect, progressRect.Height)
            Using trackFill As New SolidBrush(Color.FromArgb(10, 29, 51))
                g.FillPath(trackFill, trackPath)
            End Using

            Dim fillWidth As Integer = CInt(progressRect.Width * (progressValue / 100.0))
            If fillWidth > 0 Then
                g.SetClip(trackPath)
                Using fillBrush As New LinearGradientBrush(
                    progressRect,
                    Color.FromArgb(52, 158, 180),
                    Color.FromArgb(106, 224, 222),
                    LinearGradientMode.Horizontal)
                    If fillWidth >= progressRect.Height Then
                        Dim fillRect As New Rectangle(progressRect.X, progressRect.Y, fillWidth, progressRect.Height)
                        Using fillPath As GraphicsPath = GetRoundedPath(fillRect, progressRect.Height)
                            g.FillPath(fillBrush, fillPath)
                        End Using
                    Else
                        g.FillEllipse(fillBrush, progressRect.X, progressRect.Y, progressRect.Height, progressRect.Height)
                    End If
                End Using
                g.ResetClip()
            End If

            Using borderPen As New Pen(Color.FromArgb(72, 108, 138), 1)
                g.DrawPath(borderPen, trackPath)
            End Using
        End Using

        ' 6. Thin 1px outer frame around the borderless form
        Using outerFrame As New Pen(Color.FromArgb(40, 72, 102), 1)
            g.DrawRectangle(outerFrame, 0, 0, Me.ClientSize.Width - 1, Me.ClientSize.Height - 1)
        End Using
    End Sub

    Private Sub tmrLoad_Tick(sender As Object, e As EventArgs) Handles tmrLoad.Tick
        progressValue += 1

        Select Case progressValue
            Case 1
                lblStatus.Text = "Initializing system modules... Connecting to SQL Database..."
            Case 30
                lblStatus.Text = "Loading mobile inventory catalogs and IMEI tracking..."
            Case 60
                lblStatus.Text = "Syncing warehouse zones and dispatch queues..."
            Case 85
                lblStatus.Text = "Finalizing security checks... Almost ready..."
        End Select

        ' Redraw only the progress bar strip (prevents flicker)
        Dim dirty As Rectangle = GetProgressRect()
        dirty.Inflate(2, 2)
        Me.Invalidate(dirty)

        If progressValue >= 100 Then
            tmrLoad.Stop()
            ' Uncomment these 3 lines and replace frmLogin once your Login/Main form exists:
            'Dim nextForm As New frmLogin()
            'nextForm.Show()
            'Me.Close()
        End If
    End Sub

    Private Function GetRoundedPath(rect As Rectangle, diameter As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = Math.Max(1, Math.Min(diameter, Math.Min(rect.Width, rect.Height)))
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Sub lblSub1_Click(sender As Object, e As EventArgs) Handles lblSub1.Click

    End Sub
End Class