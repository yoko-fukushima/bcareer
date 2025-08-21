@ModelType CompetencySheetViewModel
@Code
    ViewBag.IsWideScreen = True
End Code
<div id="content-to-print">
    <div class="content-print">
        <div class="l-page-white">
            <section class="l-slimtable-wrapp">
                <h1 class="t-midashi">
                    @(Model.ParamPrint0)さんの@(Model.ParamPrint1)シート
                </h1>
                <input type="hidden" id="print-title" value="{@Model.ParamPrint0}_{@Model.ParamPrint1}" />
            </section>
            <section class="l-contents-wrapp_wide">
                <div class="l-xlargetable-wrapp">
                    <table class="comp-review">
                        <!-- ヘッダー -->
                        @Html.Partial("_CompetencySheetHeader", Model)

                        <!-- ボディー -->
                        @Html.Partial("_CompetencySheetBody", Model)
                    </table>
                </div>

                @if Model.Status >= G.COMPETENCY_STATUS_05_CHECK Then
                    @Html.Partial("_CompetencySheetCommentTableSelf", Model)
                End If

                @if Model.Status >= G.COMPETENCY_STATUS_06_CHECK_END Then
                    @Html.Partial("_CompetencySheetCommentTableBoss", Model)
                End If

                @if Model.差戻中 Then
                    @Html.Partial("_CompetencySheetCommentTableRemand", Model)
                End If
            </section>
        </div>
    </div>
</div>
@section Scripts
<script>
    document.addEventListener("DOMContentLoaded", function () {
        document.title = '@Model.ParamPrint0' + "_" + '@Model.ParamPrint1';
        window.print();
    });
</script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/print.css">




