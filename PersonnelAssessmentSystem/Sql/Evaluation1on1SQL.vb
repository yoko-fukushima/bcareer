Imports System.Data.Entity
Imports System.Data.Entity.Migrations
Imports System.Globalization
Imports System.Threading.Tasks
Imports System.Web.UI.WebControls.Expressions
Imports log4net
Imports PersonnelAssessmentSystem.Migrations

Public Class Evaluation1on1SQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("Evaluation1on1SQL")
    Private ReadOnly db As ApplicationDbContext
    Public Sub New(db As ApplicationDbContext)
        Me.db = db
    End Sub

    ''' <summary>
    ''' CreateUpdateSheetMasterAsync
    ''' </summary>
    ''' <param name="v"></param>
    ''' <param name="corpSEQ"></param>
    ''' <returns></returns>

    Public Async Function CreateUpdateSheetMasterAsync(v As SheetMasterViewModel, Optional corpSEQ As Integer = 0) As Task

        If v.SheetMaster Is Nothing Then Return

        Dim existSheetMaster As SheetMaster = Nothing
        If Not IsDBNull(v.SheetMaster.Id) Then
            existSheetMaster = db.SheetMasters.Find(v.SheetMaster.Id)
        End If

        If existSheetMaster IsNot Nothing Then
            existSheetMaster.IdealImageAfter6M = v.SheetMaster.IdealImageAfter6M
            existSheetMaster.MemoMeeting = v.SheetMaster.MemoMeeting
            existSheetMaster.SheetEvaluationManagementId = v.SheetEvaluationManagementId
            existSheetMaster.TypeSaveId = v.Status
            existSheetMaster.StaffMemo = v.SheetMaster.StaffMemo
            existSheetMaster.UpdateDate = ModelUpdateUtil.GetNowTime()
            existSheetMaster.UpdateBy = v.UserSEQ
            existSheetMaster.StaffNo = v.UserSEQ


        Else
            db.SheetMasters.Add(New SheetMaster With {
                        .IdealImageAfter6M = v.SheetMaster.IdealImageAfter6M,
                        .MemoMeeting = v.SheetMaster.MemoMeeting,
                        .SheetEvaluationManagementId = v.SheetEvaluationManagementId,
                        .TypeSaveId = v.Status,' status = 1 is submited save, status = 2 is temp save,status = 3 is implemented 
                        .StaffMemo = v.SheetMaster.StaffMemo,
                        .DueDate = v.SheetMaster.DueDate,
                         .CreateDate = ModelUpdateUtil.GetNowTime(),
                         .UpdateDate = ModelUpdateUtil.GetNowTime(),
                         .CreateBy = v.UserSEQ,
                         .StaffNo = v.UserSEQ
                    })
        End If
        Await db.SaveChangesAsync()

    End Function

    ''' <summary>
    ''' CreateUpdateSheetEvaluationManagementAsync
    ''' </summary>
    ''' <param name="v"></param>
    ''' <param name="corpSEQ"></param>
    ''' <returns></returns>
    Public Async Function CreateUpdateSheetEvaluationManagementAsync(v As SheetMasterViewModel, Optional corpSEQ As Integer = 0) As Task
        If v.SheetEvaluationManagements Is Nothing Then Return

        Dim existSheetEvaluationManagement As SheetEvaluationManagement = Nothing
        If Not IsDBNull(v.SheetEvaluationManagementId) Then
            existSheetEvaluationManagement = db.SheetEvaluationManagements.Find(v.SheetEvaluationManagementId)
        End If

        If existSheetEvaluationManagement IsNot Nothing Then
            If v.Status = 1 Then
                existSheetEvaluationManagement.Status = 1 'implemented status
                existSheetEvaluationManagement.実施時間 = ModelUpdateUtil.GetNowTime()
            Else
                existSheetEvaluationManagement.Status = 0 '    not implement status
            End If
            existSheetEvaluationManagement.UpdateDate = ModelUpdateUtil.GetNowTime()
            existSheetEvaluationManagement.UpdateBy = v.UserSEQ

        End If

        Await db.SaveChangesAsync()
    End Function
    ''' <summary>
    ''' CreateUpdateAnswerSheetAsync
    ''' </summary>
    ''' <param name="v"></param>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Async Function CreateUpdateAnswerSheetAsync(v As SheetMasterViewModel, Optional id As Integer = 0) As Task
        If v.AnswerSheets Is Nothing Then Return
        Dim No As Integer = 2
        For Each answer In v.AnswerSheets.AnswerSheet
            Dim existAnswerSheet As AnswerSheet = Nothing
            If Not IsDBNull(answer.Id) Then
                existAnswerSheet = db.AnswerSheets.Find(answer.Id)
            End If

            If existAnswerSheet IsNot Nothing Then
                existAnswerSheet.Answer = answer.Answer
                existAnswerSheet.No = No
            Else
                db.AnswerSheets.Add(New AnswerSheet With {
              .Answer = answer.Answer,
              .SheetEvaluationManagementId = v.SheetEvaluationManagementId,
              .StaffNo = v.社員番号,
              .No = No
                    })
                Await db.SaveChangesAsync()
            End If
            No += 1
        Next
        Await db.SaveChangesAsync()
    End Function
    ''' <summary>
    ''' CreateUpdateAnswerNo1SheetAsync
    ''' </summary>
    ''' <param name="v"></param>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Async Function CreateUpdateAnswerNo1SheetAsync(v As SheetMasterViewModel, Optional id As Integer = 0) As Task
        If v.AnswerNo1Sheets Is Nothing Then Return

        For Each answer In v.AnswerNo1Sheets.AnswerNo1Sheet
            Dim existAnswerNo1Sheet As AnswerNo1Sheet = Nothing
            If Not IsDBNull(answer.Id) Then
                existAnswerNo1Sheet = db.AnswerNo1Sheets.Find(answer.Id)
            End If

            If existAnswerNo1Sheet IsNot Nothing Then
                existAnswerNo1Sheet.Experience = answer.Experience
                existAnswerNo1Sheet.Importance = answer.Importance
                existAnswerNo1Sheet.NextAction = answer.NextAction
            Else
                db.AnswerNo1Sheets.Add(New AnswerNo1Sheet With {
               .Category = answer.Category,
              .Experience = answer.Experience,
              .Importance = answer.Importance,
              .NextAction = answer.NextAction,
               .SheetEvaluationManagementId = v.SheetEvaluationManagementId,
               .StaffNo = v.社員番号
                    })
                Await db.SaveChangesAsync()
            End If
        Next
        Await db.SaveChangesAsync()
    End Function

    ''' <summary>
    ''' CreateUpdateSettingPlanAsync
    ''' </summary>
    ''' <param name="v"></param>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Async Function CreateUpdateSettingPlanAsync(v As SheetMasterViewModel, Optional id As Integer = 0) As Task
        If v.SettingPlans Is Nothing Then Return

        For Each plan In v.SettingPlans.ListPlan
            Dim existPlan As SettingPlan = Nothing
            If Not IsDBNull(plan.Id) Then
                existPlan = db.SettingPlans.Find(plan.Id)
            End If

            If existPlan IsNot Nothing Then
                existPlan.PreviousPlan = plan.PreviousPlan
                existPlan.Review = plan.Review
                existPlan.NextPlan = plan.NextPlan
            Else
                db.SettingPlans.Add(New SettingPlan With {
                .NextPlan = plan.NextPlan,
              .PreviousPlan = plan.PreviousPlan,
              .Review = plan.Review,
               .SheetEvaluationManagementId = v.SheetEvaluationManagementId,
               .StaffNo = v.社員番号
                    })
                Await db.SaveChangesAsync()
            End If
        Next
        Await db.SaveChangesAsync()
    End Function
    Public Async Function DeleteSheet1on1(id As Integer) As Task
        Dim sheetDelete = Await db.SheetEvaluationManagements.FirstOrDefaultAsync(Function(n) n.Id = id)
        If sheetDelete IsNot Nothing Then
            db.SheetEvaluationManagements.Remove(sheetDelete)
            Await db.SaveChangesAsync()
        End If
    End Function
    Public Async Function ListTargetSheetAsync(userId As Integer) As Task(Of List(Of 年度評価個人設定))
        Return Await (From a In db.年度評価個人設定 Where a.評価対象者SEQ = userId
                      Order By a.Id Descending).ToListAsync()
    End Function

    Public Async Function FindCareerPathById(careerPathId As Integer) As Task(Of キャリアパス)
        Return Await (From a In db.キャリアパス Where a.Id = careerPathId).SingleOrDefaultAsync()
    End Function


    Public Async Function ListSheetEvaluationManagementAsync(userSEQ As String, Optional DateFrom As String = Nothing, Optional DateTo As String = Nothing) As Task(Of List(Of SheetEvaluationManagement))
        Dim result = Await (From a In db.SheetEvaluationManagements Where a.対象者.Equals(userSEQ)
                            Order By a.実施予定日 Descending, a.CreateDate Descending, a.Id Ascending).ToListAsync()
        Dim dateFromParse As DateTime
        Dim dateToParse As DateTime
        If DateFrom IsNot Nothing AndAlso DateTo IsNot Nothing Then
            dateFromParse = DateTime.ParseExact(DateFrom & "/01", "yyyy/MM/dd", Nothing)
            dateToParse = DateTime.ParseExact(DateTo & "/01", "yyyy/MM/dd", Nothing).AddMonths(1).AddDays(-1)
        End If
        Return result.Where(Function(a) (a.実施予定日 >= dateFromParse) AndAlso (a.実施予定日 <= dateToParse)).ToList()
    End Function
    Public Async Function FindSheetMasterId(SheetEvaluationManagementId As Integer) As Task(Of SheetMaster)
        Return Await (From a In db.SheetMasters Where a.SheetEvaluationManagementId = SheetEvaluationManagementId
                     ).SingleOrDefaultAsync()
    End Function
    Public Async Function FindSheetMasterStaffNo(StaffNo As Integer) As Task(Of SheetMaster)
        Return Await (From a In db.SheetMasters
                      Where a.StaffNo = StaffNo AndAlso a.TypeSaveId = 1 AndAlso a.CreateDate IsNot Nothing
                      Order By a.UpdateDate Descending
                 ).FirstOrDefaultAsync()
    End Function
    Public Async Function ListAnswerSheetAsync(SheetEvaluationManagementId As Integer) As Task(Of List(Of AnswerSheet))
        Return Await (From a In db.AnswerSheets Where a.SheetEvaluationManagementId = SheetEvaluationManagementId
                      Order By a.No).ToListAsync()
    End Function
    Public Async Function ListAnswerNo1SheetAsync(SheetEvaluationManagementId As Integer) As Task(Of List(Of AnswerNo1Sheet))
        Return Await (From a In db.AnswerNo1Sheets Where a.SheetEvaluationManagementId = SheetEvaluationManagementId
                    ).ToListAsync()
    End Function
    Public Async Function ListSettingSheetQuestionAsync(CorpSEQ As Integer) As Task(Of List(Of SettingSheetQuestion))
        Return Await (From a In db.SettingSheetQuestion Where a.CorpSEQ = CorpSEQ
                      Order By a.No).ToListAsync()
    End Function

    Public Async Function ListSettingPlanAsync(SheetEvaluationManagementId As Integer) As Task(Of List(Of SettingPlan))
        Return Await (From a In db.SettingPlans Where a.SheetEvaluationManagementId = SheetEvaluationManagementId
                    ).ToListAsync()
    End Function

    Public Async Function FindSheetEvaluationManagementById(id As Integer) As Task(Of SheetEvaluationManagement)
        Return Await db.SheetEvaluationManagements.FirstOrDefaultAsync(Function(x) x.Id = id)
    End Function

    Public Async Function FindLastedCareerPathInPeriod(ids As List(Of Integer), dateFrom As Date, dateTo As Date) As Task(Of キャリアパス)
        Dim careers = Await (From a In db.キャリアパス
                             Where ids.Any(Function(y) y = a.Id)).ToListAsync()

        Return careers.Where(Function(x) Between(dateFrom, dateTo, x)).OrderByDescending(Function(x) x.年度).FirstOrDefault()
    End Function

    Public Async Function ListTargetPeriodAsync(dateFrom As String, dateTo As String) As Task(Of List(Of Integer))
        Dim result = Await (From setting In db.年度評価個人設定
                            Join career In db.キャリアパス On career.Id Equals setting.キャリアパスId
                            Select New With {
                                setting,
                                career
                            }).ToListAsync()
        Dim dateF As Date
        Dim dateT As Date
        DateTime.TryParseExact(dateFrom, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dateF)
        DateTime.TryParseExact(dateTo, "yyyy/MM", CultureInfo.InvariantCulture, DateTimeStyles.None, dateT)

        Return result.Where(Function(x) x.career.年度 > 0 AndAlso Between(dateF, dateT, x.career)).
                                Select(Function(x) x.setting.評価対象者SEQ).ToList()

    End Function

    Private Function Between(dateF As Date, dateTo As Date, career As キャリアパス) As Boolean
        Dim startMonth As Integer
        Dim endMonth As Integer
        Dim year As Integer

        If career.年度 = 0 Then Return True

        If career.評価回数 = 1 Then
            startMonth = career.上期開始月_1回目
            endMonth = career.下期開始月_1回目
        Else
            startMonth = career.上期開始月_2回目
            endMonth = career.下期開始月_2回目
        End If
        year = career.年度

        year = If(startMonth < endMonth, year, year + 1)
        Dim dtStart = New Date(year, startMonth, 1, 0, 0, 0, DateTimeKind.Local)
        Dim dtEnd = New Date(year, endMonth, 1, 0, 0, 0, DateTimeKind.Local)

        Return (dateF <= dtEnd AndAlso dtEnd <= dateTo) OrElse
            (dateF <= dtStart AndAlso dtStart <= dateTo) OrElse
            (dtStart <= dateF AndAlso dateTo <= dtEnd) OrElse
            (dtStart <= dateTo AndAlso dateF <= dtEnd)
    End Function
End Class