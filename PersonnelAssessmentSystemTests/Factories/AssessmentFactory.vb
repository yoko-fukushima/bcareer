Imports PersonnelAssessmentSystem

Public Class AnnualAssessmentFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価対象者SEQ As Integer
    ) As 年度総合評価
        Dim c = New 年度総合評価 With {
            .事業所SEQ = corpSEQ,
            .年度 = 2020,
            .IsEdit = True,
            .来期ステージ = Nothing,
            .来期ランク = Nothing,
            .総合評価コメント = "",
            .評価対象者SEQ = 評価対象者SEQ,
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.年度総合評価.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class AnnualAssessmentSettingFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        キャリアパスId As Integer,
        評価対象者SEQ As Integer,
        一次評価者SEQ As Integer,
        二次評価者SEQ As Integer,
        給与Id As Integer,
        賞与Id As Integer,
        連動手当適用 As Boolean,
        連動手当Id As Integer,
        固定手当1Id As Integer
    ) As 年度評価個人設定
        Dim c = New 年度評価個人設定 With {
            .事業所SEQ = corpSEQ,
            .キャリアパスId = キャリアパスId,
            .評価対象者SEQ = 評価対象者SEQ,
            .期初ランク = 1,
            .期初ステージ = 1,
            .一次評価者SEQ = 一次評価者SEQ,
            .二次評価者SEQ = 二次評価者SEQ,
            .給与Id = 給与Id,
            .賞与1Id = 賞与Id,
            .連動手当適用 = 連動手当適用,
            .連動手当Id = 連動手当Id,
            .固定手当1Id = 固定手当1Id,
            .固定手当2Id = Nothing,
            .固定手当3Id = Nothing,
            .固定手当4Id = Nothing,
            .固定手当5Id = Nothing,
            .調整給利用フラグ = True,
            .調整給額 = 5000,
            .調整賞与1 = 10000,
            .調整賞与2 = 20000,
            .評価必要フラグ = True,
            .部署Id = Nothing,
            .役職Id = Nothing,
            .総合評価コメント = "",
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.年度評価個人設定.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class AnnualAssessmentProgressFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer
    ) As 年度評価個人進捗
        Dim c = New 年度評価個人進捗 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .コアバリュー進捗 = G.COREVALUE_STATUS_09_ASSESSMENT_END,
            .コンピテンシー進捗 = G.COMPETENCY_STATUS_09_ASSESSMENT_END,
            .目標管理_上期進捗 = G.TARGET_STATUS_09_ASSESSMENT_END,
            .目標管理_下期進捗 = G.TARGET_STATUS_09_ASSESSMENT_END,
            .コアバリュー評価公開 = False,
            .コンピテンシー評価公開 = False,
            .目標管理_上期評価公開 = False,
            .目標管理_下期評価公開 = False,
            .総合評価公開 = False,
            .コアバリュー評価_1次差戻 = False,
            .コアバリュー評価_2次差戻 = False,
            .コンピテンシー計画_1次差戻 = False,
            .コンピテンシー計画_2次差戻 = False,
            .コンピテンシー評価_1次差戻 = False,
            .コンピテンシー評価_2次差戻 = False,
            .目標管理_上期計画_1次差戻 = False,
            .目標管理_上期計画_2次差戻 = False,
            .目標管理_上期評価_1次差戻 = False,
            .目標管理_上期評価_2次差戻 = False,
            .目標管理_下期計画_1次差戻 = False,
            .目標管理_下期計画_2次差戻 = False,
            .目標管理_下期評価_1次差戻 = False,
            .目標管理_下期評価_2次差戻 = False,
            .コンピテンシー評価_2次差戻コメント = "",
            .コンピテンシー計画_1次差戻コメント = "",
            .コンピテンシー計画_2次差戻コメント = "",
            .コンピテンシー評価_1次差戻コメント = "",
            .目標管理_上期計画_1次差戻コメント = "",
            .目標管理_上期計画_2次差戻コメント = "",
            .目標管理_上期評価_1次差戻コメント = "",
            .目標管理_上期評価_2次差戻コメント = "",
            .目標管理_下期計画_1次差戻コメント = "",
            .目標管理_下期計画_2次差戻コメント = "",
            .目標管理_下期評価_1次差戻コメント = "",
            .目標管理_下期評価_2次差戻コメント = "",
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.年度評価個人進捗.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class


