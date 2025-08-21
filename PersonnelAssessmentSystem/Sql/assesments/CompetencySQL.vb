Imports System.Data.Entity
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception

Public Class CompetencySQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("CompetencySQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly assessmentEmployeeSQL As AssessmentEmployeeSQL
    Private ReadOnly careerPathSQL As CareerPathSQL
    Private ReadOnly corpCompetencySQL As CorpCompetencySQL

    Sub New(db)
        Me.db = db
        assessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
        careerPathSQL = New CareerPathSQL(db)
        corpCompetencySQL = New CorpCompetencySQL(db)
    End Sub

    Public Class CompetencyListTmpViewModel
        Public Property 年度評価個人設定Id As Integer
        Public Property No As Integer
        Public Property 一次評価者評価グレード01 As Integer
        Public Property 一次評価者評価グレード02 As Integer
        Public Property 一次評価者評価グレード03 As Integer
        Public Property 一次評価者評価グレード04 As Integer
        Public Property 一次評価者評価グレード05 As Integer
        Public Property 二次評価者評価グレード01 As Integer
        Public Property 二次評価者評価グレード02 As Integer
        Public Property 二次評価者評価グレード03 As Integer
        Public Property 二次評価者評価グレード04 As Integer
        Public Property 二次評価者評価グレード05 As Integer
        Public Property コンピテンシー項目名 As String
        Public Property 年度 As Integer
    End Class

    ' [get] コンピテンシー目標評価管理 DB
    Public Async Function GetCompetencyManagementDbAsync(assessmentEmployeeId As Integer) As Task(Of コンピテンシー目標評価管理)

        Dim competency = Await db.コンピテンシー目標評価管理.FindAsync(assessmentEmployeeId)
        If competency Is Nothing Then
            Throw New ResourceNotFoundException("コンピテンシー目標評価管理が存在しません。")
        End If

        Return competency
    End Function

    ' [list] コンピテンシー目標評価 DB
    Public Async Function ListCompetencyDbAsync(assessmentEmployeeId As Integer) As Task(Of List(Of コンピテンシー目標評価))
        Dim competencys = Await (From a In db.コンピテンシー目標評価 Where a.年度評価個人設定Id = assessmentEmployeeId).ToListAsync
        Return competencys
    End Function

    ' [create] コンピテンシー目標評価
    Public Async Function CreateCompetencySheet(assessmentEmployeeId As Integer) As Task
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim stageCompetenciesDb = Await careerPathSQL.ListCareerPathStageCompetenciesDbAsync(settingDb.キャリアパスId, settingDb.期初ステージ)

        ' コンピテンシー目標評価管理
        db.コンピテンシー目標評価管理.Add(New コンピテンシー目標評価管理 With {
            .年度評価個人設定Id = assessmentEmployeeId,
            .一次評価者コメント = "",
            .二次評価者コメント = "",
            .自己成長コメント = "",
            .自己課題コメント = "",
            .更新日時 = ModelUpdateUtil.GetNowTime,
            .更新者Id = ModelUpdateUtil.GetUserID
        })

        ' コンピテンシー目標評価
        For Each stageCompetencyDb In stageCompetenciesDb
            db.コンピテンシー目標評価.Add(New コンピテンシー目標評価 With {
                .年度評価個人設定Id = assessmentEmployeeId,
                .No = stageCompetencyDb.コンピテンシーNo,
                .目標 = "",
                .目標コメント = "",
                .評価対象者評価グレード01 = 1,
                .評価対象者評価グレード02 = 1,
                .評価対象者評価グレード03 = 1,
                .評価対象者評価グレード04 = 1,
                .評価対象者評価グレード05 = 1,
                .一次評価者評価グレード01 = 1,
                .一次評価者評価グレード02 = 1,
                .一次評価者評価グレード03 = 1,
                .一次評価者評価グレード04 = 1,
                .一次評価者評価グレード05 = 1,
                .二次評価者評価グレード01 = 1,
                .二次評価者評価グレード02 = 1,
                .二次評価者評価グレード03 = 1,
                .二次評価者評価グレード04 = 1,
                .二次評価者評価グレード05 = 1,
                .評価対象者コメント = "",
                .一次評価者コメント = "",
                .二次評価者コメント = "",
                .コンピテンシー会社Id = stageCompetencyDb.コンピテンシー項目Id
            })
        Next

        Await db.SaveChangesAsync
    End Function

    ' [update] コンピテンシー目標評価 個人 目標
    Public Async Function UpdateCompetencySelfGoal(viewModel As CompetencySheetViewModel) As Task
        Dim competenciesDb = Await ListCompetencyDbAsync(viewModel.AssessmentEmployeeId)
        Dim settingDb = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(viewModel.AssessmentEmployeeId)
        Dim stageCompetenciesDb = Await careerPathSQL.ListCareerPathStageCompetenciesDbAsync(settingDb.キャリアパスId, settingDb.期初ステージ)

        ' コンピテンシー目標評価
        ' - 辞書を作成する
        Dim mapId2Competency = New Dictionary(Of Integer, コンピテンシー目標評価)
        For Each competencyDb In competenciesDb
            mapId2Competency(competencyDb.コンピテンシー会社Id) = competencyDb
        Next

        ' - 値を更新する
        For Each competency In viewModel.コンピテンシー一覧
            If (mapId2Competency.ContainsKey(competency.コンピテンシー会社Id)) Then
                Dim cDb = mapId2Competency(competency.コンピテンシー会社Id)
                cDb.目標 = competency.目標
            End If
        Next

        Await db.SaveChangesAsync
    End Function

    ' [delete] コンピテンシー目標評価
    Public Async Function DeleteListCompetencyManagerAsync(assessmentEmployeeId As Integer) As Task
        Dim manager = Await GetCompetencyManagementDbAsync(assessmentEmployeeId)

        Dim competencies = Await ListCompetencyDbAsync(assessmentEmployeeId)

        For Each competency In competencies
            db.コンピテンシー目標評価.Remove(competency)
        Next

        db.コンピテンシー目標評価管理.Remove(manager)

        Await db.SaveChangesAsync
    End Function

    ' [get] グレード一覧
    Public Async Function GetCompetencyGradesWithoutEmpty(assessmentEmployeeId As Integer) As Task(Of CompetencyGradesViewModel)

        Dim competencies = Await ListCompetencyDbAsync(assessmentEmployeeId)
        competencies = competencies.Where(Function(c) c.コンピテンシー会社Id IsNot Nothing).ToList

        Dim assessmentEmployee = Await assessmentEmployeeSQL.GetAssessmentEmployeeDbAsync(assessmentEmployeeId)
        Dim careerPath = Await careerPathSQL.GetCareerPathDbAsync(assessmentEmployee.キャリアパスId)
        Dim corpCompetencies = (Await corpCompetencySQL.ListCompetenciesAsync(careerPath.事業所SEQ, careerPath.年度, careerPath.評価回数)).コンピテンシー一覧
        Dim mapId2CorpCompetency = New Dictionary(Of Integer, CorpCompetencyViewModel)
        For Each corpCompetency In corpCompetencies
            mapId2CorpCompetency(corpCompetency.Id) = corpCompetency
        Next

        Dim selfGrades = New List(Of CompetencyGradeModel)
        Dim firstGrades = New List(Of CompetencyGradeModel)
        Dim secondGrades = New List(Of CompetencyGradeModel)

        For Each competency In competencies
            Dim selfNos = New List(Of Integer)
            Dim firstNos = New List(Of Integer)
            Dim secondNos = New List(Of Integer)

            If mapId2CorpCompetency.ContainsKeyNullable(competency.コンピテンシー会社Id) Then
                Dim c = mapId2CorpCompetency(competency.コンピテンシー会社Id)
                If Not String.IsNullOrWhiteSpace(c.理想的な行動1) Then
                    selfNos.Add(competency.評価対象者評価グレード01)
                    firstNos.Add(competency.一次評価者評価グレード01)
                    secondNos.Add(competency.二次評価者評価グレード01)
                End If
                If Not String.IsNullOrWhiteSpace(c.理想的な行動2) Then
                    selfNos.Add(competency.評価対象者評価グレード02)
                    firstNos.Add(competency.一次評価者評価グレード02)
                    secondNos.Add(competency.二次評価者評価グレード02)
                End If
                If Not String.IsNullOrWhiteSpace(c.理想的な行動3) Then
                    selfNos.Add(competency.評価対象者評価グレード03)
                    firstNos.Add(competency.一次評価者評価グレード03)
                    secondNos.Add(competency.二次評価者評価グレード03)
                End If
                If Not String.IsNullOrWhiteSpace(c.理想的な行動4) Then
                    selfNos.Add(competency.評価対象者評価グレード04)
                    firstNos.Add(competency.一次評価者評価グレード04)
                    secondNos.Add(competency.二次評価者評価グレード04)
                End If
                If Not String.IsNullOrWhiteSpace(c.理想的な行動5) Then
                    selfNos.Add(competency.評価対象者評価グレード05)
                    firstNos.Add(competency.一次評価者評価グレード05)
                    secondNos.Add(competency.二次評価者評価グレード05)
                End If
            End If

            selfGrades.Add(New CompetencyGradeModel With {
                .Nos = selfNos
            })

            firstGrades.Add(New CompetencyGradeModel With {
                .Nos = firstNos
            })

            secondGrades.Add(New CompetencyGradeModel With {
                .Nos = secondNos
            })
        Next

        Dim v = New CompetencyGradesViewModel With {
            .SelfGrades = selfGrades,
            .FirstGrades = firstGrades,
            .SecondGrades = secondGrades
        }

        Return v
    End Function

    Public Async Function ListCompetencyWithListAssessmentIdDbAsync(assessmentEmployeeId As List(Of Integer)) As Task(Of List(Of CompetencyListTmpViewModel))
        Dim competencys = Await (From a In db.コンピテンシー目標評価
                                 Join b In db.コンピテンシー会社 On b.Id Equals a.コンピテンシー会社Id
                                 Where assessmentEmployeeId.Contains(a.年度評価個人設定Id) AndAlso a.コンピテンシー会社Id IsNot Nothing
                                 Select New CompetencyListTmpViewModel With {
                                     .一次評価者評価グレード01 = a.一次評価者評価グレード01,
                                     .一次評価者評価グレード02 = a.一次評価者評価グレード02,
                                     .一次評価者評価グレード03 = a.一次評価者評価グレード03,
                                     .一次評価者評価グレード04 = a.一次評価者評価グレード04,
                                     .一次評価者評価グレード05 = a.一次評価者評価グレード05,
                                     .二次評価者評価グレード01 = a.二次評価者評価グレード01,
                                     .二次評価者評価グレード02 = a.二次評価者評価グレード02,
                                     .二次評価者評価グレード03 = a.二次評価者評価グレード03,
                                     .二次評価者評価グレード04 = a.二次評価者評価グレード04,
                                     .二次評価者評価グレード05 = a.二次評価者評価グレード05,
                                     .No = a.No,
                                     .年度評価個人設定Id = a.年度評価個人設定Id,
                                     .コンピテンシー項目名 = b.コンピテンシー項目名,
                                     .年度 = b.年度
                                 }).ToListAsync()
        Return competencys
    End Function
End Class
