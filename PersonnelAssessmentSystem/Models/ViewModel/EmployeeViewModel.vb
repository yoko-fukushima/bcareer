Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class EmployeeViewModel
    Public Property 社員一覧 As List(Of EmployeeListViewModel)
    Public Property Sort As String
    Public Property ソート一覧 As List(Of SelectListItem)
    Public Property Year As Integer?
    Public Property 年度一覧 As List(Of SelectListItem)
    <DisplayName("No")>
    Public Property FilterId As String
    <DisplayName("社員名")>
    Public Property FilterName As String
    <DisplayName("役職")>
    Public Property FilterPosition As String
    <DisplayName("部署")>
    Public Property FilterSection As String
    Public Property DateFrom As String
    Public Property DateTo As String
    Public Property SettingSheetQuestionViewModel As List(Of SettingSheetQuestionViewModel)
    Public Property SortFields As New List(Of String)
    Public Property SortOrders As New List(Of String)
    Public Property selectedUserId As String
    Public Property List氏名1 As List(Of SelectListItem)
    Public Property 氏名1 As String

    Public Property List氏名2 As List(Of SelectListItem)
    Public Property 氏名2 As String
    Public Property シート登録 As SheetEvaluationManagementViewModel

    Public Property FilterAllColumn As String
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

Public Class EmployeeListViewModel
    Public Property チェック As Boolean
    Public Property UserSEQ As Integer
    Public Property 社員番号 As String
    <DisplayName("氏名")>
    Public Property 氏名 As String
    <DisplayName("役職")>
    Public Property 役職 As String
    <DisplayName("部署")>
    Public Property 所属部署 As String
    Public Property 性別 As String
    Public Property 生年月日 As String
    Public Property 年齢 As Integer
    Public Property 入社年月日 As String
    Public Property 勤務年数 As String
    Public Property メール受信区分 As Integer
    Public Property ユーザ登録 As Boolean
    <DisplayName("キャリアパス")>
    Public Property キャリアパス名 As String
    Public Property 退職年月日 As String
    <StringLength(800)>
    Public Property 退職理由 As String
    Public Property 退職フラグ As Boolean
    Public Property Year As Integer?
    Public Property 年度一覧 As List(Of SelectListItem)
    Public Property 管理画面 As Boolean
    Public Property キャリアパス閲覧 As Boolean
    Public Property 目標 As Boolean
    Public Property コンピテンシー As Boolean
    Public Property OneOnOne As Boolean
    Public Property 評価結果 As Boolean
    Public Property ステージ As Boolean
    Public Property 進捗管理 As Boolean
    Public Property コアバリューシート As Boolean
End Class

Public Class EmployeeDetailViewModel

    Public Property UserSEQ As Integer

    <StringLength(10)>
    <RegularExpression("[a-zA-Z0-9\-_]+", ErrorMessage:="半角英数字と'_-'のみ入力できます。")>
    Public Property 社員番号 As String

    <Required>
    <StringLength(10)>
    Public Property 姓 As String

    <Required>
    <StringLength(10)>
    Public Property 名 As String

    <Required>
    <StringLength(10)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 姓カナ As String

    <Required>
    <StringLength(10)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 名カナ As String

    <Required>
    <Range(0, 1)>
    <RegularExpression(MessageValidation.Regex_Figure, ErrorMessage:=MessageValidation.Figure)>
    Public Property 性別 As Integer

    <Required>
    Public Property 生年月日 As Date

    <Required>
    Public Property 入社年月日 As Date

    ' エクスポート/インポートに利用する
    Public Property キャリアパスコード As Integer

    <Required>
    <DisplayName("キャリアパス")>
    Public Property キャリアパスId As Integer

    Public Property 評価キャリアパスId As Integer?

    <Required>
    <DisplayName("メール区分")>
    <RegularExpression("^0|1|9", ErrorMessage:="メール受信区分を選択してください。")>
    Public Property メール受信区分 As Integer

    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    Public Property メールアドレス As String

    Public Property 性別一覧 As List(Of SelectListItem)
    Public Property キャリアパス一覧 As List(Of SelectListItem)
    Public Property 退職年月日 As Date?
    <StringLength(800)>
    Public Property 退職理由 As String
    Public Property 退職フラグ As Boolean
    Public Property 所定労働時間 As Integer?
    Public Property 労働日数 As Integer?
End Class

Public Class EmployeeImportCSVViewModel

    <FileUpload("csv", 1024 * 1000)>
    Public Property file As HttpPostedFileBase
End Class

Public Class EmployeePDFDetailViewModel
    Public Property FullName As String
    Public Property UserName As String
    Public Property AuthKey As String
End Class

