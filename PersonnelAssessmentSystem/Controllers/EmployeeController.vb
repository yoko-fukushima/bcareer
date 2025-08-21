Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension
Imports Microsoft.AspNet.Identity
Imports Microsoft.Owin

<CustomAuthorizeAdmin>
Public Class EmployeeController
    Inherits Controller

    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("EmployeeController")

    Sub New()
        employeeService = New EmployeeService(db)
    End Sub

    ' [GET] 社員管理シート
    ' [GET] /Employee/EmployeeSheet
    '
    Public Async Function EmployeeSheet(Optional sort As String = "id") As Task(Of ActionResult)
        ' 入力値検証
        sort = If(sort = "", "id", sort)
        If sort <> "id" And sort <> "position" And sort <> "section" Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await employeeService.ListEmployeesAsync(corpSEQ, sort, False)

        Return View(model)
    End Function

    ' [GET] 社員管理シート
    ' [GET] /Employee/EmployeeSheetRetirees
    '
    Public Async Function EmployeeSheetRetirees(year As Integer?, Optional sort As String = "id") As Task(Of ActionResult)
        ' 入力値検証
        If Not New List(Of String) From {"id", "position", "section"}.Contains(sort) Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await employeeService.ListEmployeesAsync(corpSEQ, sort, True, year)

        Return View(model)
    End Function

    ' [GET] 社員管理シート
    ' [POST] /Employee/EmployeeSheet
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function EmployeeSheet(viewModel As EmployeeViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModels = Await employeeService.GetExportEmployeeAsync(corpSEQ, viewModel)

        Dim service = New EmployeeExportCSVService()
        Dim csvString = service.ToStringModels(viewModels)
        Response.ContentEncoding = Encoding.GetEncoding("shift_jis")
        Response.ContentType = "application/octet-stream"
        Response.AddHeader("Content-Disposition", "attachment; filename=users.csv")
        Response.Write(csvString)
        Response.Flush()
        Response.End()

        Return New EmptyResult()

    End Function

    ' [GET] 社員管理シート詳細
    ' [GET] /Employee/EmployeeSheetDetail
    '
    Public Async Function EmployeeSheetDetail(userSEQ As Integer) As Task(Of ActionResult)
        ' モデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModel = Await employeeService.GetEmployeeAsync(corpSEQ, userSEQ)

        ' ビューを表示する
        Return View("EmployeeSheetDetail", viewModel)
    End Function

    Private Async Function SetEmployeeDetailViewModel(viewModel As EmployeeDetailViewModel) As Task
        Dim corpSEQ = User.Identity.GetCorpId
        Dim empty = Await employeeService.GeEmptyEmployeeDetailAsync(corpSEQ)
        viewModel.キャリアパス一覧 = empty.キャリアパス一覧
        viewModel.性別一覧 = empty.性別一覧
    End Function

    ' [UPDATE] 社員管理シート詳細
    ' [POST] /Employee/EmployeeSheetDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function EmployeeSheetDetail(viewModel As EmployeeDetailViewModel, operation As String) As Task(Of ActionResult)
        Dim pre1Action = New BreadCrumbUtil(Request, Session).GetPreAction()
        Dim redirectActionName As String

        If pre1Action = "employeesheetretirees" Then
            redirectActionName = "EmployeeSheetRetirees"
        Else
            redirectActionName = "EmployeeSheet"
        End If

        If viewModel.退職年月日 Is Nothing AndAlso viewModel.退職理由 IsNot Nothing Then
            ModelState.AddModelError("退職年月日", "ユーザ退職年月日を入力してください。")
        End If

        Dim corpSEQ = User.Identity.GetCorpId

        ' 入力値を確認する
        If Not ModelState.IsValid Then
            viewModel = Await employeeService.GetEmployeeAsync(corpSEQ, viewModel.UserSEQ)
            Return View(viewModel)
        End If


        If operation = "save" Then
            ' 保存の場合
            If viewModel.メール受信区分 = G.EMAIL_CATEGORY_ENABLE And viewModel.メールアドレス = Nothing Then
                Throw New ErrorPageException("メールアドレスが指定されていません。")
            End If

            Dim prevUserSEQ = viewModel.UserSEQ

            ' - 保存
            Dim updatedViewModel = Await employeeService.UpdateOrCreateEmployeeAsync(corpSEQ, HttpContext, viewModel)

            ' - ビュー表示
            If prevUserSEQ = 0 Then
                ' 新規作成の場合
                TempData(Message.INFO_MESSAGE_BOX) = "社員を登録しました。"
                Return RedirectToAction(redirectActionName)
            Else
                ' 上書き保存の場合
                TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
                Return RedirectToAction(redirectActionName)
            End If

        ElseIf operation = "delete" Then
            ' 削除の場合
            If viewModel.UserSEQ = 0 Then
                Throw New ErrorPageException("削除できません。")
            End If

            ' - 削除
            Await employeeService.DeleteEmployeeDetailAsync(viewModel.UserSEQ)

            ' - ビュー表示
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction(redirectActionName)

        ElseIf operation = "send" Then
            ' メール送信の場合
            If viewModel.UserSEQ = 0 Then
                Throw New ErrorPageException("保存してから実行してください。")
            End If

            ' - メール指定チェック
            If viewModel.メール受信区分 = G.EMAIL_CATEGORY_ENABLE And viewModel.メールアドレス = Nothing Then
                Throw New ErrorPageException("メールアドレスが指定されていません。")
            End If

            ' - 更新
            Dim updatedViewModel = Await employeeService.UpdateOrCreateEmployeeAsync(corpSEQ, HttpContext, viewModel)

            ' - メール送信
            Await employeeService.SendEmployeeAsync(corpSEQ, Request, updatedViewModel.UserSEQ)

            ' - ビュー表示
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction(redirectActionName)
        ElseIf operation = "pdf" Then
            ' PDF出力の場合
            If viewModel.UserSEQ = 0 Then
                Throw New ErrorPageException("保存してから実行してください。")
            End If

            ' - PDF対象を取得
            Dim employeePDFDetail = Await employeeService.GetEmployeePDFDetailAsync(corpSEQ, viewModel.UserSEQ)

            ' - PDFを返す
            Response.ContentType = "application/pdf"
            Response.AddHeader("content-disposition", "attachment; filename=" + employeePDFDetail.UserName + ".pdf")
            ' - createUserPdf内でoutputStreamがクローズされる。
            PdfUtil.CreateUserPdf(Response.OutputStream, employeePDFDetail)

            ' - ビュー表示
            Await SetEmployeeDetailViewModel(viewModel)
            Return View(viewModel)
        End If

        Return RedirectToAction(redirectActionName)
    End Function

    ' [GET] 社員管理シート詳細
    ' [GET] /Employee/CreateEmployeeSheetDetail
    '
    Public Async Function CreateEmployeeSheetDetail() As Task(Of ActionResult)
        ' モデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId()
        Dim viewModel = Await employeeService.GeEmptyEmployeeDetailAsync(corpSEQ)

        ' ビューを表示する
        Return View("EmployeeSheetDetail", viewModel)
    End Function

    ' [GET] 社員管理(ファイル出力処理)
    ' [GET] /Employee/RemindEmployeeRegistration
    '
    Public Async Function RemindEmployeeRegistration() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModel = Await employeeService.ListEmployeesAsync(corpSEQ)

        Return View(viewModel)
    End Function

    ' [-] 社員管理(ファイル出力処理)
    ' [POST] /Employee/RemindEmployeeRegistration
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function RemindEmployeeRegistrationExec() As Task(Of ActionResult)
        ' メールを送信する
        Dim corpSEQ = User.Identity.GetCorpId
        Await employeeService.SendEmployeesAsync(corpSEQ, Request)

        ' PDF送信対象を取得する
        Dim employeesForPDF = Await employeeService.ListEmployeePDFAsync(corpSEQ)

        ' ZIPファイルを出力する
        Response.ContentType = "application/x-zip-compressed"
        Response.AddHeader("content-disposition", "attachment; filename=users.zip")
        PdfUtil.CreateUsersZip(Response.OutputStream, employeesForPDF)
        Response.Flush()
        Response.End()

        Return New EmptyResult()
    End Function

    ' [GET] 社員管理(ファイル入力処理)
    ' [GET] /Employee/EmployeeImportCSV
    '
    Public Function EmployeeImportCSV() As ActionResult
        Return View(New EmployeeImportCSVViewModel())
    End Function

    ' [-] 社員管理(ファイル入力処理)
    ' [POST] /Employee/EmployeeImportCSV
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function EmployeeImportCSV(viewModel As EmployeeImportCSVViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        ' ファイルの選択の確認
        If viewModel.file Is Nothing Then
            TempData(Message.ERROR_MESSAGE_BOX) = "ファイルが選択されていません。"
            Return RedirectToAction("EmployeeImportCSV")
        End If

        Dim service = New EmployeeImportCSVService(viewModel.file.InputStream, db)

        Try
            ' 一括挿入する
            Dim corpSEQ = User.Identity.GetCorpId
            Dim userSEQ = User.Identity.GetUserId
            Await service.Import(corpSEQ, userSEQ, HttpContext)

            ' ビューを表示する
            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("EmployeeImportCSV")
        Catch ex As ErrorPageException
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("EmployeeImportCSV")
        End Try
    End Function

    ' [GET] 権限管理シート
    ' [GET] /Employee/PermissionEmployee
    Public Async Function PermissionEmployee(Optional sortCondition As String = Nothing) As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModels = New EmployeeViewModel()
        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewModels.SortFields.Add(field)
                    viewModels.SortOrders.Add(order)
                End If
            Next
        End If

        If Not String.IsNullOrEmpty(sortCondition) Then
            viewModels.FilterAllColumn = sortCondition
        End If

        Dim model = Await employeeService.ListEmployeesPermissionAsync(corpSEQ, viewModels)

        Return View(model)
    End Function

    ' [UPDATE] 権限管理シート
    ' [POST] /Employee/UpdatePermissionEmployee
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function UpdatePermissionEmployee(viewModel As EmployeeViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim corpSEQ = User.Identity.GetCorpId
        Await employeeService.UpdatePermissionAsync(corpSEQ, viewModel, False)
        Return RedirectToAction("PermissionEmployee")
    End Function

    ' [GET] 社員管理シート詳細
    ' [GET] /Employee/PermissionEmployeeSheetDetail
    Public Async Function PermissionEmployeeSheetDetail(Optional sortCondition As String = Nothing) As Task(Of ActionResult)
        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim viewModels = New EmployeeViewModel()
        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewModels.SortFields.Add(field)
                    viewModels.SortOrders.Add(order)
                End If
            Next
        End If

        If Not String.IsNullOrEmpty(sortCondition) Then
            viewModels.FilterAllColumn = sortCondition
        End If

        Dim model = Await employeeService.ListEmployeesPermissionAsync(corpSEQ, viewModels)

        Return View("PermissionEmployeeSheetDetail", model)
    End Function

    ' [UPDATE] 権限管理シート
    ' [POST] /Employee/UpdatePermissionEmployeeSheetDetail
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function UpdatePermissionEmployeeSheetDetail(viewModel As EmployeeViewModel) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim corpSEQ = User.Identity.GetCorpId
        Await employeeService.UpdatePermissionAsync(corpSEQ, viewModel, True)
        Return RedirectToAction("PermissionEmployeeSheetDetail")
    End Function
End Class
