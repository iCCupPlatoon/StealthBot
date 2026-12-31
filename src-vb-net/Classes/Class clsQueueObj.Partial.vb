Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Class clsQueueObj
    Option Explicit On

Private m_ObjID    As Double
Private m_Message  As String
Private m_Priority As Short
Private m_Response As String
Private m_Tag      As String

Public Property Let ID(ByVal i As Double)

    If (m_ObjID > 0) Then
        Exit Property
    End If
    
    m_ObjID = i
    
End Property

Public Property Get ID() As Double

    ID = m_ObjID
    
End Property

Public Property Let Message(ByVal Msg As String)

    m_Message = Msg
    
End Property

Public Property Get Message() As String

    Message = m_Message
    
End Property

Public Property Let Priority(ByVal pri As Short)

    m_Priority = pri
    
End Property

Public Property Get Priority() As Short

    Priority = m_Priority
    
End Property

Public Property Let Tag(ByVal Tag As String)

    m_Tag = Tag

End Property

Public Property Get Tag() As String

    Tag = m_Tag

End Property

Public Property Let ResponseTo(ByVal sUser As String)

    m_Response = sUser

End Property

Public Property Get ResponseTo() As String

    ResponseTo = m_Response

End Property


End Class
End Namespace
