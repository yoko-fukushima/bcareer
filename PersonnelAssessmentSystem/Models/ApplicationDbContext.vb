Imports System.Data.Entity
Imports Microsoft.AspNet.Identity.EntityFramework
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Threading.Tasks

Public Class ApplicationDbContext
    Inherits IdentityDbContext(Of ApplicationUser, CustomeRole, Integer, CustomUserLogin, CustomUserRole, CustomUserClaim)
    Public Sub New()
        MyBase.New("DefaultConnection")
    End Sub

    Public Shared Function Create() As ApplicationDbContext
        Return New ApplicationDbContext()
    End Function

    Public Overridable Property お知らせ管理 As DbSet(Of お知らせ管理)

    Public Overridable Property キャリアパス As DbSet(Of キャリアパス)
    Public Overridable Property キャリアパスステージ As DbSet(Of キャリアパスステージ)
    Public Overridable Property キャリアパスステージコンピテンシー As DbSet(Of キャリアパスステージコンピテンシー)
    Public Overridable Property キャリアパスステージ会計 As DbSet(Of キャリアパスステージ会計)

    Public Overridable Property グレード目標上期 As DbSet(Of グレード目標上期)
    Public Overridable Property グレード目標下期 As DbSet(Of グレード目標下期)
    Public Overridable Property グレードコンピテンシー As DbSet(Of グレードコンピテンシー)
    Public Overridable Property グレードコアバリュー As DbSet(Of グレードコアバリュー)

    Public Overridable Property 評価グレード目標上期 As DbSet(Of 評価グレード目標上期)
    Public Overridable Property 評価グレード目標下期 As DbSet(Of 評価グレード目標下期)
    Public Overridable Property 評価グレードコンピテンシー As DbSet(Of 評価グレードコンピテンシー)
    Public Overridable Property 評価グレードコンピテンシートータル As DbSet(Of 評価グレードコンピテンシートータル)
    Public Overridable Property 評価グレードコアバリュー As DbSet(Of 評価グレードコアバリュー)
    Public Overridable Property 評価グレード総合 As DbSet(Of 評価グレード総合)
    Public Overridable Property 評価グレード総合ステージ As DbSet(Of 評価グレード総合ステージ)

    Public Overridable Property コアバリュー評価 As DbSet(Of コアバリュー評価)
    Public Overridable Property コアバリュー評価詳細 As DbSet(Of コアバリュー評価詳細)
    Public Overridable Property コアバリュー最終評価詳細 As DbSet(Of コアバリュー最終評価詳細)
    Public Overridable Property コアバリュー360評価者 As DbSet(Of コアバリュー360評価者)
    Public Overridable Property コアバリュー目標 As DbSet(Of コアバリュー目標)
    Public Overridable Property コアバリュー目標詳細 As DbSet(Of コアバリュー目標詳細)

    Public Overridable Property コンピテンシー As DbSet(Of コンピテンシー)
    Public Overridable Property コンピテンシー会社 As DbSet(Of コンピテンシー会社)

    Public Overridable Property コンピテンシー目標評価 As DbSet(Of コンピテンシー目標評価)
    Public Overridable Property コンピテンシー目標評価管理 As DbSet(Of コンピテンシー目標評価管理)

    Public Overridable Property メール登録管理 As DbSet(Of メール登録管理)

    Public Overridable Property 会計シミュレーション As DbSet(Of 会計シミュレーション)
    Public Overridable Property 会計シミュレーションステージ As DbSet(Of 会計シミュレーションステージ)
    Public Overridable Property 会計給与 As DbSet(Of 会計給与)
    Public Overridable Property 会計給与ステージ As DbSet(Of 会計給与ステージ)
    Public Overridable Property 会計賞与 As DbSet(Of 会計賞与)
    Public Overridable Property 会計賞与ステージ As DbSet(Of 会計賞与ステージ)
    Public Overridable Property 会計賞与ステージ係数 As DbSet(Of 会計賞与ステージ係数)
    Public Overridable Property 会計固定手当 As DbSet(Of 会計固定手当)
    Public Overridable Property 会計連動手当 As DbSet(Of 会計連動手当)

    Public Overridable Property 会社 As DbSet(Of 会社)
    Public Overridable Property 会社部署 As DbSet(Of 会社部署)
    Public Overridable Property 会社役職 As DbSet(Of 会社役職)
    Public Overridable Property 住所 As DbSet(Of 住所)

    Public Overridable Property 年度総合評価 As DbSet(Of 年度総合評価)
    Public Overridable Property 年度評価個人進捗 As DbSet(Of 年度評価個人進捗)
    Public Overridable Property 年度評価個人設定 As DbSet(Of 年度評価個人設定)

    Public Overridable Property 目標評価 As DbSet(Of 目標評価)
    Public Overridable Property 目標評価管理 As DbSet(Of 目標評価管理)
    Public Overridable Property 目標評価達成基準 As DbSet(Of 目標評価達成基準)
    Public Overridable Property AnswerNo1Sheets As DbSet(Of AnswerNo1Sheet)
    Public Overridable Property AnswerSheets As DbSet(Of AnswerSheet)
    Public Overridable Property キャリアパスボーナス計算 As DbSet(Of キャリアパスボーナス計算)
    Public Overridable Property CareerPathDeadline As DbSet(Of CareerPathDeadline)
    Public Overridable Property CareerPathDisplayOrder As DbSet(Of CareerPathDisplayOrder)
    Public Overridable Property SettingPaymentNotice As DbSet(Of SettingPaymentNotice)
    Public Overridable Property SettingPlans As DbSet(Of SettingPlan)
    Public Overridable Property SettingSheetQuestion As DbSet(Of SettingSheetQuestion)
    Public Overridable Property SheetEvaluationManagements As DbSet(Of SheetEvaluationManagement)
    Public Overridable Property SheetMasters As DbSet(Of SheetMaster)
    Public Overridable Property SkillMapBasicSettings As DbSet(Of SkillMapBasicSetting)
    Public Overridable Property SkillMapBasicSettingDetails As DbSet(Of SkillMapBasicSettingDetail)
    Public Overridable Property SkillMapBasicSettingExpansions As DbSet(Of SkillMapBasicSettingExpansion)
    Public Overridable Property SkillMapEvaluates As DbSet(Of SkillMapEvaluate)
    Public Overridable Property SkillMapEvaluateDetails As DbSet(Of SkillMapEvaluateDetail)
    Public Overridable Property SkillMapEvaluationCriterias As DbSet(Of SkillMapEvaluationCriteria)
    Public Overridable Property SkillMapEvaluationCriteriaDetails As DbSet(Of SkillMapEvaluationCriteriaDetail)
    Public Overridable Property SkillMapMajorCategorys As DbSet(Of SkillMapMajorCategory)
    Public Overridable Property SkillMapMiddleCategorys As DbSet(Of SkillMapMiddleCategory)
    Public Overridable Property SkillMapSmallCategorys As DbSet(Of SkillMapSmallCategory)
    Public Overridable Property SkillMapSkills As DbSet(Of SkillMapSkill)
    Public Overridable Property SkillMapPreferences As DbSet(Of SkillMapPreferences)
    Public Overridable Property SkillMapSettingPermissionViewEvaluates As DbSet(Of SkillMapSettingPermissionViewEvaluate)
    Public Overridable Property SkillMapSettingTheAssessees As DbSet(Of SkillMapSettingTheAssessee)
    Public Overridable Property TaskManagements As DbSet(Of TaskManagement)

    Protected Overrides Sub OnModelCreating(ByVal modelBuilder As DbModelBuilder)
        MyBase.OnModelCreating(modelBuilder)

        modelBuilder.Entity(Of AnswerNo1Sheet)().
            HasRequired(Function(a) a.SheetEvaluationManagement).
            WithMany(Function(e) e.AnswerNo1Sheets).
            HasForeignKey(Function(a) a.SheetEvaluationManagementId).
            WillCascadeOnDelete(True)

        modelBuilder.Entity(Of SettingPlan)().
            HasRequired(Function(p) p.SheetEvaluationManagement).
            WithMany(Function(e) e.SettingPlans).
            HasForeignKey(Function(p) p.SheetEvaluationManagementId).
            WillCascadeOnDelete(True)
        modelBuilder.Entity(Of AnswerSheet)().
            HasRequired(Function(p) p.SheetEvaluationManagement).
            WithMany(Function(e) e.AnswerSheets).
            HasForeignKey(Function(p) p.SheetEvaluationManagementId).
            WillCascadeOnDelete(True)
        modelBuilder.Entity(Of SheetMaster)().
            HasRequired(Function(p) p.SheetEvaluationManagement).
            WithMany(Function(e) e.SheetMasters).
            HasForeignKey(Function(p) p.SheetEvaluationManagementId).
            WillCascadeOnDelete(True)
        ' 賞与ステージ
        modelBuilder.Entity(Of 会計賞与ステージ係数)() _
            .Property(Function(e) e.係数) _
            .HasPrecision(5, 2)

        ' キャリアパス
        modelBuilder.Entity(Of キャリアパス)() _
            .Property(Function(e) e.賞与支払い月数) _
            .HasPrecision(18, 2)

        ' 会計シミュレーション
        modelBuilder.Entity(Of 会計シミュレーション)() _
            .Property(Function(e) e.賞与支払い月数) _
            .HasPrecision(18, 2)


        ' 会計連動手当
        modelBuilder.Entity(Of 会計連動手当)() _
            .Property(Function(e) e.割増率) _
            .HasPrecision(18, 2)


        modelBuilder.Entity(Of 会計連動手当)() _
            .Property(Function(e) e.割増率2) _
            .HasPrecision(18, 2)

        modelBuilder.Entity(Of SkillMapEvaluationCriteria)() _
            .Property(Function(e) e.Name) _
            .IsRequired()


    End Sub
End Class
