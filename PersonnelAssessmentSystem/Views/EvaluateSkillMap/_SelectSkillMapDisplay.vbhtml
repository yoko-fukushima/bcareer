@ModelType EvaluateSkillMapViewModel

<div class="select-skillmap-display partition">
    <div class="select-skill-map-title partition-title">
        <div class="title-header">
            <h2 class="sub-title-header">@Model.ScreenText.ConditionTitle</h2>
        </div>
    </div>

    @If Model.DisplayItem.社員検索 Then
        @<div class="select-evaluate partition-element">
            <div class="select-evaluate-title">
                <label>@Model.ScreenText.Employee</label>
            </div>
            <div class="dropdown-button">
                @Html.CustomDropDownListFor(Function(m) Model.EmployeeId, FormatUtil.ConvertList(Model.Employees, Model.EmployeeId), optionlLabel:=String.Format("{0}を選択してください", Model.ScreenText.Employee))
                @Url.ButtonJS("社員検索", "", id:="search-employee-button", clazz:="search-employee-btn mar-l-20 btn-default")
            </div>
        </div>
    Else
        @Html.HiddenFor(Function(x) Model.EmployeeId)
    End If

    <div class="select-evaluation-period partition-element">
        <div class="select-evaluation-period-title">
            <label>評価の対象期間</label>
        </div>
        <div class="dropdown-button">
            @Html.CustomDropDownListFor(Function(m) Model.CareerPathId, FormatUtil.ConvertList(Model.EvaluationPeriods, Model.CareerPathId), optionlLabel:="評価の対象期間を選択してください")
        </div>
    </div>

    <div class="select-skill-map partition-element">
        <div class="select-skill-map-title">
            <label>スキルマップ</label>
        </div>
        <div class="dropdown-button">
            @Html.CustomDropDownListFor(Function(m) Model.SkillMapId, FormatUtil.ConvertList(Model.SkillMaps, Model.SkillMapId), optionlLabel:="スキルマップを選択してください")
            @Url.ButtonJS("スキルマップ検索", "", id:="search-skillmap-button", clazz:="search-skill-map-btn mar-l-20 btn-default")
        </div>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/skill-map-evaluate-modal.js" charset="UTF-8"></script>
End Section

