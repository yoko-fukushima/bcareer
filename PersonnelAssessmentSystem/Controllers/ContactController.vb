Imports System.Threading.Tasks
Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

<CustomAuthorizeAdmin>
Public Class ContactController
    Inherits Controller

    Private ReadOnly contactService As ContactService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("ContactController")

    Sub New()
        contactService = New ContactService(db)
    End Sub

    ' [GET] お問い合わせ画面
    ' [GET] /Contact/SendMail
    '
    Public Async Function SendMail() As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Dim model = Await contactService.GetSendMailViewModelAsync(corpSEQ, userSEQ)

        Return View(model)
    End Function

    ' [-] お問い合わせ画面
    ' [POST] /Contact/SendMail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function SendMail(viewModel As ContactSendMailViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' メールを送信
        Await MailUtil.SendContactEmailAsync(viewModel)
        Await MailUtil.SendContactEmailReplyAsync(viewModel)
        Return Redirect("SendMailResult")
    End Function

    ' [GET] お問い合わせ結果画面
    ' [GET] /Contact/SendMailResult
    '
    Public Function SendMailResult() As ActionResult
        Return View()
    End Function
End Class
