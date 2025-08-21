Imports PersonnelAssessmentSystem

Public Class CoreValueFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer,
        評価者SEQ As Integer
    ) As コアバリュー評価
        Dim c = New コアバリュー評価 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .評価者SEQ = 評価者SEQ,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .一次評価者差戻コメント = "",
            .二次評価者差戻コメント = "",
            .本人コメント = "",
            .評価済み = True,
            .更新者Id = 1,
            .更新日時 = Date.Now
        }

        db.コアバリュー評価.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class CoreValueDetailFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        コアバリュー評価Id As Integer,
        コアバリューNo As Integer,
        評価 As Integer
    ) As コアバリュー評価詳細
        Dim c = New コアバリュー評価詳細 With {
            .コアバリューNo = コアバリューNo,
            .コアバリュー評価Id = コアバリュー評価Id,
            .評価 = 評価
        }

        db.コアバリュー評価詳細.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class CoreValue360Factory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer,
        評価者SEQ As Integer
    ) As コアバリュー360評価者
        Dim c = New コアバリュー360評価者 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .評価者SEQ = 評価者SEQ,
            .更新者Id = 1,
            .更新日時 = Date.Now
        }

        db.コアバリュー360評価者.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class CoreValueDetailFinalFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        年度評価個人設定Id As Integer,
        コアバリューNo As Integer,
        一次評価者評価 As Integer,
        二次評価者評価 As Integer
    ) As コアバリュー最終評価詳細
        Dim c = New コアバリュー最終評価詳細 With {
            .年度評価個人設定Id = 年度評価個人設定Id,
            .コアバリューNo = コアバリューNo,
            .一次評価者評価 = 一次評価者評価,
            .二次評価者評価 = 二次評価者評価
        }

        db.コアバリュー最終評価詳細.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class



