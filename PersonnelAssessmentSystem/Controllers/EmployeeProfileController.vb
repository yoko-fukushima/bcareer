Imports Microsoft.AspNet.Identity
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class EmployeeProfileController
    Inherits Controller

    Private ReadOnly logger As ILog = LogManager.GetLogger("EmployeeProfileController")
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly userService As New UserService(db)

    ' [GET] 社員画像 インポート
    ' [GET] /EmployeeProfile/ImportImage
    '
    Public Function ImportImage() As ActionResult
        ' ユーザSEQを取得する
        Dim userSEQ = User.Identity.GetUserId()

        Dim isAdmin = HttpContext.Session("CurrentPermission")
        PolicyUtil.SetSessionPermission(isAdmin)

        ' ユーザモデルを設定する
        Dim model = New ImportImageViewModel With {
            .userSEQ = userSEQ
        }

        Return View(model)
    End Function

    ' [UPDATE] 社員画像 インポート
    ' [POST] /EmployeeProfile/ImportImage
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Function ImportImage(viewModel As ImportImageViewModel) As ActionResult
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ファイルの選択の確認
        If viewModel.file Is Nothing Then
            TempData(Message.ERROR_MESSAGE_BOX) = "ファイルが選択されていません。"
            Return RedirectToAction("ImportImage")
        End If

        ' ユーザSEQを取得する
        Dim userSEQ = User.Identity.GetUserId()

        ' 保存先のパス
        Dim path = Hosting.HostingEnvironment.MapPath("~/App_Data/img/employees/" + userSEQ + ".xxx")
        viewModel.file.SaveAs(path)

        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return Redirect("/")
    End Function

    ' [GET] 社員画像 プロファイル
    ' [GET] /EmployeeProfile/Image
    '
    Public Async Function Image(userSEQ As Integer) As Task(Of ActionResult)
        ' ユーザSEQを取得する
        Dim loginUserSEQ = User.Identity.GetUserId()

        ' アクセス権を確認する
        Dim show = False
        If User.IsInRole("Admin") Then
            Dim user = Await userService.GetUserAsync(userSEQ)
            show = PolicyUtil.IsSameCorp(user.事業所SEQ)
        Else
            show = PolicyUtil.IsSameUser(userSEQ)
        End If

        If Not show Then
            Return New EmptyResult()
        End If

        ' 保存先のパス
        Dim path = Hosting.HostingEnvironment.MapPath("~/App_Data/img/employees/" + userSEQ.ToString() + ".xxx")

        If Not System.IO.File.Exists(path) Then
            path = Hosting.HostingEnvironment.MapPath("~/App_Data/img/employees/noimage.png")
        End If

        Dim url = Server.UrlEncode(userSEQ.ToString() + ".xxx")
        Dim f = File(path, "application/octet-stream", url)

        ' 画像を返す
        Return f
    End Function

    ' [GET] 社員 
    ' [GET] /EmployeeProfile/CurrentAssessment
    '
    Public Async Function CurrentAssessment() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId()
        Dim v = Await userService.GetEmployeeCurrentAssessmentAsync(corpSEQ, userSEQ)

        Return View(v)
    End Function

    ' [-] 社員
    ' [POST] /EmployeeProfile/CurrentAssessment
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CurrentAssessment(viewModel As EmployeeCurrentAssessmentViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim userSEQ = User.Identity.GetUserId()
        Await userService.UpdateEmployeeCurrentAssessmentAsync(viewModel.CareerPathId, viewModel.UserSEQ)

        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return Redirect("/")
    End Function

    ' [GET] キャリアパス 変更
    ' [GET] /EmployeeProfile/ChangeAssessment
    '
    Public Async Function ChangeAssessment(careerPathId As Integer) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId()
        Await userService.UpdateEmployeeCurrentAssessmentAsync(careerPathId, userSEQ)

        TempData(Message.INFO_MESSAGE_BOX) = "評価対象の年度と回数を変更しました。"
        Return RedirectToAction("Progress", "PersonalProgress", New With {careerPathId, userSEQ})
    End Function

    ' [GET] 全画像
    ' [GET] /EmployeeProfile/AllImage
    '
    Public Function AllImage(userSEQ As Integer) As ActionResult
        ' 保存先のパス
        Dim path = Hosting.HostingEnvironment.MapPath("~/App_Data/img/employees/" + userSEQ.ToString() + ".xxx")

        If Not System.IO.File.Exists(path) Then
            path = Hosting.HostingEnvironment.MapPath("~/App_Data/img/employees/noimage.png")
        End If

        Dim url = Server.UrlEncode(userSEQ.ToString() + ".xxx")
        Dim f = File(path, "application/octet-stream", url)

        ' 画像を返す
        Return f
    End Function
End Class

