Imports PersonnelAssessmentSystem

Public Class EvaluationGradeCoreValueFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double,
        下限点数 As Double
    ) As 評価グレードコアバリュー
        Dim c = New 評価グレードコアバリュー With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .下限点数 = 下限点数,
            .定義 = "",
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレードコアバリュー.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class EvaluationGradeCompetencyFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double,
        下限点数 As Double
    ) As 評価グレードコンピテンシー
        Dim c = New 評価グレードコンピテンシー With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .下限点数 = 下限点数,
            .定義 = "",
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレードコンピテンシー.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class EvaluationGradeCompetencyTotalFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double,
        下限点数 As Double
    ) As 評価グレードコンピテンシートータル
        Dim c = New 評価グレードコンピテンシートータル With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .下限点数 = 下限点数,
            .定義 = "",
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレードコンピテンシートータル.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class


Public Class EvaluationGradeTargetFirstFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double,
        下限点数 As Double
    ) As 評価グレード目標上期
        Dim c = New 評価グレード目標上期 With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .下限点数 = 下限点数,
            .定義 = "",
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレード目標上期.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class EvaluationGradeTargetSecondFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        点数 As Double,
        下限点数 As Double
    ) As 評価グレード目標下期
        Dim c = New 評価グレード目標下期 With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .点数 = 点数,
            .定義 = "",
            .下限点数 = 下限点数,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレード目標下期.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class EvaluationGradeTotalFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        下限点数 As Double
    ) As 評価グレード総合
        Dim c = New 評価グレード総合 With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .名前 = "",
            .下限点数 = 下限点数,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレード総合.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class EvaluationGradeTotalStageFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        グレードNo As Integer,
        ステージコード As Integer,
        加算ランク As Integer
    ) As 評価グレード総合ステージ
        Dim c = New 評価グレード総合ステージ With {
            .キャリアパスId = キャリアパスId,
            .グレードNo = グレードNo,
            .ステージコード = ステージコード,
            .加算ランク = 加算ランク,
            .更新日時 = Date.Now,
            .更新者Id = 1
        }

        db.評価グレード総合ステージ.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

