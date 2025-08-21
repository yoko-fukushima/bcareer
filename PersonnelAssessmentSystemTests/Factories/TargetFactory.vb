Imports PersonnelAssessmentSystem

Public Class TargetFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer,
        期 As Integer
    ) As 目標評価管理
        Dim c = New 目標評価管理 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .期 = 期,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .自己成長コメント = "",
            .自己課題コメント = "",
            .更新者Id = 1,
            .更新日時 = Date.Now
        }

        db.目標評価管理.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class TargetDetailFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer,
        期 As Integer,
        目標No As Integer,
        目標ウェイト As Integer,
        評価対象者評価グレード As Integer,
        一次評価者評価グレード As Integer,
        二次評価者評価グレード As Integer
    ) As 目標評価
        Dim c = New 目標評価 With {
            .評価対象者評価グレード = 評価対象者評価グレード,
            .一次評価者評価グレード = 一次評価者評価グレード,
            .二次評価者評価グレード = 二次評価者評価グレード,
            .年度評価個人設定Id = 年度評価個人設定Id,
            .期 = 期,
            .目標No = 目標No,
            .目標ウェイト = 目標ウェイト,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .共通コメント = "",
            .役割 = "",
            .目標設定具体的目標 = "",
            .目標達成手段_手法 = "",
            .評価対象者コメント = "",
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.目標評価.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class TargetAchievementFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        目標評価Id As Integer,
        達成基準No As Integer
    ) As 目標評価達成基準
        Dim c = New 目標評価達成基準 With {
            .目標評価Id = 目標評価Id,
            .達成基準No = 達成基準No,
            .目標達成基準 = ""
        }

        db.目標評価達成基準.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

