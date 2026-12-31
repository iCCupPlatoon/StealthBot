Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmCatch
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Sub chkFlashOnCaughtPhrase_Click()
    If Config.FlashOnCatchPhrases <> CBool(chkFlashOnCaughtPhrase.Value) Then
        Config.FlashOnCatchPhrases = CBool(chkFlashOnCaughtPhrase.Value)
        Call Config.Save
    End If
End Sub

Private Sub cmdDone_Click()
    Dim i As Short, f As Short
    ReDim Preserve Catch(0)
    If lbCatch.ListCount < 0 Then
        Unload Me
        Exit Sub
    End If
    
    f = FreeFile
    Open GetFilePath(FILE_CATCH_PHRASES) For Output As #f
    
    For i = 0 To lbCatch.ListCount
        Catch(i) = lbCatch.List(i)
        Print #f, lbCatch.List(i)
        If i <> lbCatch.ListCount Then ReDim Preserve Catch(0 To UBound(Catch) + 1)
    Next i
    
    Close #f
    Unload Me
End Sub

Private Sub cmdEdit_Click()
    If lbCatch.ListIndex >= 0 Then
        txtModify.Text = lbCatch.Text
        lbCatch.RemoveItem lbCatch.ListIndex
    End If
End Sub

Private Sub cmdOutAdd_Click()
    If txtModify.Text <> Global.VbNullString Then
        lbCatch.AddItem txtModify.Text
        txtModify.Text = Global.VbNullString
    End If
End Sub

Private Sub cmdOutRem_Click()
    If lbCatch.ListIndex >= 0 Then
        lbCatch.RemoveItem lbCatch.ListIndex
    End If
End Sub

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    If Config.FlashOnCatchPhrases Then
        chkFlashOnCaughtPhrase.Value = vbChecked
    End If
    
    Dim i As Short
    For i = LBound(Catch) To UBound(Catch)
        If Catch(i) <> Global.VbNullString Then
            lbCatch.AddItem Catch(i)
        End If
    Next i
End Sub

Private Sub Form_Unload(Cancel As Short)
    Call cmdDone_Click
End Sub

End Class
End Namespace
