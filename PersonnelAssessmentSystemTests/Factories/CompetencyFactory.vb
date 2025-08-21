Imports PersonnelAssessmentSystem

Public Class CompetencyFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer
    ) As コンピテンシー目標評価管理
        Dim c = New コンピテンシー目標評価管理 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .自己成長コメント = "",
            .自己課題コメント = "",
            .更新者Id = 1,
            .更新日時 = Date.Now
        }

        db.コンピテンシー目標評価管理.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class CompetencyDetailFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer,
        No As Integer,
        コンピテンシー会社Id As Integer,
        評価対象者評価グレード As List(Of Integer),
        一次評価者グレード As List(Of Integer),
        二次評価者グレード As List(Of Integer)
    ) As コンピテンシー目標評価
        Dim c = New コンピテンシー目標評価 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .評価対象者コメント = "",
            .コンピテンシー会社Id = コンピテンシー会社Id,
            .No = No,
            .評価対象者評価グレード01 = 評価対象者評価グレード(0),
            .評価対象者評価グレード02 = 評価対象者評価グレード(1),
            .評価対象者評価グレード03 = 評価対象者評価グレード(2),
            .評価対象者評価グレード04 = 評価対象者評価グレード(3),
            .評価対象者評価グレード05 = 評価対象者評価グレード(4),
            .一次評価者評価グレード01 = 一次評価者グレード(0),
            .一次評価者評価グレード02 = 一次評価者グレード(1),
            .一次評価者評価グレード03 = 一次評価者グレード(2),
            .一次評価者評価グレード04 = 一次評価者グレード(3),
            .一次評価者評価グレード05 = 一次評価者グレード(4),
            .二次評価者評価グレード01 = 二次評価者グレード(0),
            .二次評価者評価グレード02 = 二次評価者グレード(1),
            .二次評価者評価グレード03 = 二次評価者グレード(2),
            .二次評価者評価グレード04 = 二次評価者グレード(3),
            .二次評価者評価グレード05 = 二次評価者グレード(4),
            .目標 = "",
            .目標コメント = ""
        }

        db.コンピテンシー目標評価.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class
