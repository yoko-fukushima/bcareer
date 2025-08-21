Imports PersonnelAssessmentSystem

Public Class CompanyFactory
    Public Shared Function Create(db As ApplicationDbContext) As 会社
        Dim code As String = Web.Security.Membership.GeneratePassword(3, 0)

        Dim company = New 会社 With {
            .FAX番号 = "",
            .事業所名称 = "",
            .事業所名称フリガナ = "",
            .代表者メールアドレス = "",
            .代表者氏名 = "",
            .代表者氏名フリガナ = "",
            .代表者職名 = "",
            .会社Id = code,
            .住所 = "",
            .住所フリガナ = "",
            .削除フラグ = False,
            .削除者ID = Nothing,
            .削除日時 = Nothing,
            .契約プラン = 1,
            .管理者SEQ = Nothing,
            .約款同意 = True,
            .約款同意日時 = Date.Now(),
            .郵便番号 = "",
            .都道府県 = "",
            .都道府県フリガナ = "",
            .電話番号 = "",
            .更新者Id = 1,
            .更新日時 = Date.Now()
        }

        db.会社.Add(company)
        db.SaveChanges()

        Return company
    End Function
End Class
