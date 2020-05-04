<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Settings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Settings))
        Me.btnApply = New System.Windows.Forms.Button()
        Me.txtTriggerSound = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.ofd = New System.Windows.Forms.OpenFileDialog()
        Me.chkPTL = New System.Windows.Forms.CheckBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.numConfidence = New System.Windows.Forms.NumericUpDown()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblHotkey = New System.Windows.Forms.Label()
        Me.btnHotkey = New System.Windows.Forms.Button()
        CType(Me.numConfidence, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnApply
        '
        Me.btnApply.Location = New System.Drawing.Point(395, 93)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(75, 23)
        Me.btnApply.TabIndex = 1
        Me.btnApply.Text = "Apply"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        'txtTriggerSound
        '
        Me.txtTriggerSound.Location = New System.Drawing.Point(15, 34)
        Me.txtTriggerSound.Name = "txtTriggerSound"
        Me.txtTriggerSound.ReadOnly = True
        Me.txtTriggerSound.Size = New System.Drawing.Size(455, 20)
        Me.txtTriggerSound.TabIndex = 7
        Me.txtTriggerSound.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 18)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(125, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Trigger Sound (wav only)"
        '
        'btnBrowse
        '
        Me.btnBrowse.Location = New System.Drawing.Point(395, 60)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(75, 23)
        Me.btnBrowse.TabIndex = 0
        Me.btnBrowse.Text = "Browse"
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'ofd
        '
        Me.ofd.Filter = "WAV files|*.wav"
        '
        'chkPTL
        '
        Me.chkPTL.AutoSize = True
        Me.chkPTL.Enabled = False
        Me.chkPTL.Location = New System.Drawing.Point(15, 220)
        Me.chkPTL.Name = "chkPTL"
        Me.chkPTL.Size = New System.Drawing.Size(97, 17)
        Me.chkPTL.TabIndex = 10
        Me.chkPTL.Text = "Push To Listen"
        Me.chkPTL.UseVisualStyleBackColor = True
        Me.chkPTL.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(12, 80)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(114, 13)
        Me.Label6.TabIndex = 24
        Me.Label6.Text = "Confidence Threshold:"
        '
        'numConfidence
        '
        Me.numConfidence.DecimalPlaces = 7
        Me.numConfidence.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numConfidence.Location = New System.Drawing.Point(15, 96)
        Me.numConfidence.Name = "numConfidence"
        Me.numConfidence.Size = New System.Drawing.Size(111, 20)
        Me.numConfidence.TabIndex = 25
        '
        'btnClear
        '
        Me.btnClear.Enabled = False
        Me.btnClear.Location = New System.Drawing.Point(250, 243)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 27
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Visible = False
        '
        'lblHotkey
        '
        Me.lblHotkey.AutoSize = True
        Me.lblHotkey.Enabled = False
        Me.lblHotkey.Location = New System.Drawing.Point(98, 248)
        Me.lblHotkey.Name = "lblHotkey"
        Me.lblHotkey.Size = New System.Drawing.Size(104, 13)
        Me.lblHotkey.TabIndex = 28
        Me.lblHotkey.Text = "No Hotkey Assigned"
        Me.lblHotkey.Visible = False
        '
        'btnHotkey
        '
        Me.btnHotkey.Enabled = False
        Me.btnHotkey.Location = New System.Drawing.Point(15, 243)
        Me.btnHotkey.Name = "btnHotkey"
        Me.btnHotkey.Size = New System.Drawing.Size(75, 23)
        Me.btnHotkey.TabIndex = 26
        Me.btnHotkey.Text = "Set Hotkey"
        Me.btnHotkey.UseVisualStyleBackColor = True
        Me.btnHotkey.Visible = False
        '
        'Settings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(482, 129)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.lblHotkey)
        Me.Controls.Add(Me.btnHotkey)
        Me.Controls.Add(Me.numConfidence)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.chkPTL)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtTriggerSound)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnApply)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Settings"
        Me.Text = "Settings"
        CType(Me.numConfidence, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnApply As Button
    Friend WithEvents txtTriggerSound As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents btnBrowse As Button
    Friend WithEvents ofd As OpenFileDialog
    Friend WithEvents chkPTL As CheckBox
    Friend WithEvents Label6 As Label
    Friend WithEvents numConfidence As NumericUpDown
    Friend WithEvents btnClear As Button
    Friend WithEvents lblHotkey As Label
    Friend WithEvents btnHotkey As Button
End Class
