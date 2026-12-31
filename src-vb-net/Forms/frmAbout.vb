Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmAbout
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private lNumClicks As Integer

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    lblTitle.ForeColor = vbWhite
    lblTitle.Caption = ".: " & CVERSION

    EnableURLDetect txtDescr.hWnd
    #If COMPILE_DEBUG <> 1 Then
        HookWindowProc Me.hWnd
    #End If

    With txtDescr
        .SelTabCount = 1
        .SelTabs(0) = 15 * Screen.TwipsPerPixelX
        .SelHangingIndent = .SelTabs(0)
    End With

    AddLine "The list of current StealthBot project contributors can be found at"
    AddLine "-> http://contributors.stealthbot.net <-"
    AddCrLf
    AddLine "StealthBot is updated and maintained by a team of developers who mostly volunteer their time."
    AddLine "-> The current list of developers can be found at http://devteam.stealthbot.net."
    AddLine "-> Donations to the project are split between developers after expenses."
    AddCrLf
    AddLine "All Blizzard copyrights are (c) 1996-present Blizzard Entertainment."
    AddLine "For a detailed listing of Blizzard copyrights, please visit"
    AddLine "  http://www.blizzard.com/copyright.shtml"
    AddLine "For any further legal information regarding StealthBot and the StealthBot website, visit"
    AddLine "  http://www.stealthbot.net/legal/web/"
    AddCrLf
    AddLine "- Hdx for his continued help and maintenance of the JBLS server at jbls.org"
    AddLine "- The staff and users at StealthBot.net for their continued support"
    AddCrLf
    AddLine "- Thanks to all of the beta testers and people who suggested features to me -- StealthBot wouldn't be possible without you"
    AddLine "- Thanks to Retain, Jack, Hdx, and Berzerker, for their long lists of suggestions and bug reports"
    AddLine "- Thanks to PhiX for his excellent continued support help on StealthBot.net"
    AddCrLf
    AddLine "- My website administrators & moderators, for their continued help in managing the stealthbot.net forums"
    AddCrLf
    AddLine "- And, an extra-special thanks to:"
    AddLine "-> The tech support people on StealthBot.net and in Clan SBS, for giving their time to help others"
    AddLine "-> The people who have donated to the StealthBot project - you can find a current list at http://contributors.stealthbot.net - THANK YOU!"
    
    SetTextSelection txtDescr.hWnd, 0, 0
    ScrollToCaret txtDescr.hWnd
    
    lblBottom.Caption = "(c)2002-2009 Andy T - all rights reserved." & Global.VbCrLf & "Use of this program is subject to the License Agreement found at http://eula.stealthbot.net."
End Sub

Private Sub Form_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Dim i As Byte
    For i = lblURL.LBound To lblURL.UBound
        lblURL(i).ForeColor = vbWhite
    Next i
    lblOK.ForeColor = vbWhite
End Sub

Private Sub Form_Unload(Cancel As Short)
    DisableURLDetect txtDescr.hWnd
    #If COMPILE_DEBUG <> 1 Then
        UnhookWindowProc Me.hWnd
    #End If
End Sub

Private Sub lblOK_Click()
    lNumClicks = 0
    Unload Me
End Sub

Private Sub lblOK_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Dim i As Byte
    For i = lblURL.LBound To lblURL.UBound
        lblURL(i).ForeColor = vbWhite
    Next i
    lblOK.ForeColor = &HFFCC99

    Call SetCursor(LoadCursor(0, IDC_HAND))
End Sub

Private Sub lblURL_Click(Index As Short)
    Select Case Index
        Case 0: ShellOpenURL "http://www.stealthbot.net", "the StealthBot Forum"
        Case 1: ShellOpenURL "mailto:stealth@stealthbot.net"
        Case 2: ShellOpenURL "http://contributors.stealthbot.net", "the StealthBot Contributors List"
        Case 3: ShellOpenURL "http://www.stealthbot.net/wiki/Main_Page", "the StealthBot Wiki"
    End Select
End Sub

Private Sub lblURL_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    Dim i As Byte
    For i = lblURL.LBound To lblURL.UBound
        If i = Index Then
            lblURL(i).ForeColor = &HFFCC99
        Else
            lblURL(i).ForeColor = vbWhite
        End If
    Next i
    lblOK.ForeColor = vbWhite

    Call SetCursor(LoadCursor(0, IDC_HAND))
End Sub

Private Sub txtDescr_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Or KeyAscii = vbKeyEscape Then
        Unload Me
    End If
End Sub

Private Sub lblTitle_Click()
    TitleClicked
End Sub

Private Sub lblTitle_DblClick()
    TitleClicked
End Sub

Private Sub AddLine(ByVal sIn As String)
    Dim saElements(0 To 2) As Object
    saElements(0) = Config.ChatFont
    saElements(1) = vbWhite
    saElements(2) = sIn & Global.VbCrLf
    DisplayRichTextElement txtDescr, saElements(), 0
End Sub

Private Sub AddCrLf()
    Dim saElements(0 To 2) As Object
    saElements(0) = Config.ChatFont
    saElements(1) = vbWhite
    saElements(2) = Global.VbCrLf
    DisplayRichTextElement txtDescr, saElements(), 0
End Sub

Private Sub TitleClicked()
    lNumClicks = lNumClicks + 1
    
    If lNumClicks Mod 14 = 0 Then
        lblTitle.Caption = " hamtaro rocks :P "
    ElseIf lNumClicks Mod 7 = 0 Then
        lblTitle.Caption = "< Think Outside the Bun >"
    Else
        lblTitle.Caption = ".: " & CVERSION
    End If
End Sub

End Class
End Namespace
