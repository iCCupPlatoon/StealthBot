Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmProfile
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Const FIELD_AGE As Short = 1
Private Const FIELD_SEX As Short = 2
Private Const FIELD_LOC As Short = 3
Private Const FIELD_PRF As Short = 4

Private m_IsWriting As Boolean

Private Sub cmdCancel_Click()
    
    Unload Me

End Sub

Private Sub cmdOK_Click()
    
    If m_IsWriting Then
        Call SetProfile(GetRTBText(rtbField(FIELD_LOC).hWnd),                          GetRTBText(rtbField(FIELD_PRF).hWnd),                          GetRTBText(rtbField(FIELD_SEX).hWnd))
    End If
    
    Unload Me

End Sub

Private Sub Form_Load()
    Dim i As Short

    Me.Icon = frmChat.Icon

    #If COMPILE_DEBUG <> 1 Then
        HookWindowProc Me.hWnd
    #End If
End Sub

Private Sub Form_Unload(Cancel As Short)
    Dim i As Short
    
    lblUsername.Caption = Global.VbNullString

    frmChat.cboSendHadFocus = True

    #If COMPILE_DEBUG <> 1 Then
        UnhookWindowProc Me.hWnd
    #End If
End Sub

Public Sub PrepareForProfile(ByVal Username As String, ByVal IsWriting As Boolean)
    Dim i As Short
    
    ' store for later
    m_IsWriting = IsWriting

    ' correct caps
    If IsWriting Then Username = BotVars.Username

    ' set Username
    With lblUsername
        .Caption = Username
        .Font = Config.ChatFont
        .Font.Size = Config.ChatFontSize
    End With

    ' set caption
    If IsWriting Then
        Caption = StringFormat("Editing Profile - {0}", Username)
    Else
        Caption = StringFormat("Profile - {0}", Username)
    End If

    ' command buttons
    cmdOK.Caption = IIf(IsWriting, "&Write", "&Done")
    cmdOK.Cancel = IsWriting
    cmdCancel.Visible = IsWriting

    ' set up fields
    For i = rtbField.LBound To rtbField.UBound
        With rtbField(i)
            .Font = Config.ChatFont
            .Font.Size = Config.ChatFontSize
            .TextRTF = Global.VbNullString
            .Locked = Not IsWriting Or i = FIELD_AGE
            If .Locked Then
                ' reading
                EnableRichText .hWnd
                EnableURLDetect .hWnd
            Else
                ' writing
                DisableRichText .hWnd
                DisableURLDetect .hWnd
            End If
        End With
    Next i

    ' request own profile
    If IsWriting Then Call RequestProfile(Username, reqUserInterface)

End Sub

Public Sub SetKey(ByVal KeyName As String, ByVal KeyValue As String)
    Dim Index        As Short
    Dim saElements() As Object
    Dim arr()        As Object
    Dim i            As Integer
    Dim StyleBold    As Boolean
    Dim StyleItal    As Boolean
    Dim StyleUndl    As Boolean
    Dim StyleStri    As Boolean

    ' make sure shown
    Show

    'frmChat.AddChat vbWhite, "[Profile] " & KeyName & " == " & KeyValue

    Select Case KeyName
        Case "Profile\Age":         Index = FIELD_AGE
        Case "Profile\Sex":         Index = FIELD_SEX
        Case "Profile\Location":    Index = FIELD_LOC
        Case "Profile\Description": Index = FIELD_PRF
        Case Else:                  Exit Sub
    End Select

    With rtbField(Index)
        If Not .Locked Then
            ' writing
            .HideSelection = True
            SetTextSelection .hWnd, 0, -1
            SetSelectedRTBText .hWnd, KeyValue
            SetTextSelection .hWnd, 0, -1
            .SelBold = False
            .SelItalic = False
            .SelUnderline = False
            .SelFontName = .Font.Name
            .SelColor = vbWhite
            SetTextSelection .hWnd, -1, -1
            .HideSelection = False
        Else
            ' reading
            .HideSelection = True
            .TextRTF = Global.VbNullString

            ReDim saElements(0 To 2)
            saElements(0) = Global.VbNullString
            saElements(1) = vbWhite
            saElements(2) = KeyValue
            If ApplyGameColors(saElements(), arr()) Then
                saElements() = arr()
            End If

            ' place each element
            For i = LBound(saElements) To UBound(saElements) Step 3
                DisplayRichTextElement rtbField(Index), saElements(), i, StyleBold, StyleItal, StyleUndl, StyleStri
            Next i
            SetTextSelection .hWnd, -1, -1
            .HideSelection = False
        End If
    End With

    SetFocus

End Sub

Private Sub rtbField_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    Dim sClipboard As String
    Dim sParam As Integer, eParam As Integer, iLength As Integer

    With rtbField(Index)
        If Not .Locked Then
            ' writing
            Select Case KeyCode
                Case vbKeyB
                    If Shift = vbCtrlMask Then
                        SetSelectedRTBText .hWnd, Chr$(255) & "cb"
                        KeyCode = 0
                    End If

                Case vbKeyU
                    If Shift = vbCtrlMask Then
                        SetSelectedRTBText .hWnd, Chr$(255) & "cu"
                        KeyCode = 0
                    End If

                Case vbKeyI
                    If Shift = vbCtrlMask Then
                        SetSelectedRTBText .hWnd, Chr$(255) & "ci"
                        KeyCode = 0
                    End If

                Case vbKeyReturn
                    If Shift = vbCtrlMask Then
                        ' CTRL+ENTER: OK
                        KeyCode = 0
                        cmdOK_Click
                    End If

                Case vbKeyC
                    If Shift = vbCtrlMask Then
                        sClipboard = GetRTBText(.hWnd, True)
                        If Len(sClipboard) > 0 Then SetClipboardText sClipboard, .hWnd
                        KeyCode = 0
                    End If

                Case vbKeyV
                    If Shift = vbCtrlMask Then
                        sClipboard = GetClipboardText(.hWnd, iLength)
                        If iLength > 0 Then
                            DisableWindowRedraw .hWnd
                            GetTextSelection .hWnd, sParam, eParam
                            SetSelectedRTBText .hWnd, sClipboard
                            SetTextSelection .hWnd, 0, -1
                            .SelFontName = .Font.Name
                            SetTextSelection .hWnd, eParam + iLength, eParam + iLength
                            KeyCode = 0
                            EnableWindowRedraw .hWnd
                            PerformWindowRedraw .hWnd
                        End If
                    End If

                Case vbKeyX
                    If Shift = vbCtrlMask Then
                        sClipboard = GetRTBText(.hWnd, True)
                        If Len(sClipboard) > 0 Then SetClipboardText sClipboard, .hWnd
                        SetSelectedRTBText .hWnd, Global.VbNullString
                        KeyCode = 0
                    End If

                Case vbKeyA, vbKeyReturn, vbKeyUp, vbKeyDown, vbKeyLeft, vbKeyRight, vbKeyHome, vbKeyEnd, vbKeyPageDown, vbKeyPageUp
                    ' don't disable these

                Case Else
                    ' disable CTRL+L, CTRL+E, CTRL+R, CTRL+I and lots of funny ones
                    If (Shift = vbCtrlMask) Then KeyCode = 0

            End Select
        Else
            ' reading
            Select Case KeyCode
                Case vbKeyReturn
                    If Shift = vbCtrlMask Or Index = rtbField.UBound Then
                        ' CTRL+ENTER or ENTER in last field: OK
                        cmdOK_Click
                    End If

                Case vbKeyC, vbKeyX
                    If Shift = vbCtrlMask Then
                        sClipboard = GetRTBText(.hWnd, True)
                        If Len(sClipboard) > 0 Then SetClipboardText sClipboard, .hWnd
                        KeyCode = 0
                    End If

                Case vbKeyV
                    If Shift = vbCtrlMask Then
                        KeyCode = 0
                    End If

                Case vbKeyA, vbKeyUp, vbKeyDown, vbKeyLeft, vbKeyRight, vbKeyHome, vbKeyEnd, vbKeyPageDown, vbKeyPageUp
                    ' don't disable these

                Case Else
                    ' disable CTRL+L, CTRL+E, CTRL+R, CTRL+I and lots of funny ones
                    If Shift = vbCtrlMask Then KeyCode = 0

            End Select
        End If
    End With

End Sub

Private Sub rtbField_KeyPress(Index As Short, KeyAscii As Short)
    If KeyAscii = vbKeyReturn And Index < rtbField.UBound Then
        KeyAscii = 0
        rtbField(Index + 1).SetFocus
    End If
End Sub

End Class
End Namespace
