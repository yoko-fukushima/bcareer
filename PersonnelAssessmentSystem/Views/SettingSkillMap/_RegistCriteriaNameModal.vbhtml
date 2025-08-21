@ModelType EvaluationCriteriaViewModel
<div id="screenLock" class="viewModalScreenLock" onclick="page.finishModal(event,'screenLock')">
    <div id="modalEl" class="viewModal">
        <div class="viewModalHead">
            <label style="width:100%">評価基準セット名登録</label>
        </div>
        @Using Html.CustomBeginForm("EvaluationCriteria", "SettingSkillMap", id:="regist-criteria")
            @Html.AntiForgeryToken()
            @<text>
                <div id="divModalTab" class="viewModalTableDiv" style="max-height: calc(100% - 100px);">
                    <div id="tablePrent" class="viewModalTableParent">
                        <h4 class="evaluation-grade-sub-title">評価基準セット名</h4>
                        @Html.CustomTextBoxFor(Function(m) Model.CriteriaName, clazz:="wide")
                        <div class="form-item">
                            <span id="criteriaName-error" class="error-message"></span>
                        </div>
                        @Html.HiddenFor(Function(m) Model.CriteriaId)
                    </div>
                </div>
                <div id="divModalBtn" Class="viewModalButtonDiv">
                    <Button id="btn-close" onclick="event.preventDefault(); page.finishModal(event,'screenLock')" Class="btn btn-default" style="height:37px;margin-right: 10px;">戻る</Button>
                    <Button id="btn-regist-criteria" class="btn btn-default red" style="height:37px">登録</Button>
                </div>

            </text>
        End Using
    </div>
</div>