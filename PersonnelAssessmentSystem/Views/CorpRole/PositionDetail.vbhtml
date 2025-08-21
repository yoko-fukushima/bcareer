@ModelType PositionDetailViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CorpRole")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">役職詳細</h6>

    <section class="l-contents-wrapp">
        <!-- タブ・メニュー -->
        <div class="l-subnav m-orange two">
            <ul class="">
                <li class="">@Html.CustomActionLink("部署一覧", "Section")</li>
                <li class="active">@Html.CustomActionLink("役職一覧", "Position")</li>
            </ul>
        </div>
    </section>

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">
        @Using Html.CustomBeginForm("PositionDetail", "CorpRole", id:="save-form")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.役職コード)
            @Html.ComponentDisplayTextFor(Function(m) m.役職コード, clazzInputWrapp:="half", clazzLabel:="half")
            @Html.ComponentTextBoxFor(Function(m) m.役職名称, clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
        End Using

        @Using Html.CustomBeginForm("DeletePosition", "CorpRole", id:="delete-form")
            @Html.AntiForgeryToken()
            @Html.Hidden("id", Model.Id)
        End Using

        <div class="l-buttons-wrapp">
            @If Model.Id = 0 Then
                @<div class="flex-center">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            Else
                @<div class="flex-center">
                    @Url.ButtonReturn()
                </div>
                @<div class="flex-center">
                    @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="grey-dark")
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            End If
        </div>
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/corp-role/position-detail.js" charset="UTF-8"></script>
End Section
