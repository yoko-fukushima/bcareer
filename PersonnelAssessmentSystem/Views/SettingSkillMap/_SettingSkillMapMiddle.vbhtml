@ModelType SkillMapMajorViewModel
<div id="modalEl" class="viewModal">
    <div class="viewModalHead">
        <label style="width:100%">’†•ª—Ş“o˜^‰æ–Ê</label>
    </div>
    @Using Html.CustomBeginForm("UpdateSkillMapMiddleDetail", "SettingSkillMap")
        @Html.AntiForgeryToken()
        @<text>
            <div id="divModalTab" class="viewModalTableDiv">
                <div class="select-major" style="padding-bottom:10px">
                    <h4 style="padding-bottom:10px">‘å•ª—Ş</h4>
                    @Html.CustomDropDownListFor(Function(m) Model.CurrentMajor, Model.ListMajorSelect, clazz:="dropDown")
                    @Html.HiddenFor(Function(m) Model.CurrentMajor)
                    <div Class="form-item">
                        <span id="major-skillmap-detail-error" Class="error-message-dropdown"></span>
                    </div>
                </div>
                <div id="tableParent" class="viewModalTableParent flex-container">
                    <h4 class="setting-skillmap-detail-modal-title">’†•ª—Ş</h4>
                    @If Model.ListMiddle(0).Id > 0 Then
                        @<button id="btn" Class="btn btn-default btn-delete grey-dark">íœ‚·‚é</button>
                    End If
                </div>
                <div Class="form-item">
                    @Html.CustomTextAreaFor(Function(m) Model.ListMiddle(0).Name, clazz:="wide setting-skillmap-detail-name")
                    @Html.HiddenFor(Function(m) Model.ListMiddle(0).Id)
                    @Html.HiddenFor(Function(m) Model.ListMiddle(0).Order)
                    @Html.HiddenFor(Function(m) Model.CurrentReference)
                    <input type="hidden" id="operation" name="operation" value="" />
                </div>
                <div Class="form-item">
                    <span id="setting-skillmap-detail-error" Class="error-message"></span>
                </div>
            </div>
            <div id="divModalBtn" Class="viewModalButtonDiv">
                <button type="button" id="btn-close-popup-middle" Class="btn btn-default btn-close" style="height:37px;margin-right:100px;">–ß‚é</button>
                <button id="btn-update-return" Class="btn btn-default red" style="height:37px;">“o˜^‚µ‚Ä–ß‚é</button>
                <button id="btn-update-continue" Class="btn btn-default red" style="height:37px;">’†•ª—Ş‚ğ‘±‚¯‚Ä“o˜^‚·‚é</button>
                <button id="btn-update-continue-subcategory" Class="btn btn-default red" style="height:37px;">“o˜^‚µ‚Ä¬•ª—Ş‚Éi‚Ş</button>
            </div>
        </text>
    End Using
    @Using Html.CustomBeginForm("DeleteSkillMapCategory", "SettingSkillMap", id:="delete-form")
        @Html.AntiForgeryToken()
        @<input type="hidden" name="reference" value="@Model.CurrentReference" />
        @<input type="hidden" name="middleId" value="@Model.ListMiddle(0).Id" />
    End Using
</div>