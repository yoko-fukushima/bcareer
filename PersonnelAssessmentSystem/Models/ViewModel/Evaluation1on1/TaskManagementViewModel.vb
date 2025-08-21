Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Threading.Tasks

Public Class TaskManagementPageViewModel
    Public Property タスク一覧 As List(Of TaskManagementViewModel)

    <DisplayName("ステータス")>
    Public Property FilterByStatus As String

    <DisplayName("期限")>
    Public Property FilterByDueDate As String

    <DisplayName("内容")>
    Public Property FilterByContent As String

    Public Property Id As Integer

    Public Property DueDate As Date

    Public Property Content As String

    Public Property Status As Integer

    Public Property StatusChecked As Boolean

    Public Property StatusSelectList As List(Of SelectListItem)

    Public Property SortFields As New List(Of String)

    Public Property SortOrders As New List(Of String)

    Public Property Sort As String
    Public Property DateFrom As Date
    Public Property DateTo As Date

    Public ReadOnly Property FilterCondition As String
        Get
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

            Dim filterValues As List(Of String) = filterDictionary.
                                                  Select(Function(x) $"{x.Key}: {x.Value}").
                                                  ToList()

            If filterValues.Count = 0 Then
                filterValues.Add("未設定")
            End If

            Return String.Join("　", filterValues)
        End Get
    End Property
End Class

Public Class TaskManagementViewModel
    Public Property Id As Integer

    Public Property UserId As String

    <DisplayName("期限")>
    Public Property DueDate As Date

    Public Property DueDateFrom As Date

    Public Property DueDateTo As Date

    <DisplayName("内容")>
    Public Property Content As String

    <DisplayName("ステータス")>
    Public Property Status As Integer

    Public Property StatusChecked As Boolean

    Public Property DueDateJP As String
    Public Property DateFrom As String
    Public Property DateTo As String

End Class
