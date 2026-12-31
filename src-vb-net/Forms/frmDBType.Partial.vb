Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmDBType
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private m_path As String

Private Sub Form_Load()
    cbxChoice.ListIndex = 0
End Sub

Private Sub btnDelete_Click()
    Unload Me
End Sub

Private Sub btnSave_Click(Index As Short)
    Call frmDBManager.ImportDatabase(m_path, cbxChoice.ListIndex)
    
    Unload Me
End Sub

Public Sub SetFilePath(strPath As String)
    m_path = strPath
End Sub

End Class
End Namespace
