Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Public Class CorpSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly userSQL As UserSQL

    Sub New(db)
        Me.db = db
        userSQL = New UserSQL(db)
    End Sub

    ' [get] 会社 DB
    Public Async Function GetCorpDbAsync(corpSEQ As Integer) As Task(Of 会社)
        Dim corp = Await db.会社.FindAsync(corpSEQ)
        If corp Is Nothing Then
            Throw New ResourceNotFoundException("会社が存在しません。")
        End If

        Return corp
    End Function

    ' [get] 会社 DB
    Public Async Function GetCorpByAdminSEQDbAsync(adminSEQ As Integer) As Task(Of 会社)
        Dim corp = Await (From a In db.会社 Where a.管理者SEQ = adminSEQ).FirstOrDefaultAsync()
        If corp Is Nothing Then
            Throw New ResourceNotFoundException("会社が存在しません。")
        End If

        Return corp
    End Function

    ' [create] 会社
    Public Async Function CreateCorpAsync(code As String, adminSEQ As Integer, planCode As Integer) As Task(Of 会社)
        Dim corp = New 会社 With {
            .会社Id = code,
            .管理者SEQ = adminSEQ,
            .契約プラン = planCode,
            .約款同意 = True,
            .約款同意日時 = Date.Now,
            .更新者Id = ModelUpdateUtil.GetUserID(),
            .更新日時 = ModelUpdateUtil.GetNowTime()
        }

        db.会社.Add(corp)
        Await db.SaveChangesAsync()

        Return corp
    End Function

    ' [update] 会社 by UserSEQ
    Public Async Function UpdateCorpByUserIdAsync(userSEQ As Integer, model As RegistCompanyViewModel, preficutureKana As String) As Task(Of 会社)
        Dim corp = Await GetCorpByAdminSEQDbAsync(userSEQ)

        ' 値を更新する
        corp.事業所名称 = model.会社名称
        corp.事業所名称フリガナ = model.会社名称カナ
        corp.郵便番号 = model.郵便番号.ToString() + "-" + model.郵便番号2.ToString()
        corp.都道府県 = model.都道府県
        corp.都道府県フリガナ = preficutureKana
        corp.住所 = model.住所
        corp.住所フリガナ = model.住所フリガナ
        corp.電話番号 = model.電話番号
        corp.FAX番号 = model.FAX番号
        corp.代表者職名 = model.代表者職名
        corp.代表者氏名 = model.代表者氏名
        corp.代表者氏名フリガナ = model.代表者氏名フリガナ
        corp.代表者メールアドレス = model.代表者メールアドレス
        corp.個人ランク表示フラグ = model.個人ランク表示フラグ
        corp.更新者Id = ModelUpdateUtil.GetUserID()
        corp.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()

        Return corp
    End Function

    ' [update] 会社 プラン
    Public Async Function UpdateCorpPlanAsync(corpSEQ As Integer, plan As Integer) As Task(Of 会社)
        Dim corp = Await GetCorpDbAsync(corpSEQ)
        corp.契約プラン = plan
        corp.更新者Id = ModelUpdateUtil.GetUserID()
        corp.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()

        Return corp
    End Function

    ' [update] 会社 プラン 個人ランク表示フラグ
    Public Async Function UpdateCorpPlanAndRankDispAsync(corpSEQ As Integer, plan As Integer, disp As Boolean) As Task(Of 会社)
        Dim corp = Await GetCorpDbAsync(corpSEQ)
        corp.契約プラン = plan
        corp.個人ランク表示フラグ = disp
        corp.更新者Id = ModelUpdateUtil.GetUserID()
        corp.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()

        Return corp
    End Function

    ' [update] 会社 ノート
    Public Async Function UpdateCorpNoteAsync(corpSEQ As Integer, note1 As String, note2 As String) As Task(Of 会社)
        Dim corp = Await GetCorpDbAsync(corpSEQ)
        corp.備考1 = note1
        corp.備考2 = note2
        corp.更新者Id = ModelUpdateUtil.GetUserID()
        corp.更新日時 = ModelUpdateUtil.GetNowTime()

        Await db.SaveChangesAsync()

        Return corp
    End Function

    ' [list] 会社一覧
    Public Async Function ListCompaniesAsync() As Task(Of CompaniesViewModel)
        Dim userQuery = Await userSQL.QueryListUsersAsync()

        Dim corpQuery = From employee In userQuery
                        Group By employee.事業所SEQ Into Group
                        Select New With {
                            .corpSEQ = 事業所SEQ,
                            .count = Group.Count(Function(it) it.事業所SEQ)}

        Dim 会社一覧 = Await (From companies In db.会社
                          Group Join corpGroup In corpQuery
                              On companies.事業所SEQ Equals corpGroup.corpSEQ
                              Into corpGroup = Group From corpGroupResult In corpGroup.DefaultIfEmpty()
                          Where companies.削除フラグ = False
                          Select New CompanyViewModel With {
                              .corpSEQ = companies.事業所SEQ,
                              .会社名称 = companies.事業所名称,
                              .会社名称カナ = companies.事業所名称フリガナ,
                              .郵便番号 = companies.郵便番号,
                              .住所 = companies.住所,
                              .FAX番号 = companies.FAX番号,
                              .住所フリガナ = companies.住所フリガナ,
                              .電話番号 = companies.電話番号,
                              .代表者職名 = companies.代表者職名,
                              .代表者氏名 = companies.代表者氏名,
                              .代表者氏名フリガナ = companies.代表者氏名フリガナ,
                              .代表者メールアドレス = companies.代表者メールアドレス,
                              .契約プラン = companies.契約プラン,
                              .登録人数 = corpGroupResult.count,
                              .備考1 = companies.備考1,
                              .備考2 = companies.備考2
                          }).ToListAsync

        Dim viewModel = New CompaniesViewModel With {.会社一覧 = 会社一覧}

        Return viewModel

    End Function

    ' [get] 会社
    Public Async Function GetCompanyAsync(corpSEQ As Integer) As Task(Of CompanyViewModel)
        Dim userQuery = Await userSQL.QueryListUsersAsync(corpSEQ)

        Dim corpQuery = From employee In userQuery
                        Group By employee.事業所SEQ Into Group
                        Select New With {
                            .corpSEQ = 事業所SEQ,
                            .count = Group.Count(Function(it) it.事業所SEQ)
                        }

        Dim viewModel = Await (From companies In db.会社
                               Group Join corpGroup In corpQuery On companies.事業所SEQ Equals corpGroup.corpSEQ
                                   Into corpGroup = Group From corpGroupResult In corpGroup.DefaultIfEmpty()
                               Where companies.事業所SEQ = corpSEQ
                               Select New CompanyViewModel With {
                                   .corpSEQ = companies.事業所SEQ,
                                   .会社名称 = companies.事業所名称,
                                   .会社名称カナ = companies.事業所名称フリガナ,
                                   .郵便番号 = companies.郵便番号,
                                   .住所 = companies.住所,
                                   .FAX番号 = companies.FAX番号,
                                   .住所フリガナ = companies.住所フリガナ,
                                   .電話番号 = companies.電話番号,
                                   .代表者職名 = companies.代表者職名,
                                   .代表者氏名 = companies.代表者氏名,
                                   .代表者氏名フリガナ = companies.代表者氏名フリガナ,
                                   .代表者メールアドレス = companies.代表者メールアドレス,
                                   .契約プラン = companies.契約プラン,
                                   .登録人数 = corpGroupResult.count,
                                   .個人ランク表示フラグ = companies.個人ランク表示フラグ
                              }).FirstOrDefaultAsync()

        If viewModel Is Nothing Then
            Throw New ResourceNotFoundException("会社が存在しません。")
        End If

        Return viewModel
    End Function
End Class