Imports PersonnelAssessmentSystem

Public Class RandomUtil
    Private Shared random As New Random()

    Public Shared Function RandomInt(max As Integer) As Integer
        Dim randomValue As Integer = random.Next(max)
        Return randomValue
    End Function
End Class

