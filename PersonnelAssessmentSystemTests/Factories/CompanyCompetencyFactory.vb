Imports PersonnelAssessmentSystem

Public Class CompanyCompetencyFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        corpSEQ As Integer,
        評価回数 As Integer
    ) As コンピテンシー会社
        Dim randomValue = RandomUtil.RandomInt(1000000000)


        Dim c = New コンピテンシー会社 With {
            .事業所SEQ = corpSEQ,
            .評価回数 = 評価回数,
            .コンピテンシーコード = randomValue,
            .年度 = 2020,
            .コンピテンシー定義 = "定義",
            .コンピテンシー項目名 = "項目名",
            .理想的な行動1 = "1",
            .理想的な行動2 = "2",
            .理想的な行動3 = "3",
            .理想的な行動4 = "4",
            .理想的な行動5 = "5",
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.コンピテンシー会社.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class
