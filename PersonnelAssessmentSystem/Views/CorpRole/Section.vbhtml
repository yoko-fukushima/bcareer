@ModelType SectionViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CorpRole")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">部署一覧</h6>

    <section class="l-contents-wrapp">
        <!-- タブ・メニュー -->
        <div class="l-subnav m-orange">
            <ul class="">
                <li class="active">@Html.CustomActionLink("部署一覧", "Section")</li>
                <li class="">@Html.CustomActionLink("役職一覧", "Position")</li>
            </ul>
        </div>
    </section>

    <div class="flex-center">
        @Url.Button("新規作成", "CreateSection", "CorpRole", clazz:="red")
    </div>

    <section Class="l-contents-wrapp">
        <div Class="l-slimtable-wrapp">
            <table class="t-management">
                <thead>
                    <tr>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).部署コード)
                        </th>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).部署名称)
                        </th>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).部署レベル)
                        </th>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).親部署)
                        </th>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).所属長1_評価者1)
                        </th>
                    </tr>
                </thead>
                <tbody>
                    @For Each item In Model.list
                        @<tr>
                            <td>
                                @Html.CustomActionLink(FormatUtil.Pad0(item.部署コード, 4), "SectionDetail", New With {.id = item.Id})
                            </td>
                            <td>
                                @Html.CustomActionLink(item.部署名称, "SectionDetail", New With {.id = item.Id})
                            </td>
                            <td>
                                @Html.CustomDisplayFor(Function(modelItem) item.部署レベル)
                            </td>
                            <td>
                                @Html.CustomDisplayFor(Function(modelItem) item.親部署)
                            </td>
                            <td>
                                @Html.CustomDisplayFor(Function(modelItem) item.所属長1_評価者1)
                            </td>
                        </tr>
                    Next
                </tbody>
            </table>
        </div>

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section
