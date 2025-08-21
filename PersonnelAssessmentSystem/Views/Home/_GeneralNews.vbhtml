@ModelType HomeViewModel

<section class="l-contents-wrapp">
    <div class="l-top-news">
        <div class="l-top-ttl-wrapp">
            <h3 class="m-topnews">
                <img src="/img/svg/inbox-4712_a306002f-b507-4571-88f8-6da3fda5d6f6.svg" />
                おしらせ
            </h3>
            <div class="btn-framed">
                @Html.CustomActionLink("一覧", "News", "Home")
            </div>
        </div>

        <div class="l-whitebox">
            <table class="t-topnews">
                @For Each item In Model.Notification.通知一覧.Take(10)
                    @<tr>
                        <th>@item.作成日時.ToShortDateString</th>
                        <td class="t-name">@item.作成者</td>
                        <td class="">
                            <a class="border" href="@Url.Action("NotificationDetail", "Notification", New With {.i = item.Id})">@item.コメント</a>
                        </td>
                    </tr>
                Next
            </table>
        </div>
    </div>
</section>
