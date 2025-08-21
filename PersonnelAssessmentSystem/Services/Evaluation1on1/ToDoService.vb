Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class ToDoService
    Private ReadOnly logger As ILog = LogManager.GetLogger("ToDoService")
    Private ReadOnly toDoSQL As ToDoSQL
    Private ReadOnly userService As UserService

    Sub New(db)
        toDoSQL = New ToDoSQL(db)
        userService = New UserService(db)
    End Sub

    ' 権限チェック
    Public Async Function Can(id As Integer) As Task(Of Boolean)
        Dim user = Await userService.GetUserAsync(id)

        PolicyUtil.CanSameCorp(user.事業所SEQ)

        Return True
    End Function

    Public Async Function GetToDo(userSEQ As Integer, viewModel As TaskManagementPageViewModel) As Task(Of TaskManagementPageViewModel)
        ' 権限チェック
        Await Can(userSEQ)

        Dim list = Await toDoSQL.GetToDo(userSEQ, viewModel)

        Dim statusSelectList As New List(Of SelectListItem)

        For Each statusValue As Integer In [Enum].GetValues(GetType(Enums.Status))
            statusSelectList.Add(New SelectListItem With {
            .Value = statusValue.ToString(),
            .Text = [Enum].GetName(GetType(Enums.Status), statusValue),
            .Selected = (viewModel.FilterByStatus IsNot Nothing AndAlso viewModel.FilterByStatus = statusValue.ToString())
        })
        Next

        Dim vModel = New TaskManagementPageViewModel With {
            .タスク一覧 = list,
            .StatusSelectList = statusSelectList,
            .FilterByStatus = viewModel.FilterByStatus,
            .FilterByDueDate = viewModel.FilterByDueDate,
            .FilterByContent = viewModel.FilterByContent
        }

        Return vModel
    End Function

    Public Async Function CreateToDoTask(userSEQ As Integer, viewModel As TaskManagementViewModel) As Task(Of TaskManagement)
        ' 権限チェック
        Await Can(userSEQ)

        Dim list = Await toDoSQL.CreateToDoTask(userSEQ, viewModel)
        Return list
    End Function

    Friend Async Function UpdateToDoTask(viewModel As TaskManagementViewModel) As Task
        Await toDoSQL.UpdateToDoTask(viewModel)
    End Function

    Public Async Function UpdateToDoTask(viewModel As SheetMasterViewModel, operation As String) As Task

        If operation = "delete" Then
            Dim ids = viewModel.TaskManagement.タスク一覧.Where(Function(n) n.StatusChecked).Select(Function(n) n.Id).ToList()
            Await toDoSQL.BulkDeleteToDoTask(ids)
        ElseIf operation = "notImplement" Then
            Dim ids = viewModel.TaskManagement.タスク一覧.Where(Function(n) n.StatusChecked).Select(Function(n) n.Id).ToList()
            Await toDoSQL.UpdateStatusNotImplementToDo(ids)
        ElseIf operation = "implement" Then
            Dim ids = viewModel.TaskManagement.タスク一覧.Where(Function(n) n.StatusChecked).Select(Function(n) n.Id).ToList()
            Await toDoSQL.UpdateStatusImplementToDo(ids)
        End If
    End Function

    Public Async Function DeleteToDoTask(id As Integer) As Task
        Await toDoSQL.DeleteToDoTask(id)
    End Function
End Class
