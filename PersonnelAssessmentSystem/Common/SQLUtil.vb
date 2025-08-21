Imports System.Data.SqlClient

Public Class SQLUtil
    Public Const FOREIGNKEY_VIOLATION As Integer = 547
    Public Const PRIMARYKEY_VIOLATION As Integer = 2627
    Public Const UNIQUEKEY_VIOLATION As Integer = 2601

    Public Shared Function IsForeignkeyViolaion(ex As System.Exception) As Boolean
        If ex.InnerException Is Nothing Then
            Return False
        End If

        If ex.InnerException.InnerException Is Nothing Then
            Return False
        End If

        Dim castedException = TryCast(ex.InnerException.InnerException, SqlException)
        If castedException IsNot Nothing And castedException.Number = FOREIGNKEY_VIOLATION Then
            Return True
        End If
        Return False
    End Function

    Public Shared Function IsPrimarykeyViolaion(ex As System.Exception) As Boolean
        If ex.InnerException Is Nothing Then
            Return False
        End If

        If ex.InnerException.InnerException Is Nothing Then
            Return False
        End If

        Dim castedException = TryCast(ex.InnerException.InnerException, SqlException)
        If castedException IsNot Nothing And castedException.Number = PRIMARYKEY_VIOLATION Then
            Return True
        End If
        Return False
    End Function

    Public Shared Function IsUniquekeyViolaion(ex As System.Exception) As Boolean
        If ex.InnerException Is Nothing Then
            Return False
        End If

        If ex.InnerException.InnerException Is Nothing Then
            Return False
        End If

        Dim castedException = TryCast(ex.InnerException.InnerException, SqlException)
        If castedException IsNot Nothing And castedException.Number = UNIQUEKEY_VIOLATION Then
            Return True
        End If
        Return False
    End Function
End Class
