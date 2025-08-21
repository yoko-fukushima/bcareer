Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations

Public Class SheetMasterViewModel
    Public Property SheetMaster As SheetMasterListViewModel
    Public Property キャリアパスId As Integer
    Public Property AssessmentEmployeeId As Integer
    Public Property Half As Integer
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property SheetEvaluationManagementId As Integer
    Public Property AnswerSheets As AnswerSheetViewModel
    Public Property SettingPlans As SettingPlanViewModel
    Public Property TaskManagement As TaskManagementPageViewModel
    Public Property SettingSheetQuestions As SettingSheetQuestionViewModel
    Public Property SheetEvaluationManagements As SheetEvaluationManagementPageViewModel
    Public Property AnswerNo1Sheets As AnswerNo1SheetViewModel
    Public Property EmployeeViewModel As EmployeeViewModel
    Public Property EvaluationList As List(Of SelectListItem)
    Public Property EvaluationListNew As List(Of CustomSelectListItem)
    Public Property EvaluationId As String
    Public Property Status As Integer
    Public Property DateFrom As Date
    Public Property DateTo As Date
    Public Property isSelf As Boolean
    Public Property selectedUserId As String
    Public Property Id As String

    Public Property Name As String
    Public Property DateStart As String
    Public Property JoinDate As DateTime
    Public Property Position As String
    Public Property Section As String

    Public Property isHistory As Boolean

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

Public Class SheetMasterListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    Public Property 氏名 As String
    <Required>
    <Key>
    Public Property Id As Integer
    Public Property SheetEvaluationManagementId As Integer

    <StringLength(100)>
    Public Property StaffNo As String

    Public Property ImplementDate As Date?

    Public Property DueDate As Date

    <StringLength(2000)>
    Public Property IdealImageAfter6M As String

    <StringLength(2000)>
    Public Property MemoMeeting As String

    <StringLength(2000)>
    Public Property StaffMemo As String

    Public Property TypeSaveId As Integer
    Public Property CreateDate As Date?
    Public Property UpdateDate As Date?
    Public Property CreateBy As String
    Public Property UpdateBy As String
    ' Navigation Property
    Public Overridable Property SheetEvaluationManagement As SheetEvaluationManagement

End Class


