Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modChatQueue

    Option Explicit On

Public Sub ChatQueue_Initialize()
    If (BotVars.ChatDelay > 0) Then
        With frmChat.ChatQueueTimer
            .Interval = IIf(BotVars.ChatDelay <= 500, BotVars.ChatDelay, 500)
                
            .Enabled = True
        End With
    End If
    
End Sub

Public Function ChatQueueTimerProc()

    Dim CurrentUser  As clsUserObj
    Dim i            As Short
    Dim lastTimer    As Integer

    If (g_Channel.IsSilent) Then
        Exit Function
    End If

    For i = 1 To g_Channel.Users.Count
    
        Set CurrentUser = g_Channel.Users(i)
    
        If (CurrentUser.Queue.Count > 0) Then
            If Not frmChat.ListViewDrawDisabled Then
                frmChat.ListViewDrawDisabled = True
                DisableWindowRedraw frmChat.lvChannel.hWnd
            End If
            If ((modDateTime.GetTickCountMS() - CurrentUser.Queue(1).EventTick) >= BotVars.ChatDelay) Then
                CurrentUser.DisplayQueue
            End If
        End If
    Next i
    
    Set CurrentUser = Nothing
    If frmChat.ListViewDrawDisabled Then
        frmChat.ListViewDrawDisabled = False
        EnableWindowRedraw frmChat.lvChannel.hWnd
    End If

End Function
End Module
End Namespace
