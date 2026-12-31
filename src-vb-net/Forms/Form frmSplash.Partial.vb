Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmSplash
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private lStartTick As Decimal  ' The tick count when the form was loaded.
Private bHasShown As Boolean    ' Set to true after 1 second

' Number of milliseconds before the form automatically unloads
Private Const AUTO_UNLOAD_DELAY As Decimal = 15000

Private Sub Bday_Click()
    frmChat.Show
    Unload Me
End Sub

Private Sub Form_KeyPress(KeyAscii As Short)
    frmChat.Show
    Unload Me
End Sub

Private Sub Image_click()
    frmChat.Show
    Unload Me
End Sub

Private Sub IsBirthday(sName As String, iBorn As Short)
    On Error Resume Next 'this isn't important so screw the errors
    Dim iAge As Short
    Dim sAppend As String
    
    Logo.Visible = False
    BDay.Visible = True
    
    sAppend = "th"
    iAge = Year(Now()) - iBorn
    If (iAge <= 10 Or iAge >= 20) Then
        If (iAge Mod 10 = 1) Then
            sAppend = "st"
        ElseIf (iAge Mod 10 = 2) Then
            sAppend = "nd"
        ElseIf (iAge Mod 10 = 3) Then
            sAppend = "rd"
        End If
    End If
    
    lblVersion.Caption = "Happy " & iAge & sAppend & " Birthday " & sName & "!!!"
End Sub

Private Sub Form_Load()
    On Error Resume Next 'this isn't important so screw the errors
    Dim sDate As String
    Me.Icon = frmChat.Icon
    
    sDate = LCase(Month(Now()) & "/" & Day(Now()))
    
    Select Case sDate
      Case "2/21":  IsBirthday "Ribose", 1992
      Case "3/18":  IsBirthday "Pyro", 1992
      Case "5/9":   IsBirthday "Snap", 1987
      Case "4/3":   IsBirthday "Stealth", 1987
      Case "4/22":  IsBirthday "52", 1982
      Case "9/22":  IsBirthday "Eric", 1987
      Case "11/26": IsBirthday "Hdx", 1989
      Case Else: lblVersion.Caption = "[ " & CVERSION & " ]"
    End Select
    
    lStartTick = modDateTime.GetTickCountMS
End Sub

Private Sub Form_LostFocus()
    If (bHasShown) Then
        tmrUnload.Enabled = False
        Unload Me
    End If
End Sub

Private Sub Logo_Click()
    frmChat.Show
    Unload Me
End Sub

Private Sub tmrUnload_Timer()
    On Error GoTo KILL_FORM
    
    If ((modDateTime.GetTickCountMS - lStartTick) >= AUTO_UNLOAD_DELAY) Then
        GoTo KILL_FORM
    End If
    bHasShown = True
    Exit Sub

KILL_FORM:
    tmrUnload.Enabled = False
    Unload Me
    Exit Sub
End Sub

End Class
End Namespace
