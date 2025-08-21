Imports System.Data.Entity.Migrations
Imports System.Threading.Tasks
Imports log4net
Imports Microsoft.AspNet.Identity
Imports Org.BouncyCastle.Asn1
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class Evaluation1on1Controller
    Inherits Controller

    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly evaluation1on1Service As Evaluation1on1Service
    Private ReadOnly listSheetService As ListSheetService
    Private ReadOnly toDoService As ToDoService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("Evaluation1on1Controller")
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSectionSQL As CorpSectionSQL
    Private ReadOnly corpPositionSQL As CorpPositionSQL

    Sub New()
        employeeService = New EmployeeService(db)
        evaluation1on1Service = New Evaluation1on1Service(db)
        userSQL = New UserSQL(db)
        corpSectionSQL = New CorpSectionSQL(db)
        corpPositionSQL = New CorpPositionSQL(db)
        listSheetService = New ListSheetService(db)
        toDoService = New ToDoService(db)
        userSQL = New UserSQL(db)
        corpPositionSQL = New CorpPositionSQL(db)

    End Sub

    'sort condition is name model, constant mapper name with name table header 
    Public Const SORT_STAFF_NO_MODEL As String = "社員番号"
    Public Const SORT_STAFF_NO_DISPLAY As String = "No"

    Public Const SORT_STAFF_NAME_MODEL As String = "氏名"
    Public Const SORT_STAFF_NAME_DISPLAY As String = "社員名"

    Public Const SORT_SECTION_MODEL As String = "所属部署"
    Public Const SORT_SECTION_DISPLAY As String = "部署"

    Public Const SORT_POSITION_MODEL As String = "役職"
    Public Const SORT_POSITION_DISPLAY As String = "役職"

    Public Const SORT_STATUS_MODEL As String = "Status"
    Public Const SORT_STATUS_DISPLAY As String = "ステータス"

    Public Const SORT_DATE_IMPLEMENTATION As String = "実施予定日"
    Public Const SORT_DATE_IMPLEMENTATION_DISPLAY As String = "実施日時"

    Public Const SORT_DUE_DATE_MODEL As String = "DueDate"
    Public Const SORT_DUE_DATE_DISPLAY As String = "期限"

    Public Const SORT_CONTENT_MODEL As String = "Content"
    Public Const SORT_CONTENT_DISPLAY As String = "内容"

    ' [GET] 社員管理シート
    ' [GET] /Evaluation1on1/ListEmployee1on1
    '
    Public Async Function ListEmployee1on1(Optional viewModel As EmployeeViewModel = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing) As Task(Of ActionResult)
        ' ビューモデルを取得する

        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Dim userInfo = Await userSQL.GetUserDbAsync(userSEQ)
        If Not PolicyUtil.IsOneOnOnePermission() Then
            Throw New ResourceNotFoundException("権限がありません")
        End If
        Dim formatTargetPeriodDate As EmployeeViewModel
        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            viewModel.DateFrom = formatTargetPeriodDate.DateFrom
            viewModel.DateTo = formatTargetPeriodDate.DateTo
        ElseIf viewModel IsNot Nothing AndAlso viewModel.DateFrom IsNot Nothing AndAlso viewModel.DateTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(viewModel.DateFrom, viewModel.DateTo)
            viewModel.DateFrom = formatTargetPeriodDate.DateFrom
            viewModel.DateTo = formatTargetPeriodDate.DateTo
        Else
            viewModel.DateFrom = DateTime.Now.ToString("yyyy/MM")
            viewModel.DateTo = DateTime.Now.ToString("yyyy/MM")
        End If

        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4 ' Max item sort 
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewModel.SortFields.Add(field)
                    viewModel.SortOrders.Add(order)
                End If
            Next
        End If

        Dim model = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, viewModel)
        If viewModel.SortFields.Count > 0 Then
            Dim modifiedSortFields = viewModel.SortFields.Select(Function(field)
                                                                     If field = SORT_STAFF_NO_MODEL Then
                                                                         Return SORT_STAFF_NO_DISPLAY
                                                                     ElseIf field = SORT_STAFF_NAME_MODEL Then
                                                                         Return SORT_STAFF_NAME_DISPLAY
                                                                     ElseIf field = SORT_SECTION_MODEL Then
                                                                         Return SORT_SECTION_DISPLAY
                                                                     ElseIf field = SORT_POSITION_MODEL Then
                                                                         Return SORT_POSITION_DISPLAY
                                                                     Else
                                                                         Return field
                                                                     End If
                                                                 End Function).ToList()

            Dim result As New List(Of String)

            For i As Integer = 0 To viewModel.SortFields.Count - 1
                result.Add(modifiedSortFields(i) & " " & viewModel.SortOrders(i))
            Next
            model.Sort = String.Join(", ", result)
        End If
        If Not (TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing) Then
            model.DateFrom = DateTime.Now.ToString("yyyy/MM")
            model.DateTo = DateTime.Now.ToString("yyyy/MM")
        Else
            model.DateFrom = viewModel.DateFrom
            model.DateTo = viewModel.DateTo
        End If

        model.FilterId = viewModel.FilterId
        model.FilterName = viewModel.FilterName
        model.FilterPosition = viewModel.FilterPosition
        model.FilterSection = viewModel.FilterSection

        ViewBag.is1on1 = True
        ViewBag.targetPeriodFrom = model.DateFrom
        ViewBag.targetPeriodTo = model.DateTo

        Return View(model)
    End Function

    ' [GET] シート一覧
    ' [GET] /Evaluation1on1/ListSheet
    '
    Public Async Function ListSheet(Optional userSEQ As Integer = 0, Optional vModel As SheetEvaluationManagementPageViewModel = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        If Not PolicyUtil.IsOneOnOnePermission() Then
            Throw New ResourceNotFoundException("権限がありません")
        End If
        vModel.isHistory = False
        Dim formatTargetPeriodDate As EmployeeViewModel
        If vModel.EmployeeViewModel Is Nothing Then
            vModel.EmployeeViewModel = New EmployeeViewModel()
        End If
        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            vModel.EmployeeViewModel.DateFrom = formatTargetPeriodDate.DateFrom
            vModel.EmployeeViewModel.DateTo = formatTargetPeriodDate.DateTo
        ElseIf vModel.EmployeeViewModel IsNot Nothing AndAlso vModel.EmployeeViewModel.DateFrom IsNot Nothing AndAlso vModel.EmployeeViewModel.DateTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(vModel.EmployeeViewModel.DateFrom, vModel.EmployeeViewModel.DateTo)
            vModel.EmployeeViewModel.DateFrom = formatTargetPeriodDate.DateFrom
            vModel.EmployeeViewModel.DateTo = formatTargetPeriodDate.DateTo
        Else
            vModel.EmployeeViewModel.DateFrom = DateTime.Now.ToString("yyyy/MM")
            vModel.EmployeeViewModel.DateTo = DateTime.Now.ToString("yyyy/MM")
        End If


        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 5 ' Max item sort 
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    vModel.SortFields.Add(field)
                    vModel.SortOrders.Add(order)
                End If
            Next
        End If

        Dim model = Await listSheetService.SheetEvaluationManagement(corpSEQ, userSEQ, vModel)
        model.FilterByTime = vModel.FilterByTime
        model.FilterByMentor = vModel.FilterByMentor
        model.FilterByStatus = vModel.FilterByStatus
        If vModel.SortFields.Count > 0 Then
            Dim modifiedSortFields = vModel.SortFields.Select(Function(field)
                                                                  If field = SORT_STATUS_MODEL Then
                                                                      Return SORT_STATUS_DISPLAY
                                                                  ElseIf field = SORT_DATE_IMPLEMENTATION Then
                                                                      Return SORT_DATE_IMPLEMENTATION_DISPLAY
                                                                  Else
                                                                      Return field
                                                                  End If
                                                              End Function).ToList()
            Dim result As New List(Of String)

            For i As Integer = 0 To vModel.SortFields.Count - 1
                result.Add(modifiedSortFields(i) & " " & vModel.SortOrders(i))
            Next
            model.Sort = String.Join(", ", result)
        End If
        If model.EmployeeViewModel Is Nothing Then
            model.EmployeeViewModel = New EmployeeViewModel()
        End If
        If Not (TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing) Then
            model.EmployeeViewModel.DateFrom = DateTime.Now.ToString("yyyy/MM")
            model.EmployeeViewModel.DateTo = DateTime.Now.ToString("yyyy/MM")
        Else
            model.EmployeeViewModel.DateFrom = vModel.EmployeeViewModel.DateFrom
            model.EmployeeViewModel.DateTo = vModel.EmployeeViewModel.DateTo
        End If
        ViewBag.is1on1 = True
        ViewBag.targetPeriodFrom = vModel.EmployeeViewModel.DateFrom
        ViewBag.targetPeriodTo = vModel.EmployeeViewModel.DateTo
        Return View(model)
    End Function

    ' [GET] 社員履歴管理シート
    ' [GET] /Evaluation1on1/ImplementHistory
    '
    Public Async Function ImplementHistory(Optional viewSheetMasterModel As SheetMasterViewModel = Nothing, Optional selectedUserId As String = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing) As Task(Of ActionResult)
        If Not PolicyUtil.IsOneOnOnePermission() Then
            Throw New ResourceNotFoundException("権限がありません")
        End If
        Dim userSEQ = HttpContext.User.Identity.GetUserId
        Dim corpSEQ As Integer
        Dim position As PositionDetailViewModel
        Dim section As SectionDetailViewModel
        Dim userInfo As ApplicationUser
        Dim dateFrom As String
        Dim dateTo As String
        Dim formatTargetPeriodDate As EmployeeViewModel
        If viewSheetMasterModel.SheetEvaluationManagements Is Nothing Then
            viewSheetMasterModel.SheetEvaluationManagements = New SheetEvaluationManagementPageViewModel()
        End If

        If viewSheetMasterModel.SheetEvaluationManagements.EmployeeViewModel Is Nothing Then
            viewSheetMasterModel.SheetEvaluationManagements.EmployeeViewModel = New EmployeeViewModel()
        End If
        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
        ElseIf viewSheetMasterModel.EmployeeViewModel IsNot Nothing AndAlso viewSheetMasterModel.EmployeeViewModel.DateFrom IsNot Nothing AndAlso viewSheetMasterModel.EmployeeViewModel.DateTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(viewSheetMasterModel.EmployeeViewModel.DateFrom, viewSheetMasterModel.EmployeeViewModel.DateTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
        Else
            dateFrom = DateTime.Now.ToString("yyyy/MM")
            dateTo = DateTime.Now.ToString("yyyy/MM")
        End If
        If selectedUserId = Nothing Then
            userInfo = Await userSQL.GetUserDbAsync(userSEQ)
            corpSEQ = userInfo.事業所SEQ
            section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
            position = Await corpPositionSQL.GetPositionAsync(corpSEQ)
        Else
            userInfo = Await userSQL.GetUserDbAsync(selectedUserId)
            corpSEQ = userInfo.事業所SEQ
            section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
            position = Await corpPositionSQL.GetPositionAsync(corpSEQ)
        End If

        Dim sheetMasterViewModel As SheetMasterViewModel = Nothing
        sheetMasterViewModel = New SheetMasterViewModel()
        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4 ' Max item sort 
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewSheetMasterModel.SheetEvaluationManagements.SortFields.Add(field)
                    viewSheetMasterModel.SheetEvaluationManagements.SortOrders.Add(order)
                End If
            Next
        End If

        sheetMasterViewModel = Await evaluation1on1Service.GetSheetMasterViewModel1on1Async(corpSEQ, userSEQ, Nothing, selectedUserId, dateFrom, dateTo)
        sheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        sheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        viewSheetMasterModel.SheetEvaluationManagements.EmployeeViewModel.DateFrom = dateFrom
        viewSheetMasterModel.SheetEvaluationManagements.EmployeeViewModel.DateTo = dateTo
        Dim employeeViewModel = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, sheetMasterViewModel.EmployeeViewModel)
        viewSheetMasterModel.SheetEvaluationManagements.EmployeeViewModel.DateFrom = dateFrom
        viewSheetMasterModel.SheetEvaluationManagements.EmployeeViewModel.DateTo = dateTo
        employeeViewModel.FilterId = sheetMasterViewModel.EmployeeViewModel.FilterId
        employeeViewModel.FilterName = sheetMasterViewModel.EmployeeViewModel.FilterName
        employeeViewModel.FilterPosition = sheetMasterViewModel.EmployeeViewModel.FilterPosition
        employeeViewModel.FilterSection = sheetMasterViewModel.EmployeeViewModel.FilterSection
        sheetMasterViewModel.EmployeeViewModel = employeeViewModel
        sheetMasterViewModel.EmployeeViewModel.シート登録 = sheetMasterViewModel.SheetEvaluationManagements.SheetEvaluationManagementNoneList
        Dim model As SheetEvaluationManagementPageViewModel
        viewSheetMasterModel.SheetEvaluationManagements.isHistory = True
        If selectedUserId IsNot Nothing Then
            model = Await listSheetService.SheetEvaluationManagement(corpSEQ, CInt(selectedUserId), viewSheetMasterModel.SheetEvaluationManagements)
        Else
            model = Await listSheetService.SheetEvaluationManagement(corpSEQ, userSEQ, viewSheetMasterModel.SheetEvaluationManagements)
        End If

        sheetMasterViewModel.SheetEvaluationManagements = model
        ViewBag.isHistory = True
        model.isHistory = True

        model.FilterByTime = viewSheetMasterModel.SheetEvaluationManagements.FilterByTime
        model.FilterByMentor = viewSheetMasterModel.SheetEvaluationManagements.FilterByMentor
        model.FilterByStatus = viewSheetMasterModel.SheetEvaluationManagements.FilterByStatus

        sheetMasterViewModel.Name = userInfo.姓 & " " & userInfo.名
        sheetMasterViewModel.DateStart = ConvertToJapaneseEra(userInfo.入社年月日)
        sheetMasterViewModel.JoinDate = userInfo.入社年月日
        If selectedUserId IsNot Nothing Then
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, selectedUserId)
            sheetMasterViewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = selectedUserId).所属部署
            sheetMasterViewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = selectedUserId).役職
        Else
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, userSEQ)
            sheetMasterViewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).所属部署
            sheetMasterViewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).役職
        End If

        If viewSheetMasterModel.SheetEvaluationManagements.SortFields.Count > 0 Then
            Dim modifiedSortFields = viewSheetMasterModel.SheetEvaluationManagements.SortFields.
                Select(Function(field)
                           If field = SORT_STATUS_MODEL Then
                               Return SORT_STATUS_DISPLAY
                           ElseIf field = SORT_DATE_IMPLEMENTATION Then
                               Return SORT_DATE_IMPLEMENTATION_DISPLAY
                           Else
                               Return field
                           End If
                       End Function).ToList()

            Dim result As New List(Of String)

            For i As Integer = 0 To viewSheetMasterModel.SheetEvaluationManagements.SortFields.Count - 1
                result.Add(modifiedSortFields(i) & " " & viewSheetMasterModel.SheetEvaluationManagements.SortOrders(i))
            Next
            model.Sort = String.Join(", ", result)
        End If

        sheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        sheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        ViewBag.targetPeriodFrom = dateFrom
        ViewBag.targetPeriodTo = dateTo

        ViewBag.isDashboard1on1 = True
        ViewBag.is1on1 = True
        ViewBag.selectedUserId = selectedUserId

        Return View(sheetMasterViewModel)
    End Function

    ' [POST] 社員履歴管理シート
    ' [POST] /Evaluation1on1/UpdateImplementHistory
    '
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function UpdateImplementHistory(operation_history As String, viewModel As SheetMasterViewModel) As Task(Of ActionResult)
        Await listSheetService.UpdateStatus(viewModel, operation_history)

        Return RedirectToAction("ImplementHistory", "Evaluation1on1", New With {.selectedUserId = viewModel.selectedUserId, .TargetPeriodFrom = viewModel.EmployeeViewModel.DateFrom, .TargetPeriodTo = viewModel.EmployeeViewModel.DateTo})
    End Function

    ' [GET] GetToDo
    ' [GET] /Evaluation1on1/GetToDo
    '
    Public Async Function GetToDo(Optional viewSheetMasterModel As SheetMasterViewModel = Nothing, Optional selectedUserId As String = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing) As Task(Of ActionResult)
        If Not PolicyUtil.IsOneOnOnePermission() Then
            Throw New ResourceNotFoundException("権限がありません")
        End If
        Dim userSEQ = HttpContext.User.Identity.GetUserId
        Dim corpSEQ As Integer
        Dim position As PositionDetailViewModel
        Dim section As SectionDetailViewModel
        Dim userInfo As ApplicationUser
        Dim dateFrom As String
        Dim dateTo As String
        Dim formatTargetPeriodDate As EmployeeViewModel
        If viewSheetMasterModel.TaskManagement Is Nothing Then
            viewSheetMasterModel.TaskManagement = New TaskManagementPageViewModel()
        End If
        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
        ElseIf viewSheetMasterModel.EmployeeViewModel IsNot Nothing AndAlso viewSheetMasterModel.EmployeeViewModel.DateFrom IsNot Nothing AndAlso viewSheetMasterModel.EmployeeViewModel.DateTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(viewSheetMasterModel.EmployeeViewModel.DateFrom, viewSheetMasterModel.EmployeeViewModel.DateTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
        Else
            dateFrom = DateTime.Now.ToString("yyyy/MM")
            dateTo = DateTime.Now.ToString("yyyy/MM")
        End If
        If selectedUserId = Nothing Then
            userInfo = Await userSQL.GetUserDbAsync(userSEQ)
            corpSEQ = userInfo.事業所SEQ
            section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
            position = Await corpPositionSQL.GetPositionAsync(corpSEQ)
        Else
            userInfo = Await userSQL.GetUserDbAsync(selectedUserId)
            corpSEQ = userInfo.事業所SEQ
            section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
            position = Await corpPositionSQL.GetPositionAsync(corpSEQ)
        End If

        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4 ' Max item sort 
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewSheetMasterModel.TaskManagement.SortFields.Add(field)
                    viewSheetMasterModel.TaskManagement.SortOrders.Add(order)
                End If
            Next
        End If
        Dim sheetMasterViewModel As New SheetMasterViewModel()
        sheetMasterViewModel = Await evaluation1on1Service.GetSheetMasterViewModel1on1Async(corpSEQ, userSEQ, Nothing, selectedUserId, dateFrom, dateTo)
        sheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        sheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        Dim employeeViewModel = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, sheetMasterViewModel.EmployeeViewModel)
        sheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        sheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        employeeViewModel.FilterId = sheetMasterViewModel.EmployeeViewModel.FilterId
        employeeViewModel.FilterName = sheetMasterViewModel.EmployeeViewModel.FilterName
        employeeViewModel.FilterPosition = sheetMasterViewModel.EmployeeViewModel.FilterPosition
        employeeViewModel.FilterSection = sheetMasterViewModel.EmployeeViewModel.FilterSection
        sheetMasterViewModel.EmployeeViewModel = employeeViewModel
        sheetMasterViewModel.EmployeeViewModel.シート登録 = sheetMasterViewModel.SheetEvaluationManagements.SheetEvaluationManagementNoneList

        Dim model As New TaskManagementPageViewModel()
        If selectedUserId Is Nothing Then
            model = Await toDoService.GetToDo(userSEQ, viewSheetMasterModel.TaskManagement)
        End If

        model.FilterByStatus = viewSheetMasterModel.TaskManagement.FilterByStatus
        model.FilterByDueDate = viewSheetMasterModel.TaskManagement.FilterByDueDate
        model.FilterByContent = viewSheetMasterModel.TaskManagement.FilterByContent
        sheetMasterViewModel.TaskManagement = model

        sheetMasterViewModel.Name = userInfo.姓 & " " & userInfo.名
        sheetMasterViewModel.DateStart = ConvertToJapaneseEra(userInfo.入社年月日)
        sheetMasterViewModel.JoinDate = userInfo.入社年月日
        If selectedUserId IsNot Nothing Then
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, selectedUserId)
            sheetMasterViewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = selectedUserId).所属部署
            sheetMasterViewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = selectedUserId).役職
        Else
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, userSEQ)
            sheetMasterViewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).所属部署
            sheetMasterViewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).役職
        End If
        If viewSheetMasterModel.TaskManagement.SortFields.Count > 0 Then
            Dim modifiedSortFields = viewSheetMasterModel.TaskManagement.SortFields.Select(Function(field)
                                                                                               If field = SORT_STATUS_MODEL Then
                                                                                                   Return SORT_STATUS_DISPLAY
                                                                                               ElseIf field = SORT_DUE_DATE_MODEL Then
                                                                                                   Return SORT_DUE_DATE_DISPLAY
                                                                                               ElseIf field = SORT_CONTENT_MODEL Then
                                                                                                   Return SORT_CONTENT_DISPLAY
                                                                                               Else
                                                                                                   Return field
                                                                                               End If
                                                                                           End Function).ToList()

            Dim result As New List(Of String)

            For i As Integer = 0 To viewSheetMasterModel.TaskManagement.SortFields.Count - 1
                result.Add(modifiedSortFields(i) & " " & viewSheetMasterModel.TaskManagement.SortOrders(i))
            Next
            model.Sort = String.Join(", ", result)
        End If

        sheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        sheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        ViewBag.targetPeriodFrom = dateFrom
        ViewBag.targetPeriodTo = dateTo
        ViewBag.is1on1 = True
        ViewBag.isDashboard1on1 = True
        ViewBag.selectedUserId = selectedUserId

        Return View(sheetMasterViewModel)
    End Function

    ' [POST] TODO管理シート詳細
    ' [POST] /Evaluation1on1/CreateOrUpdateToDoTask
    '
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateOrUpdateToDoTask(viewModel As TaskManagementViewModel) As Task(Of ActionResult)
        Dim userSEQ = HttpContext.User.Identity.GetUserId

        If viewModel.Id = 0 Then
            Await toDoService.CreateToDoTask(userSEQ, viewModel)
        ElseIf viewModel.Id > 0 Then
            Await toDoService.UpdateToDoTask(viewModel)
        End If

        Return RedirectToAction("GetToDo", "Evaluation1on1", New With {.TargetPeriodFrom = viewModel.DateFrom, .TargetPeriodTo = viewModel.DateTo})
    End Function

    ' [POST] TODO管理シート詳細
    ' [POST] /Evaluation1on1/UpdateToDoTask
    '
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function UpdateToDoTask(operation_to_do As String, viewModel As SheetMasterViewModel) As Task(Of ActionResult)
        Await toDoService.UpdateToDoTask(viewModel, operation_to_do)

        Return RedirectToAction("GetToDo", "Evaluation1on1", New With {.TargetPeriodFrom = viewModel.EmployeeViewModel.DateFrom, .TargetPeriodTo = viewModel.EmployeeViewModel.DateTo})
    End Function


    ' [POST] TODO管理シート詳細
    ' [POST] /Evaluation1on1/DeleteToDoTask
    '
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteToDoTask(id As Integer, Optional dateFrom As String = Nothing, Optional dateTo As String = Nothing, Optional selectedUserId As String = Nothing) As Task(Of ActionResult)
        Await toDoService.DeleteToDoTask(id)

        Return RedirectToAction("GetToDo", "Evaluation1on1", New With {.selectedUserId = selectedUserId, .TargetPeriodFrom = dateFrom, .TargetPeriodTo = dateTo})
    End Function

    ' [GET] 社員管理シート
    ' [GET] /Evaluation1on1/Dashboard1on1
    Public Async Function Dashboard1on1(Optional TodoViewModel As TaskManagementPageViewModel = Nothing, Optional No As String = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing, Optional employeeViewModel As EmployeeViewModel = Nothing) As Task(Of ActionResult)

        If Not PolicyUtil.IsOneOnOnePermission() Then
            Throw New ResourceNotFoundException("権限がありません")
        End If
        Dim corpSEQ As Integer
        Dim userSEQ = HttpContext.User.Identity.GetUserId
        Dim userInfo As ApplicationUser
        Dim dateFrom As String
        Dim dateTo As String
        Dim formatTargetPeriodDate As EmployeeViewModel
        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
        Else
            dateFrom = DateTime.Now.ToString("yyyy/MM")
            dateTo = DateTime.Now.ToString("yyyy/MM")
        End If

        If No = Nothing Then
            userInfo = Await userSQL.GetUserDbAsync(userSEQ)
            corpSEQ = userInfo.事業所SEQ
        Else
            userInfo = Await userSQL.GetUserDbAsync(No)
            corpSEQ = userInfo.事業所SEQ
        End If

        Dim SheetMasterViewModel = Await evaluation1on1Service.GetSheetMasterViewModel1on1Async(corpSEQ, userSEQ, Nothing, No, dateFrom, dateTo)
        SheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        SheetMasterViewModel.EmployeeViewModel.DateTo = dateTo

        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4 ' Max item sort 
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    SheetMasterViewModel.EmployeeViewModel.SortFields.Add(field)
                    SheetMasterViewModel.EmployeeViewModel.SortOrders.Add(order)
                End If
            Next
        End If
        SheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        SheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        SheetMasterViewModel.EmployeeViewModel = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, SheetMasterViewModel.EmployeeViewModel)
        If No IsNot Nothing Then
            SheetMasterViewModel.TaskManagement = Await toDoService.GetToDo(No, TodoViewModel)
        Else
            SheetMasterViewModel.TaskManagement = Await toDoService.GetToDo(userSEQ, TodoViewModel)
        End If
        If SheetMasterViewModel.SheetEvaluationManagements.EmployeeViewModel Is Nothing Then
            SheetMasterViewModel.SheetEvaluationManagements.EmployeeViewModel = New EmployeeViewModel With {
                .DateFrom = dateFrom,
                .DateTo = dateTo}
        End If
        SheetMasterViewModel.EmployeeViewModel.DateFrom = dateFrom
        SheetMasterViewModel.EmployeeViewModel.DateTo = dateTo
        Dim model As SheetEvaluationManagementPageViewModel
        SheetMasterViewModel.SheetEvaluationManagements.isHistory = True
        If No IsNot Nothing Then
            model = Await listSheetService.SheetEvaluationManagement(corpSEQ, CInt(No), SheetMasterViewModel.SheetEvaluationManagements)
        Else
            model = Await listSheetService.SheetEvaluationManagement(corpSEQ, userSEQ, SheetMasterViewModel.SheetEvaluationManagements)
        End If
        SheetMasterViewModel.SheetEvaluationManagements = model
        SheetMasterViewModel.Name = userInfo.姓 & " " & userInfo.名
        SheetMasterViewModel.DateStart = ConvertToJapaneseEra(userInfo.入社年月日)
        SheetMasterViewModel.JoinDate = userInfo.入社年月日
        If No IsNot Nothing Then
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, No)
            SheetMasterViewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = No).所属部署
            SheetMasterViewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = No).役職
        Else
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, userSEQ)
            SheetMasterViewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).所属部署
            SheetMasterViewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).役職
        End If
        ViewBag.is1on1 = True
        ViewBag.isDashboard1on1 = True
        SheetMasterViewModel.EmployeeViewModel.FilterId = employeeViewModel.FilterId
        SheetMasterViewModel.EmployeeViewModel.FilterName = employeeViewModel.FilterName
        SheetMasterViewModel.EmployeeViewModel.FilterPosition = employeeViewModel.FilterPosition
        SheetMasterViewModel.EmployeeViewModel.FilterSection = employeeViewModel.FilterSection
        ViewBag.selectedUserId = No
        ViewBag.EvaluationId = No
        ViewBag.targetPeriodFrom = dateFrom
        ViewBag.targetPeriodTo = dateTo
        If No IsNot Nothing Then
            SheetMasterViewModel.SheetMaster = Await evaluation1on1Service.GetSheetMaster1on1Async(Nothing, No)
        Else
            SheetMasterViewModel.SheetMaster = Await evaluation1on1Service.GetSheetMaster1on1Async(Nothing, userSEQ)
        End If

        Return View(SheetMasterViewModel)
    End Function

    ' [GET] 社員管理シート
    ' [GET] /Evaluation1on1/Sheet1on1
    Public Async Function Sheet1on1(Optional EvaluationId As String = Nothing, Optional selectedUserId As String = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing) As Task(Of ActionResult)
        If Not PolicyUtil.IsOneOnOnePermission() Then
            Throw New ResourceNotFoundException("権限がありません")
        End If
        Dim userSEQ = User.Identity.GetUserId
        Dim corpSEQ As Integer
        Dim position As PositionDetailViewModel
        Dim section As SectionDetailViewModel
        Dim userInfo As ApplicationUser

        Dim dateFrom As String
        Dim dateTo As String
        Dim formatTargetPeriodDate As EmployeeViewModel

        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
        Else
            dateFrom = DateTime.Now.ToString("yyyy/MM")
            dateTo = DateTime.Now.ToString("yyyy/MM")
        End If


        If selectedUserId Is Nothing Then
            userInfo = Await userSQL.GetUserDbAsync(userSEQ)
            corpSEQ = userInfo.事業所SEQ
            section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
            position = Await corpPositionSQL.GetPositionAsync(corpSEQ)

        Else
            userInfo = Await userSQL.GetUserDbAsync(selectedUserId)
            corpSEQ = userInfo.事業所SEQ
            section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
            position = Await corpPositionSQL.GetPositionAsync(corpSEQ)
        End If

        Dim viewModel As SheetMasterViewModel = Await evaluation1on1Service.GetSheetMasterViewModel1on1Async(corpSEQ, userSEQ, EvaluationId, selectedUserId, dateFrom, dateTo)
        viewModel.EmployeeViewModel.DateFrom = dateFrom
        viewModel.EmployeeViewModel.DateTo = dateTo
        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 4 ' Max item sort 
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    viewModel.EmployeeViewModel.SortFields.Add(field)
                    viewModel.EmployeeViewModel.SortOrders.Add(order)
                End If
            Next
        End If
        viewModel.EmployeeViewModel.DateFrom = dateFrom
        viewModel.EmployeeViewModel.DateTo = dateTo
        Dim model = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, viewModel.EmployeeViewModel)
        model.FilterId = viewModel.EmployeeViewModel.FilterId
        model.FilterName = viewModel.EmployeeViewModel.FilterName
        model.FilterPosition = viewModel.EmployeeViewModel.FilterPosition
        model.FilterSection = viewModel.EmployeeViewModel.FilterSection
        model.DateTo = dateTo
        model.DateFrom = dateFrom
        viewModel.EmployeeViewModel = model
        viewModel.EmployeeViewModel.シート登録 = viewModel.SheetEvaluationManagements.SheetEvaluationManagementNoneList

        viewModel.Name = userInfo.姓 & " " & userInfo.名
        viewModel.DateStart = ConvertToJapaneseEra(userInfo.入社年月日)
        viewModel.JoinDate = userInfo.入社年月日
        If selectedUserId IsNot Nothing Then
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, selectedUserId)
            viewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = selectedUserId).所属部署
            viewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = selectedUserId).役職
        Else
            Dim sectionPosition = Await employeeService.ListEvaluation1on1Async(corpSEQ, False, Nothing, userSEQ)
            viewModel.Section = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).所属部署
            viewModel.Position = sectionPosition.社員一覧.FirstOrDefault(Function(e) e.UserSEQ = userSEQ).役職
        End If
        ViewBag.is1on1 = True
        ViewBag.isDashboard1on1 = True
        ViewBag.selectedUserId = selectedUserId
        ViewBag.targetPeriodFrom = dateFrom
        ViewBag.targetPeriodTo = dateTo
        Return View(viewModel)
    End Function

    ' [CREATE/UPDATE] Sheet1on1
    ' [POST] /Evaluation1on1/InsertUpdateSheet1on1
    '
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function InsertUpdateSheet1on1(v As SheetMasterViewModel) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Await evaluation1on1Service.InsertUpdateSheet1on1(v, corpSEQ)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Sheet1on1", "Evaluation1on1", New With {.selectedUserId = v.selectedUserId, .EvaluationId = v.EvaluationId, .TargetPeriodFrom = v.EmployeeViewModel.DateFrom, .TargetPeriodTo = v.EmployeeViewModel.DateTo})
    End Function

    ' [POST] シート登録
    ' [POST] /Evaluation1on1/CreateSheet
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateUpdateSheet(Optional Model As EmployeeViewModel = Nothing) As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId
        Model.シート登録.userSEQ = userSEQ
        Await employeeService.CreateUpdateAssessmentEmployeesAllAsync(Model.シート登録)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("Dashboard1on1", "Evaluation1on1")
    End Function

    ' [POST] TODO管理シート詳細
    ' [POST] /Evaluation1on1/DeleteToDoTask
    '
    <CustomAuthorizeAttribute1On1>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function DeleteSheet1on1(id As Integer, Optional DateFrom As String = Nothing, Optional DateTo As String = Nothing) As Task(Of ActionResult)
        Await evaluation1on1Service.DeleteSheet1on1(id)

        Return RedirectToAction("Sheet1on1", "Evaluation1on1", New With {.TargetPeriodFrom = DateFrom, .TargetPeriodTo = DateTo})
    End Function
    ' [GET] 社員管理シート
    ' [GET] /Evaluation1on1/GetSettingSheet
    Public Async Function SettingSheet(Optional id As Integer? = Nothing, Optional TargetPeriodFrom As String = Nothing, Optional TargetPeriodTo As String = Nothing) As Task(Of ActionResult)

        If Not (PolicyUtil.IsAdmin() OrElse PolicyUtil.IsAdminPermission()) Then
            Throw New ResourceNotFoundException("権限がありません")
        Else
            PolicyUtil.SetSessionPermission(True)
        End If
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await employeeService.ListSettingSheetQuestion1on1Async(id, corpSEQ)
        Dim v = New EmployeeViewModel With {
        .DateFrom = DateTime.Now.ToString("yyyy/MM"),
        .DateTo = DateTime.Now.ToString("yyyy/MM"),
        .SettingSheetQuestionViewModel = model
        }
        Dim userSEQ = User.Identity.GetUserId
        Dim userInfo = Await userSQL.GetUserDbAsync(userSEQ)
        Dim dateFrom As String = Nothing
        Dim dateTo As String = Nothing
        Dim formatTargetPeriodDate As EmployeeViewModel

        If TargetPeriodFrom IsNot Nothing AndAlso TargetPeriodTo IsNot Nothing Then
            formatTargetPeriodDate = Await evaluation1on1Service.TargetPeriodDate(TargetPeriodFrom, TargetPeriodTo)
            dateFrom = formatTargetPeriodDate.DateFrom
            dateTo = formatTargetPeriodDate.DateTo
            v.DateFrom = dateFrom
            v.DateTo = dateTo
        End If
        ViewBag.is1on1 = True
        ViewBag.isDashboard1on1 = True
        ViewBag.targetPeriodFrom = dateFrom
        ViewBag.targetPeriodTo = dateTo

        Return View(v)
    End Function

    ' [CREATE/UPDATE] 社員管理シート
    ' [POST] /Evaluation1on1/GetSettingSheet
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function SettingSheet(model As EmployeeViewModel) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Await employeeService.UpdateOrCreateSettingSheetQuestionAsync(model.SettingSheetQuestionViewModel, corpSEQ)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("SettingSheet", "Evaluation1on1", New With {.TargetPeriodFrom = model.DateFrom, .TargetPeriodTo = model.DateTo})
    End Function

    ' [DELETE] 社員管理シート
    ' [POST] /Evaluation1on1/DeleteSettingSheet
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function DeleteSettingSheet(questionId As Integer, Optional DateFrom As String = Nothing, Optional DateTo As String = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Await employeeService.DeleteSettingSheetQuestionAsync(questionId, corpSEQ)

        Return RedirectToAction("SettingSheet", "Evaluation1on1", New With {.TargetPeriodFrom = DateFrom, .TargetPeriodTo = DateTo})
    End Function
    Public Shared Function ConvertToJapaneseEra(dateValue As DateTime) As String
        Dim eraName As String = ""
        Dim eraYear As Integer = 0
        If dateValue.Year >= 1926 AndAlso dateValue.Year <= 1989 Then
            eraName = "昭和"
            eraYear = dateValue.Year - 1925
        ElseIf dateValue.Year >= 1989 AndAlso dateValue.Year <= 2019 Then
            eraName = "平成"
            eraYear = dateValue.Year - 1988
        ElseIf dateValue.Year >= 2019 Then
            eraName = "令和"
            eraYear = dateValue.Year - 2018
        End If
        Dim formattedDate As String = $"{eraName}{eraYear}年{dateValue.Month}月{dateValue.Day}日"
        Return formattedDate
    End Function
End Class
