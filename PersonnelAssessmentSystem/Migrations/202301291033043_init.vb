Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class init
        Inherits DbMigration
    
        Public Overrides Sub Up()
            CreateTable(
                "dbo.AspNetRoles",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .Name = c.String(nullable := False, maxLength := 256)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) t.Name, unique := True, name := "RoleNameIndex")
            
            CreateTable(
                "dbo.AspNetUserRoles",
                Function(c) New With
                    {
                        .UserId = c.Int(nullable := False),
                        .RoleId = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.UserId, t.RoleId }) _
                .ForeignKey("dbo.AspNetRoles", Function(t) t.RoleId, cascadeDelete := True) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.UserId, cascadeDelete := True) _
                .Index(Function(t) t.UserId) _
                .Index(Function(t) t.RoleId)
            
            CreateTable(
                "dbo.AspNetUsers",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .認証キー = c.String(),
                        .会社社員番号 = c.String(maxLength := 10),
                        .姓 = c.String(maxLength := 20),
                        .名 = c.String(maxLength := 20),
                        .姓カナ = c.String(maxLength := 20),
                        .名カナ = c.String(maxLength := 20),
                        .性別 = c.Int(nullable := False),
                        .生年月日 = c.DateTime(nullable := False),
                        .入社年月日 = c.DateTime(nullable := False),
                        .現在キャリアパスId = c.Int(),
                        .評価キャリアパスId = c.Int(),
                        .メール受信区分 = c.Int(nullable := False),
                        .管理者SEQ = c.Int(),
                        .仮登録日時 = c.DateTime(),
                        .本登録日時 = c.DateTime(),
                        .初回ログイン日時 = c.DateTime(),
                        .最終ログイン日時 = c.DateTime(),
                        .ログイン回数 = c.Int(nullable := False),
                        .削除フラグ = c.Boolean(nullable := False),
                        .削除者 = c.String(maxLength := 20),
                        .削除日時 = c.DateTime(),
                        .更新者Id = c.Int(),
                        .更新日時 = c.DateTime(),
                        .Email = c.String(maxLength := 256),
                        .EmailConfirmed = c.Boolean(nullable := False),
                        .PasswordHash = c.String(),
                        .SecurityStamp = c.String(),
                        .PhoneNumber = c.String(),
                        .PhoneNumberConfirmed = c.Boolean(nullable := False),
                        .TwoFactorEnabled = c.Boolean(nullable := False),
                        .LockoutEndDateUtc = c.DateTime(),
                        .LockoutEnabled = c.Boolean(nullable := False),
                        .AccessFailedCount = c.Int(nullable := False),
                        .UserName = c.String(nullable := False, maxLength := 256)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.現在キャリアパスId) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.評価キャリアパスId) _
                .Index(Function(t) t.現在キャリアパスId) _
                .Index(Function(t) t.評価キャリアパスId) _
                .Index(Function(t) t.UserName, unique := True, name := "UserNameIndex")
            
            CreateTable(
                "dbo.AspNetUserClaims",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .UserId = c.Int(nullable := False),
                        .ClaimType = c.String(),
                        .ClaimValue = c.String()
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.UserId, cascadeDelete := True) _
                .Index(Function(t) t.UserId)
            
            CreateTable(
                "dbo.AspNetUserLogins",
                Function(c) New With
                    {
                        .LoginProvider = c.String(nullable := False, maxLength := 128),
                        .ProviderKey = c.String(nullable := False, maxLength := 128),
                        .UserId = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.LoginProvider, t.ProviderKey, t.UserId }) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.UserId, cascadeDelete := True) _
                .Index(Function(t) t.UserId)
            
            CreateTable(
                "dbo.キャリアパス",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .年度 = c.Int(nullable := False),
                        .評価回数 = c.Int(nullable := False),
                        .コード = c.Int(nullable := False),
                        .キャリアパス名 = c.String(maxLength := 30),
                        .ステージ数 = c.Int(nullable := False),
                        .ステージ名表示 = c.Boolean(nullable := False),
                        .役割_責任表示 = c.Boolean(nullable := False),
                        .理念共感表示 = c.Boolean(nullable := False),
                        .求める成果表示 = c.Boolean(nullable := False),
                        .業務表示 = c.Boolean(nullable := False),
                        .想定年齢表示 = c.Boolean(nullable := False),
                        .組織での格付表示 = c.Boolean(nullable := False),
                        .期間表示 = c.Boolean(nullable := False),
                        .年収レンジ表示 = c.Boolean(nullable := False),
                        .プレマネ比表示 = c.Boolean(nullable := False),
                        .ステージを卒業する状態表示 = c.Boolean(nullable := False),
                        .コンピテンシー表示 = c.Boolean(nullable := False),
                        .拡張1表示 = c.Boolean(nullable := False),
                        .拡張2表示 = c.Boolean(nullable := False),
                        .個人_ステージ名表示 = c.Boolean(nullable := False),
                        .個人_役割_責任表示 = c.Boolean(nullable := False),
                        .個人_理念共感表示 = c.Boolean(nullable := False),
                        .個人_求める成果表示 = c.Boolean(nullable := False),
                        .個人_業務表示 = c.Boolean(nullable := False),
                        .個人_想定年齢表示 = c.Boolean(nullable := False),
                        .個人_組織での格付表示 = c.Boolean(nullable := False),
                        .個人_期間表示 = c.Boolean(nullable := False),
                        .個人_年収レンジ表示 = c.Boolean(nullable := False),
                        .個人_プレマネ比表示 = c.Boolean(nullable := False),
                        .個人_ステージを卒業する状態表示 = c.Boolean(nullable := False),
                        .個人_コンピテンシー表示 = c.Boolean(nullable := False),
                        .個人_拡張1表示 = c.Boolean(nullable := False),
                        .個人_拡張2表示 = c.Boolean(nullable := False),
                        .拡張タイトル1 = c.String(maxLength := 100),
                        .拡張タイトル2 = c.String(maxLength := 100),
                        .コンピテンシー評価フラグ = c.Boolean(nullable := False),
                        .コアバリュー評価フラグ = c.Boolean(nullable := False),
                        .目標管理評価回数 = c.Int(nullable := False),
                        .賞与支払い方法 = c.Int(nullable := False),
                        .賞与支払い月数 = c.Int(nullable := False),
                        .賞与上期支払 = c.Boolean(nullable := False),
                        .賞与下期支払 = c.Boolean(nullable := False),
                        .賞与月数1回目支払 = c.Boolean(nullable := False),
                        .賞与月数2回目支払 = c.Boolean(nullable := False),
                        .賞与1支給メモ = c.String(maxLength := 30),
                        .賞与2支給メモ = c.String(maxLength := 30),
                        .評価回数設定 = c.Int(nullable := False),
                        .上期開始月_1回目 = c.Int(nullable := False),
                        .上期開始月_2回目 = c.Int(nullable := False),
                        .下期開始月_1回目 = c.Int(nullable := False),
                        .下期開始月_2回目 = c.Int(nullable := False),
                        .目標上期グレード数 = c.Int(nullable := False),
                        .目標下期グレード数 = c.Int(nullable := False),
                        .コンピテンシーグレード数 = c.Int(nullable := False),
                        .コアバリューグレード数 = c.Int(nullable := False),
                        .目標評価グレード数 = c.Int(nullable := False),
                        .コンピテンシー評価グレード数 = c.Int(nullable := False),
                        .コンピテンシートータル評価グレード数 = c.Int(nullable := False),
                        .コアバリュー評価グレード数 = c.Int(nullable := False),
                        .総合評価グレード数 = c.Int(nullable := False),
                        .コアバリュー設定 = c.Int(nullable := False),
                        .固定評価人数 = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) New With { t.事業所SEQ, t.年度, t.評価回数, t.コード }, unique := True, name := "IX_CareerPath")
            
            CreateTable(
                "dbo.お知らせ管理",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .年度 = c.Int(nullable := False),
                        .お知らせ日時 = c.DateTime(nullable := False),
                        .通知対象ユーザーSEQ = c.Int(),
                        .通知作成ユーザーSEQ = c.Int(),
                        .評価対象ユーザーSEQ = c.Int(),
                        .一次評価者SEQ = c.Int(),
                        .二次評価者SEQ = c.Int(),
                        .確認済みフラグ = c.Boolean(nullable := False),
                        .手続き種別 = c.String(),
                        .コメント = c.String(maxLength := 800),
                        .CareerPathId = c.Int(),
                        .進捗コード = c.Int(nullable := False),
                        .AssessmentEmployeeId = c.Int(),
                        .Half = c.Int()
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.キャリアパスステージ",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .ステージ名 = c.String(maxLength := 60),
                        .ステージタイトル = c.String(maxLength := 15),
                        .役割_責任 = c.String(maxLength := 800),
                        .理念共感 = c.String(maxLength := 400),
                        .求める成果 = c.String(maxLength := 400),
                        .業務 = c.String(maxLength := 800),
                        .想定年齢下限 = c.String(maxLength := 10),
                        .想定年齢上限 = c.String(maxLength := 10),
                        .役職Id = c.Int(),
                        .期間下限 = c.String(maxLength := 10),
                        .期間上限 = c.String(maxLength := 10),
                        .年収レンジ下限 = c.String(maxLength := 10),
                        .年収レンジ上限 = c.String(maxLength := 10),
                        .年収備考 = c.String(maxLength := 60),
                        .プレマネ比_プレ = c.Int(nullable := False),
                        .プレマネ比_マネ = c.Int(nullable := False),
                        .ステージを卒業する状態 = c.String(maxLength := 400),
                        .拡張1 = c.String(maxLength := 800),
                        .拡張2 = c.String(maxLength := 800),
                        .個人目標_上期_ウェイト = c.Int(nullable := False),
                        .個人目標_下期_ウェイト = c.Int(nullable := False),
                        .コンピテンシー_ウェイト = c.Int(nullable := False),
                        .コアバリュー_ウェイト = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.ステージコード }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .ForeignKey("dbo.会社役職", Function(t) t.役職Id) _
                .Index(Function(t) t.キャリアパスId) _
                .Index(Function(t) t.役職Id)
            
            CreateTable(
                "dbo.会社役職",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .役職コード = c.Int(nullable := False),
                        .役職名称 = c.String(maxLength := 40),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) New With { t.事業所SEQ, t.役職コード }, unique := True, name := "IX_Position")
            
            CreateTable(
                "dbo.キャリアパスステージコンピテンシー",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .コンピテンシーNo = c.Int(nullable := False),
                        .コンピテンシー項目Id = c.Int()
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.ステージコード, t.コンピテンシーNo }) _
                .ForeignKey("dbo.キャリアパスステージ", Function(t) New With { t.キャリアパスId, t.ステージコード }, cascadeDelete := True) _
                .ForeignKey("dbo.コンピテンシー会社", Function(t) t.コンピテンシー項目Id) _
                .Index(Function(t) New With { t.キャリアパスId, t.ステージコード }) _
                .Index(Function(t) t.コンピテンシー項目Id)
            
            CreateTable(
                "dbo.コンピテンシー会社",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .年度 = c.Int(nullable := False),
                        .評価回数 = c.Int(nullable := False),
                        .コンピテンシーコード = c.Int(nullable := False),
                        .コンピテンシー項目名 = c.String(maxLength := 56),
                        .コンピテンシー定義 = c.String(maxLength := 600),
                        .理想的な行動1 = c.String(maxLength := 400),
                        .理想的な行動2 = c.String(maxLength := 400),
                        .理想的な行動3 = c.String(maxLength := 400),
                        .理想的な行動4 = c.String(maxLength := 400),
                        .理想的な行動5 = c.String(maxLength := 400),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) New With { t.事業所SEQ, t.年度, t.評価回数, t.コンピテンシーコード }, unique := True, name := "IX_CompetencyCompany")
            
            CreateTable(
                "dbo.キャリアパスステージ会計",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .コンピテンシーNo = c.Int(nullable := False),
                        .給与Id = c.Int(),
                        .賞与Id = c.Int(),
                        .連動手当適用 = c.Boolean(nullable := False),
                        .連動手当Id = c.Int(),
                        .固定手当1Id = c.Int(),
                        .固定手当2Id = c.Int(),
                        .固定手当3Id = c.Int(),
                        .固定手当4Id = c.Int(),
                        .固定手当5Id = c.Int()
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.ステージコード, t.コンピテンシーNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .ForeignKey("dbo.会計給与", Function(t) t.給与Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当1Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当2Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当3Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当4Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当5Id) _
                .ForeignKey("dbo.会計賞与", Function(t) t.賞与Id) _
                .ForeignKey("dbo.会計連動手当", Function(t) t.連動手当Id) _
                .Index(Function(t) t.キャリアパスId) _
                .Index(Function(t) t.給与Id) _
                .Index(Function(t) t.賞与Id) _
                .Index(Function(t) t.連動手当Id) _
                .Index(Function(t) t.固定手当1Id) _
                .Index(Function(t) t.固定手当2Id) _
                .Index(Function(t) t.固定手当3Id) _
                .Index(Function(t) t.固定手当4Id) _
                .Index(Function(t) t.固定手当5Id)
            
            CreateTable(
                "dbo.会計給与",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .キャリアパスId = c.Int(nullable := False),
                        .コード = c.Int(nullable := False),
                        .給与体系名 = c.String(maxLength := 40),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) New With { t.キャリアパスId, t.コード }, unique := True, name := "IX_Salary")
            
            CreateTable(
                "dbo.会計固定手当",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .キャリアパスId = c.Int(nullable := False),
                        .コード = c.Int(nullable := False),
                        .固定手当名 = c.String(maxLength := 40),
                        .手当金額 = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) New With { t.キャリアパスId, t.コード }, unique := True, name := "IX_StaticAllowance")
            
            CreateTable(
                "dbo.会計賞与",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .キャリアパスId = c.Int(nullable := False),
                        .コード = c.Int(nullable := False),
                        .賞与体系名 = c.String(maxLength := 40),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) New With { t.キャリアパスId, t.コード }, unique := True, name := "IX_Bonus")
            
            CreateTable(
                "dbo.会計連動手当",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .キャリアパスId = c.Int(nullable := False),
                        .コード = c.Int(nullable := False),
                        .連動手当名 = c.String(maxLength := 40),
                        .労働基準時間 = c.Int(nullable := False),
                        .時間外労働時間 = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) New With { t.キャリアパスId, t.コード }, unique := True, name := "IX_DynamicAllowance")
            
            CreateTable(
                "dbo.グレードコアバリュー",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.グレードコンピテンシー",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.グレード目標下期",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.グレード目標上期",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.コアバリュー360評価者",
                Function(c) New With
                    {
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .評価者SEQ = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.年度評価個人設定Id, t.評価者SEQ }) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id, cascadeDelete := True) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.評価者SEQ, cascadeDelete := True) _
                .Index(Function(t) t.年度評価個人設定Id) _
                .Index(Function(t) t.評価者SEQ)
            
            CreateTable(
                "dbo.年度評価個人設定",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .キャリアパスId = c.Int(nullable := False),
                        .評価対象者SEQ = c.Int(nullable := False),
                        .事業所SEQ = c.Int(nullable := False),
                        .部署Id = c.Int(),
                        .役職Id = c.Int(),
                        .期初ステージ = c.Int(),
                        .期初ランク = c.Int(),
                        .給与Id = c.Int(),
                        .賞与Id = c.Int(),
                        .連動手当適用 = c.Boolean(nullable := False),
                        .連動手当Id = c.Int(),
                        .固定手当1Id = c.Int(),
                        .固定手当2Id = c.Int(),
                        .固定手当3Id = c.Int(),
                        .固定手当4Id = c.Int(),
                        .固定手当5Id = c.Int(),
                        .一次評価者SEQ = c.Int(),
                        .二次評価者SEQ = c.Int(),
                        .コアバリュー評価者1SEQ = c.Int(),
                        .コアバリュー評価者2SEQ = c.Int(),
                        .コアバリュー評価者3SEQ = c.Int(),
                        .コアバリュー評価者4SEQ = c.Int(),
                        .コアバリュー評価者5SEQ = c.Int(),
                        .評価必要フラグ = c.Boolean(nullable := False),
                        .総合評価コメント = c.String(maxLength := 400),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.コアバリュー評価者1SEQ) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.コアバリュー評価者2SEQ) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.コアバリュー評価者3SEQ) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.コアバリュー評価者4SEQ) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.コアバリュー評価者5SEQ) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.一次評価者SEQ) _
                .ForeignKey("dbo.会計給与", Function(t) t.給与Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当1Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当2Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当3Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当4Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当5Id) _
                .ForeignKey("dbo.会計賞与", Function(t) t.賞与Id) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.二次評価者SEQ) _
                .ForeignKey("dbo.会社部署", Function(t) t.部署Id) _
                .ForeignKey("dbo.会社役職", Function(t) t.役職Id) _
                .ForeignKey("dbo.会計連動手当", Function(t) t.連動手当Id) _
                .Index(Function(t) New With { t.キャリアパスId, t.評価対象者SEQ }, unique := True, name := "IX_AnnualEvaluation") _
                .Index(Function(t) t.部署Id) _
                .Index(Function(t) t.役職Id) _
                .Index(Function(t) t.給与Id) _
                .Index(Function(t) t.賞与Id) _
                .Index(Function(t) t.連動手当Id) _
                .Index(Function(t) t.固定手当1Id) _
                .Index(Function(t) t.固定手当2Id) _
                .Index(Function(t) t.固定手当3Id) _
                .Index(Function(t) t.固定手当4Id) _
                .Index(Function(t) t.固定手当5Id) _
                .Index(Function(t) t.一次評価者SEQ) _
                .Index(Function(t) t.二次評価者SEQ) _
                .Index(Function(t) t.コアバリュー評価者1SEQ) _
                .Index(Function(t) t.コアバリュー評価者2SEQ) _
                .Index(Function(t) t.コアバリュー評価者3SEQ) _
                .Index(Function(t) t.コアバリュー評価者4SEQ) _
                .Index(Function(t) t.コアバリュー評価者5SEQ)
            
            CreateTable(
                "dbo.会社部署",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .部署コード = c.Int(nullable := False),
                        .部署名称 = c.String(maxLength := 40),
                        .部署レベル = c.String(maxLength := 2),
                        .親部署Id = c.Int(),
                        .所属長1SEQ = c.Int(),
                        .所属長2SEQ = c.Int(),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.会社部署", Function(t) t.親部署Id) _
                .Index(Function(t) New With { t.事業所SEQ, t.部署コード }, unique := True, name := "IX_Section") _
                .Index(Function(t) t.親部署Id)
            
            CreateTable(
                "dbo.コアバリュー評価",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .評価者SEQ = c.Int(nullable := False),
                        .評価済み = c.Boolean(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id, cascadeDelete := True) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.評価者SEQ, cascadeDelete := True) _
                .Index(Function(t) New With { t.年度評価個人設定Id, t.評価者SEQ }, unique := True, name := "IX_CoreValueEvaluation")
            
            CreateTable(
                "dbo.コアバリュー評価詳細",
                Function(c) New With
                    {
                        .コアバリュー評価Id = c.Int(nullable := False),
                        .コアバリューNo = c.Int(nullable := False),
                        .評価 = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.コアバリュー評価Id, t.コアバリューNo }) _
                .ForeignKey("dbo.コアバリュー評価", Function(t) t.コアバリュー評価Id, cascadeDelete := True) _
                .Index(Function(t) t.コアバリュー評価Id)
            
            CreateTable(
                "dbo.コアバリュー目標",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .事業所SEQ = c.Int(nullable := False),
                        .年度 = c.Int(nullable := False),
                        .評価回数 = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) New With { t.事業所SEQ, t.年度, t.評価回数 }, unique := True, name := "IX_CoreValueGoal")
            
            CreateTable(
                "dbo.コアバリュー目標詳細",
                Function(c) New With
                    {
                        .コアバリュー目標Id = c.Int(nullable := False),
                        .コアバリューNo = c.Int(nullable := False),
                        .タイトル = c.String(maxLength := 100),
                        .説明 = c.String(maxLength := 1000)
                    }) _
                .PrimaryKey(Function(t) New With { t.コアバリュー目標Id, t.コアバリューNo }) _
                .ForeignKey("dbo.コアバリュー目標", Function(t) t.コアバリュー目標Id, cascadeDelete := True) _
                .Index(Function(t) t.コアバリュー目標Id)
            
            CreateTable(
                "dbo.コンピテンシー",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .コンピテンシーコード = c.Int(nullable := False),
                        .コンピテンシー項目名 = c.String(maxLength := 56),
                        .コンピテンシー定義 = c.String(maxLength := 600),
                        .理想的な行動1 = c.String(maxLength := 400),
                        .理想的な行動2 = c.String(maxLength := 400),
                        .理想的な行動3 = c.String(maxLength := 400),
                        .理想的な行動4 = c.String(maxLength := 400),
                        .理想的な行動5 = c.String(maxLength := 400),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) t.コンピテンシーコード, unique := True, name := "IX_Competency")
            
            CreateTable(
                "dbo.コンピテンシー目標評価",
                Function(c) New With
                    {
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .No = c.Int(nullable := False),
                        .コンピテンシー会社Id = c.Int(),
                        .目標 = c.String(maxLength := 600),
                        .目標コメント = c.String(maxLength := 600),
                        .評価対象者評価グレード01 = c.Int(nullable := False),
                        .評価対象者評価グレード02 = c.Int(nullable := False),
                        .評価対象者評価グレード03 = c.Int(nullable := False),
                        .評価対象者評価グレード04 = c.Int(nullable := False),
                        .評価対象者評価グレード05 = c.Int(nullable := False),
                        .一次評価者評価グレード01 = c.Int(nullable := False),
                        .一次評価者評価グレード02 = c.Int(nullable := False),
                        .一次評価者評価グレード03 = c.Int(nullable := False),
                        .一次評価者評価グレード04 = c.Int(nullable := False),
                        .一次評価者評価グレード05 = c.Int(nullable := False),
                        .二次評価者評価グレード01 = c.Int(nullable := False),
                        .二次評価者評価グレード02 = c.Int(nullable := False),
                        .二次評価者評価グレード03 = c.Int(nullable := False),
                        .二次評価者評価グレード04 = c.Int(nullable := False),
                        .二次評価者評価グレード05 = c.Int(nullable := False),
                        .評価対象者コメント = c.String(maxLength := 800),
                        .一次評価者コメント = c.String(maxLength := 800),
                        .二次評価者コメント = c.String(maxLength := 800)
                    }) _
                .PrimaryKey(Function(t) New With { t.年度評価個人設定Id, t.No }) _
                .ForeignKey("dbo.コンピテンシー会社", Function(t) t.コンピテンシー会社Id) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id, cascadeDelete := True) _
                .Index(Function(t) t.年度評価個人設定Id) _
                .Index(Function(t) t.コンピテンシー会社Id)
            
            CreateTable(
                "dbo.コンピテンシー目標評価管理",
                Function(c) New With
                    {
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .自己成長コメント = c.String(maxLength := 1600),
                        .自己課題コメント = c.String(maxLength := 1600),
                        .一次評価者コメント = c.String(maxLength := 1600),
                        .二次評価者コメント = c.String(maxLength := 1600),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.年度評価個人設定Id) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id) _
                .Index(Function(t) t.年度評価個人設定Id)
            
            CreateTable(
                "dbo.メール登録管理",
                Function(c) New With
                    {
                        .ページ識別子 = c.String(nullable := False, maxLength := 32),
                        .メールアドレス = c.String(maxLength := 100),
                        .認証キー = c.String(maxLength := 10)
                    }) _
                .PrimaryKey(Function(t) t.ページ識別子) _
                .Index(Function(t) t.認証キー, unique := True, name := "IX_AuthKey")
            
            CreateTable(
                "dbo.会計シミュレーション",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .キャリアパスId = c.Int(nullable := False),
                        .シミュレーションNo = c.Int(nullable := False),
                        .上期評価 = c.Int(nullable := False),
                        .下期評価 = c.Int(nullable := False),
                        .賞与支払い方法 = c.Int(nullable := False),
                        .賞与支払い月数 = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .Index(Function(t) New With { t.キャリアパスId, t.シミュレーションNo }, unique := True, name := "IX_PaymentSimulation")
            
            CreateTable(
                "dbo.会計シミュレーションステージ",
                Function(c) New With
                    {
                        .会計シミュレーションId = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .給与Id = c.Int(),
                        .賞与Id = c.Int(),
                        .連動手当適用 = c.Boolean(),
                        .連動手当Id = c.Int(),
                        .固定手当1Id = c.Int(),
                        .固定手当2Id = c.Int(),
                        .固定手当3Id = c.Int(),
                        .固定手当4Id = c.Int(),
                        .固定手当5Id = c.Int()
                    }) _
                .PrimaryKey(Function(t) New With { t.会計シミュレーションId, t.ステージコード }) _
                .ForeignKey("dbo.会計シミュレーション", Function(t) t.会計シミュレーションId, cascadeDelete := True) _
                .ForeignKey("dbo.会計給与", Function(t) t.給与Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当1Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当2Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当3Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当4Id) _
                .ForeignKey("dbo.会計固定手当", Function(t) t.固定手当5Id) _
                .ForeignKey("dbo.会計賞与", Function(t) t.賞与Id) _
                .ForeignKey("dbo.会計連動手当", Function(t) t.連動手当Id) _
                .Index(Function(t) t.会計シミュレーションId) _
                .Index(Function(t) t.給与Id) _
                .Index(Function(t) t.賞与Id) _
                .Index(Function(t) t.連動手当Id) _
                .Index(Function(t) t.固定手当1Id) _
                .Index(Function(t) t.固定手当2Id) _
                .Index(Function(t) t.固定手当3Id) _
                .Index(Function(t) t.固定手当4Id) _
                .Index(Function(t) t.固定手当5Id)
            
            CreateTable(
                "dbo.会計給与ステージ",
                Function(c) New With
                    {
                        .会計給与Id = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .ランク = c.Int(nullable := False),
                        .ピッチ = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.会計給与Id, t.ステージコード }) _
                .ForeignKey("dbo.会計給与", Function(t) t.会計給与Id, cascadeDelete := True) _
                .Index(Function(t) t.会計給与Id)
            
            CreateTable(
                "dbo.会計賞与ステージ",
                Function(c) New With
                    {
                        .会計賞与Id = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .賞与金額基準 = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.会計賞与Id, t.ステージコード }) _
                .ForeignKey("dbo.会計賞与", Function(t) t.会計賞与Id, cascadeDelete := True) _
                .Index(Function(t) t.会計賞与Id)
            
            CreateTable(
                "dbo.会計賞与ステージ係数",
                Function(c) New With
                    {
                        .会計賞与Id = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .係数 = c.Decimal(nullable := False, precision := 5, scale := 2),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.会計賞与Id, t.ステージコード, t.グレードNo }) _
                .ForeignKey("dbo.会計賞与", Function(t) t.会計賞与Id, cascadeDelete := True) _
                .Index(Function(t) t.会計賞与Id)
            
            CreateTable(
                "dbo.会社",
                Function(c) New With
                    {
                        .事業所SEQ = c.Int(nullable := False, identity := True),
                        .会社Id = c.String(maxLength := 3),
                        .事業所名称 = c.String(maxLength := 100),
                        .事業所名称フリガナ = c.String(maxLength := 100),
                        .郵便番号 = c.String(maxLength := 8),
                        .都道府県 = c.String(maxLength := 10),
                        .都道府県フリガナ = c.String(maxLength := 12),
                        .住所 = c.String(maxLength := 90),
                        .住所フリガナ = c.String(maxLength := 90),
                        .電話番号 = c.String(maxLength := 13),
                        .FAX番号 = c.String(maxLength := 13),
                        .代表者職名 = c.String(maxLength := 20),
                        .代表者氏名 = c.String(maxLength := 20),
                        .代表者氏名フリガナ = c.String(maxLength := 40),
                        .代表者メールアドレス = c.String(maxLength := 100),
                        .契約プラン = c.Int(nullable := False),
                        .管理者SEQ = c.Int(),
                        .約款同意 = c.Boolean(nullable := False),
                        .約款同意日時 = c.DateTime(),
                        .削除フラグ = c.Boolean(nullable := False),
                        .削除日時 = c.DateTime(),
                        .削除者ID = c.Int(),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.事業所SEQ) _
                .ForeignKey("dbo.AspNetUsers", Function(t) t.管理者SEQ) _
                .Index(Function(t) t.会社Id, unique := True, name := "Company") _
                .Index(Function(t) t.管理者SEQ)
            
            CreateTable(
                "dbo.住所",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .Code = c.String(),
                        .PreZipCode = c.String(),
                        .ZipCode = c.String(),
                        .Kana1 = c.String(),
                        .Kana2 = c.String(),
                        .Kana3 = c.String(),
                        .Address1 = c.String(),
                        .Address2 = c.String(),
                        .Address3 = c.String(),
                        .Flg1 = c.Int(nullable := False),
                        .Flg2 = c.Int(nullable := False),
                        .Flg3 = c.Int(nullable := False),
                        .Flg4 = c.Int(nullable := False),
                        .Flg5 = c.Int(nullable := False),
                        .Flg6 = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id)
            
            CreateTable(
                "dbo.年度総合評価",
                Function(c) New With
                    {
                        .年度 = c.Int(nullable := False),
                        .評価対象者SEQ = c.Int(nullable := False),
                        .事業所SEQ = c.Int(nullable := False),
                        .来期ステージ = c.Int(),
                        .来期ランク = c.Int(),
                        .総合評価コメント = c.String(maxLength := 400),
                        .IsEdit = c.Boolean(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.年度, t.評価対象者SEQ })
            
            CreateTable(
                "dbo.年度評価個人進捗",
                Function(c) New With
                    {
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .目標管理_上期進捗 = c.Int(nullable := False),
                        .目標管理_下期進捗 = c.Int(nullable := False),
                        .コンピテンシー進捗 = c.Int(nullable := False),
                        .コアバリュー進捗 = c.Int(nullable := False),
                        .目標管理_上期評価公開 = c.Boolean(nullable := False),
                        .目標管理_下期評価公開 = c.Boolean(nullable := False),
                        .コンピテンシー評価公開 = c.Boolean(nullable := False),
                        .コアバリュー評価公開 = c.Boolean(nullable := False),
                        .総合評価公開 = c.Boolean(nullable := False),
                        .目標管理_上期計画_1次差戻 = c.Boolean(nullable := False),
                        .目標管理_上期計画_2次差戻 = c.Boolean(nullable := False),
                        .目標管理_上期評価_1次差戻 = c.Boolean(nullable := False),
                        .目標管理_上期評価_2次差戻 = c.Boolean(nullable := False),
                        .目標管理_下期計画_1次差戻 = c.Boolean(nullable := False),
                        .目標管理_下期計画_2次差戻 = c.Boolean(nullable := False),
                        .目標管理_下期評価_1次差戻 = c.Boolean(nullable := False),
                        .目標管理_下期評価_2次差戻 = c.Boolean(nullable := False),
                        .コンピテンシー計画_1次差戻 = c.Boolean(nullable := False),
                        .コンピテンシー計画_2次差戻 = c.Boolean(nullable := False),
                        .コンピテンシー評価_1次差戻 = c.Boolean(nullable := False),
                        .コンピテンシー評価_2次差戻 = c.Boolean(nullable := False),
                        .目標管理_上期計画_1次差戻コメント = c.String(maxLength := 800),
                        .目標管理_上期計画_2次差戻コメント = c.String(maxLength := 800),
                        .目標管理_上期評価_1次差戻コメント = c.String(maxLength := 800),
                        .目標管理_上期評価_2次差戻コメント = c.String(maxLength := 800),
                        .目標管理_下期計画_1次差戻コメント = c.String(maxLength := 800),
                        .目標管理_下期計画_2次差戻コメント = c.String(maxLength := 800),
                        .目標管理_下期評価_1次差戻コメント = c.String(maxLength := 800),
                        .目標管理_下期評価_2次差戻コメント = c.String(maxLength := 800),
                        .コンピテンシー計画_1次差戻コメント = c.String(maxLength := 800),
                        .コンピテンシー計画_2次差戻コメント = c.String(maxLength := 800),
                        .コンピテンシー評価_1次差戻コメント = c.String(maxLength := 800),
                        .コンピテンシー評価_2次差戻コメント = c.String(maxLength := 800),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.年度評価個人設定Id) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id) _
                .Index(Function(t) t.年度評価個人設定Id)
            
            CreateTable(
                "dbo.評価グレードコアバリュー",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .下限点数 = c.Double(nullable := False),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.評価グレードコンピテンシー",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .下限点数 = c.Double(nullable := False),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.評価グレードコンピテンシートータル",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .下限点数 = c.Double(nullable := False),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.評価グレード総合",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .下限点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.評価グレード総合ステージ",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .ステージコード = c.Int(nullable := False),
                        .加算ランク = c.Int(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo, t.ステージコード }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.評価グレード目標下期",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .下限点数 = c.Double(nullable := False),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.評価グレード目標上期",
                Function(c) New With
                    {
                        .キャリアパスId = c.Int(nullable := False),
                        .グレードNo = c.Int(nullable := False),
                        .名前 = c.String(maxLength := 3),
                        .下限点数 = c.Double(nullable := False),
                        .点数 = c.Double(nullable := False),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.キャリアパスId, t.グレードNo }) _
                .ForeignKey("dbo.キャリアパス", Function(t) t.キャリアパスId, cascadeDelete := True) _
                .Index(Function(t) t.キャリアパスId)
            
            CreateTable(
                "dbo.目標評価",
                Function(c) New With
                    {
                        .Id = c.Int(nullable := False, identity := True),
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .期 = c.Int(nullable := False),
                        .目標No = c.Int(nullable := False),
                        .役割 = c.String(maxLength := 60),
                        .目標設定具体的目標 = c.String(maxLength := 400),
                        .目標達成手段_手法 = c.String(maxLength := 400),
                        .目標ウェイト = c.Int(),
                        .共通コメント = c.String(maxLength := 400),
                        .評価対象者評価グレード = c.Int(nullable := False),
                        .一次評価者評価グレード = c.Int(nullable := False),
                        .二次評価者評価グレード = c.Int(nullable := False),
                        .評価対象者コメント = c.String(maxLength := 800),
                        .一次評価者コメント = c.String(maxLength := 800),
                        .二次評価者コメント = c.String(maxLength := 800),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) t.Id) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id, cascadeDelete := True) _
                .Index(Function(t) New With { t.年度評価個人設定Id, t.期, t.目標No }, unique := True, name := "IX_TargetEvaluation")
            
            CreateTable(
                "dbo.目標評価管理",
                Function(c) New With
                    {
                        .年度評価個人設定Id = c.Int(nullable := False),
                        .期 = c.Int(nullable := False),
                        .自己成長コメント = c.String(maxLength := 1600),
                        .自己課題コメント = c.String(maxLength := 1600),
                        .一次評価者コメント = c.String(maxLength := 1600),
                        .二次評価者コメント = c.String(maxLength := 1600),
                        .更新日時 = c.DateTime(nullable := False),
                        .更新者Id = c.Int(nullable := False)
                    }) _
                .PrimaryKey(Function(t) New With { t.年度評価個人設定Id, t.期 }) _
                .ForeignKey("dbo.年度評価個人設定", Function(t) t.年度評価個人設定Id, cascadeDelete := True) _
                .Index(Function(t) t.年度評価個人設定Id)
            
            CreateTable(
                "dbo.目標評価達成基準",
                Function(c) New With
                    {
                        .目標評価Id = c.Int(nullable := False),
                        .達成基準No = c.Int(nullable := False),
                        .目標達成基準 = c.String(maxLength := 100)
                    }) _
                .PrimaryKey(Function(t) New With { t.目標評価Id, t.達成基準No }) _
                .ForeignKey("dbo.目標評価", Function(t) t.目標評価Id, cascadeDelete := True) _
                .Index(Function(t) t.目標評価Id)
            
        End Sub
        
        Public Overrides Sub Down()
            DropForeignKey("dbo.目標評価達成基準", "目標評価Id", "dbo.目標評価")
            DropForeignKey("dbo.目標評価管理", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.目標評価", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.評価グレード目標上期", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.評価グレード目標下期", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.評価グレード総合ステージ", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.評価グレード総合", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.評価グレードコンピテンシートータル", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.評価グレードコンピテンシー", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.評価グレードコアバリュー", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.年度評価個人進捗", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.会社", "管理者SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.会計賞与ステージ係数", "会計賞与Id", "dbo.会計賞与")
            DropForeignKey("dbo.会計賞与ステージ", "会計賞与Id", "dbo.会計賞与")
            DropForeignKey("dbo.会計給与ステージ", "会計給与Id", "dbo.会計給与")
            DropForeignKey("dbo.会計シミュレーションステージ", "連動手当Id", "dbo.会計連動手当")
            DropForeignKey("dbo.会計シミュレーションステージ", "賞与Id", "dbo.会計賞与")
            DropForeignKey("dbo.会計シミュレーションステージ", "固定手当5Id", "dbo.会計固定手当")
            DropForeignKey("dbo.会計シミュレーションステージ", "固定手当4Id", "dbo.会計固定手当")
            DropForeignKey("dbo.会計シミュレーションステージ", "固定手当3Id", "dbo.会計固定手当")
            DropForeignKey("dbo.会計シミュレーションステージ", "固定手当2Id", "dbo.会計固定手当")
            DropForeignKey("dbo.会計シミュレーションステージ", "固定手当1Id", "dbo.会計固定手当")
            DropForeignKey("dbo.会計シミュレーションステージ", "給与Id", "dbo.会計給与")
            DropForeignKey("dbo.会計シミュレーションステージ", "会計シミュレーションId", "dbo.会計シミュレーション")
            DropForeignKey("dbo.コンピテンシー目標評価管理", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.コンピテンシー目標評価", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.コンピテンシー目標評価", "コンピテンシー会社Id", "dbo.コンピテンシー会社")
            DropForeignKey("dbo.コアバリュー目標詳細", "コアバリュー目標Id", "dbo.コアバリュー目標")
            DropForeignKey("dbo.コアバリュー評価詳細", "コアバリュー評価Id", "dbo.コアバリュー評価")
            DropForeignKey("dbo.コアバリュー評価", "評価者SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.コアバリュー評価", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.コアバリュー360評価者", "評価者SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.コアバリュー360評価者", "年度評価個人設定Id", "dbo.年度評価個人設定")
            DropForeignKey("dbo.年度評価個人設定", "連動手当Id", "dbo.会計連動手当")
            DropForeignKey("dbo.年度評価個人設定", "役職Id", "dbo.会社役職")
            DropForeignKey("dbo.年度評価個人設定", "部署Id", "dbo.会社部署")
            DropForeignKey("dbo.会社部署", "親部署Id", "dbo.会社部署")
            DropForeignKey("dbo.年度評価個人設定", "二次評価者SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "賞与Id", "dbo.会計賞与")
            DropForeignKey("dbo.年度評価個人設定", "固定手当5Id", "dbo.会計固定手当")
            DropForeignKey("dbo.年度評価個人設定", "固定手当4Id", "dbo.会計固定手当")
            DropForeignKey("dbo.年度評価個人設定", "固定手当3Id", "dbo.会計固定手当")
            DropForeignKey("dbo.年度評価個人設定", "固定手当2Id", "dbo.会計固定手当")
            DropForeignKey("dbo.年度評価個人設定", "固定手当1Id", "dbo.会計固定手当")
            DropForeignKey("dbo.年度評価個人設定", "給与Id", "dbo.会計給与")
            DropForeignKey("dbo.年度評価個人設定", "一次評価者SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者5SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者4SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者3SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者2SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "コアバリュー評価者1SEQ", "dbo.AspNetUsers")
            DropForeignKey("dbo.年度評価個人設定", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.グレード目標上期", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.グレード目標下期", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.グレードコンピテンシー", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.グレードコアバリュー", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.キャリアパスステージ会計", "連動手当Id", "dbo.会計連動手当")
            DropForeignKey("dbo.会計連動手当", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.キャリアパスステージ会計", "賞与Id", "dbo.会計賞与")
            DropForeignKey("dbo.会計賞与", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.キャリアパスステージ会計", "固定手当5Id", "dbo.会計固定手当")
            DropForeignKey("dbo.キャリアパスステージ会計", "固定手当4Id", "dbo.会計固定手当")
            DropForeignKey("dbo.キャリアパスステージ会計", "固定手当3Id", "dbo.会計固定手当")
            DropForeignKey("dbo.キャリアパスステージ会計", "固定手当2Id", "dbo.会計固定手当")
            DropForeignKey("dbo.キャリアパスステージ会計", "固定手当1Id", "dbo.会計固定手当")
            DropForeignKey("dbo.会計固定手当", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.キャリアパスステージ会計", "給与Id", "dbo.会計給与")
            DropForeignKey("dbo.会計給与", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.キャリアパスステージ会計", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.キャリアパスステージコンピテンシー", "コンピテンシー項目Id", "dbo.コンピテンシー会社")
            DropForeignKey("dbo.キャリアパスステージコンピテンシー", New String() { "キャリアパスId", "ステージコード" }, "dbo.キャリアパスステージ")
            DropForeignKey("dbo.キャリアパスステージ", "役職Id", "dbo.会社役職")
            DropForeignKey("dbo.キャリアパスステージ", "キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.AspNetUsers", "評価キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.AspNetUsers", "現在キャリアパスId", "dbo.キャリアパス")
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers")
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers")
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers")
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles")
            DropIndex("dbo.目標評価達成基準", New String() { "目標評価Id" })
            DropIndex("dbo.目標評価管理", New String() { "年度評価個人設定Id" })
            DropIndex("dbo.目標評価", "IX_TargetEvaluation")
            DropIndex("dbo.評価グレード目標上期", New String() { "キャリアパスId" })
            DropIndex("dbo.評価グレード目標下期", New String() { "キャリアパスId" })
            DropIndex("dbo.評価グレード総合ステージ", New String() { "キャリアパスId" })
            DropIndex("dbo.評価グレード総合", New String() { "キャリアパスId" })
            DropIndex("dbo.評価グレードコンピテンシートータル", New String() { "キャリアパスId" })
            DropIndex("dbo.評価グレードコンピテンシー", New String() { "キャリアパスId" })
            DropIndex("dbo.評価グレードコアバリュー", New String() { "キャリアパスId" })
            DropIndex("dbo.年度評価個人進捗", New String() { "年度評価個人設定Id" })
            DropIndex("dbo.会社", New String() { "管理者SEQ" })
            DropIndex("dbo.会社", "Company")
            DropIndex("dbo.会計賞与ステージ係数", New String() { "会計賞与Id" })
            DropIndex("dbo.会計賞与ステージ", New String() { "会計賞与Id" })
            DropIndex("dbo.会計給与ステージ", New String() { "会計給与Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "固定手当5Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "固定手当4Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "固定手当3Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "固定手当2Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "固定手当1Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "連動手当Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "賞与Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "給与Id" })
            DropIndex("dbo.会計シミュレーションステージ", New String() { "会計シミュレーションId" })
            DropIndex("dbo.会計シミュレーション", "IX_PaymentSimulation")
            DropIndex("dbo.メール登録管理", "IX_AuthKey")
            DropIndex("dbo.コンピテンシー目標評価管理", New String() { "年度評価個人設定Id" })
            DropIndex("dbo.コンピテンシー目標評価", New String() { "コンピテンシー会社Id" })
            DropIndex("dbo.コンピテンシー目標評価", New String() { "年度評価個人設定Id" })
            DropIndex("dbo.コンピテンシー", "IX_Competency")
            DropIndex("dbo.コアバリュー目標詳細", New String() { "コアバリュー目標Id" })
            DropIndex("dbo.コアバリュー目標", "IX_CoreValueGoal")
            DropIndex("dbo.コアバリュー評価詳細", New String() { "コアバリュー評価Id" })
            DropIndex("dbo.コアバリュー評価", "IX_CoreValueEvaluation")
            DropIndex("dbo.会社部署", New String() { "親部署Id" })
            DropIndex("dbo.会社部署", "IX_Section")
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者5SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者4SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者3SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者2SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "コアバリュー評価者1SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "二次評価者SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "一次評価者SEQ" })
            DropIndex("dbo.年度評価個人設定", New String() { "固定手当5Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "固定手当4Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "固定手当3Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "固定手当2Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "固定手当1Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "連動手当Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "賞与Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "給与Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "役職Id" })
            DropIndex("dbo.年度評価個人設定", New String() { "部署Id" })
            DropIndex("dbo.年度評価個人設定", "IX_AnnualEvaluation")
            DropIndex("dbo.コアバリュー360評価者", New String() { "評価者SEQ" })
            DropIndex("dbo.コアバリュー360評価者", New String() { "年度評価個人設定Id" })
            DropIndex("dbo.グレード目標上期", New String() { "キャリアパスId" })
            DropIndex("dbo.グレード目標下期", New String() { "キャリアパスId" })
            DropIndex("dbo.グレードコンピテンシー", New String() { "キャリアパスId" })
            DropIndex("dbo.グレードコアバリュー", New String() { "キャリアパスId" })
            DropIndex("dbo.会計連動手当", "IX_DynamicAllowance")
            DropIndex("dbo.会計賞与", "IX_Bonus")
            DropIndex("dbo.会計固定手当", "IX_StaticAllowance")
            DropIndex("dbo.会計給与", "IX_Salary")
            DropIndex("dbo.キャリアパスステージ会計", New String() { "固定手当5Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "固定手当4Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "固定手当3Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "固定手当2Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "固定手当1Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "連動手当Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "賞与Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "給与Id" })
            DropIndex("dbo.キャリアパスステージ会計", New String() { "キャリアパスId" })
            DropIndex("dbo.コンピテンシー会社", "IX_CompetencyCompany")
            DropIndex("dbo.キャリアパスステージコンピテンシー", New String() { "コンピテンシー項目Id" })
            DropIndex("dbo.キャリアパスステージコンピテンシー", New String() { "キャリアパスId", "ステージコード" })
            DropIndex("dbo.会社役職", "IX_Position")
            DropIndex("dbo.キャリアパスステージ", New String() { "役職Id" })
            DropIndex("dbo.キャリアパスステージ", New String() { "キャリアパスId" })
            DropIndex("dbo.キャリアパス", "IX_CareerPath")
            DropIndex("dbo.AspNetUserLogins", New String() { "UserId" })
            DropIndex("dbo.AspNetUserClaims", New String() { "UserId" })
            DropIndex("dbo.AspNetUsers", "UserNameIndex")
            DropIndex("dbo.AspNetUsers", New String() { "評価キャリアパスId" })
            DropIndex("dbo.AspNetUsers", New String() { "現在キャリアパスId" })
            DropIndex("dbo.AspNetUserRoles", New String() { "RoleId" })
            DropIndex("dbo.AspNetUserRoles", New String() { "UserId" })
            DropIndex("dbo.AspNetRoles", "RoleNameIndex")
            DropTable("dbo.目標評価達成基準")
            DropTable("dbo.目標評価管理")
            DropTable("dbo.目標評価")
            DropTable("dbo.評価グレード目標上期")
            DropTable("dbo.評価グレード目標下期")
            DropTable("dbo.評価グレード総合ステージ")
            DropTable("dbo.評価グレード総合")
            DropTable("dbo.評価グレードコンピテンシートータル")
            DropTable("dbo.評価グレードコンピテンシー")
            DropTable("dbo.評価グレードコアバリュー")
            DropTable("dbo.年度評価個人進捗")
            DropTable("dbo.年度総合評価")
            DropTable("dbo.住所")
            DropTable("dbo.会社")
            DropTable("dbo.会計賞与ステージ係数")
            DropTable("dbo.会計賞与ステージ")
            DropTable("dbo.会計給与ステージ")
            DropTable("dbo.会計シミュレーションステージ")
            DropTable("dbo.会計シミュレーション")
            DropTable("dbo.メール登録管理")
            DropTable("dbo.コンピテンシー目標評価管理")
            DropTable("dbo.コンピテンシー目標評価")
            DropTable("dbo.コンピテンシー")
            DropTable("dbo.コアバリュー目標詳細")
            DropTable("dbo.コアバリュー目標")
            DropTable("dbo.コアバリュー評価詳細")
            DropTable("dbo.コアバリュー評価")
            DropTable("dbo.会社部署")
            DropTable("dbo.年度評価個人設定")
            DropTable("dbo.コアバリュー360評価者")
            DropTable("dbo.グレード目標上期")
            DropTable("dbo.グレード目標下期")
            DropTable("dbo.グレードコンピテンシー")
            DropTable("dbo.グレードコアバリュー")
            DropTable("dbo.会計連動手当")
            DropTable("dbo.会計賞与")
            DropTable("dbo.会計固定手当")
            DropTable("dbo.会計給与")
            DropTable("dbo.キャリアパスステージ会計")
            DropTable("dbo.コンピテンシー会社")
            DropTable("dbo.キャリアパスステージコンピテンシー")
            DropTable("dbo.会社役職")
            DropTable("dbo.キャリアパスステージ")
            DropTable("dbo.お知らせ管理")
            DropTable("dbo.キャリアパス")
            DropTable("dbo.AspNetUserLogins")
            DropTable("dbo.AspNetUserClaims")
            DropTable("dbo.AspNetUsers")
            DropTable("dbo.AspNetUserRoles")
            DropTable("dbo.AspNetRoles")
        End Sub
    End Class
End Namespace
