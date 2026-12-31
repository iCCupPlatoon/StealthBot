Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modWindow
    Option Explicit On
'modSubclassing - project StealthBot
' authored 7/28/04 andy@stealthbot.net
' updated 4/12/06 to add transparency
' updated 12/24/06 to add hooking for the main send box on frmMain (merry Christmas!)

Private Structure NMHDR
    hWndFrom As Integer
    idFrom   As Integer
    Code     As Integer
End Structure

Private Structure CHARRANGE
    cpMin As Integer
    cpMax As Integer
End Structure

Private Structure ENLINK
    hdr    As NMHDR
    Msg    As Integer
    wParam As Integer
    lParam As Integer
    chrg   As CHARRANGE
End Structure

Private Structure TEXTRANGE
    chrg      As CHARRANGE
    lpstrText As String
End Structure

Private Structure COPYDATASTRUCT
    dwData As Integer
    cbData As Integer
    lpData As Integer
End Structure

Public ID_TASKBARICON       As Short
Public TASKBARCREATED_MSGID As Integer

' windows messages
Private Const WM_SETREDRAW      As Integer = &HB
Private Const WM_NOTIFY         As Integer = &H4E
Private Const WM_COMMAND        As Integer = &H111
Private Const WM_USER           As Integer = &H400
Private Const WM_NCDESTROY      As Integer = &H82
Private Const WM_COPYDATA       As Integer = &H4A
Public Const WM_ICONNOTIFY      As Integer = WM_USER + 100
' RTB rich edit control messages
Private Const EM_SETEVENTMASK   As Integer = &H445
Private Const EM_GETEVENTMASK   As Integer = &H43B
Private Const EM_GETTEXTRANGE   As Integer = &H44B
Private Const EM_AUTOURLDETECT  As Integer = &H45B
' RTB rich edit notifications
Private Const TM_PLAINTEXT      As Integer = &H1
Private Const TM_RICHTEXT       As Integer = &H2
Private Const TM_MULTICODEPAGE  As Integer = &H20
Private Const EM_SETTEXTMODE    As Integer = &H459
Private Const EN_LINK           As Integer = &H70B
' EN_LINK effects
Private Const CFE_LINK          As Integer = &H20
' EN_LINK message flag
Private Const ENM_LINK          As Integer = &H4000000
' show window function
Private Const SW_SHOW           As Integer = 5
' list view notifications
Private Const LVN_FIRST         As Integer = -100&
Private Const LVN_BEGINDRAG     As Integer = (LVN_FIRST - 9)
' WM_SETREDRAW values
Private Const RDW_INVALIDATE    As Integer = &H1
Private Const RDW_ERASE         As Integer = &H4
Private Const RDW_ALLCHILDREN   As Integer = &H80
'Private Const RDW_ERASENOW      As Long = &H200
'Private Const RDW_UPDATENOW     As Long = &H100
Private Const RDW_FRAME         As Integer = &H400

Private hWndSet As New Dictionary

Public Sub HookWindowProc(ByVal hWnd As Integer)

    Dim OldWindowProc As Integer
    
    OldWindowProc = SetWindowLong(hWnd, GWL_WNDPROC, AddressOf NewWindowProc)

    hWndSet(hWnd) = OldWindowProc
 
End Sub

Public Sub UnhookWindowProc(ByVal hWnd As Integer)

    SetWindowLong hWnd, GWL_WNDPROC, hWndSet(hWnd)

    hWndSet.Remove hWnd

End Sub

Public Sub EnableURLDetect(ByVal hWnd As Integer)

    SendMessage hWnd, EM_SETEVENTMASK, 0, ByVal ENM_LINK Or SendMessage(hWnd, EM_GETEVENTMASK, 0, 0)
    SendMessage hWnd, EM_AUTOURLDETECT, 1, 0

End Sub

Public Sub DisableURLDetect(ByVal hWnd As Integer)

    SendMessage hWnd, EM_AUTOURLDETECT, 0, 0

End Sub

Public Sub DisableRichText(ByVal hWnd As Integer)

    SendMessage hWnd, EM_SETTEXTMODE, TM_PLAINTEXT Or TM_MULTICODEPAGE, 0

End Sub

Public Sub EnableRichText(ByVal hWnd As Integer)

    SendMessage hWnd, EM_SETTEXTMODE, TM_RICHTEXT Or TM_MULTICODEPAGE, 0

End Sub

Public Function NewWindowProc(ByVal hWnd As Integer, ByVal Msg As Integer, ByVal wParam As Integer, ByVal lParam As Integer) As Integer

    Dim Rezult As Integer
    Dim uHead  As NMHDR
    Dim eLink  As ENLINK
    Dim eText  As TEXTRANGE
    Dim sText  As String
    Dim lLen   As Integer
    Dim cds As COPYDATASTRUCT
    Dim buf(0 To 255) As Byte
    Dim Data As String

    Select Case Msg
        ' (custom message) taskbar notify icon: create
        Case TASKBARCREATED_MSGID
            Shell_NotifyIcon NIM_ADD, nid

        ' taskbar notify icon: left click/right click the icon
        Case WM_ICONNOTIFY
            If wParam = ID_TASKBARICON Then
                Select Case lParam
                    Case WM_LBUTTONUP
                        frmChat.WindowState = vbNormal
                        Rezult = SetForegroundWindow(frmChat.hWnd)
                        frmChat.Show
                    Case WM_RBUTTONUP
                        SetForegroundWindow frmChat.hWnd
                        frmChat.PopupMenu frmChat.mnuTray
                End Select
            End If

        ' various common controls behaviors
        Case WM_NOTIFY
            CopyMemory uHead, ByVal lParam, LenB(uHead)

            ' richtextbox: double click a link
            If (uHead.Code = EN_LINK) Then
                CopyMemory eLink, ByVal lParam, LenB(eLink)

                With eLink
                    If .Msg = WM_LBUTTONDBLCLK Then
                        eText.chrg.cpMin = .chrg.cpMin
                        eText.chrg.cpMax = .chrg.cpMax
                        eText.lpstrText = Space$(1024)

                        lLen = SendMessageAny(uHead.hWndFrom, EM_GETTEXTRANGE, 0, eText)
                        sText = Left$(eText.lpstrText, lLen)

                        ShellOpenURL sText, , False
                    End If
                End With

            ' listview: don't allow dragging icons around in icon view
            ' See if this is the start of a drag.
            ElseIf uHead.Code = LVN_BEGINDRAG Then
                ' A drag is beginning. Ignore this event.
                ' Indicate we have handled this.
                NewWindowProc = 1
                ' Do nothing else.
                Exit Function
            End If

        ' dynamic scripting menu item: click
        Case WM_COMMAND
            If lParam = 0 Then
                MenuClick hWnd, wParam
            End If

        ' IPC: handle data from another application
        Case WM_COPYDATA
            Call CopyMemory(cds, ByVal lParam, Len(cds))
            If (cds.cbData < UBound(buf)) Then
                Call CopyMemory(buf(0), ByVal cds.lpData, cds.cbData)
                Data = NTByteArrToString(buf)
                If (StrComp(Data, "-reloadscripts", vbTextCompare) = 0) Then
                    SharedScriptSupport.ReloadScript
                End If
            End If

    End Select

    NewWindowProc = CallWindowProc(hWndSet(hWnd), hWnd, Msg, wParam, lParam)

End Function

Public Function DisableWindowRedraw(ByVal hWnd As Integer)

    Call SendMessage(hWnd, WM_SETREDRAW, False, 0)

End Function

Public Function EnableWindowRedraw(ByVal hWnd As Integer)

    Call SendMessage(hWnd, WM_SETREDRAW, True, 0)

End Function

Public Function PerformWindowRedraw(ByVal hWnd As Integer)

    Call RedrawWindow(hWnd, 0, 0, RDW_ERASE Or RDW_FRAME Or RDW_INVALIDATE Or RDW_ALLCHILDREN)

End Function
End Module
End Namespace
