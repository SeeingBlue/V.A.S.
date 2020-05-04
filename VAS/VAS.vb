Imports Microsoft.Speech.Recognition
Imports InputManager
Imports System.Text
Imports System.Globalization
Imports System.ComponentModel
Imports System.IO

Public Class VAS
    Private recognizer As SpeechRecognitionEngine
    Dim setting As Settings
    Dim target As Targets
    Dim trigger As String
    Dim triggerSND As String
    Dim pushtolisten As Boolean
    Dim ptlHotkeys As Keys()
    Dim confidence As Single = 0
    Private targetHotkeys As New Dictionary(Of String, Keys())
    Private VASDataDir As String = FileIO.SpecialDirectories.MyDocuments & "\VoiceActivatedShortcuts\"
    Dim saved As Boolean = True

    Private Sub VAS_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If Directory.Exists(VASDataDir) Then
            If My.Settings.LastProfile <> "" AndAlso File.Exists(My.Settings.LastProfile) Then
                LoadInfo(My.Settings.LastProfile)
            End If
        Else
            Directory.CreateDirectory(VASDataDir)
        End If
    End Sub

    Private Sub VAS_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        Dim result
        If saved = False Then
            result = MsgBox("This profile has not been saved." & vbNewLine & "Do you wish to save now?", MsgBoxStyle.YesNo, "Save Profile")
            If result = MsgBoxResult.Yes Then
                SaveInfo()
            End If
        End If
        result = MsgBox("Close VAS?", MsgBoxStyle.YesNo, "Confirm")
        If result = MsgBoxResult.Yes Then
        Else
            e.Cancel = True
        End If
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs) Handles mnuExit.Click
        Dim result
        If saved = False Then
            result = MsgBox("This profile has not been saved." & vbNewLine & "Do you wish to save now?", MsgBoxStyle.YesNo, "Save Profile")
            If result = MsgBoxResult.Yes Then
                SaveInfo()
            End If
        End If
        result = MsgBox("Close VAS?", MsgBoxStyle.YesNo, "Confirm")
        If result = MsgBoxResult.Yes Then
            End
        End If
    End Sub

#Region "Recognizer"

    Private Sub recognizer_SpeechRecognized(sender As Object, e As SpeechRecognizedEventArgs)
        Console.WriteLine(e.Result.Text)
        txtLastSpeech.Text = e.Result.Text
        lblConfidence.Text = e.Result.Confidence.ToString
        If confidence > 0 AndAlso e.Result.Confidence < confidence Then
            lblStatus.Text = "Listening... Last command did not meet confidence threshold."
            NtfyIcon.Text = "Listening... Confidence Threshold Not Met"
            Exit Sub
        End If
        For Each lvi As ListViewItem In lstTargets.Items
            If e.Result.Text.Contains(lvi.Text) Then
                If lvi.Checked = True Then
                    Select Case lvi.SubItems(2).Text
                        Case 0
                            Process.Start(lvi.SubItems(1).Text)
                        Case 1
                            Keyboard.ShortcutKeys(targetHotkeys.Item(lvi.Text), 100)
                    End Select
                End If
            End If
        Next
    End Sub

    Private Sub recognizer_SpeechDetected(sender As Object, e As SpeechDetectedEventArgs)
        If triggerSND <> "" AndAlso System.IO.File.Exists(triggerSND) Then
            My.Computer.Audio.Play(triggerSND)
        End If
    End Sub

#End Region

#Region "Starting & Stopping"

    Private Sub mnuStart_Click(sender As Object, e As EventArgs) Handles mnuStart.Click
        If txtTrigger.Text <> "" And lstActions.Items.Count <> 0 And lstTargets.Items.Count <> 0 Then
            vActivate()
        Else
            MsgBox("You must set a Trigger word first.")
        End If
    End Sub

    Private Sub mnuStop_Click(sender As Object, e As EventArgs) Handles mnuStop.Click
        vDeactivate()
    End Sub

    Private Sub vActivate()
        recognizer = New SpeechRecognitionEngine(New System.Globalization.CultureInfo((CultureInfo.CurrentCulture.Name)))

        Dim action As New Choices
        For Each act In lstActions.Items
            action.Add(act)
        Next

        Dim target As New Choices
        For Each t As ListViewItem In lstTargets.Items
            If t.Checked Then target.Add(t.Text)
        Next

        Dim activation As GrammarBuilder = New GrammarBuilder(trigger)
        activation.Append(action)
        activation.Append(target)

        Dim activationGrammar As Grammar = New Grammar(activation)
        recognizer.LoadGrammarAsync(activationGrammar)
        AddHandler recognizer.SpeechRecognized, AddressOf recognizer_SpeechRecognized
        AddHandler recognizer.SpeechDetected, AddressOf recognizer_SpeechDetected

        recognizer.SetInputToDefaultAudioDevice()
        recognizer.RecognizeAsync(RecognizeMode.Multiple)

        txtTrigger.ReadOnly = True
        btnAddAction.Enabled = False
        btnRemoveAction.Enabled = False
        btnAddTarget.Enabled = False
        btnRemoveTarget.Enabled = False
        lstTargets.Enabled = False
        lstActions.Enabled = False
        lblStatus.Text = "Listening..."
        NtfyIcon.Text = "VAS - Listening..."


    End Sub

    Private Sub vDeactivate()
        If IsNothing(recognizer) Then Exit Sub
        recognizer.RecognizeAsyncStop()
        recognizer.UnloadAllGrammars()

        txtTrigger.ReadOnly = False
        btnAddAction.Enabled = True
        btnRemoveAction.Enabled = True
        btnAddTarget.Enabled = True
        btnRemoveTarget.Enabled = True
        lstTargets.Enabled = True
        lstActions.Enabled = True
        lblStatus.Text = "Not Listening"
        NtfyIcon.Text = "VAS - Not Listening"

    End Sub

#End Region

#Region "Add/Remove/Edit Actions, Targets, Settings"

    Private Sub mnuSettings_Click(sender As Object, e As EventArgs) Handles mnuSettings.Click
        If IsNothing(setting) OrElse setting.IsDisposed Then
            setting = New Settings(triggerSND, confidence, pushtolisten, ptlHotkeys)
        End If

        setting.Show()
        setting.Focus()
    End Sub

    Private Sub btnAddAction_Click(sender As Object, e As EventArgs) Handles btnAddAction.Click
        Dim action As String
        action = InputBox("Add an action word or phrase." & vbNewLine & "Example: Open, Launch, Activate, Exit, Close, Turn On", "Add Action")
        If action <> "" Then
            If Not lstActions.Items.Contains(action) Then lstActions.Items.Add(action)
        End If
        saved = False
    End Sub

    Private Sub btnRemoveAction_Click(sender As Object, e As EventArgs) Handles btnRemoveAction.Click
        Dim delList As New List(Of String)
        For Each i In lstActions.SelectedItems
            delList.Add(i)
        Next
        For Each i In delList
            lstActions.Items.Remove(i)
        Next
        saved = False
    End Sub

    Private Sub btnRemoveTarget_Click(sender As Object, e As EventArgs) Handles btnRemoveTarget.Click
        Dim delList As New List(Of ListViewItem)
        For Each i In lstTargets.SelectedItems
            delList.Add(i)
        Next
        For Each i In delList
            lstTargets.Items.Remove(i)
            targetHotkeys.Remove(i.Text)
        Next
        saved = False
    End Sub

    Private Sub btnAddTarget_Click(sender As Object, e As EventArgs) Handles btnAddTarget.Click
        Dim targetwords As String = InputBox("Add a target word or phrase" & vbNewLine & "Example: Lights, Landing Gear, Fire Missile, Netflix, Google", "Add Target")
        If targetwords <> "" Then
            'Dim lvi As New ListViewItem
            'lvi.Text = targetwords
            If IsNothing(target) OrElse target.IsDisposed Then
                target = New Targets(targetwords)
                target.Show()
                target.Focus()
            End If
        End If
    End Sub

    Private Sub lstTargets_DoubleClick(sender As Object, e As EventArgs) Handles lstTargets.DoubleClick
        'Add Target editting here
        'Dim lvi As ListViewItem
        'lvi = lstTargets.FocusedItem
        'Dim targetwords As String = InputBox("Add a target word or phrase" & vbNewLine & "Example: Lights, Landing Gear, Fire Missile, Netflix, Google", "Add Target", lvi.Text)
        'If targetwords <> "" Then
        '    'Dim lvi As New ListViewItem
        '    'lvi.Text = targetwords
        '    If IsNothing(target) OrElse target.IsDisposed Then
        '        target = New Targets(targetwords)
        '        target.Show()
        '        target.Focus()
        '    End If
        'End If
    End Sub

    Private Sub lstActions_DoubleClick(sender As Object, e As EventArgs) Handles lstActions.DoubleClick
        'Add Action editting here
        Dim listitem = lstActions.SelectedItem
        Dim action As String
        action = InputBox("Add an action word or phrase." & vbNewLine & "Example: Open, Launch, Activate, Exit, Close, Turn On", "Add Action", listitem.ToString)
        If action <> "" Then
            lstActions.Items.Remove(listitem)
            lstActions.Items.Add(action)
        End If
        saved = False
    End Sub

#End Region

#Region "Saving & Loading"

    Private Sub LoadInfo()
        If saved = False Then
            Dim result = MsgBox("This profile has not been saved." & vbNewLine & "Do you wish to save now?", MsgBoxStyle.YesNo, "Save Profile")
            If result = MsgBoxResult.Yes Then
                SaveInfo()
            End If
        End If
        Dim filepath As String
        ofd.InitialDirectory = VASDataDir
        ofd.ShowDialog()
        filepath = ofd.FileName
        If filepath <> "" Then
            vDeactivate()
            trigger = ""
            txtTrigger.Clear()
            lstActions.Items.Clear()
            triggerSND = ""
            targetHotkeys.Clear()
            lstTargets.Items.Clear()
            LoadInfo(filepath)
            saved = True
        End If
    End Sub

    Private Sub LoadInfo(filepath As String)
        Using r As New StreamReader(filepath)
            Dim line As String
            Do While r.Peek <> -1
                line = r.ReadLine
                Select Case line.Split("=")(0)
                    Case "Trigger"
                        txtTrigger.Text = line.Split("=")(1)
                    Case "Actions"
                        Dim action = line.Split("=")(1).Split("+")
                        For Each a In action
                            lstActions.Items.Add(a)
                        Next
                    Case "SndPath"
                        triggerSND = line.Split("=")(1)
                    Case "Confidence"
                        confidence = line.Split("=")(1)
                    Case "Target"
                        Dim target = line.Split("=")
                        Dim lviparts = target(1).Split(";")
                        Dim lvi As New ListViewItem
                        lvi.Text = lviparts(0)
                        lvi.SubItems.Add(lviparts(1))
                        lvi.SubItems.Add(lviparts(2))

                        Dim keyCombo As Keys() = Nothing
                        Select Case lviparts(2)
                            Case 0 'Comand, File, or URL
                                lvi.Checked = lviparts(3)
                                SetTarget(lvi)
                            Case 1 'Hotkey
                                lvi.Checked = lviparts(4)
                                Dim _keys = lviparts(3).Split("+")
                                Select Case _keys.Count
                                    Case 1
                                        keyCombo = New Keys() {If(IsNothing(_keys(0)), Nothing, _keys(0))}

                                    Case 2
                                        keyCombo = New Keys() {If(IsNothing(_keys(0)), Nothing, _keys(0)), If(IsNothing(_keys(1)), Nothing, _keys(1))}

                                    Case 3
                                        keyCombo = New Keys() {If(IsNothing(_keys(0)), Nothing, _keys(0)), If(IsNothing(_keys(1)), Nothing, _keys(1)), If(IsNothing(_keys(2)), Nothing, _keys(2))}

                                    Case 4
                                        keyCombo = New Keys() {If(IsNothing(_keys(0)), Nothing, _keys(0)), If(IsNothing(_keys(1)), Nothing, _keys(1)), If(IsNothing(_keys(2)), Nothing, _keys(2)), If(IsNothing(_keys(3)), Nothing, _keys(3))}

                                    Case 5
                                        keyCombo = New Keys() {If(IsNothing(_keys(0)), Nothing, _keys(0)), If(IsNothing(_keys(1)), Nothing, _keys(1)), If(IsNothing(_keys(2)), Nothing, _keys(2)), If(IsNothing(_keys(3)), Nothing, _keys(3)), If(IsNothing(_keys(4)), Nothing, _keys(4))}

                                End Select
                                SetTarget(lvi, keyCombo)
                        End Select
                End Select
            Loop
        End Using
        My.Settings.LastProfile = filepath
        My.Settings.Save()
    End Sub

    Private Sub SaveInfo()
        Dim filepath As String
        sfd.InitialDirectory = VASDataDir
        sfd.ShowDialog()
        filepath = sfd.FileName
        Using w As New StreamWriter(filepath, False)
            w.WriteLine("Trigger=" & trigger)
            Dim sb As New StringBuilder
            Dim delimiter = ""
            For Each action In lstActions.Items
                sb.Append(delimiter)
                sb.Append(action.ToString)
                delimiter = "+"
            Next
            w.WriteLine("Actions=" & sb.ToString)
            sb.Clear()
            delimiter = ""
            w.WriteLine("Confidence=" & confidence)
            w.WriteLine("SndPath=" & triggerSND)
            'LVI format = Text, Command/URL/Keys, Type
            For Each lvi As ListViewItem In lstTargets.Items
                Select Case lvi.SubItems(2).Text
                    Case 0
                        w.WriteLine("Target=" & lvi.Text & ";" & lvi.SubItems(1).Text & ";" & lvi.SubItems(2).Text & ";" & lvi.Checked)
                    Case 1
                        For Each k In targetHotkeys.Item(lvi.Text)
                            If k = 0 Then Continue For
                            sb.Append(delimiter)
                            sb.Append(k)
                            delimiter = "+"
                        Next
                        w.WriteLine("Target=" & lvi.Text & ";" & lvi.SubItems(1).Text & ";" & lvi.SubItems(2).Text & ";" & sb.ToString & ";" & lvi.Checked)
                End Select
            Next
        End Using
        saved = True
        My.Settings.LastProfile = filepath
        My.Settings.Save()
    End Sub

    Private Sub mnuSaveProfile_Click(sender As Object, e As EventArgs) Handles mnuSaveProfile.Click
        SaveInfo()
    End Sub

    Private Sub mnuLoadProfile_Click(sender As Object, e As EventArgs) Handles mnuLoadProfile.Click
        LoadInfo()
    End Sub

#End Region

#Region "Setting Trigger, Targets, & Settings"

    Private Sub txtTrigger_TextChanged(sender As Object, e As EventArgs) Handles txtTrigger.TextChanged
        trigger = txtTrigger.Text
        saved = False
    End Sub

    Public Sub SetTarget(lvi As ListViewItem, Optional _keys As Keys() = Nothing)
        Dim duplvi As ListViewItem = Nothing
        For Each _lvi As ListViewItem In lstTargets.Items
            If _lvi.Text = lvi.Text Then duplvi = _lvi
        Next
        If Not IsNothing(duplvi) Then lstTargets.Items.Remove(duplvi)
        lstTargets.Items.Add(lvi)
        If Not IsNothing(_keys) Then
            If targetHotkeys.ContainsKey(lvi.Text) Then targetHotkeys.Remove(lvi.Text)
            targetHotkeys.Add(lvi.Text, _keys)
        End If
        saved = False
    End Sub

    Public Sub AcceptSettings(sndpath As String, ptl As Boolean, _hotkey As Keys(), _conf As Single)
        triggerSND = sndpath
        pushtolisten = ptl
        ptlHotkeys = _hotkey
        confidence = _conf

        If ptl = True AndAlso Not IsNothing(ptlHotkeys) Then

        Else

        End If

        saved = False
    End Sub

#End Region

#Region "Notify Icon"

    Private Sub VAS_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        If Me.WindowState = FormWindowState.Minimized Then
            NtfyIcon.Visible = True
            ShowInTaskbar = False
        End If
    End Sub

    Private Sub NtfyIcon_DoubleClick(sender As Object, e As EventArgs) Handles NtfyIcon.DoubleClick
        Me.WindowState = FormWindowState.Normal
        NtfyIcon.Visible = False
        ShowInTaskbar = True
    End Sub

    Private Sub mnuRestore_Click(sender As Object, e As EventArgs) Handles mnuRestore.Click
        Me.WindowState = FormWindowState.Normal
        NtfyIcon.Visible = False
        ShowInTaskbar = True
    End Sub

    Private Sub mnuStartListener_Click(sender As Object, e As EventArgs) Handles mnuStartListener.Click
        mnuStart.PerformClick()
    End Sub

    Private Sub mnuStopListener_Click(sender As Object, e As EventArgs) Handles mnuStopListener.Click
        mnuStop.PerformClick()
    End Sub

    Private Sub mnuNtfyExit_Click(sender As Object, e As EventArgs) Handles mnuNtfyExit.Click
        mnuExit.PerformClick()
    End Sub

#End Region

End Class
