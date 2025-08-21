Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class TargetSheetViewModel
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
    Public Property 差戻中 As Boolean
    Public Property 評価公開 As Boolean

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
    Public Property 目標一覧 As List(Of TargetViewModel)
    Public Property グレード一覧 As List(Of SelectListItem)

    ' 評価対象者
    Public Property 評価対象者SEQ As Integer
    Public Property 評価対象者名 As String

    ' 表示データ
    Public Property ウエイト合計 As Integer
    Public Property Status As Integer
    Public Property CurrentStatus As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property CareerPathId As Integer
    Public Property Half As String
    Public Property キャリアパスタイトル As String
    Public Property IsSelf As Boolean
    Public Property IsOnlyFirstEvaluator As Boolean
    Public Property IsSecondEvaluator As Boolean
    Public Property D As TargetStatusModel
    Public Property OnlyDisplay As Boolean
    Public Property PostBackValue As RemandViewModel
    Public Property 目標上期 As EvaluationScoreGradesViewModel
    Public Property 目標下期 As EvaluationScoreGradesViewModel
    Public Property FlagTargetComment As Boolean
    Public Property SavedCommentList As List(Of SavedCommentViewModel)
    Public Property ParamPrint0 As String
    Public Property ParamPrint1 As String
End Class

<Serializable>
Public Class TargetViewModel
    Public Property TargetId As Integer
    Public Property 目標No As Integer

    ' 目標
    <Required>
    <StringLengthBytes(120)>
    <DisplayName("役割・所属機能")>
    Public Property 役割 As String

    <StringLengthBytes(400)>
    Public Property 具体的目標 As String

    <StringLengthBytes(800)>
    <Display(Name:="手段・手法")>
    Public Property 手段_手法 As String

    <Range(0, 100)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property ウエイト As Integer

    ' 本人
    <StringLengthBytes(800)>
    <Display(Name:="自己評価・振り返り")>
    Public Property 評価対象者コメント As String

    Public Property 評価対象者評価グレード As Integer

    ' 一次評価者
    <StringLengthBytes(800)>
    <DisplayName("上長コメント")>
    Public Property 一次評価者コメント As String
    Public Property 一次評価者評価グレード As Integer

    ' 二次評価者
    <StringLengthBytes(800)>
    <DisplayName("上長コメント")>
    Public Property 二次評価者コメント As String
    Public Property 二次評価者評価グレード As Integer

    ' 共通コメント
    <DisplayName("コメント")>
    Public Property 共通コメント As String

    ' 一覧
    Public Property 達成度一覧 As List(Of TargetAchievementViewModel)

    ' 評価対象者
    Public Property 評価対象者SEQ As Integer
    Public Property 評価対象者名 As String

    ' 表示データ
    Public Property 年度評価個人設定Id As Integer
    Public Property Half As Integer
    Public Property CareerPathId As Integer
End Class

Public Class TargetAchievementViewModel
    Public Property No As Integer

    Public Property 名前 As String

    <Required>
    <StringLengthBytes(260)>
    Public Property 達成基準 As String
End Class

Public Class TargetGradeRequestModel
    Property CareerPathId As Integer
    Property Half As Integer
    Property Grades As List(Of TargetGradeModel)
End Class

Public Class TargetGradeModel
    Property Id As Integer
    Property W As Integer
    Property No As Integer
End Class

Public Class TargetGradeScoreModel
    Property W As Integer
    Property S As Decimal
End Class

Public Class TargetGradesViewModel
    Public Property SelfGrades As List(Of TargetGradeModel)
    Public Property FirstGrades As List(Of TargetGradeModel)
    Public Property SecondGrades As List(Of TargetGradeModel)
End Class

Public Class SavedCommentViewModel
    Public Property 目標No As Integer
    Public Property 目標設定具体的目標 As String
    Public Property 評価対象者コメント As String
    Public Property 名前 As String
End Class
