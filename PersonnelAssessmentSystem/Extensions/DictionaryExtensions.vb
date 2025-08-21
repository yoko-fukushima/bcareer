Imports System.Collections.Generic
Imports System.Runtime.CompilerServices

Public Module DictionaryExtensions
    <Extension()>
    Public Function ContainsKeyNullable(Of TValue)(self As Dictionary(Of Integer, TValue), key As Integer?)
        If key Is Nothing Then
            Return False
        Else
            Dim keyNotNothing As Integer = key
            Return self.ContainsKey(keyNotNothing)
        End If
    End Function
End Module
