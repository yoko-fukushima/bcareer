Imports System.Web.Optimization

Namespace AttributeExtension
    Public Class SaveGetRequestAttribute
        Inherits ActionFilterAttribute

        Public Overrides Sub OnActionExecuting(ByVal filterContext As ActionExecutingContext)
            Dim method = filterContext.HttpContext.Request.HttpMethod
            Dim nextUri = filterContext.HttpContext.Request.Url.AbsoluteUri
            Dim nextPath = New Uri(nextUri).AbsolutePath.ToLower()

            If method.ToLower() <> "get" Then
                Return
            End If

            ' 画像取得のリクエストは無視
            If New List(Of String) From {"/employeeprofile/image", "/notification/notifications"}.Contains(nextPath) Then
                Return
            End If

            ' 「総合評価シート」
            ' 　遷移元が「Home」・「お知らせ一覧」・「お知らせ」・「進捗管理」・「すべてのシートの承認／目標管理・コンピテンシーの評価」・「過去の評価対象者一覧」がある。
            If nextPath = "/" Or nextPath = "/home" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = Nothing
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = Nothing
            ElseIf nextPath = "/home/news" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = "お知らせ一覧"
            ElseIf nextPath = "/notification/notificationdetail" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = "お知らせ"
            ElseIf nextPath = "/personalprogress/progress" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = "進捗管理"
            ElseIf nextPath = "/reviewer/reviewer" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/reviewer/reviewerall" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/history/pastevaluation" Then
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("prePersonalTotalEvaluationRootName") = "過去の評価対象者一覧"
            End If

            ' 目標管理シート、コンピテンシーシート
            ' 　遷移元が「Home」・「お知らせ一覧」・「お知らせ」・「進捗管理」・「すべてのシートの承認／目標管理・コンピテンシーの評価」・「過去の評価対象者一覧」がある
            If nextPath = "/" Or nextPath = "/home" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = Nothing
                filterContext.HttpContext.Session("preEvaluationRootName") = Nothing
            ElseIf nextPath = "/home/news" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("preEvaluationRootName") = "お知らせ一覧"
            ElseIf nextPath = "/notification/notificationdetail" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("preEvaluationRootName") = "お知らせ"
            ElseIf nextPath = "/personalprogress/progress" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("preEvaluationRootName") = "進捗管理"
            ElseIf nextPath = "/reviewer/reviewer" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("preEvaluationRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/reviewer/reviewerall" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("preEvaluationRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/history/pastevaluation" Then
                filterContext.HttpContext.Session("preEvaluationRootUri") = nextUri
                filterContext.HttpContext.Session("preEvaluationRootName") = "過去の評価対象者一覧"
            End If

            ' コアバリューシート集計
            ' 　遷移元が「すべてのシートの承認／目標管理・コンピテンシーの評価」・「お知らせ一覧」・「お知らせ」・「過去の評価対象者一覧」がある。
            If nextPath = "/reviewer/reviewer" Then
                filterContext.HttpContext.Session("preCoreValueTotalRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueTotalRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/reviewer/reviewerall" Then
                filterContext.HttpContext.Session("preCoreValueTotalRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueTotalRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/home/news" Then
                filterContext.HttpContext.Session("preCoreValueTotalRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueTotalRootName") = "お知らせ一覧"
            ElseIf nextPath = "/notification/notificationdetail" Then
                filterContext.HttpContext.Session("preCoreValueTotalRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueTotalRootName") = "お知らせ"
            ElseIf nextPath = "/history/pastevaluation" Then
                filterContext.HttpContext.Session("preCoreValueTotalRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueTotalRootName") = "過去の評価対象者一覧"
            End If

            ' コアバリューシート
            ' 　遷移元が「Home」「お知らせ一覧」・「お知らせ」・「進捗管理」・「すべてのシートの承認／目標管理・コンピテンシーの評価」・「コアバリューの評価一覧」がある。
            If nextPath = "/" Or nextPath = "/home" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = Nothing
                filterContext.HttpContext.Session("preCoreValueRootName") = Nothing
            ElseIf nextPath = "/home/news" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueRootName") = "お知らせ一覧"
            ElseIf nextPath = "/notification/notificationdetail" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueRootName") = "お知らせ"
            ElseIf nextPath = "/personalprogress/progress" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueRootName") = "進捗管理"
            ElseIf nextPath = "/reviewer/reviewer" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/reviewer/reviewerall" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueRootName") = "すべてのシートの承認／目標管理・コンピテンシーの評価"
            ElseIf nextPath = "/corevalue/corevaluelist" Then
                filterContext.HttpContext.Session("preCoreValueRootUri") = nextUri
                filterContext.HttpContext.Session("preCoreValueRootName") = "コアバリューの評価一覧"
            End If

            ' 差戻
            ' 　遷移元が「コンピテンシーシート」・「目標管理シート」がある
            If nextPath = "/competency/competencysheet" Then
                filterContext.HttpContext.Session("preRemandRootUri") = nextUri
                filterContext.HttpContext.Session("preRemandRootName") = "コンピテンシーシート"
            ElseIf nextPath = "/target/targetsheet" Then
                filterContext.HttpContext.Session("preRemandRootUri") = nextUri
                filterContext.HttpContext.Session("preRemandRootName") = "目標管理シート"
            End If

            ' 目標管理シート詳細
            ' 　遷移元の目標管理シートの情報を必要とする
            If nextPath = "/target/targetsheet" Then
                filterContext.HttpContext.Session("preTargetRootUri") = nextUri
            End If

            Dim currentUri = filterContext.HttpContext.Session("currentUri")

            If currentUri Is Nothing Then
                filterContext.HttpContext.Session("currentUri") = nextUri
                Return
            Else
                filterContext.HttpContext.Session("pre1Uri") = currentUri
                filterContext.HttpContext.Session("currentUri") = nextUri
            End If

            ' 最新のURL情報を保存
            If nextPath = "/payment/payment" Then
                filterContext.HttpContext.Session("latestPaymentUri") = nextUri
            End If
            If nextPath = "/assessment/assessmentemployees" Then
                filterContext.HttpContext.Session("latestAssessmentEmployeesUri") = nextUri
            End If
            If nextPath = "/assessment/assessmentprogresses" Then
                filterContext.HttpContext.Session("latestAssessmentProgressesUri") = nextUri
            End If
            If nextPath = "/corpcompetency/competencies" Then
                filterContext.HttpContext.Session("latestCorpCompetencyUri") = nextUri
            End If
            If nextPath = "/assessment/assessment" Then
                filterContext.HttpContext.Session("latestAssessmentTopUri") = nextUri
            End If
            If nextPath = "/reviewer/reviewer" Then
                filterContext.HttpContext.Session("latestReviewerUri") = nextUri
            End If
        End Sub
    End Class
End Namespace
