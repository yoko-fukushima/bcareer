@ModelType SettingSkillMapDetailViewModel
<div id="modalEl" class="viewModal">
    <div class="viewModalHead">
        <label style="width:100%">大分類登録</label>
    </div>
    @Using Html.CustomBeginForm("UpdateSkillMapMajorDetail", "SettingSkillMap")
        @Html.AntiForgeryToken()
        @<text>
            <div id="divModalTab" class="viewModalTableDiv">

                <div id="tableParent" Class="viewModalTableParent flex-container">
                    <h4 Class="setting-skillmap-detail-modal-title">大分類</h4>
                    @If Model.ListMajor(0).Id > 0 Then
                        @<button id="btn" Class="btn btn-default btn-delete grey-dark">削除する</button>
                    End If
                </div>
                <div Class="form-item">
                    @Html.CustomTextAreaFor(Function(m) Model.ListMajor(0).Name, clazz:="wide setting-skillmap-detail-name")
                    @Html.HiddenFor(Function(m) Model.ListMajor(0).Id)
                    @Html.HiddenFor(Function(m) Model.ListMajor(0).Order)
                    @Html.HiddenFor(Function(m) Model.CurrentReference)
                    <input type="hidden" id="operation" name="operation" value="" />
                </div>
                <div Class="form-item">
                    <span id="setting-skillmap-detail-error" Class="error-message"></span>
                </div>
            </div>

            <div id="divModalBtn" Class="viewModalButtonDiv">
                <button type="button" id="btn-close-popup-major" Class="btn btn-default btn-close" style="height:37px;margin-right:100px;">戻る</button>
                <button id="btn-update-return" Class="btn btn-default red btn-update-return" style="height:37px;">登録して戻る</button>
                <button id="btn-update-continue" Class="btn btn-default red" style="height:37px;">大分類を続けて登録する</button>
                <button id="btn-update-continue-subcategory" Class="btn btn-default red" style="height:37px;">登録して中分類に進む</button>
            </div>
        </text>
    End Using
    @Using Html.CustomBeginForm("DeleteSkillMapCategory", "SettingSkillMap", id:="delete-form")
        @Html.AntiForgeryToken()
        @<input type="hidden" name="reference" value="@Model.CurrentReference" />
        @<input type="hidden" name="majorId" value="@Model.ListMajor(0).Id" />
    End Using
</div>