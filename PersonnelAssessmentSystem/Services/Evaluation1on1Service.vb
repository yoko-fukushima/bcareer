Imports System.Globalization
Imports System.Threading.Tasks
Imports System.Transactions
Imports iTextSharp.text.pdf.AcroFields
Imports log4net
Imports Microsoft.VisualBasic.ApplicationServices
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class Evaluation1on1Service
    Private ReadOnly logger As ILog = LogManager.GetLogger("Evaluation1on1Service")
    Private ReadOnly evaluation1on1SQL As Evaluation1on1SQL
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly userService As UserService

    Sub New(db)
        evaluation1on1SQL = New Evaluation1on1SQL(db)
        userService = New UserService(db)
        userSQL = New UserSQL(db)
    End Sub

    ' 権限チェック
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim user = Await userService.GetUserAsync(id)

        If (corpSEQ <> user.事業所SEQ) Then
            Throw New ResourceNotFoundException("ユーザが存在しません。")
        End If

        Return True
    End Function
    ' [get] GetListSheet1on1Async
    Public Async Function GetListSheet1on1Async(
        userSEQ As String, Optional DateFrom As String = Nothing, Optional DateTo As String = Nothing
    ) As Task(Of SheetEvaluationManagementPageViewModel)

        Dim SheetEvaluationManagements = Await evaluation1on1SQL.ListSheetEvaluationManagementAsync(userSEQ, DateFrom, DateTo)
        Dim listSheet1on1 As New SheetEvaluationManagementPageViewModel
        If SheetEvaluationManagements.Count > 0 Then
            For Each item As SheetEvaluationManagement In SheetEvaluationManagements
                listSheet1on1.SheetEvaluationManagement.Add(New SheetEvaluationManagementViewModel With {
                .Id = item.Id,
                .実施予定日 = item.実施予定日,
                .Status = item.Status,
                .対象期間From = item.対象期間From,
                .対象期間To = item.対象期間To,
                .実施時間From = item.実施時間From,
                .実施時間To = item.実施時間To,
                .対象者 = item.対象者,
                .メンタ一 = item.メンタ一,
                .userSEQ = item.userSEQ,
                .名 = item.名,
                .実施時間 = item.実施時間
            })
            Next
        End If
        Return listSheet1on1

    End Function

    ' [get] GetSettingSheet1on1Async
    Public Async Function GetSettingSheet1on1Async(
        CorpSEQ As Integer, Optional StaffNo As String = Nothing
    ) As Task(Of SettingSheetQuestionViewModel)

        Dim settingSheets = Await evaluation1on1SQL.ListSettingSheetQuestionAsync(CorpSEQ)
        Dim listSettingSheet1on1 As New SettingSheetQuestionViewModel()
        For Each item As SettingSheetQuestion In settingSheets
            listSettingSheet1on1.ListQuestion.Add(New SettingSheetQuestionListViewModel With {
                .Id = item.Id,
                .質問内容 = item.質問内容,
                .メンタ一 = item.メンタ一,
                .No = item.No,
                .CorpSEQ = item.CorpSEQ
            })
        Next

        Return listSettingSheet1on1
    End Function


    ' [get] GetSettingPlan1on1Async
    Public Async Function GetSettingPlan1on1Async(
         SheetEvaluationManagementId As Integer, Optional StaffNo As String = Nothing
    ) As Task(Of SettingPlanViewModel)

        Dim settingPlanSheets = Await evaluation1on1SQL.ListSettingPlanAsync(SheetEvaluationManagementId)
        Dim listSettingPlanSheets As New SettingPlanViewModel()
        For Each item As SettingPlan In settingPlanSheets
            listSettingPlanSheets.ListPlan.Add(New SettingPlanListViewModel With {
                .Id = item.Id,
                .SheetEvaluationManagementId = item.SheetEvaluationManagementId,
                .PreviousPlan = item.PreviousPlan,
                .Review = item.Review,
                .NextPlan = item.NextPlan,
                .StaffNo = item.StaffNo
            })
        Next
        Return listSettingPlanSheets
    End Function

    ' [get] GetAnswerNo1Sheet1on1Async
    Public Async Function GetAnswerNo1Sheet1on1Async(
        SheetEvaluationManagementId As Integer, Optional StaffNo As String = Nothing
    ) As Task(Of AnswerNo1SheetViewModel)

        Dim answerNo1Sheet1on1 = Await evaluation1on1SQL.ListAnswerNo1SheetAsync(SheetEvaluationManagementId)
        Dim listAnswerNo1Sheet1on1 As New AnswerNo1SheetViewModel()
        For Each item As AnswerNo1Sheet In answerNo1Sheet1on1
            listAnswerNo1Sheet1on1.AnswerNo1Sheet.Add(New AnswerNo1SheetListViewModel With {
                .Id = item.Id,
                .SheetEvaluationManagementId = item.SheetEvaluationManagementId,
                .Category = item.Category,
                .Experience = item.Experience,
                .Importance = item.Importance,
                .NextAction = item.NextAction,
                .StaffNo = item.StaffNo
            })
        Next
        Return listAnswerNo1Sheet1on1
    End Function

    ' [get] GetAnswerSheet1on1Async
    Public Async Function GetAnswerSheet1on1Async(
        SheetEvaluationManagementId As Integer, Optional StaffNo As String = Nothing
    ) As Task(Of AnswerSheetViewModel)

        Dim answerSheet1on1 = Await evaluation1on1SQL.ListAnswerSheetAsync(SheetEvaluationManagementId)
        Dim listAnswerSheet1on1 As New AnswerSheetViewModel()
        For Each item As AnswerSheet In answerSheet1on1
            listAnswerSheet1on1.AnswerSheet.Add(New AnswerSheetListViewModel With {
                .Id = item.Id,
                .SheetEvaluationManagementId = item.SheetEvaluationManagementId,
                .Answer = item.Answer,
                .No = item.No,
                .StaffNo = item.StaffNo
            })
        Next
        Return listAnswerSheet1on1
    End Function
    ' [get] GetNewTargetSheetCareerPath1on1Async
    Public Async Function GetNewTargetSheetCareerPath1on1Async(
         userId As Integer,
         dateFrom As String,
         dateTo As String) As Task(Of SheetMasterViewModel)
        Dim NewTargetSheetCareerPath1on1 As SheetMasterViewModel = Nothing
        Dim assessementEmployeee = Await evaluation1on1SQL.ListTargetSheetAsync(userId)
        If assessementEmployeee.Count > 0 Then
            Dim ids = assessementEmployeee.Select(Function(x) x.キャリアパスId).ToList()
            Dim dateF As Date
            Dim dateT As Date
            DateTime.TryParseExact(dateFrom, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dateF)
            DateTime.TryParseExact(dateTo, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dateT)
            Dim careerPath = If(Await evaluation1on1SQL.FindLastedCareerPathInPeriod(ids, dateF, dateT), New キャリアパス With {
                    .Id = 0,
                    .評価回数 = 0
                })

            NewTargetSheetCareerPath1on1 = New SheetMasterViewModel With {
                .キャリアパスId = careerPath.Id,
                .Half = careerPath.評価回数,
                .AssessmentEmployeeId = assessementEmployeee(0).Id
                }
        End If
        Return NewTargetSheetCareerPath1on1
    End Function

    ' [get] GetSheetMasterViewModel1on1Async
    Public Async Function GetSheetMasterViewModel1on1Async(
Optional corpSEQ As Integer = 0, Optional userSEQ As String = Nothing, Optional EvaluationId As String = Nothing, Optional selectedUserId As String = Nothing, Optional dateFrom As String = Nothing, Optional dateTo As String = Nothing
    ) As Task(Of SheetMasterViewModel)
        Dim viewModel = New SheetMasterViewModel With {
            .DateFrom = DateTime.Now.ToString("yyyy/MM"), 'default init value
            .DateTo = DateTime.Now.ToString("yyyy/MM"), 'default init value        
            .EmployeeViewModel = New EmployeeViewModel With {
            .DateFrom = DateTime.Now.ToString("yyyy/MM"), 'default init value
            .DateTo = DateTime.Now.ToString("yyyy/MM") 'default init value
            }
        }
        ' 権限チェック
        If selectedUserId IsNot Nothing Then
            Await Can(CInt(selectedUserId))
        End If


        Dim GetNewTargetSheetCareerPath1on1 As SheetMasterViewModel = Nothing
        Dim isSelf As Boolean = False

        If (selectedUserId IsNot Nothing) Then

            viewModel.SheetEvaluationManagements = Await GetListSheet1on1Async(selectedUserId, dateFrom, dateTo)
            viewModel.selectedUserId = selectedUserId
            Dim userInfo = Await userSQL.GetUserDbAsync(selectedUserId)
            viewModel.社員番号 = userInfo.会社社員番号
            viewModel.SettingSheetQuestions = Await GetSettingSheet1on1Async(userInfo.事業所SEQ, selectedUserId)
            GetNewTargetSheetCareerPath1on1 = Await GetNewTargetSheetCareerPath1on1Async(CInt(selectedUserId), dateFrom, dateTo)
            isSelf = False

        Else

            Dim userInfo = Await userSQL.GetUserDbAsync(userSEQ)
            viewModel.selectedUserId = selectedUserId
            viewModel.社員番号 = userInfo.会社社員番号
            viewModel.SheetEvaluationManagements = Await GetListSheet1on1Async(userSEQ, dateFrom, dateTo)
            isSelf = True
            viewModel.SettingSheetQuestions = Await GetSettingSheet1on1Async(userInfo.事業所SEQ, userSEQ)
            GetNewTargetSheetCareerPath1on1 = Await GetNewTargetSheetCareerPath1on1Async(CInt(userSEQ), dateFrom, dateTo)
        End If
        If GetNewTargetSheetCareerPath1on1 IsNot Nothing AndAlso Not IsDBNull(GetNewTargetSheetCareerPath1on1.AssessmentEmployeeId) AndAlso Not IsDBNull(GetNewTargetSheetCareerPath1on1.キャリアパスId) AndAlso Not IsDBNull(GetNewTargetSheetCareerPath1on1.Half) Then
            viewModel.AssessmentEmployeeId = GetNewTargetSheetCareerPath1on1.AssessmentEmployeeId
            viewModel.キャリアパスId = GetNewTargetSheetCareerPath1on1.キャリアパスId
            viewModel.Half = GetNewTargetSheetCareerPath1on1.Half
        End If

        If viewModel.SheetEvaluationManagements IsNot Nothing Then

            If EvaluationId IsNot Nothing Then
                Dim indexSelectedEvaluation As Integer = viewModel.SheetEvaluationManagements.SheetEvaluationManagement.FindIndex(Function(e) e.Id = CInt(EvaluationId))
                viewModel.AnswerSheets = Await GetAnswerSheet1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).Id)
                viewModel.AnswerNo1Sheets = Await GetAnswerNo1Sheet1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).Id)
                viewModel.SettingPlans = Await GetSettingPlan1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).Id)
                viewModel.SheetMaster = Await GetSheetMaster1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).Id)
                If viewModel.SheetMaster Is Nothing Then
                    viewModel.SheetMaster = New SheetMasterListViewModel()
                End If
                viewModel.SheetMaster.SheetEvaluationManagementId = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).Id
                viewModel.SheetEvaluationManagementId = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).Id
                viewModel.SheetMaster.DueDate = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation).対象期間To
                viewModel.SheetEvaluationManagements.SheetEvaluationManagementNoneList = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(indexSelectedEvaluation)
            Else
                If viewModel.SheetEvaluationManagements.SheetEvaluationManagement.Count > 0 Then
                    viewModel.AnswerSheets = Await GetAnswerSheet1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).Id)
                    viewModel.AnswerNo1Sheets = Await GetAnswerNo1Sheet1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).Id)
                    viewModel.SettingPlans = Await GetSettingPlan1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).Id)

                    viewModel.SheetMaster = Await GetSheetMaster1on1Async(viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).Id)
                    If viewModel.SheetMaster Is Nothing Then
                        viewModel.SheetMaster = New SheetMasterListViewModel()
                    End If
                    viewModel.SheetMaster.SheetEvaluationManagementId = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).Id
                    viewModel.SheetEvaluationManagementId = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).Id
                    viewModel.SheetMaster.DueDate = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0).対象期間To
                    viewModel.SheetEvaluationManagements.SheetEvaluationManagementNoneList = viewModel.SheetEvaluationManagements.SheetEvaluationManagement(0)
                End If
            End If
            If viewModel.AnswerNo1Sheets Is Nothing Then
                viewModel.AnswerNo1Sheets = New AnswerNo1SheetViewModel()
            End If

            If viewModel.AnswerNo1Sheets.AnswerNo1Sheet Is Nothing OrElse viewModel.AnswerNo1Sheets.AnswerNo1Sheet.Count = 0 Then
                viewModel.AnswerNo1Sheets.AnswerNo1Sheet = New List(Of AnswerNo1SheetListViewModel) From {
                        New AnswerNo1SheetListViewModel With {.Category = "スキル"},
                        New AnswerNo1SheetListViewModel With {.Category = "仕事"},
                        New AnswerNo1SheetListViewModel With {.Category = "チーム"}
                        }
            End If
            viewModel.EvaluationListNew = viewModel.SheetEvaluationManagements.SheetEvaluationManagement.Select(Function(e) _
                New CustomSelectListItem With {
                    .Status = e.Status,
                    .Value = e.Id.ToString(),
                    .Text = $"{e.実施予定日:yyyy-MM-dd} ({e.実施予定日.ToString("ddd", New CultureInfo("ja-JP"))}) {e.実施時間From:HH:mm} - {e.実施時間To:HH:mm}"
                }).ToList()
            viewModel.isSelf = isSelf
            viewModel.UserSEQ = userSEQ
            viewModel.EvaluationId = EvaluationId
        End If
        Return viewModel
    End Function


    ' [get] GetSheetMaster1on1Async
    Public Async Function GetSheetMaster1on1Async(
        Optional SheetEvaluationManagementId As Integer = Nothing, Optional StaffNo As String = Nothing
    ) As Task(Of SheetMasterListViewModel)
        Dim sheetMaster1on1 As SheetMasterListViewModel = Nothing
        Dim sheetMaster1on1Item = Await evaluation1on1SQL.FindSheetMasterId(SheetEvaluationManagementId)
        If StaffNo IsNot Nothing Then
            sheetMaster1on1Item = Await evaluation1on1SQL.FindSheetMasterStaffNo(StaffNo)
        End If

        If sheetMaster1on1Item IsNot Nothing Then
            sheetMaster1on1 = New SheetMasterListViewModel With {
              .Id = sheetMaster1on1Item.Id,
             .SheetEvaluationManagementId = sheetMaster1on1Item.SheetEvaluationManagementId,
             .StaffNo = sheetMaster1on1Item.StaffNo,
             .ImplementDate = sheetMaster1on1Item.ImplementDate,
             .DueDate = sheetMaster1on1Item.DueDate,
             .IdealImageAfter6M = sheetMaster1on1Item.IdealImageAfter6M,
             .MemoMeeting = sheetMaster1on1Item.MemoMeeting,
             .StaffMemo = sheetMaster1on1Item.StaffMemo,
             .TypeSaveId = sheetMaster1on1Item.TypeSaveId
         }
        End If
        Return sheetMaster1on1

    End Function
    ''' <summary>
    ''' InsertUpdateSheet1on1
    ''' </summary>
    ''' <param name="corpSEQ"></param>
    ''' <param name="v"></param>
    ''' <returns></returns>
    Public Async Function InsertUpdateSheet1on1(v As SheetMasterViewModel, Optional corpSEQ As Integer = 0) As Task
        If v.selectedUserId IsNot Nothing Then
            Await Can(CInt(v.selectedUserId))
        End If
        Using transaction = New TransactionScope(TransactionScopeAsyncFlowOption.Enabled)
            Await evaluation1on1SQL.CreateUpdateSheetEvaluationManagementAsync(v)
            Await evaluation1on1SQL.CreateUpdateSheetMasterAsync(v)
            Await evaluation1on1SQL.CreateUpdateAnswerNo1SheetAsync(v)
            Await evaluation1on1SQL.CreateUpdateAnswerSheetAsync(v)
            Await evaluation1on1SQL.CreateUpdateSettingPlanAsync(v)
            transaction.Complete()
        End Using
    End Function
    Public Async Function DeleteSheet1on1(id As Integer) As Task
        Await evaluation1on1SQL.DeleteSheet1on1(id)
    End Function

    ' Format TargetPeriodDate
    Public Async Function TargetPeriodDate(
         TargetPeriodFrom As String, TargetPeriodTo As String
    ) As Task(Of EmployeeViewModel)
        Dim viewModel As New EmployeeViewModel()
        If TargetPeriodFrom Is Nothing OrElse TargetPeriodTo Is Nothing Then Return viewModel

        Dim dtFrom As Date
        Dim dtTo As Date

        If Date.TryParseExact(TargetPeriodFrom, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dtFrom) Then
            viewModel.DateFrom = dtFrom.ToString("yyyy/MM")
        Else
            viewModel.DateFrom = ""
        End If

        If Date.TryParseExact(TargetPeriodTo, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dtTo) Then
            viewModel.DateTo = dtTo.ToString("yyyy/MM")
        Else
            viewModel.DateTo = ""
        End If

        Return viewModel
    End Function

End Class