@ModelType SectionDetailViewModel
@Code ViewBag.IsAdminPage = True End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CorpRole")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">部署詳細</h6>

    <section class="l-contents-wrapp">
        <!-- タブ・メニュー -->
        <div class="l-subnav m-orange two">
            <ul class="">
                <li class="active">@Html.CustomActionLink("部署一覧", "Section")</li>
                <li class="">@Html.CustomActionLink("役職一覧", "Position")</li>
            </ul>
        </div>
    </section>

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("SectionDetail", "CorpRole", id:="save-form")

            @Html.AntiForgeryToken()
            @<text>
                @Html.HiddenFor(Function(m) m.Id)
                @Html.HiddenFor(Function(m) m.部署コード)
                @Html.ComponentDisplayTextFor(Function(m) m.部署コード, clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextBoxFor(Function(m) m.部署名称, clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
                @Html.ComponentDropDownListFor(Function(m) m.部署レベル, Model.部署レベル一覧, optionlLabel:="部署レベルを選択してください。", id:="section-level-input", clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
                @Html.ComponentDropDownListFor(Function(m) m.親部署Id01, Model.親部署コード一覧01, optionlLabel:="部署を選択してください。", idParent:="parent-section01", clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
                @Html.ComponentDropDownListFor(Function(m) m.親部署Id02, Model.親部署コード一覧02, optionlLabel:="部署を選択してください。", idParent:="parent-section02", clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
                @Html.ComponentDropDownListFor(Function(m) m.所属長SEQ1, Model.所属長一覧, optionlLabel:="所属長1(評価者1)を選択してください。", clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
                @Html.ComponentDropDownListFor(Function(m) m.所属長SEQ2, Model.所属長一覧, optionlLabel:="所属長2(評価者2)を選択してください。", clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100")
            </text>
        End Using

        @Using Html.CustomBeginForm("DeleteSection", "CorpRole", id:="delete-form")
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
    <script src="~/Scripts/page/corp-role/section-detail.js" charset="UTF-8"></script>
End Section
