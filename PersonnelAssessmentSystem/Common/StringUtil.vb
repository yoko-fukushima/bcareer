Imports System.Runtime.CompilerServices

Module StringExtensions
    <Extension()>
    Public Function ToInteger(str As String) As Integer
        Dim result As Integer
        If Integer.TryParse(str, result) Then
            Return result
        End If
        Return 0
    End Function

    <Extension()>
    Public Function ToDouble(str As String) As Double
        Dim result As Double
        If Double.TryParse(str, result) Then
            Return result
        End If
        Return 0
    End Function

    <Extension()>
    Public Function ToNullableInteger(str As String) As Integer?
        Dim result As Integer
        If Integer.TryParse(str, result) Then
            Return result
        End If
        Return Nothing
    End Function

    <Extension()>
    Public Function ToNullableDouble(str As String) As Double?
        Dim result As Double
        If Double.TryParse(str, result) Then
            Return result
        End If
        Return Nothing
    End Function
End Module
