@Code
    Dim infoMessage As String = TempData(Message.INFO_MESSAGE_BOX)
    Dim infoMessageBag As String = ViewBag.InfoMessage
    infoMessage += infoMessageBag

    ' エラーメッセージ
    Dim errorMessage As String = TempData(Message.ERROR_MESSAGE_BOX)
    Dim errorMessageBag As String = ViewBag.ErrorMessage
    errorMessage += errorMessageBag
End Code

@If Not String.IsNullOrWhiteSpace(infoMessage) Then
    @<section class="l-mordalconfirm">
        <div class="bg-good">@Html.Raw(infoMessage)</div>
    </section>
End If

@If Not String.IsNullOrWhiteSpace(errorMessage) Then
    @<section class="l-mordalconfirm">
        <div class="bg-badr">@Html.Raw(errorMessage)</div>
    </section>
End If

@Code
    ' 添付メッセージを削除
    TempData(Message.INFO_MESSAGE_BOX) = ""
    TempData(Message.ERROR_MESSAGE_BOX) = ""
End Code
