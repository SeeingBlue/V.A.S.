<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Targets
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Targets))
        Me.cboMod1 = New System.Windows.Forms.ComboBox()
        Me.rdoHotkey = New System.Windows.Forms.RadioButton()
        Me.rdoCommand = New System.Windows.Forms.RadioButton()
        Me.cboKey = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtCommand = New System.Windows.Forms.TextBox()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.cboMod2 = New System.Windows.Forms.ComboBox()
        Me.cboMod3 = New System.Windows.Forms.ComboBox()
        Me.btnHotkey = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblHotkey = New System.Windows.Forms.Label()
        Me.txtLaunchFile = New System.Windows.Forms.TextBox()
        Me.rdoLaunchFile = New System.Windows.Forms.RadioButton()
        Me.txtURL = New System.Windows.Forms.TextBox()
        Me.rdoURL = New System.Windows.Forms.RadioButton()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.ofd = New System.Windows.Forms.OpenFileDialog()
        Me.SuspendLayout()
        '
        'cboMod1
        '
        Me.cboMod1.FormattingEnabled = True
        Me.cboMod1.Items.AddRange(New Object() {"L SHIFT", "L CTRL", "L ALT", "R SHIFT", "R CTRL", "R ALT"})
        Me.cboMod1.Location = New System.Drawing.Point(12, 333)
        Me.cboMod1.Name = "cboMod1"
        Me.cboMod1.Size = New System.Drawing.Size(121, 21)
        Me.cboMod1.TabIndex = 0
        Me.cboMod1.Visible = False
        '
        'rdoHotkey
        '
        Me.rdoHotkey.AutoSize = True
        Me.rdoHotkey.Location = New System.Drawing.Point(12, 195)
        Me.rdoHotkey.Name = "rdoHotkey"
        Me.rdoHotkey.Size = New System.Drawing.Size(59, 17)
        Me.rdoHotkey.TabIndex = 6
        Me.rdoHotkey.TabStop = True
        Me.rdoHotkey.Text = "Hotkey"
        Me.rdoHotkey.UseVisualStyleBackColor = True
        '
        'rdoCommand
        '
        Me.rdoCommand.AutoSize = True
        Me.rdoCommand.Checked = True
        Me.rdoCommand.Location = New System.Drawing.Point(12, 12)
        Me.rdoCommand.Name = "rdoCommand"
        Me.rdoCommand.Size = New System.Drawing.Size(119, 17)
        Me.rdoCommand.TabIndex = 0
        Me.rdoCommand.TabStop = True
        Me.rdoCommand.Text = "Windows Command"
        Me.rdoCommand.UseVisualStyleBackColor = True
        '
        'cboKey
        '
        Me.cboKey.FormattingEnabled = True
        Me.cboKey.Items.AddRange(New Object() {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "X", "Y", "Z", "`", "-", "=", "[", "]", "\", ";", "'", ",", ".", "/", "INSERT", "HOME", "DELETE", "END", "PAGE UP", "PAGE DOWN", "UP ARROW", "DOWN ARROW", "LEFT ARROW", "RIGHT ARROW", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12", "PRINT SCRN", "SCROLL LOCK", "PAUSE", "NUM LOCK"})
        Me.cboKey.Location = New System.Drawing.Point(450, 333)
        Me.cboKey.Name = "cboKey"
        Me.cboKey.Size = New System.Drawing.Size(121, 21)
        Me.cboKey.TabIndex = 5
        Me.cboKey.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(139, 336)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(13, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "+"
        Me.Label1.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(285, 336)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(13, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "+"
        Me.Label2.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(431, 336)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(13, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "+"
        Me.Label3.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(447, 317)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(25, 13)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "Key"
        Me.Label4.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(301, 317)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(53, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Modifier 3"
        Me.Label5.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(155, 317)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 13)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Modifier 2"
        Me.Label6.Visible = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(9, 317)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(53, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Modifier 1"
        Me.Label7.Visible = False
        '
        'txtCommand
        '
        Me.txtCommand.Location = New System.Drawing.Point(12, 35)
        Me.txtCommand.Name = "txtCommand"
        Me.txtCommand.Size = New System.Drawing.Size(664, 20)
        Me.txtCommand.TabIndex = 1
        '
        'btnApply
        '
        Me.btnApply.Location = New System.Drawing.Point(610, 230)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(75, 23)
        Me.btnApply.TabIndex = 9
        Me.btnApply.Text = "Apply"
        Me.btnApply.UseVisualStyleBackColor = True
        '
        'cboMod2
        '
        Me.cboMod2.FormattingEnabled = True
        Me.cboMod2.Items.AddRange(New Object() {"L SHIFT", "L CTRL", "L ALT", "R SHIFT", "R CTRL", "R ALT"})
        Me.cboMod2.Location = New System.Drawing.Point(158, 333)
        Me.cboMod2.Name = "cboMod2"
        Me.cboMod2.Size = New System.Drawing.Size(121, 21)
        Me.cboMod2.TabIndex = 15
        Me.cboMod2.Visible = False
        '
        'cboMod3
        '
        Me.cboMod3.FormattingEnabled = True
        Me.cboMod3.Items.AddRange(New Object() {"L SHIFT", "L CTRL", "L ALT", "R SHIFT", "R CTRL", "R ALT"})
        Me.cboMod3.Location = New System.Drawing.Point(304, 333)
        Me.cboMod3.Name = "cboMod3"
        Me.cboMod3.Size = New System.Drawing.Size(121, 21)
        Me.cboMod3.TabIndex = 16
        Me.cboMod3.Visible = False
        '
        'btnHotkey
        '
        Me.btnHotkey.Enabled = False
        Me.btnHotkey.Location = New System.Drawing.Point(86, 192)
        Me.btnHotkey.Name = "btnHotkey"
        Me.btnHotkey.Size = New System.Drawing.Size(75, 23)
        Me.btnHotkey.TabIndex = 7
        Me.btnHotkey.Text = "Set Hotkey"
        Me.btnHotkey.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(321, 192)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 8
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'lblHotkey
        '
        Me.lblHotkey.AutoSize = True
        Me.lblHotkey.Location = New System.Drawing.Point(169, 197)
        Me.lblHotkey.Name = "lblHotkey"
        Me.lblHotkey.Size = New System.Drawing.Size(104, 13)
        Me.lblHotkey.TabIndex = 19
        Me.lblHotkey.Text = "No Hotkey Assigned"
        '
        'txtLaunchFile
        '
        Me.txtLaunchFile.Location = New System.Drawing.Point(12, 94)
        Me.txtLaunchFile.Name = "txtLaunchFile"
        Me.txtLaunchFile.ReadOnly = True
        Me.txtLaunchFile.Size = New System.Drawing.Size(583, 20)
        Me.txtLaunchFile.TabIndex = 21
        Me.txtLaunchFile.TabStop = False
        '
        'rdoLaunchFile
        '
        Me.rdoLaunchFile.AutoSize = True
        Me.rdoLaunchFile.Location = New System.Drawing.Point(12, 71)
        Me.rdoLaunchFile.Name = "rdoLaunchFile"
        Me.rdoLaunchFile.Size = New System.Drawing.Size(80, 17)
        Me.rdoLaunchFile.TabIndex = 2
        Me.rdoLaunchFile.TabStop = True
        Me.rdoLaunchFile.Text = "Launch File"
        Me.rdoLaunchFile.UseVisualStyleBackColor = True
        '
        'txtURL
        '
        Me.txtURL.Enabled = False
        Me.txtURL.Location = New System.Drawing.Point(12, 153)
        Me.txtURL.Name = "txtURL"
        Me.txtURL.Size = New System.Drawing.Size(664, 20)
        Me.txtURL.TabIndex = 5
        '
        'rdoURL
        '
        Me.rdoURL.AutoSize = True
        Me.rdoURL.Location = New System.Drawing.Point(12, 130)
        Me.rdoURL.Name = "rdoURL"
        Me.rdoURL.Size = New System.Drawing.Size(47, 17)
        Me.rdoURL.TabIndex = 4
        Me.rdoURL.TabStop = True
        Me.rdoURL.Text = "URL"
        Me.rdoURL.UseVisualStyleBackColor = True
        '
        'btnBrowse
        '
        Me.btnBrowse.Location = New System.Drawing.Point(601, 92)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(75, 23)
        Me.btnBrowse.TabIndex = 3
        Me.btnBrowse.Text = "Browse"
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'ofd
        '
        Me.ofd.FileName = "OpenFileDialog1"
        '
        'Targets
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(703, 266)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtURL)
        Me.Controls.Add(Me.rdoURL)
        Me.Controls.Add(Me.txtLaunchFile)
        Me.Controls.Add(Me.rdoLaunchFile)
        Me.Controls.Add(Me.lblHotkey)
        Me.Controls.Add(Me.btnHotkey)
        Me.Controls.Add(Me.cboMod3)
        Me.Controls.Add(Me.cboMod2)
        Me.Controls.Add(Me.btnApply)
        Me.Controls.Add(Me.txtCommand)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cboKey)
        Me.Controls.Add(Me.rdoCommand)
        Me.Controls.Add(Me.rdoHotkey)
        Me.Controls.Add(Me.cboMod1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Targets"
        Me.Text = "Add Target"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cboMod1 As ComboBox
    Friend WithEvents rdoHotkey As RadioButton
    Friend WithEvents rdoCommand As RadioButton
    Friend WithEvents cboKey As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtCommand As TextBox
    Friend WithEvents btnApply As Button
    Friend WithEvents cboMod2 As ComboBox
    Friend WithEvents cboMod3 As ComboBox
    Friend WithEvents btnHotkey As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lblHotkey As Label
    Friend WithEvents txtLaunchFile As TextBox
    Friend WithEvents rdoLaunchFile As RadioButton
    Friend WithEvents txtURL As TextBox
    Friend WithEvents rdoURL As RadioButton
    Friend WithEvents btnBrowse As Button
    Friend WithEvents ofd As OpenFileDialog
End Class
