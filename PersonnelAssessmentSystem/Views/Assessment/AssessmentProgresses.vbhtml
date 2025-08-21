@ModelType AssessmentProgressesViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Assessment")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">進捗管理</h6>

    @If Model Is Nothing Then
        @<section class="l-contents-wrapp">
            <div Class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section>
    Else
        @Html.Partial("_AssessmentProgresses")
    End If
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/assessment/assessment-progresses.js" charset="UTF-8"></script>
End Section

