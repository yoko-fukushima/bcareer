@ModelType NotificationViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-pink">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/inbox-4712_a306002f-b507-4571-88f8-6da3fda5d6f6_w.svg" />お知らせ</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <div class="l-xslimtable-wrapp">
                <table class="t-news">
                    <tr>
                        <th>@Html.CustomNormalLabelFor(Function(m) m.作成日時)</th>
                        <th>@Html.CustomNormalLabelFor(Function(m) m.作成者)</th>
                        <th>@Html.CustomNormalLabelFor(Function(m) m.評価対象者)</th>
                        <th>@Html.CustomNormalLabelFor(Function(m) m.一次評価者)</th>
                        <th>@Html.CustomNormalLabelFor(Function(m) m.二次評価者)</th>
                        <th>@Html.CustomNormalLabelFor(Function(m) m.コメント)</th>
                        <th>リンク</th>
                    </tr>
                    <tr>
                        <td>@Model.作成日時.ToShortDateString</td>
                        <td>@Model.作成者</td>
                        <td>@Model.評価対象者</td>
                        <td>@Model.一次評価者</td>
                        <td>@Model.二次評価者</td>
                        <td class="text-left">@Model.コメント</td>
                        <td>
                            @If Model.Link <> "" Then

                                @<div Class="btn-black">
                                    <a href="@Model.Link">修正／確認</a>
                                </div>
                            End If
                        </td>
                    </tr>
                </table>
            </div>

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section>
    </div>
</div>

