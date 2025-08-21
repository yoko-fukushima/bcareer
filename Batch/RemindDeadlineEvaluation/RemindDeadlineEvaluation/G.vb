
Public Class G
    ' キャリアパス
    Public Const MIN_STAGE_COUNT = 3 ' 最小ステージ数
    Public Const MAX_STAGE_COUNT = 15 ' 最大ステージ数
    Public Const DEFAULT_CAREERPATH_CODE = 1
    Public Const DEFAULT_CAREERPATH_YEAR = 0
    Public Const DEFAULT_CAREERPATH_EVALUATION_COUNT = 1

    ' 目標
    Public Const HALF_FIRST = 1
    Public Const HALF_SECOND = 2
    Public Const MAX_TARGET_EVALUATION_COUNT = 2 ' 最大目標管理評価回数

    Public Const TARGET_STATUS_00_INIT = 0
    Public Const TARGET_STATUS_01_PLAN = 10
    Public Const TARGET_STATUS_01_PLAN_REMAND = 11
    Public Const TARGET_STATUS_02_PLAN_END = 20
    Public Const TARGET_STATUS_02_PLAN_END_REMAND = 21
    Public Const TARGET_STATUS_03_PLAN_APPROVAL_END01 = 30
    Public Const TARGET_STATUS_04_PLAN_APPROVAL_END02 = 40
    Public Const TARGET_STATUS_05_CHECK = 50
    Public Const TARGET_STATUS_05_CHECK_REMAND = 51
    Public Const TARGET_STATUS_06_CHECK_END = 60
    Public Const TARGET_STATUS_06_CHECK_END_REMAND = 61
    Public Const TARGET_STATUS_07_CHECK_APPROVAL_END01 = 70
    Public Const TARGET_STATUS_08_CHECK_APPROVAL_END02 = 80
    Public Const TARGET_STATUS_09_ASSESSMENT_END = 90
    Public Const TARGET_STATUS_10_ASSESSMENT_OPEN = 100

    Public Const MIN_TARGET_ACHIEVEMENT = 1
    Public Const MAX_TARGET_ACHIEVEMENT = 9

    ' コンピテンシー
    Public Const MAX_COMPETENCY_ACHIEVEMENT_COUNT = 5 ' コンピテンシー理想的な行動数
    Public Const MAX_COMPETENCY_COUNT = 15 ' 最大コンピテンシー数

    Public Const COMPETENCY_STATUS_00_INIT = 0
    Public Const COMPETENCY_STATUS_01_PLAN = 10
    Public Const COMPETENCY_STATUS_01_PLAN_REMAND = 11
    Public Const COMPETENCY_STATUS_02_PLAN_END = 20
    Public Const COMPETENCY_STATUS_02_PLAN_END_REMAND = 21
    Public Const COMPETENCY_STATUS_03_PLAN_APPROVAL_END01 = 30
    Public Const COMPETENCY_STATUS_04_PLAN_APPROVAL_END02 = 40
    Public Const COMPETENCY_STATUS_05_CHECK = 50
    Public Const COMPETENCY_STATUS_05_CHECK_REMAND = 51
    Public Const COMPETENCY_STATUS_06_CHECK_END = 60
    Public Const COMPETENCY_STATUS_06_CHECK_END_REMAND = 61
    Public Const COMPETENCY_STATUS_07_CHECK_APPROVAL_END01 = 70
    Public Const COMPETENCY_STATUS_08_CHECK_APPROVAL_END02 = 80
    Public Const COMPETENCY_STATUS_09_ASSESSMENT_END = 90
    Public Const COMPETENCY_STATUS_10_ASSESSMENT_OPEN = 100

    ' コアバリュー
    Public Const COREVALUE_STATUS_00_INIT = 0
    Public Const COREVALUE_STATUS_05_CHECK = 50
    Public Const COREVALUE_STATUS_05_CHECK_REMAND = 51
    Public Const COREVALUE_STATUS_06_CHECK_END = 60
    Public Const COREVALUE_STATUS_06_CHECK_END_REMAND = 61
    Public Const COREVALUE_STATUS_07_CHECK_APPROVAL_END01 = 70
    Public Const COREVALUE_STATUS_08_CHECK_APPROVAL_END02 = 80
    Public Const COREVALUE_STATUS_09_ASSESSMENT_END = 90
    Public Const COREVALUE_STATUS_10_ASSESSMENT_OPEN = 100

    Public Const EVALUATION_TYPE_FIXED = 0 ' コアバリュー評価タイプ=固定評価
    Public Const EVALUATION_TYPE_360 = 1 ' コアバリュー評価タイプ=360度評価
    Public Const MAX_EVALUATION_FIXED_COUNT = 5 ' 最大固定評価者数
    Public Const MAX_COREVALUE_COUNT = 20 ' コアバリューの最大数

    ' グレード
    Public Const MIN_GRADE_COUNT = 2 ' 最小グレード数
    Public Const MAX_GRADE_COUNT = 9 ' 最大グレード数

    ' 社員
    Public Const EMAIL_CATEGORY_DISABLE = 0 ' メール送信なし
    Public Const EMAIL_CATEGORY_ENABLE = 1 ' メール送信あり
    Public Const PLUS_ADJUSTED_SALARY = 1   '給与・賞与調整額：増額する
    Public Const NEGATIVE_ADJUSTED_SALARY = 2   '給与・賞与調整額：減額する

    ' 支払い
    Public Const MAX_RANK_COUNT As Integer = 60

    ' 支払い 賞与
    Public Const BONUS_TYPE_TABLE = 1 ' ボーナステーブル
    Public Const BONUS_TYPE_MONTH = 2 ' 給与の月の合計

    ' 支払い 固定手当
    Public Const MAX_STATIC_ALLOWANCE_COUNT As Integer = 5

    ' 通知
    Public Const NOTIFICATION_PERIOD = 210
    Public Const MAX_NOTIFICATION_COMMENT = 50

    Public Const NOTIFICATION_TYPE_TARGET = 1
    Public Const NOTIFICATION_TYPE_COMPETENCY = 2
    Public Const NOTIFICATION_TYPE_COREVALUE = 3
    Public Const NOTIFICATION_TYPE_TOTAL = 4

    Public Const PROCEDURE_TYPE_TARGET_REMAND = "tgt_remand"
    Public Const PROCEDURE_TYPE_TARGET_GOTO_CHECK = "tgt_check"
    Public Const PROCEDURE_TYPE_TARGET_APPROVE = "tgt_appd"
    Public Const PROCEDURE_TYPE_TARGET_END = "tgt_end"
    Public Const PROCEDURE_TYPE_TARGET_OPEN = "tgt_open"

    Public Const PROCEDURE_TYPE_COMPETENCY_REMAND = "cmp_remand"
    Public Const PROCEDURE_TYPE_COMPETENCY_GOTO_CHECK = "cmp_check"
    Public Const PROCEDURE_TYPE_COMPETENCY_APPROVE = "cmp_appd"
    Public Const PROCEDURE_TYPE_COMPETENCY_END = "cmp_end"
    Public Const PROCEDURE_TYPE_COMPETENCY_OPEN = "cmp_open"

    Public Const PROCEDURE_TYPE_COREVALUE_REMAND1 = "core_remand1"
    Public Const PROCEDURE_TYPE_COREVALUE_REMAND2 = "core_remand2"
    Public Const PROCEDURE_TYPE_COREVALUE_APPROVE = "core_appd"
    Public Const PROCEDURE_TYPE_COREVALUE_END = "core_end"
    Public Const PROCEDURE_TYPE_COREVALUE_OPEN = "core_open"

    Public Const PROCEDURE_TYPE_TOTAL = "total"
    Public Const PROCEDURE_TYPE_START = "start"
    Public Const PROCEDURE_TYPE_DECISION = "decision"
    Public Const PROCEDURE_TYPE_OPEN = "open"

    ' プラン
    Public Const CHARGING_PLAN_CODE_01 = 1
    Public Const CHARGING_PLAN_CODE_02 = 2
    Public Const CHARGING_PLAN_CODE_03 = 3
    Public Const CHARGING_PLAN_CODE_04 = 4
    Public Const CHARGING_PLAN_CODE_05 = 5
    Public Const CHARGING_PLAN_CODE_06 = 6
    Public Const CHARGING_PLAN_CODE_07 = 7
    Public Const CHARGING_PLAN_CODE_08 = 8
    Public Const CHARGING_PLAN_CODE_09 = 9
    Public Const CHARGING_PLAN_CODE_10 = 10
    Public Const CHARGING_PLAN_CODE_999 = 999

    ' レビュータイプ
    Public Const REVIEW_TYPE_TARGET = "tgt"
    Public Const REVIEW_TYPE_COMPETENCY = "cmp"
    Public Const REVIEW_TYPE_COREVALUE = "core"
    Public Const REVIEW_TYPE_TOTAL = "total"
    Public Const REVIEW_TYPE_All = "all"

    Public Const MONTHLY_WAGE = 0 ' 月給
    Public Const HOURLY_WAGE = 1 ' 時給

    Public Const MONTHLY_RANK_COUNT As Integer = 30

    Public Const FIXED_BONUS = 0 ' 金額を指定して設定
    Public Const PERCENTAGE_BONUS = 1 ' ％で設定
End Class
