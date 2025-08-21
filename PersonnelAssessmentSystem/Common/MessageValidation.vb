Imports System.ComponentModel.DataAnnotations

Public Class MessageValidation
    Public Const Regex_Phone As String = "^0\d{1,4}-\d{1,4}-\d{3,4}$"
    Public Const Phone As String = "{0}は090-0000-0000のように'-'区切りで半角で入力してください。"
    Public Const Regex_Kana As String = "[ァ-ー|０-９|　]+"
    Public Const Kana As String = "{0}は全角カタカナ、全角数字、全角スペースのみ入力できます。"
    Public Const Email As String = "メールアドレスを正しく入力してください。"
    Public Const Regex_Figure As String = "[0-9]+"
    Public Const Regex_Figure_MINUS As String = "^-?[0-9]+$"
    Public Const Regex_Figure_W_C As String = "([0-9]{1,3}(,[0-9]{3})+|[0-9]*)"
    Public Const Figure As String = "数字を入力してください。"
    Public Const Regex_Figure_Decimal_W_C As String = "([0-9]{1,3}(,[0-9]{3})+|[0-9]*)(\.[0-9]+)?"
    Public Const Regex_Figure_Decimal_W_2C As String = "([0-9]{1,3}(,[0-9]{3})+|[0-9]*)(\.[0-9]{1,2})?"
    Public Const Figure_Decimal As String = "数字を入力してください。"
End Class
