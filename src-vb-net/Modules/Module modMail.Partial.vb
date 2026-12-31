Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modMail
'modMail - project StealthBot - authored 8/3/04 andy@stealthbot.net
    Option Explicit On

Private CurrentOpenFile As Short
Private CurrentRecord   As Integer

Private MailFile        As String

Public Sub AddMail(ByRef tsMsg As udtMail)
    Call OpenMailFile
    
    Put #CurrentOpenFile, CurrentRecord + 1, tsMsg
    
    Call CloseMailFile
End Sub

Public Function GetMailCount(ByVal sUser As String) As Integer
    Dim mTemp As udtMail
    Dim i     As Integer
    Dim Count As Integer
    
    Call OpenMailFile
    
    If (CurrentRecord > 0) Then
        For i = 1 To CurrentRecord
            Get #CurrentOpenFile, i, mTemp
            
            If (StrComp(sUser, RTrim(mTemp.To), vbTextCompare) = 0) Then
                Count = Count + 1
            End If
        Next i
        
        GetMailCount = Count
    Else
        GetMailCount = 0
    End If
    
    Call CloseMailFile
End Function

Public Sub GetMailMessage(ByVal sUser As String, ByRef theMessage As udtMail)
    Dim msgTemp As udtMail
    Dim i       As Integer
    
    Call OpenMailFile
    
    If (CurrentRecord > 0) Then
        For i = 1 To CurrentRecord
            Get #CurrentOpenFile, i, msgTemp
            
            If (StrComp(sUser, RTrim(msgTemp.To), vbTextCompare) = 0) Then
                theMessage = msgTemp
                
                ' Trim off the buffer space from the message.
                theMessage.To = Trim(theMessage.To)
                theMessage.From = Trim(theMessage.From)
                theMessage.Message = Trim(theMessage.Message)
                
                With msgTemp
                    .To = Global.VbNullString
                End With
                
                Put #CurrentOpenFile, i, msgTemp
                
                Exit For
            End If
        Next i
    Else
        With theMessage
            .To = Global.VbNullString
            .From = Global.VbNullString
            .Message = Global.VbNullString
        End With
    End If
    
    Call CloseMailFile
End Sub

Public Sub OpenMailFile()
    On Error GoTo ERROR_HANDLER

    Dim temp As udtMail
    Dim f    As Short
    Dim i    As Integer
    
    f = FreeFile
    
    MailFile = GetFilePath(FILE_MAILDB)
    
    If (LenB(Dir$(MailFile)) = 0) Then
        Open MailFile For Output As #f
        Close #f
    End If
    
    Open MailFile For Random As #f Len = LenB(temp)
    
    If (LOF(f) > 0) Then
        i = LOF(f) \ LenB(temp)
        
        If (LOF(f) Mod LenB(temp) <> 0) Then
            i = (i + 1)
        End If
    Else
        i = 0
    End If
    
    CurrentRecord = i
    CurrentOpenFile = f
    
    Exit Sub
    
ERROR_HANDLER:
    Call frmChat.AddChat(vbRed, "Error: " & Err.Description & " in " &  
        "OpenMailFile().")
    
    Exit Sub
End Sub

Public Sub CloseMailFile()
    Close #CurrentOpenFile
End Sub

Public Sub CleanUpMailFile()
    Dim tMail() As udtMail
    Dim tTemp   As udtMail
    Dim i       As Integer
    Dim c       As Integer
    
    Call OpenMailFile
    
    If (CurrentRecord > 0) Then
        ReDim tMail(1 To CurrentRecord)
        
        If (LOF(CurrentOpenFile) > 0) Then
            ' mail in the mail file
            ' collect valid entries and rewrite it
            For i = 1 To CurrentRecord
                Get #CurrentOpenFile, i, tTemp
                
                tMail(i) = tTemp
            Next i
        End If
        
        Call CloseMailFile
        
        ' Zap the old file
        Call Kill(MailFile)
        
        ' Write a new mail file
        Call OpenMailFile
        
        c = 1

        For i = 1 To UBound(tMail)
            If (Len(Trim(tMail(i).To)) > 0) Then
                Put #CurrentOpenFile, c, tMail(i)
                
                c = (c + 1)
            End If
        Next i
    End If

    Call CloseMailFile
End Sub
End Module
End Namespace
