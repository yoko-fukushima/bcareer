Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports PersonnelAssessmentSystem.Exception

Public Class AssessmentImportCSVService
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly assessmentProgressSQL As AssessmentProgressSQL
    Private ReadOnly targetSQL As TargetSQL
    Private ReadOnly AssessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly targetService As TargetService
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly targetLib As TargetLib
    Private ReadOnly csvLines As List(Of String()) = New List(Of String())
    Private ReadOnly csvFields = {
        "社員番号",
        "目標番号",
        "役割所属機能",
        "具体的目標",
        "手段手法",
        "ウェイト",
        "SS",
        "S",
        "A",
        "B",
        "C"
    }

    ' 目標インポート
    Private Const TARGET_IMPORT_COL_EMPLOYEE_NUMBER = 0  ' 目標No
    Private Const TARGET_IMPORT_COL_ROLE = 2             ' 役割
    Private Const TARGET_IMPORT_COL_TARGET_DETAIL = 3    ' 具体的目標
    Private Const TARGET_IMPORT_COL_WAY = 4              ' 手段_手法
    Private Const TARGET_IMPORT_COL_WEIGHT = 5           ' ウェイト

    Sub New(inputStream As Stream, db As ApplicationDbContext)
        careerPathSQL = New CareerPathSQL(db)
        careerPathService = New CareerPathService(db)
        assessmentProgressSQL = New AssessmentProgressSQL(db)
        targetSQL = New TargetSQL(db)
        AssessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        targetService = New TargetService(db)
        targetLib = New TargetLib(db)
        assessmentService = New AssessmentService(db)
        csvLines = ReadCsv(inputStream)
    End Sub

    <CustomAuthorizeAdmin>
    Public Async Function Import(
            corpSEQ As Integer,
            careerPathId As Integer,
            half As Integer
        ) As Threading.Tasks.Task(Of String)

        Dim careerPath As CareerPathViewModel
        Try
            ' 権限チェック
            ' - 同じ会社であることを確認
            PolicyUtil.CanSameCorp(corpSEQ)

            ' - キャリアパスが同じ会社であることを確認
            careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)
            PolicyUtil.CanSameCorp(careerPath.事業所SEQ)
        Catch ex As ResourceNotFoundException
            Return ex.Message
        End Try

        ' 列数の確認
        Dim validationCount = Validation()
        If validationCount <> -1 Then
            Return validationCount.ToString() + "行の項目数が不足しています。"
        End If

        ' 社員リストを取得
        Dim employs = Await assessmentService.ListAssessmentEmployeesAsync(corpSEQ, careerPathId)
        If employs.社員一覧 Is Nothing Then
            Return "評価対象者が見つかりません。"
        End If

        Dim imprtModels As New List(Of TargetViewModel)
        Dim checkedList As New List(Of Integer)
        Dim isOverOneHit As Boolean = False
        For i = 0 To employs.社員一覧.Count - 1

            ' 追加が行われていない社員はスキップ
            If employs.社員一覧(i).追加フラグ Then
                Continue For
            End If

            For J = 0 To csvLines.Count - 1

                ' CSVデータと対象社員の社員番号の一致を確認
                If employs.社員一覧(i).社員番号 = csvLines(J)(TARGET_IMPORT_COL_EMPLOYEE_NUMBER) Then

                    If assessmentService.RequiredItemsIsNullOrEmpty(employs.社員一覧(i)) Then
                        Return "社員総合評価シートに必須項目が設定されていません。" & vbCrLf & "社員番号：" & employs.社員一覧(i).社員番号
                    End If

                    isOverOneHit = True ' 一件以上一致

                    ' 空の目標管理データを作成しCSVからデータを設定する
                    Dim imprtWork As TargetViewModel = Await targetService.GetEmptyTarget(employs.社員一覧(i).AssessmentEmployeeId, careerPath.評価回数, True)

                    ' 従業員のデータの初回のみチェックを実施する
                    Dim index As Integer = checkedList.FindIndex(Function(年度評価個人設定Id) 年度評価個人設定Id = imprtWork.年度評価個人設定Id)
                    If index = -1 Then
                        Try
                            Dim progress = Await assessmentProgressSQL.GetAssessmentProgressDbAsync(imprtWork.年度評価個人設定Id)

                            ' [CHECK] 評価が完了していても上書きしてしまうが問題ないか

                            Dim setting = Await AssessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(imprtWork.年度評価個人設定Id)
                            assessmentProgressSQL.CheckCreateOrError(setting)
                        Catch ex As ErrorPageException
                            Return ex.Message & vbCrLf & "社員番号：" & employs.社員一覧(i).社員番号
                        End Try

                        ' チェック済みリストに登録する
                        checkedList.Add(imprtWork.年度評価個人設定Id)
                    End If

                    imprtWork.TargetId = 0  ' 0 = 新規扱い
                    imprtWork.役割 = csvLines(J)(TARGET_IMPORT_COL_ROLE)
                    imprtWork.具体的目標 = csvLines(J)(TARGET_IMPORT_COL_TARGET_DETAIL)
                    imprtWork.手段_手法 = csvLines(J)(TARGET_IMPORT_COL_WAY)
                    imprtWork.ウエイト = csvLines(J)(TARGET_IMPORT_COL_WEIGHT)
                    imprtWork.Half = half

                    ' 達成度がSS～C想定
                    Dim checkTasseido_ByRef As Boolean = True
                    Dim tasseidoList As List(Of TargetAchievementViewModel) = setTasseido(csvLines(J), checkTasseido_ByRef)
                    If checkTasseido_ByRef = False Then
                        Return "達成度の設定に不備があります。社員番号：" & employs.社員一覧(i).社員番号
                    End If
                    imprtWork.達成度一覧 = tasseidoList

                    ' データチェック
                    Dim errItemName As String = ""
                    If dataCheck(imprtWork, errItemName) = False Then
                        Return "データが正常ではありません。 社員番号：" & employs.社員一覧(i).社員番号 & " 項目：" & errItemName
                    End If

                    ' 保存用Modelに追加
                    imprtModels.Add(imprtWork)

                    ' 次回以降ヒットしないように社員番号を削除
                    csvLines(J)(TARGET_IMPORT_COL_EMPLOYEE_NUMBER) = ""
                End If
            Next
        Next

        If isOverOneHit = False Then
            Return "指定のキャリアパスに属する社員の社員番号と一致する社員番号がCSVにありませんでした。"
        End If

        If imprtModels.Count > 0 Then
            Try
                ' 保存処理（削除 -> 追加）
                Await targetSQL.BulkProcAssessmentImport(imprtModels, targetLib)

            Catch ex As System.Exception
                Return ex.Message
            End Try
        Else
            Return "評価が開始されている社員がいません。"
        End If

        Return ""
    End Function

    Private Function setTasseido(csv() As String, ByRef checkTasseido_ByRef As Boolean) As List(Of TargetAchievementViewModel)
        Dim tasseidoList As New List(Of TargetAchievementViewModel)
        Dim tasseiWork As TargetAchievementViewModel

        Try
            For i = 1 To 5
                tasseiWork = New TargetAchievementViewModel
                tasseiWork.No = i
                tasseiWork.達成基準 = csv(11 - i)   ' CSVにはSS,S,A,B,Cの順で保持されているので後ろから順に割り当てる
                If tasseiWork.達成基準 = "" Then
                    checkTasseido_ByRef = False
                End If
                tasseidoList.Add(tasseiWork)
            Next
        Catch ex As System.Exception
            checkTasseido_ByRef = False
        End Try
        Return tasseidoList
    End Function

    Private Function dataCheck(imprtWork As TargetViewModel, ByRef errItemName As String) As Boolean

        If imprtWork.役割 = "" Then
            errItemName = "役割所属機能"
            Return False
        End If
        If imprtWork.具体的目標 = "" Then
            errItemName = "具体的目標"
            Return False
        End If
        If imprtWork.手段_手法 = "" Then
            errItemName = "手段・手法"
            Return False
        End If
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