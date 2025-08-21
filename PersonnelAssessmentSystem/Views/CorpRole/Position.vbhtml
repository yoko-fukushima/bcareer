@ModelType PositionViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CorpRole")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">役職一覧</h6>

    <section class="l-contents-wrapp">
        <!-- タブ・メニュー -->
        <div class="l-subnav m-orange two">
            <ul class="">
                <li class="">@Html.CustomActionLink("部署一覧", "Section")</li>
                <li class="active">@Html.CustomActionLink("役職一覧", "Position")</li>
            </ul>
        </div>
    </section>

    <div class="flex-center">
        @Url.Button("新規作成", "CreatePosition", "CorpRole", clazz:="red")
    </div>

    <section Class="l-contents-wrapp">
        <div Class="l-slimtable-wrapp">
            <table class="t-management">
                <thead>
                    <tr>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).役職コード)
                        </th>
                        <th>
                            @Html.CustomNormalLabelFor(Function(model) model.list(0).役職名称)
                        </th>
                    </tr>
                </thead>
                <tbody>
                    @For Each item In Model.list
                        @<tr>
                            <td>
                                @Html.CustomActionLink(FormatUtil.Pad0(item.役職コード, 4), "PositionDetail", New With {.id = item.Id})
                            </td>
                            <td>
                                @Html.CustomActionLink(item.役職名称, "PositionDetail", New With {.id = item.Id})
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
