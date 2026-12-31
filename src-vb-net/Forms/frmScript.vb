Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Public Class frmScript
    Inherits Form
    '\ TODO: дизайн VB6-формы и OCX-контролы не перенесены; создайте их в InitializeComponent
    Option Explicit On

Private m_Name      As String
Private m_sc_module As Module
Private m_arrObjs() As modScripting.scObj
Private m_ObjCount  As Short
Private m_Hidden    As Boolean

Public Function SetName(ByVal str As String)

    If (m_Name = Global.VbNullString) Then
        m_Name = str
    End If

End Function

Public Function GetName() As String

    GetName = m_Name

End Function

Public Function SetSCModule(ByRef SCModule As Module)

    If (m_sc_module Is Nothing) Then
        Set m_sc_module = SCModule
    End If

End Function

Public Function GetScriptModule() As Module

    Set GetScriptModule = m_sc_module

End Function

'// 6/22/2009 JSM - Adding wrapper function for MsgBox inside VB6 rather than
'//                 the scripting control. This keeps the focus on the form.
' made parameters optional, like the VBs equivalents -Ribose/2009-08-10
Public Function ShowMsgBox(ByVal Text As String, Optional ByVal opts As VbMsgBoxStyle = vbOKOnly,          Optional ByVal Title As String = Global.VbNullString) As VbMsgBoxResult

    ShowMsgBox = MessageBox.Show(Text, opts, Title)

End Function

' wrapper function for InputBox, too!
' made parameters optional, like the VBs equivalents -Ribose/2009-08-10
Public Function ShowInputBox(ByVal Text As String, Optional ByVal Title As String = Global.VbNullString,          Optional ByVal Default As String = Global.VbNullString, Optional ByVal XPos As Short = -1,          Optional ByVal YPos As Short = -1) As String

    If XPos = -1 And YPos = -1 Then
        ShowInputBox = InputBox(Text, Title, Default)
    ElseIf XPos = -1 Then
        ShowInputBox = InputBox(Text, Title, Default, , YPos)
    ElseIf YPos = -1 Then
        ShowInputBox = InputBox(Text, Title, Default, XPos)
    Else
        ShowInputBox = InputBox(Text, Title, Default, XPos, YPos)
    End If
    
End Function

Public Sub DrawLine(ByVal x1 As Single, ByVal y1 As Single, ByVal x2 As Single, ByVal y2 As Single, Optional ByVal Color As Integer = -1, Optional ByVal DrawRect As Boolean = False, Optional ByVal FillRect As Boolean = False)

    If Color = -1 Then
        If DrawRect Then
            If FillRect Then
                Line (x1, y1)-(x2, y2), , BF
            Else
                Line (x1, y1)-(x2, y2), , B
            End If
        Else
            Line (x1, y1)-(x2, y2)
        End If
    Else
        If DrawRect Then
            If FillRect Then
                Line (x1, y1)-(x2, y2), Color, BF
            Else
                Line (x1, y1)-(x2, y2), Color, B
            End If
        Else
            Line (x1, y1)-(x2, y2), Color
        End If
    End If

End Sub

'Public Function Objects(objIndex As Integer) As scObj
'
'    Objects = m_arrObjs(objIndex)
'
'End Function

Public Function ObjCount(Optional ObjType As String) As Short
    Dim i As Short
    If (ObjType <> Global.VbNullString) Then
        For i = 0 To m_ObjCount - 1
            If (StrComp(ObjType, m_arrObjs(i).ObjType, vbTextCompare) = 0) Then
                ObjCount = (ObjCount + 1)
            End If
        Next i
    Else
        ObjCount = m_ObjCount
    End If
End Function

Public Function CreateObj(ByVal ObjType As String, ByVal ObjName As String) As Object
    On Error Resume Next

    Dim obj As scObj
    
    Set CreateObj = Nothing
    If (Not ValidObjectName(ObjName)) Then Exit Function
    
    ' redefine array size & check for duplicate controls
    If (m_ObjCount) Then
        Dim i As Short ' loop counter variable

        For i = 0 To m_ObjCount - 1
            If (StrComp(m_arrObjs(i).ObjType, ObjType, vbTextCompare) = 0) Then
                If (StrComp(m_arrObjs(i).ObjName, ObjName, vbTextCompare) = 0) Then
                    Set CreateObj = m_arrObjs(i).obj
                
                    Exit Function
                End If
            End If
        Next i
        
        ReDim Preserve m_arrObjs(0 To m_ObjCount)
    Else
        ReDim m_arrObjs(0)
    End If

    Select Case (UCase$(ObjType))
        Case "BUTTON"
            If (ObjCount(ObjType) > 0) Then
                Load cmd(ObjCount(ObjType))
            End If
            
            Set obj.obj = cmd(ObjCount(ObjType))
        
        Case "CHECKBOX"
            If (ObjCount(ObjType) > 0) Then
                Load chk(ObjCount(ObjType))
            End If
            
            Set obj.obj = chk(ObjCount(ObjType))
        
        Case "COMBOBOX"
            If (ObjCount(ObjType) > 0) Then
                Load cmb(ObjCount(ObjType))
            End If
            
            Set obj.obj = cmb(ObjCount(ObjType))
        
        Case "FRAME"
            If (ObjCount(ObjType) > 0) Then
                Load fra(ObjCount(ObjType))
            End If
            
            Set obj.obj = fra(ObjCount(ObjType))
        
        Case "IMAGELIST"
            If (ObjCount(ObjType) > 0) Then
                Load iml(ObjCount(ObjType))
            End If
            
            Set obj.obj = iml(ObjCount(ObjType))
        
        Case "LABEL"
            If (ObjCount(ObjType) > 0) Then
                Load lbl(ObjCount(ObjType))
            End If
            
            Set obj.obj = lbl(ObjCount(ObjType))
        
        Case "LISTBOX"
            If (ObjCount(ObjType) > 0) Then
                Load lst(ObjCount(ObjType))
            End If
            
            Set obj.obj = lst(ObjCount(ObjType))
        
        Case "LISTVIEW"
            If (ObjCount(ObjType) > 0) Then
                Load lsv(ObjCount(ObjType))
            End If
            
            Set obj.obj = lsv(ObjCount(ObjType))
            
        Case "MENU"
            Set obj.obj = New clsMenuObj
            
            obj.obj.Name = GetName() & "_" & ObjName
            
            obj.obj.Parent = Me
            
            DynamicMenus.Add obj.obj
        
        Case "OPTIONBUTTON"
            If (ObjCount(ObjType) > 0) Then
                Load opt(ObjCount(ObjType))
            End If
            
            Set obj.obj = opt(ObjCount(ObjType))
        
        Case "PICTUREBOX"
            If (ObjCount(ObjType) > 0) Then
                Load pic(ObjCount(ObjType))
            End If
            
            Set obj.obj = pic(ObjCount(ObjType))
        
        Case "PROGRESSBAR"
            If (ObjCount(ObjType) > 0) Then
                Load prg(ObjCount(ObjType))
            End If
            
            Set obj.obj = prg(ObjCount(ObjType))
        
        Case "RICHTEXTBOX"
            If (ObjCount(ObjType) > 0) Then
                Load rtb(ObjCount(ObjType))
            End If
            
            Set obj.obj = rtb(ObjCount(ObjType))
            
            If Config.UrlDetection Then
                EnableURLDetect obj.obj.hWnd
            End If
        
        Case "TEXTBOX"
            If (ObjCount(ObjType) > 0) Then
                Load txt(ObjCount(ObjType))
            End If
            
            Set obj.obj = txt(ObjCount(ObjType))
            
        Case "TREEVIEW"
            If (ObjCount(ObjType) > 0) Then
                Load trv(ObjCount(ObjType))
            End If
            
            Set obj.obj = trv(ObjCount(ObjType))
            
    End Select
    
    obj.obj.Visible = True

    ' store our module name & type
    obj.ObjName = ObjName
    obj.ObjType = ObjType

    ' store object
    m_arrObjs(m_ObjCount) = obj
    
    ' increment object counter
    m_ObjCount = (m_ObjCount + 1)

    ' return object
    Set CreateObj = obj.obj
End Function

Public Sub DestroyObjs()

    On Error GoTo ERROR_HANDLER

    Dim i As Short
    
    For i = m_ObjCount - 1 To 0 Step -1
        DestroyObj m_arrObjs(i).ObjName
    Next i
    
    Exit Sub

ERROR_HANDLER:
    
    frmChat.AddChat g_Color.ErrorMessageText,          "Error (#" & Err.Number & "): " & Err.Description & " in frmScript.DestroyObjs()."
        
    Resume Next
    
End Sub

Public Sub DestroyObj(ByVal ObjName As String)

    On Error GoTo ERROR_HANDLER

    Dim i     As Short
    Dim Index As Short
    
    If (m_ObjCount = 0) Then
        Exit Sub
    End If
    
    Index = m_ObjCount
    
    For i = 0 To m_ObjCount - 1
        If (StrComp(m_arrObjs(i).ObjName, ObjName, vbTextCompare) = 0) Then
            Index = i
        
            Exit For
        End If
    Next i
    
    If (Index >= m_ObjCount) Then
        Exit Sub
    End If
    
    Select Case (UCase$(m_arrObjs(Index).ObjType))
        Case "BUTTON"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload cmd(m_arrObjs(Index).obj.Index)
            Else
                cmd(0).Visible = False
            End If
        
        Case "CHECKBOX"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload chk(m_arrObjs(Index).obj.Index)
            Else
                chk(0).Visible = False
            End If
        
        Case "COMBOBOX"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload cmb(m_arrObjs(Index).obj.Index)
            Else
                cmb(0).Visible = False
            End If
        
        Case "FRAME"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload fra(m_arrObjs(Index).obj.Index)
            Else
                fra(0).Visible = False
            End If
        
        Case "IMAGELIST"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload iml(m_arrObjs(Index).obj.Index)
            Else
                iml(0).ListImages.Clear
            End If
        
        Case "LABEL"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload lbl(m_arrObjs(Index).obj.Index)
            Else
                lbl(0).Visible = False
            End If
        
        Case "LISTBOX"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload lst(m_arrObjs(Index).obj.Index)
            Else
                With lst(0)
                    .Clear
                    .Visible = False
                End With
            End If
        
        Case "LISTVIEW"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload lsv(m_arrObjs(Index).obj.Index)
            Else
                With lsv(0)
                    .ListItems.Clear
                    .Visible = False
                End With
            End If
            
        Case "MENU"
            m_arrObjs(Index).obj.Class_Terminate
        
        Case "OPTIONBUTTON"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload opt(m_arrObjs(Index).obj.Index)
            Else
                opt(0).Visible = False
            End If
        
        Case "PICTUREBOX"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload pic(m_arrObjs(Index).obj.Index)
            Else
                pic(0).Visible = False
            End If
        
        Case "PROGRESSBAR"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload prg(m_arrObjs(Index).obj.Index)
            Else
                With prg(0)
                    .Value = 0
                    .Visible = False
                End With
            End If
        
        Case "RICHTEXTBOX"
            DisableURLDetect m_arrObjs(Index).obj.hWnd

            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload rtb(m_arrObjs(Index).obj.Index)
            Else
                With rtb(0)
                    .Text = ""
                    .Visible = False
                End With
            End If
        
        Case "TEXTBOX"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload txt(m_arrObjs(Index).obj.Index)
            Else
                With txt(0)
                    .Text = ""
                    .Visible = False
                End With
            End If
            
        Case "TREEVIEW"
            If (m_arrObjs(Index).obj.Index > 0) Then
                Unload trv(m_arrObjs(Index).obj.Index)
            Else
                With trv(0)
                    .Nodes.Clear
                    .Visible = False
                End With
            End If
        
    End Select
    
    Set m_arrObjs(Index).obj = Nothing
    
    If (Index < m_ObjCount) Then
        For i = Index To ((m_ObjCount - 1) - 1)
            m_arrObjs(i) = m_arrObjs(i + 1)
        Next i
    End If
    
    If (m_ObjCount > 1) Then
        ReDim Preserve m_arrObjs(0 To m_ObjCount - 1)
    Else
        ReDim m_arrObjs(0)
    End If
    
    m_ObjCount = (m_ObjCount - 1)
    
    Exit Sub
    
ERROR_HANDLER:
    
    frmChat.AddChat g_Color.ErrorMessageText,          "Error (#" & Err.Number & "): " & Err.Description & " in frmScript.DestroyObjs()."
        
    Resume Next
    
End Sub

Public Function GetObjByName(ByVal ObjName As String) As Object
    Dim i As Short
    
    For i = 0 To m_ObjCount - 1
        If (StrComp(m_arrObjs(i).ObjName, ObjName, vbTextCompare) = 0) Then
            Set GetObjByName = m_arrObjs(i).obj

            Exit Function
        End If
    Next i
End Function

Private Function GetScriptObjByIndex(ByVal ObjType As String, ByVal Index As Short) As scObj
    Dim i As Short

    For i = 0 To m_ObjCount - 1
        If (StrComp(ObjType, m_arrObjs(i).ObjType, vbTextCompare) = 0) Then
            If (m_arrObjs(i).obj.Index = Index) Then
                GetScriptObjByIndex = m_arrObjs(i)
                
                Exit For
            End If
        End If
    Next i
End Function

Public Sub ClearObjs()
    On Error GoTo ERROR_HANDLER

    Dim i As Short
    
    For i = m_ObjCount - 1 To 0 Step -1
        Select Case (UCase$(m_arrObjs(i).ObjType))
            Case "CHECKBOX"
                chk(m_arrObjs(i).obj.Index).Value = vbUnchecked
                
            Case "COMBOXBOX"
                cmb(m_arrObjs(i).obj.Index).Text = ""
            
            Case "FRAME"
            
            Case "IMAGELIST"
                iml(m_arrObjs(i).obj.Index).ListImages.Clear
            
            Case "LISTBOX"
                lst(m_arrObjs(i).obj.Index).Clear
            
            Case "LISTVIEW"
                lsv(m_arrObjs(i).obj.Index).ListItems.Clear
                
            Case "MENU"
            
            Case "OPTIONBUTTON"
                opt(m_arrObjs(i).obj.Index).Value = False

            Case "PICTUREBOX"
                pic(m_arrObjs(i).obj.Index).Picture = Nothing
            
            Case "PROGRESSBAR"
                prg(m_arrObjs(i).obj.Index).Value = 0
            
            Case "RICHTEXTBOX"
                rtb(m_arrObjs(i).obj.Index).Text = ""
                
            Case "TEXTBOX"
                txt(m_arrObjs(i).obj.Index).Text = ""
            
            Case "TREEVIEW"
                trv(m_arrObjs(i).obj.Index).Nodes.Clear
            
        End Select
    Next i

    Exit Sub

ERROR_HANDLER:
    
    frmChat.AddChat g_Color.ErrorMessageText,          "Error (#" & Err.Number & "): " & Err.Description & " in ClearObjs()."
        
    Resume Next
End Sub

Public Sub AddChat(ByVal rtbName As String, ParamArray saElements() As Object)
    Dim arr() As Object
    
    arr() = saElements
    
    Call DisplayRichText(GetObjByName(rtbName), arr)
End Sub

'//////////////////////////////////////////////////////
'//Events
'//////////////////////////////////////////////////////

Public Sub Initialize()
    On Error Resume Next
    
    RunInSingle m_sc_module, m_Name & "_Initialize"
    RunInSingle m_sc_module, m_Name & "_Load"
End Sub

Private Sub Form_Activate()
    On Error Resume Next
    
    RunInSingle m_sc_module, m_Name & "_Activate"
End Sub

Private Sub Form_Click()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_Click"
End Sub

Private Sub Form_DblClick()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_DblClick"
End Sub

Private Sub Form_Deactivate()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_Deactivate"
End Sub

Private Sub Form_GotFocus()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_GotFocus"
End Sub

Private Sub Form_KeyDown(KeyCode As Short, Shift As Short)
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_KeyDown", KeyCode, Shift
End Sub

Private Sub Form_KeyPress(KeyAscii As Short)
    On Error Resume Next

    If (RunInSingle(m_sc_module, m_Name & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub Form_KeyUp(KeyCode As Short, Shift As Short)
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_KeyUp", KeyCode, Shift
End Sub

Private Sub Form_Load()
    Me.Icon = frmChat.Icon
End Sub

Private Sub Form_LostFocus()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_LostFocus"
End Sub

Private Sub Form_MouseDown(Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub Form_MouseMove(Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub Form_MouseUp(Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub Form_Paint()
    On Error Resume Next
    
    If (m_Hidden = True) Then
        RunInSingle m_sc_module, m_Name & "_Load"
        
        m_Hidden = False
    End If

    RunInSingle m_sc_module, m_Name & "_Paint"
End Sub

Private Sub Form_QueryUnload(Cancel As Short, UnloadMode As Short)
    On Error Resume Next

    If (RunInSingle(m_sc_module, m_Name & "_QueryUnload", UnloadMode)) Then
        ' vetoed
        Cancel = 1
    End If
End Sub

Private Sub Form_Resize()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_Resize"
End Sub

Private Sub Form_Terminate()
    On Error Resume Next

    RunInSingle m_sc_module, m_Name & "_Terminate"
End Sub

Public Sub Form_Unload(Cancel As Short)
    On Error Resume Next

    If (m_Hidden = False) Then
        If (RunInSingle(m_sc_module, m_Name & "_Unload")) Then
            ' vetoed
            Exit Sub
        End If
        
        Me.Hide
        m_Hidden = True
        Cancel = 1
    End If
End Sub

Private Sub cmd_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub cmd_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub cmd_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub cmd_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub cmd_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub cmd_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub cmd_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub cmd_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub cmd_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Button", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub lbl_Change(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Label", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Change"
End Sub

Private Sub lbl_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Label", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub lbl_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Label", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub lbl_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Label", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub lbl_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Label", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub lbl_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Label", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub lst_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub lst_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub lst_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub lst_ItemCheck(Index As Short, Item As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_ItemCheck", Item
End Sub

Private Sub lst_ItemClick(Index As Short, Item As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_ItemClick", Item
End Sub

Private Sub lst_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub lst_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub lst_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub lst_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub lst_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub lst_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub lst_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub lst_Scroll(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Scroll"
End Sub

Private Sub lsv_ItemClick(Index As Short, ByVal Item As ListItem)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_ItemClick", Item
End Sub

Private Sub lsv_ColumnClick(Index As Short, ByVal ColumnHeader As ColumnHeader)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_ColumnClick", ColumnHeader
End Sub

Private Sub lsv_AfterLabelEdit(Index As Short, Cancel As Short, NewString As String)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_AfterLabelEdit", NewString)) Then
        ' vetoed
        Cancel = 1
    End If
End Sub

Private Sub lsv_BeforeLabelEdit(Index As Short, Cancel As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_BeforeLabelEdit")) Then
        ' vetoed
        Cancel = 1
    End If
End Sub

Private Sub lsv_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub lsv_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub lsv_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub lsv_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub lsv_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub lsv_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub lsv_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub lsv_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub lsv_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub lsv_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ListView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub opt_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub opt_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub opt_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub opt_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub opt_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub opt_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub opt_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub opt_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub opt_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub opt_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("OptionButton", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub pic_Change(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Change"
End Sub

Private Sub pic_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub pic_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub pic_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub pic_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub pic_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub pic_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub pic_LinkClose(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LinkClose"
End Sub

Private Sub pic_LinkError(Index As Short, LinkErr As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LinkError", LinkErr
End Sub

Private Sub pic_LinkNotify(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LinkNotify"
End Sub

Private Sub pic_LinkOpen(Index As Short, Cancel As Short)

     On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_LinkOpen")) Then
        ' vetoed
        Cancel = 1
    End If
End Sub

Private Sub pic_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub pic_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub pic_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub pic_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
 
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub pic_Paint(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Paint"
End Sub

Private Sub pic_Resize(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("PictureBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Resize"
    
End Sub

Private Sub rtb_Change(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Change"
End Sub

Private Sub rtb_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub rtb_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub rtb_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub rtb_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub rtb_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
    
End Sub

Private Sub rtb_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub rtb_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub rtb_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub rtb_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
 
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub rtb_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub rtb_SelChange(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("RichTextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_SelChange"
End Sub

Private Sub txt_Change(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Change"
End Sub

Private Sub txt_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub txt_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub txt_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub txt_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub txt_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub txt_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub txt_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub txt_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub txt_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub txt_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TextBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub chk_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub chk_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub chk_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub chk_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub chk_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub chk_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub chk_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub chk_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMode", Button, Shift, x, y
End Sub

Private Sub chk_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("CheckBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub cmb_Change(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Change"
End Sub

Private Sub cmb_Click(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub cmb_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub cmb_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub cmb_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub cmb_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub cmb_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub cmb_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub cmb_Scroll(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("ComboBox", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Scroll"
End Sub

Private Sub trv_AfterLabelEdit(Index As Short, Cancel As Short, NewString As String)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_AfterLabelEdit", NewString)) Then
        ' vetoed
        Cancel = 1
    End If
End Sub

Private Sub trv_BeforeLabelEdit(Index As Short, Cancel As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_BeforeLabelEdit")) Then
        ' vetoed
        Cancel = 1
    End If
End Sub

Private Sub trv_Click(Index As Short)
    
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("TreeView", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub trv_Collapse(Index As Short, ByVal Node As Node)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Collapse", Node
    
End Sub

Private Sub trv_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub trv_Expand(Index As Short, ByVal Node As Node)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Expand", Node
    
End Sub

Private Sub trv_GotFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_GotFocus"
End Sub

Private Sub trv_KeyDown(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyDown", KeyCode, Shift
End Sub

Private Sub trv_KeyPress(Index As Short, KeyAscii As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    If (RunInSingle(m_sc_module, m_Name & "_" & obj.ObjName & "_KeyPress", KeyAscii)) Then
        ' vetoed
        KeyAscii = 0
    End If
End Sub

Private Sub trv_KeyUp(Index As Short, KeyCode As Short, Shift As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_KeyUp", KeyCode, Shift
End Sub

Private Sub trv_LostFocus(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_LostFocus"
End Sub

Private Sub trv_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("TreeView", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub trv_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("TreeView", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub trv_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("TreeView", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub trv_NodeCheck(Index As Short, ByVal Node As Node)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_NodeCheck", Node
    
End Sub

Private Sub trv_NodeClick(Index As Short, ByVal Node As Node)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("TreeView", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_NodeClick", Node
    
End Sub

Private Sub prg_Click(Index As Short)
    
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ProgressBar", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub prg_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ProgressBar", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub prg_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ProgressBar", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub prg_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("ProgressBar", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub

Private Sub fra_Click(Index As Short)
    
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Frame", Index)
    
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_Click"
End Sub

Private Sub fra_DblClick(Index As Short)
    On Error Resume Next

    Dim obj As scObj

    obj = GetScriptObjByIndex("Frame", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_DblClick"
End Sub

Private Sub fra_MouseDown(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Frame", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseDown", Button, Shift, x, y
End Sub

Private Sub fra_MouseMove(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Frame", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseMove", Button, Shift, x, y
End Sub

Private Sub fra_MouseUp(Index As Short, Button As Short, Shift As Short, x As Single, y As Single)
    On Error Resume Next
    
    Dim obj As scObj
    
    obj = GetScriptObjByIndex("Frame", Index)
    RunInSingle m_sc_module, m_Name & "_" & obj.ObjName & "_MouseUp", Button, Shift, x, y
End Sub


End Class
End Namespace
