@ModelType SettingSkillMapBasicOverviewViewModel
<div id="screenLock" class="viewModalScreenLock" onclick="page.finishModal(event,'screenLock')">
    <div id="modalEl" class="viewModal">
        <div class="viewModalHead">
            <label style="width:100%">俯瞰表名登録</label>
        </div>
        @Using Html.CustomBeginForm("BasicSettingOverview", "SettingSkillMap", id:="regist-basic-overview")
            @Html.AntiForgeryToken()
            @<text>
                <div id="divModalTab" class="viewModalTableDiv" style="max-height: calc(100% - 100px);">
                    <div id="tablePrent" class="viewModalTableParent">
                        <h4 class="evaluation-grade-sub-title overview-title" style="margin: 0px 10px 10px 0px">俯瞰表名</h4>
                        @Html.CustomTextBoxFor(Function(m) Model.Name, clazz:="wide")
                        <div class="form-item">
                            <span id="overview-error" class="error-message" style="margin: 10px 0px 0px 0px"></span>
                        </div>
                        @Html.HiddenFor(Function(m) Model.Id)
                        <input type="hidden" id="operation" name="operation" value="" />
                    </div>
                </div>
                <div id="divModalBtn" Class="viewModalButtonDiv">
                    <Button id="btn-close" onclick="event.preventDefault(); page.finishModal(event,'screenLock')" Class="btn btn-default" style="height:37px;margin-right: 10px;">戻る</Button>
                    <Button id="btn-regist-basic-overview" class="btn btn-default red" style="height:37px">登録</Button>
                </div>
            </text>
        End Using
    </div>
</div>