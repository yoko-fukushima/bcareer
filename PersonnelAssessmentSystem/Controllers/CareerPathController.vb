Imports System.Data.Entity.Migrations
Imports System.Threading.Tasks
Imports iTextSharp.text.pdf
Imports log4net
Imports Microsoft.AspNet.Identity
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

<Authorize>
Public Class CareerPathController
    Inherits Controller

    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("CareerPathController")
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSectionSQL As CorpSectionSQL
    Private ReadOnly corpPositionSQL As CorpPositionSQL
    Private ReadOnly employeeSQL As EmployeeSQL
    Private ReadOnly careerPathSQL As CareerPathSQL

    Sub New()
        careerPathService = New CareerPathService(db)
        userSQL = New UserSQL(db)
        corpSectionSQL = New CorpSectionSQL(db)
        corpPositionSQL = New CorpPositionSQL(db)
        employeeSQL = New EmployeeSQL(db)
        careerPathSQL = New CareerPathSQL(db)
    End Sub

    ' [GET] キャリアパス
    ' [GET] /CareerPath/Setting
    '
    <CustomAuthorizeAdmin>
    Public Async Function Setting(Optional careerPathId As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await careerPathService.GetCareerPathSettingAsync(corpSEQ, careerPathId)

        Return View(model)
    End Function

    ' [GET] キャリアパス
    ' [GET] /CareerPath/CareerPathDetail
    '
    <CustomAuthorizeAdmin>
    Public Async Function CareerPathDetail(careerPathId As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await careerPathService.GetCareerPathDetailAsync(corpSEQ, careerPathId)
        Dim isAdmin = HttpContext.Session("CurrentPermission")
        PolicyUtil.SetSessionPermission(isAdmin)

        Return View(model)
    End Function

    ' [GET] キャリアパス
    ' [GET] /CareerPath/CareerPath
    '
    Public Async Function CareerPath(Optional careerPathId As Integer? = Nothing) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim isAdmin = HttpContext.Session("CurrentPermission")
        PolicyUtil.SetSessionPermission(isAdmin)

        Dim model = Await careerPathService.GetCareerPathTableAsync(corpSEQ, careerPathId, isAdmin)

        Return View(model)
    End Function

    ' [GET] キャリアパス
    ' [GET] /CareerPath/CareerPathPrint
    '
    Public Async Function CareerPathPrint(careerPathId As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim isAdmin = PolicyUtil.IsAdmin OrElse (PolicyUtil.IsAdminPermission AndAlso Session("pre1Uri") IsNot Nothing AndAlso Session("pre1Uri").ToString().ToLower().Contains("true"))
        PolicyUtil.SetSessionPermission(isAdmin)
        Dim model = Await careerPathService.GetCareerPathTableAsync(corpSEQ, careerPathId, isAdmin)

        Return View(model)
    End Function

    ' [GET] キャリアパス
    ' [GET] /CareerPath/CreateCareerPath
    '
    <CustomAuthorizeAdmin>
    Public Async Function CreateCareerPath(careerPathId As Integer?) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await careerPathService.GetEmptyCareerPath(corpSEQ, careerPathId)

        Return View(model)
    End Function


    ' [CREATE] キャリアパス
    ' [POST] /CareerPath/CreateCareerPath
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateCareerPath(viewModel As CareerPathCreatePageViewModel) As Task(Of ActionResult)
        If viewModel.キャリアパス名 is Nothing Then
            Throw New ResourceNotFoundException("キャリアパス名を入力してください。")
        End If
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await careerPathService.CreateCareerPathAsync(corpSEQ, viewModel.年度, viewModel.キャリアパス名)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("StageCount", "CareerPathStage", New With {.CareerPathId = model.Id})
    End Function

    ' [DELETE] キャリアパス
    ' [POST] /CareerPath/DeleteCareerPath
    '
    <CustomAuthorizeAdmin>
    Public Async Function DeleteCareerPath(careerPathId As Integer) As Task(Of ActionResult)
        Await careerPathService.DeleteCareerPathAsync(careerPathId)
        TempData(Message.INFO_MESSAGE_BOX) = "削除しました。"
        Return RedirectToAction("Setting")
    End Function


    ' [GET] キャリアパス
    ' [GET] /CareerPath/GeneralCareerPathPrint
    '
    Public Async Function GeneralCareerPathPrint(careerPathId As Integer, stageChoose As String) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim userSEQ = User.Identity.GetUserId
        Dim userInfo = Await userSQL.GetUserDbAsync(userSEQ)
        Dim modelCareer As CareerPathTablePageViewModel = Nothing

        Dim section = Await corpSectionSQL.GetSectionAsync(corpSEQ)
        Dim position = Await corpPositionSQL.GetPositionAsync(corpSEQ)

        If userInfo.評価キャリアパスId IsNot Nothing Then
            Try
                modelCareer = Await careerPathService.GetCareerPathTableForHomeAsync(corpSEQ, userSEQ, userInfo.評価キャリアパスId)
            Catch ex As ErrorPageException
                ' Do nothing
            End Try
        End If

        'Career path information
        Dim careerYear = modelCareer.キャリアパス.年度 & "年"
        Dim careerTimes = modelCareer.キャリアパス.評価回数 & "回目"
        Dim careerName = modelCareer.キャリアパス.キャリアパス名

        'Staff information
        Dim staffNo = userInfo.会社社員番号
        Dim staffName = userInfo.姓 & "　" & userInfo.名
        Dim gender = GetSex(userInfo.性別)

        Dim birthDate = userInfo.生年月日
        Dim joinDateStr = userInfo.入社年月日.ToString("yyyy年MM月dd日") & "入社"

        'Department and Position
        Dim department = section.部署名称
        Dim positionName = position.役職名称
        Dim careerPathDate = ""

        'Calculate start date of career path
        If modelCareer.キャリアパス.評価回数 = 1 Then
            careerPathDate = modelCareer.キャリアパス.年度 & "/" & modelCareer.キャリアパス.評価期間設定.上期開始月_1回目.ToString().PadLeft(2, "0"c) & "/01 時点"
        ElseIf modelCareer.キャリアパス.評価回数 = 2 Then
            careerPathDate = modelCareer.キャリアパス.年度 & "/" & modelCareer.キャリアパス.評価期間設定.上期開始月_2回目.ToString().PadLeft(2, "0"c) & "/01 時点"
        End If
        Dim careerPathDt As Date = Date.ParseExact(careerPathDate.Substring(0, 10), "yyyy/MM/dd", Globalization.CultureInfo.InvariantCulture)

        'Age from date of birth to start date of career path
        Dim staffAge As String = GetAge(birthDate, careerPathDt)

        'Number of years of work from the date of joining the company to the date of starting career path
        Dim yearWorking As String = GetLengthOfServiceBetweenDates(userInfo.入社年月日, careerPathDt)

        Dim modelReturn = New GeneralCareerPathViewModel With {
                .CareerYear = careerYear,
                .CareerTimes = careerTimes,
                .CareerName = careerName,
                .StaffNo = staffNo,
                .StaffName = staffName,
                .Gender = gender,
                .JoinDate = joinDateStr,
                .StaffAge = staffAge,
                .Department = department,
                .Position = positionName,
                .CareerPathDate = careerPathDate,
                .YearWorking = yearWorking,
                .CareerPath = modelCareer,
                .StageChoose = stageChoose
            }

        Return View(modelReturn)
    End Function

    Private Function GetLengthOfServiceBetweenDates(startDate As Date, endDate As Date) As String

        ' If the start date is greater than the end date, display a full-width hyphen.
        If startDate > endDate Then
            Return "―"
        End If

        ' Specify start and end dates using only year and month
        Dim startD As Date = New Date(startDate.Year, startDate.Month, 1)
        Dim endD As Date = New Date(endDate.Year, endDate.Month, 1)

        ' Calculate the number of years and months
        Dim years As Integer = DateDiff(DateInterval.Year, startD, endD)
        Dim months As Integer = DateDiff(DateInterval.Month, startD.AddYears(years), endD)

        ' Adjust if month is negative
        If months < 0 Then
            years -= 1
            months = 12 + months
        End If

        Return String.Format("{0}年 {1}ヶ月", years, months)
    End Function
    Private Function GetSex(val As Integer) As String
        If val = 0 Then
            Return "男"
        Else
            Return "女"
        End If
    End Function
    Private Function GetAge(birthDay As Date, endDate As Date) As String
        Dim age As Integer = endDate.Year - birthDay.Year

        If birthDay > endDate.AddYears(-age) Then
            age -= 1
        End If

        Return String.Format("{0}歳", age)
    End Function

    ' [POST] /CareerPath/CopyCareerPath
    '
    <CustomAuthorizeAdmin>
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CopyCareerPath(careerPathId As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim newCareerPathId = Await careerPathService.CopyCareerPathAsync(corpSEQ, careerPathId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("StageDisplay", "CareerPathStage", New With {.CareerPathId = newCareerPathId})
    End Function

    ' [POST] /CareerPath/CreateOrUpdateCareerPathDisplayOrder
    '
    <HttpPost>
    <ValidateAntiForgeryToken>
    Public Async Function CreateOrUpdateCareerPathDisplayOrder(numberOrderList As CareerPathDisplayOrderViewModel, careerPathId As Integer) As Task(Of ActionResult)
        Await careerPathService.CreateOrUpdateCareerPathDisplayOrder(numberOrderList, careerPathId)
        TempData(Message.INFO_MESSAGE_BOX) = Message.INFO_OK
        Return RedirectToAction("CareerPath", "CareerPath", New With {careerPathId})
    End Function
End Class

