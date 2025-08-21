Imports System.Threading.Tasks
Imports log4net

Public Class ListSheetService
    Private ReadOnly logger As ILog = LogManager.GetLogger("ListSheetService")
    Private ReadOnly listSheetSQL As ListSheetSQL
    Sub New(db)
        listSheetSQL = New ListSheetSQL(db)
    End Sub

    Public Async Function SheetEvaluationManagement(corpSEQ As Integer, userSEQ As Integer, Optional vModel As SheetEvaluationManagementPageViewModel = Nothing) As Task(Of SheetEvaluationManagementPageViewModel)

        Dim listSheet = Await listSheetSQL.ListSheetManagement(corpSEQ, userSEQ, vModel)

        Dim statusSelectList As New List(Of SelectListItem)

        For Each statusValue As Integer In [Enum].GetValues(GetType(Enums.Status))
            statusSelectList.Add(New SelectListItem With {
            .Value = statusValue.ToString(),
            .Text = [Enum].GetName(GetType(Enums.Status), statusValue),
            .Selected = (vModel.FilterByStatus IsNot Nothing AndAlso vModel.FilterByStatus = statusValue.ToString())
        })
        Next

        Dim v = New SheetEvaluationManagementPageViewModel With
        {
            .シートリスト = listSheet,
            .StatusSelectList = statusSelectList,
            .FilterByTime = vModel.FilterByTime,
            .FilterByMentor = vModel.FilterByMentor,
            .FilterByStatus = vModel.FilterByStatus
        }
        Return v
    End Function

    Public Async Function UpdateStatus(viewModel As SheetMasterViewModel, operation As String) As Task

        If operation = "delete" Then
            Dim ids = viewModel.SheetEvaluationManagements.シートリスト.Where(Function(n) n.StatusChecked).Select(Function(n) n.Id).ToList()
            Await listSheetSQL.BulkDelete(ids)
        ElseIf operation = "notImplement" Then
            Dim ids = viewModel.SheetEvaluationManagements.シートリスト.Where(Function(n) n.StatusChecked).Select(Function(n) n.Id).ToList()
            Await listSheetSQL.UpdateStatusNotImplement(ids)
        ElseIf operation = "implement" Then
            Dim ids = viewModel.SheetEvaluationManagements.シートリスト.Where(Function(n) n.StatusChecked).Select(Function(n) n.Id).ToList()
            Await listSheetSQL.UpdateStatusImplement(ids)
        End If
    End Function
End Class
