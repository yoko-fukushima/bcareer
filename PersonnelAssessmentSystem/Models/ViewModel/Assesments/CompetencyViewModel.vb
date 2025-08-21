Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class CompetencySheetViewModel
    Public Property キャリアパスタイトル As String
    Public Property ParamPrint0 As String
    Public Property ParamPrint1 As String
    ' 本人
    <StringLengthBytes(1600)>
    <DisplayName("主な成果")>
    Public Property 自己成長コメント As String

    <StringLengthBytes(1600)>
    <DisplayName("振り返りと今後の目標")>
    Public Property 自己課題コメント As String
    Public Property 自己最終評価 As String

    ' 1次評価者
    Public Property 一次評価者SEQ As Integer

    <StringLengthBytes(1600)>
    Public Property 一次評価者コメント As String
    Public Property 一次評価者最終評価 As String

    ' 2次評価者
    Public Property 二次評価者SEQ As Integer

    <StringLengthBytes(1600)>
    Public Property 二次評価者コメント As String
    Public Property 二次評価者最終評価 As String

    ' 差戻フラグ
    Public Property 計画_1次差戻 As Boolean
    Public Property 計画_2次差戻 As Boolean
    Public Property 評価_1次差戻 As Boolean
    Public Property 評価_2次差戻 As Boolean
    Public Property 評価公開 As Boolean
    Public Property 差戻中 As Boolean

    ' 差戻コメント
    <StringLengthBytes(800)>
    <DisplayName("差戻コメント")>
    Public Property 計画_1次差戻コメント As String
    <StringLengthBytes(800)>
    <DisplayName("差戻コメント")>
    Public Property 評価_1次差戻コメント As String
    <StringLengthBytes(800)>
    <DisplayName("差戻コメント")>
    Public Property 計画_2次差戻コメント As String
    <StringLengthBytes(800)>
    <DisplayName("差戻コメント")>
    Public Property 評価_2次差戻コメント As String

    ' 一覧
    Public Property コンピテンシー一覧 As List(Of CompetencyViewModel)
    Public Property グレード一覧 As List(Of SelectListItem)

    ' 評価対象者
    Public Property 評価対象者SEQ As Integer
    Public Property 評価対象者名 As String

    ' 表示データ
    Public Property IsSelf As Boolean
    Public Property IsOnlyFirstEvaluator As Boolean
    Public Property IsSecondEvaluator As Boolean
    Public Property Status As Integer
    Public Property CurrentStatus As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property CareerPathId As Integer
    Public Property OnlyDisplay As Boolean = False
    Public Property D As CompetencyStatusModel
    Public Property コンピテンシー As EvaluationScoreGradesViewModel
End Class

<Serializable>
Public Class CompetencyViewModel
    ' コンピテンシー情報
    Public Property コンピテンシー会社Id As Integer
    Public Property コンピテンシーコード As Integer
    Public Property コンピテンシー項目名 As String
    Public Property コンピテンシー定義 As String

    ' 目標
    <StringLengthBytes(600)>
    Public Property 目標 As String

    <StringLengthBytes(600)>
    Public Property 目標コメント As String

    ' 本人
    <StringLengthBytes(800)>
    <Display(Name:="自己評価・振り返り")>
    Public Property 評価対象者コメント As String

    ' 一次評価者
    <StringLengthBytes(800)>
    <DisplayName("上長コメント")>
    Public Property 一次評価者コメント As String

    ' 二次評価者
    <StringLengthBytes(800)>
    <DisplayName("上長コメント")>
    Public Property 二次評価者コメント As String

    ' 評価対象者
    Public Property 評価対象者SEQ As Integer
    Public Property 評価対象者名 As String

    Public Property 達成目標一覧 As List(Of CompetencyAchievementViewModel)

    ' 表示データ
    Public Property No As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property 自己評価 As String
    Public Property 二次評価者評価 As String
End Class

<Serializable>
Public Class CompetencyAchievementViewModel
    Public Property No As Integer
    Public Property Index As Integer
    Public Property 理想的な行動 As String
    Public Property 評価対象者評価グレード As Integer
    Public Property 一次評価者評価グレード As Integer
    Public Property 二次評価者評価グレード As Integer
End Class

Public Class CompetencyGradeRequestModel
    Property CareerPathId As Integer
    Property Grades As List(Of CompetencyGradeModel)
End Class

Public Class CompetencyGradeModel
    Property Nos As List(Of Integer)
End Class

Public Class CompetencyGradeScoreModel
    Property Scores As List(Of Decimal)
End Class

Public Class CompetencyGradeResponseModel
    Property Name As String
    Property SubNames As List(Of String)
End Class

Public Class CompetencyGradesViewModel
    Public Property SelfGrades As List(Of CompetencyGradeModel)
    Public Property FirstGrades As List(Of CompetencyGradeModel)
    Public Property SecondGrades As List(Of CompetencyGradeModel)
End Class


