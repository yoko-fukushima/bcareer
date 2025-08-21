
Public Class FackerUtil
    Public Shared Function getRandomHankaku(number As Integer) As String

        Dim chars As String = "0123456789abcdefghijklmnopqrstuvwxyz"
        Dim sb As New System.Text.StringBuilder(number)
        Dim r As New Random()

        For i As Integer = 0 To number - 1
            Dim pos As Integer = r.Next(chars.Length)
            Dim c As Char = chars(pos)
            sb.Append(c)
        Next

        Return sb.ToString()
    End Function

    Public Shared Function getRandomZenkaku(number As Integer) As String

        Dim chars As String = "０１２３４５６７８９あいうえおかきくけこさしすせそアイウエオカキクケコサシスセソ"
        Dim sb As New System.Text.StringBuilder(number)
        Dim r As New Random()

        For i As Integer = 0 To number - 1
            Dim pos As Integer = r.Next(chars.Length)
            Dim c As Char = chars(pos)
            sb.Append(c)
        Next

        Return sb.ToString()
    End Function

End Class
