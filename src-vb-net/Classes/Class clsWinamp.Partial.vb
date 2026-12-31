Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Class clsWinamp

    Option Explicit On

' Windows API Functions
Private Declare Function OpenProcess(ByVal dwDesiredAccess As Short, ByVal blnheritHandle As Short, ByVal dwAppProcessId As Short) As Short  '\ VB6: Declare Function "OpenProcess" Lib "kernel32"
Private Declare Function CloseHandle(ByVal hObject As Short) As Short  '\ VB6: Declare Function "CloseHandle" Lib "kernel32"
Private Declare Function ReadProcessMemory(ByVal hProcess As Short, ByVal lpBaseAddress As Short, ByVal lpBuffer As String, ByVal nSize As Short, ByRef lpNumberOfBytesWritten As Short) As Short  '\ VB6: Declare Function "ReadProcessMemory" Lib "kernel32"
Private Declare Function GetWindowThreadProcessId(ByVal hWnd As Short, ByRef lpdwProcessId As Short) As Short  '\ VB6: Declare Function "GetWindowThreadProcessId" Lib "user32"
Private Declare Function FindWindowA(ByVal lpClassName As String, ByVal lpWindowName As String) As Short  '\ VB6: Declare Function "FindWindow" Lib "user32"
Private Declare Function SendMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As Short) As Short  '\ VB6: Declare Function "SendMessage" Lib "user32"
Private Declare Function IsWindow(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "IsWindow" Lib "user32"
Private Declare Function GetWindowTextA(ByVal hWnd As Short, ByVal lpString As String, ByVal cch As Short) As Short  '\ VB6: Declare Function "GetWindowText" Lib "user32"
Private Declare Function GetWindowTextLengthA(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "GetWindowTextLength" Lib "user32"
Private Declare Function PostMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As Short) As Short  '\ VB6: Declare Function "PostMessage" Lib "user32"
Private Declare Function SendMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As String) As Short  '\ VB6: Declare Function "SendMessageByString" Lib "user32"
Private Declare Function FindWindowExA(ByVal hWnd1 As Short, ByVal hWnd2 As Short, ByVal lpsz1 As String, ByVal lpsz2 As String) As Short  '\ VB6: Declare Function "FindWindowEx" Lib "user32"

Private Const WA_DEFAULT_PATH As String = "C:\Program Files\Winamp\winamp.exe"

Private Const WM_COMMAND = &H111                     'Used in SendMessage call
Private Const WM_USER = &H400                        'Used in SendMessage call
Private Const PROCESS_VM_READ = (&H10)
Private Const WM_LBUTTONDBLCLK = &H203
Private Const WM_COPYDATA = &H4A

'--------------------------------------'
'         User Message Constants       '
'--------------------------------------'
Private Const WA_GETVERSION = 0
Private Const WA_CLEARPLAYLIST = 101
Private Const WA_GETSTATUS = 104
Private Const WA_GETTRACKPOSITION = 105
Private Const WA_GETTRACKLENGTH = 105
Private Const WA_SEEKTOPOSITION = 106
Private Const WA_SETVOLUME = 122
Private Const WA_SETBALANCE = 123
Private Const WA_GETEQDATA = 127
Private Const WA_SETEQDATA = 128
Private Const WA_SENDCUSTOMDATA = 273

'--------------------------------------'
'      Command Message Constants       '
'--------------------------------------'
Private Const WM_WA_IPC = 1024
Private Const IPC_SETPLAYLISTPOS = 121
Private Const IPC_SETVOLUME = 122
Private Const IPC_GETLISTLENGTH = 124
Private Const IPC_GETLISTPOS& = 125
Private Const IPC_GETPLAYLISTTITLE& = 212
Private Const IPC_GET_SHUFFLE = 250
Private Const IPC_GET_REPEAT = 251
Private Const IPC_SET_SHUFFLE = 252
Private Const IPC_SET_REPEAT = 253
Private Const IPC_GET_EXTENDED_FILE_INFO = 290
Private Const WA_STOPAFTERTRACK = 40157
Private Const WA_FASTFORWARD = 40148 '5 secs
Private Const WA_FASTREWIND = 40144  '5 secs
Private Const WA_PLAYLISTHOME = 40154
Private Const WA_PLAYLISTEND = 40158
Private Const WA_DIALOGOPENFILE = 40029
Private Const WA_DIALOGOPENURL = 40155
Private Const WA_DIALOGFILEINFO = 40188
Private Const WA_TIMEDISPLAYELAPSED = 40037
Private Const WA_TIMEDISPLAYREMAINING = 40038
Private Const WA_TOGGLEPREFERENCES = 40012
Private Const WA_DIALOGVISUALOPTIONS = 40190
Private Const WA_DIALOGVISUALPLUGINOPTIONS = 40191
Private Const WA_STARTVISUALPLUGIN = 40192
Private Const WA_TOGGLEABOUT = 40041
Private Const WA_TOGGLEAUTOSCROLL = 40189
Private Const WA_TOGGLEALWAYSONTOP = 40019
Private Const WA_TOGGLEWINDOWSHADE = 40064
Private Const WA_TOGGLEPLAYLISTWINDOWSHADE = 40266
Private Const WA_TOGGLEDOUBLESIZE = 40165
Private Const WA_TOGGLEEQ = 40036
Private Const WA_TOGGLEPLAYLIST = 40040
Private Const WA_TOGGLEMAINWINDOW = 40258
Private Const WA_TOGGLEMINIBROWSER = 40298
Private Const WA_TOGGLEEASYMOVE = 40186
Private Const WA_VOLUMEUP = 40058 'increase 1%
Private Const WA_VOLUMEDOWN = 40059 'decrease 1%
Private Const WA_TOGGLEREPEAT = 40022
Private Const WA_TOGGLESHUFFLE = 40023
Private Const WA_DIALOGJUMPTOTIME = 40193
Private Const WA_DIALOGJUMPTOFILE = 40194
Private Const WA_DIALOGSKINSELECTOR = 40219
Private Const WA_DIALOGCONFIGUREVISUALPLUGIN = 40221
Private Const WA_RELOADSKIN = 40291
Private Const WA_CLOSE = 40001
Private Const WA_PREVTRACK   As Integer = 40044
Private Const WA_NEXTTRACK   As Integer = 40048
Private Const WA_PLAY        As Integer = 40045
Private Const WA_PAUSE       As Integer = 40046
Private Const WA_STOP        As Integer = 40047
Private Const WA_FADEOUTSTOP As Integer = 40147

Private Structure extendedFileInfoStruct
    FileName As String
    metadata As String
    retlen   As Short
    ret      As String
End Structure

Private Structure COPYDATASTRUCT
    dwData As Integer
    cbData As Integer
    lpData As String
End Structure

Private Structure FILEINFO
    File  As String
    Index As Integer
End Structure

Private m_hWnd As Integer

Private Sub New()
    m_hWnd = GetWindowHandle()
End Sub

Private Function GetWindowHandle() As Integer
    Dim lRet As Integer
    
    lRet = (FindWindow("Winamp v1.x", Global.VbNullString))
    
    If (lRet = False) Then
        lRet = (FindWindow("STUDIO", Global.VbNullString))
    End If
    
    GetWindowHandle = lRet
End Function

' Winamp 2.04+ Only
Private Function GetWinampSongTitle(Optional ByVal EntryNumber As Short = 0) As String
    Dim SongTitle       As String
    Dim WinampProcessID As Integer
    Dim ProcessHandle   As Integer
    Dim SongTitleRemote As Integer
    Dim ret             As String
    
    If (IsLoaded() = False) Then
        Exit Function
    End If
    
    SongTitle = String$(1024, Global.VbNullChar)
    
    If (EntryNumber = 0) Then
        EntryNumber = PlaylistPosition() - 1
    End If
    
    '// Get process ID
    GetWindowThreadProcessId m_hWnd, WinampProcessID
    
    '// Open process
    ProcessHandle = CLng(OpenProcess(PROCESS_VM_READ, False, WinampProcessID))
    
    If (ProcessHandle > 0) Then
        '// Get pointer
        SongTitleRemote = CStr(SendMessage(m_hWnd, WM_WA_IPC, EntryNumber, IPC_GETPLAYLISTTITLE))
        
        If (SongTitleRemote > 0) Then
            '// Try to read it
            If (ReadProcessMemory(ProcessHandle, SongTitleRemote, SongTitle, ByVal Len(SongTitle), 0&) > 0) Then
                ret = Left$(SongTitle, InStr(1, SongTitle, Chr$(0)) - 1)
            End If
        End If
        
        CloseHandle ProcessHandle
    End If
    
    GetWinampSongTitle = ret
End Function

Public Property Get Name() As String
    Name = "Winamp"
End Property

Public Function IsLoaded() As Boolean
    m_hWnd = GetWindowHandle()

    If (m_hWnd = 0) Then
        IsLoaded = False
    Else
        IsLoaded = True
    End If
End Function

Public Function Start(Optional FilePath As String) As Boolean
    If ((Dir$(FilePath) <> Global.VbNullString) And (FilePath <> Global.VbNullString)) Then
        Start = True
        
        Shell FilePath, vbNormalFocus
    Else
        If (Dir$(WA_DEFAULT_PATH) <> Global.VbNullString) Then
            Start = True
            
            Shell WA_DEFAULT_PATH, vbNormalFocus
        End If
    End If
End Function

Public Sub NextTrack()
   PlayTrack PlaylistPosition + 1
End Sub

Public Sub PreviousTrack()
    PlayTrack PlaylistPosition - 1
End Sub

Public Sub PlayTrack(Optional ByVal Track As Object = Global.VbNullString)
    If (IsLoaded() = False) Then
        Exit Sub
    End If
    
    If (Track <> Global.VbNullString) Then
        QuitPlayback
        
        If (StrictIsNumeric(Track)) Then
            SendMessage m_hWnd, WM_USER, Track - 1, IPC_SETPLAYLISTPOS
        Else
            Dim lngJumpto  As Integer
            Dim lngEdit    As Integer
            Dim lngListBox As Integer
            Dim iterations As Short
   
            PostMessage m_hWnd, WA_SENDCUSTOMDATA, WA_DIALOGJUMPTOFILE, 0
            
            Do
                lngJumpto = FindWindow("#32770", "Jump to file")
                
                lngEdit = FindWindowEx(lngJumpto, 0, "Edit", Global.VbNullString)
                
                lngListBox = FindWindowEx(lngJumpto, 0, "ListBox", Global.VbNullString)
                
                iterations = (iterations + 1)
                
                Application.DoEvents()
            Loop Until lngListBox <> 0 And lngJumpto <> 0 And lngEdit <> 0 Or iterations > 3000
            
            SendMessageByString lngEdit, &HC, 0, Track
            
            PostMessage lngListBox, WM_LBUTTONDBLCLK, 0, 0
        End If
    End If
    SendMessage m_hWnd, WM_COMMAND, WA_PLAY, 0
End Sub

Public Property Let Volume(ByVal lngVol As Integer)
    If (IsLoaded() = False) Then
        Exit Property
    End If

    SendMessage m_hWnd, WM_WA_IPC, (lngVol * 2.55), WA_SETVOLUME
End Property

Public Property Get Volume() As Integer
    If (IsLoaded() = False) Then
        Exit Property
    End If

    Volume = (CLng(SendMessage(m_hWnd, WM_WA_IPC, -666, WA_SETVOLUME) / 2.55))
End Property

Public Sub PausePlayback()
    If (IsLoaded() = False) Then
        Exit Sub
    End If

    SendMessage m_hWnd, WM_COMMAND, WA_PAUSE, 0
End Sub

Public Sub QuitPlayback()
    If (IsLoaded() = False) Then
        Exit Sub
    End If

    SendMessage m_hWnd, WM_COMMAND, WA_STOP, 0
End Sub

Public Sub FadeOutToStop()
    If (IsLoaded() = False) Then
        Exit Sub
    End If

    SendMessage m_hWnd, WM_COMMAND, WA_FADEOUTSTOP, 0
End Sub

' Winamp 2.05+ Only
Public Property Get PlaylistPosition() As Integer
    If (IsLoaded() = False) Then
        Exit Property
    End If
    
    PlaylistPosition = CLng((SendMessage(m_hWnd, WM_WA_IPC, 0&, IPC_GETLISTPOS) + 1))
End Property

Public Property Get PlaylistCount() As Integer
    If (IsLoaded() = False) Then
        Exit Property
    End If

    PlaylistCount = CLng(SendMessage(m_hWnd, WM_WA_IPC, 0&, IPC_GETLISTLENGTH))
End Property

Public Property Get TrackName() As String
    If (IsLoaded() = False) Then
        Exit Property
    End If
    
    TrackName = GetWinampSongTitle()
End Property

Public Property Let Shuffle(ByVal blnShuffle As Boolean)
    If (IsLoaded() = False) Then
        Exit Property
    End If

    SendMessage m_hWnd, WM_WA_IPC, blnShuffle, IPC_SET_SHUFFLE
End Property

Public Property Get Shuffle() As Boolean
    If (IsLoaded() = False) Then
        Exit Property
    End If

    Shuffle = CBool(SendMessage(m_hWnd, WM_WA_IPC, 0&, IPC_GET_SHUFFLE))
End Property

Public Property Let Repeat(ByVal blnRepeat As Boolean)
    If (IsLoaded() = False) Then
        Exit Property
    End If

    SendMessage m_hWnd, WM_WA_IPC, blnRepeat, IPC_SET_REPEAT
End Property

Public Property Get Repeat() As Boolean
    If (IsLoaded() = False) Then
        Exit Property
    End If

    Repeat = CBool(SendMessage(m_hWnd, WM_WA_IPC, 0&, IPC_GET_REPEAT))
End Property

Public Property Get TrackTime() As Integer
    If (IsLoaded() = False) Then
        Exit Property
    End If

    TrackTime = CLng((SendMessage(m_hWnd, WM_WA_IPC, 0&, WA_GETTRACKPOSITION) / 1000))
End Property

Public Property Get TrackLength() As Integer
    If (IsLoaded() = False) Then
        Exit Property
    End If

    TrackLength = CLng(SendMessage(m_hWnd, WM_WA_IPC, 1&, WA_GETTRACKLENGTH))
End Property

Public Property Get IsPlaying() As Boolean
    If (IsLoaded() = False) Then
        Exit Property
    End If

    IsPlaying = CBool((SendMessage(m_hWnd, WM_WA_IPC, 0, WA_GETSTATUS) = 1))
End Property

Public Property Get IsPaused() As Boolean
    If (IsLoaded() = False) Then
        Exit Property
    End If

    IsPaused = CBool((SendMessage(m_hWnd, WM_WA_IPC, 0, WA_GETSTATUS) = 3))
End Property
End Class
End Namespace
