Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmRealm
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private m_Unload_SuccessfulLogin As Boolean
' ticks until auto choose
Private m_Ticks As Integer
' current auto choose target
Private m_Choice As Short
' are we on expansion?
Private m_IsExpansion As Boolean
' save selected item for refreshes and menu clicking
Private m_Selection As Short
' save new character name so m_Selection gets set to the new character we just created
Private m_NewCharacterName As String

'Private Const WM_NCDESTROY = &H82

'    Unknown& = &H0
'    Amazon& = &H1
'    Sorceress& = &H2
'    Necromancer& = &H3
'    Paladin& = &H4
'    Barbarian& = &H5
'    Druid& = &H6
'    Assassin& = &H7

Private Sub Form_Load()
    Dim i As Short

    Me.Icon = frmChat.Icon

    ' must have a MCPHandler
    If ds.MCPHandler Is Nothing Then
        Set ds.MCPHandler = New clsMCPHandler
        ds.MCPHandler.IsRealmError = True
        Unload Me
    End If

    ' must be on D2
    If (BotVars.Product <> "PX2D" And BotVars.Product <> "VD2D") Then
        ds.MCPHandler.IsRealmError = True
        Unload Me
    End If

    ' store if expansion
    m_IsExpansion = (BotVars.Product = "PX2D")

    ' this is for deciding whether to enter chat after a form close
    m_Unload_SuccessfulLogin = False

    With lblRealm(0) ' detail
        .Caption = "Please wait..."
        .ForeColor = &H888888
    End With

    ' subclass for listview...
    #If (COMPILE_DEBUG <> 1) Then
        HookWindowProc hWnd
        'm_OldWndProc = SetWindowLong(hWnd, GWL_WNDPROC, AddressOf SkipDragLVItem)
    #End If

    ' UI setup
    Call RealmStartupResponse

    ' set up char creation defaults
    chkExpansion.Enabled = m_IsExpansion
    chkExpansion.Value = IIf(m_IsExpansion, vbChecked, vbUnchecked)
    chkLadder.Value = vbChecked
    optNewCharType(6).Enabled = m_IsExpansion
    optNewCharType(7).Enabled = m_IsExpansion
    optNewCharType(1).Value = True
    Call optNewCharType_Click(1)

    ' view existing
    optViewExisting.Value = True
    Call CharListResponse

    ' MCP handler state
    ds.MCPHandler.FormActive = True

    ' read auto choose settings from handler
    m_Ticks = ds.MCPHandler.AutoChooseWait
    m_Choice = ds.MCPHandler.AutoChooseTarget
    m_Selection = m_Choice

    ' setup timer
    If m_Ticks > 0 Then
        ' hide delete button here as it's been made visible (over seconds remaining in timer)
        ' will be made visible by stopping timer (if character is selected)
        btnDelete.Visible = False
        btnUpgrade.Visible = False
        chkAutoChoose.Visible = False

        ' enable the timer and call in last to avoid infinite loops
        tmrLoginTimeout.Enabled = True
        tmrLoginTimeout_Timer
    End If
End Sub

Private Sub Form_Click()
    Call StopLoginTimer
End Sub

Private Sub Form_KeyDown(KeyCode As Short, Shift As Short)
    Call StopLoginTimer
End Sub

' Display message names.
'Public Function SkipDragLVItem(ByVal hWnd As Long, ByVal Msg As Long,  '        ByVal wParam As Long, ByVal lParam As Long) As Long
'
'    Dim nm_hdr As NMHDR
'
'    ' If we're being destroyed,
'    ' restore the original WindowProc.
'    If Msg = WM_NCDESTROY Then
'        SetWindowLong hWnd, GWL_WNDPROC, OldWindowProc
'    ElseIf Msg = WM_NOTIFY Then
'        ' Copy info into the NMHDR structure.
'        CopyMemory nm_hdr, ByVal lParam, Len(nm_hdr)
'
'    End If
'
'    NewWindowProc = CallWindowProc(  '        OldWindowProc, hWnd, Msg, wParam,  '        lParam)
'End Function

Private Sub AddCharacterItem(CharacterName As String, CharacterStats As clsUserStats, CharacterExpires As Date, ByVal Index As Short)

    Dim Expired As Boolean
    Dim NewItem As ListItem
    
    With lvwChars
        If (LenB(CharacterName) > 0) Then
            If (FindCharacter(CharacterName) < 0) Then
                Set NewItem = .ListItems.Add(,                          CharacterName, CharacterStats.CharacterTitleAndName,                          CharacterStats.CharacterClassID + 1)
                
                NewItem.Tag = Index
                
                If CharacterStats.IsExpansionCharacter Then
                    NewItem.ForeColor = vbGreen
                End If
                
                If IsDateExpired(CharacterExpires) Then
                    NewItem.ForeColor = vbRed
                End If
                
            End If
        End If
    End With
End Sub

Private Sub Form_Unload(Cancel As Short)
    lvwChars.ListItems.Clear
    
    tmrLoginTimeout.Enabled = False
    m_Ticks = -1
    
    If ((Not (m_Unload_SuccessfulLogin)) Or (ds.MCPHandler.IsRealmError)) Then
        frmChat.AddChat g_Color.ErrorMessageText, "[REALM] Logon canceled."
        
        If frmChat.sckMCP.State <> sckClosed Then
            frmChat.sckMCP.Close
        End If
        
        Call SendEnterChatSequence
        frmChat.mnuRealmSwitch.Enabled = True
        m_Unload_SuccessfulLogin = True
        ds.MCPHandler.IsRealmError = False
    End If
    
    ds.MCPHandler.FormActive = False
    ds.MCPHandler.IsRealmError = False
End Sub

Private Sub cboOtherRealms_Click()
    Dim NewRealmTitle  As String

    Call StopLoginTimer
    
    If (StrComp(cboOtherRealms.Text, ds.MCPHandler.RealmSelectedServerTitle, vbTextCompare) <> 0) Then
        NewRealmTitle = cboOtherRealms.Text
        
        DisableGUI
        
        ' close connection and switch realms
        If frmChat.sckMCP.State <> sckClosed Then
            frmChat.sckMCP.Close
        End If
        
        Call ds.MCPHandler.RealmServerLogon(NewRealmTitle)
        
        CharListResponse
    End If
End Sub

Private Sub cboOtherRealms_KeyPress(KeyAscii As Short)
    Call StopLoginTimer
End Sub

Private Sub DisableGUI()
    btnChoose.Enabled = False
    btnDisconnect.Enabled = False
    btnDelete.Visible = False
    btnUpgrade.Visible = False
    chkAutoChoose.Visible = False
    cboOtherRealms.Enabled = False
    optCreateNew.Enabled = False
    btnCreate.Enabled = False
    lvwChars.ListItems.Clear
End Sub

' labels are all in a control array so clicking on any one of them calls this:
Private Sub lblRealm_Click(Index As Short)
    Call StopLoginTimer
End Sub

Private Sub lvwChars_DblClick()
    btnChoose_Click
End Sub

Private Sub lvwChars_ItemClick(ByVal Item As ListItem)
    Dim ExpireText As String
    Dim DetailText As String
    
    If Not (lvwChars.SelectedItem Is Nothing) Then
        m_Selection = lvwChars.SelectedItem.Tag
        
        ExpireText = GetCharacterExpireText(lvwChars.SelectedItem.Tag)
        DetailText = GetCharacterDetailText(lvwChars.SelectedItem.Tag)
        
        With lblRealm(0) ' detail
            .Caption = DetailText
            .ForeColor = vbWhite
        End With
        
        With lblRealm(1) ' expires
            .Caption = ExpireText
            If IsDateExpired(ds.MCPHandler.CharacterExpires(lvwChars.SelectedItem.Tag)) Then
                .ForeColor = vbRed
            Else
                .ForeColor = vbYellow
            End If
        End With
        
        btnChoose.Enabled = CanChooseCharacter(lvwChars.SelectedItem.Tag)
        btnUpgrade.Visible = CanUpgradeCharacter(lvwChars.SelectedItem.Tag)
        btnDelete.Visible = True
        chkAutoChoose.Visible = CanChooseCharacter(lvwChars.SelectedItem.Tag)
    Else
        ' clear detail
        lblRealm(0).Caption = Global.VbNullString
        ' clear expires
        lblRealm(1).Caption = Global.VbNullString
        btnChoose.Enabled = False
        btnUpgrade.Visible = False
        btnDelete.Visible = False
        chkAutoChoose.Visible = False
    End If
End Sub

Private Sub lvwChars_KeyDown(KeyCode As Short, Shift As Short)
    Call StopLoginTimer
End Sub

Private Sub lvwChars_KeyUp(KeyCode As Short, Shift As Short)
    If (KeyCode = vbKeyReturn) Then
        Call btnChoose_Click
    ElseIf KeyCode = vbKeyEscape Then
        Call UnloadNormal
    ElseIf KeyCode = vbKeyDelete Then
        Call HandleCharacterDelete(lvwChars.SelectedItem)
    ElseIf KeyCode = vbKeyU And Shift = vbCtrlMask Then
        Call HandleCharacterUpgrade(lvwChars.SelectedItem)
    End If
End Sub

Private Sub btnCreate_Click()
    Dim i As Short
    Dim Flags As Integer
    
    If lvwChars.ListItems.Count >= Config.RealmAccountMaxCharacters Then
        frmChat.AddChat g_Color.ErrorMessageText, "[REALM] Your account is full! Delete a character before trying to create another."
    Else
        If Len(txtCharName.Text) > 2 Then
            Flags = 0
            If chkLadder.Value = vbChecked Then Flags = Flags Or &H40
            If chkExpansion.Value = vbChecked Then Flags = Flags Or &H20
            If chkHardcore.Value = vbChecked Then Flags = Flags Or &H4
            
            For i = optNewCharType.LBound To optNewCharType.UBound
                If optNewCharType(i).Value = True Then
                    m_NewCharacterName = txtCharName.Text
                    
                    ds.MCPHandler.SEND_MCP_CHARCREATE (i - 1), Flags, txtCharName.Text
                    
                    Exit For
                End If
            Next i
        End If
    End If
End Sub

Private Sub lvwChars_MouseDown(Button As Short, Shift As Short, x As Single, y As Single)
    Call StopLoginTimer
End Sub

Private Sub lvwChars_MouseUp(Button As Short, Shift As Short, x As Single, y As Single)
    Dim Item As ListItem
    
    m_Selection = -1
    
    If Button = vbRightButton Then
        Set Item = lvwChars.HitTest(x, y)
        
        If Not (Item Is Nothing) Then
            m_Selection = Item.Tag
            
            mnuPopUpgrade.Visible = CanUpgradeCharacter(m_Selection)
            
            PopupMenu mnuPop
        End If
    End If
End Sub

Public Sub RealmStartupResponse()
    Dim i          As Short
    Dim RealmTitle As String
    Dim RealmDescr As String
    Dim RealmIP    As String
    Dim RealmPort  As Short
    
    RealmTitle = ds.MCPHandler.RealmSelectedServerTitle
    RealmDescr = ds.MCPHandler.RealmSelectedServerDescription
    RealmIP = ds.MCPHandler.RealmSelectedServerIP
    RealmPort = ds.MCPHandler.RealmSelectedServerPort
    
    Me.Caption = StringFormat("Realm {0} - {1} ({2}:{3})", RealmTitle, RealmDescr, RealmIP, CStr(RealmPort))
    
    ' build "other realm" list
    If ds.MCPHandler.RealmServerCount > 1 Then
        cboOtherRealms.Clear
        
        For i = 0 To ds.MCPHandler.RealmServerCount - 1
            cboOtherRealms.AddItem ds.MCPHandler.RealmServerTitle(i)
            
            If (StrComp(RealmTitle, ds.MCPHandler.RealmServerTitle(i), vbTextCompare) = 0) Then
                cboOtherRealms.ListIndex = i
            End If
        Next i
        
        cboOtherRealms.Text = RealmTitle
        
        ' other realms label
        lblRealm(5).Caption = "Other &Realms"
        cboOtherRealms.Visible = True
    Else
        ' other realms label
        lblRealm(5).Caption = "Realm: " & RealmTitle
        cboOtherRealms.Visible = False
    End If
End Sub

' form callback for character list
' also if this form needs to check existing character list
' updates UI after checking character list
Public Sub CharListResponse()
    Dim i As Short
    Dim NewSelection As Short
    
    lvwChars.ListItems.Clear
    
    optCreateNew.Value = False
    
    Call StopLoginTimer
    
    fraCreateNew.Visible = False
    lvwChars.Visible = True
    ' clear expires
    lblRealm(1).Caption = Global.VbNullString
    btnDelete.Visible = False
    btnUpgrade.Visible = False
    chkAutoChoose.Value = IIf(Config.RealmAutoChooseDelay = 0, vbChecked, vbUnchecked)
    chkAutoChoose.Visible = False
    
    cboOtherRealms.Enabled = True
    btnDisconnect.Enabled = True
    btnCreate.Enabled = True
    btnChoose.Enabled = False
    
    If ds.MCPHandler.RetrievingCharacterList Then
        With lblRealm(0) ' detail
            .Caption = "Retrieving characters..."
            .ForeColor = &H888888
        End With
    ElseIf Not ds.MCPHandler.RealmServerConnected Then
        With lblRealm(0) ' detail
            .Caption = "Switching realm..."
            .ForeColor = &H888888
        End With
    Else
        For i = 0 To ds.MCPHandler.CharacterCount - 1
        
            Call AddCharacterItem(ds.MCPHandler.CharacterName(i), ds.MCPHandler.CharacterStats(i), ds.MCPHandler.CharacterExpires(i), i)
        
        Next i
        
        optCreateNew.Enabled = (ds.MCPHandler.CharacterCount < Config.RealmAccountMaxCharacters)
        
        If LenB(m_NewCharacterName) > 0 Then
            NewSelection = FindCharacter(m_NewCharacterName)
            
            If NewSelection >= 0 Then m_Selection = NewSelection
            
            m_NewCharacterName = Global.VbNullString
        End If
        
        If m_Selection < 0 Then m_Selection = 0
        
        With lvwChars.ListItems
            If .Count > m_Selection Then
                .Item(m_Selection + 1).Selected = True
                Call lvwChars_ItemClick(.Item(m_Selection + 1))
                .Item(m_Selection + 1).EnsureVisible
            End If
        End With
        
        If ds.MCPHandler.CharacterCount = 0 Then
            With lblRealm(0)
                .Caption = "No characters found."
                .ForeColor = vbRed
            End With
        End If
    End If
End Sub

' form callback for character create
Public Sub CharCreateResponse(ByVal Success As Boolean, ByVal Message As String)
    If Success Then
        ' go back to character list and refresh
        HandleRefresh
        
        ' clear field for returning to this panel
        txtCharName.Text = Global.VbNullString
    Else
        ' clear saved name so we don't try to look for it later
        m_NewCharacterName = Global.VbNullString
        
        ' focus on the textbox since the character create failed
        With txtCharName
            .SelStart = 0
            .SelLength = Len(.Text)
            On Error Resume Next
            .SetFocus
        End With
    End If
End Sub

' form callback for character delete
Public Sub CharDeleteResponse(ByVal Success As Boolean, ByVal Message As String)
    If Success Then
        'If m_Selection >= 0 Then
        '    lvwChars.ListItems.Remove m_Selection + 1
        'Else
        ' always re-request (or MCPHandler.CharacterList will be different)
        HandleRefresh
        'End If
    End If
End Sub

' form callback for character upgrade
Public Sub CharUpgradeResponse(ByVal Success As Boolean, ByVal Message As String)
    If Success Then
        'If m_Selection >= 0 Then
        '    lvwChars.ListItems.Item(m_Selection + 1).ForeColor = vbGreen
        '    Call lvwChars_ItemClick(lvwChars.ListItems.Item(m_Selection + 1))
        'Else
        ' always re-request (or MCPHandler.CharacterList will be different)
        HandleRefresh
        'End If
    End If
End Sub

' form callback for character logon
Public Sub CharLogonResponse(ByVal Success As Boolean, ByVal Message As String)
    If Success Then
        UnloadNormal
    End If
End Sub

' form callback for BNCS close/DoDisconnect
Public Sub UnloadAfterBNCSClose()
    m_Unload_SuccessfulLogin = True
    ds.MCPHandler.IsRealmError = False
    
    #If (COMPILE_DEBUG <> 1) Then
        UnhookWindowProc hWnd
    #End If
    
    Unload Me
End Sub

Public Sub UnloadRealmError()
    If ds.MCPHandler Is Nothing Then
        Set ds.MCPHandler = New clsMCPHandler
    End If
    
    ds.MCPHandler.IsRealmError = True
    
    #If (COMPILE_DEBUG <> 1) Then
        UnhookWindowProc hWnd
    #End If
    
    Unload Me
End Sub

Private Sub UnloadNormal()
    #If (COMPILE_DEBUG <> 1) Then
        UnhookWindowProc hWnd
    #End If
    
    Unload Me
End Sub

Private Sub mnuPopDelete_Click()
    If (m_Selection >= 0 And optViewExisting.Value) Then
        If lvwChars.ListItems.Count > m_Selection Then
            Call HandleCharacterDelete(lvwChars.ListItems(m_Selection + 1))
        End If
    End If
End Sub

Private Sub mnuPopUpgrade_Click()
    If (m_Selection >= 0) And CanUpgradeCharacter(m_Selection And optViewExisting.Value) Then
        If lvwChars.ListItems.Count > m_Selection Then
            Call HandleCharacterUpgrade(lvwChars.ListItems(m_Selection + 1))
        End If
    End If
End Sub

Private Sub btnDelete_Click()
    Call StopLoginTimer
    
    If (Not lvwChars.SelectedItem Is Nothing And optViewExisting.Value) Then
        Call HandleCharacterDelete(lvwChars.SelectedItem)
    End If
End Sub

Private Sub btnUpgrade_Click()
    Call StopLoginTimer
    
    If (Not lvwChars.SelectedItem Is Nothing And optViewExisting.Value) Then
        If CanUpgradeCharacter(lvwChars.SelectedItem.Tag) Then
            Call HandleCharacterUpgrade(lvwChars.SelectedItem)
        End If
    End If
End Sub

Private Sub HandleRefresh()
    lvwChars.ListItems.Clear
    
    ds.MCPHandler.ClearInternalCharacters
    
    optViewExisting.Value = True
    Call CharListResponse
    
    ds.MCPHandler.DoRequestCharacters
End Sub

Private Sub HandleCharacterDelete(ByVal CharacterItem As ListItem)
    Dim Result As VbMsgBoxResult
    
    If Not CharacterItem Is Nothing And optViewExisting.Value Then
        Result = MessageBox.Show(CharacterItem.Text & " will be deleted. This action is irreversable! " & Global.VbNewLine &                  "Are you sure you want to do that?", vbYesNo Or vbExclamation, "Realm Confirm Delete")
        
        If Result = vbYes Then
            ds.MCPHandler.SEND_MCP_CHARDELETE CharacterItem.Key
        End If
    End If
End Sub

Private Sub HandleCharacterUpgrade(ByVal CharacterItem As ListItem)
    Dim Result As VbMsgBoxResult
    
    If Not CharacterItem Is Nothing And optViewExisting.Value Then
        If CanUpgradeCharacter(CharacterItem.Tag) Then
            Result = MessageBox.Show(CharacterItem.Text & " will be upgraded to a Lord of Destruction character. This action is irreversable! " & Global.VbNewLine &                      "Are you sure you want to do that?", vbYesNo Or vbQuestion, "Realm Confirm Upgrade")
            
            If Result = vbYes Then
                ds.MCPHandler.SEND_MCP_CHARUPGRADE CharacterItem.Key
            End If
        End If
    End If
End Sub

Private Sub btnDisconnect_Click()
    Call StopLoginTimer
    
    UnloadNormal
End Sub

Private Sub btnChoose_Click()
    Call StopLoginTimer
    
    With lvwChars
        If Not (.SelectedItem Is Nothing) Then
            If Not CanChooseCharacter(.SelectedItem.Tag) Then
                frmChat.AddChat g_Color.ErrorMessageText, "[REALM] You must use Diablo II: Lord of Destruction to choose that character."
            Else
                If chkAutoChoose.Value = vbChecked Then
                    ' set delay to 0 and set character to current selection
                    If Config.RealmAutoChooseDelay <> 0 Or                             StrComp(Config.RealmAutoChooseCharacter, .SelectedItem.Key, vbTextCompare) <> 0 Then
                        ' only notify if this is different from previous setting
                        frmChat.AddChat g_Color.InformationText,                                  StringFormat("[REALM] Will automatically choose {0} next log on. Use Bot > Switch Realm Character to change this behavior.",                                  .SelectedItem.Key)
                    End If
                    Config.RealmAutoChooseDelay = 0
                    Config.RealmAutoChooseCharacter = .SelectedItem.Key
                Else
                    If Config.RealmAutoChooseDelay = 0 Then
                        ' only reset delay if already auto-choosing
                        frmChat.AddChat g_Color.InformationText,                                  "[REALM] Will not automatically choose a character next log on."
                        Config.RealmAutoChooseDelay = 30
                        Config.RealmAutoChooseCharacter = Global.VbNullString
                    End If
                End If
                Call ds.MCPHandler.CharacterLogon(.SelectedItem.Key)
                m_Unload_SuccessfulLogin = True
                ds.MCPHandler.IsRealmError = False
            End If
        End If
    End With
End Sub

Private Sub optNewCharType_Click(Index As Short)
    Dim i As Short
    
    imgCharPortrait.Picture = imlChars.ListImages.Item(Index + 1).Picture
    
    For i = optNewCharType.LBound To optNewCharType.UBound
        If i <> Index Then optNewCharType(i).Value = False
    Next i
End Sub

Private Sub chkExpansion_Click()
    Dim Enable As Boolean
    
    If Not m_IsExpansion Then
        chkExpansion.Value = 0
        Exit Sub
    End If
    
    Enable = (chkExpansion.Value <> 0)
    optNewCharType(6).Enabled = Enable
    optNewCharType(7).Enabled = Enable
    If Not Enable Then
        If optNewCharType(6).Value Or optNewCharType(7).Value Then
            optNewCharType(1).Value = True
            Call optNewCharType_Click(1)
        End If
    End If
End Sub

Private Sub optViewExisting_Click()
    Call CharListResponse
End Sub

Private Sub optCreateNew_Click()
    optViewExisting.Value = False
    
    Call StopLoginTimer
    
    fraCreateNew.Visible = True
    lvwChars.Visible = False
    With lblRealm(0) ' detail
        .Caption = "You may create a character."
        .ForeColor = vbYellow
    End With
    ' expires
    lblRealm(1).Caption = Global.VbNullString
    btnChoose.Enabled = False
    btnDelete.Visible = False
    btnUpgrade.Visible = False
    chkAutoChoose.Visible = False
End Sub

Sub StopLoginTimer()
    tmrLoginTimeout.Enabled = False
    ' clear 3 parts of timer labels
    lblRealm(2).Caption = Global.VbNullString
    lblRealm(3).Caption = Global.VbNullString
    lblRealm(4).Caption = Global.VbNullString
    ' pretend current selection selected
    Call lvwChars_ItemClick(lvwChars.SelectedItem)
End Sub

Private Sub tmrLoginTimeout_Timer()
    Static IndexValid As Short

    IndexValid = m_Choice

    ' if selecting nothing, find first unexpired account (no choose setting)
    If (IndexValid = -1) Then
        Dim i As Short
        
        For i = 0 To ds.MCPHandler.CharacterCount - 1
            If CanChooseCharacter(IndexValid) Then
                If Not IsDateExpired(ds.MCPHandler.CharacterExpires(i)) Then
                    IndexValid = i
                    Exit For
                End If
            End If
        Next i
    ' if choose setting, then select only if not expired
    Else
        If Not CanChooseCharacter(IndexValid) Then
            IndexValid = -1
        ElseIf IsDateExpired(ds.MCPHandler.CharacterExpires(IndexValid)) Then
            IndexValid = -1
        End If
    End If

    ' seconds label (part 2 of timer labels)
    lblRealm(3).Caption = CStr(m_Ticks)
    ' seconds cap label (part 2 of timer labels)
    lblRealm(4).Caption = "second" & IIf(m_Ticks <> 1, "s", Global.VbNullString) & "."

    If (IndexValid >= 0) Then
        ' warning label (part 1 of timer labels)
        lblRealm(2).Caption = lvwChars.ListItems(IndexValid + 1).Text & Global.VbCrLf & " will be chosen automatically in"

        'If m_Selection < 0 Then
        '    lvwChars.ListItems.Item(indexValid + 1).Selected = True
        '    Call lvwChars_ItemClick(lvwChars.ListItems.Item(indexValid + 1))
        'End If

        If m_Ticks <= 0 Then
            tmrLoginTimeout.Enabled = False
            If Not CanChooseCharacter(IndexValid) Then
                frmChat.AddChat g_Color.ErrorMessageText, "[REALM] You must use Diablo II: Lord of Destruction to choose that character."
            Else
                Call ds.MCPHandler.CharacterLogon(ds.MCPHandler.CharacterName(IndexValid))
                m_Unload_SuccessfulLogin = True
                ds.MCPHandler.IsRealmError = False
            End If
        End If
    Else
        ' warning label
        lblRealm(2).Caption = "No unexpired characters! Realm logon will be canceled in"

        If m_Ticks <= 0 Then
            tmrLoginTimeout.Enabled = False
            UnloadNormal
        End If
    End If

    m_Ticks = m_Ticks - 1
End Sub

Private Function FindCharacter(ByVal sKey As String) As Short

    Dim i As Short
    
    With lvwChars.ListItems
        If .Count > 0 Then
            For i = 1 To .Count
                If .Item(i).Key = sKey Then
                    FindCharacter = i - 1
                    Exit Function
                End If
            Next i
        End If
    End With
    
    FindCharacter = -1
    
End Function

Private Function IsDateExpired(ByVal Expires As Date) As Boolean
    IsDateExpired = (Sgn(DateDiff("s", UtcNow, Expires)) = -1)
End Function

Private Function CanUpgradeCharacter(ByVal CharIndex As Short) As Boolean
    Dim Stats As clsUserStats

    Set Stats = ds.MCPHandler.CharacterStats(CharIndex)

    CanUpgradeCharacter = False
    If Stats Is Nothing Then Exit Function

    CanUpgradeCharacter = (Not Stats.IsExpansionCharacter And m_IsExpansion)
End Function

Private Function CanChooseCharacter(ByVal CharIndex As Short) As Boolean
    Dim Stats As clsUserStats

    Set Stats = ds.MCPHandler.CharacterStats(CharIndex)

    CanChooseCharacter = False
    If Stats Is Nothing Then Exit Function

    ' must be PX2D if isExpansion, otherwise doesn't matter
    CanChooseCharacter = (Stats.IsExpansionCharacter Imp m_IsExpansion)
End Function

Private Function GetCharacterExpireText(ByVal CharIndex As Short) As String
    Dim Expires    As Date
    Dim ExpireType As String
    Dim ExpireDiff As Integer
    Dim ExpireVal  As String
    Dim ExpireUnit As String
    
    Expires = ds.MCPHandler.CharacterExpires(CharIndex)
    
    ExpireDiff = Abs(DateDiff("h", UtcNow, Expires))
    ExpireUnit = "hour"
    If ExpireDiff <> 1 Then ExpireUnit = ExpireUnit & "s"
    
    If ExpireDiff > 24 Then
        ExpireDiff = Round(ExpireDiff / 24)
        ExpireUnit = "day"
        If ExpireDiff <> 1 Then ExpireUnit = ExpireUnit & "s"
    End If
    
    If IsDateExpired(Expires) Then
        ExpireType = "Expired"
        ExpireVal = CStr(ExpireDiff) & " " & ExpireUnit & " ago"
    Else
        ExpireType = "Expires"
        ExpireVal = "in " & CStr(ExpireDiff) & " " & ExpireUnit
    End If
    
    If ExpireDiff = 0 Then
        If IsDateExpired(Expires) Then
            ExpireVal = "minutes ago"
        Else
            ExpireType = "Expires"
            ExpireVal = "in minutes"
        End If
    End If
    
    GetCharacterExpireText = StringFormat("{0} on{1}{2}{1}({3})", ExpireType, Global.VbCrLf,              CStr(UtcToLocal(Expires)), ExpireVal)
End Function

Private Function GetCharacterDetailText(ByVal CharIndex As Short) As String
    Dim Stats As clsUserStats

    Set Stats = ds.MCPHandler.CharacterStats(CharIndex)

    GetCharacterDetailText =          StringFormat("{0} is a {5}{4}level {1} {6}{2} in {3}.",              Stats.CharacterTitleAndName(), Stats.Level(),              Stats.CharacterClass(), Stats.CurrentActAndDifficulty(),              IIf(Stats.IsCharacterDead(), "dead ", Global.VbNullString),              IIf(Stats.IsHardcoreCharacter(), "hardcore ", "non-hardcore "),              IIf(Stats.IsLadderCharacter(), "ladder ", "non-ladder "))
End Function




End Class
End Namespace
