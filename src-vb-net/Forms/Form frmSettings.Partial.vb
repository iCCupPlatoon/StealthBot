Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmSettings
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private mColors()           As Integer
Private FirstRun            As Byte
Private ModifiedColors      As Boolean
Private InitChanFont        As String
Private InitChatFont        As String
Private InitChanSize        As Short
Private InitChatSize        As Short
Private PanelsInitialized   As Boolean
Private OldBotOwner         As String
Private DefaultServers      As Dictionary
Private NoLongerSupported() As String

Const SC    As Byte = 0
Const BW    As Byte = 1
Const D2    As Byte = 2
Const D2X   As Byte = 3
Const W3    As Byte = 4
Const W3X   As Byte = 5
Const W2    As Byte = 6

Private Const BNLS_NOT_SET As String = "No server set"

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    
    Dim lMouseOver As Integer
    Dim s As String
    Dim i As Integer, j As Integer, K As Integer
    Dim colBNLS As Collection
    
    ' Initialize default server lookup
    Set DefaultServers = New Dictionary
    DefaultServers.Add "useast.battle.net", "USEast / Azeroth"
    DefaultServers.Add "uswest.battle.net", "USWest / Lordaeron"
    DefaultServers.Add "europe.battle.net", "Europe / Northrend"
    DefaultServers.Add "asia.battle.net", "Asia / Kalimdor"
    DefaultServers.Add "connect-forever.classic.blizzard.com", "GoG - Legacy"
    
    ' Set games no longer supported on official servers.
    ReDim NoLongerSupported(5)
    NoLongerSupported(0) = PRODUCT_STAR
    NoLongerSupported(1) = PRODUCT_SEXP
    NoLongerSupported(2) = PRODUCT_JSTR
    NoLongerSupported(3) = PRODUCT_SSHR
    NoLongerSupported(4) = PRODUCT_WAR3
    NoLongerSupported(5) = PRODUCT_W3XP
    
    '##########################################
    ' LISTVIEW INITIALIZATION CODE
    '##########################################
    
    lMouseOver = vbWhite
    
    With lvw.ListItems
        .Add , , "Connection"
        .Add , "conn_config", "     Basic"
        .Add , "conn_advanced", "     Advanced"
        .Add , , "Interface"
        .Add , "int_general", "     General"
        .Add , "int_chat", "     Chat"
        .Add , "int_fonts", "     Fonts and Colors"
        .Add , , "Automation"
        .Add , "op_moderation", "     Moderation"
        .Add , "op_logging", "     Logging"
        .Add , "op_greets", "     Greet Message"
        .Add , "op_idles", "     Idle Message"
        .Add , "op_comm", "     Commands"
    End With
    
    '##########################################
    ' INTERFACE DISPLAY
    '##########################################
    
    lblSplash.Caption = Global.VbCrLf & "If you're new to bots, click " & Chr(39) & "Step-By-Step Configuration" & Chr(39) & " below for a walkthrough to get the bot set up." & Global.VbCrLf & Global.VbCrLf & "Otherwise, click a section on the left to change settings."
    
    With cboConnMethod
        .AddItem "BNLS - Battle.net Logon Server"
        .AddItem "ADVANCED - Local hashing"
        .ListIndex = 0
    End With
    
    With cboBNLSServer
        Dim BNLSServers As Collection
        
        .AddItem "Automatic (Server Finder)"
        
        ' If the user has a server set, add it.
        If Len(Config.BNLSServer) > 0 Then
            AddBNLSServer Config.BNLSServer
        End If
        
        ' Figure out the default selection
        If Config.BNLSFinder Or Len(Config.BNLSServer) = 0 Then
            .ListIndex = 0
        ElseIf Len(Config.BNLSServer) > 0 Then
            .ListIndex = GetBnlsIndex(Config.BNLSServer)
        Else
            .ListIndex = 0
        End If
        
        ' Add servers from the user's local list.
        Set colBNLS = ListFileLoad(GetFilePath(FILE_BNLS_LIST))
        
        If colBNLS.Count > 0 Then
            For i = 1 To colBNLS.Count
                AddBNLSServer colBNLS.Item(i)
            Next i
        End If
        
        Set BNLSServers = Nothing
    End With
    
    With cboReconn
        .AddItem "Disabled"
        .AddItem "After DELAY sec"
        .AddItem "After DELAY x TRY sec"
        .ListIndex = 2
    End With
    
    With cboSpoof
        .AddItem "Disabled (default)"
        .AddItem "0ms (send first)"
        .AddItem "-1ms (ignore)"
        .ListIndex = 0
    End With
    
    With cboLogging
        .AddItem "Full - text is logged and a dated logfile is saved during operation."
        .AddItem "Temporary - text is logged. The logfile is deleted on shutdown."
        .AddItem "Disabled"
        .ListIndex = 0
    End With
    
    With cboTimestamp
        .AddItem "[HH:MM:SS PM] - Seconds with AM/PM"
        .AddItem "[HH:MM:SS] - Seconds"
        .AddItem "[HH:MM:SS:mmm] - Milliseconds"
        .AddItem "No timestamp"
        .ListIndex = 0
    End With
    
    With cboNaming
        .AddItem "Use default - what you log in as"
        .AddItem "Legacy - what non-W3 clients see"
        .AddItem "WarCraft III - what W3 clients see"
        .AddItem "All - show all gateways"
        .ListIndex = 0
    End With

    txtIdleVars.Text = "%c or %chan = Current channel" & Global.VbNewLine &          "%1 or %me = Bot's current username" & Global.VbNewLine &          "%v or %ver = Bot version" & Global.VbNewLine &          "%botup = Bot uptime" & Global.VbNewLine &          "%cpuup = System uptime" & Global.VbNewLine &          "%mp3 = Current MP3" & Global.VbNewLine &          "%quote = Random quote" & Global.VbNewLine &          "%rnd = Random person in the channel" & Global.VbNewLine &          "%bc = Number of people the bot thinks are banned" & Global.VbNewLine &          "%t = Current time" & Global.VbNewLine &          "%d = Current date"
    
    txtGreetVars.Text = "  (User that joined)" & Global.VbNewLine &          "%0 or %user = Username" & Global.VbNewLine &          "%p or %ping = Ping" & Global.VbNewLine &          "%m or %mail = Number of unread messages" & Global.VbNewLine &          "%a or %r = Database rank" & Global.VbNewLine &          "%f = Database flags" & Global.VbNewLine &          Global.VbNewLine & "  (General)" & Global.VbNewLine &          txtIdleVars.Text
    
    '##########################################
    'COLOR STUFF
    '##########################################
    Call LoadColors
    
    cboColorList.ListIndex = 0
    '##########################################
    '##########################################
    ShowCurrentColor
    
    Call InitAllPanels
    
    PanelsInitialized = True
    
    '##########################################
    '   LAST SETTINGS PANEL
    '##########################################
    
    If Config.LastSettingsPanel = -1 Then
        ShowPanel spSplash, False
    Else
        ShowPanel CInt(Config.LastSettingsPanel)
    End If
End Sub

Private Function GetBnlsIndex(ByVal sServerName As String) As Short
    Dim i As Short
    GetBnlsIndex = -1
    
    For i = 1 To (cboBNLSServer.ListCount - 1)
        If StrComp(sServerName, cboBNLSServer.List(i), vbTextCompare) = 0 Then
            GetBnlsIndex = i
            Exit Function
        End If
    Next
End Function

' Adds the server to the list (if it does not already exist) and returns its position.
Private Function AddBNLSServer(ByVal sServerHost As String) As Short
    Dim i As Short    ' counter
    sServerHost = Trim$(sServerHost)
    
    If Len(sServerHost) = 0 Then
        AddBNLSServer = -1
        Exit Function
    End If
    
    ' Check if the server is already in the list.
    i = GetBnlsIndex(sServerHost)
    If i = -1 Then
        cboBNLSServer.AddItem sServerHost
        i = GetBnlsIndex(sServerHost)
    End If
    
    AddBNLSServer = i
End Function

Private Sub SetHashPath(ByVal Path As String)
    txtHashPath.Text = Path
    txtHashPath.ToolTipText = Path
    txtHashPath.SelStart = Len(Path)
End Sub

Function KeyToIndex(ByVal sKey As String) As Byte
    
    Select Case sKey
        Case "splash":          KeyToIndex = spSplash
    
        Case "conn_config":     KeyToIndex = spConnectionConfig
        Case "conn_advanced":   KeyToIndex = spConnectionAdvanced
        
        Case "int_general":     KeyToIndex = spInterfaceGeneral
        Case "int_chat":        KeyToIndex = spInterfaceChat
        Case "int_fonts":       KeyToIndex = spInterfaceFontsColors
    
        Case "op_moderation":   KeyToIndex = spGenModeration
        Case "op_logging":      KeyToIndex = spGenLogging
        Case "op_greets":       KeyToIndex = spGenGreets
        Case "op_idles":        KeyToIndex = spGenIdles
        Case "op_comm":         KeyToIndex = spGenCommands
        
        Case Else:              KeyToIndex = spSplash
    End Select
    
End Function

Sub ShowPanel(ByVal Index As enuSettingsPanels, Optional ByVal SavePanel As Boolean = True)

    Dim Control As Control
    Dim i       As Short
    Dim j       As Short
    Dim TabStop As Boolean

    If PanelsInitialized Then
        ' set the selected node
        If Index <> spSplash Then
            For i = 1 To lvw.ListItems.Count
                With lvw.ListItems
                    If Not .Item(i).Selected And KeyToIndex(.Item(i).Key) = Index Then
                        .Item(i).Selected = True
                        lvw_ItemClick .Item(i)
                        Exit For
                    End If
                End With
            Next i
        End If

        ' set panel visibility
        For i = fraPanel.LBound To fraPanel.UBound
            If Index = i Then
                fraPanel(i).Visible = True
            Else
                fraPanel(i).Visible = False
            End If
        Next i

        ' save the latest panel choice to config
        If SavePanel Then
            Config.LastSettingsPanel = Index
        End If
    End If

End Sub

Private Sub cboConnMethod_Click()
    'Disables the server selection box when hashing is selected
    cboBNLSServer.Enabled = CBool(cboConnMethod.ListIndex = 0)
    chkProxyBNLS.Enabled = CBool(cboConnMethod.ListIndex = 0) And chkUseProxies.Value
End Sub

Private Sub cboReconn_Click()
    'Disables the delay boxes depending on reconnect method
    txtReconDelay.Enabled = CBool(cboReconn.ListIndex > 0)
    txtReconDelayMax.Enabled = CBool(cboReconn.ListIndex > 1)
End Sub

Private Sub cmdCancel_Click()
    Unload Me
End Sub

Private Sub cmdReadme_Click()
    OpenReadme
End Sub

Private Sub cmdSave_Click()
    If ModifiedColors Then Call cmdSaveColor_Click
    
    If Not InvalidConfigValues Then
        If SaveSettings Then
            Unload Me
        End If
    End If
End Sub

Private Sub cmdSaveColor_Click()
    ModifiedColors = True
    RecordCurrentColor
    lblColorStatus.Caption = "Color settings saved."
End Sub

Private Sub cmdStepByStep_Click()
    Call frmCustomInputBox.Show(vbModal, frmSettings)
End Sub

Private Sub cmdWebsite_Click()
    Call frmChat.mnuHelpWebsite_Click
End Sub

Private Sub btnCommandManager_Click()
    frmCommandManager.Show
End Sub

Private Sub Form_Unload(Cancel As Short)
    Call frmChat.DeconstructSettings
    Set colProfiles = Nothing
End Sub

Private Sub lblAccountManage_Click()
    ' save the values that Account Manager reads
    Config.Username = txtUsername.Text
    Config.Password = txtPassword.Text
    Config.RegisterEmailDefault = txtEmail.Text
    Config.Save

    ' load Account Manager modal
    Call frmAccountManager.ShowMode(Config.AccountMode, vbModal, frmSettings)
End Sub

Sub lblAddCurrentKey_Click()
    Dim Keys As Collection
    Dim Item As Object
    Dim Key1 As String
    Dim Key2 As String
    
    ' Load the list
    Set Keys = ListFileLoad(GetFilePath(FILE_KEY_LIST))
    
    Key1 = UCase$(CDKeyReplacements(txtCDKey.Text))
    Key2 = UCase$(CDKeyReplacements(txtExpKey.Text))
    
    ' if it's already there, do nothing.
    For Each Item In Keys
        If StrComp(CStr(Item), Key1, vbTextCompare) = 0 Then Key1 = Global.VbNullString
        If StrComp(CStr(Item), Key2, vbTextCompare) = 0 Then Key2 = Global.VbNullString
    Next Item
    
    ' Add the keys
    If LenB(Key1) > 0 Then Keys.Add Key1
    If LenB(Key2) > 0 Then Keys.Add Key2
    
    ' Save the list
    If LenB(Key1) > 0 Or LenB(Key2) > 0 Then
        ListFileSave GetFilePath(FILE_KEY_LIST), Keys
    End If
    
    Set Keys = Nothing
End Sub

Private Sub lblManageKeys_Click()
    If LenB(txtCDKey.Text) > 0 Then
        Call lblAddCurrentKey_Click
    End If

    Call frmKeyManager.Show(vbModal, frmSettings)
End Sub

Sub lblAccountManage_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblAccountManage.ForeColor = &HFFCC99
    lblAddCurrentKey.ForeColor = vbWhite
    lblManageKeys.ForeColor = vbWhite

    Call SetCursor(LoadCursor(0, IDC_HAND))
End Sub

Sub lblAddCurrentKey_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblAccountManage.ForeColor = vbWhite
    lblAddCurrentKey.ForeColor = &HFFCC99
    lblManageKeys.ForeColor = vbWhite

    Call SetCursor(LoadCursor(0, IDC_HAND))
End Sub

Sub lblManageKeys_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblAccountManage.ForeColor = vbWhite
    lblAddCurrentKey.ForeColor = vbWhite
    lblManageKeys.ForeColor = &HFFCC99

    Call SetCursor(LoadCursor(0, IDC_HAND))
End Sub

Sub Form_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblAccountManage.ForeColor = vbWhite
    lblAddCurrentKey.ForeColor = vbWhite
    lblManageKeys.ForeColor = vbWhite
End Sub

Sub fraPanel_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    lblAccountManage.ForeColor = vbWhite
    lblAddCurrentKey.ForeColor = vbWhite
    lblManageKeys.ForeColor = vbWhite
End Sub

Private Sub lvw_ItemClick(ByVal Item As MSComctlLib.ListItem)
    If FirstRun = 0 Then
        ShowPanel KeyToIndex(Item.Key)
    Else
        FirstRun = 0
    End If
End Sub

Private Function DoCDKeyLengthCheck(ByVal sKey As String, ByVal sProd As String) As Boolean
    sKey = CDKeyReplacements(sKey)
    
    DoCDKeyLengthCheck = True
    If Config.IgnoreCDKeyLength Then Exit Function
    
    Select Case sProd
        Case PRODUCT_STAR, PRODUCT_SEXP
            DoCDKeyLengthCheck = True
            'If ((Len(sKey) <> 13) And (Len(sKey) <> 26)) Then DoCDKeyLengthCheck = False
            
        Case PRODUCT_D2DV, PRODUCT_D2XP
            If ((Len(sKey) <> 16) And (Len(sKey) <> 26)) Then DoCDKeyLengthCheck = False
            
        Case PRODUCT_W2BN
            If (Len(sKey) <> 16) Then DoCDKeyLengthCheck = False
            
        Case PRODUCT_WAR3, PRODUCT_W3XP
            If (Len(sKey) <> 26) Then DoCDKeyLengthCheck = False
        
        Case PRODUCT_SSHR, PRODUCT_DSHR, PRODUCT_DRTL
            DoCDKeyLengthCheck = True
        
        Case PRODUCT_JSTR
            If (Len(sKey) <> 13) Then DoCDKeyLengthCheck = False
        
        Case Else
            DoCDKeyLengthCheck = False
    End Select
End Function

Private Function SaveSettings() As Boolean
    Dim s As String
    Dim Server As Object
    Dim Clients(6) As String
    Dim i As Integer, j As Integer
    Dim colBNLS As Collection
    
    ' First, CDKey Length check and corresponding stuff that needs to run first:
    Select Case True
        Case optSTAR.Value:
            If (chkSHR.Value) Then
                s = PRODUCT_SSHR
            ElseIf (chkJPN.Value) Then
                s = PRODUCT_JSTR
            Else
                s = PRODUCT_STAR
            End If
        Case optSEXP.Value: s = PRODUCT_SEXP
        Case optD2DV.Value: s = PRODUCT_D2DV
        Case optD2XP.Value: s = PRODUCT_D2XP
        Case optWAR3.Value: s = PRODUCT_WAR3
        Case optW3XP.Value: s = PRODUCT_W3XP
        Case optW2BN.Value: s = PRODUCT_W2BN
        Case optDRTL.Value:
            If (chkSHR.Value) Then
                s = PRODUCT_DSHR
            Else
                s = PRODUCT_DRTL
            End If
        'Case optCHAT.Value: s = PRODUCT_CHAT
    End Select
    
    If Not DoCDKeyLengthCheck(txtCDKey.Text, s) Then
        If MessageBox.Show("Your CD key is of an invalid Length for the product you have chosen. Do you want to save anyway?", vbExclamation + vbYesNo, "StealthBot Settings") = vbNo Then
            ShowPanel spConnectionConfig
            txtCDKey.SetFocus
            SaveSettings = False
            Exit Function
        End If
    End If
    
    If txtExpKey.Enabled And Not DoCDKeyLengthCheck(txtExpKey.Text, s) Then
        If MessageBox.Show("Your expansion CD key is of an invalid Length for the product you have chosen. Do you want to anyway?", vbInformation + vbYesNo, "StealthBot Settings") = vbNo Then
            ShowPanel spConnectionConfig
            txtExpKey.SetFocus
            SaveSettings = False
            Exit Function
        End If
    End If
    
    Config.Game = s
    
    ' Translate default server names
    Config.Server = ""
    For Each Server In DefaultServers.Keys()
        If StrComp(DefaultServers.Item(Server), cboServer.Text, vbBinaryCompare) = 0 Then
            ' Check if the selected game is supported on this server
            For i = 0 To UBound(NoLongerSupported)
                If StrComp(NoLongerSupported(i), Config.Game, vbBinaryCompare) = 0 Then
                    If MessageBox.Show("The game you selected is no longer supported on official servers. Connecting may result in an IP ban. Do you want to continue?", vbExclamation + vbYesNo, "StealthBot Settings") = vbNo Then
                        ShowPanel spConnectionConfig
                        SaveSettings = False
                        Exit Function
                    End If
                End If
            Next
            
            Config.Server = Server
            Exit For
        End If
    Next
    
    If Len(Config.Server) = 0 Then
        Config.Server = cboServer.Text
    End If
    
    ' The rest of the basic config now
    Config.Username = txtUsername.Text
    Config.Password = txtPassword.Text
    Config.CDKey = CDKeyReplacements(txtCDKey.Text)
    Config.ExpKey = CDKeyReplacements(txtExpKey.Text)
    Config.HomeChannel = txtHomeChan.Text

    Config.UseSpawn = CBool(CanSpawn(Config.Game, Len(Config.CDKey)) And CBool(chkSpawn.Value))
    Config.UseD2Realms = CBool(chkUseRealm.Value)

    ' reset these when save & close normal config
    Config.NewPassword = Global.VbNullString
    Config.RegisterEmailChange = Global.VbNullString
    
    ' Advanced connection settings
    Config.UseBNLS = CBool(cboConnMethod.ListIndex = 0)
    Config.BNLSFinder = CBool(cboBNLSServer.ListIndex = 0)
    
    If cboBNLSServer.ListIndex > 0 Then
        Config.BNLSServer = cboBNLSServer.Text
    ElseIf cboBNLSServer.ListIndex = -1 Then
        If StrComp(cboBNLSServer.Text, BNLS_NOT_SET, vbBinaryCompare) <> 0 Then
            Config.BNLSServer = cboBNLSServer.Text
            AddBNLSServer Config.BNLSServer
        End If
    End If
    
    ' Save the BNLS server list
    With cboBNLSServer
        Set colBNLS = New Collection
        j = -1
        
        ' Check if the set server is in the list
        For j = 1 To .ListCount
            If StrComp(.Text, .List(j)) = 0 Then
                j = -1
                Exit For
            End If
        Next j
        
        If j >= 0 Or .ListCount > 0 Then
            For j = 1 To .ListCount
                If Not (Len(.List(j)) = 0) Then colBNLS.Add .List(j)
            Next j
            
            ListFileSave GetFilePath(FILE_BNLS_LIST), colBNLS
        End If
        Set colBNLS = Nothing
    End With
    
    Config.AutoConnect = CBool(chkConnectOnStartup.Value)
    Config.ReconnectType = cboReconn.ListIndex
    Config.ReconnectDelay = StringToNumber(txtReconDelay.Text, Config.ReconnectDelay)
    Config.ReconnectDelayMax = StringToNumber(txtReconDelayMax.Text, Config.ReconnectDelayMax)
    Config.RegisterEmailDefault = Trim$(txtEmail.Text)
    Config.PingSpoofing = cboSpoof.ListIndex
    Config.UseUDP = CBool(chkUDP.Value)
    Config.UseProxy = CBool(chkUseProxies.Value)
    Config.ProxyPort = StringToNumber(txtProxyPort.Text, Config.ProxyPort)
    Config.ProxyIP = Trim$(txtProxyIP.Text)
    Config.ProxyType = IIf(CBool(optSocks5.Value), PROXY_SETTING_SOCKS5, PROXY_SETTING_SOCKS4)
    Config.ProxyBNLS = CBool(chkProxyBNLS.Value)
    Config.ProxyMCP = CBool(chkProxyMCP.Value)
    
    ' General Interface settings
    Config.ShowSplashScreen = CBool(chkSplash.Value)
    Config.DisableNews = Not CBool(chkShowNews.Value)
    Config.MinimizeOnStartup = CBool(chkMinimizeOnStartup.Value)
    
    Config.MinimizeToTray = CBool(chkMinimizeToTray.Value)
    Config.FlashOnEvents = CBool(chkFlash.Value)
    
    Config.DisablePrefixBox = Not CBool(chkShowPrefixBox.Value)
    Config.DisableSuffixBox = Not CBool(chkShowSuffixBox.Value)
    
    Config.ShowWhisperBox = CBool(chkWhisperPanelExpand.Value)
    
    Config.NamespaceConvention = cboNaming.ListIndex
    Config.UseD2Naming = CBool(chkD2Naming.Value)
    
    ' Chat Interface settings
    Config.UseUTF8 = CBool(chkUTF8.Value)
    Config.UrlDetection = CBool(chkURLDetect.Value)
    Config.NameAutoComplete = CBool(chkNameAutocomplete.Value)
    Config.TimestampMode = cboTimestamp.ListIndex
    
    Config.ChatFilters = CBool(chkFilter.Value)
    Config.ShowJoinLeaves = CBool(chkJoinLeaves.Value)
    Config.HideBanMessages = Not CBool(chkBanMessages.Value)
    Config.HideWhispersInMain = Not CBool(chkWhispersInChat.Value)
    Config.HideExtraServerAlerts = Not CBool(chkExtraServerMessages.Value)
    Config.HideMutualFriendAlerts = Not CBool(chkMutualFriendAlerts.Value)
    
    Config.NameColoring = CBool(chkUserListNameColor.Value)
    Config.HideClanDisplay = Not CBool(chkShowChannelClans.Value)
    Config.HidePingDisplay = Not CBool(chkShowChannelPings.Value)
    Config.ShowStatsIcons = CBool(chkShowUserGameStatsIcons.Value)
    Config.ShowFlagIcons = CBool(chkShowUserFlagsIcons.Value)
    Config.IgnoreClanInvites = Not CBool(chkClanInvitations.Value)
    Config.FriendsListTab = CBool(chkEnableFriendsList.Value)
    Config.ShowOfflineFriends = CBool(chkShowOffline.Value)
    
    ' Font and color
    SaveFontSettings
    
    ' Moderation settings
    Config.IPBans = CBool(chkIPBans.Value)
    Config.UDPBan = CBool(chkPlugban.Value)
    Config.KickOnYell = CBool(chkKOY.Value)
    Config.BanEvasion = CBool(chkBanEvasion.Value)
    
    Config.QuietTime = CBool(chkQuiet.Value)
    Config.QuietTimeKick = CBool(chkQuietKick.Value)
    
    Config.PhraseBans = CBool(chkPhrasebans.Value)
    Config.PhraseKick = CBool(chkPhraseKick.Value)
    
    Config.PingBan = CBool(chkPingBan.Value)
    Config.PingBanLevel = StringToNumber(txtPingLevel.Text, Config.PingBanLevel)
    
    Config.ChannelProtection = CBool(chkProtect.Value)
    Config.ChannelProtectionMessage = txtProtectMsg.Text
    
    Config.IdleBan = CBool(chkIdlebans.Value)
    Config.IdleBanKick = CBool(chkIdleKick.Value)
    Config.IdleBanDelay = StringToNumber(txtIdleBanDelay.Text, Config.IdleBanDelay)
    
    Call SaveClientBans
    
    Config.PeonBan = CBool(chkPeonbans.Value)
    
    Config.LevelBanW3 = StringToNumber(txtBanW3.Text, Config.LevelBanW3)
    Config.LevelBanD2 = StringToNumber(txtBanD2.Text, Config.LevelBanD2)
    Config.LevelBanMessage = txtLevelBanMsg.Text
    
    '// Logging options
    If (cboLogging.ListIndex = 0) Then
        Config.LoggingMode = 2
    ElseIf (cboLogging.ListIndex = 1) Then
        Config.LoggingMode = 1
    ElseIf (cboLogging.ListIndex = 2) Then
        Config.LoggingMode = 0
    End If
    
    Config.LogDBActions = CBool(chkLogDBActions.Value)
    Config.LogCommands = CBool(chkLogAllCommands.Value)
    
    Config.MaxBacklogSize = StringToNumber(txtMaxBackLogSize.Text, Config.MaxBacklogSize)
    Config.MaxLogFileSize = StringToNumber(txtMaxLogSize.Text, Config.MaxLogFileSize)
    
    ' Greet Message Settings
    Config.GreetMessageText = txtGreetMsg.Text
    Config.WhisperGreet = CBool(chkWhisperGreet.Value)
    Config.GreetMessage = CBool(chkGreetMsg.Value)
    Config.BotMail = CBool(chkMail.Value)
    
    ' Idle message settings
    Config.IdleMessage = CBool(chkIdles.Value)
    If IsNumeric(txtIdleWait.Text) Then
        Config.IdleMessageDelay = CLng(txtIdleWait.Text * 2)
    End If
    
    Select Case True
        Case optMsg.Value:       Config.IdleMessageType = "msg"
        Case optUptime.Value:    Config.IdleMessageType = "uptime"
        Case optMP3.Value:       Config.IdleMessageType = "mp3"
        Case optQuote.Value:     Config.IdleMessageType = "quote"
        Case Else: Config.IdleMessageType = "msg"
    End Select
    Config.IdleMessageText = txtIdleMsg.Text
    
    '// Misc General Settings
    Config.Mp3Commands = CBool(chkAllowMP3.Value)
    Config.ProfileAmp = CBool(chkPAmp.Value)
    Config.WhisperCommands = CBool(chkWhisperCmds.Value)
    
    Config.BotOwner = txtOwner.Text
    Config.Trigger = txtTrigger.Text
    
    Config.UseBackupChannel = CBool(chkBackup.Value)
    Config.BackupChannel = txtBackupChan.Text
    
    '// Save the config instance to disk
    Call Config.Save
    
    '// Take care of the colors.
    If ModifiedColors Then
        Call SaveColors
    End If
    
    '// Load the config into the form
    Call frmChat.ReloadConfig(1)
    
    SaveSettings = True
End Function

' check for potential invalid config stuffs
Public Function InvalidConfigValues() As Boolean

    Dim s As String
    
    If optW3XP.Value Or optD2XP.Value Then
        If LenB(txtExpKey.Text) = 0 Then
            If optW3XP.Value Then
                s = "Warcraft III and a Frozen Throne"
            Else
                s = "Diablo II and a Lord of Destruction"
            End If
            
            MsgBox "You must enter both a " & s & " CD-key to connect with an Expansion game.", vbOKOnly + vbInformation
            ShowPanel spConnectionConfig
            txtExpKey.SetFocus
            InvalidConfigValues = True
        End If
    End If
    
End Function


'##########################################
' COLOR-RELATED CODE
'##########################################

Sub CAdd(ByVal colorName As String, ColorValue As Integer, Optional Append As Byte)
    mColors(UBound(mColors)) = ColorValue
    
    If Append = 1 Then colorName = "Event | " & colorName
    
    cboColorList.AddItem colorName
    
    ReDim Preserve mColors(UBound(mColors) + 1)
End Sub

Private Sub cmdExport_Click()
    With cDLG
        .Filter = "Configuration Files|*.ini"
        
        .FileName = Global.VbNullString
        .ShowSave
        If .FileName <> Global.VbNullString Then
            SaveColors .FileName
            MsgBox "ColorList exported.", vbOKOnly
        End If
    End With
End Sub

Private Sub cmdImport_Click()
    Dim oNewColors As clsColor
    
    With cDLG
        .Filter = "Configuration Files|*.ini|Legacy ColorList Files|*.sclf"
        
        .FileName = Global.VbNullString
        .ShowOpen
        If .FileName <> Global.VbNullString Then
            Set oNewColors = New clsColor
            oNewColors.Load .FileName
            Call LoadColors(oNewColors)
        End If
    End With
End Sub

Private Sub cmdGetRGB_Click()
    On Error Resume Next
    txtValue.Text = RGB(txtR.Text, txtG.Text, txtB.Text)
End Sub

Private Sub cmdHTMLGen_Click()
    If Left$(txtHTML.Text, 1) = "#" Then txtHTML.Text = Mid$(txtHTML.Text, 2)
    
    txtValue.Text = HTMLToRGBColor(txtHTML.Text)
End Sub

Private Sub cmdDefaults_Click()
    If MessageBox.Show("Are you sure you want to restore the default color values?" & Global.VbCrLf &              "(All changes will be lost unless applied)", vbYesNo + vbExclamation) = vbYes Then
            
        Call LoadColors(New clsColor)
    End If
End Sub

Private Sub SaveColors(Optional sPath As String = Global.VbNullString)
    Dim objColor As clsColor
    
    If Len(sPath) = 0 Then
        Set objColor = g_Color
    Else
        Set objColor = New clsColor
    End If
    
    With objColor
        ' Form colors
        .ChannelLabelBack = mColors(0)
        .ChannelLabelText = mColors(1)
        .ChannelListBack = mColors(2)
        .ChannelListText = mColors(3)
        .ChannelListSelf = mColors(4)
        .ChannelListIdle = mColors(5)
        .ChannelListSquelched = mColors(6)
        .ChannelListOps = mColors(7)
        .ChannelListAdmin = mColors(8)
        .RTBBack = mColors(9)
        .SendBoxesBack = mColors(10)
        .SendBoxesText = mColors(11)

        ' RTB colors
        .TalkBotUsername = mColors(12)
        .TalkUsernameNormal = mColors(13)
        .TalkUsernameOp = mColors(14)
        .TalkUsernameAdmin = mColors(15)
        .TalkNormalText = mColors(16)
        .Carats = mColors(17)
        .EmoteText = mColors(18)
        .EmoteUsernames = mColors(19)
        .InformationText = mColors(20)
        .SuccessText = mColors(21)
        .ErrorMessageText = mColors(22)
        .TimeStamps = mColors(23)
        .ServerInfoText = mColors(24)
        .ConsoleText = mColors(25)
        .JoinText = mColors(26)
        .JoinUsername = mColors(27)
        .JoinedChannelName = mColors(28)
        .JoinedChannelText = mColors(29)
        .WhisperCarats = mColors(30)
        .WhisperText = mColors(31)
        .WhisperUsernames = mColors(32)
        
        .Save sPath
    End With
End Sub

Private Sub txtGreetVars_KeyDown(KeyCode As Short, Shift As Short)
    If KeyCode = vbKeyC And Shift = vbCtrlMask Then
        Clipboard.Clear
        Clipboard.SetText txtGreetVars.SelText
        KeyCode = 0
    End If
End Sub

Private Sub txtHashPath_GotFocus()
    txtHashPath.SelStart = 0
    txtHashPath.SelLength = Len(txtHashPath.Text)
End Sub

Private Sub txtHashPath_KeyDown(KeyCode As Short, Shift As Short)
    If KeyCode = vbKeyC And Shift = vbCtrlMask Then
        Clipboard.Clear
        Clipboard.SetText txtHashPath.SelText
        KeyCode = 0
    End If
End Sub

Private Sub txtIdleVars_KeyDown(KeyCode As Short, Shift As Short)
    If KeyCode = vbKeyC And Shift = vbCtrlMask Then
        Clipboard.Clear
        Clipboard.SetText txtIdleVars.SelText
        KeyCode = 0
    End If
End Sub

Private Sub txtValue_Change()
    On Error Resume Next
    lblEg.BackColor = Val(txtValue.Text)
End Sub

Private Sub cmdColorPicker_Click()
    cDLG.ShowColor
    txtValue.Text = cDLG.Color
End Sub


Sub ShowCurrentColor()
    On Error GoTo ShowCurrentColor_Error

    lblEg.BackColor = mColors(cboColorList.ListIndex)
    txtValue.Text = mColors(cboColorList.ListIndex)
    lblCurrentValue.Caption = mColors(cboColorList.ListIndex)

ShowCurrentColor_Exit:
    Exit Sub

ShowCurrentColor_Error:

    System.Diagnostics.Debug.WriteLine "Error " & Err.Number & " (" & Err.Description & ") in procedure ShowCurrentColor of Form frmSettings"
    Resume ShowCurrentColor_Exit
End Sub

Private Sub RecordCurrentColor()
    If cboColorList.ListIndex > -1 Then
        mColors(cboColorList.ListIndex) = Val(txtValue.Text)
        'Debug.Print "Recording current color."
    End If
End Sub

Private Sub cboColorList_GotFocus()
    ShowCurrentColor
End Sub

Private Sub cboColorList_Scroll()
    ShowCurrentColor
End Sub

Private Sub cboColorList_Click()
    ModifiedColors = True
    lblColorStatus.Caption = "Be sure to click 'Save Changes to This Color' before proceeding."
    ShowCurrentColor
End Sub



'##########################################
' ENABLE/DISABLE CODE
'##########################################

Private Sub chkUseProxies_Click()
    txtProxyIP.Enabled = chkUseProxies.Value
    txtProxyPort.Enabled = chkUseProxies.Value
    optSocks4.Enabled = chkUseProxies.Value
    optSocks5.Enabled = chkUseProxies.Value
    chkProxyBNLS.Enabled = CBool(cboConnMethod.ListIndex = 0) And chkUseProxies.Value
    chkProxyMCP.Enabled = chkUseRealm.Value And chkUseProxies.Value
End Sub

Private Sub chkUseRealm_Click()
    chkProxyMCP.Enabled = chkUseRealm.Value And chkUseProxies.Value
End Sub

Private Sub chkBackup_Click()
    txtBackupChan.Enabled = chkBackup.Value
End Sub

Private Sub chkIdlebans_click()
    chkIdleKick.Enabled = chkIdlebans.Value
    txtIdleBanDelay.Enabled = chkIdlebans.Value
End Sub

Private Sub chkIdles_Click()
    optMsg.Enabled = chkIdles.Value
    optUptime.Enabled = chkIdles.Value
    optMP3.Enabled = chkIdles.Value
    optQuote.Enabled = chkIdles.Value
    txtIdleWait.Enabled = chkIdles.Value
    txtIdleMsg.Enabled = (optMsg.Enabled And optMsg.Value)
End Sub

Private Sub optMsg_Click()
    txtIdleMsg.Enabled = True
End Sub

Private Sub optUptime_Click()
    txtIdleMsg.Enabled = False
End Sub

Private Sub optMP3_Click()
    txtIdleMsg.Enabled = False
End Sub

Private Sub optQuote_Click()
    txtIdleMsg.Enabled = False
End Sub

Sub optSTAR_Click()
    chkSHR.Visible = True
    chkSpawn.Enabled = True
    chkJPN.Visible = True
    txtCDKey.Enabled = False
    txtExpKey.Enabled = False
    chkUseRealm.Enabled = False
    If (chkSHR.Value) Then
        SetHashPath GetGamePath("RHSS")
        chkSpawn.Enabled = False
    ElseIf (chkJPN.Value) Then
        SetHashPath GetGamePath("RTSJ")
        txtCDKey.Enabled = True
    Else
        SetHashPath GetGamePath("RATS")
    End If
    chkUDP.Enabled = True
End Sub

Sub optWAR3_Click()
    chkSHR.Visible = False
    chkSpawn.Enabled = False
    chkJPN.Visible = False
    txtCDKey.Enabled = True
    txtExpKey.Enabled = False
    chkUseRealm.Enabled = False
    SetHashPath GetGamePath("3RAW")
    chkUDP.Enabled = False
End Sub

Sub optD2DV_Click()
    chkSHR.Visible = False
    chkSpawn.Enabled = False
    chkSpawn.Value = vbUnchecked
    chkJPN.Visible = False
    txtCDKey.Enabled = True
    txtExpKey.Enabled = False
    chkUseRealm.Enabled = True
    SetHashPath GetGamePath("VD2D")
    chkUDP.Enabled = False
End Sub

Sub optW2BN_Click()
    chkSHR.Visible = False
    chkSpawn.Enabled = True
    chkJPN.Visible = False
    txtCDKey.Enabled = True
    txtExpKey.Enabled = False
    chkUseRealm.Enabled = False
    SetHashPath GetGamePath("NB2W")
    chkUDP.Enabled = True
End Sub

Sub optSEXP_Click()
    chkSHR.Visible = False
    chkSpawn.Enabled = False
    chkSpawn.Value = vbUnchecked
    chkJPN.Visible = False
    txtCDKey.Enabled = False
    txtExpKey.Enabled = False
    chkUseRealm.Enabled = False
    SetHashPath GetGamePath("RATS")
    chkUDP.Enabled = True
End Sub

Sub optD2XP_Click()
    chkSHR.Visible = False
    chkSpawn.Enabled = False
    chkSpawn.Value = vbUnchecked
    chkJPN.Visible = False
    txtCDKey.Enabled = True
    txtExpKey.Enabled = True
    chkUseRealm.Enabled = True
    SetHashPath GetGamePath("PX2D")
    chkUDP.Enabled = False
End Sub

Sub optW3XP_Click()
    chkSHR.Visible = False
    chkSpawn.Enabled = False
    chkSpawn.Value = vbUnchecked
    chkJPN.Visible = False
    txtCDKey.Enabled = True
    txtExpKey.Enabled = True
    chkUseRealm.Enabled = False
    SetHashPath GetGamePath("PX3W")
    chkUDP.Enabled = False
End Sub

Sub optDRTL_Click()
    chkSHR.Visible = True
    chkSpawn.Enabled = False
    chkSpawn.Value = vbUnchecked
    chkJPN.Visible = False
    txtCDKey.Enabled = False
    txtExpKey.Enabled = False
    chkUseRealm.Enabled = False
    If (chkSHR.Value) Then
        SetHashPath GetGamePath("RHSD")
    Else
        SetHashPath GetGamePath("LTRD")
    End If
    chkUDP.Enabled = True
End Sub

Private Sub chkJPN_Click()
    Dim Checked As Boolean
    Checked = CBool(chkJPN.Value)
    txtCDKey.Enabled = Checked
    If (Checked) Then chkSHR.Value = vbUnchecked
    If (optSTAR.Value) Then
        If (Checked) Then
            SetHashPath GetGamePath("RTSJ")
        Else
            SetHashPath GetGamePath("RATS")
        End If
    End If
End Sub

Private Sub chkSHR_Click()
    Dim Checked As Boolean
    Checked = CBool(chkSHR.Value)
    If (Checked) Then chkJPN.Value = vbUnchecked
    If (optSTAR.Value) Then
        chkSpawn.Enabled = Not Checked
        txtCDKey.Enabled = (chkJPN.Value = vbChecked)
        If (Checked) Then
            SetHashPath GetGamePath("RHSS")
        Else
            SetHashPath GetGamePath("RATS")
        End If
    ElseIf (optDRTL.Value) Then
        If (Checked) Then
            SetHashPath GetGamePath("RHSD")
        Else
            SetHashPath GetGamePath("LTRD")
        End If
    End If
End Sub

Private Sub chkGreetMsg_Click()
    chkWhisperGreet.Enabled = chkGreetMsg.Value
    txtGreetMsg.Enabled = chkGreetMsg.Value
End Sub

Private Sub chkProtect_Click()
    txtProtectMsg.Enabled = chkProtect.Value
End Sub

Private Sub chkQuiet_Click()
    chkQuietKick.Enabled = chkQuiet.Value
End Sub

Private Sub chkPhrasebans_Click()
    chkPhraseKick.Enabled = chkPhrasebans.Value
End Sub

Private Sub chkPingBan_Click()
    txtPingLevel.Enabled = chkPingBan.Value
End Sub

'##########################################
' INIT SUBS
'##########################################

Private Sub InitAllPanels()
    InitConnBasic
    InitConnAdvanced
    InitIntGeneral
    InitIntChat
    InitIntFontsColors
    InitGenMod
    InitGenGreets
    InitGenIdles
    InitGenLogging
    InitGenCommands
    
    If Config.FileExists Then
        ShowPanel spConnectionConfig
        FirstRun = 1
    End If
End Sub

Private Sub InitConnBasic()
    Dim i As Short
    Dim AddCurrent As Boolean
    Dim Server As Object
    Dim Item As String, CurrentServer As String
    Dim AdditionalServerList As Collection
    
    txtUsername.Text = Config.Username
    txtPassword.Text = Config.Password
    txtCDKey.Text = Config.CDKey
    txtExpKey.Text = Config.ExpKey
    
    txtHomeChan.Text = Config.HomeChannel

    With cboServer
        ' add the default gateway options (translated on save)
        For Each Server In DefaultServers.Items()
            .AddItem Server
        Next
        
        ' get additional servers
        Set AdditionalServerList = ListFileLoad(GetFilePath(FILE_SERVER_LIST))
        
        ' if additional servers, add a blank line, then add them
        If AdditionalServerList.Count > 0 Then
            .AddItem ""
            
            For i = 1 To AdditionalServerList.Count
                .AddItem AdditionalServerList.Item(i)
            Next i
        End If
        
        ' check if "currently selected" is in list
        AddCurrent = True
        CurrentServer = Config.Server
        If DefaultServers.Exists(CurrentServer) Then
            CurrentServer = DefaultServers.Item(CurrentServer)
        End If
        
        For i = 0 To .ListCount - 1
            Item = .List(i)
            
            If StrComp(Item, CurrentServer, vbBinaryCompare) = 0 Then
                AddCurrent = False
                .ListIndex = i
            End If
        Next i
        
        ' if not, add it (first)
        If AddCurrent Then
            .AddItem Config.Server, 0
            .ListIndex = 0
        End If
    End With
    
    Select Case GetProductInfo(Config.Game).Code
        Case PRODUCT_STAR: Call optSTAR_Click: optSTAR.Value = True: chkSHR.Value = vbUnchecked: chkJPN.Value = vbUnchecked
        Case PRODUCT_SEXP: Call optSEXP_Click: optSEXP.Value = True
        Case PRODUCT_D2DV: Call optD2DV_Click: optD2DV.Value = True
        Case PRODUCT_D2XP: Call optD2XP_Click: optD2XP.Value = True
        Case PRODUCT_W2BN: Call optW2BN_Click: optW2BN.Value = True
        Case PRODUCT_WAR3: Call optWAR3_Click: optWAR3.Value = True
        Case PRODUCT_W3XP: Call optW3XP_Click: optW3XP.Value = True
        Case PRODUCT_DRTL: Call optDRTL_Click: optDRTL.Value = True: chkSHR.Value = vbUnchecked
        Case PRODUCT_DSHR: Call optDRTL_Click: optDRTL.Value = True: chkSHR.Value = vbChecked
        Case PRODUCT_SSHR: Call optSTAR_Click: optSTAR.Value = True: chkSHR.Value = vbChecked ' unchecks jpn
        Case PRODUCT_JSTR: Call optSTAR_Click: optSTAR.Value = True: chkJPN.Value = vbChecked ' unchecks shr
        Case Else:         Call optSTAR_Click: optSTAR.Value = True: chkSHR.Value = vbUnchecked: chkJPN.Value = vbUnchecked
    End Select
    
    chkSpawn.Value = Abs(Config.UseSpawn)
    chkUseRealm.Value = Abs(Config.UseD2Realms)
    
End Sub

Private Sub InitConnAdvanced()
    ' Connection method
    cboConnMethod.ListIndex = CInt(Abs(Not Config.UseBNLS))
    cboBNLSServer.Enabled = Abs(Config.UseBNLS)
    
    ' Set selected BNLS server
    If Config.BNLSFinder Then
        cboBNLSServer.ListIndex = 0
    ElseIf Len(Config.BNLSServer) = 0 Then
        cboBNLSServer.Text = BNLS_NOT_SET
    ElseIf Len(Config.BNLSServer) > 0 Then
        cboBNLSServer.ListIndex = GetBnlsIndex(Config.BNLSServer)
    End If
    
    chkConnectOnStartup.Value = Abs(Config.AutoConnect)
    txtReconDelay.Text = Config.ReconnectDelay
    If LenB(txtReconDelay.Text) = 0 Then txtReconDelay.Text = "300"
    txtReconDelayMax.Text = Config.ReconnectDelayMax
    If LenB(txtReconDelayMax.Text) = 0 Then txtReconDelayMax.Text = "3600"

    cboReconn.ListIndex = Config.ReconnectType
    txtReconDelay.Enabled = CBool(cboReconn.ListIndex > 0)
    txtReconDelayMax.Enabled = CBool(cboReconn.ListIndex > 1)
    
    txtEmail.Text = Config.RegisterEmailDefault
    
    cboSpoof.ListIndex = Config.PingSpoofing
    chkUDP.Value = Abs(Config.UseUDP)
    
    chkUseProxies.Value = Abs(Config.UseProxy)
    Call chkUseProxies_Click
    
    txtProxyPort.Text = Config.ProxyPort
    txtProxyIP.Text = Config.ProxyIP
    
    Select Case UCase$(Config.ProxyType)
        Case PROXY_SETTING_SOCKS5:
            optSocks5.Value = True
            optSocks4.Value = False
        Case PROXY_SETTING_SOCKS4:
            optSocks5.Value = False
            optSocks4.Value = True
    End Select
    
    chkProxyBNLS.Value = Abs(Config.ProxyBNLS)
    chkProxyMCP.Value = Abs(Config.ProxyMCP)
    
    ' Adjust "BNLS server" label 2 pixels down
    lblConn(1).Top = lblConn(1).Top + (2 * Screen.TwipsPerPixelY)
End Sub

Private Sub InitIntGeneral()
    chkSplash.Value = Abs(Config.ShowSplashScreen)
    chkShowNews.Value = Abs(Not Config.DisableNews)
    chkMinimizeOnStartup.Value = Abs(Config.MinimizeOnStartup)
    
    chkMinimizeToTray.Value = Abs(Config.MinimizeToTray)
    chkFlash.Value = Abs(Config.FlashOnEvents)
    
    chkShowPrefixBox.Value = Abs(Not Config.DisablePrefixBox)
    chkShowSuffixBox.Value = Abs(Not Config.DisableSuffixBox)
    
    chkWhisperPanelExpand.Value = Abs(Config.ShowWhisperBox)
    
    cboNaming.ListIndex = Config.NamespaceConvention
    chkD2Naming.Value = Abs(Config.UseD2Naming)
End Sub

Private Sub InitIntChat()
    chkUTF8.Value = Abs(Config.UseUTF8)
    chkURLDetect.Value = Abs(Config.UrlDetection)
    chkNameAutocomplete.Value = Abs(Config.NameAutoComplete)
    cboTimestamp.ListIndex = Config.TimestampMode
    
    chkJoinLeaves.Value = Abs(Config.ShowJoinLeaves)
    chkFilter.Value = Abs(Config.ChatFilters)
    chkJoinLeaves.Value = Abs(Config.ShowJoinLeaves)
    chkBanMessages.Value = Abs(Not Config.HideBanMessages)
    chkWhispersInChat.Value = Abs(Not Config.HideWhispersInMain)
    chkExtraServerMessages.Value = Abs(Not Config.HideExtraServerAlerts)
    chkMutualFriendAlerts.Value = Abs(Not Config.HideMutualFriendAlerts)
    
    chkUserListNameColor.Value = Abs(Config.NameColoring)
    chkShowChannelClans.Value = Abs(Not Config.HideClanDisplay)
    chkShowChannelPings.Value = Abs(Not Config.HidePingDisplay)
    chkShowUserGameStatsIcons.Value = Abs(Config.ShowStatsIcons)
    chkShowUserFlagsIcons.Value = Abs(Config.ShowFlagIcons)
    chkClanInvitations.Value = Abs(Not Config.IgnoreClanInvites)
    chkEnableFriendsList.Value = Abs(Config.FriendsListTab)
    chkShowOffline.Value = Abs(Config.ShowOfflineFriends)
End Sub

Private Sub InitIntFontsColors()
    txtChatFont.Text = frmChat.rtbChat.Font.Name
    InitChatFont = txtChatFont.Text
    
    txtChanFont.Text = frmChat.lvChannel.Font.Name
    InitChanFont = txtChanFont.Text
    
    txtChatSize.Text = CInt(frmChat.rtbChat.Font.Size)
    InitChatSize = CInt(frmChat.rtbChat.Font.Size)
    
    txtChanSize.Text = CInt(frmChat.lvChannel.Font.Size)
    InitChanSize = CInt(frmChat.lvChannel.Font.Size)
    
    cboColorList.ListIndex = 0
End Sub

Private Sub InitGenMod()
    chkIPBans.Value = Abs(Config.IPBans)
    chkPlugban.Value = Abs(Config.UDPBan)
    chkKOY.Value = Abs(Config.KickOnYell)
    chkBanEvasion.Value = Abs(Config.BanEvasion)
    
    chkQuiet.Value = Abs(Config.QuietTime)
    chkQuietKick.Value = Abs(Config.QuietTimeKick)
    Call chkQuiet_Click
    
    chkPhrasebans.Value = Abs(Config.PhraseBans)
    chkPhraseKick.Value = Abs(Config.PhraseKick)
    Call chkPhrasebans_Click
    
    chkPingBan.Value = Abs(Config.PingBan)
    txtPingLevel.Text = Config.PingBanLevel
    Call chkPingBan_Click
    
    chkProtect.Value = Abs(Config.ChannelProtection)
    txtProtectMsg.Text = Config.ChannelProtectionMessage
    Call chkProtect_Click
    
    chkIdlebans.Value = Abs(Config.IdleBan)
    chkIdleKick.Value = Abs(Config.IdleBanKick)
    txtIdleBanDelay.Text = Config.IdleBanDelay
    Call chkIdlebans_click
    
    ' grab client ban settings from database
    chkCBan(SC).Value = Abs(IsClientBanned(PRODUCT_STAR))
    chkCBan(BW).Value = Abs(IsClientBanned(PRODUCT_SEXP))
    chkCBan(D2).Value = Abs(IsClientBanned(PRODUCT_D2DV))
    chkCBan(D2X).Value = Abs(IsClientBanned(PRODUCT_D2XP))
    chkCBan(W2).Value = Abs(IsClientBanned(PRODUCT_W2BN))
    chkCBan(W3).Value = Abs(IsClientBanned(PRODUCT_WAR3))
    chkCBan(W3X).Value = Abs(IsClientBanned(PRODUCT_W3XP))

    chkPeonbans.Value = Abs(Config.PeonBan)
    
    txtBanD2.Text = Config.LevelBanD2
    txtBanW3.Text = Config.LevelBanW3
    txtLevelBanMsg.Text = Config.LevelBanMessage
End Sub

Private Sub InitGenLogging()
    Select Case Config.LoggingMode
        Case 0:
            cboLogging.ListIndex = 2
        Case 1:
            cboLogging.ListIndex = 1
        Case Else:
            cboLogging.ListIndex = 0
    End Select
    
    chkLogDBActions.Value = Abs(Config.LogDBActions)
    chkLogAllCommands.Value = Abs(Config.LogCommands)

    txtMaxBackLogSize.Text = Config.MaxBacklogSize
    txtMaxLogSize.Text = Config.MaxLogFileSize
End Sub

Private Sub InitGenGreets()
    txtGreetMsg.Text = Config.GreetMessageText
    chkGreetMsg.Value = Abs(Config.GreetMessage)
    Call chkGreetMsg_Click
    
    chkWhisperGreet.Value = Abs(Config.WhisperGreet)
    
    chkMail.Value = Abs(Config.BotMail)
End Sub

Private Sub InitGenIdles()
    txtIdleWait.Text = (Config.IdleMessageDelay / 2)
    
    Select Case Config.IdleMessageType
        Case "msg", Global.VbNullString
            optMsg.Value = True
            Call optMsg_Click
        Case "quote"
            optQuote.Value = True
            Call optQuote_Click
        Case "uptime"
            optUptime.Value = True
            Call optUptime_Click
        Case "mp3"
            optMP3.Value = True
            Call optMP3_Click
        Case Else
            optMsg.Value = True
            Call optMsg_Click
    End Select
    
    txtIdleMsg.Text = Config.IdleMessageText
    If LenB(txtIdleMsg.Text) = 0 Then txtIdleMsg.Text = "/me is a %v by Stealth - http://www.stealthbot.net"
    
    chkIdles.Value = Abs(Config.IdleMessage)
    Call chkIdles_Click
    
End Sub

Private Sub InitGenCommands()
    chkAllowMP3.Value = Abs(Config.Mp3Commands)
    chkPAmp.Value = Abs(Config.ProfileAmp)

    chkWhisperCmds.Value = Abs(Config.WhisperCommands)
    
    txtOwner.Text = Config.BotOwner
    txtTrigger.Text = Config.Trigger
    
    chkBackup.Value = Abs(Config.UseBackupChannel)
    Call chkBackup_Click
    txtBackupChan.Text = Config.BackupChannel
End Sub

' END INIT SUBS


Function CDKeyReplacements(ByVal inString As String) As String
    inString = Replace(inString, "-", "")
    inString = Replace(inString, " ", "")
    CDKeyReplacements = Trim$(inString)
End Function

' Returns true if the client is banned
Private Function IsClientBanned(ByVal sProductCode As String) As Boolean
    IsClientBanned = (InStr(1, Database.GetAccess(sProductCode, DB_TYPE_GAME).Flags, "B",          vbBinaryCompare) > 0)
End Function

Private Sub SaveClientBans()
    Dim Clients(6)  As String
    Dim i           As Short          ' counters
    Dim bChanged    As Boolean          ' TRUE if changes have been made for a single entry
    Dim bNeedSave   As Boolean          ' TRUE if anyt entry was changed
    
    Dim oEntry      As clsDBEntryObj
    Dim eAction     As enuDBActions
    
    Clients(SC) = PRODUCT_STAR
    Clients(BW) = PRODUCT_SEXP
    Clients(D2) = PRODUCT_D2DV
    Clients(D2X) = PRODUCT_D2XP
    Clients(W3) = PRODUCT_WAR3
    Clients(W3X) = PRODUCT_W3XP
    Clients(W2) = PRODUCT_W2BN

    For i = chkCBan.LBound To chkCBan.UBound
        ' Get the entry
        Set oEntry = Database.GetEntry(Clients(i), DB_TYPE_GAME)
        
        ' Is the ban enabled?
        If (chkCBan(i).Value = 1) Then
            ' Is there an existing entry for this game?
            If oEntry Is Nothing Then
                ' Nope, create a new one.
                Set oEntry = Database.CreateNewEntry(Clients(i), , DB_TYPE_GAME)
                oEntry.Flags = "B"
                Call Database.AddEntry(oEntry)
                
                eAction = AddEntry
                bChanged = True
            Else
                ' Does the entry need the B flag?
                If Not oEntry.HasFlag("B") Then
                    oEntry.Flags = oEntry.Flags & "B"
                    
                    eAction = ModEntry
                    bChanged = True
                End If
            End If
        Else
            If Not (oEntry Is Nothing) Then
                With oEntry
                
                    ' Will something be left after we remove this flag?
                    If Len(.Flags) > 1 Or .Rank > 0 Or .Groups.Count > 0 Then
                        ' If the entry has the B flag, remove it.
                        If .HasFlag("B") Then
                            .Flags = Replace(.Flags, "B", Global.VbNullString)
                        
                            eAction = ModEntry
                            bChanged = True
                        End If
                    Else
                        ' Remove the entry
                        Call Database.RemoveEntry(oEntry)
                        eAction = RemEntry
                        bChanged = True
                    End If
                End With
            End If
        End If
        
        ' Log this change if it was made.
        If bChanged Then
            bNeedSave = True
            
            ' Update metadata
            With oEntry
                .ModifiedBy = Database.GetConsoleAccess().Username
                .ModifiedOn = Now()
            End With
            
            ' Log actions
            If Config.LogDBActions Then
                Call LogDbAction(eAction, oEntry.ModifiedBy, oEntry.Name, oEntry.EntryType, oEntry.Rank, oEntry.Flags)
            End If
        End If
        
        ' Reset change tracker
        bChanged = False
          
    Next i
    
    ' Save the database
    If bNeedSave Then
        Call Database.Save
    End If
End Sub

Sub SaveFontSettings()
    Dim ResizeChatElements As Boolean
    Dim ResizeChannelElements As Boolean
    
    If (StrComp(InitChatFont, txtChatFont.Text, vbTextCompare) <> 0) Then
        Config.ChatFont = txtChatFont.Text
        
        'frmChat.rtbChat.Font.Name = Config.ChatFont
        frmChat.cboSend.Font.Name = Config.ChatFont
        frmChat.txtPre.Font.Name = Config.ChatFont
        frmChat.txtPost.Font.Name = Config.ChatFont
        'frmChat.rtbWhispers.Font.Name = Config.ChatFont
        ResizeChatElements = True
    End If
    
    If Not InitChatSize = CInt(txtChatSize.Text) Then
        Config.ChatFontSize = Val(txtChatSize.Text)
        
        'frmChat.rtbChat.Font.Size = Config.ChatFontSize
        frmChat.cboSend.Font.Size = Config.ChatFontSize
        frmChat.txtPre.Font.Size = Config.ChatFontSize
        frmChat.txtPost.Font.Size = Config.ChatFontSize
        'frmChat.rtbWhispers.Font.Size = Config.ChatFontSize
        ResizeChatElements = True
    End If
    
    If (StrComp(InitChanFont, txtChanFont.Text, vbTextCompare) <> 0) Then
        Config.ChannelListFont = txtChanFont.Text
        
        frmChat.lvChannel.Font.Name = Config.ChannelListFont
        frmChat.lvClanList.Font.Name = Config.ChannelListFont
        frmChat.lvFriendList.Font.Name = Config.ChannelListFont
        frmChat.ListviewTabs.Font.Name = Config.ChannelListFont
        frmChat.lblCurrentChannel.Font.Name = Config.ChannelListFont
        ResizeChannelElements = True
    End If
    
    If Not InitChanSize = CInt(txtChanSize.Text) Then
        Config.ChannelListFontSize = Val(txtChanSize.Text)
        
        frmChat.lvChannel.Font.Size = Config.ChannelListFontSize
        frmChat.lvClanList.Font.Size = Config.ChannelListFontSize
        frmChat.lvFriendList.Font.Size = Config.ChannelListFontSize
        frmChat.ListviewTabs.Font.Size = Config.ChannelListFontSize
        frmChat.lblCurrentChannel.Font.Size = Config.ChannelListFontSize
        ResizeChannelElements = True
    End If
    
    If ResizeChannelElements Then
        Dim lblHeight As Single
        
        frmChat.lblCurrentChannel.AutoSize = True
        lblHeight = frmChat.lblCurrentChannel.Height + 40
        frmChat.lblCurrentChannel.AutoSize = False
        frmChat.lblCurrentChannel.Height = lblHeight
        ResizeChatElements = True
    End If
    
    If ResizeChatElements Then
        Call ChangeRTBFont(frmChat.rtbChat, Config.ChatFont, Config.ChatFontSize)
        Call ChangeRTBFont(frmChat.rtbWhispers, Config.ChatFont, Config.ChatFontSize)
        
        frmChat.Form_Resize
    End If
End Sub

Private Sub ChangeRTBFont(rtb As RichTextBox, ByVal NewFont As String, ByVal NewSize As Short)
    Dim tmpBuffer As String
    
    With rtb
        .SelStart = 0
        .SelLength = Len(.Text)
        .SelFontSize = NewSize
        .SelFontName = NewFont
        tmpBuffer = .TextRTF
        .Text = Global.VbNullString
        .Font.Name = NewFont
        .Font.Size = NewSize
        .TextRTF = tmpBuffer
        .SelStart = Len(.Text)
    End With
End Sub

Sub LoadColors(Optional ByRef objColors As clsColor = Nothing)
    Dim iListIndex As Short
    iListIndex = cboColorList.ListIndex
    
    ReDim mColors(0)
    cboColorList.Clear
    
    If objColors Is Nothing Then
        Set objColors = g_Color
    End If
    
    With objColors
        ' Form colors
        CAdd "Current Channel Label | Background", .ChannelLabelBack
        CAdd "Current Channel Label | Text", .ChannelLabelText
        CAdd "Channel List | Background", .ChannelListBack
        CAdd "Channel List | Normal Users", .ChannelListText
        CAdd "Channel List | Self", .ChannelListSelf
        CAdd "Channel List | Idle Users", .ChannelListIdle
        CAdd "Channel List | Squelched Users", .ChannelListSquelched
        CAdd "Channel List | Operators", .ChannelListOps
        CAdd "Channel List | Admins", .ChannelListAdmin
        CAdd "Chat Window | Background", .RTBBack
        CAdd "Send Boxes | Background", .SendBoxesBack
        CAdd "Send Boxes | Text", .SendBoxesText

        ' RTB colors
        CAdd "Talk - Bot Username", .TalkBotUsername, 1
        CAdd "Talk - Normal Usernames", .TalkUsernameNormal, 1
        CAdd "Talk - Op Usernames", .TalkUsernameOp, 1
        CAdd "Talk - Admin Usernames", .TalkUsernameAdmin, 1
        CAdd "Talk - Normal Text", .TalkNormalText, 1
        CAdd "Talk - Carat Color", .Carats, 1
        CAdd "Emote - Text", .EmoteText, 1
        CAdd "Emote - Username", .EmoteUsernames, 1
        CAdd "Information - Neutral", .InformationText, 1
        CAdd "Information - Success", .SuccessText, 1
        CAdd "Information - Errors", .ErrorMessageText, 1
        CAdd "Information - Timestamps", .TimeStamps, 1
        CAdd "Information - Server Information", .ServerInfoText, 1
        CAdd "Information - Console Messages", .ConsoleText, 1
        CAdd "Join/Leave - Text", .JoinText, 1
        CAdd "Join/Leave - Username", .JoinUsername, 1
        CAdd "Channel Join - Name", .JoinedChannelName, 1
        CAdd "Channel Join - Text", .JoinedChannelText, 1
        CAdd "Whisper - Carat Color", .WhisperCarats, 1
        CAdd "Whisper - Text", .WhisperText, 1
        CAdd "Whisper - Usernames", .WhisperUsernames, 1
    End With
    
    cboColorList.ListIndex = iListIndex
End Sub

Private Function StringToNumber(ByVal sNumber As String, Optional ByVal lDefault As Integer = 0) As Integer
    sNumber = Trim$(sNumber)
    
    If IsNumeric(sNumber) Then
        StringToNumber = CLng(sNumber)
    Else
        StringToNumber = lDefault
    End If
    
    Exit Function
    
ERROR_HANDLER:
    If Err.Number = 6 Then
        StringToNumber = lDefault
    End If
    Exit Function
End Function





End Class
End Namespace
