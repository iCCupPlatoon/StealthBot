Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Class clsDataStorage
    Option Explicit On
Private m_lNLSHandle As Integer

Private m_ServerToken         As Integer
Private m_ClientToken         As Integer
Private m_lLogonType          As Integer
Private m_UDPValue            As Integer
Private m_CRevFileTime        As String
Private m_CRevFileName        As String
Private m_CRevSeed            As String
Private m_CRevVersion         As Integer
Private m_CRevChecksum        As Integer
Private m_CRevResult          As String
Private m_ServerSig           As String
Private m_EmailRegDelay       As Boolean
Private m_NLS                 As clsNLS
Private m_MCPHandler          As clsMCPHandler
Private m_FirstTimeChat       As Boolean
Private m_AccountEntry        As Boolean
Private m_AccountEntryPending As Boolean
Private m_LastPingResponse    As Decimal

Public Sub List()
    With frmChat
        .AddChat g_Color.ErrorMessageText, StringFormat("Logon Type:   0x{0}", ZeroOffset(LogonType, 8))
        .AddChat g_Color.ErrorMessageText, StringFormat("Server Token: 0x{0}", ZeroOffset(ServerToken, 8))
        .AddChat g_Color.ErrorMessageText, StringFormat("Client Token: 0x{0}", ZeroOffset(ClientToken, 8))
        .AddChat g_Color.ErrorMessageText, StringFormat("UDP Value:    0x{0}", ZeroOffset(UDPValue, 8))
        .AddChat g_Color.ErrorMessageText, "CRev Info: "
        .AddChat g_Color.ErrorMessageText, StringFormat("  FileTime: {0}", CRevFileTime)
        .AddChat g_Color.ErrorMessageText, StringFormat("  FileName: {0}", CRevFileName)
        .AddChat g_Color.ErrorMessageText, StringFormat("  Seed:     {0}", IIf(InStr(1, CRevSeed, "A=", vbTextCompare) = 0, StrToHex(CRevSeed), CRevSeed))
        .AddChat g_Color.ErrorMessageText, StringFormat("  Version:  0x{0}", ZeroOffset(CRevVersion, 8))
        .AddChat g_Color.ErrorMessageText, StringFormat("  Checksum: 0x{0}", ZeroOffset(CRevChecksum, 8))
        .AddChat g_Color.ErrorMessageText, StringFormat("  Result:   {0}", IIf(InStr(1, CRevSeed, "A=", vbTextCompare) = 0, StrToHex(CRevResult), CRevResult))
        '.AddChat g_Color.ErrorMessageText, StringFormat("MCP Data:{0}{1}", vbNewLine, DebugOutput(m_MCPData))
    End With
End Sub

Public Sub Reset()
    m_ServerToken = 0
    m_ClientToken = 0
    m_lLogonType = 0
    m_UDPValue = 0
    m_CRevFileTime = Global.VbNullString
    m_CRevFileName = Global.VbNullString
    m_CRevSeed = Global.VbNullString
    m_CRevVersion = 0
    m_CRevChecksum = 0
    m_CRevResult = Global.VbNullString
    m_ServerSig = Global.VbNullString
    m_EmailRegDelay = False
    Set m_MCPHandler = Nothing
    Set m_NLS = Nothing
    m_FirstTimeChat = False
    m_AccountEntry = False
    m_AccountEntryPending = False
    m_LastPingResponse = 0
End Sub

Public Property Get LogonType() As Integer
    LogonType = m_lLogonType
End Property
Public Property Let LogonType(ByVal lLogonType As Integer)
    m_lLogonType = lLogonType
End Property

Public Property Let ServerToken(lData As Integer)
    m_ServerToken = lData
End Property
Public Property Get ServerToken() As Integer
    ServerToken = m_ServerToken
End Property

Public Property Let ClientToken(lData As Integer)
    m_ClientToken = lData
End Property
Public Property Get ClientToken() As Integer
    ' keep 32-bit GTC as it's used as a cookie and it doesn't matter the value
    If (m_ClientToken = 0) Then m_ClientToken = GetTickCount()
    ClientToken = m_ClientToken
End Property

Public Property Let UDPValue(lData As Integer)
    m_UDPValue = lData
End Property
Public Property Get UDPValue() As Integer
    UDPValue = m_ServerToken
End Property

Public Property Let CRevFileTime(sData As String)
    m_CRevFileTime = sData
End Property
Public Property Get CRevFileTimeRaw() As String
    CRevFileTimeRaw = m_CRevFileTime
End Property
Public Property Get CRevFileTime() As String
    Dim ft As FILETIME
    Dim st As SYSTEMTIME
    
    If (Not Len(m_CRevFileTime) = 8) Then
        m_CRevFileTime = Left$(StringFormat("{0}{1}", m_CRevFileTime, String$(8, Chr$(0))), 8)
    End If
    CopyMemory ft, ByVal m_CRevFileTime, 8
    
    FileTimeToSystemTime ft, st
    With st
        CRevFileTime = StringFormat("{0}/{1}/{2} {3}:{4}:{5}",  
            .wMonth, .wDay, .wYear, .wHour, .wMinute, .wSecond)
    End With
End Property

Public Property Let CRevFileName(sData As String)
    m_CRevFileName = sData
End Property
Public Property Get CRevFileName() As String
    CRevFileName = m_CRevFileName
End Property

Public Property Let CRevSeed(sData As String)
    m_CRevSeed = sData
End Property
Public Property Get CRevSeed() As String
    CRevSeed = m_CRevSeed
End Property

Public Property Let CRevResult(sData As String)
    m_CRevResult = sData
End Property
Public Property Get CRevResult() As String
    CRevResult = m_CRevResult
End Property

Public Property Let CRevVersion(lData As Integer)
    m_CRevVersion = lData
End Property
Public Property Get CRevVersion() As Integer
    CRevVersion = m_CRevVersion
End Property

Public Property Let CRevChecksum(lData As Integer)
    m_CRevChecksum = lData
End Property
Public Property Get CRevChecksum() As Integer
    CRevChecksum = m_CRevChecksum
End Property

Public Property Let ServerSig(sData As String)
    m_ServerSig = sData
End Property
Public Property Get ServerSig() As String
    ServerSig = m_ServerSig
End Property

Public Property Let WaitingForEmail(bData As Boolean)
    m_EmailRegDelay = bData
End Property
Public Property Get WaitingForEmail() As Boolean
    WaitingForEmail = m_EmailRegDelay
End Property

Public Property Get NLS() As clsNLS
    If (m_NLS Is Nothing) Then Set m_NLS = New clsNLS
    Set NLS = m_NLS
End Property

Public Property Set MCPHandler(oData As clsMCPHandler)
    Set m_MCPHandler = oData
End Property
Public Property Get MCPHandler() As clsMCPHandler
    Set MCPHandler = m_MCPHandler
End Property

Public Property Let EnteredChatFirstTime(bData As Boolean)
    m_FirstTimeChat = bData
End Property
Public Property Get EnteredChatFirstTime() As Boolean
    EnteredChatFirstTime = m_FirstTimeChat
End Property

Public Property Let AccountEntry(bData As Boolean)
    m_AccountEntry = bData
End Property
Public Property Get AccountEntry() As Boolean
    AccountEntry = m_AccountEntry
End Property

Public Property Let AccountEntryPending(bData As Boolean)
    m_AccountEntryPending = bData
End Property
Public Property Get AccountEntryPending() As Boolean
    AccountEntryPending = m_AccountEntryPending
End Property

Public Property Let LastPingResponse(dData As Decimal)
    m_LastPingResponse = dData
End Property
Public Property Get LastPingResponse() As Decimal
    LastPingResponse = m_LastPingResponse
End Property

Protected Overrides Sub Finalize()
    Reset
End Sub
End Class
End Namespace
