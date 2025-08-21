@ModelType AssessmentImportCSVViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.AssessmentTagActive = 3
    ViewBag.CareerPathId = Model.CareerPathId
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Assessment")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">CSVインポート</h6>

    @Html.Partial("_AssessmentTab")

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("AssessmentImportCSV", "Assessment", enctype:="multipart/form-data")

            @Html.AntiForgeryToken()

            @<text>
                <div class="flex-center">
                    @Html.CustomDropDownListFor(Function(m) m.期, Model.上期下期, optionlLabel:=Nothing)
                    にインポートする
                </div>

                @Html.TextBoxFor(Function(m) m.CareerPathId, New With {.type = "hidden"})

                <div class="flex-center">
                    @Html.TextBoxFor(Function(m) m.file, New With {.type = "file"})
                    <div id="upload-button" class="">
                        @Html.CustomValidationMessageFor(Function(m) m.file)
                    </div>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @MyFormHelper.CustomSubmit("アップロード", clazz:="mar-l-20 black-dark")
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/assessment/assessment-import.js" charset="UTF-8"></script>
End Section