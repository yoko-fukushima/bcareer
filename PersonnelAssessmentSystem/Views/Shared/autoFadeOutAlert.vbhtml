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
    @<div class="af_Base" id="af_Base">
        <a class="af_Close" onclick="ns_af.af_Close()"><i class="fa fa-times"></i></a>
        <div class="bg-good af_LabelBase">
            <label class="af_LabelResult">
                <i class="fa fa-check-circle af_ResultIcon_Successful"></i>
                @Html.Raw(infoMessage)
            </label>
        </div>
        <div id="af_TimeBar" class="af_TimeBarMAX" style="display:none"></div>
    </div>
    @<script>
        var messageFromVB = "@infoMessage";
        ns_af.af_Show(messageFromVB);
    </script>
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
