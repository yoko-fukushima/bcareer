@ModelType ImportImageViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-orange">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/id-card-2781_b30511ed-f92a-442a-bbcc-e1a5dcfd0aaf.svg" />アカウント設定</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white">
        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <h6 class="l-page-subttl">写真を設定</h6>

            <div class="l-accoutprofile">

                @Using Html.CustomBeginForm("ImportImage", "EmployeeProfile", enctype:="multipart/form-data")

                    @Html.AntiForgeryToken()

                    @<text>
                        <div id="profile-image" class="flex-center">
                            <img width="100" height="100" src="@Url.Action("Image", "EmployeeProfile", New With {.userSEQ = Model.userSEQ})" onerror="this.src='/img/noimage.png'" />
                        </div>

                        <div class="flex-center" style="margin-bottom: 40px;">
                            @Html.TextBoxFor(Function(m) m.file, New With {.type = "file"})
                            <div id="upload-button">
                                @Html.CustomValidationMessageFor(Function(m) m.file)
                            </div>
                        </div>

                        <div class="flex-center">
                            @MyFormHelper.CustomSubmit("アップロード", clazz:="red")
                        </div>
                    </text>
                End Using
            </div>

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section
