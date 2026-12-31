Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmEMailReg
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On
Private ClosedProperly As Boolean

' this is the main functionality of email registration
' depending on the "Action", (result of clicking a button in the prompt OR the config values)
' will do the specified task, then continue logon sequence
Public Sub DoRegisterEmail(ByVal EMailAction As String, Optional ByVal EMailValue As String = Global.VbNullString)
    Select Case UCase$(EMailAction)
        Case EMAIL_ACT_ASKLATER
            ' "ASKLATER"/ask later: do nothing here
            frmChat.AddChat g_Color.SuccessText, "[BNCS] Email address registration ignored. You may be prompted later."
            
            ContinueLogonSequence
            
        Case EMAIL_ACT_NEVERASK
            ' "NEVERASK"/never ask: register an empty email address
            frmChat.AddChat g_Color.SuccessText, "[BNCS] Email address registration declined."
        
            modBNCS.SEND_SID_SETEMAIL Global.VbNullString
            
            ContinueLogonSequence
        
        Case Else
            ' "VALUE" or "PROMPT" [default behavior]: use the provided value, or prompt with the form if empty
            ' note that "VALUE" and "PROMPT" behave the same
            If LenB(EMailValue) = 0 Then
                ' prompt: show email registration form
                ' this is the default behavior if no config value is specified
                ' (then depending on the user's selection, another one of this functions' actions will happen)
                Show
                
                On Error Resume Next
                txtAddress.SetFocus
            Else
                ' value: send the provided email
                frmChat.AddChat g_Color.SuccessText, "[BNCS] Email address registered."
        
                SEND_SID_SETEMAIL EMailValue
                
                ContinueLogonSequence
            End If
            
    End Select
End Sub

' this function continues logon sequence from where it left off
Private Sub ContinueLogonSequence()
    If g_Connected And Not g_Online Then
        If Dii And BotVars.UseRealm Then
            Call DoQueryRealms
        Else
            Call SendEnterChatSequence
        End If
    End If

    ClosedProperly = True
    ds.WaitingForEmail = False
End Sub

Private Sub cmdGo_Click()
    If LenB(txtAddress.Text) > 0 Then
        If CBool(chkSave.Value) Then
            Config.RegisterEmailDefault = txtAddress.Text
            Config.Save
        End If

        Call DoRegisterEmail(EMAIL_ACT_VALUE, txtAddress.Text)

        Unload Me
    End If
End Sub

Private Sub cmdIgnore_Click()
    Call DoRegisterEmail(EMAIL_ACT_NEVERASK)
    
    Unload Me
End Sub

Private Sub cmdAskLater_Click()
    Call DoRegisterEmail(EMAIL_ACT_ASKLATER)
    
    Unload Me
End Sub

Private Sub Form_Load()
    Me.Icon = frmChat.Icon

    ClosedProperly = False

    lblInfo.Caption = "Battle.net would like to register an email address with your account. " &                        "This should enable Battle.net's password recovery features. " & Global.VbNewLine & Global.VbNewLine &                        "If you don't want to register an address, click ""Never Ask Again"". " &                        "To be asked again on your next logon, click ""Ask Me Later"". " &                        "Otherwise, enter an address and click ""Register"". You may check " &                        """Save for other accounts"" before clicking ""Register"" if you want " &                        "StealthBot to save the address in Settings."

    txtAddress.Text = Global.VbNullString
    chkSave.Value = False
    cmdGo.Enabled = False
End Sub

Private Sub Form_Unload(Cancel As Short)
    If Not ClosedProperly And g_Online Then
        Call DoRegisterEmail(EMAIL_ACT_ASKLATER)
    End If
End Sub

Private Sub txtAddress_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Then
        Call cmdGo_Click
    ElseIf KeyAscii = vbKeyEscape Then
        Call cmdAskLater_Click
    End If
End Sub

Private Sub txtAddress_Change()
    cmdGo.Enabled = (LenB(txtAddress.Text) > 0)
End Sub

End Class
End Namespace
