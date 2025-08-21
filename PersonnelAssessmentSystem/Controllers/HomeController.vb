Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class HomeController
    Inherits System.Web.Mvc.Controller

    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("HomeController")
    Private ReadOnly homeService As HomeService
    Private ReadOnly notificationService As NotificationService

    Sub New()
        homeService = New HomeService(db)
        notificationService = New NotificationService(db)
    End Sub

    <Authorize>
    Async Function Index(Optional adminPermission As Boolean = False) As Threading.Tasks.Task(Of ActionResult)
        Dim v = New HomeViewModel With {
            .Notification = Nothing,
            .CareerPath = Nothing,
            .Progress = Nothing
        }

        If PolicyUtil.IsGeneral Then
            Dim corpSEQ = User.Identity.GetCorpId()
            Dim userSEQ = User.Identity.GetUserId()
            v = Await homeService.GetHomeAsync(corpSEQ, userSEQ)
        End If

        If PolicyUtil.IsAdminPermission OrElse PolicyUtil.IsAdmin Then
            PolicyUtil.SetSessionPermission(adminPermission)
            v.AdminPermission = adminPermission
        End If
        Return View(v)
    End Function

    <Authorize>
    Async Function News(Optional selectedFilter As String = "") As Threading.Tasks.Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId()
        Dim userSEQ = User.Identity.GetUserId()

        Dim isAdmin = HttpContext.Session("CurrentPermission")
        PolicyUtil.SetSessionPermission(isAdmin)

        Dim readFlg = Nothing

        Dim v = Await notificationService.ListNewsAsync(corpSEQ, userSEQ, readFlg, selectedFilter)

        Dim unreadCount = v.通知一覧.Count()

        For Each notification In v.通知一覧
            Select Case notification.Filter
                Case "approved"
                    notification.StatusIcon = $"<img src='{Url.Content("~/Content/img/notification/お知らせ.png")}' />"
                Case "reject"
                    notification.StatusIcon = $"<img src='{Url.Content("~/Content/img/notification/差し戻し.png")}' />"
                Case "request_approval"
                    notification.StatusIcon = $"<img src='{Url.Content("~/Content/img/notification/承認依頼.png")}' />"
                Case "start"
                    notification.StatusIcon = $"<img src='{Url.Content("~/Content/img/notification/評価開始.png")}' />"
                Case Else
                    notification.StatusIcon = ""
            End Select
        Next

        ViewBag.UnreadCount = unreadCount
        ViewBag.SelectedFilter = selectedFilter

        Return View(v)
    End Function

    <Authorize>
    <HttpPost>
    Async Function News(v As NotificationPageViewModel) As Threading.Tasks.Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId()
        Dim userSEQ = User.Identity.GetUserId()

        Dim r = Await notificationService.ListNewsAsync(corpSEQ, userSEQ)

        Dim unreadCount = r.通知一覧.Count()

        ViewBag.UnreadCount = unreadCount

        Return View(r)

    End Function

    <Authorize>
    Function ManualDownload() As ActionResult
        Dim isAdmin = HttpContext.Session("CurrentPermission")
        PolicyUtil.SetSessionPermission(isAdmin)
        Return View("ManualDownload")
    End Function

    <Authorize>
    Function ManualDownloadGeneral() As ActionResult
        Dim fileName As String = "【B-CAREER】ユーザーマニュアル(社員用).pdf"
        Dim relativePath As String = "manual\" & fileName

        Dim filePath As String = Server.MapPath("~\" & relativePath)

        Dim fileBytes As Byte() = IO.File.ReadAllBytes(filePath)
        Dim contentDisposition As String = "attachment; filename=" & HttpUtility.UrlEncode(fileName, Encoding.UTF8)

        Response.ClearContent()
        Response.ContentType = "application/octet-stream"
        Response.AddHeader("Content-Disposition", contentDisposition)
        Response.BinaryWrite(fileBytes)
        Response.Flush()
        Response.End()

        Return New EmptyResult()
    End Function

    <Authorize>
    Function ManualDownloadAdmin(Optional download As Boolean = False) As ActionResult
        Dim fileName As String = "【B-CAREER】ユーザーマニュアル(管理者用).pdf"
        Dim relativePath As String = "manual\" & fileName

        Dim filePath As String = Server.MapPath("~\" & relativePath)

        Dim fileBytes As Byte() = IO.File.ReadAllBytes(filePath)
        Dim contentDisposition As String = "attachment; filename=" & HttpUtility.UrlEncode(fileName, Encoding.UTF8)

        Response.ClearContent()
        Response.ContentType = "application/octet-stream"
        Response.AddHeader("Content-Disposition", contentDisposition)
        Response.BinaryWrite(fileBytes)
        Response.Flush()
        Response.End()

        Return New EmptyResult()
    End Function
End Class
