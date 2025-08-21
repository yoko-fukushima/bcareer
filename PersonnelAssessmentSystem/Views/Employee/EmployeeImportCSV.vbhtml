@ModelType EmployeeImportCSVViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.EmployeeTagActive = 3
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Employee")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">CSVインポート</h6>

    @Html.Partial("_EmployeeTabPartial")

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("EmployeeImportCSV", "Employee", enctype:="multipart/form-data")

            @Html.AntiForgeryToken()

            @<text>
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
End Section