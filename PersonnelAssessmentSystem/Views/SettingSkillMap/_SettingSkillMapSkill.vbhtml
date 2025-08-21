@ModelType SkillMapSmallViewModel
<div id="modalEl" class="viewModal">
    <div class="viewModalHead">
        <label style="width:100%">ÉXÉLÉãìoò^âÊñ </label>
    </div>
    @Using Html.CustomBeginForm("UpdateSkillMapSkillDetail", "SettingSkillMap")
        @Html.AntiForgeryToken()
        @<text>
            <div id="divModalTab" class="viewModalTableDiv">
                <div class="select-major">
                    <h4 style="padding-bottom:10px">ëÂï™óﬁ</h4>
                    @Html.CustomDropDownListFor(Function(m) Model.CurrentMajor, Model.ListMajorSelect, clazz:="major-category-dropdown dropDown")
                    @Html.HiddenFor(Function(m) Model.CurrentMajor)
                    <div Class="form-item">
                        <span id="major-skillmap-detail-error" Class="error-message-dropdown"></span>
                    </div>
                </div>
                <div class="select-middle">
                    <h4 style="padding-bottom:10px">íÜï™óﬁ</h4>
                    @Html.CustomDropDownListFor(Function(m) Model.CurrentMiddle, Model.ListMiddleSelect, clazz:="middle-category-dropdown dropDown")
                    @Html.HiddenFor(Function(m) Model.CurrentMiddle)
                    <div Class="form-item">
                        <span id="middle-skillmap-detail-error" Class="error-message-dropdown"></span>
                    </div>
                </div>
                <div class="select-small" style="padding-bottom:10px">
                    <h4 style="padding-bottom:10px">è¨ï™óﬁ</h4>
                    @Html.CustomDropDownListFor(Function(m) Model.CurrentSmall, Model.ListSmallSelect, clazz:="dropDown")
                    @Html.HiddenFor(Function(m) Model.CurrentSmall)
                    <div Class="form-item">
                        <span id="small-skillmap-detail-error" Class="error-message-dropdown"></span>
                    </div>
                </div>
                <div id="tableParent" class="viewModalTableParent flex-container">
                    <h4 class="setting-skillmap-detail-modal-title">ÉXÉLÉã</h4>
                    @If Model.ListSkill(0).Id > 0 Then
                        @<button id="btn" Class="btn btn-default btn-delete grey-dark">çÌèúÇ∑ÇÈ</button>
                    End If
                </div>
                <div Class="form-item">
                    @Html.CustomTextAreaFor(Function(m) Model.ListSkill(0).Content, clazz:="wide setting-skillmap-detail-name")
                    @Html.HiddenFor(Function(m) Model.ListSkill(0).Id)
                    @Html.HiddenFor(Function(m) Model.ListSkill(0).Order)
                    @Html.HiddenFor(Function(m) Model.CurrentReference)
                    <input type="hidden" id="operation" name="operation" value="" />
                </div>
                <div Class="form-item">
                    <span id="setting-skillmap-detail-error" Class="error-message"></span>
                </div>
            </div>
            <div id="divModalBtn" Class="viewModalButtonDiv">
                <button type="button" id="btn-close-popup-skill" Class="btn btn-default btn-close" style="height:37px;margin-right:100px;">ñﬂÇÈ</button>
                <button id="btn-update-return" Class="btn btn-default red" style="height:37px;">ìoò^ÇµÇƒñﬂÇÈ</button>
                <button id="btn-update-continue" Class="btn btn-default red" style="height:37px;">ÉXÉLÉãÇë±ÇØÇƒìoò^Ç∑ÇÈ</button>
            </div>
        </text>
    End Using
    @Using Html.CustomBeginForm("DeleteSkillMapCategory", "SettingSkillMap", id:="delete-form")
        @Html.AntiForgeryToken()
        @<input type="hidden" name="reference" value="@Model.CurrentReference" />
        @<input type="hidden" name="skillId" value="@Model.ListSkill(0).Id" />
    End Using
</div>