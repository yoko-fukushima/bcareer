Imports PersonnelAssessmentSystem


Public Class GradeCoreValueFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double
    ) As グレードコアバリュー
        Dim c = New グレードコアバリュー With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.グレードコアバリュー.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class GradeCompetencyFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double
    ) As グレードコンピテンシー
        Dim c = New グレードコンピテンシー With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.グレードコンピテンシー.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class GradeTargetFirstFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double
    ) As グレード目標上期
        Dim c = New グレード目標上期 With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.グレード目標上期.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class GradeTargetSecondFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double
    ) As グレード目標下期
        Dim c = New グレード目標下期 With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.グレード目標下期.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

