Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modMediaPlayer
' modMediaPlayer.bas
' Copyright (C) 2008 Eric Evans

    Option Explicit On

' fake polymorphism by returning dynamic object to client
Public Function MediaPlayer() As Object

    ' determine selected media player type
    If (StrComp(BotVars.MediaPlayer, "iTunes", vbTextCompare) = 0) Then
        Set MediaPlayer = New clsiTunes
    Else
        Set MediaPlayer = New clsWinamp
    End If

End Function
End Module
End Namespace
