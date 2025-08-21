Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports iTextSharp.text.pdf
Imports iTextSharp.text.pdf.AcroFields
Imports System.Transactions

Public Class CareerPathStageSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathStageSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly careerPathSQL As CareerPathSQL

    Public Enum SettingEnum As Integer
        Stage = 1
        BasicSalary1 = 2
        BasicSalary2 = 3
        EvaluatedBasicSalary = 4
    End Enum

    Public Class BenefitType
        Public Const TypeBonus As String = "1"
        Public Const TypeStatic As String = "2"
        Public Const TypeDynamic As String = "3"
        Public Const TypeDefault As String = "4"
    End Class

    Public Class NoticeType
        Public Const PromoNotice As String = "1"
        Public Const BonusNotice As String = "2"
    End Class

    Sub New(db)
        Me.db = db
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [update] ステージ
    Public Async Function UpdateStageAsync(
        careerPathId As Integer,
        viewModel As CareerPathStageViewModel
    ) As Task
        ' ステージを更新する
        Dim stageDb = Await careerPathSQL.GetCareerPathStageDbAsync(careerPathId, viewModel.ステージコード)
        stageDb.ステージを卒業する状態 = viewModel.ステージを卒業する状態
        stageDb.ステージタイトル = viewModel.ステージタイトル
        stageDb.ステージ名 = viewModel.ステージ名
        stageDb.プレマネ比_プレ = viewModel.プレマネ比_プレ
        stageDb.プレマネ比_マネ = 10 - viewModel.プレマネ比_プレ
        stageDb.年収レンジ上限 = viewModel.年収レンジ上限
        stageDb.年収レンジ下限 = viewModel.年収レンジ下限
        stageDb.年収備考 = viewModel.年収備考
        stageDb.役割_責任 = viewModel.役割_責任
        stageDb.役職Id = viewModel.役職Id
        stageDb.想定年齢上限 = viewModel.想定年齢上限
        stageDb.想定年齢下限 = viewModel.想定年齢下限
        stageDb.拡張1 = viewModel.拡張1
        stageDb.拡張2 = viewModel.拡張2
        stageDb.拡張3 = viewModel.拡張3
        stageDb.拡張4 = viewModel.拡張4
        stageDb.拡張5 = viewModel.拡張5
        stageDb.期間上限 = viewModel.期間上限
        stageDb.期間下限 = viewModel.期間下限
        stageDb.業務 = viewModel.業務
        stageDb.求める成果 = viewModel.求める成果
        stageDb.理念共感 = viewModel.理念共感

        ' ウェイト
        stageDb.個人目標_上期_ウェイト = viewModel.ウェイト.個人目標_上期_ウェイト
        stageDb.個人目標_下期_ウェイト = viewModel.ウェイト.個人目標_下期_ウェイト
        stageDb.コンピテンシー_ウェイト = viewModel.ウェイト.コンピテンシー_ウェイト
        stageDb.コアバリュー_ウェイト = viewModel.ウェイト.コアバリュー_ウェイト

        ' IDとコンピテンシーの辞書を生成
        Dim comps = Await careerPathSQL.ListCareerPathStageCompetenciesDbAsync(careerPathId, viewModel.ステージコード)
        Dim mapId2Competency = New Dictionary(Of Integer, キャリアパスステージコンピテンシー)
        For Each comp In comps
            mapId2Competency(comp.コンピテンシーNo) = comp
        Next

        ' コンピテンシーを更新する
        For Each c In viewModel.コンピテンシー一覧
            If mapId2Competency.ContainsKey(c.コンピテンシーNo) Then
                Dim compDb = mapId2Competency(c.コンピテンシーNo)
                compDb.コンピテンシー項目Id = c.コンピテンシー項目Id
            End If
        Next

        Await db.SaveChangesAsync()
    End Function

    ' [update] ステージ数
    Public Async Function UpdateStageCountAsync(careerPathId As Integer, viewModel As CareerPathStageCountPageViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)
        cpDb.ステージ数 = viewModel.ステージ数

        Dim careerPathStageMax = Await careerPathSQL.GetCareerPathStageWithMaxCodeAsync(careerPathId)
        If viewModel.ステージ数 > 10 And careerPathStageMax.ステージコード < G.MAX_COMPETENCY_COUNT Then
            For beginStage = careerPathStageMax.ステージコード + 1 To G.MAX_COMPETENCY_COUNT
                Await CreateCareerPathStageToMaxCount(careerPathId, beginStage)
            Next
        End If

        Await db.SaveChangesAsync()
    End Function

    Private Async Function CreateCareerPathStageToMaxCount(
        careerPathId As Integer,
        stageCode As Integer
    ) As Task(Of キャリアパスステージ)
        Dim carrerPathStage = db.キャリアパスステージ.Add(New キャリアパスステージ With {
                .キャリアパスId = careerPathId,
                .ステージコード = stageCode,
                .ステージタイトル = "Stage" + stageCode.ToString,
                .ステージ名 = "Stage" + stageCode.ToString,
                .プレマネ比_プレ = 5,
                .プレマネ比_マネ = 5,
                .個人目標_上期_ウェイト = 25,
                .個人目標_下期_ウェイト = 25,
                .コンピテンシー_ウェイト = 25,
                .コアバリュー_ウェイト = 25
            })

        ' キャリアパスステージ コンピテンシー登録
        For competencyNo = 1 To G.MAX_COMPETENCY_COUNT
            Await CreateCareerPathStageCompetency(careerPathId, stageCode, competencyNo)
        Next

        Await db.SaveChangesAsync()

        Return carrerPathStage
    End Function

    ' [create] キャリアパスステージコンピテンシー
    Private Async Function CreateCareerPathStageCompetency(
        careerPathId As Integer,
        stageCode As Integer,
        competencyNo As Integer
    ) As Task(Of キャリアパスステージコンピテンシー)
        Dim carrerPathStageCompetency = db.キャリアパスステージコンピテンシー.Add(New キャリアパスステージコンピテンシー With {
            .キャリアパスId = careerPathId,
            .ステージコード = stageCode,
            .コンピテンシーNo = competencyNo,
            .コンピテンシー項目Id = Nothing
        })

        Await db.SaveChangesAsync()

        Return carrerPathStageCompetency
    End Function

    ' [update] 表示設定
    Public Async Function UpdateDisplayAsync(careerPathId As Integer, viewModel As CareerPathDisplayViewModel) As Task
        Dim cpDb = Await careerPathSQL.GetCareerPathDbAsync(careerPathId)

        cpDb.ステージ名表示 = viewModel.ステージ名表示
        cpDb.役割_責任表示 = viewModel.役割_責任表示
        cpDb.理念共感表示 = viewModel.理念共感表示
        cpDb.求める成果表示 = viewModel.求める成果表示
        cpDb.業務表示 = viewModel.業務表示
        cpDb.想定年齢表示 = viewModel.想定年齢表示
        cpDb.組織での格付表示 = viewModel.組織での格付表示
        cpDb.期間表示 = viewModel.期間表示
        cpDb.年収レンジ表示 = viewModel.年収レンジ表示
        cpDb.プレマネ比表示 = viewModel.プレマネ比表示
        cpDb.ステージを卒業する状態表示 = viewModel.ステージを卒業する状態表示
        cpDb.コンピテンシー表示 = viewModel.コンピテンシー表示
        cpDb.拡張1表示 = viewModel.拡張1表示
        cpDb.拡張2表示 = viewModel.拡張2表示
        cpDb.拡張3表示 = viewModel.拡張3表示
        cpDb.拡張4表示 = viewModel.拡張4表示
        cpDb.拡張5表示 = viewModel.拡張5表示
        cpDb.個人_ステージ名表示 = viewModel.個人_ステージ名表示
        cpDb.個人_役割_責任表示 = viewModel.個人_役割_責任表示
        cpDb.個人_理念共感表示 = viewModel.個人_理念共感表示
        cpDb.個人_求める成果表示 = viewModel.個人_求める成果表示
        cpDb.個人_業務表示 = viewModel.個人_業務表示
        cpDb.個人_想定年齢表示 = viewModel.個人_想定年齢表示
        cpDb.個人_組織での格付表示 = viewModel.個人_組織での格付表示
        cpDb.個人_期間表示 = viewModel.個人_期間表示
        cpDb.個人_年収レンジ表示 = viewModel.個人_年収レンジ表示
        cpDb.個人_プレマネ比表示 = viewModel.個人_プレマネ比表示
        cpDb.個人_ステージを卒業する状態表示 = viewModel.個人_ステージを卒業する状態表示
        cpDb.個人_コンピテンシー表示 = viewModel.個人_コンピテンシー表示
        cpDb.個人_拡張1表示 = viewModel.個人_拡張1表示
        cpDb.個人_拡張2表示 = viewModel.個人_拡張2表示
        cpDb.個人_拡張3表示 = viewModel.個人_拡張3表示
        cpDb.個人_拡張4表示 = viewModel.個人_拡張4表示
        cpDb.個人_拡張5表示 = viewModel.個人_拡張5表示
        cpDb.キャリアパス名 = viewModel.キャリアパス名
        cpDb.拡張タイトル1 = viewModel.拡張タイトル1
        cpDb.拡張タイトル2 = viewModel.拡張タイトル2
        cpDb.拡張タイトル3 = viewModel.拡張タイトル3
        cpDb.拡張タイトル4 = viewModel.拡張タイトル4
        cpDb.拡張タイトル5 = viewModel.拡張タイトル5

        Await db.SaveChangesAsync()
    End Function

    Public Async Function CreateOrUpdateSettingNoticeDbAsync(careerPathId As Integer, RightListFirst As List(Of String), RightListSecond As List(Of String), corpId As Integer) As Task

        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Dim settings = Await GetPaymentSettingNoticeDbAsync(careerPathId, corpId)
            If settings IsNot Nothing AndAlso settings.Count() > 0 Then
                For Each setting In settings
                    db.SettingPaymentNotice.Remove(setting)
                Next
                Await db.SaveChangesAsync()
            End If

            If RightListFirst IsNot Nothing AndAlso RightListFirst.Count() > 0 Then
                For Each item In RightListFirst
                    Dim itemMember() As String = item.Split("_"c)
                    Await CreateSettingPaymentNotice(corpId, careerPathId, itemMember(2), itemMember(3), itemMember(4))
                Next
            End If
            If RightListSecond IsNot Nothing AndAlso RightListSecond.Count() > 0 Then
                For Each item In RightListSecond
                    Dim itemMember() As String = item.Split("_"c)
                    Await CreateSettingPaymentNotice(corpId, careerPathId, itemMember(2), itemMember(3), itemMember(4))
                Next
            End If
            transaction.Complete()
        End Using
    End Function

    Public Async Function GetPaymentSettingNoticeDbAsync(careerPathId As Integer, corpId As Integer) As Task(Of List(Of SettingPaymentNotice))
        Dim paymentSetting = Await db.SettingPaymentNotice.Where(Function(sp) sp.CorpId = corpId And sp.CareerPathId = careerPathId).ToListAsync()
        Return paymentSetting
    End Function

    Private Async Function CreateSettingPaymentNotice(corpId As Integer, careerPathId As Integer, sequenceId As Integer, benefitType As String, noticeType As String) As Task
        Dim settingPaymentNoticesItem = db.SettingPaymentNotice.Add(New SettingPaymentNotice With {
                   .CorpId = corpId,
                   .CareerPathId = careerPathId,
                   .SequenceId = sequenceId,
                   .BenefitType = benefitType,
                   .NoticeType = noticeType,
                   .更新日時 = ModelUpdateUtil.GetNowTime(),
                   .更新者Id = ModelUpdateUtil.GetUserID()
                })

        Await db.SaveChangesAsync
    End Function

    Public Async Function ListBonusSettingAsync(careerPathId As Integer, corpId As Integer, noticeType As String) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim items = Await (From setting In db.SettingPaymentNotice
                           Join bonus In db.会計賞与
                             On setting.CareerPathId Equals bonus.キャリアパスId _
                            And setting.SequenceId Equals bonus.コード
                           Where setting.NoticeType = noticeType _
                             And setting.CorpId = corpId _
                             And setting.CareerPathId = careerPathId _
                             And setting.BenefitType = BenefitType.TypeBonus
                           Select New SettingPaymentNoticeViewModel With {
                            .CorpId = setting.CorpId,
                            .CareerPathId = setting.CareerPathId,
                            .SequenceId = setting.SequenceId,
                            .BenefitType = setting.BenefitType,
                            .NoticeType = setting.NoticeType,
                            .DisplayName = bonus.賞与体系名,
                            .ValueString = setting.CorpId & "_" & setting.CareerPathId & "_" & setting.SequenceId & "_" & setting.BenefitType & "_" & setting.NoticeType
                        }).ToListAsync()
        Return items
    End Function

    Public Async Function ListStaticAllowanceSettingAsync(careerPathId As Integer, corpId As Integer) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim items = Await (From setting In db.SettingPaymentNotice
                           Join staticAllow In db.会計固定手当
                             On setting.CareerPathId Equals staticAllow.キャリアパスId _
                            And setting.SequenceId Equals staticAllow.コード
                           Where setting.NoticeType = NoticeType.PromoNotice _
                             And setting.CorpId = corpId _
                             And setting.CareerPathId = careerPathId _
                             And setting.BenefitType = BenefitType.TypeStatic
                           Select New SettingPaymentNoticeViewModel With {
                            .CorpId = setting.CorpId,
                            .CareerPathId = setting.CareerPathId,
                            .SequenceId = setting.SequenceId,
                            .BenefitType = setting.BenefitType,
                            .NoticeType = setting.NoticeType,
                            .DisplayName = staticAllow.固定手当名,
                            .ValueString = setting.CorpId & "_" & setting.CareerPathId & "_" & setting.SequenceId & "_" & setting.BenefitType & "_" & setting.NoticeType
                        }).ToListAsync()
        Return items
    End Function

    Public Async Function ListDynamicAllowanceSettingAsync(careerPathId As Integer, corpId As Integer) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim items = Await (From setting In db.SettingPaymentNotice
                           Join dynamicAllow In db.会計連動手当
                             On setting.CareerPathId Equals dynamicAllow.キャリアパスId _
                            And setting.SequenceId Equals dynamicAllow.コード
                           Where setting.NoticeType = NoticeType.PromoNotice _
                             And setting.CorpId = corpId _
                             And setting.CareerPathId = careerPathId _
                             And setting.BenefitType = BenefitType.TypeDynamic
                           Select New SettingPaymentNoticeViewModel With {
                            .CorpId = setting.CorpId,
                            .CareerPathId = setting.CareerPathId,
                            .SequenceId = setting.SequenceId,
                            .BenefitType = setting.BenefitType,
                            .NoticeType = setting.NoticeType,
                            .DisplayName = dynamicAllow.連動手当名,
                            .ValueString = setting.CorpId & "_" & setting.CareerPathId & "_" & setting.SequenceId & "_" & setting.BenefitType & "_" & setting.NoticeType
                        }).ToListAsync()
        Return items
    End Function

    Public Async Function ListDefaultSettingAsync(careerPathId As Integer, corpId As Integer, noticeType As String) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim items = Await (From setting In db.SettingPaymentNotice
                           Where setting.NoticeType = noticeType _
                             And setting.CorpId = corpId _
                             And setting.CareerPathId = careerPathId _
                             And setting.BenefitType = BenefitType.TypeDefault
                           Select New SettingPaymentNoticeViewModel With {
                            .CorpId = setting.CorpId,
                            .CareerPathId = setting.CareerPathId,
                            .SequenceId = setting.SequenceId,
                            .BenefitType = setting.BenefitType,
                            .NoticeType = setting.NoticeType,
                            .DisplayName = If(setting.SequenceId = SettingEnum.Stage, "ステージ",
                                           If(setting.SequenceId = SettingEnum.BasicSalary1, "基本給",
                                           If(setting.SequenceId = SettingEnum.BasicSalary2, "評価後基本給",
                                           If(setting.SequenceId = SettingEnum.EvaluatedBasicSalary, "賞与備考", Nothing)))),
                            .ValueString = setting.CorpId & "_" & setting.CareerPathId & "_" & setting.SequenceId & "_" & setting.BenefitType & "_" & setting.NoticeType
                        }).ToListAsync()
        Return items
    End Function

    Public Async Function ListBonusAsync(careerPathId As Integer, listSequenceId As List(Of Integer), corpId As Integer, noticeType As String) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim bonuses = Await (From bonus In db.会計賞与
                             Where bonus.キャリアパスId = careerPathId _
                                 AndAlso Not listSequenceId.Contains(bonus.コード)
                             Order By bonus.コード
                             Select New SettingPaymentNoticeViewModel With {
                            .CorpId = corpId,
                            .CareerPathId = bonus.キャリアパスId,
                            .SequenceId = bonus.コード,
                            .BenefitType = BenefitType.TypeBonus,
                            .NoticeType = noticeType,
                            .DisplayName = bonus.賞与体系名,
                            .ValueString = corpId & "_" & bonus.キャリアパスId & "_" & bonus.コード & "_" & BenefitType.TypeBonus & "_" & noticeType
                        }).ToListAsync()
        Return bonuses
    End Function

    Public Async Function ListStaticAllowancAsync(careerPathId As Integer, listSequenceId As List(Of Integer), corpId As Integer) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim staticAllow = Await (From item In db.会計固定手当
                                 Where item.キャリアパスId = careerPathId _
                                 AndAlso Not listSequenceId.Contains(item.コード)
                                 Order By item.コード
                                 Select New SettingPaymentNoticeViewModel With {
                                .CorpId = corpId,
                                .CareerPathId = item.キャリアパスId,
                                .SequenceId = item.コード,
                                .BenefitType = BenefitType.TypeStatic,
                                .NoticeType = NoticeType.PromoNotice,
                                .DisplayName = item.固定手当名,
                                .ValueString = corpId & "_" & item.キャリアパスId & "_" & item.コード & "_" & BenefitType.TypeStatic & "_" & NoticeType.PromoNotice
                        }).ToListAsync()
        Return staticAllow
    End Function

    Public Async Function ListDynamicAllowancAsync(careerPathId As Integer, listSequenceId As List(Of Integer), corpId As Integer) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim staticAllow = Await (From item In db.会計連動手当
                                 Where item.キャリアパスId = careerPathId _
                                 AndAlso Not listSequenceId.Contains(item.コード)
                                 Order By item.コード
                                 Select New SettingPaymentNoticeViewModel With {
                                .CorpId = corpId,
                                .CareerPathId = item.キャリアパスId,
                                .SequenceId = item.コード,
                                .BenefitType = BenefitType.TypeDynamic,
                                .NoticeType = NoticeType.PromoNotice,
                                .DisplayName = item.連動手当名,
                                .ValueString = corpId & "_" & item.キャリアパスId & "_" & item.コード & "_" & BenefitType.TypeDynamic & "_" & NoticeType.PromoNotice
                        }).ToListAsync()
        Return staticAllow
    End Function

    Public Async Function ListDefaultSelectAsync(careerPathId As Integer, listSequenceId As List(Of Integer), corpId As Integer) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim items As New List(Of SettingPaymentNoticeViewModel) From {
            New SettingPaymentNoticeViewModel With {
                .CorpId = corpId,
                .CareerPathId = careerPathId,
                .SequenceId = SettingEnum.Stage,
                .BenefitType = BenefitType.TypeDefault,
                .NoticeType = NoticeType.PromoNotice,
                .DisplayName = "ステージ",
                .ValueString = corpId & "_" & careerPathId & "_" & SettingEnum.Stage & "_" & BenefitType.TypeDefault & "_" & NoticeType.PromoNotice
                },
            New SettingPaymentNoticeViewModel With {
                .CorpId = corpId,
                .CareerPathId = careerPathId,
                .SequenceId = SettingEnum.BasicSalary1,
                .BenefitType = BenefitType.TypeDefault,
                .NoticeType = NoticeType.PromoNotice,
                .DisplayName = "基本給",
                .ValueString = corpId & "_" & careerPathId & "_" & SettingEnum.BasicSalary1 & "_" & BenefitType.TypeDefault & "_" & NoticeType.PromoNotice
                },
            New SettingPaymentNoticeViewModel With {
                .CorpId = corpId,
                .CareerPathId = careerPathId,
                .SequenceId = SettingEnum.BasicSalary2,
                .BenefitType = BenefitType.TypeDefault,
                .NoticeType = NoticeType.PromoNotice,
                .DisplayName = "評価後基本給",
                .ValueString = corpId & "_" & careerPathId & "_" & SettingEnum.BasicSalary2 & "_" & BenefitType.TypeDefault & "_" & NoticeType.PromoNotice
                }
        }

        Dim filteredItems = items.Where(Function(item) Not listSequenceId.Contains(item.SequenceId)).ToList()

        Return Await Task.FromResult(filteredItems)
    End Function

    Public Async Function ListDefaultSelectSecondAsync(careerPathId As Integer, listSequenceId As List(Of Integer), corpId As Integer) As Task(Of List(Of SettingPaymentNoticeViewModel))
        Dim items As New List(Of SettingPaymentNoticeViewModel) From {
            New SettingPaymentNoticeViewModel With {
                .CorpId = corpId,
                .CareerPathId = careerPathId,
                .SequenceId = SettingEnum.Stage,
                .BenefitType = BenefitType.TypeDefault,
                .NoticeType = NoticeType.BonusNotice,
                .DisplayName = "ステージ",
                .ValueString = corpId & "_" & careerPathId & "_" & SettingEnum.Stage & "_" & BenefitType.TypeDefault & "_" & NoticeType.BonusNotice
                },
            New SettingPaymentNoticeViewModel With {
                .CorpId = corpId,
                .CareerPathId = careerPathId,
                .SequenceId = SettingEnum.EvaluatedBasicSalary,
                .BenefitType = BenefitType.TypeDefault,
                .NoticeType = NoticeType.BonusNotice,
                .DisplayName = "賞与備考",
                .ValueString = corpId & "_" & careerPathId & "_" & SettingEnum.EvaluatedBasicSalary & "_" & BenefitType.TypeDefault & "_" & NoticeType.BonusNotice
                }
        }

        Dim filteredItems = items.Where(Function(item) Not listSequenceId.Contains(item.SequenceId)).ToList()

        Return Await Task.FromResult(filteredItems)
    End Function
End Class