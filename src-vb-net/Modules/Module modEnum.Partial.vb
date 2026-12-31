Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modEnum
    Option Explicit On

'modEnum - project StealthBot
'February 2004 - Stealth [stealth at stealthbot dot net]


'UDTS
Public Structure udtChanList
    Current         As String
    Flags           As Integer
    Designated      As String
    staticDesignee  As String
End Structure

Public Structure udtOutFilters
    ofFind      As String
    ofReplace   As String
End Structure

Public Structure udtBanList
    Username        As String
    UsernameActual  As String
    cOperator       As String
End Structure

Public Structure udtAutoRespond
    Check As String
    Reply As String
End Structure

Public Structure udtProductInfo
    Code As String
    ShortCode As String
    KeyCount As Short
    FullName As String
    ChannelName As String
    BNLS_ID As Integer
    LogonSystem As Integer
    VersionByte As Integer
End Structure

Public Structure udtCustomCommandData
    reqAccess   As Short
    Query       As String * 20
    Action      As String * 500
End Structure

Public Structure udtUserAccess
    Username        As String
    Rank            As Short
    Flags           As String
    Groups          As Collection
    BanMessage      As String
End Structure

'Public Type udtQueue
'    Message     As String
'    Priority    As Byte
'End Type

Public Structure udtMail
    To      As String * 30
    From    As String * 30
    Message As String * 225
End Structure

Public Structure udtProxyConnectionInfo
    ' config
    ServerType As enuServerTypes
    UseProxy As Boolean
    ProxyIP As String
    ProxyPort As Integer
    Version As Byte
    Username As String
    Password As String
    
    ' status
    IsUsingProxy As Boolean
    Status As enuProxyStatus
    RemoteHost As String
    RemoteHostIP As String
    RemotePort As Integer
    RemoteResolveHost As Boolean
End Structure

Public Structure udtServerRequest
    ResponseReceived As Boolean
    HandlerType As enuServerRequestHandlerType
    Command As clsCommandObj
    PacketID As Byte
    PacketCommand As Byte
    Cookie As Integer
    Tag As Object
End Structure

Public Enum enuClanResponseValue
    clresSuccess = 0
    clresNameInUse = 1
    clresTooSoon = 2
    clresNotEnoughMembers = 3
    clresDecline = 4
    clresUnavailable = 5
    clresAccept = 6
    clresNotAuthorized = 7
    clresNotAllowed = 8
    clresIsFull = 9
    clresBadTag = 10
    clresBadName = 11
    clresUserNotFound = 12
End Enum

Public Enum enuClanRank
    clrankRecruit = 0
    clrankPeon = 1
    clrankGrunt = 2
    clrankShaman = 3
    clrankChieftain = 4
End Enum
   
Public Structure FLASHWINFO
    cbSize      As Integer
    hWnd        As Integer
    dwFlags     As Integer
    uCount      As Integer
    dwTimeout   As Integer
End Structure

Public Structure POINTAPI
    x As Integer
    y As Integer
End Structure

Public Structure LVHITTESTINFO
    pt As POINTAPI
    Flags As Integer
    iItem As Integer
    iSubItem As Integer
End Structure

Public Enum inetQueueModes
    inqReset = 0
    inqAdd = 1
    inqGet = 2
End Enum

Public Enum enuProxyStatus
    psNotConnected = 0
    psRequestingMethod = 1
    psLoggingOn = 2
    psRequestingConn = 3
    psOnline = 4
End Enum

Public Enum enuWebProfileTypes
    W3XP = 1
    WAR3 = 2
End Enum

Public Enum eCharacterTypes
    Unknown& = &H0
    Amazon& = &H1
    Sorceress& = &H2
    Necromancer& = &H3
    Paladin& = &H4
    Barbarian& = &H5
    Druid& = &H6
    Assassin& = &H7
End Enum

Public Enum enuSettingsPanels
    spSplash = 0
    spConnectionConfig = 1
    spConnectionAdvanced = 2
    spInterfaceGeneral = 3
    spInterfaceChat = 4
    spInterfaceFontsColors = 5
    spGenModeration = 6
    spGenGreets = 7
    spGenIdles = 8
    spGenCommands = 9
    spGenLogging = 10
End Enum

Public Enum enuDBActions
    AddEntry = 1
    RemEntry = 2
    ModEntry = 3
End Enum

Public Enum enuServerRequestHandlerType
    reqInternal = 1
    reqUserInterface = 2
    reqScriptingCall = 3
    reqUserCommand = 4
End Enum

Public Enum enuSHA1Type
    ' standard SHA1
    shaStandard = 0
    ' standard SHA1 with 5 longs reverse endian (Warden)
    shaStandardRevEndian = 1
    ' broken SHA1 (OLS passwords & keys)
    shaBrokenROL = 2
End Enum
End Module
End Namespace
