Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class new_feature
        Inherits DbMigration
    
        Public Overrides Sub Up()
            RenameColumn(table := "dbo.キャリアパスステージ会計", name := "賞与Id", newName := "賞与1Id")
            RenameColumn(table := "dbo.年度評価個人設定", name := "賞与Id", newName := "賞与1Id")
            RenameColumn(table := "dbo.会計シミュレーションステージ", name := "賞与Id", newName := "賞与1Id")
            RenameIndex(table := "dbo.キャリアパスステージ会計", name := "IX_賞与Id", newName := "IX_賞与1Id")
            RenameIndex(table := "dbo.年度評価個人設定", name := "IX_賞与Id", newName := "IX_賞与1Id")
            RenameIndex(table := "dbo.会計シミュレーションステージ", name := "IX_賞与Id", newName := "IX_賞与1Id")
            CreateTable(
                "dbo.AnswerNo1Sheet",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SheetEvaluationManagementId = c.Int(nullable := False),
                        .Category = c.String(maxLength := 50),
                        .Experience = c.String(maxLength := 255),
                        .Importance = c.String(maxLength := 255),
                        .NextAction = c.String(maxLength := 255),
                        .StaffNo = c.String(maxLength := 100)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.SheetEvaluationManagements", Function(t) t.SheetEvaluationManagementId, cascadeDelete := True) _
                .Index(Function(t) t.SheetEvaluationManagementId)
            
            CreateTable(
                "dbo.SheetEvaluationManagements",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .対象期間From = c.DateTime(nullable := False),
                        .対象期間To = c.DateTime(nullable := False),
                        .実施予定日 = c.DateTime(nullable := False),
                        .実施時間From = c.DateTime(nullable := False),
                        .実施時間To = c.DateTime(nullable := False),
                        .対象者 = c.String(maxLength := 100),
                        .メンタ一 = c.String(maxLength := 100),
                        .Status = c.Int(nullable := False),
                        .userSEQ = c.String(maxLength := 100),
                        .名 = c.String(maxLength := 100),
                        .実施時間 = c.DateTime(),
                        .CreateDate = c.DateTime(),
                        .UpdateDate = c.DateTime(),
                        .CreateBy = c.String(),
                        .UpdateBy = c.String()
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.AnswerSheets",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SheetEvaluationManagementId = c.Int(nullable := False),
                        .Answer = c.String(maxLength := 1000),
                        .StaffNo = c.String(maxLength := 100),
                        .No = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.SheetEvaluationManagements", Function(t) t.SheetEvaluationManagementId, cascadeDelete := True) _
                .Index(Function(t) t.SheetEvaluationManagementId)
            
            CreateTable(
                "dbo.SettingPlans",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SheetEvaluationManagementId = c.Int(nullable := False),
                        .DateFrom = c.DateTime(),
                        .DateTo = c.DateTime(),
                        .DueDate = c.DateTime(),
                        .PreviousPlan = c.String(maxLength := 1000),
                        .Review = c.String(maxLength := 1000),
                        .NextPlan = c.String(maxLength := 1000),
                        .StaffNo = c.String(maxLength := 1000)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.SheetEvaluationManagements", Function(t) t.SheetEvaluationManagementId, cascadeDelete := True) _
                .Index(Function(t) t.SheetEvaluationManagementId)
            
            CreateTable(
                "dbo.SheetMasters",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SheetEvaluationManagementId = c.Int(nullable := False),
                        .StaffNo = c.String(maxLength := 100),
                        .ImplementDate = c.DateTime(),
                        .DueDate = c.DateTime(nullable := False),
                        .IdealImageAfter6M = c.String(maxLength := 2000),
                        .MemoMeeting = c.String(maxLength := 2000),
                        .StaffMemo = c.String(maxLength := 2000),
                        .TypeSaveId = c.Int(nullable := False),
                        .CreateDate = c.DateTime(),
                        .UpdateDate = c.DateTime(),
                        .CreateBy = c.String(),
                        .UpdateBy = c.String()
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.SheetEvaluationManagements", Function(t) t.SheetEvaluationManagementId, cascadeDelete := True) _
                .Index(Function(t) t.SheetEvaluationManagementId)
            
            CreateTable(
                "dbo.CareerPathDeadlines",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CareerPathId = c.Int(nullable := False),
                        .EvaluatingGoals = c.Int(nullable := False),
                        .Half = c.Int(nullable := False),
                        .StartMonth = c.Int(nullable := False),
                        .EndMonth = c.Int(nullable := False),
                        .TargetDeadline = c.DateTime(),
                        .TargetEvaluationDeadline = c.DateTime(),
                        .CmpCoreEvaluationDeadline = c.DateTime(),
                        .Remind1Week = c.Boolean(nullable := False),
                        .Remind3Day = c.Boolean(nullable := False),
                        .Remind1Day = c.Boolean(nullable := False),
                        .RemindToday = c.Boolean(nullable := False),
                        .NoticeTime = c.Time(nullable := False, precision := 7),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.CareerPathDisplayOrders",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .役割責任 = c.Int(),
                        .理念共感 = c.Int(),
                        .業務 = c.Int(),
                        .求める成果 = c.Int(),
                        .コンピテンシー = c.Int(),
                        .ステージを卒業する状態 = c.Int(),
                        .組織での格付 = c.Int(),
                        .習得標準期間 = c.Int(),
                        .想定年齢 = c.Int(),
                        .プレマネバランス = c.Int(),
                        .年収 = c.Int(),
                        .拡張1 = c.Int(),
                        .拡張2 = c.Int(),
                        .拡張3 = c.Int(),
                        .拡張4 = c.Int(),
                        .拡張5 = c.Int(),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.SettingPaymentNotices",
                Function(c) New With
                    {
                        .CorpId = c.Int(nullable := False),
                        .CareerPathId = c.Int(nullable := False),
                        .SequenceId = c.Int(nullable := False),
                        .BenefitType = c.String(nullable := False, maxLength := 1),
                        .NoticeType = c.String(nullable := False, maxLength := 1),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.CorpId, t.CareerPathId, t.SequenceId, t.BenefitType, t.NoticeType })
            
            CreateTable(
                "dbo.SettingSheetQuestions",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .質問内容 = c.String(nullable := False, maxLength := 1000),
                        .メンタ一 = c.String(maxLength := 100),
                        .No = c.Int(nullable := False),
                        .CorpSEQ = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) New With { t.No, t.CorpSEQ }, unique := True)
            
            CreateTable(
                "dbo.SkillMapBasicSettingDetails",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapBasicSettingId = c.Int(nullable := False),
                        .Order = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapBasicSettingExpansions",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapBasicSettingDetailId = c.Int(nullable := False),
                        .ExpansionTitle = c.String(nullable := False, maxLength := 100),
                        .Content = c.String(maxLength := 800),
                        .Display = c.Boolean(nullable := False),
                        .Order = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapBasicSettings",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CorpId = c.Int(nullable := False),
                        .Name = c.String(maxLength := 100),
                        .削除フラグ = c.Boolean(nullable := False),
                        .更新日時 = c.String(),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapEvaluateDetails",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapEvaluateId = c.Int(nullable := False),
                        .SkillMapSkillId = c.Int(nullable := False),
                        .Score = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapEvaluates",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CorpId = c.Int(nullable := False),
                        .SkillMapId = c.Int(nullable := False),
                        .CareerPathId = c.Int(nullable := False),
                        .EvaluatedId = c.Int(nullable := False),
                        .EvaluatorId = c.Int(nullable := False),
                        .Status = c.Int(nullable := False),
                        .RejectDate = c.DateTime(),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapEvaluationCriteriaDetails",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .EvaluationCriteriaId = c.Int(nullable := False),
                        .Level = c.Int(),
                        .Content = c.String(maxLength := 800),
                        .Score = c.Int(),
                        .Order = c.Int(),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapEvaluationCriterias",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CorpId = c.Int(nullable := False),
                        .Name = c.String(nullable := False, maxLength := 100),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapMajorCategories",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapPreferencesId = c.Int(nullable := False),
                        .Name = c.String(nullable := False, maxLength := 100),
                        .Order = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapMiddleCategories",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapMajorCategoryId = c.Int(nullable := False),
                        .Name = c.String(nullable := False, maxLength := 100),
                        .Order = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapPreferences",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CorpId = c.Int(nullable := False),
                        .Name = c.String(nullable := False, maxLength := 100),
                        .Explanation = c.String(maxLength := 800),
                        .Example = c.String(maxLength := 800),
                        .SkillMapEvaluationCriteriaId = c.Int(),
                        .SkillMapBasicSettingId = c.Int(),
                        .削除フラグ = c.Boolean(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapSettingPermissionViewEvaluates",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CorpId = c.Int(nullable := False),
                        .EmployeeId = c.Int(nullable := False),
                        .OverallAverageScore = c.Boolean(nullable := False),
                        .EvaluateByOther = c.Boolean(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapSettingTheAssessees",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .CorpId = c.Int(nullable := False),
                        .EvaluatorId = c.Int(nullable := False),
                        .EvaluatedId = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapSkills",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapSmallCategoryId = c.Int(nullable := False),
                        .Content = c.String(nullable := False, maxLength := 800),
                        .Order = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.SkillMapSmallCategories",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .SkillMapMiddleCategoryId = c.Int(nullable := False),
                        .Name = c.String(nullable := False, maxLength := 100),
                        .Order = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.TaskManagements",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .UserId = c.String(),
                        .DueDate = c.DateTime(nullable := False),
                        .DueDateFrom = c.DateTime(nullable := False),
                        .DueDateTo = c.DateTime(nullable := False),
                        .Content = c.String(),
                        .Status = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.キャリアパスボーナス計算",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .賞与Id = c.Int(),
                        .評価別で月数を設定 = c.Boolean(nullable := False),
                        .SS = c.Decimal(precision := 18, scale := 2),
                        .S = c.Decimal(precision := 18, scale := 2),
                        .A = c.Decimal(precision := 18, scale := 2),
                        .B = c.Decimal(precision := 18, scale := 2),
                        .C = c.Decimal(precision := 18, scale := 2),
                        .連動手当を含める = c.Boolean(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.キャリアパスId)
            
            AddColumn("dbo.AspNetUsers", "退職年月日", Function(c) c.DateTime())
            AddColumn("dbo.AspNetUsers", "退職理由", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.AspNetUsers", "退職フラグ", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "管理画面", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "キャリアパス閲覧", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "最終評価確認", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "目標", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "コンピテンシー", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "OneOnOne", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "評価結果", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "ステージ", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "進捗管理", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.AspNetUsers", "所定労働時間", Function(c) c.Int())
            AddColumn("dbo.AspNetUsers", "労働日数", Function(c) c.Int())
            AddColumn("dbo.AspNetUsers", "コアバリューシート", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "拡張3表示", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "拡張4表示", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "拡張5表示", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "個人_拡張3表示", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "個人_拡張4表示", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "個人_拡張5表示", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパス", "拡張タイトル3", Function(c) c.String(maxLength := 100))
            AddColumn("dbo.キャリアパス", "拡張タイトル4", Function(c) c.String(maxLength := 100))
            AddColumn("dbo.キャリアパス", "拡張タイトル5", Function(c) c.String(maxLength := 100))
            AddColumn("dbo.キャリアパス", "目標達成を評価フラグ", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.お知らせ管理", "ReadFlg", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.キャリアパスステージ", "拡張3", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.キャリアパスステージ", "拡張4", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.キャリアパスステージ", "拡張5", Function(c) c.String(maxLength := 800))
            AddColumn("dbo.会計給与", "給与の形式", Function(c) c.Int(nullable := False))
            AddColumn("dbo.会計給与", "上がり幅", Function(c) c.Int(nullable := False))
            AddColumn("dbo.会計給与", "MaxRank", Function(c) c.Int(nullable := False))
            AddColumn("dbo.会計固定手当", "FixedAllowanceChecked", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.年度評価個人設定", "賞与2Id", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "賞与3Id", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "賞与4Id", Function(c) c.Int())
            AddColumn("dbo.年度評価個人設定", "賞与5Id", Function(c) c.Int())
            AddColumn("dbo.会社部署", "削除フラグ", Function(c) c.Boolean(nullable := False))
            AddColumn("dbo.会計シミュレーション", "シミュレーション名", Function(c) c.String(maxLength := 40))
            AddColumn("dbo.会計シミュレーションステージ", "賞与2Id", Function(c) c.Int())
            AddColumn("dbo.会計シミュレーションステージ", "賞与3Id", Function(c) c.Int())
            AddColumn("dbo.会計シミュレーションステージ", "賞与4Id", Function(c) c.Int())
            AddColumn("dbo.会計シミュレーションステージ", "賞与5Id", Function(c) c.Int())
            AddColumn("dbo.会計シミュレーションステージ", "所定労働時間", Function(c) c.Int())
            AddColumn("dbo.会計シミュレーションステージ", "労働日数", Function(c) c.Int())
            AlterColumn("dbo.キャリアパス", "キャリアパス名", Function(c) c.String(nullable := False, maxLength := 30))
        End Sub
        
        Public Overrides Sub Down()
            DropForeignKey("dbo.AnswerNo1Sheet", "SheetEvaluationManagementId", "dbo.SheetEvaluationManagements")
            DropForeignKey("dbo.SheetMasters", "SheetEvaluationManagementId", "dbo.SheetEvaluationManagements")
            DropForeignKey("dbo.SettingPlans", "SheetEvaluationManagementId", "dbo.SheetEvaluationManagements")
            DropForeignKey("dbo.AnswerSheets", "SheetEvaluationManagementId", "dbo.SheetEvaluationManagements")
            DropIndex("dbo.SettingSheetQuestions", New String() { "No", "CorpSEQ" })
            DropIndex("dbo.SheetMasters", New String() { "SheetEvaluationManagementId" })
            DropIndex("dbo.SettingPlans", New String() { "SheetEvaluationManagementId" })
            DropIndex("dbo.AnswerSheets", New String() { "SheetEvaluationManagementId" })
            DropIndex("dbo.AnswerNo1Sheet", New String() { "SheetEvaluationManagementId" })
            AlterColumn("dbo.キャリアパス", "キャリアパス名", Function(c) c.String(maxLength := 30))
            DropColumn("dbo.会計シミュレーションステージ", "労働日数")
            DropColumn("dbo.会計シミュレーションステージ", "所定労働時間")
            DropColumn("dbo.会計シミュレーションステージ", "賞与5Id")
            DropColumn("dbo.会計シミュレーションステージ", "賞与4Id")
            DropColumn("dbo.会計シミュレーションステージ", "賞与3Id")
            DropColumn("dbo.会計シミュレーションステージ", "賞与2Id")
            DropColumn("dbo.会計シミュレーション", "シミュレーション名")
            DropColumn("dbo.会社部署", "削除フラグ")
            DropColumn("dbo.年度評価個人設定", "賞与5Id")
            DropColumn("dbo.年度評価個人設定", "賞与4Id")
            DropColumn("dbo.年度評価個人設定", "賞与3Id")
            DropColumn("dbo.年度評価個人設定", "賞与2Id")
            DropColumn("dbo.会計固定手当", "FixedAllowanceChecked")
            DropColumn("dbo.会計給与", "MaxRank")
            DropColumn("dbo.会計給与", "上がり幅")
            DropColumn("dbo.会計給与", "給与の形式")
            DropColumn("dbo.キャリアパスステージ", "拡張5")
            DropColumn("dbo.キャリアパスステージ", "拡張4")
            DropColumn("dbo.キャリアパスステージ", "拡張3")
            DropColumn("dbo.お知らせ管理", "ReadFlg")
            DropColumn("dbo.キャリアパス", "目標達成を評価フラグ")
            DropColumn("dbo.キャリアパス", "拡張タイトル5")
            DropColumn("dbo.キャリアパス", "拡張タイトル4")
            DropColumn("dbo.キャリアパス", "拡張タイトル3")
            DropColumn("dbo.キャリアパス", "個人_拡張5表示")
            DropColumn("dbo.キャリアパス", "個人_拡張4表示")
            DropColumn("dbo.キャリアパス", "個人_拡張3表示")
            DropColumn("dbo.キャリアパス", "拡張5表示")
            DropColumn("dbo.キャリアパス", "拡張4表示")
            DropColumn("dbo.キャリアパス", "拡張3表示")
            DropColumn("dbo.AspNetUsers", "コアバリューシート")
            DropColumn("dbo.AspNetUsers", "労働日数")
            DropColumn("dbo.AspNetUsers", "所定労働時間")
            DropColumn("dbo.AspNetUsers", "進捗管理")
            DropColumn("dbo.AspNetUsers", "ステージ")
            DropColumn("dbo.AspNetUsers", "評価結果")
            DropColumn("dbo.AspNetUsers", "OneOnOne")
            DropColumn("dbo.AspNetUsers", "コンピテンシー")
            DropColumn("dbo.AspNetUsers", "目標")
            DropColumn("dbo.AspNetUsers", "最終評価確認")
            DropColumn("dbo.AspNetUsers", "キャリアパス閲覧")
            DropColumn("dbo.AspNetUsers", "管理画面")
            DropColumn("dbo.AspNetUsers", "退職フラグ")
            DropColumn("dbo.AspNetUsers", "退職理由")
            DropColumn("dbo.AspNetUsers", "退職年月日")
            DropTable("dbo.キャリアパスボーナス計算")
            DropTable("dbo.TaskManagements")
            DropTable("dbo.SkillMapSmallCategories")
            DropTable("dbo.SkillMapSkills")
            DropTable("dbo.SkillMapSettingTheAssessees")
            DropTable("dbo.SkillMapSettingPermissionViewEvaluates")
            DropTable("dbo.SkillMapPreferences")
            DropTable("dbo.SkillMapMiddleCategories")
            DropTable("dbo.SkillMapMajorCategories")
            DropTable("dbo.SkillMapEvaluationCriterias")
            DropTable("dbo.SkillMapEvaluationCriteriaDetails")
            DropTable("dbo.SkillMapEvaluates")
            DropTable("dbo.SkillMapEvaluateDetails")
            DropTable("dbo.SkillMapBasicSettings")
            DropTable("dbo.SkillMapBasicSettingExpansions")
            DropTable("dbo.SkillMapBasicSettingDetails")
            DropTable("dbo.SettingSheetQuestions")
            DropTable("dbo.SettingPaymentNotices")
            DropTable("dbo.CareerPathDisplayOrders")
            DropTable("dbo.CareerPathDeadlines")
            DropTable("dbo.SheetMasters")
            DropTable("dbo.SettingPlans")
            DropTable("dbo.AnswerSheets")
            DropTable("dbo.SheetEvaluationManagements")
            DropTable("dbo.AnswerNo1Sheet")
            RenameIndex(table := "dbo.会計シミュレーションステージ", name := "IX_賞与1Id", newName := "IX_賞与Id")
            RenameIndex(table := "dbo.年度評価個人設定", name := "IX_賞与1Id", newName := "IX_賞与Id")
            RenameIndex(table := "dbo.キャリアパスステージ会計", name := "IX_賞与1Id", newName := "IX_賞与Id")
            RenameColumn(table := "dbo.会計シミュレーションステージ", name := "賞与1Id", newName := "賞与Id")
            RenameColumn(table := "dbo.年度評価個人設定", name := "賞与1Id", newName := "賞与Id")
            RenameColumn(table := "dbo.キャリアパスステージ会計", name := "賞与1Id", newName := "賞与Id")
        End Sub
    End Class
End Namespace
