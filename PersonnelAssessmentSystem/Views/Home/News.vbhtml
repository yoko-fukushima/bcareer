@ModelType NotificationPageViewModel

<div class="l-page-wrapp notoppad">
    <section class="l-page-ttl-wrapp m-pink">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/inbox-4712_a306002f-b507-4571-88f8-6da3fda5d6f6_w.svg" />お知らせ一覧</h5>
            </div>
        </div>
    </section>
    <div class="l-page-white">
        @Html.Partial("Parts/_BreadCrumb")
        <section class="l-contents-wrapp">
            @Html.Partial("_MessagePartial")

            <div class="l-slimtable-wrapp">
                <div Class="flex-center l-buttons-wrapp">
                    @Url.ButtonJS("既読にする", "", id:="read-button", clazz:="mar-l-20")
                    @Url.ButtonJS("未読にする", "", id:="unRead-button", clazz:="mar-l-20")
                    @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20")
                    <form action="/Home/News" method="get">
                        <div class="dropdown-list" style="margin-left:355px;">
                            <select id="selectedFilter" name="selectedFilter" class="form-control" onchange="this.form.submit()">
                                <option value="all" @(If(ViewBag.SelectedFilter = "all", "selected", ""))>すべて表示</option>
                                <option value="approved" @(If(ViewBag.SelectedFilter = "approved", "selected", ""))>🔔 お知らせのみ</option>
                                <option value="reject" @(If(ViewBag.SelectedFilter = "reject", "selected", ""))>⚠️ 差し戻しのみ</option>
                                <option value="request_approval" @(If(ViewBag.SelectedFilter = "request_approval", "selected", ""))>🏳️ 承認依頼のみ</option>
                            </select>
                        </div>
                    </form>
                </div>
            </div>
            @Using Html.CustomBeginForm("Confirmed", "Notification")
                @Html.AntiForgeryToken()
                @<text>
                    <input type="hidden" id="operation" name="operation" value="" />
                    <table class="table-responsive t-news t-news-list">
                        <thead>
                            <tr>
                                <th> <input type="checkbox" id="select-all"></th>
                                <th>
                                    @Html.CustomNormalLabelFor(Function(m) m.通知一覧(0).作成日時)
                                </th>
                                <th>
                                    @Html.CustomNormalLabelFor(Function(m) m.通知一覧(0).作成者)
                                </th>
                                <th>
                                    @Html.CustomNormalLabelFor(Function(m) m.通知一覧(0).評価対象者)
                                </th>
                                <th>
                                    @Html.CustomNormalLabelFor(Function(m) m.通知一覧(0).一次評価者)
                                </th>
                                <th>
                                    @Html.CustomNormalLabelFor(Function(m) m.通知一覧(0).二次評価者)
                                </th>
                                <th>
                                    @Html.CustomNormalLabelFor(Function(m) m.通知一覧(0).コメント)
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            @For i As Integer = 0 To Model.通知一覧.Count - 1
                                @Code Dim indexI = i End Code
                                @<text>
                                    <tr class="@If i Mod 2 <> 0 Then @<text>t-grey</text> End If">
                                        @Code
                                            Dim styleNotification As String = If(Model.通知一覧(indexI).ReadFlg = 0, "font-bold", "font-normal")
                                        End Code
                                        <td class="@styleNotification">
                                            @Html.CustomCheckBoxFor(Function(m) Model.通知一覧(indexI).StatusChecked, clazz:="evaluator-check")
                                            @Html.HiddenFor(Function(m) Model.通知一覧(indexI).ReadFlg)
                                            @Html.HiddenFor(Function(m) Model.通知一覧(indexI).Id)
                                        </td>
                                        <td class="@styleNotification">@(Model.通知一覧(indexI).作成日時.ToShortDateString)</td>
                                        <td class="@styleNotification">@(Model.通知一覧(indexI).作成者)</td>
                                        <td class="@styleNotification">@(Model.通知一覧(indexI).評価対象者)</td>
                                        <td class="@styleNotification">@(Model.通知一覧(indexI).一次評価者)</td>
                                        <td class="@styleNotification" style="width: 10%;">@(Model.通知一覧(indexI).二次評価者)</td>
                                        <td class="@styleNotification">@Html.Raw(Model.通知一覧(indexI).StatusIcon) @(Model.通知一覧(indexI).コメント)</td>
                                    </tr>
                                </text>
                            Next
                        </tbody>
                    </table>
                </text>
            End Using
    </div>

    <div class="flex-center l-buttons-wrapp">
        @Url.ButtonReturn()
    </div>
    </section>
</div><!-- /l-page_white -->
</div><!-- /l-page-wrapp -->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/notification/notification_checkbox.js" charset="UTF-8"></script>
End Section

<link rel="stylesheet" type="text/css" href="~/Content/employee/notification.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">

