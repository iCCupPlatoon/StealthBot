Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmAccountManager
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Const M_LOGON As Byte = 0
Private Const M_CREAT As Byte = 1
Private Const M_CHPWD As Byte = 2
Private Const M_RSPWD As Byte = 3
Private Const M_CHREG As Byte = 4
Private Const M_EMREG As Byte = 5

Private Username As String
Private Password As String
Private Email As String
Private NPassword1 As String
Private NPassword2 As String
Private NEmail1 As String
Private NEmail2 As String

Private m_FormIsModal As Boolean
Private m_Mode As String

Private Sub btnClose_Click()
    Unload Me
End Sub

Private Sub btnConnect_Click()
    SaveFieldsAndConnect
End Sub

Private Sub SaveFieldsAndConnect()
    Dim ErrorMsg As String
    Dim i        As Short

    ' save values
    For i = txtField.LBound To txtField.UBound
        Call txtField_Change(i)
    Next i

    ' check that the "verify" fields match, if applicable
    Select Case cboMode.ListIndex
        Case M_CREAT, M_CHPWD
            If (LenB(NPassword1) > 0) And (LenB(NPassword2) > 0) And (StrComp(NPassword1, NPassword2, vbBinaryCompare) <> 0) Then
                ErrorMsg = "Passwords do not match! Please make sure you did not make a mistake."
            End If
        Case M_CHREG, M_EMREG
            If (LenB(NEmail1) > 0) And (LenB(NEmail2) > 0) And (StrComp(NEmail1, NEmail2, vbTextCompare) <> 0) Then
                ErrorMsg = "Email addresses do not match! Please make sure you did not make a mistake."
            End If
    End Select

    ' if no no-match errors, check that there's data in the fields
    If LenB(ErrorMsg) = 0 Then
        Dim MissingFields As String
        Dim MissingFieldCount As Short
        Dim Comma As String
        Dim ActionName As String

        If (LenB(Username) = 0) Then
            MissingFieldCount = MissingFieldCount + 1
            MissingFields = MissingFields & Comma & "Username"
            Comma = ", "
        End If

        Select Case cboMode.ListIndex
            Case M_LOGON
                ActionName = "log on"
                If (LenB(Password) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Password", ChrW$(&H22))
                    Comma = ", "
                End If
            Case M_CREAT
                ActionName = "create an account"
                If (LenB(NPassword1) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Password", ChrW$(&H22))
                    Comma = ", "
                End If
                If (LenB(NPassword2) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Verify password", ChrW$(&H22))
                    Comma = ", "
                End If
            Case M_CHPWD
                ActionName = "change the password"
                If (LenB(Password) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Old password", ChrW$(&H22))
                    Comma = ", "
                End If
                If (LenB(NPassword1) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "New password", ChrW$(&H22))
                    Comma = ", "
                End If
                If (LenB(NPassword2) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Verify new password", ChrW$(&H22))
                    Comma = ", "
                End If
            Case M_RSPWD
                ActionName = "reset the password"
                If (LenB(Password) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Registered Email Address", ChrW$(&H22))
                    Comma = ", "
                End If
            Case M_CHREG
                ActionName = "change the registered email"
                If (LenB(Email) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Old Email Address", ChrW$(&H22))
                    Comma = ", "
                End If
                If (LenB(NEmail1) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "New Email Address", ChrW$(&H22))
                    Comma = ", "
                End If
                If (LenB(NEmail2) = 0) Then
                    MissingFieldCount = MissingFieldCount + 1
                    MissingFields = StringFormat("{0}{1}{3}{2}{3}", MissingFields, Comma, "Verify new Email Address", ChrW$(&H22))
                    Comma = ", "
                End If
        End Select

        If MissingFieldCount > 0 Then
            ErrorMsg = StringFormat("The {0} field{1} {2} required to {3}.", MissingFields,                      IIf(MissingFieldCount = 1, Global.VbNullString, "s"),                      IIf(MissingFieldCount = 1, "is", "are"),                      ActionName)
        End If
    End If

    ' display error and abort
    If LenB(ErrorMsg) > 0 Then
        MsgBox "Wait! You can't do that yet! " & ErrorMsg, vbOKOnly Or vbExclamation, "StealthBot"
        Exit Sub
    End If
    
    ' save fields
    Config.Username = Username
    Select Case cboMode.ListIndex
        Case M_LOGON
            Config.Password = Password
            Config.AccountMode = ACCOUNT_MODE_LOGON
        Case M_CREAT
            Config.Password = NPassword1
            Config.AccountMode = ACCOUNT_MODE_CREAT
        Case M_CHPWD
            Config.Password = Password
            Config.NewPassword = NPassword1
            Config.AccountMode = ACCOUNT_MODE_CHPWD
        Case M_RSPWD
            Config.RegisterEmailDefault = Email
            Config.AccountMode = ACCOUNT_MODE_RSPWD
        Case M_CHREG
            Config.RegisterEmailDefault = Email
            Config.RegisterEmailChange = NEmail1
            Config.AccountMode = ACCOUNT_MODE_CHREG
    End Select
    Config.Save

    If (m_FormIsModal) Then
        If (Not (frmChat.SettingsForm Is Nothing)) Then
            frmChat.SettingsForm.txtUsername = Username
            frmChat.SettingsForm.txtPassword = Password
            frmChat.SettingsForm.txtEmail = Email
        End If
        Unload Me
    ElseIf g_Connected And ds.AccountEntry Then
        Call modBNCS.DoAccountAction
    Else
        Call frmChat.DoConnect
    End If
End Sub

Private Sub SetFieldMode(Index As Short, ByVal Visible As Boolean,          Optional ByVal Caption As String = Global.VbNullString, Optional ByVal PasswordChar As String = Global.VbNullString)
    lblField(Index).Visible = Visible
    lblField(Index).Caption = Caption
    txtField(Index).Visible = Visible
    txtField(Index).PasswordChar = PasswordChar
End Sub

Private Sub cboMode_Change()
    ' set up fields based on mode
    Select Case cboMode.ListIndex
        Case M_LOGON
            lblModeDetail.Caption = "Log on to this account:"
            Call SetFieldMode(1, True, "&Password", "*")
            Call SetFieldMode(2, False)
            Call SetFieldMode(3, False)
        Case M_CREAT
            lblModeDetail.Caption = "Create this account:"
            Call SetFieldMode(1, True, "&Password", "*")
            Call SetFieldMode(2, True, "&Verify password", "*")
            Call SetFieldMode(3, False)
        Case M_CHPWD
            lblModeDetail.Caption = "Change the password for this account:"
            Call SetFieldMode(1, True, "&Old password", "*")
            Call SetFieldMode(2, True, "New &password", "*")
            Call SetFieldMode(3, True, "&Verify new password", "*")
        Case M_RSPWD
            lblModeDetail.Caption = "Request a password reset for this account:"
            Call SetFieldMode(1, True, "Registered Email &Address", Global.VbNullString)
            Call SetFieldMode(2, False)
            Call SetFieldMode(3, False)
        Case M_CHREG
            lblModeDetail.Caption = "Change the registered email address:"
            Call SetFieldMode(1, True, "&Old Email Address", Global.VbNullString)
            Call SetFieldMode(2, True, "New Email &Address", Global.VbNullString)
            Call SetFieldMode(3, True, "&Verify new Email Address", Global.VbNullString)
    End Select
    
    ' fill in fields
    txtField(0).Text = Username
    Select Case cboMode.ListIndex
        Case M_LOGON, M_CHPWD: txtField(1).Text = Password
        Case M_RSPWD, M_CHREG: txtField(1).Text = Email
        Case M_CREAT:          txtField(1).Text = Global.VbNullString
    End Select
    txtField(2).Text = Global.VbNullString
    txtField(3).Text = Global.VbNullString
End Sub

Private Sub cboMode_Click()
    cboMode_Change
End Sub

Private Sub Form_Load()
    Me.Icon = frmChat.Icon

    ' populate modes
    cboMode.AddItem "Account Logon (default)", M_LOGON
    cboMode.AddItem "Create Account", M_CREAT
    cboMode.AddItem "Change Password", M_CHPWD
    cboMode.AddItem "Reset Password", M_RSPWD
    cboMode.AddItem "Change Registered Email Address", M_CHREG
    
    ' load
    Username = Config.Username
    Password = Config.Password
    Email = Config.RegisterEmailDefault

    Select Case UCase$(m_Mode)
        Case ACCOUNT_MODE_CREAT:    cboMode.ListIndex = M_CREAT
        Case ACCOUNT_MODE_CHPWD:    cboMode.ListIndex = M_CHPWD
        Case ACCOUNT_MODE_RSPWD:    cboMode.ListIndex = M_RSPWD
        Case ACCOUNT_MODE_CHREG:    cboMode.ListIndex = M_CHREG
        Case Else:                  cboMode.ListIndex = M_LOGON
    End Select

    Call cboMode_Change

    If (m_FormIsModal) Then
        lblMode.Caption = "C&hoose what to do after connecting:"
        btnClose.Caption = "&Close"
        btnConnect.Caption = "&Save"
    ElseIf frmChat.sckBNet.State <> sckConnected Then
        lblMode.Caption = "C&hoose what to do after connecting:"
        btnClose.Caption = "&Close"
        btnConnect.Caption = "&Save and Connect"
    ElseIf ds.AccountEntry Then
        lblMode.Caption = "C&hoose what to do:"
        btnClose.Caption = "Dis&connect"
        btnConnect.Caption = "&Save and Do"
    Else
        lblMode.Caption = "C&hoose what to do after reconnecting:"
        btnClose.Caption = "&Close"
        btnConnect.Caption = "&Save and Reconnect"
    End If
End Sub

Public Sub ShowMode(ByVal Mode As String, Optional ByVal FormModal As FormShowConstants = vbModeless, Optional ByVal OwnerForm As Form)
    m_Mode = Mode
    m_FormIsModal = CBool(FormModal = vbModal)
    If m_FormIsModal Then
        Show FormModal, OwnerForm
    Else
        Show
    End If
End Sub

Public Sub LeftAccountEntryMode()
    If g_Connected Then
        Unload Me
    Else
        Call ShowMode(Config.AccountMode)
    End If
End Sub

Private Sub Form_Unload(Cancel As Short)
    If (Not m_FormIsModal) And (frmChat.sckBNet.State = sckConnected) And (ds.AccountEntry) Then
        frmChat.DoDisconnect
    End If
End Sub

Private Sub txtField_Change(Index As Short)
    Select Case Index
        Case 0
            Username = txtField(0).Text
        Case 1
            Select Case cboMode.ListIndex
                Case M_LOGON, M_CHPWD:  Password = txtField(1).Text
                Case M_RSPWD, M_CHREG:  Email = txtField(1).Text
                Case M_CREAT:           NPassword1 = txtField(1).Text
            End Select
        Case 2
            Select Case cboMode.ListIndex
                Case M_CHPWD:   NPassword1 = txtField(2).Text
                Case M_CREAT:   NPassword2 = txtField(2).Text
                Case M_CHREG:   NEmail1 = txtField(2).Text
            End Select
        Case 3
            Select Case cboMode.ListIndex
                Case M_CHPWD:   NPassword2 = txtField(3).Text
                Case M_CHREG:   NEmail2 = txtField(3).Text
            End Select
    End Select

    If (Not m_FormIsModal) And (frmChat.sckBNet.State = sckConnected) And (ds.AccountEntry) Then
        btnClose.Caption = "Dis&connect"
    Else
        btnClose.Caption = "&Cancel"
    End If
End Sub

End Class
End Namespace
