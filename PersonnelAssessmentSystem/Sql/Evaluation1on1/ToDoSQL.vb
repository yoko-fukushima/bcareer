Imports System.Data.Entity
Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Enums

Public Class ToDoSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("ToDoSQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    Public Async Function GetToDo(userSEQ As Integer, viewModel As TaskManagementPageViewModel) As Task(Of List(Of TaskManagementViewModel))

        Dim list = Await (From q In db.TaskManagements
                          Where q.UserId = userSEQ.ToString() AndAlso
                         (viewModel.FilterByContent Is Nothing OrElse q.Content.Contains(viewModel.FilterByContent)) AndAlso
                         (viewModel.FilterByStatus Is Nothing OrElse q.Status.ToString().Contains(viewModel.FilterByStatus))
                          Order By q.DueDate Ascending
                          Select New TaskManagementViewModel With {
                               .Id = q.Id,
                               .UserId = q.UserId,
                               .DueDate = q.DueDate,
                               .DueDateFrom = q.DueDateFrom,
                               .DueDateTo = q.DueDateTo,
                               .Content = q.Content,
                               .Status = q.Status}).ToListAsync()

        For Each item In list
            If item.DueDate <> DateTime.MinValue Then
                Dim dayOfWeekInJapanese As String = [Enum].GetName(GetType(Enums.DateJP), item.DueDate.DayOfWeek).Substring(0, 1)
                item.DueDateJP = item.DueDate.ToString("yyyy/MM/dd") & " (" & dayOfWeekInJapanese & ")"
            End If
        Next

        list = list.Where(Function(c) viewModel.FilterByDueDate Is Nothing OrElse c.DueDateJP.Contains(viewModel.FilterByDueDate)).ToList()

        If viewModel.SortFields.Count > 0 Then
            For i As Integer = 0 To viewModel.SortFields.Count - 1
                Select Case viewModel.SortFields(i)
                    Case "Status"
                        list = If(viewModel.SortOrders(i).ToLower() = "desc",
                             list.OrderByDescending(Function(m) m.Status).ToList(),
                             list.OrderBy(Function(m) m.Status).ToList())
                    Case "DueDate"
                        list = If(viewModel.SortOrders(i).ToLower() = "desc",
                             list.OrderByDescending(Function(m) m.DueDate).ToList(),
                             list.OrderBy(Function(m) m.DueDate).ToList())
                    Case "Content"
                        list = If(viewModel.SortOrders(i).ToLower() = "desc",
                             list.OrderByDescending(Function(m) m.Content).ToList(),
                             list.OrderBy(Function(m) m.Content).ToList())
                End Select
            Next
        End If

        Return list
    End Function

    Public Async Function CreateToDoTask(userSEQ As Integer, viewModel As TaskManagementViewModel) As Task(Of TaskManagement)

        Dim entity = db.TaskManagements.Add(New TaskManagement With {
                        .UserId = userSEQ.ToString(),
                        .Content = viewModel.Content,
                        .DueDate = viewModel.DueDate,
                        .Status = Enums.Status.未実施,
                        .DueDateFrom = viewModel.DueDate,
                        .DueDateTo = viewModel.DueDate
                    })

        Await db.SaveChangesAsync()

        Return entity
    End Function

    Public Async Function UpdateStatusNotImplementToDo(ids As List(Of Integer)) As Task
        If ids Is Nothing OrElse ids.Count = 0 Then Return

        Dim listStatusTodo = Await db.TaskManagements.Where(Function(n) ids.Contains(n.Id)).ToListAsync()

        For Each status In listStatusTodo
            status.Status = Enums.Status.未実施
        Next

        Await db.SaveChangesAsync()
    End Function

    Public Async Function UpdateStatusImplementToDo(ids As List(Of Integer)) As Task
        If ids Is Nothing OrElse ids.Count = 0 Then Return

        Dim listStatusTodo = Await db.TaskManagements.Where(Function(n) ids.Contains(n.Id)).ToListAsync()

        For Each status In listStatusTodo
            status.Status = Enums.Status.実施済
        Next

        Await db.SaveChangesAsync()

    End Function

    Public Async Function UpdateToDoTask(viewModel As TaskManagementViewModel) As Task
        Dim task = Await db.TaskManagements.FindAsync(viewModel.Id)

        task.DueDate = viewModel.DueDate
        task.Content = viewModel.Content

        Await db.SaveChangesAsync()
    End Function

    Public Async Function DeleteToDoTask(userSEQ As Integer) As Task
        Dim taskToDelete = Await db.TaskManagements.FirstOrDefaultAsync(Function(n) n.Id = userSEQ)
        If taskToDelete IsNot Nothing Then
            db.TaskManagements.Remove(taskToDelete)
            Await db.SaveChangesAsync()
        End If
    End Function


    Public Async Function BulkDeleteToDoTask(ids As List(Of Integer)) As Task
        If ids IsNot Nothing AndAlso ids.Count > 0 Then

            Dim listStatusTodo = Await db.TaskManagements.Where(Function(n) ids.Contains(n.Id)).ToListAsync()

            db.TaskManagements.RemoveRange(listStatusTodo)
            Await db.SaveChangesAsync()
        End If
    End Function
End Class
