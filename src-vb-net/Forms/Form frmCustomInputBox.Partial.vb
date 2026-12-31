Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmCustomInputBox
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private CurrentPos As Short
Private InputMessages(0 To 9) As String
Private InputValues(1 To 8) As String
Private Captions(0 To 9) As String
Private MaxLengthVal(1 To 8) As Short
Private IsExpansion As Boolean
Private NeedsExpansionKey As Boolean

Private Const STEP_WELC = 0
Private Const STEP_NAME = 1
Private Const STEP_PASS = 2
Private Const STEP_PROD = 3
Private Const STEP_KEY1 = 4
Private Const STEP_KEY2 = 5
Private Const STEP_CHAN = 6
Private Const STEP_SERV = 7
Private Const STEP_OWNR = 8
Private Const STEP_DONE = 9

Private Sub Form_Load()
    Dim i As Short

    Me.Icon = frmChat.Icon
    
    InputMessages(STEP_WELC) = "Welcome to StealthBot's Step-By-Step Setup. Click Next to begin. You may click Cancel at any point and no changes will be made."
    InputMessages(STEP_NAME) = "Please enter the username you'd like your bot to use. If it's not already existent, the bot will create it."
    InputMessages(STEP_PASS) = "Enter the password corresponding with the account you just entered."
    InputMessages(STEP_PROD) = "Which game would you like the bot to connect with?"
    InputMessages(STEP_KEY1) = "Please enter a valid CDKey for the game %s."
    InputMessages(STEP_KEY2) = "Please enter a valid CDKey for the %s expansion. (Both a Regular and an Expansion key are required.)"
    InputMessages(STEP_CHAN) = "What channel would you like the bot to use as its home? An empty channel will take you to the server's default when you log on."
    InputMessages(STEP_SERV) = "To which Battle.net gateway will you be connecting? (USEast, USWest, Asia, Europe)"
    InputMessages(STEP_OWNR) = "Enter your main Battle.net account name. This will act as the bot's ""owner"" account -- you can leave it blank." & Global.VbCrLf & Global.VbCrLf & "IMPORTANT: Correct the Owner Name later if the bot sees your account name differently once it has connected -- it must be EXACT and include any @Realm stuff that the bot sees on your name."
    InputMessages(STEP_DONE) = "Congratulations, you're all set up! Enjoy your StealthBot, and remember to visit http://www.stealthbot.net if you have problems."
    
    Captions(STEP_WELC) = "Welcome to StealthBot!"
    Captions(STEP_NAME) = "Set Username"
    Captions(STEP_PASS) = "Set Password"
    Captions(STEP_PROD) = "Game Selection"
    Captions(STEP_KEY1) = "Set CD-Key"
    Captions(STEP_KEY2) = "Set Expansion CD-Key"
    Captions(STEP_CHAN) = "Set Home Channel"
    Captions(STEP_SERV) = "Gateway Selection"
    Captions(STEP_OWNR) = "Set Bot Owner"
    Captions(STEP_DONE) = "Finished!"
    
    MaxLengthVal(STEP_NAME) = 15
    MaxLengthVal(STEP_KEY1) = 60
    MaxLengthVal(STEP_KEY2) = 60
    MaxLengthVal(STEP_CHAN) = 31
    MaxLengthVal(STEP_OWNR) = 30
    
    For i = 1 To 8
        InputValues(i) = Global.VbNullString
    Next i
    
    NeedsExpansionKey = False
    IsExpansion = False
    
    With cboGame
        .Clear
        .AddItem "WarCraft II: Battle.net Edition"
        .AddItem "StarCraft"
        .AddItem "StarCraft: Brood War"
        .AddItem "Diablo II"
        .AddItem "Diablo II: Lord of Destruction"
        .AddItem "WarCraft III"
        .AddItem "WarCraft III: The Frozen Throne"
        .Text = "- choose one -"
        .Visible = False
    End With
    
    With cboServer
        .Clear
        .AddItem "USEast / Azeroth"
        .AddItem "USWest / Lordaeron"
        .AddItem "Europe / Northrend"
        .AddItem "Asia / Kalimdor"
        .AddItem "GoG - Legacy"
        .Text = "- choose one -"
        .Visible = False
    End With
    
    CurrentPos = 0
    ShowCurrentPos
End Sub

Private Sub cmdBack_Click()
    If CurrentPos > STEP_WELC And CurrentPos < STEP_DONE Then InputValues(CurrentPos) = txtInput.Text
    CurrentPos = CurrentPos - 1
    Call ShowCurrentPos(True)
End Sub

Private Sub cmdCancel_Click()
    Unload Me
End Sub

Private Sub cmdNext_Click()
    If CurrentPos < STEP_DONE Then
        If CurrentPos > STEP_WELC And CurrentPos < STEP_DONE Then InputValues(CurrentPos) = txtInput.Text
        CurrentPos = CurrentPos + 1
        ShowCurrentPos
    Else
        If frmChat.SettingsForm Is Nothing Then
            Set frmChat.SettingsForm = New frmSettings
            frmChat.SettingsForm.Show
        End If
        
        With frmChat.SettingsForm
            .ShowPanel spConnectionConfig
            .txtUsername.Text = InputValues(STEP_NAME)
            .txtPassword.Text = InputValues(STEP_PASS)
            
'            .AddItem "(Choose One)"
'            .AddItem "Warcraft II Battle.Net Edition"
'            .AddItem "Starcraft"
'            .AddItem "Starcraft: Brood War"
'            .AddItem "Diablo II"
'            .AddItem "Diablo II: Lord of Destruction"
'            .AddItem "Warcraft III"
'            .AddItem "Warcraft III: The Frozen Throne"
        
            Select Case cboGame.ListIndex
                Case 0
                    .optW2BN.Value = True
                    Call .optW2BN_Click
                Case 1
                    .optSTAR.Value = True
                    Call .optSTAR_Click
                Case 2
                    .optSEXP.Value = True
                    Call .optSEXP_Click
                Case 3
                    .optD2DV.Value = True
                    Call .optD2DV_Click
                Case 4
                    .optD2XP.Value = True
                    Call .optD2XP_Click
                Case 5
                    .optWAR3.Value = True
                    Call .optWAR3_Click
                Case 6
                    .optW3XP.Value = True
                    Call .optW3XP_Click
            End Select
            
            .txtCDKey.Text = InputValues(STEP_KEY1)
            .lblAddCurrentKey_Click
            .txtExpKey.Text = InputValues(STEP_KEY2)
            .txtHomeChan.Text = InputValues(STEP_CHAN)
            .txtOwner.Text = InputValues(STEP_OWNR)
            .cboServer.Text = cboServer.Text
            
            Unload Me
        End With
    End If
End Sub

Private Sub ShowCurrentPos(Optional ByVal GoingBackwards As Boolean = False)
    Dim s As String
    Dim InputPresent As Boolean
    
    'debug.print "CurrentPos: " & CurrentPos
    'debug.print "GoingBackwards: " & GoingBackwards

    If CurrentPos = STEP_KEY2 Then
        If Not NeedsExpansionKey Then
            If GoingBackwards Then
                CurrentPos = STEP_KEY1
            Else
                CurrentPos = STEP_CHAN
            End If
        End If
        
        lblText.Caption = FormatOutput(InputMessages(CurrentPos))
    Else
        lblText.Caption = FormatOutput(InputMessages(CurrentPos))
    End If
    
    Me.Caption = Captions(CurrentPos)
    
    ' textbox visible: all steps except STEP_PROD, STEP_SERV
    txtInput.Visible = (CurrentPos > STEP_WELC And CurrentPos < STEP_DONE And CurrentPos <> STEP_PROD And CurrentPos <> STEP_SERV)
    ' server visible IF STEP_SERV
    cboServer.Visible = (CurrentPos = STEP_SERV)
    ' game visible IF STEP_PROD
    cboGame.Visible = (CurrentPos = STEP_PROD)
    ' back enabled IF > STEP_WELC
    cmdBack.Enabled = (CurrentPos > STEP_WELC)
    ' password char IF STEP_PASS
    txtInput.PasswordChar = IIf(CurrentPos = STEP_PASS, "*", Global.VbNullString)
    
    ' get saved input for this value
    InputPresent = True
    If CurrentPos > STEP_WELC And CurrentPos < STEP_DONE Then
        ' get saved value
        txtInput.Text = InputValues(CurrentPos)
        ' get max length value
        txtInput.MaxLength = MaxLengthVal(CurrentPos)
        ' find "input present" state
        InputPresent = False
        If CurrentPos = STEP_PROD And StrComp(cboGame.Text, "- choose one -", vbBinaryCompare) <> 0 Then
            InputPresent = True
        ElseIf CurrentPos = STEP_SERV And StrComp(cboServer.Text, "- choose one -", vbBinaryCompare) <> 0 Then
            InputPresent = True
        ElseIf LenB(txtInput.Text) > 0 Then
            InputPresent = True
        ElseIf CurrentPos = STEP_CHAN Or CurrentPos = STEP_OWNR Then
            InputPresent = True
        End If
    End If
    ' use "input present" state
    cmdNext.Enabled = InputPresent
    
    ' if STEP_DONE, set special caption for next button
    If CurrentPos = STEP_DONE Then
        cmdNext.Caption = "&Finish!"
    Else
        cmdNext.Caption = ">> &Next"
    End If
    
    ' set focus
    On Error Resume Next
    If txtInput.Visible Then
        txtInput.SetFocus
        txtInput.SelStart = 0
        txtInput.SelLength = Len(txtInput.Text)
    End If
    If cboGame.Visible Then cboGame.SetFocus
    If cboServer.Visible Then cboServer.SetFocus
End Sub

Function FormatOutput(ByVal sIn As String) As String
    FormatOutput = sIn
    If CurrentPos = STEP_KEY1 Then
        If IsExpansion Then
            ' (STEP_KEY1) if IsExpansion, then "%s" is non-expansion name item
            FormatOutput = Replace(sIn, "%s", cboGame.List(cboGame.ListIndex - 1))
        Else
            ' (STEP_KEY1) else "%s" is currently selected name item
            FormatOutput = Replace(sIn, "%s", cboGame.List(cboGame.ListIndex))
        End If
    ElseIf CurrentPos = STEP_KEY2 Then
        If NeedsExpansionKey Then
            ' (STEP_KEY2) if needs expansion key, then "%s" is currently selected name item
            FormatOutput = Replace(sIn, "%s", cboGame.List(cboGame.ListIndex))
        End If
    End If
End Function

Sub cboGame_KeyPress(KeyAscii As Short)
    KeyAscii = 0
End Sub

Sub cboGame_Click()
    ' needs expansion key: D2XP, W3XP
    NeedsExpansionKey = (cboGame.ListIndex = 4 Or cboGame.ListIndex = 6)
    ' is expansion (name of KEY1 is non-expansion game's name): D2XP, W3XP, SEXP
    IsExpansion = (cboGame.ListIndex = 2 Or cboGame.ListIndex = 4 Or cboGame.ListIndex = 6)
    ' enabled: product is not "- choose one -"
    cmdNext.Enabled = (StrComp(cboGame.Text, "- choose one -", vbBinaryCompare) <> 0)
    'debug.print "NeedsExpansionKey is now " & CBool(cboGame.ListIndex = 4 Or cboGame.ListIndex = 6)
End Sub

Sub cboServer_KeyPress(KeyAscii As Short)
    KeyAscii = 0
End Sub

Sub cboServer_Click()
    ' enabled: server is not "- choose one -"
    cmdNext.Enabled = (StrComp(cboServer.Text, "- choose one -", vbBinaryCompare) <> 0)
End Sub

Private Sub txtInput_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Then
        Call cmdNext_Click
        KeyAscii = 0
    ElseIf KeyAscii = vbKeyEscape Then
        Call cmdCancel_Click
    End If
End Sub

Sub txtInput_Change()
    ' enabled: text field has input
    cmdNext.Enabled = (LenB(txtInput.Text) > 0)
    ' always enabled for STEP_CHAN, STEP_OWNR
    If CurrentPos = STEP_CHAN Or CurrentPos = STEP_OWNR Then cmdNext.Enabled = True
End Sub

End Class
End Namespace
