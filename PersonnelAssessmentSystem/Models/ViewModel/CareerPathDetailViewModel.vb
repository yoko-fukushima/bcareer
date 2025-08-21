Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class CareerPathDetailViewModel
    Public Property キャリアパス As CareerPathTableViewModel
    Public Property コアバリュー目標一覧 As List(Of CoreValueGoalViewModel)

    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
End Class

