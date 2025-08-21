Imports System.IO
Imports System.Net.Mail
Imports System.Net
Imports System.Threading.Tasks
Imports System.Web.HttpSessionStateBase
Imports System.Web.HttpRequestBase
Imports Microsoft.AspNet.Identity

Public Class BreadCrumbUtil
    Private ReadOnly controller = ""
    Private ReadOnly action = ""
    Private ReadOnly querystring = ""
    Private ReadOnly querys As NameValueCollection = Nothing

    Private ReadOnly pre1Controller = ""
    Private ReadOnly pre1Action = ""
    Private ReadOnly pre1Querystring = ""
    Private ReadOnly pre1Querys As NameValueCollection = Nothing

    Private ReadOnly userSEQ = ""

    Private ReadOnly preEvaluationRootUri = Nothing
    Private ReadOnly preEvaluationRootName = Nothing

    Private ReadOnly preCoreValueRootUri = Nothing
    Private ReadOnly preCoreValueRootName = Nothing

    Private ReadOnly preCoreValueTotalRootUri = Nothing
    Private ReadOnly preCoreValueTotalRootName = Nothing

    Private ReadOnly prePersonalTotalEvaluationRootUri = Nothing
    Private ReadOnly prePersonalTotalEvaluationRootName = Nothing

    Private ReadOnly preRemandRootUri = Nothing
    Private ReadOnly preRemandRootName = Nothing

    Private ReadOnly preTargetRootUri = Nothing
    ' do not need preTargetRootName

    Private ReadOnly latestPaymentUri = Nothing
    Private ReadOnly latestCorpCompetencyUri = Nothing
    Private ReadOnly latestAssessmentEmployeesUri = Nothing
    Private ReadOnly latestAssessmentProgressesUri = Nothing
    Private ReadOnly latestAssessmentTopUri = Nothing
    Private ReadOnly latestReviewerUri = Nothing

    Sub New(request As HttpRequestBase, session As HttpSessionStateBase)
        ' current path
        Dim curPath = session("currentUri")
        If curPath IsNot Nothing Then
            Dim curUrl = New Uri(curPath)
            Dim result As String() = curUrl.AbsolutePath.ToString.Split("/"c)
            If result.Count >= 3 Then
                controller = result(1).ToLower()
                action = result(2).ToLower()
            End If
            querystring = curUrl.Query
            querys = HttpUtility.ParseQueryString(querystring)
        End If

        ' pre1 url
        Dim pre1Path = session("pre1Uri")
        If pre1Path IsNot Nothing Then
            Dim preUrl = New Uri(pre1Path)
            Dim result As String() = preUrl.AbsolutePath.ToString.Split("/"c)
            If result.Count >= 3 Then
                pre1Controller = result(1).ToLower()
                pre1Action = result(2).ToLower()
            End If
            pre1Querystring = preUrl.Query
            pre1Querys = HttpUtility.ParseQueryString(pre1Querystring)
        End If

        userSEQ = HttpContext.Current.User.Identity.GetUserId()

        preEvaluationRootUri = session("preEvaluationRootUri")
        preEvaluationRootName = session("preEvaluationRootName")

        preCoreValueRootUri = session("preCoreValueRootUri")
        preCoreValueRootName = session("preCoreValueRootName")

        preCoreValueTotalRootName = session("preCoreValueTotalRootName")
        preCoreValueTotalRootUri = session("preCoreValueTotalRootUri")

        prePersonalTotalEvaluationRootName = session("prePersonalTotalEvaluationRootName")
        prePersonalTotalEvaluationRootUri = session("prePersonalTotalEvaluationRootUri")

        preRemandRootUri = session("preRemandRootUri")
        preRemandRootName = session("preRemandRootName")

        preTargetRootUri = session("preTargetRootUri")
        ' do not need preTargetRootName

        latestCorpCompetencyUri = session("latestCorpCompetencyUri")
        latestPaymentUri = session("latestPaymentUri")
        latestAssessmentEmployeesUri = session("latestAssessmentEmployeesUri")
        latestAssessmentProgressesUri = session("latestAssessmentProgressesUri")
        latestAssessmentTopUri = session("latestAssessmentTopUri")
        latestReviewerUri = session("latestReviewerUri")
    End Sub

    Public Function GetBreadCrumb() As List(Of BreadCrumbViewModel)
        Dim urls = New List(Of BreadCrumbViewModel) From {
            New BreadCrumbViewModel With {.name = "ホーム", .url = If(HttpContext.Current.Session("IsAdminPermission"), "/?adminPermission=True", "/")}
        }

        ' No controller
        If controller = "" Then
            ' do nothing
        End If

        ' Home
        If controller = "home" Then
            If action = "news" Then
                urls.Add(New BreadCrumbViewModel With {.name = "お知らせ一覧", .url = GetURL("Home", "News")})
            End If
        End If

        ' Account
        If controller = "account" Then
            If action = "registcompany" Then
                urls.Add(New BreadCrumbViewModel With {.name = "会社情報の設定", .url = GetURL("Account", "RegistCompany")})
            ElseIf action = "updateusername" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ユーザ名の設定", .url = GetCurrentURL()})
            ElseIf action = "updateemailaddress" Then
                urls.Add(New BreadCrumbViewModel With {.name = "メールアドレスの設定", .url = GetCurrentURL()})
            ElseIf action = "updateplan" Then
                urls.Add(New BreadCrumbViewModel With {.name = "会社情報の設定", .url = GetURL("Account", "RegistCompany")})
                urls.Add(New BreadCrumbViewModel With {.name = "契約プランの変更", .url = GetCurrentURL()})
            ElseIf action = "registemail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "会社一覧", .url = GetURL("Master", "Companies")})
                urls.Add(New BreadCrumbViewModel With {.name = "メール登録", .url = GetCurrentURL()})
            End If
        End If

        ' CareerPath
        If controller = "careerpath" Then
            If action = "careerpath" Then
                urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス", .url = GetCurrentURL()})
            ElseIf action = "setting" Then
                urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス選択", .url = GetCurrentURL()})
            ElseIf action = "createcareerpath" Then
                urls.Add(New BreadCrumbViewModel With {.name = "キャリアパスを作成", .url = GetCurrentURL()})
            ElseIf action = "careerpathdetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス選択", .url = GetURL("CareerPath", "Setting")})
                urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス詳細", .url = GetCurrentURL()})
            End If
        End If

        ' CareerPathStage
        If controller = "careerpathstage" Then
            urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス選択", .url = GetURL("CareerPath", "Setting")})

            If action = "stagecount" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ステージ - ステージ数", .url = GetCurrentURL()})
            ElseIf action = "stage" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ステージ - 内容設定", .url = GetCurrentURL()})
            ElseIf action = "stagedisplay" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ステージ - 表示設定", .url = GetCurrentURL()})
            End If
        End If

        ' CareerPathEvaluation
        If controller = "careerpathevaluation" Then
            urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス選択", .url = GetURL("CareerPath", "Setting")})

            If action = "period" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - 期間", .url = GetCurrentURL()})
            ElseIf action = "evaluationtarget" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - 評価対象", .url = GetCurrentURL()})
            ElseIf action = "evaluationcorevalue" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - コアバリュー", .url = GetCurrentURL()})
            ElseIf action = "evaluationweight" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - ウェイト", .url = GetCurrentURL()})
            ElseIf action = "gradecount" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - 基準点 - 評価数", .url = GetCurrentURL()})
            ElseIf action = "gradevalue" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - 基準点 - 選択評価点", .url = GetCurrentURL()})
            ElseIf action = "gradeevaluation" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価 - 基準点 - 最終評価点", .url = GetCurrentURL()})
            End If
        End If

        ' Payment
        If controller = "payment" Then
            urls.Add(New BreadCrumbViewModel With {.name = "キャリアパス選択", .url = GetURL("CareerPath", "Setting")})

            If latestPaymentUri IsNot Nothing Then
                urls.Add(New BreadCrumbViewModel With {.name = "支払い設定", .url = latestPaymentUri})
            End If

            If action = "payment" Then
                ' Do Nothing
            ElseIf action = "salary" Then
                urls.Add(New BreadCrumbViewModel With {.name = "基本給の設定", .url = GetCurrentURL()})
            ElseIf action = "createsalary" Then
                urls.Add(New BreadCrumbViewModel With {.name = "基本給の設定", .url = GetCurrentURL()})
            ElseIf action = "bonus" Then
                urls.Add(New BreadCrumbViewModel With {.name = "賞与の設定", .url = GetCurrentURL()})
            ElseIf action = "createbonus" Then
                urls.Add(New BreadCrumbViewModel With {.name = "賞与の設定", .url = GetCurrentURL()})
            ElseIf action = "staticallowance" Then
                urls.Add(New BreadCrumbViewModel With {.name = "固定手当の設定", .url = GetCurrentURL()})
            ElseIf action = "createstaticallowance" Then
                urls.Add(New BreadCrumbViewModel With {.name = "固定手当の設定", .url = GetCurrentURL()})
            ElseIf action = "dynamicallowance" Then
                urls.Add(New BreadCrumbViewModel With {.name = "業務（ステージ連動）手当の設定", .url = GetCurrentURL()})
            ElseIf action = "createdynamicallowance" Then
                urls.Add(New BreadCrumbViewModel With {.name = "業務（ステージ連動）手当の設定", .url = GetCurrentURL()})
            ElseIf action = "incomes" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員支給一覧", .url = GetCurrentURL()})
            ElseIf action = "settingbonus" Then
                urls.Add(New BreadCrumbViewModel With {.name = "賞与の算出設定", .url = GetCurrentURL()})
            ElseIf action = "settingbonustable" Then
                urls.Add(New BreadCrumbViewModel With {.name = "賞与の算出設定", .url = GetCurrentURL()})
            ElseIf action = "incomesimulation" Then
                urls.Add(New BreadCrumbViewModel With {.name = "支払給与シミュレーション", .url = GetCurrentURL()})
            End If
        End If

        ' CorpRole
        If controller = "corprole" Then
            If action = "section" Then
                urls.Add(New BreadCrumbViewModel With {.name = "部署一覧", .url = GetCurrentURL()})
            ElseIf action = "createsection" Then
                urls.Add(New BreadCrumbViewModel With {.name = "部署一覧", .url = GetURL("CorpRole", "Section")})
                urls.Add(New BreadCrumbViewModel With {.name = "部署詳細", .url = GetCurrentURL()})
            ElseIf action = "sectiondetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "部署一覧", .url = GetURL("CorpRole", "Section")})
                urls.Add(New BreadCrumbViewModel With {.name = "部署詳細", .url = GetCurrentURL()})
            ElseIf action = "createsection" Then
            ElseIf action = "position" Then
                urls.Add(New BreadCrumbViewModel With {.name = "役職一覧", .url = GetCurrentURL()})
            ElseIf action = "createposition" Then
                urls.Add(New BreadCrumbViewModel With {.name = "役職一覧", .url = GetURL("CorpRole", "Position")})
                urls.Add(New BreadCrumbViewModel With {.name = "役職詳細", .url = GetCurrentURL()})
            ElseIf action = "positiondetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "役職一覧", .url = GetURL("CorpRole", "Position")})
                urls.Add(New BreadCrumbViewModel With {.name = "役職詳細", .url = GetCurrentURL()})
            End If
        End If

        ' CorpCompetency
        If controller = "corpcompetency" Then
            If action = "competencies" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシーデータベース設定", .url = GetURL("CorpCompetency", "Competencies", "?year=" + querys("year"))})
            ElseIf action = "competencydetail" Or action = "createcompetencydetail" Then
                If latestCorpCompetencyUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシーデータベース設定", .url = latestCorpCompetencyUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシー詳細", .url = GetCurrentURL()})
            End If
        End If

        ' CorpCoreValue
        If controller = "corpcorevalue" Then
            urls.Add(New BreadCrumbViewModel With {.name = "コアバリュー設定", .url = GetURL("CorpCoreValue", "Competencies", "?year=" + querys("year"))})

            If action = "corevalue" Then
                ' Do Nothing
            ElseIf action = "corevaluedetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コアバリュー詳細", .url = GetCurrentURL()})
            End If
        End If

        ' Assessment
        If controller = "assessment" Then
            If latestAssessmentTopUri IsNot Nothing Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価の設定管理 トップ", .url = latestAssessmentTopUri})
            End If

            If action = "assessment" Then
                ' Do Nothing
            ElseIf action = "confirmation" Then
                urls.Add(New BreadCrumbViewModel With {.name = "年度の設定確認", .url = GetCurrentURL()})
            ElseIf action = "assessmentemployees" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価シート", .url = GetCurrentURL()})
            ElseIf action = "assessmentemployee" Then
                If latestAssessmentEmployeesUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価シート", .url = latestAssessmentEmployeesUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価詳細", .url = GetCurrentURL()})
            ElseIf action = "assessmentemployeecorevalue" Then
                If latestAssessmentEmployeesUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価シート", .url = latestAssessmentEmployeesUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価詳細", .url = GetURL("Assessment", "AssessmentEmployee", "?assessmentEmployeeId=" + querys("assessmentEmployeeId"))})
                urls.Add(New BreadCrumbViewModel With {.name = "社員総合評価コアバリュー評価者", .url = GetCurrentURL()})
            ElseIf action = "assessmentprogresses" Then
                urls.Add(New BreadCrumbViewModel With {.name = "進捗管理", .url = GetCurrentURL()})
            ElseIf action = "assessmentprogress" Then
                If latestAssessmentProgressesUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = "進捗管理", .url = latestAssessmentProgressesUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "社員評価進捗詳細", .url = GetCurrentURL()})
            ElseIf action = "assessmentimportcsv" Then
                urls.Add(New BreadCrumbViewModel With {.name = "目標管理インポート", .url = GetCurrentURL()})
            End If
        End If

        ' Employee
        If controller = "employee" Then
            urls.Add(New BreadCrumbViewModel With {.name = "社員一覧", .url = GetURL("Employee", "EmployeeSheet")})
            If action = "employeesheet" Then
                ' Do Nothing
            ElseIf action = "employeesheetdetail" AndAlso pre1Action = "employee" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員情報詳細", .url = GetCurrentURL()})
            ElseIf action = "employeesheetdetail" AndAlso pre1Action = "employeesheetretirees" Then
                urls.Add(New BreadCrumbViewModel With {.name = "退職者一覧", .url = GetURL("Employee", "EmployeeSheetRetirees")})
                urls.Add(New BreadCrumbViewModel With {.name = "社員情報詳細", .url = GetCurrentURL()})
            ElseIf action = "createemployeesheetdetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員情報詳細", .url = GetCurrentURL()})
            ElseIf action = "employeeimportcsv" Then
                urls.Add(New BreadCrumbViewModel With {.name = "CSVインポート", .url = GetCurrentURL()})
            ElseIf action = "remindemployeeregistration" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員の一括登録", .url = GetCurrentURL()})
            ElseIf action = "employeesheetretirees" Then
                urls.Add(New BreadCrumbViewModel With {.name = "退職者一覧", .url = GetCurrentURL()})
            ElseIf action = "permissionemployee" Then
                urls.Add(New BreadCrumbViewModel With {.name = "権限管理", .url = GetCurrentURL()})
            ElseIf action = "permissionemployeesheetdetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "権限管理", .url = GetURL("Employee", "PermissionEmployee")})
                urls.Add(New BreadCrumbViewModel With {.name = "個別権限設定", .url = GetCurrentURL()})
            End If
        End If

        ' EmployeeProfile
        If controller = "employeeprofile" Then
            If action = "importimage" Then
                urls.Add(New BreadCrumbViewModel With {.name = "写真を設定", .url = GetCurrentURL()})
            ElseIf action = "currentassessment" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価を選択", .url = GetCurrentURL()})
            End If
        End If

        ' PersonalProgress
        If controller = "personalprogress" Then
            If action = "progress" Then
                urls.Add(New BreadCrumbViewModel With {.name = "進捗管理", .url = GetCurrentURL()})
            ElseIf action = "allprogress" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員のシート", .url = GetCurrentURL()})
            End If
        End If

        ' ReviewerProcess
        If controller = "reviewer" Then
            If action = "reviewer" Then
                urls.Add(New BreadCrumbViewModel With {.name = "すべてのシートの承認／目標管理・コンピテンシーの評価", .url = GetCurrentURL()})
            ElseIf action = "reviewerall" Then
                urls.Add(New BreadCrumbViewModel With {.name = "すべてのシートの承認／目標管理・コンピテンシーの評価", .url = GetCurrentURL()})
            End If
        End If

        ' CoreValue
        If controller = "corevalue" Then
            If action = "corevaluesheet" Then
                If preCoreValueRootUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = preCoreValueRootName, .url = preCoreValueRootUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "コアバリューシート", .url = GetCurrentURL()})
            ElseIf action = "corevaluelist" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価対象者一覧", .url = GetCurrentURL()})
            ElseIf action = "corevaluetotal" Then
                If preCoreValueTotalRootUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = preCoreValueTotalRootName, .url = preEvaluationRootUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "コアバリューシート集計", .url = GetCurrentURL()})
            End If
        End If

        ' Target
        If controller = "target" Then
            If preEvaluationRootUri IsNot Nothing Then
                urls.Add(New BreadCrumbViewModel With {.name = preEvaluationRootName, .url = preEvaluationRootUri})
            End If

            If action = "targetsheet" Then
                urls.Add(New BreadCrumbViewModel With {.name = "目標管理シート", .url = GetCurrentURL()})
            ElseIf action = "target" Or action = "addtarget" Then
                If preTargetRootUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = "目標管理シート", .url = preTargetRootUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "目標管理シート詳細", .url = GetCurrentURL()})
            End If
        End If

        ' Competency
        If controller = "competency" Then
            If preEvaluationRootUri IsNot Nothing Then
                urls.Add(New BreadCrumbViewModel With {.name = preEvaluationRootName, .url = preEvaluationRootUri})
            End If

            If action = "competencysheet" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシーシート", .url = GetCurrentURL()})
            End If
        End If

        ' IntegratedAssessment
        If controller = "integratedassessment" Then
            If action = "assessment" OrElse action = "assessmentdetail" Then
                If prePersonalTotalEvaluationRootUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = prePersonalTotalEvaluationRootName, .url = prePersonalTotalEvaluationRootUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "個人総合評価シート", .url = GetCurrentURL()})
            ElseIf action = "allassessment" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員の評価", .url = GetCurrentURL()})
            ElseIf action = "summaryassessment" Then
                urls.Add(New BreadCrumbViewModel With {.name = "サマリーを確認する", .url = GetCurrentURL()})
            End If
        End If

        ' Notification
        If controller = "notification" Then
            If action = "remand" Then
                If latestReviewerUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = "評価対象者一覧", .url = latestReviewerUri})
                End If
                If pre1Action = "competencysheet" Or pre1Action = "targetsheet" And preRemandRootUri IsNot Nothing Then
                    urls.Add(New BreadCrumbViewModel With {.name = preRemandRootName, .url = preRemandRootUri})
                End If
                urls.Add(New BreadCrumbViewModel With {.name = "差戻", .url = GetCurrentURL()})
            ElseIf action = "remandcorevalue" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コアバリューシート集計", .url = GetURL("CoreValue", "CoreValueTotal", "?assessmentEmployeeId=" + querys("i"))})
                urls.Add(New BreadCrumbViewModel With {.name = "差戻", .url = GetCurrentURL()})
            ElseIf action = "notificationdetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "お知らせ一覧", .url = GetURL("Home", "News")})
                urls.Add(New BreadCrumbViewModel With {.name = "お知らせ", .url = GetCurrentURL()})
            End If
        End If

        ' History
        If controller = "history" Then
            If action = "pastevaluation" Then
                urls.Add(New BreadCrumbViewModel With {.name = "過去の評価者一覧", .url = GetCurrentURL()})
            End If
        End If

        ' Contact
        If controller = "contact" Then
            If action = "sendmail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "お問い合わせ", .url = GetCurrentURL()})
            ElseIf action = "sendmailresult" Then
                urls.Add(New BreadCrumbViewModel With {.name = "お問い合わせ確認", .url = GetCurrentURL()})
            End If
        End If

        ' Master
        If controller = "master" Then
            If action = "companies" Then
                urls.Add(New BreadCrumbViewModel With {.name = "会社一覧", .url = GetCurrentURL()})
            ElseIf action = "companydetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "会社一覧", .url = GetURL("Master", "Companies")})
                urls.Add(New BreadCrumbViewModel With {.name = "会社設定", .url = GetCurrentURL()})
            ElseIf action = "competencies" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシー一覧", .url = GetCurrentURL()})
            ElseIf action = "competencydetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシー一覧", .url = GetURL("Master", "Competencies")})
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシー設定", .url = GetCurrentURL()})
            ElseIf action = "createcompetencydetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシー一覧", .url = GetURL("Master", "Competencies")})
                urls.Add(New BreadCrumbViewModel With {.name = "コンピテンシー設定", .url = GetCurrentURL()})
            End If
        End If

        If controller = "evaluateskillmap" Then
            If action = "evaluate" Then
                Dim params = querys.AllKeys.ToDictionary(Function(x) x, Function(x) querys(x))
                Dim self = String.Empty
                Dim type = String.Empty
                If params.TryGetValue("self", self) AndAlso params.TryGetValue("type", type) Then
                    If self = 0 AndAlso type = 0 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "自分のスキルマップ", .url = GetCurrentURL()})
                    ElseIf self = 1 AndAlso type = 0 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "他者のスキルマップ（個別）", .url = GetCurrentURL()})
                    ElseIf self = 2 AndAlso type = 0 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "他者のスキルマップ（一覧）", .url = GetCurrentURL()})
                    ElseIf self = 0 AndAlso type = 1 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "自分を評価する", .url = GetCurrentURL()})
                    ElseIf self = 2 AndAlso type = 1 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "他者を評価する", .url = GetCurrentURL()})
                    Else
                        urls.Add(New BreadCrumbViewModel With {.name = "自分のスキルマップ", .url = GetCurrentURL()})
                    End If
                ElseIf params.TryGetValue("type", type) Then
                    If type = 2 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "評価者を選んで確認する", .url = GetCurrentURL()})
                    ElseIf type = 3 Then
                        urls.Add(New BreadCrumbViewModel With {.name = "被評価者を選んで確認する", .url = GetCurrentURL()})
                    Else
                        urls.Add(New BreadCrumbViewModel With {.name = "自分のスキルマップ", .url = GetCurrentURL()})
                    End If
                Else
                    urls.Add(New BreadCrumbViewModel With {.name = "自分のスキルマップ", .url = GetCurrentURL()})
                End If
            End If
        End If

        'Skill map
        If controller = "settingskillmap" Then
            If action = "settingassessee" Then
                urls.Add(New BreadCrumbViewModel With {.name = "被評価者の設定", .url = GetCurrentURL()})
            ElseIf action = "evaluationcriteria" Then
                urls.Add(New BreadCrumbViewModel With {.name = "評価基準登録", .url = GetCurrentURL()})
            ElseIf action = "settingskillmapdetail" Then
                urls.Add(New BreadCrumbViewModel With {.name = "スキルマップ詳細登録", .url = GetCurrentURL()})
            ElseIf action = "basicsettingoverview" Then
                urls.Add(New BreadCrumbViewModel With {.name = "俯瞰表の基本設定", .url = GetCurrentURL()})
            ElseIf action = "stagedetailsetting" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ステージ詳細設定", .url = GetCurrentURL()})
            ElseIf action = "listskillmap" Then
                urls.Add(New BreadCrumbViewModel With {.name = "スキルマップ一覧", .url = GetCurrentURL()})
            ElseIf action = "skillbasicsetting" Then
                urls.Add(New BreadCrumbViewModel With {.name = "スキルマップの基本設定", .url = GetCurrentURL()})
            ElseIf action = "settingpermissionviewevaluate" Then
                urls.Add(New BreadCrumbViewModel With {.name = "自分に対する評価の閲覧権限", .url = GetCurrentURL()})
            End If
        End If
        'Evaluation 1on1
        If controller = "evaluation1on1" Then
            If action = "listemployee1on1" Then
                urls.Add(New BreadCrumbViewModel With {.name = "社員一覧", .url = GetCurrentURL()})
            ElseIf action = "listsheet" Then
                urls.Add(New BreadCrumbViewModel With {.name = "シート一覧", .url = GetCurrentURL()})
            ElseIf action = "settingsheet" Then
                urls.Add(New BreadCrumbViewModel With {.name = "シートの設定をする", .url = GetCurrentURL()})
            ElseIf action = "dashboard1on1" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ダッシュボード", .url = GetCurrentURL()})
            ElseIf action = "sheet1on1" Then
                urls.Add(New BreadCrumbViewModel With {.name = "1on1シート", .url = GetCurrentURL()})
            ElseIf action = "implementhistory" Then
                urls.Add(New BreadCrumbViewModel With {.name = "実施履歴", .url = GetCurrentURL()})
            ElseIf action = "gettodo" Then
                urls.Add(New BreadCrumbViewModel With {.name = "ToDo", .url = GetCurrentURL()})
            End If
        End If

        Return urls
    End Function

    Public Function GetURL(controller, action, Optional query = Nothing)
        If query Is Nothing Then
            Return "/" + controller + "/" + action
        Else
            Return "/" + controller + "/" + action + query
        End If
    End Function

    Public Function GetCurrentURL()
        Return "/" + controller + "/" + action + querystring
    End Function

    Public Function GetPreAction() As String
        Return pre1Action
    End Function
End Class
