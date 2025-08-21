Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports PersonnelAssessmentSystem.Exception
Imports System.ComponentModel.DataAnnotations

Public Class EmployeeImportCSVService
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly csvLines As List(Of String()) = New List(Of String())
    Private ReadOnly csvFields = {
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

    Sub New(inputStream As Stream, db As ApplicationDbContext)
        csvLines = ReadCsv(inputStream)
        employeeService = New EmployeeService(db)
        employeeSQL = New EmployeeSQL(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    Public Async Function Import(corpSEQ As Integer, adminSEQ As Integer, httpContext As HttpContextBase) As Threading.Tasks.Task(Of Boolean)
        ' 列数の確認
        Dim validationCount = Validation()
        If validationCount <> -1 Then
            Throw New ErrorPageException(validationCount.ToString() + "行の項目数が不足しています。")
        End If

        ' レコードを作成する
        ' - キャリアパス一覧を作成
        Dim careerPaths = Await careerPathSQL.ListCareerPathsDbAsync(corpSEQ, 0)
        Dim mapCode2CareerPath = New Dictionary(Of Integer, キャリアパス)
        For Each careerPath In careerPaths
            mapCode2CareerPath(careerPath.コード) = careerPath
        Next
        Dim employees = GetModles(mapCode2CareerPath)

        ' プランの上限チェック
        ' 上限に達している場合、ErrorPageException例外が返される
        Await employeeService.CanAddEmployee(corpSEQ, employees.Count)

        ' レコードの値の詳細を確認
        Dim lineCount = 0
        For Each employee As EmployeeDetailViewModel In employees
            lineCount += 1
            ' メールアドレスの重複チェック
            Dim isDuplicateEmail = Await employeeSQL.IsDuplicateEmployeeEmail(0, employee.メールアドレス, employee.メール受信区分)
            If isDuplicateEmail Then
                Throw New ErrorPageException(lineCount.ToString + "行目のメールアドレスは既に登録されています。")
            End If

            ' 登録レコードの形式チェック
            ' - 一次的にダミーのアドレスを登録する
            Dim emailDummy = CalcUtil.RandomStringOnlyAlphabet(10) + "dummy@example.com"
            If employee.メールアドレス = "" Then
                employee.メールアドレス = emailDummy
            End If

            ' - モデルのバリデーションをする
            Dim errors = New List(Of ValidationResult)
            Dim context = New ValidationContext(employee, Nothing, Nothing)
            Validator.TryValidateObject(employee, context, errors, True)
            If (errors.Count <> 0) Then
                Throw New ErrorPageException(lineCount.ToString + "行目の" + FormatUtil.GetModelErrorMessages(errors))
            End If

            ' - ダミーのアドレスを削除する
            If employee.メールアドレス = emailDummy Then
                employee.メールアドレス = ""
            End If
        Next

        ' 一括挿入
        Await employeeSQL.BulkInsertEmployeeAsync(corpSEQ, adminSEQ, httpContext, employees)

        Return True
    End Function

    Public Function Validation() As Integer
        For i = 0 To csvLines.Count - 1
            Dim line = csvLines(i)
            If IsInvalidLineCount(line) Then
                Return i + 1
            End If
        Next
        Return -1
    End Function

    Public Function GetModles(mapCode2CareerPath As Dictionary(Of Integer, キャリアパス)) As List(Of EmployeeDetailViewModel)
        Dim models As List(Of EmployeeDetailViewModel) = New List(Of EmployeeDetailViewModel)
        For i = 0 To csvLines.Count - 1
            Dim line = csvLines(i)
            Dim model = GetModel(line, i + 1, mapCode2CareerPath)
            models.Add(model)
        Next
        Return models
    End Function

    Private Function GetModel(
        fields As String(),
        lineCount As Integer,
        mapCode2CareerPath As Dictionary(Of Integer, キャリアパス)
    ) As EmployeeDetailViewModel
        ' キャリアパスコードが存在することを確認する
        Dim careerPathCode = fields(10)
        If Not mapCode2CareerPath.ContainsKey(careerPathCode) Then
            Throw New ErrorPageException(lineCount.ToString() + "行目のキャリアパスコードが存在しません。")
        End If

        Dim careerPath = mapCode2CareerPath(careerPathCode)
        Try
            Dim model = New EmployeeDetailViewModel With {
                .社員番号 = fields(0),
                .姓 = fields(1),
                .名 = fields(2),
                .姓カナ = fields(3),
                .名カナ = fields(4),
                .性別 = fields(5),
                .生年月日 = fields(6),
                .入社年月日 = fields(7),
                .メール受信区分 = fields(8),
                .メールアドレス = fields(9),
                .キャリアパスId = careerPath.Id,
                .キャリアパスコード = careerPathCode
            }
            Return model
        Catch ex As System.Exception
            Throw New ErrorPageException(lineCount.ToString() + "行目の値を見直してください。")
        End Try
    End Function

    Private Function IsInvalidLineCount(line As String()) As Boolean
        ' フィールド数
        If line.Length <> csvFields.length Then
            Return True
        End If
        Return False
    End Function

    Private Function ReadCsv(stream As Stream) As List(Of String())
        Dim csvLines = New List(Of String())

        Using parser = New TextFieldParser(stream, Encoding.GetEncoding("Shift_JIS"))
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(",")
            parser.HasFieldsEnclosedInQuotes = True

            While Not parser.EndOfData
                Dim fields = parser.ReadFields()
                csvLines.Add(fields)
            End While
        End Using

        Return csvLines
    End Function
End Class