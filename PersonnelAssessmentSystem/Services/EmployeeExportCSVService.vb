Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports PersonnelAssessmentSystem.Exception

Public Class EmployeeExportCSVService

    Public modelsnes As List(Of String()) = New List(Of String())
    Public csvFields = {
        "社員番号",
        "姓",
        "名",
        "姓カナ",
        "名カナ",
        "性別",
        "生年月日",
        "入社年月日",
        "メール区分",
        "メールアドレス",
        "キャリアパスコード"
    }

    Public Function ToStringModels(models As List(Of EmployeeDetailViewModel)) As String
        Dim str = ""
        For Each model In models
            str += ToStringModel(model)
        Next
        Return str
    End Function

    Private Function ToStringModel(model As EmployeeDetailViewModel) As String
        Dim str = ""
        str += model.社員番号 + ","
        str += model.姓 + ","
        str += model.名 + ","
        str += model.姓カナ + ","
        str += model.名カナ + ","
        str += model.性別.ToString() + ","
        str += model.生年月日 + ","
        str += model.入社年月日 + ","
        str += model.メール受信区分.ToString() + ","
        str += model.メールアドレス + ","
        str += model.キャリアパスコード.ToString()
        str += vbCrLf
        Return str
    End Function
End Class