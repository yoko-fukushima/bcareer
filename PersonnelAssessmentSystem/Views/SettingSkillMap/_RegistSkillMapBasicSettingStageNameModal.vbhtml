@ModelType SkillBasicSettingStageNameViewModel
<div id="modalEl" class="viewModal">
    <div class="viewModalHead">
        <label style="width:100%">ステージ名称登録</label>
    </div>
    @Using Html.CustomBeginForm("SkillBasicSettingStageName", "SettingSkillMap", id:="regist-stage-name")
        @Html.AntiForgeryToken()
        @<text>
            <div id="divModalTab" class="viewModalTableDiv" style="max-height: calc(100% - 100px);">
                <div id="tablePrent" class="viewModalTableParent">
                    <h4 class="evaluation-grade-sub-title text-left">ステージ名称</h4>
                    @Html.CustomTextBoxFor(Function(m) Model.StageName, clazz:="wide")
                    <div class="form-item error-stage">
                        <span id="StageName-error" class="error-message"></span>
                    </div>
                    @Html.HiddenFor(Function(m) Model.Id)
                    @Html.HiddenFor(Function(m) Model.SkillMapBasicSettingId)
                    @Html.HiddenFor(Function(m) Model.StageNameId)
                </div>
            </div>
            <div id="divModalBtn" Class="viewModalButtonDiv">
                <Button id="btn-close" Class="btn btn-default" style="height:37px;margin-right: 10px;">戻る</Button>
                <Button id="btn-regist-stage-name" class="btn btn-default red" style="height:37px">登録</Button>
            </div>

        </text>
    End Using
</div>
