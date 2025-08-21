Imports PersonnelAssessmentSystem

Public Class SalaryFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer
    ) As 会計給与
        Dim randomValue = RandomUtil.RandomInt(1000000000)

        Dim c = New 会計給与 With {
            .キャリアパスId = キャリアパスId,
            .コード = randomValue,
            .給与体系名 = "",
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.会計給与.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class SalaryStageFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        会計給与Id As Integer,
        ステージコード As Integer,
        ランク As Integer
    ) As 会計給与ステージ
        Dim c = New 会計給与ステージ With {
            .会計給与Id = 会計給与Id,
            .ステージコード = ステージコード,
            .ピッチ = 100,
            .ランク = ランク
        }

        db.会計給与ステージ.Add(c)

        db.SaveChanges()

        Return c
    End Function
End Class

Public Class BonusFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer
    ) As 会計賞与
        Dim randomValue = RandomUtil.RandomInt(1000000000)

        Dim c = New 会計賞与 With {
            .キャリアパスId = キャリアパスId,
            .コード = randomValue,
            .賞与体系名 = "",
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.会計賞与.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class BonusStageFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        会計賞与Id As Integer,
        ステージコード As Integer,
        賞与額 As Integer
    ) As 会計賞与ステージ

        Dim c = New 会計賞与ステージ With {
            .会計賞与Id = 会計賞与Id,
            .ステージコード = ステージコード,
            .賞与金額基準 = 賞与額,
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.会計賞与ステージ.Add(c)

        db.SaveChanges()

        Return c
    End Function
End Class

Public Class BonusStageFactorFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        会計賞与Id As Integer,
        ステージコード As Integer,
        グレードNo As Integer,
        Optional 係数 As Double = 1.0
    ) As 会計賞与ステージ係数

        Dim c = New 会計賞与ステージ係数 With {
            .会計賞与Id = 会計賞与Id,
            .ステージコード = ステージコード,
            .グレードNo = グレードNo,
            .係数 = 係数,
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.会計賞与ステージ係数.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class StaticAllowanceFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer,
        手当金額 As Integer
    ) As 会計固定手当
        Dim randomValue = RandomUtil.RandomInt(1000000000)

        Dim c = New 会計固定手当 With {
            .キャリアパスId = キャリアパスId,
            .コード = randomValue,
            .固定手当名 = "",
            .手当金額 = 手当金額,
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.会計固定手当.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

Public Class DynamicAllowanceFactory
    Public Shared Function Create(
        db As ApplicationDbContext,
        キャリアパスId As Integer
    ) As 会計連動手当
        Dim randomValue = RandomUtil.RandomInt(1000000000)

        Dim c = New 会計連動手当 With {
            .キャリアパスId = キャリアパスId,
            .コード = randomValue,
            .連動手当名 = "",
            .労働基準時間 = 160,
            .時間外労働時間 = 40,
            .割増率 = 1.25,
            .割増率2 = 0,
            .更新日時 = Date.Now(),
            .更新者Id = 1
        }

        db.会計連動手当.Add(c)
        db.SaveChanges()

        Return c
    End Function
End Class

