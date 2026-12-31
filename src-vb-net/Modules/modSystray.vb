Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modSystray
    Option Explicit On

Public Declare Function Shell_NotifyIconA(ByVal dwMessage As Short, ByRef lpData As NOTIFYICONDATA) As Short  '\ VB6: Declare Function "Shell_NotifyIcon" Lib "shell32.dll"

Public Structure NOTIFYICONDATA
    cbSize           As Integer
    hWnd             As Integer
    uId              As Integer
    uFlags           As Integer
    uCallBackMessage As Integer
    hIcon            As Integer
    szTip            As String * 64
End Structure
    
Public Structure MENUITEMINFO
    cbSize        As Integer
    fMask         As Integer
    fType         As Integer
    fState        As Integer
    wID           As Integer
    hSubMenu      As Integer
    hbmpChecked   As Integer
    hbmpUnchecked As Integer
    dwItemData    As Integer
    dwTypeData    As String
    cch           As Integer
End Structure

'constants required by Shell_NotifyIcon API call:
Public Const NIM_ADD = &H0
Public Const NIM_MODIFY = &H1
Public Const NIM_DELETE = &H2
Public Const NIF_MESSAGE = &H1
Public Const NIF_ICON = &H2
Public Const NIF_TIP = &H4
Public Const WM_MOUSEMOVE = &H200
Public Const WM_LBUTTONDOWN = &H201     'Button down
Public Const WM_LBUTTONUP = &H202       'Button up
Public Const WM_LBUTTONDBLCLK = &H203   'Double-click
Public Const WM_RBUTTONDOWN = &H204     'Button down
Public Const WM_RBUTTONUP = &H205       'Button up
Public Const WM_RBUTTONDBLCLK = &H206   'Double-click

Public nid As NOTIFYICONDATA
End Module
End Namespace
