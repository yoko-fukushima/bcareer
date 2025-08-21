Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel

Public Class RegistCompanyViewModel

    <Required>
    <StringLength(100)>
    Public Property 会社名称() As String

    <Required>
    <StringLength(100)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 会社名称カナ As String

    <Required>
    <DisplayName("郵便番号")>
    <RegularExpression("^[0-9]{3}", ErrorMessage:="3桁の数字を入力してください。")>
    Public Property 郵便番号 As String

    <Required>
    <DisplayName("郵便番号")>
    <RegularExpression("^[0-9]{4}", ErrorMessage:="4桁の数字を入力してください。")>
    Public Property 郵便番号2 As String

    <Required>
    <StringLength(10)>
    Public Property 都道府県 As String

    <Required>
    <StringLength(90)>
    Public Property 住所 As String

    <Required>
    <StringLength(90)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 住所フリガナ As String

    <Required>
    <DataType(DataType.PhoneNumber)>
    <StringLength(13, ErrorMessage:=MessageValidation.Phone)>
    <RegularExpression(MessageValidation.Regex_Phone, ErrorMessage:=MessageValidation.Phone)>
    Public Property 電話番号 As String

    <StringLength(13, ErrorMessage:=MessageValidation.Phone)>
    <RegularExpression(MessageValidation.Regex_Phone, ErrorMessage:=MessageValidation.Phone)>
    <DataType(DataType.PhoneNumber)>
    Public Property FAX番号 As String

    <Required>
    <StringLength(20)>
    Public Property 代表者職名 As String

    <Required>
    <StringLength(20)>
    Public Property 代表者氏名 As String

    <Required>
    <StringLength(40)>
    <RegularExpression(MessageValidation.Regex_Kana, ErrorMessage:=MessageValidation.Kana)>
    Public Property 代表者氏名フリガナ As String

    <StringLength(100)>
    <EmailAddress(ErrorMessage:=MessageValidation.Email)>
    Public Property 代表者メールアドレス As String

    Public Property 契約プラン As String

    Public Property 個人ランク表示フラグ As Boolean = True
End Class


Public Class ChargingPlanViewModel
    Public Const CHARGING_PLAN_CODE_01 = 1
    Public Const CHARGING_PLAN_CODE_02 = 2
    Public Const CHARGING_PLAN_CODE_03 = 3
    Public Const CHARGING_PLAN_CODE_04 = 4
    Public Const CHARGING_PLAN_CODE_05 = 5
    Public Const CHARGING_PLAN_CODE_06 = 6
    Public Const CHARGING_PLAN_CODE_07 = 7
    Public Const CHARGING_PLAN_CODE_08 = 8
    Public Const CHARGING_PLAN_CODE_09 = 9
    Public Const CHARGING_PLAN_CODE_10 = 10
    Public Const CHARGING_PLAN_CODE_999 = 999

    Public Property プランコード As Integer
    Public Property プラン名 As String
    Public Property 上限人数 As Integer
    Public Property 金額 As String
End Class