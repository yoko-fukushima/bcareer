Imports PersonnelAssessmentSystem

Public Class CompanyCoreValueFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価回数 As Integer
    ) As コアバリュー目標
        Dim c = New コアバリュー目標 With {
            .事業所SEQ = corpSEQ,
            .評価回数 = 評価回数,
            .年度 = 2020,
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.コアバリュー目標.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class CompanyCoreValueDetailFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        コアバリュー目標Id As Integer,
        コアバリューNo As Integer
    ) As コアバリュー目標詳細
        Dim c = New コアバリュー目標詳細 With {
            .コアバリュー目標Id = コアバリュー目標Id,
            .コアバリューNo = コアバリューNo,
            .タイトル = "タイトル",
            .説明 = ""
        }

        db.コアバリュー目標詳細.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

