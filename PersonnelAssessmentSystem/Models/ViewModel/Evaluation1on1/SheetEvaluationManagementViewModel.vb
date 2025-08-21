Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class SheetEvaluationManagementPageViewModel
    Public Property シートリスト As List(Of SheetEvaluationManagementViewModel)
    <DisplayName("実施日時")>
    Public Property FilterByTime As String
    <DisplayName("メンタ一")>
    Public Property FilterByMentor As String
    <DisplayName("ステータス")>
    Public Property FilterByStatus As String
    Public Property StatusChecked As Boolean
    Public Property StatusSelectList As List(Of SelectListItem)
    Public Property SheetEvaluationManagement As New List(Of SheetEvaluationManagementViewModel)
    Public Property SheetEvaluationManagementNoneList As SheetEvaluationManagementViewModel
    Public Property SortFields As New List(Of String)
    Public Property SortOrders As New List(Of String)
    Public Property Sort As String
    Public Property isHistory As Boolean
    Public Property EmployeeViewModel As EmployeeViewModel

    Public ReadOnly Property FilterCondition As String
        Get
            Dim filterOrder As New List(Of String)

            If Me.isHistory Then
                filterOrder = New List(Of String) From {"ステータス", "実施日時", "メンタ一"}
            Else
                filterOrder = New List(Of String) From {"実施日時", "メンタ一", "ステータス"}
            End If

            Dim filterDictionary As New Dictionary(Of String, String)()

            Dim properties As Reflection.PropertyInfo() = Me.GetType().GetProperties()

            For Each prop In properties
                Dim displayNameAttr As DisplayNameAttribute = CType(Attribute.GetCustomAttribute(prop, GetType(DisplayNameAttribute)), DisplayNameAttribute)

                If displayNameAttr IsNot Nothing Then
                    Dim displayName As String = displayNameAttr.DisplayName
                    Dim value As Object = prop.GetValue(Me)

                    If prop.Name = "FilterByStatus" AndAlso IsNumeric(value) Then
                        Dim statusValue As Integer = CInt(value)
                        If [Enum].IsDefined(GetType(Enums.Status), statusValue) Then
                            value = DirectCast(statusValue, Enums.Status).ToString()
                        End If
                    End If

                    If value IsNot Nothing AndAlso Not String.IsNullOrEmpty(value.ToString()) Then
                        filterDictionary.Add(displayName, value.ToString())
                    End If
                End If
            Next

            Dim filterValues As List(Of String) = filterOrder.Where(Function(x) filterDictionary.ContainsKey(x)).
                                                   Select(Function(x) $"{x}: {filterDictionary(x)}").
                                                   ToList()

            If filterValues.Count = 0 Then
                filterValues.Add("未設定")
            End If

            Return String.Join("　", filterValues)
        End Get
    End Property

End Class

Public Class SheetEvaluationManagementViewModel
    Public Property Id As Integer

    <StringLength(100)>
    <DisplayName("メンター")>
    Public Property メンタ一 As String

    <StringLength(100)>
    Public Property 名 As String

    Public Property 対象期間From As Date

    Public Property 対象期間To As DateTime
    Public Property 実施時間 As DateTime?

    <DisplayName("実施予定日")>
    Public Property 実施予定日 As DateTime

    Public Property 実施時間To As DateTime?

    Public Property 実施時間From As DateTime?

    <DisplayName("ステータス")>
    Public Property Status As Integer

    <StringLength(100)>
    Public Property 対象者 As String

    <StringLength(100)>
    Public Property userSEQ As String

    Public Property ステタス As Boolean

    Public Property 社員名 As String

    Public Property 実施日時 As String

    Public Property 役職 As String

    Public Property 部署 As String

    Public Property 姓 As String

    Public Property 氏名 As String
    Public Property 社員番号 As String
    Public Property StatusChecked As Boolean
    Public Property EditId As String
    Public Property CreateDate As Date?
    Public Property UpdateDate As Date?
    Public Property CreateBy As String
    Public Property UpdateBy As String
End Class
