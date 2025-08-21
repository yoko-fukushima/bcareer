@ModelType TargetSheetViewModel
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
                    <table class="target-review">
                        <!-- ヘッダー -->
                        @Html.Partial("_TargetSheetHeader")

                        <!-- データ -->
                        @Html.Partial("_TargetSheetBody")

                        <!-- ウェイト合計 -->
                        @If Model.Status < G.TARGET_STATUS_05_CHECK Then
                            @<tr>
                                <td colspan="5">ウェイト合計</td>
                                <td id="total-weight" class="total-weight">@(Model.ウエイト合計)%</td>
                                <td></td>
                            </tr>
                        End If
                    </table>
                </div>

                @if Model.Status >= G.TARGET_STATUS_05_CHECK Then
                    @Html.Partial("_TargetSheetCommentTableSelf", Model)
                End If

                @if Model.Status >= G.TARGET_STATUS_06_CHECK_END Then
                    @Html.Partial("_TargetSheetCommentTableBoss", Model)
                End If

                @if Model.差戻中 Then
                    @Html.Partial("_TargetSheetCommentTableRemand", Model)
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




