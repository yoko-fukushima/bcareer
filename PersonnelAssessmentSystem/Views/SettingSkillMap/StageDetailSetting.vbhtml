@ModelType StageDetailSettingViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">
<link rel="stylesheet" type="text/css" href="~/Content/stage-detail-setting.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "StageDetailSetting")
        <main class="main-content">
            @Html.Partial("Parts/_BreadCrumb")
            @Html.Partial("_MessagePartial")
            <section>
                <h6 class="l-page-subttl">ステージ詳細設定</h6>
            </section>
            @Using Html.CustomBeginForm("StageDetailSetting", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @<text>
                    <div class="table-wrapper-skill-map">
                        <h4 class="evaluation-grade-sub-title">俯瞰表名</h4>
                        <div class="evaluation-criteria-dropdown">
                            <div>
                                @Html.ComponentDropDownListFor(Function(m) Model.SkillMapBasicSettingId, Model.BasicOverviewListSelection, optionlLabel:="俸職表名を選択してください。", clazz:="hide-label")
                            </div>
                        </div>


                        <h4 class="evaluation-grade-sub-title">ステージ名称</h4>
                        <div class="evaluation-criteria-dropdown">
                            <div>
                                <div class="form-item btn-above">
                                    <span id="add" disabled="true"><i class="fas fa-plus"></i>追加</span>
                                    <span id="edit" disabled="true"><i class="far fa-edit"></i>編集</span>
                                </div>
                                @Html.ComponentDropDownListFor(Function(m) Model.StageNameId, Model.ステージ名称List, optionlLabel:="ステージ名称を選択してください。", clazz:="hide-label", label:="ステージ名称", clazzLabel:="evaluation-grade-sub-title")
                            </div>
                        </div>
                        <h4 class="evaluation-grade-sub-title">スキル向上ステップ</h4>
                        @Html.CustomTextBoxFor(Function(m) Model.スキル向上ステップ, clazz:="skill-map-input-form w-70")
                        @Html.CustomValidationMessageFor(Function(m) Model.スキル向上ステップ, clazz:="pl-15")

                        <h4 class="evaluation-grade-sub-title">平均点</h4>
                        @Html.CustomTextBoxFor(Function(m) Model.平均点, clazz:="skill-map-input-form w-20")
                        @Html.CustomValidationMessageFor(Function(m) Model.平均点, clazz:="pl-15")

                        <h4 class="evaluation-grade-sub-title">合計人数</h4>
                        @Html.CustomTextBoxFor(Function(m) Model.合計人数, clazz:="skill-map-input-form w-20")
                        @Html.CustomValidationMessageFor(Function(m) Model.合計人数, clazz:="pl-15")

                        <h4 class="evaluation-grade-sub-title">状態・役割</h4>
                        @Html.CustomTextBoxFor(Function(m) Model.状態_役割, clazz:="skill-map-input-form w-70")
                        @Html.CustomValidationMessageFor(Function(m) Model.状態_役割, clazz:="pl-15")
                        <h4 class="evaluation-grade-sub-title">拡張タイトル</h4>

                        <div class="btn-above-stage-detail btn-right">
                            <span id="add-line"><i class="fas fa-plus"></i>行の追加</span>
                        </div>
                        <table id="data-table" class="stage-setting-detail">
                            <thead>
                                <tr class="t-head">
                                    <th>タイトル</th>
                                    <th>内容</th>
                                    <th></th>
                                </tr>
                            </thead>
                            <tbody>
                                @For i As Integer = 0 To Model.OtherSettingExpansions.Count - 1
                                    @code
                                        Dim cssHide = If(Model.OtherSettingExpansions(i).IsDeleted, "style=display:none;", String.Empty)
                                    End Code
                                    @<tr @cssHide>
                                        <td>
                                            @Html.CustomTextBoxFor(Function(m) Model.OtherSettingExpansions(i).ColumnName, clazz:="wide")
                                            @Html.CustomValidationMessageFor(Function(m) Model.OtherSettingExpansions(i).ColumnName, clazz:="pl-15")
                                        </td>
                                        <td>
                                            @Html.CustomTextBoxFor(Function(m) Model.OtherSettingExpansions(i).Content, clazz:="wide")
                                            @Html.CustomValidationMessageFor(Function(m) Model.OtherSettingExpansions(i).Content, clazz:="pl-15")
                                        </td>
                                        @Html.HiddenFor(Function(x) Model.OtherSettingExpansions(i).IsDeleted)
                                        <td class="remove-row">
                                            <i Class="fa fa-minus"></i>
                                        </td>
                                    </tr>
                                Next
                            </tbody>
                        </table>
                        <div class="flex-center l-buttons-wrapp">
                            @Url.ButtonReturn()
                            @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("登録する", "", id:="save-button", clazz:="mar-l-20 red")
                        </div>
                        <input id="operation" name="operation" type="hidden" />
                        @Html.HiddenFor(Function(m) Model.Id)

                    </div>
                </text>
            End Using
        </main>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/stage-detail-setting.js" charset="UTF-8"></script>
End Section
