@ModelType EvaluateSkillMapViewModel

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">
@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map-evaluate_modal.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_SidebarEvaluation", Model.ScreenText.Title)
        <main class="main-content">

            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")

            <section>
                <h6 class="l-page-subttl">@Model.ScreenText.Title</h6>
            </section>
            @Using Html.CustomBeginForm("Evaluate", "EvaluateSkillMap", routeValues:=Nothing)
                @Html.AntiForgeryToken()
                @<text>
                    <div style="width: 1000px; margin: auto;">
                        <!--表示するスキルマップの選択-->
                        @Html.Partial("_SelectSkillMapDisplay", Model)

                        @If Model.SkillMapSettingInfo.SkillMap.Id <> 0 Then
                            @code
                                '<!--スキルマップの表示-->
                                @Html.Partial("_ShowSkillMap", Model)

                                @If Model.DisplayItem.チームの総合スキルレベル俯瞰表 Then
                                    '<!--チームの総合スキルレベル俯瞰表-->
                                    @Html.Partial("_TableLevelSkillMap", Model)
                                End If

                                '<!--スキルマップ-->
                                @Html.Partial("_TableOverallAvarageScore", Model)
                            End Code
                        End If

                    </div>
                    @If Model.SkillMapSettingInfo.SkillMap.Id <> 0 Then
                        @<div class="flex-center l-buttons-wrapp">
                            @If Model.DisplayItem.一時保存する Then
                                @Url.ButtonJS("一時保存する", "", id:="save-button", clazz:="mar-l-20 btn-default")
                            End If

                            @If Model.DisplayItem.提出する Then
                                @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="mar-l-20 red")
                            End If

                            @If Model.DisplayItem.差戻をする Then
                                @Url.ButtonJS("差戻をする", "", id:="return-button", clazz:="mar-l-20 black-dark")
                            End If
                            @If Model.DisplayItem.評価公開する Then
                                @Url.ButtonJS("評価公開する", "", id:="public-button", clazz:="mar-l-20 red")
                            End If
                        </div>
                    End If

                    <input type="hidden" name="operation" id="operation" />
                    @Html.HiddenFor(Function(x) Model._self)
                    @Html.HiddenFor(Function(x) Model._type)
                </text>
            End Using
        </main>
    </div>
</div>

<div id="skill-map-modal" style="display:none">
    @Html.Partial("_SearchSkillMapModal", Model.SkillMaps)
</div>

<div id="employee-modal" style="display:none">
    @Html.Partial("_SearchEmployeeModal", Model.EmployeesModal)
</div>


@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/skill-map-evaluate-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/skill-map/evaluate.js" charset="UTF-8"></script>
End Section
