
Public Class CalcUtil

    Shared rand As New Random()

    Public Shared Function Roundup10(ByVal value As Integer) As Integer
        Dim less10 = value - Math.Floor(value / 10) * 10
        value -= less10
        value = If(less10 > 0, value + 10, value)
        Return value
    End Function

    Public Shared Function Roundup100(ByVal value As Integer) As Integer
        Dim less100 = value - Math.Floor(value / 100) * 100
        value -= less100
        value = If(less100 > 0, value + 100, value)
        Return value
    End Function

    Public Shared Function RoundScore(ByVal value As Decimal) As Decimal
        Dim v = Math.Round(value, 2, MidpointRounding.AwayFromZero)
        Return v
    End Function

    Public Shared Function RandomString(ByVal length As Integer)
        Dim passwordChars As String = "0123456789abcdefghijklmnopqrstuvwxyz"
        Dim sb As New StringBuilder(length)

        For i As Integer = 0 To length - 1
            Dim pos As Integer = rand.Next(passwordChars.Length)
            Dim c As Char = passwordChars(pos)
            sb.Append(c)
        Next

        Return sb.ToString()
    End Function

    Public Shared Function RandomStringOnlyAlphabet(ByVal length As Integer)
        Dim passwordChars As String = "abcdefghijklmnopqrstuvwxyz"
        Dim sb As New StringBuilder(length)

        For i As Integer = 0 To length - 1
            Dim pos As Integer = rand.Next(passwordChars.Length)
            Dim c As Char = passwordChars(pos)
            sb.Append(c)
        Next

        Return sb.ToString()
    End Function
End Class
