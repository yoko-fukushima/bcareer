Imports log4net
Imports PersonnelAssessmentSystem.Exception

Public Class ErrorLogAttribute
    Inherits FilterAttribute
    Implements IExceptionFilter

    Private ReadOnly logger As ILog = LogManager.GetLogger("ErrorLogAttribute")

    ' アクション・メソッドで例外が発生した場合に実行
    Public Sub OnException(ByVal filterContext As ExceptionContext) Implements IExceptionFilter.OnException

        ' ExceptionContextオブジェクトが空の場合はエラー
        If filterContext Is Nothing Then
            Throw New ArgumentNullException("No ExceptionContext")
        End If

        ' ルート・パラメータを取得
        Dim route = filterContext.RouteData

        ' リクエストURI、コントローラ名、アクション名、スタック・トレース、エラー発生日時を設定している
        Dim uri = filterContext.HttpContext.Request.RawUrl
        Dim controller = route.Values("controller")
        Dim action = route.Values("action")
        Dim exception = filterContext.Exception
        Dim stack = exception.StackTrace
        Dim updated = Now

        ' logger
        logger.Error(exception)

        ' 例外を処理済みと見なす
        filterContext.ExceptionHandled = True

        ' 画面を返す
        Dim tempData = New TempDataDictionary
        If TypeOf exception Is ErrorPageException Then
            tempData(Message.ERROR_MESSAGE_BOX) = filterContext.Exception.Message
        ElseIf SQLUtil.IsForeignkeyViolaion(exception) Then
            tempData(Message.ERROR_MESSAGE_BOX) = "他で利用されているため削除できません。"
        Else
            tempData(Message.ERROR_MESSAGE_BOX) = Message.ERROR_NG
        End If

        filterContext.Result = New ViewResult() With {
          .TempData = tempData,
          .ViewName = "ErrorMessage"
        }
    End Sub
End Class
