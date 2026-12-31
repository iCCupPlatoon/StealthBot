Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmFilters
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On
Private OldMaxBlockIndex    As Short
Private OldMaxFilterIndex   As Short
' Updated later to erase old entries

Private Sub cmdAdd_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Call Form_MouseMove(0, 0, 0, 0)
End Sub

Private Sub cmdDone_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Call Form_MouseMove(0, 0, 0, 0)
End Sub

Private Sub cmdOutAdd_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Call Form_MouseMove(0, 0, 0, 0)
End Sub

Private Sub cmdEdit_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblMI.Caption = "Allows you to edit the selected item."
End Sub

Private Sub cmdOutAdd_Click()
    If txtOutAdd(0).Text <> Global.VbNullString And txtOutAdd(1).Text <> Global.VbNullString Then
        lvReplace.ListItems.Add lvReplace.ListItems.Count + 1, , txtOutAdd(0).Text
        lvReplace.ListItems.Item(lvReplace.ListItems.Count).ListSubItems.Add , , txtOutAdd(1).Text
        txtOutAdd(0).Text = Global.VbNullString
        txtOutAdd(1).Text = Global.VbNullString
        txtOutAdd(0).SetFocus
    End If
End Sub

Private Sub cmdEdit_Click()
    If lbText.ListIndex <> -1 Then
        txtAdd.Text = lbText.Text
        Call cmdRem_CLick
    ElseIf lbBlock.ListIndex <> -1 Then
        txtAdd.Text = lbBlock.Text
        Call cmdRem_CLick
    ElseIf Not (lvReplace.SelectedItem Is Nothing) Then
        txtOutAdd(0).Text = lvReplace.ListItems.Item(lvReplace.SelectedItem.Index).Text
        txtOutAdd(1).Text = lvReplace.ListItems.Item(lvReplace.SelectedItem.Index).ListSubItems.Item(1).Text
        Call cmdOutRem_Click
    End If
End Sub

Private Sub cmdOutRem_Click()
    If Not (lvReplace.SelectedItem Is Nothing) Then
        If lvReplace.SelectedItem.Index > 0 Then lvReplace.ListItems.Remove lvReplace.SelectedItem.Index
    End If
End Sub

Private Sub cmdOutRem_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblMI.Caption = "Removes the selected item from the list."
End Sub

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
    Dim i As Short, s As String
    
    optText.Value = True
    
    s = ReadINI("TextFilters", "Total", FILE_FILTERS)
    If StrictIsNumeric(s) Then
        i = Val(s)
        OldMaxFilterIndex = i
        
        If i > 0 Then
            For i = 1 To i
                s = ReadINI("TextFilters", "Filter" & i, FILE_FILTERS)
                
                If LenB(s) > 0 Then
                    lbText.AddItem s
                End If
            Next i
        End If
    End If
    
    s = ReadINI("BlockList", "Total", FILE_FILTERS)
    If StrictIsNumeric(s) Then
        i = Val(s)
        OldMaxBlockIndex = i
        
        If i > 0 Then
            For i = 1 To i
                s = ReadINI("BlockList", "Filter" & i, FILE_FILTERS)
                
                If LenB(s) > 0 Then
                    lbBlock.AddItem s
                End If
            Next i
        End If
    End If
    
    s = ReadINI("Outgoing", "Total", FILE_FILTERS)
    If StrictIsNumeric(s) Then
        i = Val(s)
        
        For i = 1 To i
            s = Replace(ReadINI("Outgoing", "Find" & i, FILE_FILTERS), "¦", " ")
            
            If LenB(s) > 0 Then
                lvReplace.ListItems.Add lvReplace.ListItems.Count + 1, , s
                lvReplace.ListItems.Item(lvReplace.ListItems.Count).ListSubItems.Add , , Replace(ReadINI("Outgoing", "Replace" & i, FILE_FILTERS), "¦", " ")
            End If
        Next i
    End If
    
    Call optType_Click(0)
End Sub

Private Sub cmdDone_Click()
    Unload Me
End Sub

Private Sub cmdRem_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblMI.Caption = "Clicking this button will remove any usernames or filters that you have selected on either list."
End Sub

Private Sub cmdRem_CLick()
    If lbText.ListIndex <> -1 Then lbText.RemoveItem lbText.ListIndex
    If lbBlock.ListIndex <> -1 Then lbBlock.RemoveItem lbBlock.ListIndex
End Sub

Private Sub lbBlock_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblMI.Caption = "Adding usernames to this list will cause the bot to completely block any and all messages from their username. The filter system supports wildcards. Example: Adding 'floodbot*' to the list will cause the bot to stop any messages coming from anybody whose name starts with the word 'FloodBot'. The filter is not applied to whispers."
End Sub

Private Sub lbText_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblMI.Caption = "Adding filters to this list will cause the bot to completely block any and all messages containing the text you added. Useful for blocking annoying floodbot or other spams."
End Sub

Private Sub Form_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    lblMI.Caption = "Incoming chat filters are toggled by pressing CTRL + F inside the bot." &          Global.VbNewLine & "Outgoing filters are permanently active."
End Sub

Private Sub cmdAdd_Click()
    If optBlock.Value = True Then
        lbBlock.AddItem txtAdd.Text
    Else
        lbText.AddItem txtAdd.Text
    End If
    txtAdd.Text = Global.VbNullString
End Sub

Private Sub Form_Unload(Cancel As Short)
    Dim i As Short
    i = -1
    
    ' Write text filters
    If lbText.ListCount > 0 Then
        For i = 1 To lbText.ListCount
            WriteINI "TextFilters", "Filter" & i, lbText.List(i - 1), FILE_FILTERS
        Next i
        
        WriteINI "TextFilters", "Total", lbText.ListCount, FILE_FILTERS
    Else
        WriteINI "TextFilters", "Total", 0, FILE_FILTERS
    End If
    
    ' Erase old text filters
    If i >= 0 And i < OldMaxFilterIndex Then
        For i = i To OldMaxFilterIndex
            WriteINI "TextFilters", "Filter" & i, "-", FILE_FILTERS
        Next i
    End If
    
    ' Write block list
    i = -1
    If lbBlock.ListCount <> 0 Then
        For i = 1 To lbBlock.ListCount
            WriteINI "BlockList", "Filter" & i, lbBlock.List(i - 1), FILE_FILTERS
        Next i
        
        WriteINI "BlockList", "Total", lbBlock.ListCount, FILE_FILTERS
    Else
        WriteINI "BlockList", "Total", 0, FILE_FILTERS
    End If
    
    ' Erase old blocked items
    If i >= 0 And i < OldMaxBlockIndex Then
        For i = i To OldMaxBlockIndex
            WriteINI "BlockList", "Filter" & i, "-", FILE_FILTERS
        Next i
    End If
    
    ' Write new outgoing filters
    If lvReplace.ListItems.Count <> 0 Then
        For i = 1 To lvReplace.ListItems.Count
            WriteINI "Outgoing", "Find" & i, Replace(lvReplace.ListItems.Item(i).Text, " ", "¦"), FILE_FILTERS
            WriteINI "Outgoing", "Replace" & i, Replace(lvReplace.ListItems.Item(i).ListSubItems.Item(1).Text, " ", "¦"), FILE_FILTERS
        Next i
        
        WriteINI "Outgoing", "Total", lvReplace.ListItems.Count, FILE_FILTERS
    Else
        WriteINI "Outgoing", "Total", 0, FILE_FILTERS
    End If
    
    Call frmChat.LoadOutFilters
    Call frmChat.LoadArray(LOAD_FILTERS, gFilters())
    Call frmChat.LoadArray(LOAD_BLOCKLIST, g_Blocklist())
End Sub

Private Sub optBlock_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Call lbBlock_MouseMove(0, 0, 0, 0)
End Sub

Private Sub optText_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    Call lbText_MouseMove(0, 0, 0, 0)
End Sub

Private Sub optType_Click(Index As Short)
    Dim i As Byte
    Dim a As Boolean
    
    If Index = 0 Then   'Incoming Filters Clicked
        optType(1).Value = False
        optType(0).Value = True
        a = True
    Else                'Outgoing Filters Clicked
        optType(0).Value = False
        optType(1).Value = True
        a = False
    End If
    
    lbText.Visible = a
    lbBlock.Visible = a
    txtAdd.Visible = a
    cmdAdd.Visible = a
    cmdRem.Visible = a
    
    For i = 0 To IncomingLbl.UBound
        IncomingLbl(i).Visible = a
    Next i
    
    For i = 0 To OutgoingLbl.UBound
        OutgoingLbl(i).Visible = Not a
    Next i
    
    optText.Visible = a
    optBlock.Visible = a
    lvReplace.Visible = Not a
    txtOutAdd(0).Visible = Not a
    txtOutAdd(1).Visible = Not a
    cmdOutRem.Visible = Not a
    cmdOutAdd.Visible = Not a
End Sub

Private Sub optType_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    If Index = 0 Then
        lblMI.Caption = "Change your incoming chat filters (message filters) here."
    Else
        lblMI.Caption = "Change your outgoing chat filters here."
    End If
End Sub

End Class
End Namespace
