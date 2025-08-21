@ModelType MasterCompetencyViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Master")

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-page-white pad">

        <section class="l-contents-wrapp">

            @Using Html.CustomBeginForm("CompetencyDetail", "Master")

                @Html.AntiForgeryToken()

                @<text>
                    @Html.HiddenFor(Function(m) m.code)
                    @Html.ComponentTextBoxFor(Function(m) m.コンピテンシー項目名, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half")
                    @Html.ComponentTextAreaFor(Function(m) m.コンピテンシー定義, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")

                    @Html.ComponentTextAreaFor(Function(m) m.理想的な行動1, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                    @Html.ComponentTextAreaFor(Function(m) m.理想的な行動2, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                    @Html.ComponentTextAreaFor(Function(m) m.理想的な行動3, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                    @Html.ComponentTextAreaFor(Function(m) m.理想的な行動4, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                    @Html.ComponentTextAreaFor(Function(m) m.理想的な行動5, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")

                    <div class="flex-center l-buttons-wrapp">
                        @Url.Button("戻る", "Competencies", "Master", clazz:="btn-default")
                        @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                        @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using
        </section>
    </div>
</div>

<!-- Form -->
@Using Html.CustomBeginForm("DeleteCompetencyDetail", "Master", id:="delete-form")
    @Html.AntiForgeryToken()
    @Html.Hidden("id", Model.Id)
End Using

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/master/competency-detail.js" charset="UTF-8"></script>
End Section
