Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class PastEvaluationViewModel
    Public Property Year As Integer
    Public Property 年度一覧 As List(Of SelectListItem)
    Public Property List As IEnumerable(Of HistoryViewModel)
End Class
