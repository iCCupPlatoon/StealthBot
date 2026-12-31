Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmQuickChannel
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    
    frmQuickChannel.KeyPreview = True
    
    Dim i As Short
    
    ' bounds of Channel controls
    For i = Channel.LBound To Channel.UBound
        Channel(i) = QC(i)
    Next i
End Sub

Private Sub cmdCancel_Click()
    Unload Me
End Sub

Private Sub Form_KeyPress(KeyAscii As Short)
    If KeyAscii = vbKeyReturn Then
        Call cmdDone_Click
    ElseIf KeyAscii = vbKeyEscape Then
        Call cmdCancel_Click
    End If
End Sub

Private Sub cmdDone_Click()
    Dim i As Short
    
    'write the qc list
    ' bounds of Channel controls
    For i = Channel.LBound To Channel.UBound
        QC(i) = Channel(i).Text
    Next i
    
    SaveQuickChannels
    
    PrepareQuickChannelMenu
    
    Unload Me
End Sub

End Class
End Namespace
