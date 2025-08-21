@ModelType EmployeeCurrentAssessmentViewModel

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

            <h6 class="l-page-subttl">評価を選択</h6>

                @Using Html.CustomBeginForm("CurrentAssessment", "EmployeeProfile")

                    @Html.AntiForgeryToken()

                    @<text>
                        @Html.HiddenFor(Function(m) m.UserSEQ)
                        @Html.ComponentDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazzInputWrapp:="half", clazzLabel:="half")

                        <div class="flex-center l-buttons-wrapp">
                            @Url.ButtonReturn()
                            @MyFormHelper.CustomSubmit("保存する", clazz:="red mar-l-20")
                        </div>
                    </text>
                End Using
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section

