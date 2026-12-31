Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Class clsCRC32
    Option Explicit On

Private Const CRC32_POLYNOMIAL As Integer = &HEDB88320

Private CRC32Table(0 To 255) As Integer

'Public Functions
Private Sub InitCRC32()
    Static CRC32Initialized As Boolean
    
    Dim i      As Integer
    Dim j      As Integer
    Dim K      As Integer
    Dim XorVal As Integer
    
    If (CRC32Initialized) Then
        Exit Sub
    End If
    
    CRC32Initialized = True
    
    For i = 0 To 255
        K = i
        
        For j = 1 To 8
            If K And 1 Then XorVal = CRC32_POLYNOMIAL Else XorVal = 0
            If K < 0 Then K = ((K And &H7FFFFFFF) \ 2) Or &H40000000 Else K = K \ 2
            K = K Xor XorVal
        Next j
        
        CRC32Table(i) = K
    Next i
End Sub

Public Function CRC32(ByRef Data() As Byte) As Integer
    Dim i As Integer
    Dim j As Integer
    
    Call InitCRC32
    
    CRC32 = &HFFFFFFFF
    
    If UBound(Data) >= LBound(Data) Then
        For i = LBound(Data) To UBound(Data)
            j = Data(i) Xor (CRC32 And &HFF&)
            
            If (CRC32 < 0) Then
                CRC32 = ((CRC32 And &H7FFFFFFF) \ &H100&) Or &H800000
            Else
                CRC32 = CRC32 \ &H100&
            End If
                
            CRC32 = (CRC32 Xor CRC32Table(j))
        Next i
    End If
    
    CRC32 = (Not (CRC32))
End Function

Public Function GetFileCRC32(ByVal FilePath As String) As Integer
    Dim Data() As Byte
    Dim f      As Short
    
    f = FreeFile
    
    Open FilePath For Binary Access Read As #f
        ReDim Data(0 To LOF(f) - 1)
        Get f, , Data
    Close #f
    
    GetFileCRC32 = CRC32(Data)
End Function

'Modified from code given to me by David Fritts (sneakcharm@yahoo.com)
Public Function ValidateExecutable() As Boolean
    On Error GoTo ValidateExecutable_Error
    
    'Dim CRC32          As clsCRC32
    Dim strFilePath     As String
    Dim intFreeFile     As Short
    Dim Data()          As Byte
    Dim FileCRC(0 To 7) As Byte
    Dim strComputedCRC  As String * 8
    Dim lngComputedCRC  As Integer

    'Set CRC32 = New clsCRC32
    
    strFilePath = App.Path & "/" & App.EXEName & ".exe"
    
    'Generate a CRC for ourselves
    intFreeFile = FreeFile
    
    'read the sections you want to protect
    Open strFilePath For Binary Access Read As #intFreeFile
        If LOF(intFreeFile) > 8 Then
            ReDim Data(0 To LOF(intFreeFile) - 9)
            Get #intFreeFile, , Data
        Else
            Data = Global.VbNullString
        End If
    Close #intFreeFile
    
    'Compute the new CRC
    lngComputedCRC = CRC32(Data)
    strComputedCRC = ZeroOffset(lngComputedCRC, 8)
    
    'Read a CRC from ourselves
    intFreeFile = FreeFile
    
    Open strFilePath For Binary Access Read As #intFreeFile
        If LOF(intFreeFile) > 8 Then
            Seek #intFreeFile, LOF(intFreeFile) - 8
            Get #intFreeFile, , FileCRC
        End If
    Close #intFreeFile
    
    If (StrComp(strComputedCRC, ByteArrToString(FileCRC), vbBinaryCompare) = 0) Then
        ValidateExecutable = True
    Else
        ValidateExecutable = False
    End If
    
    'Set CRC32 = Nothing

ValidateExecutable_Exit:
    Exit Function

ValidateExecutable_Error:
    ValidateExecutable = True
    
    System.Diagnostics.Debug.WriteLine "Error " & Err.Number & " (" & Err.Description & ") in procedure " &  
        "ValidateExecutable of Module modCRC32Checksum"
        
    Resume ValidateExecutable_Exit
End Function
End Class
End Namespace
