Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

<CustomAuthorizeAdmin>
Public Class CorpRoleController
    Inherits Controller

    Private ReadOnly corpSectionService As CorpSectionService
    Private ReadOnly corpPositionService As CorpPositionService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpRoleController")

    Sub New()
        corpSectionService = New CorpSectionService(db)
        corpPositionService = New CorpPositionService(db)
    End Sub

    ' [GET] 部署役職管理 部署
    ' [GET] /CorpRole/Section
    '
    Public Async Function Section() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId

        Dim model = Await corpSectionService.ListSectionAsync(corpSEQ)

        Return View(model)
    End Function

    ' [GET] 部署役職管理 部署
    ' [GET] /CorpRole/CreateSection
    '
    Public Async Function CreateSection() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId

        ' 0はダミーコード
        Dim viewModel = Await corpSectionService.GeEmptySectionDetailAsync(corpSEQ, 0)

        Return View("SectionDetail", viewModel)
    End Function

    ' [DELETE] 部署役職管理 部署
    ' [POST] /CorpRole/DeleteSection
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteSection(id As Integer) As Task(Of ActionResult)
        Try
            Await corpSectionService.DeleteSectionAsync(id)
            ' ビューを表示する
            TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
            Return RedirectToAction("Section")
        Catch ex As ErrorPageException
            ' ビューを表示する
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("Section")
        End Try
    End Function

    ' [GET] 部署役職管理 部署詳細
    ' [GET] /CorpRole/SectionDetail
    '
    Public Async Function SectionDetail(id As Integer) As Task(Of ActionResult)
        Dim model = Await corpSectionService.GetSectionAsync(id)

        Return View(model)
    End Function

    ' [UPDATE] 部署役職管理 部署詳細
    ' [POST] /CorpRole/SectionDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function SectionDetail(model As SectionDetailViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' 事業所SEQを取得
        Dim corpSEQ = User.Identity.GetCorpId

        ' リストを取得する
        Dim section = Await corpSectionService.GeEmptySectionDetailAsync(corpSEQ, model.部署コード)
        model.部署レベル一覧 = section.部署レベル一覧
        model.親部署コード一覧01 = section.親部署コード一覧01
        model.親部署コード一覧02 = section.親部署コード一覧02
        model.所属長一覧 = section.所属長一覧

        Await corpSectionService.UpdateOrCreateSectionAsync(corpSEQ, model)
        TempData(Message.INFO_MESSAGE_BOX) = "保存しました。"
        Return RedirectToAction("Section")
    End Function

    ' [GET] 部署役職管理 役職
    ' [GET] /CorpRole/Position
    '
    Public Async Function Position() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId

        Dim model = Await corpPositionService.ListPositionAsync(corpSEQ)

        Return View(model)
    End Function

    ' [GET] 部署役職管理 役職作成
    ' [GET] /CorpRole/CreatePosition
    '
    Public Function CreatePosition() As ActionResult
        Dim viewModel = corpPositionService.GeEmptySectionDetail()

        Return View("PositionDetail", viewModel)
    End Function

    ' [DELETE] 部署役職管理 部署
    ' [POST] /CorpRole/DeletePosition
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeletePosition(id As Integer) As Task(Of ActionResult)
        Try
            ' 部署を削除する
            Await corpPositionService.DeletePositionAsync(id)

            ' ビューを表示する
            TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
            Return RedirectToAction("Position")
        Catch ex As ErrorPageException
            ' ビューを表示する
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("Position")
        End Try
    End Function

    ' [GET] 部署役職管理 役職詳細
    ' [GET] /CorpRole/PositionDetail
    '
    Public Async Function PositionDetail(id As Integer) As Task(Of ActionResult)
        Try
            Dim model = Await corpPositionService.GetPositionAsync(id)
            Return View(model)
        Catch ex As ErrorPageException
            logger.Error(ex)
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("Position")
        End Try
    End Function

    ' [CREATE] 部署役職管理 役職詳細
    ' [POST] /CorpRole/PositionDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function PositionDetail(model As PositionDetailViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim corpSEQ = User.Identity.GetCorpId
        Await corpPositionService.UpdateOrCreatePositionAsync(corpSEQ, model)

        ' ビューを表示する
        TempData(Message.INFO_MESSAGE_BOX) = "保存しました。"
        Return RedirectToAction("Position")
    End Function

    ' [GET] 部署役職管理 部署詳細
    ' [GET] /CorpRole/SectionDetailJson
    '
    Public Async Function SectionDetailJson(id As Integer) As Task(Of ActionResult)
        Dim model = Await corpSectionService.GetSectionAsync(id)

        Return Json(model, JsonRequestBehavior.AllowGet)
    End Function
End Class
