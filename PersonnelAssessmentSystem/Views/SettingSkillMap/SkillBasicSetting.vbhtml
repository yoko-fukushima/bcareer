@ModelType SkillBasicSettingViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "SkillBasicSetting")
        <main class="main-content">
            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")
            <section>
                <h6 class="l-page-subttl">スキルマップの基本設定</h6>
            </section>
            @Using Html.CustomBeginForm("SkillBasicSetting", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.Id)
                @<div class="table-wrapper-skill-map">
                    <div>
                        <h4 class="evaluation-grade-sub-title">スキルマップ名</h4>
                        @Html.CustomTextAreaFor(Function(m) Model.Name, rows:=1, clazz:="w100 skill-map-input-form")
                        @Html.CustomValidationMessageFor(Function(m) Model.Name, clazz:="pl-15")
                    </div>
                    <div>
                        <h4 class="evaluation-grade-sub-title">説明</h4>
                        @Html.CustomTextAreaFor(Function(m) Model.Explanation, rows:=4, clazz:="w100 skill-map-input-form")
                        @Html.CustomValidationMessageFor(Function(m) Model.Explanation, clazz:="pl-15")
                    </div>
                    <div>
                        <h4 class="evaluation-grade-sub-title">活用例</h4>
                        @Html.CustomTextAreaFor(Function(m) Model.Example, rows:=4, clazz:="w100 skill-map-input-form")
                        @Html.CustomValidationMessageFor(Function(m) Model.Example, clazz:="pl-15")
                    </div>
                    <h4 class="evaluation-grade-sub-title">評価基準</h4>
                    <div class="skill-map-basic-table-box">
                        <div class="skill-map-basic-input-form">
                            @Html.CustomDropDownListFor(Function(m) Model.SelectedEvaluationCriteria, Model.ListSkillMapEvaluationCriteria, clazz:="EvaDropDown")
                            @Html.CustomValidationMessageFor(Function(m) Model.SelectedEvaluationCriteria, clazz:="pl-15")
                        </div>
                    </div>
                    <div>
                        <h4 class="evaluation-grade-sub-title">俯瞰表</h4>
                        <div class="skill-map-input-form">
                            @Html.CustomDropDownListFor(Function(m) Model.SelectedBasicSetting, Model.ListSkillMapBasicSetting, , clazz:="BasicDropDown")
                            @Html.CustomValidationMessageFor(Function(m) Model.SelectedBasicSetting, clazz:="pl-15")
                        </div>
                    </div>
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @If Model.Id <> 0 Then
                            @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                        End If

                        @Url.ButtonJS("登録する", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </div>
            End Using
        </main>
    </div>
</div>
@Using Html.CustomBeginForm("DeteleSkillBasicSetting", "SettingSkillMap", id:="Delete-form")
    @Html.AntiForgeryToken()
    @<input type="hidden" name="referenceId" value="@Model.Id" />
End Using
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/basic-setting-skillmap.js"></script>
    <link rel="stylesheet" type="text/css" href="~/Content/basic-setting-skillmap.css">
End Section
