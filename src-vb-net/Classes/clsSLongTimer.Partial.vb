Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Class clsSLongTimer
    Option Explicit On

Private m_TmrObj   As Object
Private m_Interval As Short
Private m_Counter  As Double

Public Property Get tmr() As Object

    Set tmr = m_TmrObj

End Property

Public Property Let tmr(ByRef o As Object)

    Set m_TmrObj = o

End Property

Public Property Get Parent() As Form

    Set Parent = m_TmrObj.Parent

End Property

Public Property Get Index() As Short

    Index = m_TmrObj.Index

End Property

Public Property Get Name() As String

    Name = m_TmrObj.Name

End Property

Public Property Get Tag() As String

    Tag = m_TmrObj.Tag

End Property

Public Property Let Tag(ByVal str As String)

    m_TmrObj.Tag = str

End Property

Public Property Get Interval() As Short

    Interval = m_Interval

End Property

Public Property Let Interval(ByVal i As Short)

    m_Interval = i

End Property

Public Property Get Enabled() As Boolean

    Enabled = m_TmrObj.Enabled

End Property

Public Property Let Enabled(ByVal bln As Boolean)

    m_TmrObj.Enabled = bln

End Property

Public Property Get Counter() As Double

    Counter = m_Counter

End Property

Public Property Let Counter(ByVal i As Double)

    m_Counter = i
    
End Property
End Class
End Namespace
