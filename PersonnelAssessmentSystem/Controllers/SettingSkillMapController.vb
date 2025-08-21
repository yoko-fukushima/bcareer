Imports System.Net
Imports System.Threading.Tasks
Imports Antlr.Runtime.Misc
Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

<CustomAuthorizeAdmin>
Public Class SettingSkillMapController
    Inherits Controller

    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly employeeService As EmployeeService
    Private ReadOnly skillMapService As SkillMapService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("SettingSkillMapController")

    Sub New()
        careerPathService = New CareerPathService(db)
        assessmentService = New AssessmentService(db)
        employeeService = New EmployeeService(db)
        skillMapService = New SkillMapService(db)
    End Sub

    ' [GET] 被評価者の設定
    ' [GET] /SettingSkillMap/SettingAssessee
    '
    Async Function SettingAssessee() As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await skillMapService.ListAssesseesAsync(corpSEQ)
        Return View(model)
    End Function

    ' [CREATE/UPDATE] 被評価者の設定
    ' [POST] /SettingSkillMap/SettingAssessee
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function SettingAssessee(v As List(Of SettingAssesseeViewModel)) As Task(Of ActionResult)

        Dim corpSEQ = User.Identity.GetCorpId
        Await skillMapService.UpdateOrCreateAssesseeAsync(corpSEQ, v)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("SettingAssessee", "SettingSkillMap")
    End Function

    ' [GET] 評価基準登録
    ' [GET] /SettingSkillMap/EvaluationCriteria
    '
    Async Function EvaluationCriteria(Optional id As Integer? = Nothing) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = New EvaluationCriteriaViewModel

        If id.HasValue Then
            model = Await skillMapService.ListEvaluationCriteriaAsync(id)
        End If

        model.CriteriaNameSelectList = Await skillMapService.SelectListEvaluationCriteriaAsync(corpSEQ)

        Return View(model)
    End Function

    ' [CREATE/UPDATE] 評価基準登録
    ' [POST] /SettingSkillMap/EvaluationCriteria
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function EvaluationCriteria(v As EvaluationCriteriaViewModel) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId

        For Each criteria In v.EvaluationCriterias
            If criteria.IsDeleted Then
                Dim index = v.EvaluationCriterias.IndexOf(criteria)
                Dim keyLevel = String.Format("EvaluationCriterias[{0}].Level", index)
                Dim keyContent = String.Format("EvaluationCriterias[{0}].Content", index)
                Dim keyScore = String.Format("EvaluationCriterias[{0}].Score", index)

                If ModelState.ContainsKey(keyLevel) Then ModelState(keyLevel).Errors.Clear()
                If ModelState.ContainsKey(keyContent) Then ModelState(keyContent).Errors.Clear()
                If ModelState.ContainsKey(keyScore) Then ModelState(keyScore).Errors.Clear()
            End If
        Next

        For Each item In {"Level", "Score"}
            For Each key In ModelState.Keys.Where(Function(x) x.Contains(item)).ToList()
                If key IsNot Nothing AndAlso ModelState(key).Errors.Any AndAlso ModelState(key).Errors(0).ErrorMessage.StartsWith("The value") Then
                    ModelState(key).Errors.Clear()
                    ModelState(key).Errors.Add(String.Format("{0}は半角数字のみを入力してください。", New EvaluationCriteriaDetailViewModel().GetDisplayName(item)))
                End If
            Next
        Next

        If (Not ModelState.IsValid) OrElse (Not v.CriteriaId.HasValue AndAlso String.IsNullOrWhiteSpace(v.CriteriaName)) Then
            v.CriteriaNameSelectList = Await skillMapService.SelectListEvaluationCriteriaAsync(corpSEQ)
            v.EvaluationCriterias = v.EvaluationCriterias.OrderBy(Function(x) x.Order).ToList()
            Return View(v)
        End If

        Dim criteriaId = Await skillMapService.UpdateOrCreateEvaluationCriteriaAsync(corpSEQ, v)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("EvaluationCriteria", "SettingSkillMap", New With {.id = criteriaId})
    End Function

    ' [DELETE] 評価基準登録
    ' [POST] /SettingSkillMap/EvaluationCriteria
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function DeleteEvaluationCriteria(id As Integer) As Task(Of ActionResult)
        Await skillMapService.DeleteEvaluationCriteriaAsync(id)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("EvaluationCriteria", "SettingSkillMap")
    End Function

    ' [GET] 俸職表基本設定
    ' [GET] /SettingSkillMap/BasicSettingOverview
    '
    Async Function BasicSettingOverview(Optional id As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await skillMapService.ListSkillMapBasicSettingAsync(corpSEQ, id)

        Return View(model)
    End Function

    ' [CREATE/UPDATE] 評価基準登録
    ' [POST] /SettingSkillMap/BasicSettingOverview
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function BasicSettingOverview(model As SettingSkillMapBasicOverviewViewModel, operation As String) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim basicSettingOverviewId As Integer
        If operation = "popup" Then
            basicSettingOverviewId = Await skillMapService.UpdateOrCreateBasicSettingOverviewAsync(corpSEQ, model)
        Else
            basicSettingOverviewId = Await skillMapService.UpdateOrderBasicSettingOverviewAsync(corpSEQ, model)
        End If
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("BasicSettingOverview", "SettingSkillMap", New With {.id = basicSettingOverviewId})
    End Function

    ' [GET] ステージ名称ドロップダウン
    ' [GET] /SettingSkillMap/GetStageNameDropdown

    Async Function GetStageNameDropdown(stageBasicSettingId As Integer) As Task(Of JsonResult)
        Dim model = Await skillMapService.GetStageNameDropdownAsync(stageBasicSettingId)
        Return Json(model, JsonRequestBehavior.AllowGet)
    End Function



    ' [GET] ステージ名称
    ' [GET] /SettingSkillMap/ShowBasicSettingStageNameModal
    '
    Async Function ShowBasicSettingStageNameModal(basicSettingId As Integer, Optional StageNameId As Integer = 0) As Task(Of ActionResult)
        If StageNameId = 0 Then
            Return PartialView("_RegistSkillMapBasicSettingStageNameModal", New SkillBasicSettingStageNameViewModel With {.SkillMapBasicSettingId = basicSettingId})
        End If

        Dim model = Await skillMapService.InitBasicSettingStageNameModal(basicSettingId, StageNameId)

        Return PartialView("_RegistSkillMapBasicSettingStageNameModal", model)
    End Function

    ' [CREATE/UPDATE] ステージ名称
    ' [POST] /SettingSkillMap/SkillBasicSettingStageName
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function SkillBasicSettingStageName(model As SkillBasicSettingStageNameViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then Return View(model)

        If model.Id = 0 Then
            Dim stageNameId = Await skillMapService.CreateSkillMapBasicSettingStageNameAsync(model)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("StageDetailSetting", "SettingSkillMap", New With {model.SkillMapBasicSettingId, stageNameId})
        Else
            Await skillMapService.UpdateSkillMapBasicSettingStageNameAsync(model)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("StageDetailSetting", "SettingSkillMap", New With {model.SkillMapBasicSettingId, model.StageNameId})
        End If

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function


    ' [GET] ステージ詳細設定
    ' [GET] /SettingSkillMap/StageDetailSetting
    '
    Public Async Function StageDetailSetting(Optional SkillMapBasicSettingId As Integer? = Nothing, Optional stageNameId As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await skillMapService.ListStageDetailSettingAsync(corpSEQ, SkillMapBasicSettingId, stageNameId)

        Return View(model)
    End Function


    ' [CREATE/UPDATE] ステージ詳細設定
    ' [POST] /SettingSkillMap/StageDetailSetting
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function StageDetailSetting(model As StageDetailSettingViewModel, operation As String) As Task(Of ActionResult)
        For Each expansion In model.OtherSettingExpansions
            If expansion.IsDeleted Then
                Dim keyColumnName = String.Format("OtherSettingExpansions[{0}].ColumnName", model.OtherSettingExpansions.IndexOf(expansion))
                Dim keyContent = String.Format("OtherSettingExpansions[{0}].Content", model.OtherSettingExpansions.IndexOf(expansion))
                If ModelState.ContainsKey(keyColumnName) Then ModelState(keyColumnName).Errors.Clear()
                If ModelState.ContainsKey(keyContent) Then ModelState(keyContent).Errors.Clear()
            End If
        Next

        If operation = "delete" Then
            For Each key As String In {"スキル向上ステップ", "平均点", "合計人数", "状態_役割"}
                If ModelState.ContainsKey(key) Then ModelState(key).Errors.Clear()
            Next
        End If

        If Not ModelState.IsValid Then
            model.BasicOverviewListSelection = Await skillMapService.ListSkillMapBasicSetting()
            If model.SkillMapBasicSettingId <> 0 Then
                model.ステージ名称List = Await skillMapService.GetStageNameDropdownAsync(model.SkillMapBasicSettingId)
            End If

            For Each item In {"合計人数", "平均点"}
                If ModelState(item) IsNot Nothing AndAlso ModelState(item).Errors.Any AndAlso ModelState(item).Errors(0).ErrorMessage.StartsWith("The value") Then
                    ModelState(item).Errors.Clear()
                    ModelState(item).Errors.Add(String.Format("{0}は半角数字のみを入力してください。", item))
                End If
            Next

            Return View(model)
        End If

        If operation = "update" Then
            Await skillMapService.UpdateStageDetailSettingAsync(model)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("StageDetailSetting", "SettingSkillMap", New With {model.SkillMapBasicSettingId, model.StageNameId})
        ElseIf operation = "delete" Then
            Await skillMapService.DeleteStageDetailSettingAsync(model.Id, model.SkillMapBasicSettingId)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("StageDetailSetting", "SettingSkillMap", New With {model.SkillMapBasicSettingId})
        End If

        ' エラーを表示する
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    ' [GET] 評価基準登録
    ' [GET] /SettingSkillMap/SettingSkillMapDetail
    '
    Async Function SettingSkillMapDetail(Optional currentReference As Integer? = 0) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await skillMapService.GetSettingSkillMapDetailAsync(corpSEQ, currentReference)

        Return View(model)
    End Function

    ' [CREATE] 評価基準登録
    ' [POST] /SettingSkillMap/SettingSkillMapDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function UpdateSkillMapDetail(skillMapOrderList As SettingSkillMapDetailViewModel, currentReference As Integer) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Await skillMapService.UpdateSkillMapDetailAsync(skillMapOrderList)

        Return RedirectToAction("SettingSkillMapDetail", "SettingSkillMap", New With {currentReference})
    End Function

    Async Function ShowModalMajor(reference As Integer, Optional majorId As Integer = 0) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await skillMapService.GetSettingSkillMapDetailAsync(corpSEQ, reference)
        Dim majors = model.ListMajor.Where(Function(x) x.Id = majorId).ToList()
        If majors.Count = 0 Then
            majors.Add(New SkillMapMajorViewModel)
        End If

        model.ListMajor = majors

        Return PartialView("_SettingSkillMapMajor", model)
    End Function

    ' [GET] 評価基準登録
    ' [GET] /SettingSkillMap/SettingPermissionViewEvaluate
    '
    Async Function SettingPermissionViewEvaluate() As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim model = Await skillMapService.ListPermissionViewEvaluateAsync()

        Return View(model)
    End Function

    ' [POST] 評価基準登録
    ' [POST] /SettingSkillMap/SettingPermissionViewEvaluate

    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function SettingPermissionViewEvaluate(v As PermissionViewEvaluateViewModel) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Await skillMapService.UpdatePermissionViewEvaluateAsync(v)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("SettingPermissionViewEvaluate", "SettingSkillMap")
    End Function

    ' [CREATE] 評価基準登録
    ' [POST] /SettingSkillMap/UpdateSkillMapMajorDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function UpdateSkillMapMajorDetail(skillMapOrderList As SettingSkillMapDetailViewModel, operation As String) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Response.StatusCode = HttpStatusCode.BadRequest
            Dim errorMsg = String.Empty
            If ModelState.ContainsKey("ListMajor[0].Name") AndAlso ModelState("ListMajor[0].Name").Errors.Count > 0 Then
                errorMsg = (ModelState("ListMajor[0].Name").Errors.First.ErrorMessage)
            End If
            Return Json(errorMsg, JsonRequestBehavior.AllowGet)
        End If

        Dim major = skillMapOrderList.ListMajor.FirstOrDefault()

        ' ビューモデルを取得する
        If major IsNot Nothing Then
            major.CurrentReference = skillMapOrderList.CurrentReference
            Dim majorId = major.Id
            If operation = "subcategory" Then
                Dim result = Await skillMapService.UpdateOrCreateSkillMapMajorDetailAsync(major)
                Return RedirectToAction("ShowModalMiddle", "SettingSkillMap", New With {.reference = result.CurrentReference, .majorId = result.CurrentMajor})
            ElseIf operation = "continue" Then
                Dim result = Await skillMapService.UpdateOrCreateSkillMapMajorDetailAsync(major)
                Return RedirectToAction("ShowModalMajor", "SettingSkillMap", New With {.reference = result.CurrentReference, majorId})
            Else
                Await skillMapService.UpdateOrCreateSkillMapMajorDetailAsync(major)
                Return Json("", JsonRequestBehavior.AllowGet)
            End If
        End If
    End Function

    ' [CREATE] 評価基準登録
    ' [POST] /SettingSkillMap/UpdateSkillMapMiddleDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function UpdateSkillMapMiddleDetail(majorViewModel As SkillMapMajorViewModel, operation As String) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Response.StatusCode = HttpStatusCode.BadRequest
            Dim errorMsg = String.Empty
            If ModelState.ContainsKey("ListMiddle[0].Name") AndAlso ModelState("ListMiddle[0].Name").Errors.Count > 0 Then
                errorMsg = (ModelState("ListMiddle[0].Name").Errors.First.ErrorMessage)
            End If
            Return Json(errorMsg, JsonRequestBehavior.AllowGet)
        End If

        Dim middle = majorViewModel.ListMiddle.FirstOrDefault()

        ' ビューモデルを取得する
        If middle IsNot Nothing Then
            middle.CurrentReference = majorViewModel.CurrentReference
            middle.CurrentMajor = majorViewModel.CurrentMajor
            Dim middleId = middle.Id

            If operation = "subcategory" Then
                Dim result = Await skillMapService.UpdateOrCreateSkillMapMiddleDetailAsync(middle)
                Return RedirectToAction("ShowModalSmall", "SettingSkillMap", New With {.reference = result.CurrentReference, .middleId = result.CurrentMiddle})
            ElseIf operation = "continue" Then
                Dim result = Await skillMapService.UpdateOrCreateSkillMapMiddleDetailAsync(middle)
                Return RedirectToAction("ShowModalMiddle", "SettingSkillMap", New With {.reference = result.CurrentReference, .majorId = result.CurrentMajor, middleId})
            Else
                Await skillMapService.UpdateOrCreateSkillMapMiddleDetailAsync(middle)
                Return Json("", JsonRequestBehavior.AllowGet)
            End If
        End If

    End Function

    ' [CREATE] 評価基準登録
    ' [POST] /SettingSkillMap/UpdateSkillMapSmallDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function UpdateSkillMapSmallDetail(middleViewModel As SkillMapMiddleViewModel, operation As String) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Response.StatusCode = HttpStatusCode.BadRequest
            Dim errorMsg = String.Empty
            If ModelState.ContainsKey("ListSmall[0].Name") AndAlso ModelState("ListSmall[0].Name").Errors.Count > 0 Then
                errorMsg = (ModelState("ListSmall[0].Name").Errors.First.ErrorMessage)
            End If
            Return Json(errorMsg, JsonRequestBehavior.AllowGet)
        End If

        Dim small = middleViewModel.ListSmall.FirstOrDefault()

        ' ビューモデルを取得する
        If small IsNot Nothing Then
            small.CurrentReference = middleViewModel.CurrentReference
            small.CurrentMajor = middleViewModel.CurrentMajor
            small.CurrentMiddle = middleViewModel.CurrentMiddle
            Dim smallId = small.Id

            If operation = "subcategory" Then
                Dim result = Await skillMapService.UpdateOrCreateSkillMapSmallDetailAsync(small)
                Return RedirectToAction("ShowModalSkill", "SettingSkillMap", New With {.reference = result.CurrentReference, .smallId = result.CurrentSmall})
            ElseIf operation = "continue" Then
                Dim result = Await skillMapService.UpdateOrCreateSkillMapSmallDetailAsync(small)
                Return RedirectToAction("ShowModalSmall", "SettingSkillMap", New With {.reference = result.CurrentReference, .middleId = result.CurrentMiddle, smallId})
            Else
                Await skillMapService.UpdateOrCreateSkillMapSmallDetailAsync(small)
                Return Json("", JsonRequestBehavior.AllowGet)
            End If
        End If

    End Function

    ' [CREATE] 評価基準登録
    ' [POST] /SettingSkillMap/UpdateSkillMapSkillDetail
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function UpdateSkillMapSkillDetail(smallViewModel As SkillMapSmallViewModel, operation As String) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            Response.StatusCode = HttpStatusCode.BadRequest
            Dim errorMsg = String.Empty
            If ModelState.ContainsKey("ListSkill[0].Content") AndAlso ModelState("ListSkill[0].Content").Errors.Count > 0 Then
                errorMsg = (ModelState("ListSkill[0].Content").Errors.First.ErrorMessage)
            End If
            Return Json(errorMsg, JsonRequestBehavior.AllowGet)
        End If

        Dim skill = smallViewModel.ListSkill.First
        Dim skillId = skill.Id

        ' ビューモデルを取得する
        If operation = "continue" Then
            Await skillMapService.UpdateOrCreateSkillMapSkillDetailAsync(skill, smallViewModel.CurrentSmall)
            Return RedirectToAction("ShowModalSkill", "SettingSkillMap", New With {.reference = smallViewModel.CurrentReference, .smallId = smallViewModel.CurrentSmall, skillId})
        Else
            Await skillMapService.UpdateOrCreateSkillMapSkillDetailAsync(skill, smallViewModel.CurrentSmall)
            Return Json("", JsonRequestBehavior.AllowGet)
        End If
    End Function

    Async Function ShowModalMiddle(reference As Integer, Optional majorId As Integer = 0, Optional middleId As Integer = 0) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim model = Await skillMapService.ListMajorAndMiddle(reference, majorId, middleId)
        Return PartialView("_SettingSkillMapMiddle", model)
    End Function

    Async Function ShowModalSmall(reference As Integer, Optional middleId As Integer = 0, Optional smallId As Integer = 0) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim model = Await skillMapService.ListMajorMiddleSmall(reference, middleId, smallId)
        Return PartialView("_SettingSkillMapSmall", model)
    End Function

    Async Function ShowModalSkill(reference As Integer, Optional smallId As Integer = 0, Optional skillId As Integer = 0) As Task(Of ActionResult)

        ' ビューモデルを取得する
        Dim model = Await skillMapService.ListMajorMiddleSmallSkill(reference, smallId, skillId)
        Return PartialView("_SettingSkillMapSkill", model)
    End Function

    ' [Get] /SettingSkillMap/GetChangeDropDown
    '
    Async Function GetUpdateDropDown(currentReference As Integer, Optional currentMajor As Integer = 0, Optional currentMiddle As Integer = 0, Optional currentSmall As Integer = 0) As Task(Of JsonResult)
        Dim getSubList = Await skillMapService.GetDropDownList(currentReference, currentMajor, currentMiddle, currentSmall)
        Return Json(getSubList, JsonRequestBehavior.AllowGet)
    End Function

    ' [DELETE] 評価基準登録
    ' [POST] /SettingSkillMap/EvaluationCriteria
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function DeleteSkillMapCategory(reference As Integer, Optional majorId As Integer = 0, Optional middleId As Integer = 0, Optional smallId As Integer = 0, Optional skillId As Integer = 0) As Task(Of ActionResult)
        Await skillMapService.DeleteSkillMapCategoryAsync(reference, majorId, middleId, smallId, skillId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("SettingSkillMapDetail", "SettingSkillMap", New With {.currentReference = reference})
    End Function
    ' [GET] /SettingSkillMap/ListSkillMap
    '
    Async Function ListSkillMap() As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await skillMapService.ListSkillMap(corpSEQ)
        Return View(model)
    End Function

    ' [GET] /SettingSkillMap/SkillBasicSetting
    '
    Async Function SkillBasicSetting(Optional referenceId As Integer = 0, Optional evaluationCriteriaId As Integer = 0) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model As SkillBasicSettingViewModel
        model = Await skillMapService.BasicSetting(corpSEQ, referenceId, evaluationCriteriaId)

        Return View(model)
    End Function

    ' [POST] /SettingSkillMap/SkillBasicSetting
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function SkillBasicSetting(v As SkillBasicSettingViewModel) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            v.ListSkillMapEvaluationCriteria = Await skillMapService.CreateListEvaluationCriteria()
            v.ListSkillMapBasicSetting = Await skillMapService.ListSkillMapBasicSetting()
            Return View(v)
        End If

        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Dim reference = Await skillMapService.UpdateOrCreateReferenceAsync(corpSEQ, userSEQ, v)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("SkillBasicSetting", "SettingSkillMap", New With {.referenceId = reference})
    End Function

    ' [POST] /SettingSkillMap/SkillBasicSetting
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function DeteleSkillBasicSetting(referenceId As Integer) As Task(Of ActionResult)
        If referenceId = 0 Then
            Throw New ResourceNotFoundException("処理は異常終了しました。")
        End If
        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Await skillMapService.DeleteReferenceAsync(corpSEQ, userSEQ, referenceId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("ListSkillMap", "SettingSkillMap")
    End Function

    ' [DELETE]
    ' [POST] /SettingSkillMap/DeleteBasicSettingOverview
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Async Function DeleteBasicSettingOverview(id As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Await skillMapService.DeleteBasicSettingOverviewAsync(corpSEQ, id)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK

        Return RedirectToAction("BasicSettingOverview", "SettingSkillMap")
    End Function

    '[GET]
    '[GET]/SettingSkillMap/GetEvaluationCriteriaDetails
    Public Async Function GetEvaluationCriteriaDetails(selectedEvaluationCriteria As Integer) As Task(Of ActionResult)
        Dim evaluationDetails = Await skillMapService.GetListEvaluationDetails(selectedEvaluationCriteria)
        Return PartialView("_EvaluationCriteriaTable", evaluationDetails)
    End Function

    ' [-] 社員管理(ファイル入力処理)
    ' [POST] /SettingSkillMap/SkillMapImportCSV
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function SkillMapImportCSV(file As HttpPostedFileBase, currentReference As Integer) As Task(Of ActionResult)
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        If file Is Nothing Then
            TempData(Message.ERROR_MESSAGE_BOX) = "ファイルが選択されていません。"
            Return RedirectToAction("SettingSkillMapDetail")
        End If

        Dim service = New SkillMapImportCSVService(file.InputStream, db)

        Try
            Await service.Import(HttpContext, currentReference)

            TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
            Return RedirectToAction("SettingSkillMapDetail", "SettingSkillMap", New With {.currentReference = currentReference})
        Catch ex As ErrorPageException
            TempData(Message.ERROR_MESSAGE_BOX) = ex.Message
            Return RedirectToAction("SettingSkillMapDetail", "SettingSkillMap", New With {.currentReference = currentReference})
        End Try
    End Function
End Class
