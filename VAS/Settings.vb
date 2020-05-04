Imports System.IO

Public Class Settings

    Sub New(path As String, confidence As Single, ptl As Boolean, _hotkey As Keys())

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        txtTriggerSound.Text = path
        numConfidence.Value = confidence
        chkPTL.Checked = ptl
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        ofd.ShowDialog()
    End Sub

    Private Sub ofd_FileOk(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles ofd.FileOk
        txtTriggerSound.Clear()
        txtTriggerSound.Text = ofd.FileName
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        Dim _keys As Keys() = Nothing
        If Not IsNothing(hkey) Then
            Dim mod1, mod2, mod3 As Integer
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
            _keys = New Keys() {If(mod1 <> 0, mod1, Nothing), If(mod2 <> 0, mod2, Nothing), If(mod3 <> 0, mod3, Nothing), hkey.KeyValue}
        End If

        VAS.AcceptSettings(If(txtTriggerSound.Text <> "", If(File.Exists(txtTriggerSound.Text), txtTriggerSound.Text, ""), ""), chkPTL.CheckState, _keys, numConfidence.Value)
        VAS.Focus()
        Me.Close()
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

    Private Sub chkPTL_CheckedChanged(sender As Object, e As EventArgs) Handles chkPTL.CheckedChanged
        If chkPTL.Checked Then
            btnHotkey.Enabled = True
        Else
            btnHotkey.Enabled = False
        End If
    End Sub
End Class