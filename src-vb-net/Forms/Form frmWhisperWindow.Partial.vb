Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmWhisperWindow
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private m_sWhisperTo As String
Private m_imyIndex As Short
Private m_StartDate As Date
Public Shown As Boolean

'Public MyOldWndProc As Long

Public Property Get StartDate() As Date
    m_StartDate = m_StartDate
End Property

Public Property Let StartDate(ByVal sNewStartDate As Date)
    m_StartDate = sNewStartDate
End Property

Public Property Get sWhisperTo() As String
    sWhisperTo = m_sWhisperTo
End Property

Public Property Let sWhisperTo(ByVal ssWhisperTo As String)
    If InStr(ssWhisperTo, "*") Then
        ssWhisperTo = Mid$(ssWhisperTo, InStr(ssWhisperTo, "*") + 1)
    End If
    
    m_sWhisperTo = ssWhisperTo
    
    Me.Caption = "Whisper Window: " & ssWhisperTo
End Property

Public Property Get myIndex() As Short
    myIndex = m_imyIndex
End Property

Public Property Let myIndex(ByVal imyIndex As Short)
    m_imyIndex = imyIndex
End Property

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    
    With frmChat.rtbChat
        rtbWhispers.Font.Name = .Font.Name
        rtbWhispers.Font.Size = .Font.Size
        txtSend.Font.Name = .Font.Name
        txtSend.Font.Size = .Font.Size
    End With
    
    With rtbWhispers
        .SelTabCount = 1
        .SelTabs(0) = 15 * Screen.TwipsPerPixelX
        .SelHangingIndent = .SelTabs(0)
    End With
    
    #If (COMPILE_DEBUG <> 1) Then
        HookWindowProc Me.hWnd
    #End If

    If Config.UrlDetection Then
        EnableURLDetect rtbWhispers.hWnd
    End If
    
    Form_Resize
    
'    If Me.MyOldWndProc = 0 Then
'        Me.MyOldWndProc = SetWindowLong(Me.hWnd, GWL_WNDPROC, AddressOf WWNewWndProc)
'    End If
End Sub

Private Sub Form_Unload(Cancel As Short)
    Call DestroyWW(m_imyIndex)

    DisableURLDetect rtbWhispers.hWnd
    #If (COMPILE_DEBUG <> 1) Then
        UnhookWindowProc Me.hWnd
    #End If
End Sub

Private Sub mnuClose_Click()
    Call DestroyWW(m_imyIndex)
End Sub

Private Sub mnuHide_Click()
    Shown = False
    Me.Hide
End Sub

Private Sub mnuIgnoreAndClose_Click()
    frmChat.AddQ "/ignore " & m_sWhisperTo
    Call DestroyWW(m_imyIndex)
End Sub

Private Sub Form_Resize()
    On Error Resume Next
    
    Dim Spacer As Integer
    Spacer = rtbWhispers.Left
    
    With rtbWhispers
        .Height = Me.ScaleHeight - txtSend.Height - Spacer - 100
        .Width = Me.ScaleWidth - (Spacer * 2)
        .Font.Name = frmChat.rtbChat.Font.Name
        .Font.Size = frmChat.rtbChat.Font.Size
        .BackColor = frmChat.rtbChat.BackColor
    End With
    
    With txtSend
        .Width = rtbWhispers.Width
        .Top = rtbWhispers.Top + rtbWhispers.Height + 10
        .Font.Name = frmChat.cboSend.Font.Name
        .Font.Size = frmChat.cboSend.Font.Size
        .BackColor = frmChat.cboSend.BackColor
    End With
    
    txtSend.SetFocus
End Sub

Private Sub mnuSave_Click()
    Dim ToSave() As String
    Dim f As Short, i As Short
    Dim tUsername As String, tMessage As String

    With cdl
        .InitDir = CurDir$()
        .Filter = ".htm|HTML Documents"
        .ShowSave
    
        If LenB(.FileName) > 0 Then
            ToSave() = Split(rtbWhispers.Text, Global.VbCrLf)
            f = FreeFile
            
            If InStr(1, .FileName, ".") = 0 Then
                .FileName = .FileName & ".htm"
            End If
            
            Open .FileName For Output As #f
                Print #f, "<html><head>"
                Print #f, "<title>StealthBot Conversation Log: " & GetCurrentUsername & " and " & m_sWhisperTo & "</title></head>"
                Print #f, "<body bgcolor='#000000'>"
                
                Print #f, "<p><font color='#FFFFFF'><b>"
                Print #f, "StealthBot Conversation Log, between " & GetCurrentUsername & " and " & m_sWhisperTo & ".<br />"
                Print #f, "Conversation began: " & Format(m_StartDate, "HH:MM:SS, m/dd/yyyy")
                Print #f, "</b></font></p>"
                
                Print #f, "<p>"
                
                For i = 0 To UBound(ToSave)
                    If LenB(ToSave(i)) > 0 Then
                        If InStr(ToSave(i), ":") > 0 Then
                            tMessage = Mid$(ToSave(i), InStr(ToSave(i), ":") + 2)
                            tUsername = Split(ToSave(i), " ")(1)
                            tUsername = Left$(tUsername, InStr(tUsername, ":") - 1)
                        Else
                            tMessage = ToSave(i)
                        End If

                        If StrComp(tUsername, GetCurrentUsername, vbTextCompare) = 0 Then
                            Print #f, "<font size='-1' color='#" & VBHexToHTMLHex(Hex(g_Color.TalkBotUsername)) & "'><b>";
                        Else
                            Print #f, "<font size='-1' color='#" & VBHexToHTMLHex(Hex(g_Color.WhisperUsernames)) & "'><b>";
                        End If
                        Print #f, Chr(187) & Space(1) & tUsername & "</b></font>"
                        
                        Print #f, "<font size='-1' color='#" & VBHexToHTMLHex(Hex(g_Color.WhisperCarats)) & "'><b>";
                            Print #f, ":</b></font> "
                            
                        Print #f, "<font size='-1' color='#" & VBHexToHTMLHex(Hex(g_Color.WhisperText)) & "'>";
                            Print #f, tMessage & "</font><br />"
                              
                    End If
                Next i
                
                Print #f, "</p>"
                Print #f, "</body></html>"
            Close #f
            
            AddWhisper vbGreen, "Â» Conversation saved."
        End If
    End With
End Sub

Private Sub rtbWhispers_KeyDown(KeyCode As Short, Shift As Short)
    'Disable Ctrl+L, Ctrl+E, and Ctrl+R
    If (Shift = vbCtrlMask) And ((KeyCode = vbKeyL) Or (KeyCode = vbKeyE) Or (KeyCode = vbKeyR)) Then
        KeyCode = 0
    End If
End Sub

Private Sub rtbWhispers_KeyPress(KeyAscii As Short)
    If (KeyAscii < 32) Then
        Exit Sub
    End If

    txtSend.SetFocus
    
    txtSend.SelText = Chr$(KeyAscii)
End Sub

Private Sub txtSend_KeyPress(KeyAscii As Short)
    If (KeyAscii = 13) Then
        frmChat.AddQ "/w " & IIf(Dii, "*", "") & m_sWhisperTo & Space(1) & txtSend.Text
        KeyAscii = 0
        txtSend.Text = ""
    End If
    
    Dim x() As String
    Dim i As Short
    
    If KeyAscii = 22 Then
        On Error Resume Next
        
        If InStr(1, Clipboard.GetText, Chr(13), vbTextCompare) <> 0 Then
        
            x() = Split(Clipboard.GetText, Chr(10))
            If UBound(x) > 0 Then
                For i = LBound(x) To UBound(x)
                    If i = LBound(x) Then x(i) = txtSend.Text & x(i)
                
                    x(i) = Replace(x(i), Chr(13), Global.VbNullString)
                    
                    If x(i) <> Global.VbNullString Then
                        frmChat.AddQ "/w " & m_sWhisperTo & Space(1) & x(i)
                    End If
                Next i
                txtSend.Text = Global.VbNullString
                KeyAscii = 0
            End If
        End If
    End If
End Sub

Sub AddWhisper(ParamArray saElements() As Object)
    Dim arr() As Object

    arr() = saElements
    Call DisplayRichText(rtbWhispers, arr)
End Sub

End Class
End Namespace
