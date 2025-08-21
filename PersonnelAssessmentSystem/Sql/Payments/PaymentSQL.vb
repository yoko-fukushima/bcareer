Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception


Public Class PaymentSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("PaymentSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly assessmentProgressesSQL As AssessmentProgressSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly targetSQL As TargetSQL
    Private ReadOnly paymentSalarySQL As PaymentSalarySQL

    Public Class PaymentModel
        Public Property 基本給 As Integer
        Public Property 連動 As Integer
        Public Property 固定 As Integer
        Public Property 調整給額 As Integer
        Public Property 調整給を含まない給与 As Integer
        Public Property 賞与支払い方法 As Integer
        Public Property 調整賞与含まない賞与_上期 As Integer
        Public Property 調整賞与含まない賞与_下期 As Integer
        Public Property 賞与支払い月数 As Integer
        Public Property 調整賞与1 As Integer
        Public Property 調整賞与2 As Integer
        Public Property ランク As Integer
    End Class

    Sub New(db)
        Me.db = db
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        assessmentProgressesSQL = New AssessmentProgressSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        employeeSQL = New EmployeeSQL(db)
        targetSQL = New TargetSQL(db)
        paymentSalarySQL = New PaymentSalarySQL(db)
    End Sub

    ' [list] ランク一覧
    Public Function ListRankOptions() As List(Of SelectListItem)
        Dim options = New List(Of SelectListItem)

        For i As Integer = 1 To G.MAX_RANK_COUNT
            options.Add(New SelectListItem With {
                .Text = i,
                .Value = i
            })
        Next

        Return options
    End Function

    ' [list] 給与一覧
    Public Async Function ListEmployeePaymentAsync(careerPathId As Integer) As Task(Of List(Of PaymentEmployeeViewModel))
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim year = careerPath.年度

        Dim careerPaths = careerPathSQL.
            QueryListCareerPaths(careerPath.事業所SEQ, careerPath.年度).
            Where(Function(m) m.コード = careerPath.コード)

        ' 1回目
        Dim careerPath1 = careerPaths.FirstOrDefault(Function(m) m.評価回数 = 1)
        Dim stages1 As New List(Of SelectListItem)

        ' 2回目
        Dim careerPath2 = careerPaths.FirstOrDefault(Function(m) m.評価回数 = 2)
        Dim stages2 As New List(Of SelectListItem)

        ' 社員一覧
        Dim mapId2Employee = Await employeeSQL.DictId2EmployeesWithDeletedAsync(careerPath.事業所SEQ)

        Dim mapUserId2Employee = New Dictionary(Of Integer, PaymentEmployeeViewModel)

        ' 1回目
        If careerPath1 IsNot Nothing Then
            stages1 = Await careerPathSQL.ListCareerPathStageOptionsAsync(careerPath1.Id)
            Dim employees = Await ListEmployeePaymentAsync(careerPath1.Id, mapId2Employee)
            For Each employee In employees
                AppendPaymentEmployeeEvaluation(mapUserId2Employee, mapId2Employee, employee)
            Next
        End If

        ' 2回目
        If careerPath2 IsNot Nothing Then
            stages2 = Await careerPathSQL.ListCareerPathStageOptionsAsync(careerPath2.Id)
            Dim employees = Await ListEmployeePaymentAsync(careerPath2.Id, mapId2Employee)
            For Each employee In employees
                AppendPaymentEmployeeEvaluation(mapUserId2Employee, mapId2Employee, employee)
            Next
        End If

        ' 削除済みが下になるようにソート
        Dim list = mapUserId2Employee.Values.ToList
        list = list.OrderBy(Function(m) m.削除フラグ).ToList

        For Each e In list
            ' 評価が3つ以上存在する場合はエラーとする
            If e.評価一覧.Count >= 3 Then
                Throw New ErrorPageException("評価が3つ以上存在します。")
            End If

            ' 評価が存在しない場合
            If e.評価一覧.Count = 0 Then
                Continue For
            End If

            ' 評価が1つ存在する場合
            ' - 〇 総合評価回数が1回、1回目の評価
            ' - × 総合評価回数が1回、2回目の評価
            ' - 〇 総合評価回数が2回、1回目の評価
            ' - 〇 総合評価回数が2回、2回目の評価
            If e.評価一覧.Count = 1 Then
                Dim _1回目の評価 = e.評価一覧.Where(Function(m) m.評価回数設定 = 1 And m.評価回数 = 2).FirstOrDefault
                If _1回目の評価 IsNot Nothing Then
                    Throw New ErrorPageException("総合評価回数の評価回数に不整合が発生しています。")
                End If
            End If

            ' 評価が2つ存在する場合
            ' - 〇 総合評価回数が2回、1回目・2回目の評価
            ' - 〇 総合評価回数が1回、1回目・2回目の評価(総合評価が2回から1回に変更された場合)
            ' - × それ以外の評価
            If e.評価一覧.Count = 2 Then
                Dim _1回目の評価 = e.評価一覧.Where(Function(m) m.評価回数 = 1).FirstOrDefault
                Dim _2回目の評価 = e.評価一覧.Where(Function(m) m.評価回数 = 2).FirstOrDefault
                If _1回目の評価 Is Nothing Or _2回目の評価 Is Nothing Then
                    Throw New ErrorPageException("総合評価回数の評価回数に不整合が発生しています。")
                End If
                If _1回目の評価.評価回数設定 <> _2回目の評価.評価回数設定 Then
                    Throw New ErrorPageException("総合評価回数の評価回数設定に不整合が発生しています。")
                End If

                ' - 〇 総合評価回数が1回、1回目・2回目の評価(総合評価が2回から1回に変更された場合)
                ' -- 2回目の評価を無視する
                If _1回目の評価.評価回数設定 = 1 Then
                    e.評価一覧 = e.評価一覧.Where(Function(m) m.評価回数 = 1).ToList
                End If
            End If

            For Each a In e.評価一覧

                ' ステージ名を設定する
                Dim ステージ名 = ""
                If a.評価回数 = 1 Then
                    If a.期初ステージ IsNot Nothing Then
                        Dim stage = stages1.Find(Function(m) m.Value = a.期初ステージ)
                        If stage IsNot Nothing Then
                            ステージ名 = stage.Text
                        End If
                    End If
                ElseIf a.評価回数 = 2 Then
                    If a.期初ステージ IsNot Nothing Then
                        Dim stage = stages2.Find(Function(m) m.Value = a.期初ステージ)
                        If stage IsNot Nothing Then
                            ステージ名 = stage.Text
                        End If
                    End If
                End If
                a.期初ステージタイトル = ステージ名

                ' ボーナス計算が月の場合
                a.計算支払.調整含む賞与_上期 = 0
                a.計算支払.調整含む賞与_下期 = 0
                If a.賞与支払い方法 = G.BONUS_TYPE_MONTH Then
                    If a.評価回数設定 = 2 Then
                        If a.評価回数 = 1 Then
                            If a.賞与月数1回目支払 Then
                                a.計算支払.調整含む賞与_下期 = a.基本給 * a.賞与支払い月数 + a.調整賞与1
                            End If
                        ElseIf a.評価回数 = 2 Then
                            If a.賞与月数2回目支払 Then
                                a.計算支払.調整含む賞与_下期 = a.基本給 * a.賞与支払い月数 + a.調整賞与1
                            End If
                        End If
                    ElseIf a.評価回数設定 = 1 Then
                        If a.賞与月数1回目支払 Then
                            a.計算支払.調整含む賞与_上期 = a.基本給 * a.賞与支払い月数 + a.調整賞与1
                        End If
                        If a.賞与月数2回目支払 Then
                            a.計算支払.調整含む賞与_下期 = a.基本給 * a.賞与支払い月数 + a.調整賞与2
                        End If
                    End If
                ElseIf a.賞与支払い方法 = G.BONUS_TYPE_TABLE Then
                    If a.賞与上期支払 Then
                        a.計算支払.調整含む賞与_上期 = a.調整含まない賞与_上期 + a.調整賞与1
                    End If
                    If a.賞与下期支払 Then
                        a.計算支払.調整含む賞与_下期 = a.調整含まない賞与_下期 + a.調整賞与2
                    End If
                End If

                Dim isFormatHourLy As Integer = G.MONTHLY_WAGE
                If a.給与Id IsNot Nothing Then
                    Dim paymentSalary = Await paymentSalarySQL.GetSalaryFormatDbAsync(a.給与Id)
                    If paymentSalary IsNot Nothing Then
                        isFormatHourLy = paymentSalary.給与の形式
                    End If
                End If

                If a.評価回数設定 = 1 Then
                    ' 評価回数が1回の場合
                    a.計算支払.半期 = 0
                    If isFormatHourLy = G.HOURLY_WAGE AndAlso e.所定労働時間 IsNot Nothing AndAlso e.労働日数 IsNot Nothing Then
                        e.年間 = a.基本給 * e.所定労働時間 * e.労働日数
                    Else
                        e.年間 = (a.調整給含む給与 * 12) + a.計算支払.調整含む賞与_上期 + a.計算支払.調整含む賞与_下期
                    End If
                Else
                    ' 評価回数が2回の場合
                    a.計算支払.半期 = (a.調整給含む給与 * 6) + a.計算支払.調整含む賞与_上期 + a.計算支払.調整含む賞与_下期
                    If isFormatHourLy = G.HOURLY_WAGE AndAlso e.所定労働時間 IsNot Nothing AndAlso e.労働日数 IsNot Nothing Then
                        e.年間 = a.基本給 * e.所定労働時間 * e.労働日数
                    Else
                        e.年間 += a.計算支払.半期
                    End If
                End If
            Next
        Next

        Return list
    End Function

    ' [get] 1回目賞与
    Public Async Function GetFirstBonusAsync(careerPathId As Integer, userSEQ As Integer) As Task(Of Integer)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim list = Await ListEmployeePaymentAsync(careerPathId)
        Dim user = list.Find(Function(m) m.UserSEQ = userSEQ)
        If user Is Nothing Then
            Return 0
        End If

        Dim evaluation = user.評価一覧.Find(Function(m) m.評価回数 = 1)
        If evaluation Is Nothing Then
            Return 0
        End If

        Dim v = 0
        If careerPath.評価回数設定 = 2 Then
            ' 総合評価が2回の場合: 1回目の上期と下期を合計
            v = evaluation.計算支払.調整含む賞与_上期 + evaluation.計算支払.調整含む賞与_下期
        Else
            ' 総合評価が1回の場合: 1回目の上期
            v = evaluation.計算支払.調整含む賞与_上期
        End If

        Return v
    End Function

    ' [get] 2回目賞与
    Public Async Function GetSecondBonusAsync(careerPathId As Integer, userSEQ As Integer) As Task(Of Integer)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim list = Await ListEmployeePaymentAsync(careerPathId)
        Dim user = list.Find(Function(m) m.UserSEQ = userSEQ)
        If user Is Nothing Then
            Return 0
        End If

        Dim v = 0
        If careerPath.評価回数設定 = 2 Then
            ' 2回目の評価が存在しない場合は0を返す
            Dim evaluation = user.評価一覧.Find(Function(m) m.評価回数 = 2)
            If evaluation Is Nothing Then
                Return 0
            End If

            ' 2回目の評価が存在した場合: 上期と下期の合計を返す
            v = evaluation.計算支払.調整含む賞与_上期 + evaluation.計算支払.調整含む賞与_下期
        Else
            Dim evaluation = user.評価一覧.Find(Function(m) m.評価回数 = 1)
            ' 1回目の評価が存在しない場合は0を返す
            If evaluation Is Nothing Then
                Return 0
            End If

            ' 1回目の評価が存在した場合: 下期を返す
            v = evaluation.計算支払.調整含む賞与_下期
        End If

        Return v
    End Function

    Public Sub AppendPaymentEmployeeEvaluation(
        mapUserId2Employee As Dictionary(Of Integer, PaymentEmployeeViewModel),
        mapId2Employee As Dictionary(Of Integer, EmployeeSQL.EmployeeListTmpViewModel),
        employee As PaymentEmployeeEvaluationViewModel
    )
        If Not mapUserId2Employee.ContainsKeyNullable(employee.UserSEQ) Then
            If Not mapId2Employee.ContainsKeyNullable(employee.UserSEQ) Then
                Return
            End If

            Dim e = mapId2Employee(employee.UserSEQ)
            mapUserId2Employee(employee.UserSEQ) = New PaymentEmployeeViewModel With {
                .評価一覧 = New List(Of PaymentEmployeeEvaluationViewModel),
                .年間 = 0,
                .部署 = employee.部署,
                .削除フラグ = e.削除フラグ,
                .氏名 = FormatUtil.UserName(e),
                .社員番号 = e.社員番号,
                .UserSEQ = e.UserSEQ,
                .労働日数 = e.労働日数,
                .所定労働時間 = e.所定労働時間
            }
        End If

        mapUserId2Employee(employee.UserSEQ).評価一覧.Add(employee)
    End Sub

    ' [list] 給与一覧
    Public Async Function ListEmployeePaymentAsync(
        careerPathId As Integer,
        mapId2Employee As Dictionary(Of Integer, EmployeeSQL.EmployeeListTmpViewModel)
    ) As Task(Of List(Of PaymentEmployeeEvaluationViewModel))
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        Dim progresses = Await assessmentProgressesSQL.ListAssessmentProgressAsync(careerPathId)
        Dim mapId2Progress = New Dictionary(Of Integer, AssessmentProgressTableViewModel)
        For Each progress In progresses
            mapId2Progress(progress.年度評価個人設定Id) = progress
        Next

        Dim assessments = Await assessmentEmployeeSQL.ListAssessmentEmployeeDbAsync(careerPathId)
        Dim mapId2Assessment = New Dictionary(Of Integer, 年度評価個人設定)
        For Each assessment In assessments
            mapId2Assessment(assessment.Id) = assessment
        Next

        Dim firstTargetGradeLib = New TargetGradeLib(db)
        Dim secondTargetGradeLib = New TargetGradeLib(db)
        Await firstTargetGradeLib.Init(careerPathId, G.HALF_FIRST)
        Await secondTargetGradeLib.Init(careerPathId, G.HALF_SECOND)

        Dim paymentLib = New PaymentLib(db)
        Await paymentLib.Init(careerPathId)

        Dim employees = Await assessmentEmployeeSQL.ListAssessmentEmployeesAsync(careerPathId)

        Dim list = New List(Of PaymentEmployeeEvaluationViewModel)

        Dim 月数 = 12
        If careerPath.評価回数設定 = 2 Then
            月数 = 6
        End If

        For Each employee In employees
            If Not mapId2Employee.ContainsKeyNullable(employee.ユーザSEQ) Then
                Continue For
            End If

            If Not mapId2Assessment.ContainsKeyNullable(employee.AssessmentEmployeeId) Or
                Not mapId2Progress.ContainsKeyNullable(employee.AssessmentEmployeeId) Then
                ' 評価が開始されていない場合
                list.Add(New PaymentEmployeeEvaluationViewModel With {
                    .ランク = employee.期初ランク,
                    .期初ステージ = employee.期初ステージ,
                    .目標管理_上期進捗 = 0,
                    .目標管理_下期進捗 = 0,
                    .基本給 = 0,
                    .調整給含む給与 = 0,
                    .調整含まない賞与_上期 = 0,
                    .調整含まない賞与_下期 = 0,
                    .固定 = 0,
                    .連動 = 0,
                    .調整給額 = 0,
                    .調整賞与1 = 0,
                    .調整賞与2 = 0,
                    .UserSEQ = employee.ユーザSEQ,
                    .部署 = employee.部署,
                    .目標管理評価回数 = careerPath.目標管理評価回数,
                    .評価回数 = careerPath.評価回数,
                    .評価回数設定 = careerPath.評価回数設定,
                    .賞与支払い方法 = careerPath.賞与支払い方法,
                    .賞与上期支払 = careerPath.賞与上期支払,
                    .賞与下期支払 = careerPath.賞与下期支払,
                    .賞与支払い月数 = careerPath.賞与支払い月数,
                    .賞与月数1回目支払 = careerPath.賞与月数1回目支払,
                    .賞与月数2回目支払 = careerPath.賞与月数2回目支払,
                    .計算支払 = New PaymentCalculateViewModel,
                    .給与Id = employee.給与Id
                })
            Else
                ' 評価が開始されている場合
                Dim p = mapId2Progress(employee.AssessmentEmployeeId)
                Dim a = mapId2Assessment(employee.AssessmentEmployeeId)
                Dim payment = Await GetEmployeePaymentAsync(
                    paymentLib,
                    a,
                    careerPath,
                    firstTargetGradeLib,
                    secondTargetGradeLib
                )

                list.Add(New PaymentEmployeeEvaluationViewModel With {
                    .ランク = employee.期初ランク,
                    .期初ステージ = employee.期初ステージ,
                    .目標管理_上期進捗 = p.目標管理_上期進捗コード,
                    .目標管理_下期進捗 = p.目標管理_下期進捗コード,
                    .基本給 = payment.基本給,
                    .調整給含む給与 = payment.調整給を含まない給与 + payment.調整給額,
                    .調整含まない賞与_上期 = payment.調整賞与含まない賞与_上期,
                    .調整含まない賞与_下期 = payment.調整賞与含まない賞与_下期,
                    .固定 = payment.固定,
                    .連動 = payment.連動,
                    .調整給額 = payment.調整給額,
                    .調整賞与1 = payment.調整賞与1,
                    .調整賞与2 = payment.調整賞与2,
                    .UserSEQ = employee.ユーザSEQ,
                    .部署 = employee.部署,
                    .月数 = 月数,
                    .目標管理評価回数 = careerPath.目標管理評価回数,
                    .評価回数 = careerPath.評価回数,
                    .評価回数設定 = careerPath.評価回数設定,
                    .賞与支払い方法 = careerPath.賞与支払い方法,
                    .賞与支払い月数 = careerPath.賞与支払い月数,
                    .賞与上期支払 = careerPath.賞与上期支払,
                    .賞与下期支払 = careerPath.賞与下期支払,
                    .賞与月数1回目支払 = careerPath.賞与月数1回目支払,
                    .賞与月数2回目支払 = careerPath.賞与月数2回目支払,
                    .計算支払 = New PaymentCalculateViewModel,
                    .給与Id = employee.給与Id
                })
            End If
        Next

        Return list
    End Function

    ' [get] 給与
    Public Async Function GetEmployeePaymentAsync(
        paymentLib As PaymentLib,
        a As 年度評価個人設定,
        c As キャリアパス,
        firstTargetGradeLib As TargetGradeLib,
        secondTargetGradeLib As TargetGradeLib
    ) As Task(Of PaymentModel)
        ' 引数
        ' - firstTargetGradeLib は 初期化した値を渡すこと
        ' - secondTargetGradeLib は 初期化した値を渡すこと

        Dim firstGrades = Await targetSQL.GetTargetGradesAsync(a.Id, G.HALF_FIRST)
        Dim 上期評価グレードNo = 0
        If firstGrades.SecondGrades.Count <> 0 Then
            上期評価グレードNo = firstTargetGradeLib.GetEvaluationGrade(firstGrades.SecondGrades).No
        End If

        Dim secondGrades = Await targetSQL.GetTargetGradesAsync(a.Id, G.HALF_SECOND)
        Dim 下期評価グレードNo = 0
        If secondGrades.SecondGrades.Count <> 0 Then
            下期評価グレードNo = secondTargetGradeLib.GetEvaluationGrade(secondGrades.SecondGrades).No
        End If

        Dim v = GetEmployeePaymentAsync(paymentLib, a, c, 上期評価グレードNo, 下期評価グレードNo)

        Return v
    End Function

    ' [get] 給与
    Public Function GetEmployeePaymentAsync(
        paymentLib As PaymentLib,
        a As 年度評価個人設定,
        c As キャリアパス,
        上期評価グレードNo As Integer,
        下期評価グレードNo As Integer
    ) As PaymentModel
        Dim v = GetEmployeePaymentAsync(
            paymentLib,
            a.調整給利用フラグ,
            a.調整給額,
            a.調整賞与1,
            a.調整賞与2,
            a.給与Id,
            a.賞与1Id,
            a.固定手当1Id,
            a.固定手当2Id,
            a.固定手当3Id,
            a.固定手当4Id,
            a.固定手当5Id,
            a.連動手当Id,
            c.賞与支払い方法,
            c.賞与支払い月数,
            a.期初ステージ,
            a.期初ランク,
            上期評価グレードNo,
            下期評価グレードNo,
            a.連動手当適用,
            c.賞与上期支払,
            c.賞与下期支払,
            c.賞与月数1回目支払,
            c.賞与月数2回目支払
        )

        Return v
    End Function

    ' [get] 給与
    Public Function GetEmployeePaymentAsync(
        paymentLib As PaymentLib,
        調整給与利用フラグ As Boolean,
        調整給額 As Integer,
        調整賞与1 As Integer,
        調整賞与2 As Integer,
        給与Id As Integer?,
        賞与1Id As Integer?,
        固定手当1Id As Integer?,
        固定手当2Id As Integer?,
        固定手当3Id As Integer?,
        固定手当4Id As Integer?,
        固定手当5Id As Integer?,
        連動手当Id As Integer?,
        賞与支払い方法 As Integer,
        賞与支払い月数 As Decimal?,
        ステージコード As Integer?,
        ランク As Integer?,
        上期評価グレードNo As Integer,
        下期評価グレードNo As Integer,
        連動手当適用 As Boolean,
        賞与上期支払 As Boolean,
        賞与下期支払 As Boolean,
        賞与月数1回目支払 As Boolean,
        賞与月数2回目支払 As Boolean
    ) As PaymentModel
        Dim 基本給 = paymentLib.CalculateSalary(給与Id, ステージコード, ランク)

        Dim 固定 = paymentLib.CalculateStaticAllowance(
            固定手当1Id,
            固定手当2Id,
            固定手当3Id,
            固定手当4Id,
            固定手当5Id
        )

        Dim 連動 = paymentLib.CalculateDynamicAllowance(連動手当適用, 連動手当Id, 固定, 基本給, 調整給額)

        Dim 調整給を含まない給与 = paymentLib.CalculateMonthWoAjusted(基本給, 連動, 固定)

        If Not 調整給与利用フラグ Then
            調整給額 = 0
            調整賞与1 = 0
            調整賞与2 = 0
        End If

        Dim 調整賞与含まない賞与_上期 = 0
        Dim 調整賞与含まない賞与_下期 = 0
        If 賞与支払い方法 = G.BONUS_TYPE_TABLE Then
            If 賞与上期支払 Then
                調整賞与含まない賞与_上期 = paymentLib.CalculateBonus(賞与1Id, ステージコード, 賞与支払い方法, 上期評価グレードNo, 基本給, 賞与支払い月数)
            End If

            If 賞与下期支払 Then
                調整賞与含まない賞与_下期 = paymentLib.CalculateBonus(賞与1Id, ステージコード, 賞与支払い方法, 下期評価グレードNo, 基本給, 賞与支払い月数)
            End If
        ElseIf 賞与支払い方法 = G.BONUS_TYPE_MONTH Then
            If 賞与月数1回目支払 Then
                調整賞与含まない賞与_上期 = 基本給 * 賞与支払い月数
            End If

            If 賞与月数2回目支払 Then
                調整賞与含まない賞与_下期 = 基本給 * 賞与支払い月数
            End If
        End If

        ' 10円未満を100円に切り上げる
        調整賞与含まない賞与_上期 = CalcUtil.Roundup100(調整賞与含まない賞与_上期)
        調整賞与含まない賞与_下期 = CalcUtil.Roundup100(調整賞与含まない賞与_下期)

        Dim v = New PaymentModel With {
            .基本給 = 基本給,
            .固定 = 固定,
            .連動 = 連動,
            .調整給額 = 調整給額,
            .調整給を含まない給与 = 調整給を含まない給与,
            .賞与支払い方法 = 賞与支払い方法,
            .調整賞与含まない賞与_上期 = 調整賞与含まない賞与_上期,
            .調整賞与含まない賞与_下期 = 調整賞与含まない賞与_下期,
            .賞与支払い月数 = 賞与支払い月数,
            .調整賞与1 = 調整賞与1,
            .調整賞与2 = 調整賞与2,
            .ランク = If(ランク Is Nothing, 0, ランク)
        }

        Return v
    End Function
End Class

