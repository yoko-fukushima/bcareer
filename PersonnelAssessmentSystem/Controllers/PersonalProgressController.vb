Imports Microsoft.AspNet.Identity
Imports System.Threading.Tasks
Imports PersonnelAssessmentSystem.IdentityExtension
Imports log4net

<Authorize>
Public Class PersonalProgressController
    Inherits Controller

    Private ReadOnly assessmentService As AssessmentService
    Private ReadOnly userService As UserService
    Private ReadOnly careerPathService As CareerPathService
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("PersonalProgressController")

    Sub New()
        assessmentService = New AssessmentService(db)
        userService = New UserService(db)
        careerPathService = New CareerPathService(db)
    End Sub

    ' [GET] 個人評価進捗管理
    ' [GET] /PersonalProgress/Progress
    '
    Public Async Function Progress(careerPathId As Integer, userSEQ As Integer) As Task(Of ActionResult)
        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await assessmentService.GetPersonalProgressPageAsync(corpSEQ, careerPathId, userSEQ)
        Return View(model)
    End Function

    ' [GET] 個人評価進捗管理
    ' [GET] /PersonalProgress/ProgressDefault
    '
    Public Async Function ProgressDefault() As Task(Of ActionResult)
        Dim userSEQ = User.Identity.GetUserId
        Dim loginUser = Await UserService.GetUserAsync(userSEQ)

        Dim careerPathId = -1
        If loginUser.評価キャリアパスId IsNot Nothing Then
            careerPathId = loginUser.評価キャリアパスId
        End If

        Return RedirectToAction("Progress", New With {.careerPathId = careerPathId, userSEQ})
    End Function

    ' [GET] 社員のシート
    ' [GET] /PersonalProgress/AllProgress
    '
    Public Async Function AllProgress(Optional year? As Integer = Nothing,
                                      Optional filterName As String = Nothing,
                                      Optional filterPosition As String = Nothing,
                                      Optional filterDepart As String = Nothing,
                                      Optional filterSheet As String = Nothing,
                                      Optional filterProgress As String = Nothing
                                      ) As Task(Of ActionResult)
        Dim viewModels = New PersonalProgressPageViewModel()
        If Not String.IsNullOrEmpty(Request.QueryString("sortField1")) Then

            For i As Integer = 1 To 5
                Dim field = Request.QueryString("sortField" & i)
                Dim order = Request.QueryString("sortOrder" & i)

                If Not String.IsNullOrEmpty(field) Then
                    field = If(field = "所属部署", "部門", field)
                    viewModels.SortFields.Add(field)
                    viewModels.SortOrders.Add(order)
                End If
            Next
        End If
        If Not String.IsNullOrEmpty(filterName) Then
            viewModels.FilterModel.氏名 = filterName
        End If
        If Not String.IsNullOrEmpty(filterPosition) Then
            viewModels.FilterModel.役職 = filterPosition
        End If
        If Not String.IsNullOrEmpty(filterDepart) Then
            viewModels.FilterModel.部署 = filterDepart
        End If
        If Not String.IsNullOrEmpty(filterSheet) Then
            viewModels.FilterModel.シート = filterSheet
        End If
        If Not String.IsNullOrEmpty(filterProgress) Then
            viewModels.FilterModel.進捗 = filterProgress
        End If

        Dim corpSEQ = User.Identity.GetCorpId
        Dim model = Await assessmentService.GetAllProgress(corpSEQ, year, viewModels)
        If viewModels.FilterModel Is Nothing Then
            viewModels.FilterModel = New FilterColumnModel()
        End If
        viewModels.FilterModel.進捗 = ConvertStatusProgress(filterProgress)

        model.FilterModel = viewModels.FilterModel
        Return View(model)
    End Function

    Private Function ConvertStatusProgress(progress As String) As String
        Select Case progress
            Case "0"
                Return "評価準備"
            Case "1"
                Return "目標入力中"
            Case "2"
                Return "目標承認待ち"
            Case "4"
                Return "目標承認済み"
            Case "5"
                Return "自己評価中"
            Case "6"
                Return "一次評価中"
            Case "7"
                Return "二次評価中"
            Case "8"
                Return "評価済"
            Case "9"
                Return "公開済"
            Case Else
                Return ""
        End Select

    End Function
End Class

