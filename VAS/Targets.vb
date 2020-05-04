Imports InputManager

Public Class Targets
    Private lvi As ListViewItem
    Sub New(targetwords As String)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        lvi = New ListViewItem
        lvi.Text = targetwords
    End Sub

    Sub New(_lvi As ListViewItem)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        lvi = _lvi
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        'LVI format = Text, Command/URL/Keys, Type, keystring
        If rdoCommand.Checked Then
            If txtCommand.Text <> "" Then
                lvi.SubItems.Add(txtCommand.Text)
                lvi.SubItems.Add(0)
                lvi.Checked = True
                VAS.SetTarget(lvi)
                Me.Close()
            End If
        ElseIf rdoLaunchFile.Checked Then
            If txtLaunchFile.Text <> "" AndAlso IO.File.Exists(txtLaunchFile.Text) Then
                lvi.SubItems.Add(txtLaunchFile.Text)
                lvi.SubItems.Add(0)
                lvi.Checked = True
                VAS.SetTarget(lvi)
                Me.Close()
            Else
                MsgBox("Empty Path or Missing File", MsgBoxStyle.OkOnly, "Error")
            End If
        ElseIf rdoURL.Checked Then
            If txtURL.Text <> "" AndAlso ValidateUrl(txtURL.Text) Then
                lvi.SubItems.Add(txtURL.Text)
                lvi.SubItems.Add(0)
                lvi.Checked = True
                VAS.SetTarget(lvi)
                Me.Close()
            Else
                MsgBox("Empty or Invalid URL", MsgBoxStyle.OkOnly, "Error")
            End If
        ElseIf rdoHotkey.Checked Then
            If Not IsNothing(hkey) Then
                Dim keystring As String = ""
                Dim mod1, mod2, mod3 As Integer
                Dim delimiter = ""
                If hkey.Shift = True Then
                    'keystring += delimiter
                    mod1 = 16
                    'delimiter = "+"
                End If
                If hkey.Control = True Then
                    'keystring += delimiter
                    mod2 = 17
                    'delimiter = "+"
                End If
                If hkey.Alt = True Then
                    'keystring += delimiter
                    mod3 = 18
                    'delimiter = "+"
                End If
                lvi.SubItems.Add(If(mod1 <> 0, "Shift+", Nothing) & If(mod2 <> 0, "Ctrl+", Nothing) & If(mod3 <> 0, "Alt+", Nothing) & hkey.KeyCode.ToString)
                lvi.SubItems.Add(1)
                'keystring = If(mod1 <> 0, mod1 & "+", Nothing) & If(mod2 <> 0, mod2 & "+", Nothing) & If(mod3 <> 0, mod3 & "+", Nothing) & hkey.KeyValue
                'lvi.SubItems.Add(keystring)
                Dim _keys As Keys() = New Keys() {If(mod1 <> 0, mod1, Nothing), If(mod2 <> 0, mod2, Nothing), If(mod3 <> 0, mod3, Nothing), hkey.KeyValue}
                lvi.Checked = True
                VAS.SetTarget(lvi, _keys)
                Me.Close()
            End If
        Else
            MsgBox("How did you manage this?", MsgBoxStyle.OkOnly, "Error")
        End If
    End Sub

    Private Function ValidateUrl(ByVal url As String) As Boolean
        Dim validatedUri As Uri = Nothing

        If Uri.TryCreate(url, UriKind.Absolute, validatedUri) Then
            Return (validatedUri.Scheme = Uri.UriSchemeHttp OrElse validatedUri.Scheme = Uri.UriSchemeHttps)
        End If

        Return False
    End Function

    Private Sub rdoCommand_CheckedChanged(sender As Object, e As EventArgs) Handles rdoCommand.CheckedChanged
        If rdoCommand.Checked Then
            txtCommand.Enabled = True
        Else
            txtCommand.Enabled = False
        End If
    End Sub

    Private Sub rdoURL_CheckedChanged(sender As Object, e As EventArgs) Handles rdoURL.CheckedChanged
        If rdoURL.Checked Then
            txtURL.Enabled = True
        Else
            txtURL.Enabled = False
        End If
    End Sub

    Private Sub rdoLaunchFile_CheckedChanged(sender As Object, e As EventArgs) Handles rdoLaunchFile.CheckedChanged
        If rdoLaunchFile.Checked Then
            txtLaunchFile.Enabled = True
        Else
            txtLaunchFile.Enabled = False
        End If
    End Sub

    Private Sub rdoHotkey_CheckedChanged(sender As Object, e As EventArgs) Handles rdoHotkey.CheckedChanged
        If rdoHotkey.Checked Then
            btnHotkey.Enabled = True
        Else
            btnHotkey.Enabled = False
        End If
    End Sub

    Private Sub btnHotkey_Click(sender As Object, e As EventArgs) Handles btnHotkey.Click
        Me.KeyPreview = True
        lblHotkey.Text = "Waiting..."
    End Sub

    Dim delimiter As String = ""
    Dim hkey As KeyEventArgs
    Private Sub Keyboard_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown

        If lblHotkey.Text = "Waiting..." Then lblHotkey.Text = ""
        lblHotkey.Text += delimiter & e.KeyCode.ToString
        hkey = e
        delimiter = "+"
    End Sub

    Private Sub Keyboard_KeyUp(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyUp
        Me.KeyPreview = False
        delimiter = ""
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lblHotkey.Text = "No Hotkey Assigned"
        hkey = Nothing
    End Sub

    Private Sub ofd_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ofd.FileOk
        If ofd.FileName <> "" Then txtLaunchFile.Text = ofd.FileName
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        ofd.ShowDialog()
    End Sub
End Class