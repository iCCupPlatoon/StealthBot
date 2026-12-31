Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmDBNameEntry
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Sub cmdCancel_Click()
    frmDBManager.m_EntryName = Global.VbNullString

    Unload Me
End Sub

Private Sub cmdOK_Click()
    frmDBManager.m_EntryName = txtEntry.Text
    
    Unload Me
End Sub

Private Sub Form_Load()
    Me.Caption = StringFormat("New Entry - {0} Name", frmDBManager.m_EntryType)
    
    With txtEntry
        If LenB(frmDBManager.m_EntryName) = 0 Then
            lblEntry.Caption = StringFormat("Choose the name for this new {0} entry.", frmDBManager.m_EntryType)
            .Text = Global.VbNullString
        Else
            lblEntry.Caption = StringFormat("Rename this {0} entry.", frmDBManager.m_EntryType)
            .Text = frmDBManager.m_EntryName
            .SelStart = 0
            .SelLength = Len(frmDBManager.m_EntryName)
        End If
        
        If StrComp(frmDBManager.m_EntryType, "Clan", vbTextCompare) = 0 Then
            .MaxLength = 4
        Else
            .MaxLength = 30
        End If
         
        cmdOK.Enabled = CanSave()
    End With
End Sub

Private Sub txtEntry_Change()
    With txtEntry
        cmdOK.Enabled = CanSave()
    End With
End Sub

Private Sub txtName_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Then
        Call cmdOK_Click
    ElseIf KeyAscii = vbKeyEscape Then
        Call cmdCancel_Click
    End If
End Sub

Private Function CanSave() As Boolean
    With txtEntry
        CanSave = True
        CanSave = CanSave And (LenB(.Text) > 0)
        CanSave = CanSave And (Len(.Text) <= .MaxLength)
        CanSave = CanSave And (StrComp(.Text, "%", vbBinaryCompare) <> 0)
        CanSave = CanSave And (InStr(1, .Text, " ", vbBinaryCompare) = 0)
        CanSave = CanSave And (InStr(1, .Text, ",", vbBinaryCompare) = 0)
        CanSave = CanSave And (InStr(1, .Text, Chr$(34), vbBinaryCompare) = 0)
        
        ' Groups have slightly stricter names
        If StrComp(frmDBManager.m_EntryType, DB_TYPE_GROUP, vbBinaryCompare) = 0 Then
            CanSave = CanSave And (StrComp(Left(.Text, 1), "+", vbBinaryCompare) <> 0)
            CanSave = CanSave And (StrComp(Left(.Text, 1), "-", vbBinaryCompare) <> 0)
        End If
    End With
End Function


End Class
End Namespace
