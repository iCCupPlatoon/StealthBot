Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Module modRegistry
' http://www.devx.com/vb2themax/Tip/19134

Private Declare Function RegOpenKeyExA()  '\ VB6: Declare Function "RegOpenKeyEx" Lib "advapi32.dll"
    (ByVal hKey As Integer, ByVal lpSubKey As String, ByVal ulOptions As Integer,  
    ByVal samDesired As Integer, phkResult As Integer) As Integer
Private Declare Function RegCloseKey()  '\ VB6: Declare Function "RegCloseKey" Lib "advapi32.dll"
    Long
Private Declare Function RegQueryValueEx()  '\ VB6: Declare Function "RegQueryValueEx" Lib "advapi32.dll"
    "RegQueryValueExA" (ByVal hKey As Integer, ByVal lpValueName As String,  
    ByVal lpReserved As Integer, lpType As Integer, lpData As Object,  
    lpcbData As Integer) As Integer
Private Declare Sub RtlMoveMemory()  '\ VB6: Declare Sub "CopyMemory" Lib "kernel32"
    Any, Source As Object, ByVal numBytes As Integer)

Const KEY_READ = &H20019  ' ((READ_CONTROL Or KEY_QUERY_VALUE Or
                          ' KEY_ENUMERATE_SUB_KEYS Or KEY_NOTIFY) And (Not
                          ' SYNCHRONIZE))

Private Const REG_SZ = 1
Private Const REG_EXPAND_SZ = 2
Private Const REG_BINARY = 3
Private Const REG_DWORD = 4
Private Const REG_MULTI_SZ = 7
Private Const ERROR_MORE_DATA = 234

Public Const HKEY_LOCAL_MACHINE = &H80000002

' Read a Registry value
'
' Use KeyName = "" for the default value
' If the value isn't there, it returns the DefaultValue
' argument, or Empty if the argument has been omitted
'
' Supports DWORD, REG_SZ, REG_EXPAND_SZ, REG_BINARY and REG_MULTI_SZ
' REG_MULTI_SZ values are returned as a null-delimited stream of strings
' (VB6 users can use SPlit to convert to an array of string)

Public Function GetRegistryValue(ByVal hKey As Integer, ByVal KeyName As String,  
    ByVal ValueName As String, Optional DefaultValue As Object) As Object
    Dim handle As Integer
    Dim resLong As Integer
    Dim resString As String
    Dim resBinary() As Byte
    Dim Length As Integer
    Dim retVal As Integer
    Dim valueType As Integer
    
    ' Prepare the default result
    GetRegistryValue = IIf(IsMissing(DefaultValue), Empty, DefaultValue)
    
    ' Open the key, exit if not found.
    If RegOpenKeyEx(hKey, KeyName, 0, KEY_READ, handle) Then
        Exit Function
    End If
    
    ' prepare a 1K receiving resBinary
    Length = 1024
    ReDim resBinary(0 To Length - 1) As Byte
    
    ' read the registry key
    retVal = RegQueryValueEx(handle, ValueName, 0, valueType, resBinary(0),  
        Length)
    ' if resBinary was too small, try again
    If retVal = ERROR_MORE_DATA Then
        ' enlarge the resBinary, and read the value again
        ReDim resBinary(0 To Length - 1) As Byte
        retVal = RegQueryValueEx(handle, ValueName, 0, valueType, resBinary(0),  
            Length)
    End If
    
    ' return a value corresponding to the value type
    Select Case valueType
        Case REG_DWORD
            CopyMemory resLong, resBinary(0), 4
            GetRegistryValue = resLong
        Case REG_SZ, REG_EXPAND_SZ
            ' copy everything but the trailing null char
            resString = Space$(Length - 1)
            CopyMemory ByVal resString, resBinary(0), Length - 1
            GetRegistryValue = resString
        Case REG_BINARY
            ' resize the result resBinary
            If Length <> UBound(resBinary) + 1 Then
                ReDim Preserve resBinary(0 To Length - 1) As Byte
            End If
            GetRegistryValue = resBinary()
        Case REG_MULTI_SZ
            ' copy everything but the 2 trailing null chars
            resString = Space$(Length - 2)
            CopyMemory ByVal resString, resBinary(0), Length - 2
            GetRegistryValue = resString
        Case Else
            RegCloseKey handle
            Err.Raise 1001, , "Unsupported value type"
    End Select
    
    ' close the registry key
    RegCloseKey handle
End Function



End Module
End Namespace
