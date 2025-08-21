Imports PersonnelAssessmentSystem

Public Class CareerPathFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価回数 As Integer,
        評価回数設定 As Integer,
        目標管理評価回数 As Integer,
        Optional コアバリュー設定 As Integer = G.EVALUATION_TYPE_FIXED,
        Optional コアバリュー評価フラグ As Boolean = True,
        Optional コンピテンシー評価フラグ As Boolean = True,
        Optional 目標達成を評価フラグ As Boolean = True,
        Optional 賞与支払い方法 As Integer = G.BONUS_TYPE_TABLE,
        Optional 賞与支払い月数 As Integer = 3,
        Optional 賞与上期支払 As Integer = True,
        Optional 賞与下期支払 As Integer = True,
        Optional 賞与月数1回目支払 As Boolean = True,
        Optional 賞与月数2回目支払 As Boolean = True
    ) As キャリアパス
        Dim careerPath = New キャリアパス With {
            .年度 = 2020,
            .コード = 1,
            .キャリアパス名 = "",
            .コアバリュー設定 = コアバリュー設定,
            .コアバリュー評価フラグ = コアバリュー評価フラグ,
            .コンピテンシー評価フラグ = コンピテンシー評価フラグ,
            .目標達成を評価フラグ = 目標達成を評価フラグ,
            .ステージ数 = 3,
            .評価回数 = 評価回数,
            .評価回数設定 = 評価回数設定,
            .目標管理評価回数 = 目標管理評価回数,
            .コアバリュー評価グレード数 = 7, ' 評価グレード
            .コンピテンシー評価グレード数 = 7,
            .コンピテンシートータル評価グレード数 = 7,
            .目標評価グレード数 = 7,
            .コアバリューグレード数 = 7, ' 評価グレード
            .コンピテンシーグレード数 = 7,
            .目標上期グレード数 = 5,
            .目標下期グレード数 = 5,
            .総合評価グレード数 = 7,
            .上期開始月_1回目 = 4,
            .上期開始月_2回目 = 7,
            .下期開始月_1回目 = 10,
            .下期開始月_2回目 = 3,
            .賞与上期支払 = 賞与上期支払, ' 支払
            .賞与下期支払 = 賞与下期支払,
            .賞与支払い方法 = 賞与支払い方法,
            .賞与支払い月数 = 賞与支払い月数,
            .賞与月数1回目支払 = 賞与月数1回目支払,
            .賞与月数2回目支払 = 賞与月数2回目支払,
            .事業所SEQ = corpSEQ,
            .個人_コンピテンシー表示 = True,
            .個人_ステージを卒業する状態表示 = True,
            .個人_ステージ名表示 = True,
            .個人_プレマネ比表示 = True,
            .個人_年収レンジ表示 = True,
            .個人_役割_責任表示 = True,
            .個人_想定年齢表示 = True,
            .個人_拡張1表示 = True,
            .個人_拡張2表示 = True,
            .個人_期間表示 = True,
            .個人_業務表示 = True,
            .個人_求める成果表示 = True,
            .個人_理念共感表示 = True,
            .個人_組織での格付表示 = True,
            .コンピテンシー表示 = True,
            .ステージを卒業する状態表示 = True,
            .ステージ名表示 = True,
            .プレマネ比表示 = True,
            .年収レンジ表示 = True,
            .役割_責任表示 = True,
            .想定年齢表示 = True,
            .拡張1表示 = True,
            .拡張2表示 = True,
            .期間表示 = True,
            .業務表示 = True,
            .求める成果表示 = True,
            .理念共感表示 = True,
            .組織での格付表示 = True,
            .拡張タイトル1 = "",
            .拡張タイトル2 = "",
            .更新日時 = Date.Now(),
            .更新者Id = 1,
            .賞与1支給メモ = "",
            .賞与2支給メモ = ""
        }

        db.キャリアパス.Add(careerPath)
        db.SaveChanges()

        Return careerPath
    End Function
End Class

Public Class CareerPathStageFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        careerPath As キャリアパス,
        ステージコード As Integer,
        Optional 個人目標_上期_ウェイト As Integer = 25,
        Optional 個人目標_下期_ウェイト As Integer = 25,
        Optional コアバリュー_ウェイト As Integer = 25,
        Optional コンピテンシー_ウェイト As Integer = 25
    ) As キャリアパスステージ
        Dim stage = New キャリアパスステージ With {
            .キャリアパスId = careerPath.Id,
            .ステージコード = ステージコード,
            .個人目標_上期_ウェイト = 個人目標_上期_ウェイト,
            .個人目標_下期_ウェイト = 個人目標_下期_ウェイト,
            .コアバリュー_ウェイト = コアバリュー_ウェイト,
            .コンピテンシー_ウェイト = コンピテンシー_ウェイト,
            .プレマネ比_プレ = 5,
            .プレマネ比_マネ = 5,
            .ステージを卒業する状態 = "",
            .ステージタイトル = "",
            .ステージ名 = "",
            .年収レンジ上限 = "",
            .年収レンジ下限 = "",
            .役割_責任 = "",
            .年収備考 = "",
            .役職Id = Nothing,
            .想定年齢上限 = "",
            .想定年齢下限 = "",
            .拡張1 = "",
            .拡張2 = "",
            .期間上限 = "",
            .期間下限 = "",
            .業務 = "",
            .求める成果 = "",
            .理念共感 = ""
        }

        db.キャリアパスステージ.Add(stage)
        db.SaveChanges()

        Return stage
    End Function
End Class


Public Class CareerPathStageCompetencyFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        careerPath As キャリアパス,
        ステージコード As Integer,
        コンピテンシーNo As Integer,
        Optional コンピテンシー項目Id As Integer? = Nothing
    ) As キャリアパスステージコンピテンシー
        Dim stage = New キャリアパスステージコンピテンシー With {
            .キャリアパスId = careerPath.Id,
            .ステージコード = ステージコード,
            .コンピテンシーNo = コンピテンシーNo,
            .コンピテンシー項目Id = コンピテンシー項目Id
        }

        db.キャリアパスステージコンピテンシー.Add(stage)
        db.SaveChanges()

        Return stage
    End Function
End Class

