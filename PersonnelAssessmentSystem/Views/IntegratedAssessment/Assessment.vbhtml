@ModelType IntegratedAssessmentPageViewModel

<div class="l-page-wrapp">

    @Html.Partial("Headers/_SelfProgressManagement")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <h6 class="l-page-subttl">@(Model.評価対象者名)さんの個人総合評価シート</h6>

            <div class="l-year">
                @Using Html.CustomBeginForm("Assessment", "IntegratedAssessment", method:=FormMethod.Get)
                    @Html.HiddenFor(Function(m) m.UserSEQ)

                    @<div class="flex-center">
                        @Html.CustomDropDownListFor(Function(m) m.Year, Model.年度一覧, optionlLabel:="-")
                        @Url.ButtonJS("検索", "")
                    </div>
                End Using
            </div>

            @If Model.Is1Phase Then
                @If Model.E1 IsNot Nothing Then
                    @Html.Partial("_Assessment1PhaseEdit")
                End If

            Else
                @If Model.E1 IsNot Nothing Then
                    @Html.Partial("_Assessment2PhaseRead", Model.E1)
                End If

                @If Model.E2 IsNot Nothing Then
                    @Html.Partial("_Assessment2PhaseRead", Model.E2)
                End If

                @Html.Partial("_Assessment2PhaseEdit")
            End If
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/integrated-assessment/assessment.js" charset="UTF-8"></script>
End Section

