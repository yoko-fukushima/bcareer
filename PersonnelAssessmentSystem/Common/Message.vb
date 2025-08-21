Imports System.ComponentModel.DataAnnotations

Public Class Message
    Public Const ERROR_NG As String = "処理は異常終了しました。"
    Public Const ERROR_NO_LOGIN As String = "ログインしていません。"
    Public Const INFO_OK As String = "処理は正常に終了しました。"
    Public Const GRANT_ERROR As String = "アクセス権限がありません。"

    ' メッセージ表示エリア名
    Public Const INFO_MESSAGE_BOX As String = "INFO_MESSAGE_BOX"
    Public Const ERROR_MESSAGE_BOX As String = "ERROR_MESSAGE_BOX"
    Public Const ERROR_MESSAGE_VIEW As String = "ErrorMessage"
End Class
