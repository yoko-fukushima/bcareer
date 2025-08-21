Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Web.Services.Description
Imports System.Data.Entity.Migrations

<Authorize>
Public Class EvaluateSkillMapController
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

    Public Async Function Evaluate(Optional self As Integer = 0,
                                     Optional type As Integer = 0,
                                     Optional userSEQ As Integer = 0,
                                     Optional careerPathId As Integer = 0,
                                     Optional sort As String = "",
                                     Optional filter As String = "",
                                     Optional skillMapId As Integer = 0) As Task(Of ActionResult)

        Dim viewModel = Await skillMapService.InitEvaluationAsync(self, type, skillMapId, careerPathId, userSEQ, sort, filter)

        Dim employeeList = Await skillMapService.ListEmployeeAsync(type)
        viewModel.Employees = employeeList.Select(Function(f) New SelectListItem With {
            .Value = f.UserSEQ,
            .Text = f.éÅñº
        }).ToList()
        viewModel.EmployeesModal = employeeList
        viewModel.EvaluationPeriods = Await skillMapService.GetEvaluationPeriodListAsync(self, type, viewModel.EmployeeId)
        viewModel.SkillMaps = Await skillMapService.GetDropDownSkillMapEvaluation(self, type, viewModel.EmployeeId, careerPathId)

        Return View(viewModel)
    End Function

    Public Async Function NextEvaluate(self As Integer,
                                      type As Integer,
                                      userSEQ As Integer,
                                      Optional careerPathId As Integer = 0,
                                      Optional skillMapId As Integer = 0) As Task(Of ActionResult)

        If careerPathId = 0 Then
            Dim careerPathDropdown = (Await skillMapService.GetEvaluationPeriodListAsync(self, type, userSEQ))
            If careerPathDropdown.Count = 0 Then Return RedirectToAction("Evaluate", New With {self, type, userSEQ})

            careerPathId = careerPathDropdown.First.Value
        End If

        If skillMapId = 0 Then
            Dim skillMapDropdown = (Await skillMapService.GetDropDownSkillMapEvaluation(self, type, userSEQ, careerPathId))
            If skillMapDropdown.Count = 0 Then Return RedirectToAction("Evaluate", New With {self, type, userSEQ, careerPathId})

            skillMapId = skillMapDropdown.First.Value
        End If

        Return RedirectToAction("Evaluate", New With {self, type, userSEQ, careerPathId, skillMapId})
    End Function


    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function Evaluate(v As EvaluateSkillMapViewModel, operation As String) As Task(Of ActionResult)
        If operation = "temp-save" Then
            Await skillMapService.TempSave(v)

            Return RedirectToAction("Evaluate", New With {.self = v._self, .type = v._type, .careerPathId = v.CareerPathId, .skillMapId = v.SkillMapId})
        ElseIf operation = "submit" Then
            Await skillMapService.Submit(v)

            Return RedirectToAction("Evaluate", New With {.self = v._self, .type = v._type, .careerPathId = v.CareerPathId, .skillMapId = v.SkillMapId})
        ElseIf operation = "remand" Then
            Await skillMapService.Remand(v)

            Return RedirectToAction("Evaluate", New With {.self = v._self, .type = v._type, .careerPathId = v.CareerPathId, .skillMapId = v.SkillMapId, .userSEQ = v.EmployeeId})
        ElseIf operation = "public" Then
            Await skillMapService.PublicEvaluate(v)

            Return RedirectToAction("Evaluate", New With {.self = v._self, .type = v._type, .careerPathId = v.CareerPathId, .skillMapId = v.SkillMapId, .userSEQ = v.EmployeeId})
        End If

        ' ÉGÉâÅ[Çï\é¶Ç∑ÇÈ
        ViewBag.ErrorMessage = Message.ERROR_NG
        Return View("ErrorMessage")
    End Function

    Public Async Function GetCarrerPathDropdown(self As Integer, type As Integer, EmployeeId As Integer) As Task(Of JsonResult)
        Dim result = Await skillMapService.GetEvaluationPeriodListAsync(self, type, EmployeeId)

        Return Json(result, JsonRequestBehavior.AllowGet)
    End Function

    Public Async Function GetSkillMapDropdown(self As Integer, type As Integer, careerPathId As Integer, Optional EmployeeId As Integer = 0) As Task(Of JsonResult)
        Dim result = Await skillMapService.GetDropDownSkillMapEvaluation(self, type, EmployeeId, careerPathId)

        Return Json(result, JsonRequestBehavior.AllowGet)
    End Function

    Public Async Function ShowSkillMapModal(self As Integer, type As Integer, Optional userSEQ As Integer = 0, Optional careerPathId As Integer = 0) As Task(Of ActionResult)
        Dim viewModel = Await skillMapService.GetDropDownSkillMapEvaluation(self, type, userSEQ, careerPathId)

        Return PartialView("_SearchSkillMapModal", viewModel)
    End Function
End Class
