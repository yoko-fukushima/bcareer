@ModelType PermissionViewEvaluateViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/permission-view-evaluate.css">
<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "SettingPermissionViewEvaluate")

        <main class="main-content">

            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")

            <section>
                <h6 class="l-page-subttl menu-title">自分に対する評価の閲覧権限</h6>
            </section>
            @Using Html.CustomBeginForm("SettingPermissionViewEvaluate", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @<text>
                    <div class="table-wrapper-skill-map">
                        <div class="head-table-text">
                            <p>※360度評価の結果を確認できるかどうかを設定します。</p>
                            <table Class="setting-assessee perrmission-view">
                                <thead>
                                    <tr>
                                        <th class=""></th>
                                        <th class="">全体の平均点</th>
                                        <th class="">他者からの評価</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @For i As Integer = 0 To Model.PermissionViewEvaluateListViewModel.Count - 1
                                        @<tr>
                                            <th>@Model.PermissionViewEvaluateListViewModel(i).会社社員番号 @Model.PermissionViewEvaluateListViewModel(i).氏名</th>
                                            <td Class="check">
                                                @Html.CustomCheckBoxFor(Function(m) Model.PermissionViewEvaluateListViewModel(i).OverallAverageScore, clazz:="check")
                                            </td>
                                            <td Class="check">
                                                @Html.CustomCheckBoxFor(Function(m) Model.PermissionViewEvaluateListViewModel(i).EvaluateByOther, clazz:="check")
                                            </td>
                                            @Html.HiddenFor(Function(x) Model.PermissionViewEvaluateListViewModel(i).Id)
                                            @Html.HiddenFor(Function(x) Model.PermissionViewEvaluateListViewModel(i).EmployeeId)
                                        </tr>
                                    Next
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @Url.ButtonJS("登録する", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using

            @Using Html.CustomBeginForm("DeletePermissionViewEvaluate", "SettingSkillMap", FormMethod.Post, id:="delete-form")
                @Html.AntiForgeryToken()
                @<input type="hidden" name="id" />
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
            modalConfirmation.setTitle("確認");
            modalConfirmation.setInfo("保存しますか？");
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