@ModelType CoreValueGoalSheetViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CorpTagActive = 2
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CoreValueSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">コアバリュー設定</h6>

    @Html.Partial("Corp/_CorpSettingFormTabPartial")

    <section class="l-contents-wrapp">
        @Using Html.CustomBeginForm("CoreValue", "CorpCoreValue", method:=FormMethod.Get, id:="change-year-form")
            @<div class="flex-center">
                @Html.CustomDropDownListFor(Function(m) m.YearEvaluationCount, Model.年度回数一覧, optionlLabel:="テンプレートの設定", clazz:="")
                @Url.ButtonJS("検索", "", clazz:="btn-default")
            </div>
        End Using

        <div Class="l-midashi">
            @If (Model.YearEvaluationCount <> "0-1") Then
                @<p Class="">@(Model.年度)年度 @(Model.評価回数)回の評価</p>
            Else
                @<p>テンプレートの設定</p>
            End If
        </div>

        <div class="l-xslimtable-wrapp">
            @Using Html.CustomBeginForm("CoreValue", "CorpCoreValue")

                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.Id)

                @<text>
                    <table class="t-careerpath-value">
                        <thead>
                            <tr>
                                <th>No.</th>
                                <th>タイトル</th>
                                <th>内容</th>
                            </tr>
                        </thead>

                        @code
                            Dim indexI
                        End code

                        @For indexI = 0 To Model.コアバリュー目標一覧.Count - 1
                            @Html.HiddenFor(Function(m) m.コアバリュー目標一覧(indexI).コアバリューNo)
                            @Html.ComponentCoreValueSheetFor(Function(m) m.コアバリュー目標一覧(indexI).タイトル, Function(m) m.コアバリュー目標一覧(indexI).説明, String.Format("{0}", Model.コアバリュー目標一覧(indexI).コアバリューNo))
                        Next
                    </table>

                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @MyFormHelper.CustomSubmit(value:="設定する", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using
        </div>
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            modalConfirmation.setInfo("設定しますか？")
            submitAction.setConfirmAndSubmit();
        });
    </script>
End Section