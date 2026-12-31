Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmClanInvite
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Const REQUEST_COOKIE As Short = 0
Private Const REQUEST_TAG    As Short = 1
Private Const REQUEST_NAME   As Short = 2
Private Const REQUEST_INV    As Short = 3
Private Const REQUEST_ISNEW  As Short = 4

Private Const CLAN_TIMER_TIMEOUT As Short = 30
Private Const CLAN_BUTTON_TIMEOUT As Short = 28

Private Ticks As Short
Private vArray() As Object

Private Sub cmdAccept_Click()
    ' send invitation response
    Call frmChat.ClanHandler.InvitationResponse(              CBool(vArray(REQUEST_ISNEW)), CLng(vArray(REQUEST_COOKIE)),              CStr(vArray(REQUEST_TAG)), CStr(vArray(REQUEST_INV)),              clresAccept)

    frmChat.AddChat g_Color.SuccessText, "[CLAN] Invitation accepted."

    Unload Me
End Sub

Private Sub cmdDecline_Click()
    ' send invitation response
    Call frmChat.ClanHandler.InvitationResponse(              CBool(vArray(REQUEST_ISNEW)), CLng(vArray(REQUEST_COOKIE)),              CStr(vArray(REQUEST_TAG)), CStr(vArray(REQUEST_INV)),              clresDecline)

    frmChat.AddChat g_Color.ErrorMessageText, "[CLAN] Invitation declined."

    Unload Me
End Sub

Private Sub Form_Load()
    Dim oRequest As udtServerRequest

    If (g_Clan.PendingInvitation) Then
        g_Clan.PendingInvitation = False
        If FindServerRequest(oRequest, g_Clan.PendingInvitationCookie, SID_CLANINVITATIONRESPONSE) Then
            ' set variables for instance
            vArray = oRequest.Tag
            Ticks = CLAN_TIMER_TIMEOUT

            ' set up appearance
            Me.Icon = frmChat.Icon

            lblClan.Caption = StringFormat("Clan {0}", CStr(vArray(REQUEST_TAG)))
            lblClan.ForeColor = g_Color.JoinUsername
            lblName.Caption = CStr(vArray(REQUEST_NAME))
            lblInv.Caption = StringFormat("Invited by:  {0}", CStr(vArray(REQUEST_INV)))

            ' disable buttons
            cmdAccept.Enabled = False
            cmdDecline.Enabled = False

            ' tick once and enable 1-second timer
            Call tmrTimeout_Timer
            tmrTimeout.Enabled = True

            Exit Sub
        End If
    End If

    ' no pending invite...
    Unload Me
End Sub

Private Sub Form_Unload(Cancel As Short)
    tmrTimeout.Enabled = False
End Sub

Private Sub tmrTimeout_Timer()
    ' re-enable buttons?
    If Ticks = CLAN_BUTTON_TIMEOUT Then
        cmdAccept.Enabled = True
        cmdDecline.Enabled = True
    End If

    ' time out?
    If Ticks <= 0 Then
        cmdDecline_Click
        Exit Sub
    End If

    ' set timer caption
    lblTimer.Caption = StringFormat("Invitation expires in {0} second{1}...",              Ticks, IIf(Ticks <> 1, "s", Global.VbNullString))

    ' count down
    Ticks = Ticks - 1
End Sub


End Class
End Namespace
