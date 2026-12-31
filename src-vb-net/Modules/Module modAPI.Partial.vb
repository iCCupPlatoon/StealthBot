Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modAPI
    Option Explicit On

'modAPI - project StealthBot
'February 2004 - Stealth [stealth at stealthbot dot net]

Public Declare Function GetEnvironmentVariableA(ByVal lpName As String, ByVal lpBuffer As String, ByVal nSize As Short) As Short  '\ VB6: Declare Function "GetEnvironmentVariable" Lib "kernel32"
Public Declare Function SetEnvironmentVariableA(ByVal lpName As String, ByVal lpValue As String) As Short  '\ VB6: Declare Function "SetEnvironmentVariable" Lib "kernel32"

Public Declare Function gethostbyname(ByVal szHost As String) As Short  '\ VB6: Declare Function "gethostbyname" Lib "wsock32.dll"
Public Declare Function inet_addr(ByVal cp As String) As Short  '\ VB6: Declare Function "inet_addr" Lib "wsock32.dll"
Public Declare Function inet_ntoa(ByVal inaddr As Short) As Short  '\ VB6: Declare Function "inet_ntoa" Lib "wsock32.dll"
Public Declare Function htons(ByVal hostshort As Short) As Short  '\ VB6: Declare Function "htons" Lib "wsock32.dll"
Public Declare Function ntohl(ByVal netlong As Short) As Short  '\ VB6: Declare Function "ntohl" Lib "wsock32.dll"
Public Declare Function ntohs(ByVal netshort As Short) As Short  '\ VB6: Declare Function "ntohs" Lib "wsock32.dll"
Public Declare Function lstrlenA(ByVal lpString As Object) As Short  '\ VB6: Declare Function "lstrlen" Lib "Kernel32.dll"
Public Declare Function setsockopt(ByVal lSocketHandle As Short, ByVal lSocketLevel As Short, ByVal lOptName As Short, vOptVal As Object, ByVal lOptLen As Short) As Short  '\ VB6: Declare Function "SetSockOpt" Lib "wsock32.dll"
Public Declare Function WSAGetLastError() As Short  '\ VB6: Declare Function "WSAGetLastError" Lib "wsock32.dll"
Public Declare Function WSACleanup() As Short  '\ VB6: Declare Function "WSACleanup" Lib "wsock32.dll"

Public Structure HOSTENT
    h_name As Integer
    h_aliases As Integer
    h_addrtype As Short
    h_length As Short
    h_addr_list As Integer
End Structure

Public Declare Sub ExitProcess(ByVal uExitCode As Short)  '\ VB6: Declare Sub "ExitProcess" Lib "kernel32"

Public Declare Function GetForegroundWindow() As Short  '\ VB6: Declare Function "GetForegroundWindow" Lib "user32"
Public Declare Function EnumDisplayMonitors(ByVal hDC As Short, lprcClip As Object, ByVal lpfnEnum As Short, dwData As Short) As Short  '\ VB6: Declare Function "EnumDisplayMonitors" Lib "user32"

Public Declare Function FlashWindowEx(pfwi As FLASHWINFO) As Boolean  '\ VB6: Declare Function "FlashWindowEx" Lib "user32"
Public Declare Function GetPrivateProfileStringA(ByVal lpApplicationName As String, ByVal lpKeyName As Object, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Short, ByVal lpFileName As String) As Short  '\ VB6: Declare Function "GetPrivateProfileString" Lib "kernel32"
Public Declare Function WritePrivateProfileStringA(ByVal lpApplicationName As String, ByVal lpKeyName As Object, ByVal lpString As Object, ByVal lpFileName As String) As Short  '\ VB6: Declare Function "WritePrivateProfileString" Lib "kernel32"

Public Declare Function RegisterWindowMessage()  '\ VB6: Declare Function "RegisterWindowMessage" Lib "user32"
        "RegisterWindowMessageA" (ByVal lpString As String) As Integer

Public Declare Function GetUserDefaultLCID() As Short  '\ VB6: Declare Function "GetUserDefaultLCID" Lib "kernel32"
Public Declare Function GetUserDefaultLangID() As Short  '\ VB6: Declare Function "GetUserDefaultLangID" Lib "kernel32"
Public Declare Function GetLocaleInfoA(ByVal locale As Short, ByVal LCType As Short, ByVal lpLCData As String, ByVal cchData As Short) As Short  '\ VB6: Declare Function "GetLocaleInfo" Lib "kernel32"

Public Declare Function SetTimer(ByVal hWnd As Short, ByVal nIDEvent As Short, ByVal uElapse As Short, ByVal lpTimerFunc As Short) As Short  '\ VB6: Declare Function "SetTimer" Lib "user32"
Public Declare Function KillTimer(ByVal hWnd As Short, ByVal nIDEvent As Short) As Short  '\ VB6: Declare Function "KillTimer" Lib "user32"

Public Declare Sub Sleep(ByVal dwMilliseconds As Short)  '\ VB6: Declare Sub "Sleep" Lib "kernel32"

Public Declare Function ShowScrollBar(ByVal hWnd As Short, ByVal wBar As Short, ByVal bShow As Short) As Short  '\ VB6: Declare Function "ShowScrollBar" Lib "user32"

'Public Declare Function z Lib "bnetauth.dll" Alias "Z" (ByVal FileExe As String, ByVal FileStormDll As String, ByVal FileBnetDll As String, ByVal HashText As String, ByRef Version As Long, ByRef Checksum As Long, ByVal EXEInfo As String, ByVal mpqName As String) As Long
'Public Declare Function c Lib "bnetauth.dll" Alias "C" (ByVal outbuf As String, ByVal serverhash As Long, ByVal prodid As Long, ByVal val1 As Long, ByVal val2 As Long, ByVal Seed As Long) As Long '
'Public Declare Function a Lib "bnetauth.dll" Alias "A" (ByVal outbuf As String, ByVal ServerKey As Long, ByVal Password As String) As Long
'Public Declare Function A2 Lib "bnetauth.dll" (ByVal outbuf As String, ByVal Key As Long) As Long
'Public Declare Function X Lib "bnetauth.dll" (ByVal outbuf As String, ByVal Password As String) As Long

Public Declare Function send()  '\ VB6: Declare Function "Send" Lib "ws2_32.dll"
   (ByVal s As Integer,  
    ByVal buf As String,  
    ByVal DataLen As Integer,  
    ByVal Flags As Integer) As Integer
    
Public Declare Function send()  '\ VB6: Declare Function "SendBytes" Lib "ws2_32.dll"
   (ByVal s As Integer,  
    ByRef buf() As Byte,  
    ByVal DataLen As Integer,  
    ByVal Flags As Integer) As Integer
    
Public Declare Function DeleteURLCacheEntry()  '\ VB6: Declare Function "DeleteURLCacheEntry" Lib "Wininet.dll"
   Alias "DeleteUrlCacheEntryA"  
  (ByVal lpszUrlName As String) As Integer

Public Declare Function URLDownloadToFile()  '\ VB6: Declare Function "URLDownloadToFile" Lib "urlmon"
   Alias "URLDownloadToFileA"  
  (ByVal pCaller As Integer,  
   ByVal szURL As String,  
   ByVal szFileName As String,  
   ByVal dwReserved As Integer,  
   ByVal lpfnCB As Integer) As Integer

Public Declare Function CallWindowProc()  '\ VB6: Declare Function "CallWindowProc" Lib "user32"
   Alias "CallWindowProcA"  
  (ByVal lpPrevWndFunc As Integer,  
   ByVal hWnd As Integer,  
   ByVal Msg As Integer,  
   ByVal wParam As Integer,  
   ByVal lParam As Integer) As Integer

Public Declare Function Beep(ByVal dwFreq As Short, ByVal dwDuration As Short) As Short  '\ VB6: Declare Function "Beep" Lib "kernel32"

Public Declare Function GlobalAlloc(ByVal wFlags As Short, ByVal dwBytes As Short) As Short  '\ VB6: Declare Function "GlobalAlloc" Lib "kernel32"
Public Declare Function GlobalFree(ByVal hMem As Short) As Short  '\ VB6: Declare Function "GlobalFree" Lib "kernel32"
Public Declare Function GlobalLock(ByVal hMem As Short) As Short  '\ VB6: Declare Function "GlobalLock" Lib "kernel32"
Public Declare Function GlobalUnlock(ByVal hMem As Short) As Short  '\ VB6: Declare Function "GlobalUnlock" Lib "kernel32"

Public Declare Function FindWindowA(ByVal lpClassName As String, ByVal lpWindowName As String) As Short  '\ VB6: Declare Function "FindWindow" Lib "user32"
Public Declare Function SendMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As Short) As Short  '\ VB6: Declare Function "SendMessage" Lib "user32"
Public Declare Function SendMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, lParam As Object) As Short  '\ VB6: Declare Function "SendMessageAny" Lib "user32"
Public Declare Function IsWindow(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "IsWindow" Lib "user32"
Public Declare Function GetWindowTextA(ByVal hWnd As Short, ByVal lpString As String, ByVal cch As Short) As Short  '\ VB6: Declare Function "GetWindowText" Lib "user32"
Public Declare Function GetWindowTextLengthA(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "GetWindowTextLength" Lib "user32"
Public Declare Function PostMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As Short) As Short  '\ VB6: Declare Function "PostMessage" Lib "user32"
Public Declare Function SendMessageA(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As String) As Short  '\ VB6: Declare Function "SendMessageByString" Lib "user32"
Public Declare Function SetForegroundWindow(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "SetForegroundWindow" Lib "user32"
Public Declare Function SendMessageW(ByVal hWnd As Short, ByVal wMsg As Short, ByVal wParam As Short, ByVal lParam As Short) As Short  '\ VB6: Declare Function "SendMessageW" Lib "user32"

Public Declare Function FindWindowExA(ByVal hWnd1 As Short, ByVal hWnd2 As Short, ByVal lpsz1 As String, ByVal lpsz2 As String) As Short  '\ VB6: Declare Function "FindWindowEx" Lib "user32"

Public Declare Function GetCursorPos(lpPoint As POINTAPI) As Short  '\ VB6: Declare Function "GetCursorPos" Lib "user32"
Public Declare Function SetCursorPos(ByVal x As Short, ByVal y As Short) As Short  '\ VB6: Declare Function "SetCursorPos" Lib "user32"

Public Declare Function SetCursor(ByVal hCursor As Short) As Short  '\ VB6: Declare Function "SetCursor" Lib "user32"
Public Declare Function LoadCursorA(ByVal hInstance As Short, ByVal lpCursorName As Short) As Short  '\ VB6: Declare Function "LoadCursor" Lib "user32"

Public Const CB_LIMITTEXT As Integer = &H141
Public Const IDC_HAND     As Integer = 32649&

Public Declare Function SetWindowLongA()  '\ VB6: Declare Function "SetWindowLong" Lib "user32"
    ByVal hWnd As Integer,  
    ByVal nIndex As Integer,  
    ByVal dwNewLong As Integer) As Integer
    
Public Declare Function GetWindowLongA()  '\ VB6: Declare Function "GetWindowLong" Lib "user32"
    As Integer, ByVal nIndex As Integer) As Integer
    
Public Declare Sub RtlMoveMemory()  '\ VB6: Declare Sub "CopyMemory" Lib "kernel32"
    Destination As Object,  
    Source As Object,  
    ByVal Length As Integer)
    
Public Declare Function ShellExecuteA()  '\ VB6: Declare Function "ShellExecute" Lib "shell32"
    ByVal hWnd As Integer,  
    ByVal lpOperation As String,  
    ByVal lpFile As String,  
    ByVal lpParameters As String,  
    ByVal lpDirectory As String,  
    ByVal nShowCmd As Integer) As Integer

' Needed for the RTB scroll lock
Public Declare Function GetScrollRange(ByVal hWnd As Short, ByVal nBar As Short, ByRef lpMinPos As Short, ByRef lpMaxPos As Short) As Boolean  '\ VB6: Declare Function "GetScrollRange" Lib "user32"

Public Declare Function RedrawWindow(ByVal hWnd As Short, ByVal lprcUpdate As Short, ByVal hrgnUpdate As Short, ByVal Flags As Short) As Boolean  '\ VB6: Declare Function "RedrawWindow" Lib "user32"

Public Declare Function SetActiveWindow(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "SetActiveWindow" Lib "user32"

Public Declare Function GetComputerNameA(ByVal sBuffer As String, lSize As Short) As Short  '\ VB6: Declare Function "GetComputerName" Lib "kernel32"
Public Declare Function GetUserNameA(ByVal lpBuffer As String, nSize As Short) As Short  '\ VB6: Declare Function "GetUserName" Lib "advapi32.dll"

Private Const MAX_COMPUTERNAME_LENGTH As Integer = 31
Private Const MAX_USERNAME_LENGTH As Integer = 256

Public Declare Function GetSystemDefaultLCID() As Short  '\ VB6: Declare Function "GetSystemDefaultLCID" Lib "kernel32"

Public Const LOCALE_SABBREVCTRYNAME As Integer = &H7
Public Const LOCALE_SENGCOUNTRY     As Integer = &H1002
Public Const LOCALE_SABBREVLANGNAME As Integer = &H3
Public Const LOCALE_SNATIVECTRYNAME As Integer = &H8

' some stuff needed for warden
Public Declare Sub RtlZeroMemory(ByRef Destination As Object, ByVal numBytes As Short)  '\ VB6: Declare Sub "ZeroMemory" Lib "kernel32"
Public Declare Function CallWindowProcA(ByVal lpPrevWndFunc As Short, ByVal hWnd As Short, ByVal uMsg As Short, ByVal wParam As Short, ByVal lParam As Short) As Short  '\ VB6: Declare Function "CallWindowProcA" Lib "user32"
Public Declare Function LoadLibraryA(ByVal strFilePath As String) As Short  '\ VB6: Declare Function "LoadLibraryA" Lib "kernel32"
Public Declare Function GetProcAddress(ByVal hModule As Short, ByVal lpProcName As String) As Short  '\ VB6: Declare Function "GetProcAddress" Lib "kernel32"

Public Sub free(ByVal dwPtr As Integer)
    Dim lngHandle   As Integer
    Call CopyMemory(lngHandle, ByVal dwPtr - 4, 4)
    Call GlobalUnlock(lngHandle)
    Call GlobalFree(lngHandle)
End Sub

Public Function malloc(ByVal dwSize As Integer) As Integer
    Dim lngHandle   As Integer
    lngHandle = GlobalAlloc(0, dwSize + 4)
    malloc = GlobalLock(lngHandle) + 4
    Call CopyMemory(ByVal malloc - 4, lngHandle, 4)
End Function

Public Function GetComputerLanName() As String
    Dim buff As String
    Dim Length As Integer
    buff = String(MAX_COMPUTERNAME_LENGTH + 1, Chr$(0))
    Length = Len(buff)
    If (GetComputerName(buff, Length)) Then
        GetComputerLanName = Left(buff, Length)
    Else
        GetComputerLanName = Global.VbNullString
    End If
End Function

Public Function GetComputerUsername() As String
    Dim buff As String
    Dim Length As Integer
    buff = String(MAX_USERNAME_LENGTH + 1, Chr$(0))
    Length = Len(buff)
    If (GetUserName(buff, Length)) Then
        GetComputerUsername = KillNull(buff)
    Else
        GetComputerUsername = Global.VbNullString
    End If
End Function

Public Function GetAddressFromLong(ByVal lServer As Integer) As String
    Dim ptrIP    As Integer
    Dim Length   As Short
    Dim arrStr() As Byte

    ptrIP = inet_ntoa(lServer)
    Length = lstrlen(ptrIP)

    ReDim arrStr(0 To Length) ' include NT
    CopyMemory arrStr(0), ByVal ptrIP, Length ' don't copy NT

    GetAddressFromLong = NTByteArrToString(arrStr)
End Function

Public Function ResolveHost(ByVal strHostName As String) As String
    Dim lServer As Integer
    Dim HostInfo As HOSTENT
    Dim ptrIP As Integer
    Dim sIP As String
    
    'Do we have an IP address or a hostname?
    If Not IsValidIPAddress(strHostName) Then
        'Resolve the IP.
        lServer = gethostbyname(strHostName)

        If lServer = 0 Then
            ResolveHost = Global.VbNullString
            Exit Function
        Else
            'Copy data to HOSTENT struct.
            CopyMemory HostInfo, ByVal lServer, Len(HostInfo)
            
            If HostInfo.h_addrtype = 2 Then
                CopyMemory ptrIP, ByVal HostInfo.h_addr_list, 4
                CopyMemory lServer, ByVal ptrIP, 4
                sIP = GetAddressFromLong(lServer)
                ResolveHost = sIP
            Else
                ResolveHost = Global.VbNullString
                Exit Function
            End If
        End If
    Else
        ResolveHost = strHostName
    End If
End Function

Public Function IsValidIPAddress(ByVal sIn As String) As Boolean
    Dim cp As Integer

    cp = inet_addr(sIn)
    IsValidIPAddress = (cp <> -1)
End Function
End Module
End Namespace
