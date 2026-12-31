Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmDBGameSelection
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Sub cmdCancel_Click()
    frmDBManager.m_EntryName = Global.VbNullString

    Unload Me
End Sub

Private Sub cmdOK_Click()
    Dim Game As String
    
    Select Case (lvGames.SelectedItem.Index)
        Case 1:  Game = PRODUCT_W2BN
        Case 2:  Game = PRODUCT_STAR
        Case 3:  Game = PRODUCT_SEXP
        Case 4:  Game = PRODUCT_D2DV
        Case 5:  Game = PRODUCT_D2XP
        Case 6:  Game = PRODUCT_WAR3
        Case 7:  Game = PRODUCT_W3XP
        Case 8:  Game = PRODUCT_JSTR
        Case 9:  Game = PRODUCT_SSHR
        Case 10: Game = PRODUCT_DRTL
        Case 11: Game = PRODUCT_DSHR
        Case 12: Game = PRODUCT_CHAT
    End Select

    frmDBManager.m_EntryName = Game
    
    Unload Me
End Sub

Private Sub Form_Load()
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_W2BN).FullName, , 5)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_STAR).FullName, , 1)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_SEXP).FullName, , 2)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_D2DV).FullName, , 3)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_D2XP).FullName, , 4)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_WAR3).FullName, , 6)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_W3XP).FullName, , 11)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_JSTR).FullName, , 10)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_SSHR).FullName, , 12)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_DRTL).FullName, , 8)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_DSHR).FullName, , 9)
    Call lvGames.ListItems.Add(, , GetProductInfo(PRODUCT_CHAT).FullName, , 7)
End Sub

Private Sub lvGames_DblClick()
    Call cmdOK_Click
End Sub

Private Sub lvGames_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Then
        Call cmdOK_Click
    ElseIf KeyAscii = vbKeyEscape Then
        Call cmdCancel_Click
    End If
End Sub


End Class
End Namespace
