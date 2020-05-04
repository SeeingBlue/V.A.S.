<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VAS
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(VAS))
        Me.tmrRun = New System.Windows.Forms.Timer(Me.components)
        Me.txtLastSpeech = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblConfidence = New System.Windows.Forms.Label()
        Me.txtTrigger = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuLoadProfile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSaveProfile = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSettings = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStart = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStop = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblStatus = New System.Windows.Forms.ToolStripStatusLabel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lstActions = New System.Windows.Forms.ListBox()
        Me.btnAddAction = New System.Windows.Forms.Button()
        Me.btnRemoveAction = New System.Windows.Forms.Button()
        Me.btnRemoveTarget = New System.Windows.Forms.Button()
        Me.btnAddTarget = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lstTargets = New System.Windows.Forms.ListView()
        Me.colPhrase = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colTarget = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.sfd = New System.Windows.Forms.SaveFileDialog()
        Me.ofd = New System.Windows.Forms.OpenFileDialog()
        Me.NtfyIcon = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.mnuNtfyIcon = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.mnuRestore = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuStartListener = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuStopListener = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuNtfyExit = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.mnuNtfyIcon.SuspendLayout()
        Me.SuspendLayout()
        '
        'tmrRun
        '
        Me.tmrRun.Enabled = True
        '
        'txtLastSpeech
        '
        Me.txtLastSpeech.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtLastSpeech.Location = New System.Drawing.Point(168, 332)
        Me.txtLastSpeech.Name = "txtLastSpeech"
        Me.txtLastSpeech.ReadOnly = True
        Me.txtLastSpeech.Size = New System.Drawing.Size(200, 20)
        Me.txtLastSpeech.TabIndex = 0
        Me.txtLastSpeech.TabStop = False
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(86, 335)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 13)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Last Command:"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(374, 340)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 12)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Confidence:"
        '
        'lblConfidence
        '
        Me.lblConfidence.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblConfidence.AutoSize = True
        Me.lblConfidence.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConfidence.Location = New System.Drawing.Point(425, 340)
        Me.lblConfidence.Name = "lblConfidence"
        Me.lblConfidence.Size = New System.Drawing.Size(48, 12)
        Me.lblConfidence.TabIndex = 4
        Me.lblConfidence.Text = "0.0000000"
        '
        'txtTrigger
        '
        Me.txtTrigger.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTrigger.Location = New System.Drawing.Point(12, 49)
        Me.txtTrigger.Name = "txtTrigger"
        Me.txtTrigger.Size = New System.Drawing.Size(156, 20)
        Me.txtTrigger.TabIndex = 0
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(43, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Trigger:"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem, Me.mnuStart, Me.mnuStop})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(536, 24)
        Me.MenuStrip1.TabIndex = 7
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuLoadProfile, Me.mnuSaveProfile, Me.mnuSettings, Me.ToolStripSeparator1, Me.mnuExit})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "&File"
        '
        'mnuLoadProfile
        '
        Me.mnuLoadProfile.Name = "mnuLoadProfile"
        Me.mnuLoadProfile.Size = New System.Drawing.Size(180, 22)
        Me.mnuLoadProfile.Text = "&Load Profile"
        '
        'mnuSaveProfile
        '
        Me.mnuSaveProfile.Name = "mnuSaveProfile"
        Me.mnuSaveProfile.Size = New System.Drawing.Size(180, 22)
        Me.mnuSaveProfile.Text = "&Save Profile"
        '
        'mnuSettings
        '
        Me.mnuSettings.Name = "mnuSettings"
        Me.mnuSettings.Size = New System.Drawing.Size(180, 22)
        Me.mnuSettings.Text = "S&ettings"
        '
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(177, 6)
        '
        'mnuExit
        '
        Me.mnuExit.Name = "mnuExit"
        Me.mnuExit.Size = New System.Drawing.Size(180, 22)
        Me.mnuExit.Text = "E&xit"
        '
        'mnuStart
        '
        Me.mnuStart.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.mnuStart.Image = CType(resources.GetObject("mnuStart.Image"), System.Drawing.Image)
        Me.mnuStart.Name = "mnuStart"
        Me.mnuStart.Size = New System.Drawing.Size(28, 20)
        '
        'mnuStop
        '
        Me.mnuStop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.mnuStop.Image = CType(resources.GetObject("mnuStop.Image"), System.Drawing.Image)
        Me.mnuStop.Name = "mnuStop"
        Me.mnuStop.Size = New System.Drawing.Size(28, 20)
        Me.mnuStop.Text = "ToolStripMenuItem2"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.lblStatus})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 363)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(536, 22)
        Me.StatusStrip1.TabIndex = 8
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(45, 17)
        Me.ToolStripStatusLabel1.Text = "Status:"
        '
        'lblStatus
        '
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(78, 17)
        Me.lblStatus.Text = "Not Listening"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(9, 85)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(42, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Actions"
        '
        'lstActions
        '
        Me.lstActions.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lstActions.FormattingEnabled = True
        Me.lstActions.Location = New System.Drawing.Point(12, 101)
        Me.lstActions.Name = "lstActions"
        Me.lstActions.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple
        Me.lstActions.Size = New System.Drawing.Size(91, 186)
        Me.lstActions.TabIndex = 11
        Me.lstActions.TabStop = False
        '
        'btnAddAction
        '
        Me.btnAddAction.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAddAction.Location = New System.Drawing.Point(12, 293)
        Me.btnAddAction.Name = "btnAddAction"
        Me.btnAddAction.Size = New System.Drawing.Size(19, 23)
        Me.btnAddAction.TabIndex = 1
        Me.btnAddAction.Text = "+"
        Me.btnAddAction.UseVisualStyleBackColor = True
        '
        'btnRemoveAction
        '
        Me.btnRemoveAction.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnRemoveAction.Location = New System.Drawing.Point(84, 293)
        Me.btnRemoveAction.Name = "btnRemoveAction"
        Me.btnRemoveAction.Size = New System.Drawing.Size(19, 23)
        Me.btnRemoveAction.TabIndex = 3
        Me.btnRemoveAction.Text = "-"
        Me.btnRemoveAction.UseVisualStyleBackColor = True
        '
        'btnRemoveTarget
        '
        Me.btnRemoveTarget.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnRemoveTarget.Location = New System.Drawing.Point(503, 293)
        Me.btnRemoveTarget.Name = "btnRemoveTarget"
        Me.btnRemoveTarget.Size = New System.Drawing.Size(19, 23)
        Me.btnRemoveTarget.TabIndex = 4
        Me.btnRemoveTarget.Text = "-"
        Me.btnRemoveTarget.UseVisualStyleBackColor = True
        '
        'btnAddTarget
        '
        Me.btnAddTarget.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btnAddTarget.Location = New System.Drawing.Point(126, 293)
        Me.btnAddTarget.Name = "btnAddTarget"
        Me.btnAddTarget.Size = New System.Drawing.Size(19, 23)
        Me.btnAddTarget.TabIndex = 2
        Me.btnAddTarget.Text = "+"
        Me.btnAddTarget.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(123, 85)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 13)
        Me.Label4.TabIndex = 16
        Me.Label4.Text = "Targets"
        '
        'lstTargets
        '
        Me.lstTargets.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lstTargets.CheckBoxes = True
        Me.lstTargets.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colPhrase, Me.colTarget})
        Me.lstTargets.FullRowSelect = True
        Me.lstTargets.Location = New System.Drawing.Point(126, 101)
        Me.lstTargets.Name = "lstTargets"
        Me.lstTargets.Size = New System.Drawing.Size(396, 186)
        Me.lstTargets.TabIndex = 20
        Me.lstTargets.TabStop = False
        Me.lstTargets.UseCompatibleStateImageBehavior = False
        Me.lstTargets.View = System.Windows.Forms.View.Details
        '
        'colPhrase
        '
        Me.colPhrase.Text = "Phrase"
        Me.colPhrase.Width = 125
        '
        'colTarget
        '
        Me.colTarget.Text = "Target"
        Me.colTarget.Width = 250
        '
        'sfd
        '
        Me.sfd.Filter = "INI Files|*.ini"
        '
        'ofd
        '
        Me.ofd.Filter = "INI Files|*.ini"
        '
        'NtfyIcon
        '
        Me.NtfyIcon.ContextMenuStrip = Me.mnuNtfyIcon
        Me.NtfyIcon.Icon = CType(resources.GetObject("NtfyIcon.Icon"), System.Drawing.Icon)
        Me.NtfyIcon.Text = "VAS"
        Me.NtfyIcon.Visible = True
        '
        'mnuNtfyIcon
        '
        Me.mnuNtfyIcon.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuRestore, Me.ToolStripSeparator2, Me.mnuStartListener, Me.mnuStopListener, Me.ToolStripSeparator3, Me.mnuNtfyExit})
        Me.mnuNtfyIcon.Name = "mnuNtfyIcon"
        Me.mnuNtfyIcon.Size = New System.Drawing.Size(143, 104)
        '
        'mnuRestore
        '
        Me.mnuRestore.Name = "mnuRestore"
        Me.mnuRestore.Size = New System.Drawing.Size(142, 22)
        Me.mnuRestore.Text = "&Restore"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(139, 6)
        '
        'mnuStartListener
        '
        Me.mnuStartListener.Name = "mnuStartListener"
        Me.mnuStartListener.Size = New System.Drawing.Size(142, 22)
        Me.mnuStartListener.Text = "St&art Listener"
        '
        'mnuStopListener
        '
        Me.mnuStopListener.Name = "mnuStopListener"
        Me.mnuStopListener.Size = New System.Drawing.Size(142, 22)
        Me.mnuStopListener.Text = "St&op Listener"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(139, 6)
        '
        'mnuNtfyExit
        '
        Me.mnuNtfyExit.Name = "mnuNtfyExit"
        Me.mnuNtfyExit.Size = New System.Drawing.Size(142, 22)
        Me.mnuNtfyExit.Text = "E&xit"
        '
        'VAS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(536, 385)
        Me.Controls.Add(Me.lstTargets)
        Me.Controls.Add(Me.btnRemoveTarget)
        Me.Controls.Add(Me.btnAddTarget)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnRemoveAction)
        Me.Controls.Add(Me.btnAddAction)
        Me.Controls.Add(Me.lstActions)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.txtTrigger)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblConfidence)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtLastSpeech)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.MaximizeBox = False
        Me.Name = "VAS"
        Me.Text = "VAS - Voice Activated Shortcuts - Exclusive Beta v1"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.mnuNtfyIcon.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tmrRun As Timer
    Friend WithEvents txtLastSpeech As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblConfidence As Label
    Friend WithEvents txtTrigger As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuExit As ToolStripMenuItem
    Friend WithEvents mnuStart As ToolStripMenuItem
    Friend WithEvents mnuStop As ToolStripMenuItem
    Friend WithEvents mnuSettings As ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents lblStatus As ToolStripStatusLabel
    Friend WithEvents Label5 As Label
    Friend WithEvents lstActions As ListBox
    Friend WithEvents btnAddAction As Button
    Friend WithEvents btnRemoveAction As Button
    Friend WithEvents btnRemoveTarget As Button
    Friend WithEvents btnAddTarget As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents lstTargets As ListView
    Friend WithEvents colPhrase As ColumnHeader
    Friend WithEvents colTarget As ColumnHeader
    Friend WithEvents mnuLoadProfile As ToolStripMenuItem
    Friend WithEvents mnuSaveProfile As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator1 As ToolStripSeparator
    Friend WithEvents sfd As SaveFileDialog
    Friend WithEvents ofd As OpenFileDialog
    Friend WithEvents NtfyIcon As NotifyIcon
    Friend WithEvents mnuNtfyIcon As ContextMenuStrip
    Friend WithEvents mnuRestore As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator2 As ToolStripSeparator
    Friend WithEvents mnuStartListener As ToolStripMenuItem
    Friend WithEvents mnuStopListener As ToolStripMenuItem
    Friend WithEvents ToolStripSeparator3 As ToolStripSeparator
    Friend WithEvents mnuNtfyExit As ToolStripMenuItem
End Class
