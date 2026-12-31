Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modMenuObj
'Using the Menu APIs to Grow or Shrink a Menu During Run-time
'(c) Jon Vote, 2003
'
'Idioma Software Inc.
'jon@idioma-software.com
'www.idioma-software.com
'www.skycoder.com


'Adapted to StealthBot
' 2007-06-10, Andy T

    Option Explicit On

Public Declare Function GetMenu(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "GetMenu" Lib "user32"
Public Declare Function GetSubMenu(ByVal hMenu As Short, ByVal nPos As Short) As Short  '\ VB6: Declare Function "GetSubMenu" Lib "user32"
Public Declare Function DrawMenuBar(ByVal hWnd As Short) As Short  '\ VB6: Declare Function "DrawMenuBar" Lib "user32"
Public Declare Function CreatePopupMenu() As Short  '\ VB6: Declare Function "CreatePopupMenu" Lib "user32"
Public Declare Function GetMenuStringA(ByVal hMenu As Short, ByVal wIDItem As Short, ByVal lpString As String, ByVal nMaxCount As Short, ByVal wFlag As Short) As Short  '\ VB6: Declare Function "GetMenuString" Lib "user32"
Public Declare Function GetMenuItemID(ByVal hMenu As Short, ByVal nPos As Short) As Short  '\ VB6: Declare Function "GetMenuItemID" Lib "user32"
Public Declare Function GetMenuItemCount(ByVal hMenu As Short) As Short  '\ VB6: Declare Function "GetMenuItemCount" Lib "user32"
Public Declare Function GetMenuItemInfoA(ByVal hMenu As Short, ByVal uItemID As Short, ByVal ByPosition As Boolean, lpMenuItemInfo As MENUITEMINFO) As Short  '\ VB6: Declare Function "GetMenuItemInfo" Lib "user32"
Public Declare Function AppendMenuA(ByVal hMenu As Short, ByVal wFlags As Short, ByVal wIDNewItem As Short, ByVal lpNewItem As Object) As Short  '\ VB6: Declare Function "AppendMenu" Lib "user32"
Public Declare Function CheckMenuItem(ByVal hMenu As Short, ByVal wIDCheckItem As Short, ByVal wCheck As Short) As Short  '\ VB6: Declare Function "CheckMenuItem" Lib "user32"
Public Declare Function ModifyMenuA(ByVal hMenu As Short, ByVal uPosition As Short, ByVal uFlags As Short, ByVal uIDNewItem As Short, ByVal lpNewItemStr As Object) As Short  '\ VB6: Declare Function "ModifyMenu" Lib "user32"
Public Declare Function InsertMenuA(ByVal hMenu As Short, ByVal nPosition As Short, ByVal wFlags As Short, ByVal wIDNewItem As Short, ByVal lpNewItem As Object) As Short  '\ VB6: Declare Function "InsertMenu" Lib "user32"
Public Declare Function RemoveMenu(ByVal hMenu As Short, ByVal nPosition As Short, ByVal wFlags As Short) As Short  '\ VB6: Declare Function "RemoveMenu" Lib "user32"

'Possible Values() for wFlags
Public Const MF_BITMAP = &H4&        'Menu item is bitmap. lpNewItem = handle to bitmap.
Public Const MF_CHECKED = &H8&       'Check flag.
Public Const MF_DISABLED = &H2&      'Disable flag.
Public Const MF_ENABLED = &H0&       'Enable flag.
Public Const MF_GRAYED = &H1&        'Greyed flag.
Public Const MF_MENUBARBREAK = &H20& 'Separator - verticle line if popup.
Public Const MF_MENUBREAK = &H40&    'Separator - no columns.
Public Const MF_OWNERDRAW = &H100&   'Owner drawn.
Public Const MF_POPUP = &H10&        'Popup menu (Sub-menu).
Public Const MF_SEPARATOR = &H800&   'Seperator - dropdown only.
Public Const MF_STRING = &H0&        'Item is a string.
Public Const MF_UNCHECKED = &H0&     'Un-check flag.
 
'Refer to menu item by position or command (ID).
Public Const MF_BYCOMMAND = &H0&
Public Const MF_BYPOSITION = &H400&

'Menu Action Enum - possible user responses
Public Enum MenuAction
   ACTION_CONTINUE = 0
   ACTION_INSERT_ITEM_BEFORE = 1
   ACTION_INSERT_ITEM_AFTER = 2
   ACTION_INSERT_SUBMENU_BEFORE = 3
   ACTION_INSERT_SUBMENU_AFTER = 4
   ACTION_DELETE = 5
End Enum

Private m_menus As Collection

Public Function DynamicMenus() As Collection

    On Error GoTo ERROR_HANDLER
    
    If (m_menus Is Nothing) Then
        Set m_menus = New Collection
    End If
    
    Set DynamicMenus = m_menus
    
    Exit Function
    
ERROR_HANDLER:
    
    frmChat.AddChat g_Color.ErrorMessageText,  
        "Error (#" & Err.Number & "): " & Err.Description & " in modMenuObj.GetMenuByID()."
        
    Resume Next

End Function

Public Function GetMenuByID(ByVal lng As Integer) As Object

    On Error GoTo ERROR_HANDLER

    Dim i As Short
    
    For i = 1 To DynamicMenus.Count
        If (DynamicMenus(i).ID = lng) Then
            Set GetMenuByID = DynamicMenus(i)
            
            Exit Function
        End If
    Next i

    Exit Function
    
ERROR_HANDLER:
    
    frmChat.AddChat g_Color.ErrorMessageText,  
        "Error (#" & Err.Number & "): " & Err.Description & " in modMenuObj.GetMenuByID()."
        
    Resume Next

End Function

Public Sub MenuClick(hWnd As Integer, lngMenuCommand As Integer)
    
    On Error GoTo ERROR_HANDLER
    
    Dim obj As scObj

    obj = GetScriptObjByMenuID(lngMenuCommand)
    
    ' is this a dynamic scripting menu?
    If (obj.ObjName <> Global.VbNullString) Then
        On Error Resume Next

        RunInSingle obj.SCModule, obj.ObjName & "_Click"
    Else
        Dim i As Short
        
        For i = 1 To DynamicMenus.Count
            If (DynamicMenus(i).ID = lngMenuCommand) Then
                ' is this a default scripting menu?
                If (Left$(DynamicMenus(i).Name, 1) = Chr$(0)) Then
                    Dim s_name   As String
                    Dim sub_name As String

                    s_name =  
                        Split(Mid$(DynamicMenus(i).Name, 2), Chr$(0))(0)
                    sub_name =  
                        Split(Mid$(DynamicMenus(i).Name, 2), Chr$(0))(1)
                        
                    If (sub_name = "ENABLE|DISABLE") Then
                        If (DynamicMenus(i).Checked) Then
                            ProcessCommand GetCurrentUsername, "/disable " & s_name, True
                        Else
                            ProcessCommand GetCurrentUsername, "/enable " & s_name, True
                        End If
                    ElseIf (sub_name = "VIEW_SCRIPT") Then
                        If (Config.ScriptViewer = Global.VbNullString) Then
                            ShellOpenURL GetScriptDictionary(GetModuleByName(s_name))("Path"), , False
                        Else
                            ' Viewer path -> args -> script path
                            Shell Chr(34) & Config.ScriptViewer & Chr(34) & Space(1) &  
                                IIf(Len(Config.ScriptViewerArgs) > 0, Config.ScriptViewerArgs & Space(1), Global.VbNullString) &  
                                Chr(34) & GetScriptDictionary(GetModuleByName(s_name))("Path") & Chr(34)
                        End If
                    End If
                End If
                
                Exit For
            End If
        Next i
    End If
    
    Exit Sub
    
ERROR_HANDLER:
    
    frmChat.AddChat g_Color.ErrorMessageText,  
        "Error (#" & Err.Number & "): " & Err.Description & " in modMenuObj.MenuClick()."
        
    Resume Next
End Sub
End Module
End Namespace
