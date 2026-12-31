Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmKeyManager
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private KeyProducts As Dictionary

Private m_editing As String

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    
    ' Set default button states
    cmdAdd.Enabled = False
    cmdEdit.Enabled = False
    cmdDelete.Enabled = False
    cmdSetKey.Enabled = False
    
    ' Create a lookup for product codes to icon indexes
    Set KeyProducts = New Dictionary
    KeyProducts.Add &H1, 3  ' STAR
    KeyProducts.Add &H2, 3  ' STAR
    KeyProducts.Add &H4, 4  ' W2BN
    KeyProducts.Add &H5, 1  ' D2DV (beta, defunct)
    KeyProducts.Add &H6, 5  ' D2DV
    KeyProducts.Add &H7, 5  ' D2DV
    KeyProducts.Add &H9, 1  ' D2DV (stress test, defunct)
    KeyProducts.Add &HA, 6  ' D2XP
    KeyProducts.Add &HC, 6  ' D2XP
    KeyProducts.Add &HD, 1  ' WAR3 (beta, defunct)
    KeyProducts.Add &HE, 7  ' WAR3
    KeyProducts.Add &HF, 7  ' WAR3
    KeyProducts.Add &H11, 1 ' W3XP (beta, defunct)
    KeyProducts.Add &H12, 8 ' W3XP
    KeyProducts.Add &H13, 1 ' W3XP (retail, disabled)
    KeyProducts.Add &H17, 3 ' STAR (online upgrade)
    KeyProducts.Add &H18, 5 ' D2DV (online upgrade)
    KeyProducts.Add &H19, 6 ' D2XP (online upgrade)
    
    Call Local_LoadCDKeys
    
    If lvKeys.ListItems.Count > 0 Then
        Set lvKeys.SelectedItem = lvKeys.ListItems(1)
        lvKeys_Click
    End If
End Sub

Private Sub Form_Unload(Cancel As Short)
    On Error Resume Next
    frmChat.SettingsForm.Show
    frmChat.SettingsForm.SetFocus
End Sub

Private Sub cmdAdd_Click()
    ProcessKey txtActiveKey.Text
    
    m_editing = Global.VbNullString
    
    txtActiveKey.Text = Global.VbNullString
    lvKeys.SetFocus
End Sub

Private Sub cmdDelete_Click()
    If Not (lvKeys.SelectedItem Is Nothing) Then
        lvKeys.ListItems.Remove lvKeys.SelectedItem.Index
    End If
End Sub

Private Sub cmdDone_Click()
    If LenB(m_editing) > 0 Then
        ProcessKey m_editing
        m_editing = Global.VbNullString
    End If
    
    Call Local_WriteCDKeys
    
    Unload Me
End Sub

Private Sub cmdSetKey_Click()
    If ((Not (frmChat.SettingsForm Is Nothing)) And (Not (lvKeys.SelectedItem Is Nothing))) Then
        If ((lvKeys.SelectedItem.SmallIcon = 6) Or (lvKeys.SelectedItem.SmallIcon = 8)) Then
            frmChat.SettingsForm.txtExpKey.Text = lvKeys.SelectedItem.Tag
        Else
            frmChat.SettingsForm.txtCDKey.Text = lvKeys.SelectedItem.Tag
        End If
        
        Call cmdDone_Click
    End If
End Sub

Private Sub cmdEdit_Click()
    If Not (lvKeys.SelectedItem Is Nothing) Then
        m_editing = lvKeys.SelectedItem.Tag
        lvKeys.ListItems.Remove lvKeys.SelectedItem.Index
        With txtActiveKey
            .Text = m_editing
            .SetFocus
            .SelStart = 0
            .SelLength = Len(.Text)
        End With
    End If
End Sub

Private Sub lvKeys_Click()
    Dim Value As Boolean
    Value = (Not (lvKeys.SelectedItem Is Nothing))
    
    cmdEdit.Enabled = Value
    cmdDelete.Enabled = Value
    cmdSetKey.Enabled = Value
End Sub

Private Sub lvKeys_DblClick()
    Call cmdSetKey_Click
End Sub

Private Sub lvKeys_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Then
        Call cmdSetKey_Click
    ElseIf KeyAscii = vbKeyEscape Then
        Call cmdDone_Click
    End If
End Sub

Private Sub txtActiveKey_GotFocus()
    cmdEdit.Enabled = False
    cmdDelete.Enabled = False
    cmdSetKey.Enabled = False
End Sub

Private Sub txtActiveKey_Change()
    cmdAdd.Enabled = (Len(txtActiveKey.Text) > 0)
End Sub

Private Sub txtActiveKey_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn And cmdAdd.Enabled Then
        Call cmdAdd_Click
    ElseIf KeyAscii = vbKeyEscape Then
        If LenB(m_editing) > 0 Then
            ProcessKey m_editing
    
            m_editing = Global.VbNullString
            
            txtActiveKey.Text = Global.VbNullString
            lvKeys.SetFocus
        ElseIf LenB(txtActiveKey.Text) > 0 Then
            txtActiveKey.Text = Global.VbNullString
        Else
            Call cmdDone_Click
        End If
    End If
End Sub

Private Sub ProcessKey(ByVal sKey As String)
    Dim oKey As clsKeyDecoder
    Dim KeyProduct As Integer

    Set oKey = New clsKeyDecoder
    oKey.Initialize sKey
    If Not oKey.IsValid Then
        KeyProduct = -1
    Else
        KeyProduct = oKey.ProductValue
    End If
    
    AddUnique oKey.GetKeyForDisplay(), GetImageIndex(KeyProduct), oKey.Key
    
    Set oKey = Nothing
End Sub

' Adds the specified text and image while checking for duplicates
Private Sub AddUnique(ByVal strNewValue As String, ByVal image As Short, ByVal Tag As String)
    Dim Item As ListItem
    
    For Each Item In lvKeys.ListItems
        If StrComp(Item.Tag, Tag, vbTextCompare) = 0 Then Exit Sub
    Next Item
    
    AddItem strNewValue, image, Tag
End Sub

' Adds the specified text and image regardless of duplicates
Private Sub AddItem(ByVal Text As String, ByVal image As Short, ByVal Tag As String)
    With lvKeys.ListItems.Add(, , Text, , image)
        .Tag = Tag
    End With
End Sub

' Returns the image used to identify the key.
Private Function GetImageIndex(ByVal productCode As Integer) As Short
    If productCode = -1 Then GetImageIndex = 1: Exit Function    ' invalid
    
    If KeyProducts.Exists(productCode) Then
        GetImageIndex = KeyProducts.Item(productCode)
    Else
        GetImageIndex = 2   ' unrecognized
    End If
End Function


Private Sub Local_LoadCDKeys()
    Dim Keys As Collection
    Dim sKey As Object
    Set Keys = ListFileLoad(GetFilePath(FILE_KEY_LIST))
    
    For Each sKey In Keys
        sKey = CStr(Trim(sKey))
        If Len(sKey) > 0 Then ProcessKey sKey
    Next sKey
End Sub

Private Sub Local_WriteCDKeys()
    Dim Keys As Collection
    Dim Item As ListItem
    
    Set Keys = New Collection
    
    For Each Item In lvKeys.ListItems
        Keys.Add Item.Tag
    Next Item
    
    ListFileSave GetFilePath(FILE_KEY_LIST), Keys
    
    Set Keys = Nothing
End Sub

End Class
End Namespace
