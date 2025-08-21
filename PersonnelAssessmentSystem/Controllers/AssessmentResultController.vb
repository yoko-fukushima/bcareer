Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Data.Entity

<Authorize>
Public Class AssessmentResultController
    Inherits System.Web.Mvc.Controller

    Private ReadOnly assessmentResultService As AssessmentResultService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("AssessmentResultController")

    Sub New()
        assessmentResultService = New AssessmentResultService(db)
    End Sub

    ' [GET] 社員管理シート
    ' [GET] /AssessmentResult/Bonus
    '
    Public Async Function Bonus(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim employeePDFDetail = Await assessmentResultService.GetBonusPDFAsync(assessmentEmployeeId)
        Dim fileName = employeePDFDetail.年度.ToString + "_賞与支給通知(" + employeePDFDetail.ユーザ名 + ").pdf"
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment; filename=" + fileName)
        ' createUserPdf内でoutputStreamがクローズされる。
        PdfUtil.CreateBonusPdf(Response.OutputStream, employeePDFDetail)

        Return New EmptyResult()
    End Function

    ' [GET] 社員管理シート
    ' [GET] /AssessmentResult/Bonus2Times
    '
    Public Async Function Bonus2Times(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim employeePDFDetail = Await assessmentResultService.GetBonus2TimesPDFAsync(assessmentEmployeeId)
        Dim fileName = employeePDFDetail.年度.ToString + "_賞与支給通知(" + employeePDFDetail.ユーザ名 + ").pdf"
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment; filename=" + fileName)
        ' createUserPdf内でoutputStreamがクローズされる。
        PdfUtil.CreateBonus2TimesPdf(Response.OutputStream, employeePDFDetail)

        Return New EmptyResult()
    End Function


    ' [GET] 社員管理シート
    ' [GET] /AssessmentResult/Salary
    '
    Public Async Function Salary(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim employeePDFDetail = Await assessmentResultService.GetSalaryPDFAsync(assessmentEmployeeId)
        Dim fileName = employeePDFDetail.年度.ToString + "_昇給・賞与通知書(" + employeePDFDetail.ユーザ名 + ").pdf"
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment; filename=" + fileName)
        ' createUserPdf内でoutputStreamがクローズされる。
        PdfUtil.CreateSalaryPdf(Response.OutputStream, employeePDFDetail)

        Return New EmptyResult()
    End Function

    ' [GET] 社員管理シート
    ' [GET] /AssessmentResult/Salary2Times
    '
    Public Async Function Salary2Times(assessmentEmployeeId As Integer) As Task(Of ActionResult)
        ' 入力値を確認する
        If Not ModelState.IsValid Then
            ViewBag.ErrorMessage = Message.ERROR_NG
            Return View("ErrorMessage")
        End If

        Dim employeePDFDetail = Await assessmentResultService.GetSalary2TimesPDFAsync(assessmentEmployeeId)
        Dim fileName = employeePDFDetail.年度.ToString + "_昇給・賞与通知書(" + employeePDFDetail.ユーザ名 + ").pdf"
        Response.ContentType = "application/pdf"
        Response.AddHeader("content-disposition", "attachment; filename=" + fileName)
        ' createUserPdf内でoutputStreamがクローズされる。
        PdfUtil.CreateSalary2TimesPdf(Response.OutputStream, employeePDFDetail)

        Return New EmptyResult()

    End Function

End Class
