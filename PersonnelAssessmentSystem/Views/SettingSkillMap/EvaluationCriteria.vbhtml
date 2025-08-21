@ModelType EvaluationCriteriaViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "EvaluationCriteria")

        <main class="main-content">

            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")

            <section>
                <h6 class="l-page-subttl">ï]âøäÓèÄìoò^</h6>
            </section>
            @Using Html.CustomBeginForm("EvaluationCriteria", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @<text>
                    <div class="table-wrapper-skill-map">
                        <h4 class="evaluation-grade-sub-title">ï]âøäÓèÄÉZÉbÉgñº</h4>
                        <div class="evaluation-criteria-dropdown">
                            <div>
                                <div class="form-item btn-above">
                                    <span id="add"><i class="fas fa-plus"></i>í«â¡</span>
                                    <span id="edit"><i class="far fa-edit"></i>ï“èW</span>
                                </div>
                                @Html.ComponentDropDownListFor(Function(m) Model.CriteriaId, Model.CriteriaNameSelectList, optionlLabel:="ï]âøäÓèÄÉZÉbÉgÇëIëÇµÇƒÇ≠ÇæÇ≥Ç¢ÅB", clazz:="hide-label")
                            </div>
                        </div>
                        <h4 class="evaluation-grade-sub-title">ï]âøäÓèÄçÄñ⁄àÍóó</h4>

                        <div class="form-item btn-above-criteria btn-right">
                            <span id="add-line"><i class="fas fa-plus"></i>çsÇÃí«â¡</span>
                        </div>
                        <table Class="evaluation-criteria">
                            <thead>
                                <tr>
                                    <th class=""></th>
                                    <th class="">Lv</th>
                                    <th class="">ï]âøäÓèÄ</th>
                                    <th class="">ì_êî</th>
                                    <th class=""></th>
                                </tr>
                            </thead>
                            <tbody>
                                @For i As Integer = 0 To Model.EvaluationCriterias.Count - 1
                                    @code
                                        Dim cssHide = If(Model.EvaluationCriterias(i).IsDeleted, "style=display:none;", String.Empty)
                                    End Code
                                    @<tr data-id="test_@i" @cssHide>
                                        <td class="drag-handle"> <i Class="fa fa-ellipsis-v"></i></td>
                                        <td>
                                            @Html.CustomTextBoxFor(Function(x) Model.EvaluationCriterias(i).Level)
                                            @Html.CustomValidationMessageFor(Function(x) Model.EvaluationCriterias(i).Level, clazz:="overflow-td")
                                        </td>
                                        <td>
                                            @Html.CustomTextBoxFor(Function(x) Model.EvaluationCriterias(i).Content)
                                            @Html.CustomValidationMessageFor(Function(x) Model.EvaluationCriterias(i).Content, clazz:="overflow-td")
                                        </td>
                                        <td>
                                            @Html.CustomTextBoxFor(Function(x) Model.EvaluationCriterias(i).Score)
                                            @Html.CustomValidationMessageFor(Function(x) Model.EvaluationCriterias(i).Score, clazz:="overflow-td")
                                        </td>
                                        @Html.HiddenFor(Function(m) Model.EvaluationCriterias(i).Order)
                                        @Html.HiddenFor(Function(m) Model.EvaluationCriterias(i).SkillMapEvaluationCriteriaDetailId)
                                        @Html.HiddenFor(Function(m) Model.EvaluationCriterias(i).IsDeleted)
                                        <td class="remove-row"> <i Class="fa fa-minus"></i></td>
                                    </tr>
                                Next
                            </tbody>
                        </table>
                    </div>
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @Url.ButtonJS("çÌèúÇ∑ÇÈ", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                        @Url.ButtonJS("ìoò^Ç∑ÇÈ", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using

            @Using Html.CustomBeginForm("DeleteEvaluationCriteria", "SettingSkillMap", FormMethod.Post, id:="delete-form")
                @Html.AntiForgeryToken()
                @<input type="hidden" name="id" />
            End Using

        </main>
    </div>
</div>
<div id="regist" style="display:none">
    @Html.Partial("_RegistCriteriaNameModal", New EvaluationCriteriaViewModel)
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/evaluate-criteria.js" charset="UTF-8"></script>
End Section