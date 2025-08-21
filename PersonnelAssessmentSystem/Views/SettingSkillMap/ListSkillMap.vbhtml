@ModelType ListSkillMapViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "ListSkillMap")
        <main class="main-content">
            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")
            <section>
                <h6 class="l-page-subttl">スキルマップ一覧</h6>
            </section>
            @Using Html.CustomBeginForm("ListSkillMap", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @<div class="table-wrapper-skill-map">
                    <span id="add"><i class="fas fa-plus"></i>スキルマップを追加</span>
                    <table class="table-preferences">
                        <thead>
                            <tr>
                                <th>No</th>
                                <th>スキルマップ名</th>
                            </tr>
                        </thead>
                        <tbody>
                            @If Model.ListOfSkillMap IsNot Nothing Then
                                For Each item In Model.ListOfSkillMap
                                    @<tr class="skill-map-row" data-id="@item.Id">
                                        <td>@item.Id</td>
                                        <td>@item.Name</td>
                                    </tr>
                                Next
                            End If
                        </tbody>
                    </table>
                </div>
                @<div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                </div>
            End Using
        </main>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/List-skillmap.js"></script>
    <link rel="stylesheet" type="text/css" href="~/Content/list-skillmap.css">
End Section
