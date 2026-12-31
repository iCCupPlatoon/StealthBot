Imports System
Imports System.Runtime.InteropServices
Imports Microsoft.VisualBasic
Imports System.Windows.Forms

Namespace StealthBot

Partial Class clsKeyDecoder
' clsKeyDecoder.cls
' Copyright (C) 2016
' Provides access to the BNCSutil key decoding functions

    Option Explicit On


' BNCSutil.dll functions
Private Declare Function kd_quick()  '\ VB6: Declare Function "kd_quick" Lib "BNCSutil.dll"
    (ByVal CDKey As String, ByVal ClientToken As Integer, ByVal ServerToken As Integer,  
    PublicValue As Integer, Product As Integer, ByVal HashBuffer As String, ByVal BufferLen As Integer) As Integer

Private Declare Function kd_init() As Short  '\ VB6: Declare Function "kd_init" Lib "BNCSutil.dll"

Private Declare Function kd_create()  '\ VB6: Declare Function "kd_create" Lib "BNCSutil.dll"
    (ByVal CDKey As String, ByVal KeyLength As Integer) As Integer
    
Private Declare Function kd_free()  '\ VB6: Declare Function "kd_free" Lib "BNCSutil.dll"
    (ByVal decoder As Integer) As Integer
    
Private Declare Function kd_val2Length()  '\ VB6: Declare Function "kd_val2Length" Lib "BNCSutil.dll"
    (ByVal decoder As Integer) As Integer
    
Private Declare Function kd_product()  '\ VB6: Declare Function "kd_product" Lib "BNCSutil.dll"
    (ByVal decoder As Integer) As Integer
    
Private Declare Function kd_val1()  '\ VB6: Declare Function "kd_val1" Lib "BNCSutil.dll"
    (ByVal decoder As Integer) As Integer
    
Private Declare Function kd_val2()  '\ VB6: Declare Function "kd_val2" Lib "BNCSutil.dll"
    (ByVal decoder As Integer) As Integer
    
Private Declare Function kd_longVal2()  '\ VB6: Declare Function "kd_longVal2" Lib "BNCSutil.dll"
    (ByVal decoder As Integer, ByVal Out As Integer) As Integer
    
Private Declare Function kd_isValid()  '\ VB6: Declare Function "kd_isValid" Lib "BNCSutil.dll"
    (ByVal decoder As Integer) As Integer


Private m_ProductLookup As Dictionary

Private m_Result As Integer    ' The result of the decoder initialization
Private m_Handle As Integer    ' A handle to this decoder
Private m_Key As String     ' The key supplied during initialization
Private m_HashCalcd As Integer ' The size of the returned hash.
Private m_Hash() As Byte    ' The celculated keyhash

' Performs initial key analysis
Public Function Initialize(ByVal strCdKey As String) As Boolean
    strCdKey = UCase$(CDKeyReplacements(strCdKey))

    If m_Result = -1 Then
        m_Result = kd_init()
    End If
    
    If m_Result > 0 Then
        If m_Handle > 0 Then
            Call kd_free(m_Handle)
        End If
        m_Handle = kd_create(strCdKey, Len(strCdKey))
        Initialize = True
    Else
        Initialize = False
    End If

    m_HashCalcd = False
    m_Key = strCdKey
End Function

' Returns true if the key was successfully validated
Public Property Get IsValid() As Boolean
    IsValid = CBool(kd_isValid(m_Handle) = 1)
End Property

' Returns the key provided in Initialize()
Public Property Get Key() As String
Attribute Key.VB_UserMemId = 0
    Key = m_Key
End Property

' Return the length of the key
Public Property Get KeyLength() As Short
    KeyLength = Len(m_Key)
End Property

' Returns the key's product value
Public Property Get ProductValue() As Integer
    ProductValue = kd_product(m_Handle)
End Property

' Returns the key's public value
Public Property Get PublicValue() As Integer
    PublicValue = kd_val1(m_Handle)
End Property

' Returns the key's private value
Public Property Get PrivateValue() As String
    Dim arrStr() As Byte
    Dim sBuffer As String
    
    ReDim arrStr(0 To kd_val2Length(m_Handle) - 1)
    
    If (kd_longVal2(m_Handle, VarPtr(arrStr(0))) <= 0) Then
        Call CopyMemory(arrStr(0), kd_val2(m_Handle), 4)
    End If
    
    sBuffer = ByteArrToString(arrStr())
    
    PrivateValue = sBuffer
End Property

' Returns the calculated hash of the key's product, public, and private values.
Public Property Get Hash() As String
    If (Not m_HashCalcd) Then
        Hash = Global.VbNullString
        Exit Property
    End If
    
    Hash = ByteArrToString(m_Hash)
End Property

' Calculates the key's hash
Public Function CalculateHash(ByVal ClientToken As Integer, ByVal ServerToken As Integer, Optional ByVal LogonSystem As Integer = BNCS_NLS) As Boolean
On Error GoTo ERROR_HANDLER:
    Dim Buffer As clsDataBuffer
    
    ' if private value is 0
    If Not IsValid Then
        CalculateHash = False
        Exit Function
    End If
    
    Set Buffer = New clsDataBuffer
    
    With Buffer
        .InsertDWord ClientToken
        .InsertDWord ServerToken
        .InsertDWord ProductValue
        .InsertDWord PublicValue
        If LogonSystem = BNCS_NLS And KeyLength <> 26 Then
            .InsertDWord 0&
        End If
        .InsertNonNTString PrivateValue
        If KeyLength = 26 Then
            ' standard SHA-1
            Call modSHA1.CalculateSHA1(.GetDataAsByteArr(), m_Hash(), shaStandard)
        Else
            ' XSHA-1 for non-W3 keys
            Call modSHA1.CalculateSHA1(.GetDataAsByteArr(), m_Hash(), shaBrokenROL)
        End If
    End With
    
    Set Buffer = Nothing

    m_HashCalcd = True
    CalculateHash = True

    Exit Function
ERROR_HANDLER:
    frmChat.AddChat g_Color.ErrorMessageText, "Error " & Err.Number & " - " & Err.Description & " in clsKeyDecoder.CalculateHash()."
    CalculateHash = False
    Exit Function
End Function

' Returns the product to use with this key (if known).
Public Function GetProduct() As String
    Dim prodData() As Object
    
    GetProduct = Global.VbNullString
    
    If ProductValue < 1 Or Not m_ProductLookup.Exists(ProductValue) Then
        Exit Function
    End If
    
    prodData = m_ProductLookup.Item(ProductValue)
    GetProduct = CStr(prodData(0))
End Function

' Returns a human-friendly version of the key's product value.
Public Function GetProductName() As String
    Dim prodData() As Object
    
    If ProductValue < 1 Then
        GetProductName = "Invalid"
        Exit Function
    End If
    
    If Not m_ProductLookup.Exists(ProductValue) Then
        GetProductName = "Unrecognized product"
        Exit Function
    End If
    
    prodData = m_ProductLookup.Item(ProductValue)
    GetProductName = CStr(prodData(1))
End Function

' Returns the key for display (with "-"'s)
Public Function GetKeyForDisplay() As String
    Select Case KeyLength
        Case 13: GetKeyForDisplay = Mid$(Key, 1, 4) & "-" & Mid$(Key, 5, 5) & "-" & Mid$(Key, 10, 4)
        Case 16: GetKeyForDisplay = Mid$(Key, 1, 4) & "-" & Mid$(Key, 5, 4) & "-" & Mid$(Key, 9, 4) & "-" & Mid$(Key, 13, 4)
        Case 26: GetKeyForDisplay = Mid$(Key, 1, 6) & "-" & Mid$(Key, 7, 4) & "-" & Mid$(Key, 11, 6) & "-" & Mid$(Key, 17, 4) & "-" & Mid$(Key, 21, 6)
        Case Else: GetKeyForDisplay = Key
    End Select
End Function

Private Sub New()
    'Default values
    m_Result = -1
    m_Handle = -1
    m_Key = Global.VbNullString
    m_HashCalcd = 0
    
    'Create product name lookup dictionary
    Set m_ProductLookup = New Dictionary
    m_ProductLookup.Add &H1, Array("STAR", "StarCraft") '13
    m_ProductLookup.Add &H2, Array("STAR", "StarCraft") '13
    m_ProductLookup.Add &H4, Array("W2BN", "WarCraft II") '16
    m_ProductLookup.Add &H5, Array("D2DV", "Diablo II Beta") '16
    m_ProductLookup.Add &H6, Array("D2DV", "Diablo II") '16
    m_ProductLookup.Add &H7, Array("D2DV", "Diablo II") '16
    m_ProductLookup.Add &H9, Array("D2DV", "Diablo II Stress Test") '16
    m_ProductLookup.Add &HA, Array("D2XP", "Diablo II: Lord of Destruction") '16
    m_ProductLookup.Add &HC, Array("D2XP", "Diablo II: Lord of Destruction") '16
    m_ProductLookup.Add &HD, Array("WAR3", "WarCraft III: Reign of Chaos Beta") '26
    m_ProductLookup.Add &HE, Array("WAR3", "WarCraft III: Reign of Chaos") '26
    m_ProductLookup.Add &HF, Array("WAR3", "WarCraft III: Reign of Chaos") '26
    m_ProductLookup.Add &H11, Array("W3XP", "WarCraft III: The Frozen Throne Beta") '26
    m_ProductLookup.Add &H12, Array("W3XP", "WarCraft III: The Frozen Throne") '26
    m_ProductLookup.Add &H13, Array("W3XP", "WarCraft III: The Frozen Throne Retail") '26
    m_ProductLookup.Add &H17, Array("STAR", "StarCraft Anthology") '26
    m_ProductLookup.Add &H18, Array("D2DV", "Diablo II Digital Download") '26
    m_ProductLookup.Add &H19, Array("D2XP", "Diablo II: Lord of Destruction Digital Download") '26
End Sub

Private Function CDKeyReplacements(ByVal inString As String) As String
    inString = Replace(inString, "-", "")
    inString = Replace(inString, " ", "")
    CDKeyReplacements = Trim$(inString)
End Function

Protected Overrides Sub Finalize()
    Call kd_free(m_Handle)

    Set m_ProductLookup = Nothing
End Sub


End Class
End Namespace
