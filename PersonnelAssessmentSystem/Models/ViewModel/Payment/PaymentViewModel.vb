Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class PaymentViewModel
    Public Property SalaryList As List(Of SelectListItem)
    Public Property BonusList As List(Of SelectListItem)
    Public Property StaticAllowanceList As List(Of SelectListItem)
    Public Property DynamicAllowanceList As List(Of SelectListItem)
    Public Property SimulationList As List(Of SelectListItem)
    Public Property キャリアパス As CareerPathViewModel

    ' 表示
    Public Property IsCurrentSetting As Boolean
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property CareerPathId As Integer
    Public Property キャリアパスタイトル As String
End Class
