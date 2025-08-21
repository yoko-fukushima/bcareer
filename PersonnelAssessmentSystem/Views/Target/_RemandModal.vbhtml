@ModelType TargetSheetViewModel

<div id="screenLock" class="viewModalScreenLock" onclick="page.finishModal(event,'screenLock')">
    <div id="modalEl" class="viewModal">
        <div class="viewModalHead">
            <label style="width:100%">差し戻し</label>
        </div>

        <div id="divModalTab" class="viewModalTableDiv" style="height: calc(100% - 100px);">
            <div id="tablePrent" class="viewModalTableParent">
                @Using Html.CustomBeginForm("Remand", "Notification", id:="save-form")
                    @Html.AntiForgeryToken()
                    @Html.Hidden("手続き種別", Model.PostBackValue.手続き種別)
                    @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)
                    @Html.HiddenFor(Function(m) m.Half)
                    @For i As Integer = 0 To Model.目標一覧.Count - 1
                        @<input id="目標No_@i" type="hidden" name="TableViewComment[@i].目標No" value="@Model.目標一覧(i).目標No">
                        @<input id="共通コメント_@i" type="hidden" name="TableViewComment[@i].共通コメント" value="@Model.目標一覧(i).共通コメント">
                        @<input id="評価対象者コメント_@i" type="hidden" name="TableViewComment[@i].評価対象者コメント" value="@Model.目標一覧(i).評価対象者コメント">
                        @<input id="二次評価者コメント_@i" type="hidden" name="TableViewComment[@i].二次評価者コメント" value="@Model.目標一覧(i).二次評価者コメント">
                    Next
                    @<div Class="remandFormItems">
                        <Label Class="remandFormItems_title" style="width:40%" for="">シート名</Label>
                        <div Class="remandFormItems_answer">
                            <p Class="form-control-static" style="padding-top:0px">@Html.Raw(Model.PostBackValue.シート名)</p>
                        </div>
                    </div>
                    @<div Class="remandFormItems">
                        <Label Class="remandFormItems_title" style="width:40%" for="">通知対象者名</Label>
                        <div Class="remandFormItems_answer">
                            <p Class="form-control-static" style="padding-top:0px">@Html.Raw(Model.PostBackValue.通知対象者名)</p>
                        </div>
                    </div>

                    @Html.ComponentTextAreaFor(Function(m) m.PostBackValue.コメント, clazz:="w100 remandFormItems", clazzInputWrapp:="half", clazzLabel:="half", rows:=10)
                    @<textarea id="ReviewComment" style="display: none;" name="ReviewComment" rows="5"></textarea>
                End Using
            </div>
        </div>
        <div id="divModalBtn" Class="viewModalButtonDiv">
            <Button id="btnClose" onclick="page.finishModal(event,'screenLock')" Class="btn btn-default" style="height:37px;margin-right: 10px;">閉じる</Button>
            <Button id="btnSendRemand" class="btn btn-default red" style="height:37px">差し戻し送信</Button>
        </div>
    </div>
</div>
