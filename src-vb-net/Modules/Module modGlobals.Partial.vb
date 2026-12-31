Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modGlobals
'modGlobals - global variables
    Option Explicit On

Public CVERSION As String

Public Config As New clsConfig
Public Database As New clsDatabase

'Timer variables
Public ReconnectTimerID As Integer
Public SCReloadTimerID As Integer
Public QueueTimerID As Integer

Public LogPacketTraffic As Boolean
Public cfgVersion As Integer

Public VoteInitiator As udtUserAccess
Public ProductList(12) As udtProductInfo

Public g_Queue As New clsQueue
Public g_OSVersion As New clsOSVersion
Public SharedScriptSupport As New clsScriptSupportClass
Public ReceiveBuffer(1 To 3) As clsDataBuffer
Public ProxyConnInfo(1 To 3) As udtProxyConnectionInfo

Public ConfigOverride As String
Public CommandLine As String
Public lLauncherVersion As Integer

Public g_Connected As Boolean
Public g_ConnectionAlive As Boolean
Public g_Online As Boolean

Public g_Quotes As New clsQuotesObj
Public g_Logger As New clsLogger
Public g_BNCSQueue As New clsBNCSQueue
Public g_Channel As clsChannelObj
Public g_Friends As Collection
Public g_Clan As clsClanObj
Public g_Color As clsColor

Public AutoReconnectActive As Boolean
Public AutoReconnectTry    As Integer
Public AutoReconnectTicks  As Integer
Public AutoReconnectIn     As Integer

'To determine when to reset the BNLS list for the auto-BNLS server locator
Public BNLSFinderGotList   As Boolean
Public BNLSFinderEntries() As String
Public BNLSFinderIndex     As Short
Public BNLSFinderLatest    As String

Public Const ERROR_FINDBNLSSERVER As Short = 12345



'VARIABLES
Public CurrentUsername As String
Public Protect As Boolean
Public QC(1 To 9) As String
Public ServerRequests() As udtServerRequest

Public JoinMessagesOff As Boolean
Public Filters As Boolean
Public mail As Boolean
Public ProtectMsg As String

Public LastWhisper As String
Public LastWhisperFromTime As Date
Public LastWhisperTo As String
Public Caching As Boolean
Public Dii As Boolean
Public MyFlags As Integer
Public BanCount As Short
Public g_request_receipt As Boolean

Public WatchUser As String
Public BotVars As clsBotVars

Public colLastSeen As Collection
Public colProfiles As Collection

'ARRAYS
Public Phrases() As String
Public PhraseBans As Boolean
Public Catch() As String
Public gBans() As udtBanList
Public gOutFilters() As udtOutFilters
Public gFilters() As String
Public g_Blocklist() As String

Public AutoModSafelistValue As Short

Public ExReconTicks As Integer
Public ExReconMinutes As Integer

Public VoteDuration As Short
Public ListToolTip As clsCTooltip


'cboSend_KeyEvents
Public MatchIndex  As Integer



Public Function isDebug() As Boolean
    If (MDebug("all")) Then
        isDebug = True
    End If
End Function

End Module
End Namespace
