Imports Microsoft.AspNet.Identity

Public Class ModelUpdateUtil
    Public Shared Function GetNowTime() As Date
        Return Now
    End Function

    Public Shared Function GetUserID() As Integer?
        ' テスト作成時にmockで値を設定したい
        ' ログインしていない場合は0を返す
        If HttpContext.Current Is Nothing Then
            Return 0
        End If

        Dim userSEQ As Integer? = HttpContext.Current.User.Identity.GetUserId()
        Return userSEQ
    End Function
End Class
