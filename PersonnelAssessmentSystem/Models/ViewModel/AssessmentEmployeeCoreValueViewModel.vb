Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class AssessmentEmployeeCoreValuesViewModel
    Public Property AssessmentEmployeeId As Integer
    Public Property キャリアパスタイトル As String
    Public Property UserSEQ As Integer
    Public Property 評価対象者名 As String
    Public Property 評価者一覧 As List(Of AssessmentEmployeeCoreValueViewModel)
End Class

Public Class AssessmentEmployeeCoreValueViewModel
    Public Property 評価者SEQ As Integer
    Public Property 氏名 As String
    Public Property 部署 As String
    Public Property 評価フラグ As Boolean
    Public Property 退職フラグ As Boolean
End Class

