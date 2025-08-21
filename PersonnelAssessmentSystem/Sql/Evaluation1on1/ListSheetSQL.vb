Imports System.Data.Entity
Imports System.Threading.Tasks
Imports iTextSharp.text.pdf.AcroFields
Imports log4net
Imports Microsoft.VisualBasic.ApplicationServices
Imports Org.BouncyCastle.Utilities
Imports PersonnelAssessmentSystem.Enums

Public Class ListSheetSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("ListSheetSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly employeeSQL As EmployeeSQL

    Sub New(db)
        userSQL = New UserSQL(db)
        employeeSQL = New EmployeeSQL(db)
        Me.db = db
    End Sub

    Public Async Function ListSheetManagement(corpSEQ As Integer, userSEQ As Integer, Optional viewModel As SheetEvaluationManagementPageViewModel = Nothing) As Task(Of List(Of SheetEvaluationManagementViewModel))
        Dim listEmployee = Await employeeSQL.ListEmployeesAsync(corpSEQ, False, False)
        Dim mentorFilter As String = viewModel.FilterByMentor?.Trim()

        'Value filter filter by text input param, get by メンタ一 mapper with メンタ一 in table user
        Dim listNameMentor = listEmployee.Where(Function(e) String.IsNullOrEmpty(mentorFilter) OrElse (If(e.姓, "") & " " & If(e.名, "")).Trim().Contains(mentorFilter)).
                                Select(Function(e) e.UserSEQ).ToList()

        Dim dateFromParse As DateTime
        Dim dateToParse As DateTime
        If viewModel.EmployeeViewModel.DateFrom IsNot Nothing AndAlso viewModel.EmployeeViewModel.DateTo IsNot Nothing Then
            dateFromParse = DateTime.ParseExact(viewModel.EmployeeViewModel.DateFrom & "/01", "yyyy/MM/dd", Nothing)
            dateToParse = DateTime.ParseExact(viewModel.EmployeeViewModel.DateTo & "/01", "yyyy/MM/dd", Nothing).AddMonths(1).AddDays(-1)
        End If

        Dim listSheet = Await (From c In db.SheetEvaluationManagements
                               Where ((listNameMentor.Contains(c.メンタ一)) AndAlso
                                (viewModel.FilterByStatus Is Nothing OrElse c.Status.ToString().Contains(viewModel.FilterByStatus)) AndAlso
                                 ((c.実施予定日 >= dateFromParse) AndAlso
                                (c.実施予定日 <= dateToParse))
                                   )
                               Order By c.実施予定日 Descending, c.CreateDate Descending, c.Id Ascending
                               Select New SheetEvaluationManagementViewModel With {
                                   .Id = c.Id,
                                   .メンタ一 = c.メンタ一,
                                   .名 = c.名,
                                   .対象期間From = c.対象期間From,
                                   .対象期間To = c.対象期間To,
                                   .実施時間 = c.実施時間,
                                   .実施予定日 = c.実施予定日,
                                   .実施時間To = c.実施時間To,
                                   .実施時間From = c.実施時間From,
                                   .Status = c.Status,
                                   .対象者 = c.対象者,
                                   .userSEQ = c.userSEQ,
                                   .CreateBy = c.CreateBy,
                                   .CreateDate = c.CreateDate,
                                   .UpdateBy = c.UpdateBy,
                                   .UpdateDate = c.UpdateDate
                       }).ToListAsync()

        For Each item In listSheet

            If item.実施時間From IsNot Nothing AndAlso item.実施時間To IsNot Nothing Then

                Dim dayOfWeekInJapanese As String = [Enum].GetName(GetType(Enums.DateJP), item.実施予定日.DayOfWeek).Substring(0, 1)

                Dim 実施時間From As String = If(item.実施時間From.Value = DateTime.MinValue, "00:00", item.実施時間From.Value.ToString("HH:mm"))

                Dim 実施時間To As String = If(item.実施時間To.Value = DateTime.MinValue, "00:00", item.実施時間To.Value.ToString("HH:mm"))

                item.実施日時 = item.実施予定日.ToString("yyyy/MM/dd") & " (" & dayOfWeekInJapanese & ") " & 実施時間From & " - " & 実施時間To
            End If
        Next

        listSheet = listSheet.Where(Function(c) viewModel.FilterByTime Is Nothing OrElse c.実施日時.Contains(viewModel.FilterByTime)).ToList()

        listSheet = listSheet.Where(Function(e) listEmployee.Any(Function(emp) emp.UserSEQ = e.対象者 AndAlso emp.OneOnOne = True)).ToList()

        ' Remove employee retired in list sheet
        Dim employeeNumbers As New List(Of String)
        For Each emp In listEmployee
            employeeNumbers.Add(emp.UserSEQ)
        Next

        Dim filteredListSheet As New List(Of SheetEvaluationManagementViewModel)
        For Each sheet In listSheet
            If employeeNumbers.Contains(sheet.userSEQ) Then
                filteredListSheet.Add(sheet)
            End If
        Next
        listSheet = filteredListSheet

        ' Remove employee retired in list sheet
        For Each item In listEmployee
            Dim usersInList = listSheet.Where(Function(u) u.対象者 = item.UserSEQ).ToList()

            If usersInList.Count = 0 Then Continue For

            For Each userInList In usersInList
                userInList.役職 = item.役職
                userInList.部署 = item.部署
                userInList.姓 = item.姓
                userInList.名 = item.名

                userInList.社員名 = $"{item.社員番号} {item.姓} {item.名} {item.役職} {item.部署}"
                userInList.社員番号 = item.社員番号
                userInList.氏名 = $"{item.姓} {item.名}"
            Next
        Next
        If viewModel.isHistory = True Then
            listSheet = listSheet.Where(Function(u) u.対象者 = userSEQ).ToList()
        End If

        ' Get name mentor by メンタ一 in list employee, show view table by name mentor
        For Each user In listSheet
            Dim mentor = listEmployee.Find(Function(e) e.UserSEQ = user.メンタ一)
            If mentor IsNot Nothing AndAlso Not String.IsNullOrEmpty(mentor.姓) AndAlso Not String.IsNullOrEmpty(mentor.名) Then
                user.メンタ一 = $"{mentor.姓} {mentor.名}"
            Else
                user.メンタ一 = Nothing
            End If
        Next

        If ((viewModel.isHistory = True) AndAlso (viewModel.SortFields.Count > 0)) Then
            For i As Integer = 0 To viewModel.SortFields.Count - 1
                Select Case viewModel.SortFields(i)
                    Case "Status"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                             listSheet.OrderByDescending(Function(m) m.Status).ToList(),
                             listSheet.OrderBy(Function(m) m.Status).ToList())
                    Case "実施日時"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                             listSheet.OrderByDescending(Function(m) m.実施日時).ToList(),
                             listSheet.OrderBy(Function(m) m.実施日時).ToList())
                    Case "メンタ一"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                             listSheet.OrderByDescending(Function(m) m.メンタ一).ToList(),
                             listSheet.OrderBy(Function(m) m.メンタ一).ToList())
                End Select
            Next
        Else
            For i As Integer = 0 To viewModel.SortFields.Count - 1
                Select Case viewModel.SortFields(i)
                    Case "実施予定日"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                                 listSheet.OrderByDescending(Function(m) m.実施予定日).ToList(),
                                 listSheet.OrderBy(Function(m) m.実施予定日).ToList())
                    Case "社員番号"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                                 listSheet.OrderByDescending(Function(m) CInt(m.社員番号)).ToList(),
                                 listSheet.OrderBy(Function(m) CInt(m.社員番号)).ToList())
                    Case "氏名"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                                 listSheet.OrderByDescending(Function(m) m.氏名).ToList(),
                                 listSheet.OrderBy(Function(m) m.氏名).ToList())
                    Case "部署"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                                 listSheet.OrderByDescending(Function(m) m.部署).ToList(),
                                 listSheet.OrderBy(Function(m) m.部署).ToList())
                    Case "役職"
                        listSheet = If(viewModel.SortOrders(i).ToLower() = "desc",
                                 listSheet.OrderByDescending(Function(m) m.役職).ToList(),
                                 listSheet.OrderBy(Function(m) m.役職).ToList())
                End Select
            Next
        End If
        Return listSheet
    End Function

    Public Async Function UpdateStatusNotImplement(ids As List(Of Integer)) As Task
        If ids Is Nothing OrElse ids.Count = 0 Then Return

        Dim listHistory = Await db.SheetEvaluationManagements.Where(Function(n) ids.Contains(n.Id)).ToListAsync()
        Dim listSheetMaster = Await db.SheetMasters.Where(Function(n) ids.Contains(n.SheetEvaluationManagementId)).ToListAsync()

        For Each status In listHistory
            status.Status = Enums.Status.未実施
        Next
        For Each status In listSheetMaster
            status.TypeSaveId = 0
            status.CreateDate = ModelUpdateUtil.GetNowTime()
            status.UpdateDate = ModelUpdateUtil.GetNowTime()
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateStatusImplement(ids As List(Of Integer)) As Task
        If ids Is Nothing OrElse ids.Count = 0 Then Return

        Dim listHistory = Await db.SheetEvaluationManagements.Where(Function(n) ids.Contains(n.Id)).ToListAsync()
        Dim listSheetMaster = Await db.SheetMasters.Where(Function(n) ids.Contains(n.SheetEvaluationManagementId)).ToListAsync()

        For Each status In listHistory
            status.Status = Enums.Status.実施済
        Next
        For Each status In listSheetMaster
            status.TypeSaveId = 1
            status.CreateDate = ModelUpdateUtil.GetNowTime()
            status.UpdateDate = ModelUpdateUtil.GetNowTime()
        Next

        Await db.SaveChangesAsync()

    End Function

    Public Async Function BulkDelete(ids As List(Of Integer)) As Task
        If ids IsNot Nothing AndAlso ids.Count > 0 Then

            Dim listHistory = Await db.SheetEvaluationManagements.Where(Function(n) ids.Contains(n.Id)).ToListAsync()

            db.SheetEvaluationManagements.RemoveRange(listHistory)
            Await db.SaveChangesAsync()
        End If
    End Function
End Class