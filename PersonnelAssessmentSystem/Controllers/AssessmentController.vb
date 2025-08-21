Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception

<Authorize>
Public Class AssessmentController
    Inherits Controller

    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentController")

    Sub New()
        careerPathService = New CareerPathService(db)
        assessmentService = New AssessmentService(db)
    End Sub

    ' [GET] アセスメント
    ' [GET] /Assessment/Assessment
    '
    <CustomAuthorizeAdmin>
    Public Async Function Assessment(Optional careerPathId As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await assessmentService.GetAssessmentAsync(corpSEQ, careerPathId)
        Return View(model)
    End Function

    ' [CREATE] アセスメント
    ' [POST] /Assessment/Assessment
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateAssessment(careerPathId As Integer, year As Integer, evaluationCount As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Await assessmentService.CreateAssessmentAsync(corpSEQ, careerPathId, year, evaluationCount)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Assessment", "Assessment", New With {careerPathId})
    End Function

    ' [DELETE] アセスメント
    ' [POST] /Assessment/DeleteAssessment
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteAssessment(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        Dim careerPathId = Await assessmentService.DeleteAssessmentAsync(assessmentEmployeeId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentEmployees", "Assessment", New With {careerPathId})
    End Function

    ' [GET] アセスメント 社員
    ' [GET] /Assessment/AssessmentEmployees
    '
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentEmployees(Optional careerPathId As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await assessmentService.ListAssessmentEmployeesAsync(corpSEQ, careerPathId)
        Return View(model)
    End Function

    ' [GET] アセスメント 社員
    ' [GET] /Assessment/AssessmentEmployee
    '
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentEmployee(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        Dim model = Await assessmentService.GetAssessmentEmployeeAsync(assessmentEmployeeId)

        Return View(model)
    End Function

    ' [UPDATE] アセスメント 社員
    ' [POST] /Assessment/AssessmentEmployee
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function AssessmentEmployee(viewModel As AssessmentEmployeePageViewModel) As Task(Of ActionResult)

        Dim model = Await assessmentService.GetAssessmentEmployeeAsync(viewModel.Employee.Id)

        Try
            ' 期初ステージに変動があったかを検知
            If viewModel.Employee.初期表示_期初ステージ <> -1 Then
                If viewModel.Employee.期初ステージ <> viewModel.Employee.初期表示_期初ステージ Then
                    ' ステージ変更がある場合はコンピテンシーなども変更させる処理を挟む
                    Dim sp As New PRC_COMPETENCY_MODIFIED
                    Call sp.CallStoredProcedure(model.Employee.キャリアパスId, viewModel.Employee.期初ステージ, model.Employee.Id, User.Identity.GetCorpId)
                End If
            End If

            ' 本更新処理
            Await assessmentService.UpdateAssessmentEmployeeAsync(viewModel.Employee)

        Catch ex As ErrorPageException
            viewModel.期初ステージ一覧 = model.期初ステージ一覧
            viewModel.期初ランク一覧 = model.期初ランク一覧
            viewModel.給与一覧 = model.給与一覧
            viewModel.賞与一覧 = model.賞与一覧
            viewModel.固定手当一覧 = model.固定手当一覧
            viewModel.連動手当一覧 = model.連動手当一覧
            viewModel.役職一覧 = model.役職一覧
            viewModel.部署一覧 = model.部署一覧
            viewModel.評価者一覧 = model.評価者一覧

            ViewBag.ErrorMessage = ex.Message
            Return View(model)
        End Try

        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Dim a = Await assessmentService.GetAssessmentEmployeeDbAsync(viewModel.Employee.Id)
        Return RedirectToAction("AssessmentEmployees", "Assessment", New With {.careerPathId = a.キャリアパスId})
    End Function

    ' [CREATE] アセスメント 社員
    ' [POST] /Assessment/CreateAssessmentEmployees
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateAssessmentEmployees(careerPathId As Integer) As Task(Of ActionResult)
        Await assessmentService.CreateAssessmentEmployeesAllAsync(careerPathId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentEmployees", "Assessment", New With {careerPathId})
    End Function

    ' [CREATE] アセスメント 社員
    ' [POST] /Assessment/CreateAssessmentEmployee
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateAssessmentEmployee(careerPathId As Integer, userSEQ As Integer) As Task(Of ActionResult)
        Await assessmentService.CreateAssessmentEmployeeAsync(careerPathId, userSEQ)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentEmployees", "Assessment", New With {careerPathId})
    End Function

    ' [GET] アセスメント 社員 360度評価
    ' [GET] /Assessment/AssessmentEmployeeCoreValue
    '
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentEmployeeCoreValue(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        Dim model = Await assessmentService.GetAssessmentEmployeeCoreValueAsync(assessmentEmployeeId)
        Return View(model)
    End Function

    ' [CREATE] アセスメント 社員
    ' [POST] /Assessment/AssessmentEmployeeCoreValue
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function AssessmentEmployeeCoreValue(viewModel As AssessmentEmployeeCoreValuesViewModel) As Task(Of ActionResult)
        Await assessmentService.UpdateAssessmentEmployeeCoreValueAsync(viewModel)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentEmployee", "Assessment", New With {viewModel.AssessmentEmployeeId})
    End Function

    ' [GET] アセスメント 進捗一覧
    ' [GET] /Assessment/AssessmentProgresses
    '
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentProgresses(Optional careerPathId As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await assessmentService.ListAssessmentProgressesAsync(corpSEQ, careerPathId)
        Return View(model)
    End Function

    ' [GET] アセスメント 進捗
    ' [GET] /Assessment/AssessmentProgress
    '
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentProgress(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        Dim model = Await assessmentService.GetAssessmentProgressAsync(assessmentEmployeeId)
        Return View(model)
    End Function

    ' [UPDATE] アセスメント 進捗
    ' [POST] /Assessment/AssessmentProgress
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function AssessmentProgress(viewModel As AssessmentProgressPageViewModel) As Task(Of ActionResult)
        Await assessmentService.UpdateAssessmentProgressAsync(viewModel.Progress)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Dim a = Await assessmentService.GetAssessmentEmployeeDbAsync(viewModel.Progress.年度評価個人設定Id)
        Return RedirectToAction("AssessmentProgresses", "Assessment", New With {.careerPathId = a.キャリアパスId})
    End Function

    ' [UPDATE] アセスメント 進捗 再設定
    ' [POST] /Assessment/ReAssessment
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function ReAssessment(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        Await assessmentService.ReAssessmentAsync(assessmentEmployeeId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentProgress", "Assessment", New With {assessmentEmployeeId})
    End Function

    ' [CREATE] アセスメント 進捗
    ' [POST] /Assessment/CreateAssessmentProgresses
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateAssessmentProgresses(careerPathId As Integer) As Task(Of ActionResult)
        Dim uri = Request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Await assessmentService.CreateAssessmentProgressesAllAsync(careerPathId, uri)

        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentProgresses", "Assessment", New With {careerPathId})
    End Function

    ' [CREATE] アセスメント 社員
    ' [POST] /Assessment/CreateAssessmentProgress
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateAssessmentProgress(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        Dim uri = Request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Await assessmentService.CreateAssessmentProgressAsync(assessmentEmployeeId, uri)

        Dim a = Await assessmentService.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("AssessmentProgresses", "Assessment", New With {.careerPathId = a.キャリアパスId})
    End Function

    ' [GET] 目標管理インポート(画面表示)
    ' [GET] /Assessment/AssessmentImportCSV
    '
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentImportCSV(careerPathId As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await assessmentService.GetAssessmentImportAsync(corpSEQ, careerPathId)
        Return View(model)
    End Function

    ' [-] 目標管理インポート(ファイル入力処理)
    ' [POST] /Assessment/AssessmentImportCSV
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    <CustomAuthorizeAdmin>
    Public Async Function AssessmentImportCSV(viewModel As AssessmentImportCSVViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ファイルの選択の確認
        If viewModel.file Is Nothing Then
            TempData(Message.ERROR_MESSAGE_BOX) = "ファイルが選択されていません。"
            Return RedirectToAction("AssessmentImportCSV", "Assessment", New With {viewModel.CareerPathId})
        End If

        Dim service = New AssessmentImportCSVService(viewModel.file.InputStream, db)

        Try
            ' 一括挿入する
            Dim strMsg As String
            Dim corpSEQ = User.Identity.GetCorpId
            strMsg = Await service.Import(corpSEQ, viewModel.CareerPathId, viewModel.期)
            If strMsg = "" Then
                ' ビューを表示する
                TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Else
                ' ビューを表示する
                TempData(Message.ERROR_MESSAGE_BOX) = strMsg
            End If

            Return RedirectToAction("AssessmentImportCSV", "Assessment", New With {viewModel.CareerPathId})

        Catch ex As ErrorPageException
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("AssessmentImportCSV")
        End Try
    End Function
End Class