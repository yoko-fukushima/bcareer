Imports PersonnelAssessmentSystem

Public Class AssessmentUtil
    Private db As ApplicationDbContext
    Private DataSet As CompanyDataSet

    Sub New(db As ApplicationDbContext, dataSet As CompanyDataSet)
        Me.db = db
        Me.DataSet = dataSet
    End Sub

    Public Async Function パターン1設定_総合評価1回_目標評価1回() As Task
        Dim careerPathId1 = DataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId = DataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Await キャリアパス設定(careerPathId1, 1, 1, G.EVALUATION_TYPE_360, False, False, 0, 100, 0, 0)
        Await 評価パターンA設定(careerPathId1)
        Await 目標評価設定(careerPathId1, assessmentEmployeeId, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })

        ' 2回目の評価を修正
        Dim careerPathId2 = DataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await キャリアパス設定(careerPathId2, 1, 1, G.EVALUATION_TYPE_360, False, False, 0, 100, 0, 0)
    End Function

    Public Async Function パターン2設定_総合評価1回_目標評価1回_コンピテンシー() As Task
        Dim careerPathId1 = DataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId = DataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Await キャリアパス設定(careerPathId1, 1, 1, G.EVALUATION_TYPE_360, False, True, 0, 50, 0, 50)
        Await 評価パターンA設定(careerPathId1)
        Await 目標評価設定(careerPathId1, assessmentEmployeeId, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })
        Dim コンピテンシー評価一覧 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧.Add(Getコンピテンシー評価(i, 2, 4, 7, 5))
        Next
        Await コンピテンシー評価設定(careerPathId1, assessmentEmployeeId, コンピテンシー評価一覧)

        ' 2回目の評価を修正
        Dim careerPathId2 = DataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await キャリアパス設定(careerPathId2, 1, 1, G.EVALUATION_TYPE_360, False, True, 0, 50, 0, 50)
    End Function

    Public Async Function パターン3設定_総合評価1回_全項目() As Task
        Dim careerPathId1 = DataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId = DataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id_Self = DataSet.評価1回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Dim コアバリュー評価Id_First = DataSet.評価1回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(1).Id
        Dim コアバリュー評価Id_Second = DataSet.評価1回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(2).Id
        Await キャリアパス設定(careerPathId1, 1, 2, G.EVALUATION_TYPE_360, True, True, 25, 25, 25, 25)
        Await 評価パターンA設定(careerPathId1)
        Await 目標評価設定(careerPathId1, assessmentEmployeeId, G.HALF_FIRST, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })
        Await 目標評価設定(careerPathId1, assessmentEmployeeId, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })

        Dim コンピテンシー評価一覧 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧.Add(Getコンピテンシー評価(i, 2, 4, 7, 5))
        Next
        Await コンピテンシー評価設定(careerPathId1, assessmentEmployeeId, コンピテンシー評価一覧)

        Dim コアバリュー評価一覧_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧_First = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧_Second = New List(Of CoreValueEvaluationViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧_Self.Add(Getコアバリュー評価(i, 1))
            コアバリュー評価一覧_First.Add(Getコアバリュー評価(i, 4))
            コアバリュー評価一覧_Second.Add(Getコアバリュー評価(i, 7))
        Next
        Await コアバリュー評価設定(careerPathId1, assessmentEmployeeId, コアバリュー評価Id_Self, コアバリュー評価一覧_Self)
        Await コアバリュー評価設定(careerPathId1, assessmentEmployeeId, コアバリュー評価Id_First, コアバリュー評価一覧_First)
        Await コアバリュー評価設定(careerPathId1, assessmentEmployeeId, コアバリュー評価Id_Second, コアバリュー評価一覧_Second)

        ' 2回目の評価を修正
        Dim careerPathId2 = DataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Await キャリアパス設定(careerPathId2, 1, 2, G.EVALUATION_TYPE_360, True, True, 25, 25, 25, 25)
    End Function

    Public Async Function パターン4設定_総合評価2回_目標評価1回_コンピテンシー_コアバリュー() As Task
        ' - 1回目
        Dim careerPathId1 = DataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId1 = DataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id1_Self = DataSet.評価1回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Await キャリアパス設定(careerPathId1, 2, 1, G.EVALUATION_TYPE_FIXED, True, True, 0, 60, 20, 20)
        Await 評価パターンB設定(careerPathId1)
        Await 目標評価設定(careerPathId1, assessmentEmployeeId1, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })

        Dim コアバリュー評価一覧1_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧1_First = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim コアバリュー評価一覧1_Second = New List(Of CoreValuelTotaFinallScoreViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧1_Self.Add(Getコアバリュー評価(i, 1))
            コアバリュー評価一覧1_First.Add(Getコアバリュー最終評価(i, 2))
            コアバリュー評価一覧1_Second.Add(Getコアバリュー最終評価(i, 3))
        Next
        Await コアバリュー評価設定(careerPathId1, assessmentEmployeeId1, コアバリュー評価Id1_Self, コアバリュー評価一覧1_Self)
        Await コアバリュー最終評価設定_1次評価者(assessmentEmployeeId1, コアバリュー評価一覧1_First)
        Await コアバリュー最終評価設定_2次評価者(assessmentEmployeeId1, コアバリュー評価一覧1_Second)

        Dim コンピテンシー評価一覧1 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧1.Add(Getコンピテンシー評価(i, 2, 3, 4, 5))
        Next
        Await コンピテンシー評価設定(careerPathId1, assessmentEmployeeId1, コンピテンシー評価一覧1)

        ' - 2回目
        Dim careerPathId2 = DataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId2 = DataSet.評価2回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id2_Self = DataSet.評価2回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Await キャリアパス設定(careerPathId2, 2, 1, G.EVALUATION_TYPE_FIXED, True, True, 0, 60, 20, 20)
        Await 評価パターンB設定(careerPathId2)
        Await 目標評価設定(careerPathId2, assessmentEmployeeId2, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })

        Dim コアバリュー評価一覧2_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧2_First = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim コアバリュー評価一覧2_Second = New List(Of CoreValuelTotaFinallScoreViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧2_Self.Add(Getコアバリュー評価(i, 1))
            コアバリュー評価一覧2_First.Add(Getコアバリュー最終評価(i, 2))
            コアバリュー評価一覧2_Second.Add(Getコアバリュー最終評価(i, 3))
        Next
        Await コアバリュー評価設定(careerPathId2, assessmentEmployeeId2, コアバリュー評価Id2_Self, コアバリュー評価一覧2_Self)
        Await コアバリュー最終評価設定_1次評価者(assessmentEmployeeId2, コアバリュー評価一覧2_First)
        Await コアバリュー最終評価設定_2次評価者(assessmentEmployeeId2, コアバリュー評価一覧2_Second)

        Dim コンピテンシー評価一覧2 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧2.Add(Getコンピテンシー評価(i, 2, 3, 4, 5))
        Next
        Await コンピテンシー評価設定(careerPathId2, assessmentEmployeeId2, コンピテンシー評価一覧2)
    End Function

    Public Async Function パターン5設定_総合評価2回_全項目() As Task
        ' - 1回目
        Dim careerPathId1 = DataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId1 = DataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id1_Self = DataSet.評価1回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Await キャリアパス設定(careerPathId1, 2, 2, G.EVALUATION_TYPE_FIXED, True, True, 25, 25, 25, 25)
        Await 評価パターンB設定(careerPathId1)
        Await 目標評価設定(careerPathId1, assessmentEmployeeId1, G.HALF_FIRST, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })
        Await 目標評価設定(careerPathId1, assessmentEmployeeId1, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })

        Dim コアバリュー評価一覧1_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧1_First = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim コアバリュー評価一覧1_Second = New List(Of CoreValuelTotaFinallScoreViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧1_Self.Add(Getコアバリュー評価(i, 1))
            コアバリュー評価一覧1_First.Add(Getコアバリュー最終評価(i, 2))
            コアバリュー評価一覧1_Second.Add(Getコアバリュー最終評価(i, 3))
        Next
        Await コアバリュー評価設定(careerPathId1, assessmentEmployeeId1, コアバリュー評価Id1_Self, コアバリュー評価一覧1_Self)
        Await コアバリュー最終評価設定_1次評価者(assessmentEmployeeId1, コアバリュー評価一覧1_First)
        Await コアバリュー最終評価設定_2次評価者(assessmentEmployeeId1, コアバリュー評価一覧1_Second)

        Dim コンピテンシー評価一覧1 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧1.Add(Getコンピテンシー評価(i, 2, 3, 4, 5))
        Next
        Await コンピテンシー評価設定(careerPathId1, assessmentEmployeeId1, コンピテンシー評価一覧1)

        ' - 2回目
        Dim careerPathId2 = DataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId2 = DataSet.評価2回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id2_Self = DataSet.評価2回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Await キャリアパス設定(careerPathId2, 2, 2, G.EVALUATION_TYPE_FIXED, True, True, 25, 25, 25, 25)
        Await 評価パターンB設定(careerPathId2)
        Await 目標評価設定(careerPathId2, assessmentEmployeeId2, G.HALF_FIRST, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })
        Await 目標評価設定(careerPathId2, assessmentEmployeeId2, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 3, 5),
            Get目標評価評価(2, 1, 3, 5),
            Get目標評価評価(3, 1, 3, 5)
        })

        Dim コアバリュー評価一覧2_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧2_First = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim コアバリュー評価一覧2_Second = New List(Of CoreValuelTotaFinallScoreViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧2_Self.Add(Getコアバリュー評価(i, 1))
            コアバリュー評価一覧2_First.Add(Getコアバリュー最終評価(i, 2))
            コアバリュー評価一覧2_Second.Add(Getコアバリュー最終評価(i, 3))
        Next
        Await コアバリュー評価設定(careerPathId2, assessmentEmployeeId2, コアバリュー評価Id2_Self, コアバリュー評価一覧2_Self)
        Await コアバリュー最終評価設定_1次評価者(assessmentEmployeeId2, コアバリュー評価一覧2_First)
        Await コアバリュー最終評価設定_2次評価者(assessmentEmployeeId2, コアバリュー評価一覧2_Second)

        Dim コンピテンシー評価一覧2 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧2.Add(Getコンピテンシー評価(i, 2, 3, 4, 5))
        Next
        Await コンピテンシー評価設定(careerPathId2, assessmentEmployeeId2, コンピテンシー評価一覧2)
    End Function

    Public Async Function パターン6設定_総合評価2回_全項目() As Task
        ' - 1回目
        Dim careerPathId1 = DataSet.評価1回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId1 = DataSet.評価1回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id1_Self = DataSet.評価1回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Await キャリアパス設定(careerPathId1, 2, 2, G.EVALUATION_TYPE_FIXED, True, True, 30, 30, 20, 20)
        Await 評価パターンB設定(careerPathId1)
        Await 目標評価設定(careerPathId1, assessmentEmployeeId1, G.HALF_FIRST, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 2, 3, 3),
            Get目標評価評価(2, 2, 3, 3),
            Get目標評価評価(3, 2, 3, 3)
        })
        Await 目標評価設定(careerPathId1, assessmentEmployeeId1, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 3, 2, 2),
            Get目標評価評価(2, 3, 2, 2),
            Get目標評価評価(3, 3, 2, 2)
        })

        Dim コアバリュー評価一覧1_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧1_First = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim コアバリュー評価一覧1_Second = New List(Of CoreValuelTotaFinallScoreViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧1_Self.Add(Getコアバリュー評価(i, 3))
            コアバリュー評価一覧1_First.Add(Getコアバリュー最終評価(i, 3))
            コアバリュー評価一覧1_Second.Add(Getコアバリュー最終評価(i, 3))
        Next
        Await コアバリュー評価設定(careerPathId1, assessmentEmployeeId1, コアバリュー評価Id1_Self, コアバリュー評価一覧1_Self)
        Await コアバリュー最終評価設定_1次評価者(assessmentEmployeeId1, コアバリュー評価一覧1_First)
        Await コアバリュー最終評価設定_2次評価者(assessmentEmployeeId1, コアバリュー評価一覧1_Second)

        Dim コンピテンシー評価一覧1 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧1.Add(Getコンピテンシー評価(i, 2, 1, 3, 5))
        Next
        Await コンピテンシー評価設定(careerPathId1, assessmentEmployeeId1, コンピテンシー評価一覧1)

        ' - 2回目
        Dim careerPathId2 = DataSet.評価2回目.キャリアパスデータセット.キャリアパス.Id
        Dim assessmentEmployeeId2 = DataSet.評価2回目.アセスメントデータセット.年度評価個人設定.Id
        Dim コアバリュー評価Id2_Self = DataSet.評価2回目.アセスメントデータセット.コアバリューデータセット.コアバリュー評価リスト(0).Id
        Await キャリアパス設定(careerPathId2, 2, 2, G.EVALUATION_TYPE_FIXED, True, True, 30, 30, 20, 20)
        Await 評価パターンB設定(careerPathId2)
        Await 目標評価設定(careerPathId2, assessmentEmployeeId2, G.HALF_FIRST, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 1, 2, 5),
            Get目標評価評価(2, 1, 2, 5),
            Get目標評価評価(3, 1, 2, 5)
        })
        Await 目標評価設定(careerPathId2, assessmentEmployeeId2, G.HALF_SECOND, New List(Of TargetViewModel) From {
            Get目標評価評価(1, 3, 1, 2),
            Get目標評価評価(2, 3, 1, 2),
            Get目標評価評価(3, 3, 1, 2)
        })

        Dim コアバリュー評価一覧2_Self = New List(Of CoreValueEvaluationViewModel)
        Dim コアバリュー評価一覧2_First = New List(Of CoreValuelTotaFinallScoreViewModel)
        Dim コアバリュー評価一覧2_Second = New List(Of CoreValuelTotaFinallScoreViewModel)
        For i = 1 To G.MAX_COREVALUE_COUNT
            コアバリュー評価一覧2_Self.Add(Getコアバリュー評価(i, 2))
            コアバリュー評価一覧2_First.Add(Getコアバリュー最終評価(i, 3))
            コアバリュー評価一覧2_Second.Add(Getコアバリュー最終評価(i, 2))
        Next
        Await コアバリュー評価設定(careerPathId2, assessmentEmployeeId2, コアバリュー評価Id2_Self, コアバリュー評価一覧2_Self)
        Await コアバリュー最終評価設定_1次評価者(assessmentEmployeeId2, コアバリュー評価一覧2_First)
        Await コアバリュー最終評価設定_2次評価者(assessmentEmployeeId2, コアバリュー評価一覧2_Second)

        Dim コンピテンシー評価一覧2 = New List(Of CompetencyViewModel)
        For i = 1 To G.MAX_COMPETENCY_COUNT
            コンピテンシー評価一覧2.Add(Getコンピテンシー評価(i, 2, 3, 2, 5))
        Next
        Await コンピテンシー評価設定(careerPathId2, assessmentEmployeeId2, コンピテンシー評価一覧2)
    End Function

    Public Async Function 個人年度評価設定(
        assessmentEmployeeId As Integer,
        期初ステージ As Integer,
        期初ランク As Integer,
        連動手当適用 As Boolean,
        調整給 As Boolean
    ) As Task
        Dim assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        Dim a = Await assessmentEmployeeSQL.GetAssessmentEmployeeAsync(assessmentEmployeeId)
        a.期初ステージ = 期初ステージ
        a.期初ランク = 期初ランク
        a.連動手当適用 = 連動手当適用
        a.調整給 = 調整給

        Await assessmentEmployeeSQL.UpdateAssessmentEmployeeAsync(a)
    End Function


    Public Async Function キャリアパス支払設定(
        careerPathId As Integer,
        賞与支払い方法 As Integer,
        賞与支払い月数 As Integer,
        賞与上期支払 As Boolean,
        賞与下期支払 As Boolean,
        賞与月数1回目支払 As Boolean,
        賞与月数2回目支払 As Boolean
    ) As Task
        Dim careerPathEvaluationSQL = New CareerPathEvaluationSQL(db)
        Dim model = New CareerPathPaymentViewModel With {
            .賞与1支給メモ = "メモ1",
            .賞与2支給メモ = "メモ2",
            .賞与支払い方法 = 賞与支払い方法,
            .賞与支払い月数 = 賞与支払い月数,
            .賞与上期支払 = 賞与上期支払,
            .賞与下期支払 = 賞与下期支払,
            .賞与月数1回目支払 = 賞与月数1回目支払,
            .賞与月数2回目支払 = 賞与月数2回目支払
        }

        Await careerPathEvaluationSQL.UpdatePaymentBonusTableAsync(careerPathId, model)
        Await careerPathEvaluationSQL.UpdatePaymentWithoutBonusTableAsync(careerPathId, model)
    End Function


    Private Async Function 目標評価設定(
        careerPathId As Integer,
        assessmentEmployeeId As Integer,
        half As Integer,
        targets As List(Of TargetViewModel)
    ) As Task
        Dim targetUpdateSQL = New TargetUpdateSQL(db)
        Dim model = New TargetSheetViewModel With {
            .CareerPathId = careerPathId,
            .AssessmentEmployeeId = assessmentEmployeeId,
            .Half = half,
            .目標一覧 = targets
        }
        Dim targetsForFirst = New List(Of TargetViewModel)
        For Each target In targets
            Dim copyTarget = CopyUtility.DeepCopy(target)
            copyTarget.二次評価者評価グレード = target.一次評価者評価グレード
            targetsForFirst.Add(copyTarget)
        Next
        Dim modelForFirst = New TargetSheetViewModel With {
            .CareerPathId = careerPathId,
            .AssessmentEmployeeId = assessmentEmployeeId,
            .Half = half,
            .目標一覧 = targetsForFirst
        }

        Await targetUpdateSQL.SelfGrades(model)
        ' 上書き保存の仕様のため二次評価者のグレードが
        ' 一次評価者、二次評価者に保存される
        Await targetUpdateSQL.FirstEvaluatorGrades(modelForFirst)
        Await targetUpdateSQL.SecondEvaluatorGrades(model)
    End Function

    Private Async Function コンピテンシー評価設定(
        careerPathId As Integer,
        assessmentEmployeeId As Integer,
        competencies As List(Of CompetencyViewModel)
    ) As Task
        Dim competencyUpdateSQL = New CompetencyUpdateSQL(db)
        Dim model = New CompetencySheetViewModel With {
            .CareerPathId = careerPathId,
            .AssessmentEmployeeId = assessmentEmployeeId,
            .コンピテンシー一覧 = competencies
        }
        Dim competenciesForFirst = New List(Of CompetencyViewModel)
        For Each competency In competencies
            Dim copyCompetency = CopyUtility.DeepCopy(competency)
            For Each 達成目標 In copyCompetency.達成目標一覧
                達成目標.二次評価者評価グレード = 達成目標.一次評価者評価グレード
            Next

            competenciesForFirst.Add(copyCompetency)
        Next
        Dim modelForFirst = New CompetencySheetViewModel With {
            .CareerPathId = careerPathId,
            .AssessmentEmployeeId = assessmentEmployeeId,
            .コンピテンシー一覧 = competenciesForFirst
        }

        Await competencyUpdateSQL.SelfGrades(model)
        ' 上書き保存の仕様のため二次評価者のグレードが
        ' 一次評価者、二次評価者に保存される
        Await competencyUpdateSQL.FirstEvaluatorGrades(modelForFirst)
        Await competencyUpdateSQL.SecondEvaluatorGrades(model)
    End Function

    Private Async Function コアバリュー評価設定(
        careerPathId As Integer,
        assessmentEmployeeId As Integer,
        コアバリュー評価Id As Integer,
        coreValues As List(Of CoreValueEvaluationViewModel)
    ) As Task
        Dim coreValueUpdateSQL = New CoreValueUpdateSQL(db)
        Dim model = New CoreValueEvaluationSheetViewModel With {
            .CareerPathId = careerPathId,
            .年度評価個人設定Id = assessmentEmployeeId,
            .コアバリュー評価Id = コアバリュー評価Id,
            .コアバリュー一覧 = coreValues
        }
        Await coreValueUpdateSQL.Grades(model)
    End Function

    Private Function Getコアバリュー最終評価(no As Integer, grade As Integer) As CoreValuelTotaFinallScoreViewModel
        Return New CoreValuelTotaFinallScoreViewModel With {
            .No = no,
            .評価 = grade
        }
    End Function

    Private Async Function コアバリュー最終評価設定_1次評価者(
        assessmentEmployeeId As Integer,
        coreValues As List(Of CoreValuelTotaFinallScoreViewModel)
    ) As Task
        Dim coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        Await coreValueEvaluationSQL.UpdateCoreValueFirstTotalFinalAsync(assessmentEmployeeId, coreValues)
    End Function

    Private Async Function コアバリュー最終評価設定_2次評価者(
        assessmentEmployeeId As Integer,
        coreValues As List(Of CoreValuelTotaFinallScoreViewModel)
    ) As Task
        Dim coreValueEvaluationSQL = New CoreValueEvaluationSQL(db)
        Await coreValueEvaluationSQL.UpdateCoreValueSecondTotalFinalAsync(assessmentEmployeeId, coreValues)
    End Function

    Private Function Getコアバリュー評価(no As Integer, grade As Integer) As CoreValueEvaluationViewModel
        Return New CoreValueEvaluationViewModel With {
            .No = no,
            .評価 = grade
        }
    End Function


    Private Function Get目標評価評価(no As Integer, selfGrade As Integer, firstGrade As Integer, secondGrade As Integer) As TargetViewModel
        Return New TargetViewModel With {
            .目標No = no,
            .評価対象者評価グレード = selfGrade,
            .一次評価者評価グレード = firstGrade,
            .二次評価者評価グレード = secondGrade
        }
    End Function

    Private Function Getコンピテンシー評価(no As Integer, selfGrade As Integer, firstGrade As Integer, secondGrade As Integer, achievementCount As Integer) As CompetencyViewModel
        Dim 達成目標一覧 = New List(Of CompetencyAchievementViewModel)
        For i = 1 To achievementCount
            達成目標一覧.Add(New CompetencyAchievementViewModel With {
            .No = no,
            .Index = i,
            .評価対象者評価グレード = selfGrade,
            .一次評価者評価グレード = firstGrade,
            .二次評価者評価グレード = secondGrade
        })
        Next

        Return New CompetencyViewModel With {
            .No = no,
            .達成目標一覧 = 達成目標一覧
        }
    End Function

    Private Async Function キャリアパス設定(
        careerPathId As Integer,
        評価回数設定 As Integer,
        目標管理評価回数 As Integer,
        コアバリュー設定 As Integer,
        コアバリュー評価フラグ As Boolean,
        コンピテンシー評価フラグ As Boolean,
        目標上期ウエイト As Integer,
        目標下期ウエイト As Integer,
        コアバリューウエイト As Integer,
        コンピテンシーウエイト As Integer
    ) As Task
        Dim careerPathEvaluationSQL = New CareerPathEvaluationSQL(db)
        Await careerPathEvaluationSQL.UpdateEvaluationCoreValueAsync(
            careerPathId,
            New CareerPathEvaluationCoreValueViewModel With {
                .コアバリュー設定 = コアバリュー設定
            })
        Await careerPathEvaluationSQL.UpdateEvaluationTargetAsync(
            careerPathId,
            New CareerPathEvaluationTargetViewModel With {
                .コアバリュー評価フラグ = コアバリュー評価フラグ,
                .コンピテンシー評価フラグ = コンピテンシー評価フラグ,
                .目標管理評価回数 = 目標管理評価回数
            })
        Await careerPathEvaluationSQL.UpdatePeriodAsync(
            careerPathId,
            New CareerPathDeadlineViewModel With {
                .StartMonth = 4,
                .EndMonth = 7,
                .EvaluatingGoals = 評価回数設定
            })


        Dim careerPathSQL = New CareerPathSQL(db)
        Dim careerPath = Await careerPathSQL.GetCareerPathAsync(careerPathId)

        Dim careerPathStageSQL = New CareerPathStageSQL(db)
        For Each stage In careerPath.ステージ一覧
            stage.ウェイト = New CareerPathStageWeightViewModel With {
                    .個人目標_上期_ウェイト = 目標上期ウエイト,
                    .個人目標_下期_ウェイト = 目標下期ウエイト,
                    .コアバリュー_ウェイト = コアバリューウエイト,
                    .コンピテンシー_ウェイト = コンピテンシーウエイト
                }

            Await careerPathStageSQL.UpdateStageAsync(careerPathId, stage)
        Next

    End Function

    Private Async Function 評価パターンA設定(careerPathId As Integer) As Task
        Dim careerPathEvaluationSQL = New CareerPathEvaluationSQL(db)
        Await careerPathEvaluationSQL.UpdateGradeAsync(
            careerPathId,
            New CareerPathGradeViewModel With {
                .コアバリューグレード数 = 7,
                .コンピテンシーグレード数 = 7,
                .目標上期グレード数 = 5,
                .目標下期グレード数 = 5,
                .コアバリュー評価グレード数 = 7,
                .コンピテンシートータル評価グレード数 = 7,
                .コンピテンシー評価グレード数 = 7,
                .目標評価グレード数 = 7,
                .総合評価グレード数 = 7
            })
        Dim 目標GradeScoreList = New List(Of EvaluationScoreGradeViewModel) From {
            GetEvaluationScoreGradeViewModel(1, "C", 0, 1),
            GetEvaluationScoreGradeViewModel(2, "B", 35, 2),
            GetEvaluationScoreGradeViewModel(3, "A-", 45, 3),
            GetEvaluationScoreGradeViewModel(4, "A", 55, 4),
            GetEvaluationScoreGradeViewModel(5, "A+", 65, 5),
            GetEvaluationScoreGradeViewModel(6, "S", 75, 6),
            GetEvaluationScoreGradeViewModel(7, "S+", 85, 7)
        }
        Dim 目標GradeListViewModel = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = 目標GradeScoreList
        }
        Dim gradeScoreList = New List(Of EvaluationScoreGradeViewModel) From {
            GetEvaluationScoreGradeViewModel(1, "C", 0, 1),
            GetEvaluationScoreGradeViewModel(2, "B", 1.5, 2),
            GetEvaluationScoreGradeViewModel(3, "A-", 2.5, 3),
            GetEvaluationScoreGradeViewModel(4, "A", 3.5, 4),
            GetEvaluationScoreGradeViewModel(5, "A+", 4.5, 5),
            GetEvaluationScoreGradeViewModel(6, "S", 5.5, 6),
            GetEvaluationScoreGradeViewModel(7, "S+", 6.5, 7)
        }
        Dim gradeListViewModel = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = gradeScoreList
        }
        Dim gradeList = New List(Of EvaluationGradeViewModel) From {
            GetEvaluationGradeViewModel(1, "C", 0),
            GetEvaluationGradeViewModel(2, "B", 1.5),
            GetEvaluationGradeViewModel(3, "A-", 2.5),
            GetEvaluationGradeViewModel(4, "A", 3.5),
            GetEvaluationGradeViewModel(5, "A+", 4.5),
            GetEvaluationGradeViewModel(6, "S", 5.5),
            GetEvaluationGradeViewModel(7, "S+", 6.5)
        }
        Dim 総合 = New EvaluationGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = gradeList
        }
        Dim 総合ステージ = New EvaluationGradeTotalViewModel With {
            .CareerPathId = careerPathId,
            .グレード一覧 = New List(Of EvaluationGradeTotalGradeViewModel)
        }
        Dim model = New EvaluationGradeAllViewModel With {
            .CareerPathId = careerPathId,
            .コアバリュー = gradeListViewModel,
            .コンピテンシー = gradeListViewModel,
            .コンピテンシートータル = gradeListViewModel,
            .目標上期 = 目標GradeListViewModel,
            .目標下期 = 目標GradeListViewModel,
            .総合 = 総合,
            .総合ステージ = 総合ステージ
        }
        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Await evaluationGradeSQL.UpdateGradeAsync(model)

        Dim 目標評価グレード = New List(Of GradeViewModel) From {
            GetGradeViewModel(1, "C", 1),
            GetGradeViewModel(2, "B", 2),
            GetGradeViewModel(3, "A", 3),
            GetGradeViewModel(4, "S", 4),
            GetGradeViewModel(5, "S+", 5)
        }
        Dim 目標評価グレードモデル = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = 目標評価グレード
        }
        Dim コアバリューグレード = New List(Of GradeViewModel) From {
            GetGradeViewModel(1, "C", 1),
            GetGradeViewModel(2, "B", 2),
            GetGradeViewModel(3, "A-", 3),
            GetGradeViewModel(4, "A", 4),
            GetGradeViewModel(5, "A+", 5),
            GetGradeViewModel(6, "S", 6),
            GetGradeViewModel(7, "S+", 7)
        }
        Dim コアバリューグレードモデル = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = コアバリューグレード
        }
        Dim コンピテンシーグレード = New List(Of GradeViewModel) From {
            GetGradeViewModel(1, "C", 1),
            GetGradeViewModel(2, "B", 2),
            GetGradeViewModel(3, "A-", 3),
            GetGradeViewModel(4, "A", 4),
            GetGradeViewModel(5, "A+", 5),
            GetGradeViewModel(6, "S", 6),
            GetGradeViewModel(7, "S+", 7)
        }
        Dim コンピテンシーグレードモデル = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = コンピテンシーグレード
        }
        Dim grades = New GradeAllViewModel With {
            .CareerPathId = careerPathId,
            .コアバリュー = コアバリューグレードモデル,
            .コンピテンシー = コンピテンシーグレードモデル,
            .目標上期 = 目標評価グレードモデル,
            .目標下期 = 目標評価グレードモデル
        }
        Dim gradeSQL = New GradeSQL(db)
        Await gradeSQL.UpdateGradeAsync(grades)


    End Function

    Private Async Function 評価パターンB設定(careerPathId As Integer) As Task
        Dim careerPathEvaluationSQL = New CareerPathEvaluationSQL(db)
        Await careerPathEvaluationSQL.UpdateGradeAsync(
            careerPathId,
            New CareerPathGradeViewModel With {
                .コアバリューグレード数 = 3,
                .コンピテンシーグレード数 = 4,
                .目標上期グレード数 = 5,
                .目標下期グレード数 = 5,
                .コアバリュー評価グレード数 = 3,
                .コンピテンシートータル評価グレード数 = 4,
                .コンピテンシー評価グレード数 = 4,
                .目標評価グレード数 = 5,
                .総合評価グレード数 = 5
            })
        Dim 目標評価評価グレード = New List(Of EvaluationScoreGradeViewModel) From {
            GetEvaluationScoreGradeViewModel(1, "C", 0, 1),
            GetEvaluationScoreGradeViewModel(2, "B", 25, 2),
            GetEvaluationScoreGradeViewModel(3, "A", 45, 3),
            GetEvaluationScoreGradeViewModel(4, "S", 65, 4),
            GetEvaluationScoreGradeViewModel(5, "S+", 85, 5)
        }
        Dim 目標評価 = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = 目標評価評価グレード
        }
        Dim コンピテンシー評価グレード = New List(Of EvaluationScoreGradeViewModel) From {
            GetEvaluationScoreGradeViewModel(1, "C", 0, 1),
            GetEvaluationScoreGradeViewModel(2, "B", 2, 2.5),
            GetEvaluationScoreGradeViewModel(3, "A", 3, 3.5),
            GetEvaluationScoreGradeViewModel(4, "S", 4, 5)
        }
        Dim コンピテンシー = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = コンピテンシー評価グレード
        }
        Dim コアバリュー評価グレード = New List(Of EvaluationScoreGradeViewModel) From {
            GetEvaluationScoreGradeViewModel(1, "B", 0, 1),
            GetEvaluationScoreGradeViewModel(2, "A", 1.5, 3),
            GetEvaluationScoreGradeViewModel(3, "S", 2.5, 5)
        }
        Dim コアバリュー = New EvaluationScoreGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = コアバリュー評価グレード
        }
        Dim 総合グレード = New List(Of EvaluationGradeViewModel) From {
            GetEvaluationGradeViewModel(1, "C", 0),
            GetEvaluationGradeViewModel(2, "B", 1.5),
            GetEvaluationGradeViewModel(3, "A", 2.5),
            GetEvaluationGradeViewModel(4, "S", 3.5),
            GetEvaluationGradeViewModel(5, "S+", 4.5)
        }
        Dim 総合 = New EvaluationGradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = 総合グレード
        }
        Dim 総合ステージ = New EvaluationGradeTotalViewModel With {
            .CareerPathId = careerPathId,
            .グレード一覧 = New List(Of EvaluationGradeTotalGradeViewModel)
        }
        Dim model = New EvaluationGradeAllViewModel With {
            .CareerPathId = careerPathId,
            .コアバリュー = コアバリュー,
            .コンピテンシー = コンピテンシー,
            .コンピテンシートータル = コンピテンシー,
            .目標上期 = 目標評価,
            .目標下期 = 目標評価,
            .総合 = 総合,
            .総合ステージ = 総合ステージ
        }

        Dim evaluationGradeSQL = New EvaluationGradeSQL(db)
        Await evaluationGradeSQL.UpdateGradeAsync(model)

        Dim 目標評価グレード = New List(Of GradeViewModel) From {
            GetGradeViewModel(1, "C", 1),
            GetGradeViewModel(2, "B", 2),
            GetGradeViewModel(3, "A", 3),
            GetGradeViewModel(4, "S", 4),
            GetGradeViewModel(5, "S+", 5)
        }
        Dim 目標評価グレードモデル = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = 目標評価グレード
        }
        Dim コアバリューグレード = New List(Of GradeViewModel) From {
            GetGradeViewModel(1, "B", 1),
            GetGradeViewModel(2, "A", 2),
            GetGradeViewModel(3, "S", 3)
        }
        Dim コアバリューグレードモデル = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = コアバリューグレード
        }
        Dim コンピテンシーグレード = New List(Of GradeViewModel) From {
            GetGradeViewModel(1, "C", 1),
            GetGradeViewModel(2, "B", 2),
            GetGradeViewModel(3, "A", 3),
            GetGradeViewModel(4, "S", 4)
        }
        Dim コンピテンシーグレードモデル = New GradesViewModel With {
            .CareerPathId = careerPathId,
            .Grades = コンピテンシーグレード
        }
        Dim grades = New GradeAllViewModel With {
            .CareerPathId = careerPathId,
            .コアバリュー = コアバリューグレードモデル,
            .コンピテンシー = コンピテンシーグレードモデル,
            .目標上期 = 目標評価グレードモデル,
            .目標下期 = 目標評価グレードモデル
        }
        Dim gradeSQL = New GradeSQL(db)
        Await gradeSQL.UpdateGradeAsync(grades)

    End Function

    Private Function GetEvaluationScoreGradeViewModel(
        No As Integer,
        名前 As String,
        下限点数 As Decimal,
        点数 As Decimal
    ) As EvaluationScoreGradeViewModel
        Return New EvaluationScoreGradeViewModel With {
            .No = No,
            .名前 = 名前,
            .下限点数 = 下限点数,
            .点数 = 点数,
            .定義 = ""
        }
    End Function

    Private Function GetEvaluationGradeViewModel(
        No As Integer,
        名前 As String,
        下限点数 As Decimal
    ) As EvaluationGradeViewModel
        Return New EvaluationGradeViewModel With {
            .No = No,
            .名前 = 名前,
            .下限点数 = 下限点数
        }
    End Function

    Private Function GetGradeViewModel(
        No As Integer,
        名前 As String,
        点数 As Double
    ) As GradeViewModel
        Return New GradeViewModel With {
            .No = No,
            .名前 = 名前,
            .点数 = 点数
        }
    End Function

End Class
