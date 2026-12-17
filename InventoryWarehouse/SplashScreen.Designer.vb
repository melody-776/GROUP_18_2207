<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SplashScreen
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
        components = New ComponentModel.Container()
        lblBrand = New Label()
        lblSub1 = New Label()
        lblSub2 = New Label()
        piclogo = New PictureBox()
        lblVersion = New Label()
        lblEdition = New Label()
        lblStatus = New Label()
        lblBadge = New Label()
        lblLicensed = New Label()
        lblCopyright = New Label()
        tmrLoad = New Timer(components)
        CType(piclogo, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblBrand
        ' 
        lblBrand.AutoSize = True
        lblBrand.Font = New Font("Segoe UI", 44F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(486, 184)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(339, 116)
        lblBrand.TabIndex = 1
        lblBrand.Text = "NEXUS"
        ' 
        ' lblSub1
        ' 
        lblSub1.AutoSize = True
        lblSub1.BackColor = Color.Transparent
        lblSub1.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSub1.ForeColor = SystemColors.MenuHighlight
        lblSub1.Location = New Point(510, 285)
        lblSub1.Name = "lblSub1"
        lblSub1.Size = New Size(411, 38)
        lblSub1.TabIndex = 2
        lblSub1.Text = "INVENTORY & SUPPLY CHAIN"
        lblSub1.UseMnemonic = False
        ' 
        ' lblSub2
        ' 
        lblSub2.AutoSize = True
        lblSub2.BackColor = Color.Transparent
        lblSub2.Font = New Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSub2.ForeColor = Color.White
        lblSub2.Location = New Point(510, 339)
        lblSub2.Name = "lblSub2"
        lblSub2.Size = New Size(313, 38)
        lblSub2.TabIndex = 4
        lblSub2.Text = "MANAGEMENT SYSTEM"
        ' 
        ' piclogo
        ' 
        piclogo.BackColor = Color.Transparent
        piclogo.Image = My.Resources.Resources.nexus_logo
        piclogo.Location = New Point(486, 12)
        piclogo.Name = "piclogo"
        piclogo.Size = New Size(175, 169)
        piclogo.SizeMode = PictureBoxSizeMode.Zoom
        piclogo.TabIndex = 6
        piclogo.TabStop = False
        ' 
        ' lblVersion
        ' 
        lblVersion.AutoSize = True
        lblVersion.BackColor = Color.Transparent
        lblVersion.Font = New Font("Segoe UI", 9.5F)
        lblVersion.ForeColor = Color.FromArgb(CByte(180), CByte(198), CByte(215))
        lblVersion.Location = New Point(510, 391)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(304, 25)
        lblVersion.TabIndex = 8
        lblVersion.Text = "ENTERPRISE SUITE • VERSION 4.2.0"
        ' 
        ' lblEdition
        ' 
        lblEdition.AutoSize = True
        lblEdition.BackColor = Color.Transparent
        lblEdition.ForeColor = Color.FromArgb(CByte(155), CByte(176), CByte(198))
        lblEdition.Location = New Point(510, 416)
        lblEdition.Name = "lblEdition"
        lblEdition.Size = New Size(307, 25)
        lblEdition.TabIndex = 9
        lblEdition.Text = "Mobile & Electronics Logistics Edition"
        lblEdition.UseMnemonic = False
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Segoe UI", 9.5F)
        lblStatus.ForeColor = Color.FromArgb(CByte(235), CByte(242), CByte(248))
        lblStatus.Location = New Point(0, 471)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(501, 25)
        lblStatus.TabIndex = 10
        lblStatus.Text = "Initializing system modules ... Connecting to SQL Database"
        ' 
        ' lblBadge
        ' 
        lblBadge.BackColor = Color.Transparent
        lblBadge.Font = New Font("Segoe UI", 7.5F)
        lblBadge.ForeColor = Color.FromArgb(CByte(175), CByte(195), CByte(215))
        lblBadge.Location = New Point(839, 471)
        lblBadge.Name = "lblBadge"
        lblBadge.Size = New Size(218, 22)
        lblBadge.TabIndex = 11
        lblBadge.Text = "SECURE • REAL-TIME • RFID READY"
        lblBadge.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLicensed
        ' 
        lblLicensed.AutoSize = True
        lblLicensed.BackColor = Color.Transparent
        lblLicensed.Font = New Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLicensed.ForeColor = Color.FromArgb(CByte(165), CByte(185), CByte(205))
        lblLicensed.Location = New Point(28, 583)
        lblLicensed.Name = "lblLicensed"
        lblLicensed.Size = New Size(302, 21)
        lblLicensed.TabIndex = 12
        lblLicensed.Text = "Licensed to: Global Logistics Solutions Ltd."
        ' 
        ' lblCopyright
        ' 
        lblCopyright.AutoSize = True
        lblCopyright.Font = New Font("Segoe UI", 8F)
        lblCopyright.ForeColor = Color.FromArgb(CByte(165), CByte(185), CByte(205))
        lblCopyright.Location = New Point(416, 583)
        lblCopyright.Name = "lblCopyright"
        lblCopyright.Size = New Size(676, 21)
        lblCopyright.TabIndex = 13
        lblCopyright.Text = "© 2026 Nexus Logistics Software. All rights reserved. Powered by VB.NET Enterprise Framework."
        ' 
        ' tmrLoad
        ' 
        tmrLoad.Enabled = True
        tmrLoad.Interval = 40
        ' 
        ' SplashScreen
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(11), CByte(35), CByte(64))
        ClientSize = New Size(1143, 631)
        Controls.Add(lblCopyright)
        Controls.Add(lblLicensed)
        Controls.Add(lblBadge)
        Controls.Add(lblStatus)
        Controls.Add(lblEdition)
        Controls.Add(lblVersion)
        Controls.Add(piclogo)
        Controls.Add(lblSub2)
        Controls.Add(lblSub1)
        Controls.Add(lblBrand)
        FormBorderStyle = FormBorderStyle.None
        Name = "SplashScreen"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterScreen
        Text = "Inventory warehouse"
        CType(piclogo, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblSub1 As Label
    Friend WithEvents lblSub2 As Label
    Friend WithEvents piclogo As PictureBox
    Friend WithEvents lblVersion As Label
    Friend WithEvents lblEdition As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblBadge As Label
    Friend WithEvents lblLicensed As Label
    Friend WithEvents lblCopyright As Label
    Friend WithEvents tmrLoad As Timer
End Class
