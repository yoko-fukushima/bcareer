@ModelType List(Of SettingAssesseeViewModel)
@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "SettingAssessee")

        <main class="main-content">

            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")

            <section>
                <h6 class="l-page-subttl">îÌï]âøé“ÇÃê›íË</h6>
            </section>
            @Using Html.CustomBeginForm("SettingAssessee", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @<text>
                    <div class="table-wrapper">
                        <table class="setting-assessee">
                            <thead>
                                <tr>
                                    <th class="diagonalFalling">
                                        <div class="left-bot">ï]âøé“</div>
                                        <div class="right-top">îÌï]âøé“</div>
                                    </th>

                                    @For Each item As SettingAssesseeViewModel In Model
                                        @<th>@item.Evaluator.é–àıî‘çÜ<br>@item.Evaluator.éÅñº</th>
                                    Next
                                </tr>
                            </thead>
                            @For i As Integer = 0 To Model.Count - 1
                                @<tr>
                                    <th>@Model(i).Evaluator.é–àıî‘çÜ<br>@Model(i).Evaluator.éÅñº</th>
                                    @Html.HiddenFor(Function(m) Model(i).Evaluator.UserSEQ)
                                    @For j As Integer = 0 To Model(i).Evaluateds.Count - 1
                                        @<td Class="check">
                                            @Html.CustomCheckBoxFor(Function(m) Model(i).Evaluateds(j).IsPermission, clazz:="check")
                                            @Html.HiddenFor(Function(m) Model(i).Evaluateds(j).Employee.UserSEQ)
                                        </td>
                                    Next
                                </tr>
                            Next
                        </table>

                    </div>
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @Url.ButtonJS("ìoò^Ç∑ÇÈ", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using
        </main>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script type="text/javascript">
        const page = {};

        page.setSave = function () {
            modalConfirmation.clear();
            modalConfirmation.setTitle("ämîF");
            modalConfirmation.setInfo("ï€ë∂ÇµÇ‹Ç∑Ç©ÅH");
            modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
        };

        $('input.check').on('click', function (e) {
            e.stopPropagation();
        })

        $('tr td.check').on('click', function () {
            $(this).find(':checkbox').prop('checked', (i, checked) => !checked);
        });

        $("#save-button").click(function (event) {
            event.preventDefault();
            page.setSave();
            const targetForm = $("#main-form");
            if (targetForm.valid()) {
                submitAction.targetForm = targetForm;
                modalConfirmation.show();
            }
        });
    </script>
End Section