@ModelType CoreValueEvaluatorSheetViewModel
@Code
    ViewBag.EvaluationTagActive = -1
    ViewBag.EvaluationTagYear = Model.year
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_BossCoreValueReview")

    <div Class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        @Html.Partial("Reviewer/_ReviewerTabPartial")

        <section class="l-contents-wrapp">

            @*@Html.Partial("_MessagePartial")*@

            <div class="l-year">
                @Using Html.CustomBeginForm("CoreValueList", "CoreValue", method:=FormMethod.Get, id:="change-year-form")
                    @<div class="flex-center">
                        @Html.CustomDropDownListFor(Function(m) m.year, Model.年度一覧, optionlLabel:="-")
                        @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:="-")
                        @Url.ButtonJS("検索", "", id:="change-year-button")
                    </div>
                    @<div class="l-page-white mar-t-30">
                        <section class="l-contents-wrapp">
                            <table class="t-rank-explain">
                                <thead>
                                    <tr>
                                        <th colspan="2">評価基準</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @For i = Model.コアバリュー.Grades.Count - 1 To 0 Step -1
                                        @<tr>
                                            <td>@Model.コアバリュー.Grades(i).名前</td>
                                            <td>@Model.コアバリュー.Grades(i).定義</td>
                                        </tr>
                                    Next
                                </tbody>
                            </table>
                        </section>
                    </div>
                    @<div class="flex-center">
                        @Html.CustomDropDownListFor(Function(m) Model.Status, Model.StatusOptions, optionlLabel:="-")
                        @Url.ButtonJS("検索", "", id:="change-year-form")
                    </div>
                End Using
            </div>
            @Using Html.CustomBeginForm("CoreValueList", "CoreValue")
                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) Model.Year)
                @Html.HiddenFor(Function(m) Model.CareerPathId)
                @Html.HiddenFor(Function(m) Model.Status)
                @<text>
                    <div class="table-container">
                        <table class="core-self-360">
                            <tr>
                                @code
                                    Dim colSpan = Model.ListCoreValueSheet.Count + 2
                                End Code
                                @If Model.評価者一覧.Count > 0 Then
                                    @<th colspan="@colSpan" class="t-red">@(Model.Year)年度 @(Model.評価者一覧(0).キャリアパス名)コアバリュー</th>
                                End If
                            </tr>
                            <tr>
                                @If Model.ListCoreValueSheet.Count > 0 Then
                                    @<th colspan="2" Class="text-center">コア・バリュー</th>
                                End If
                                @For i As Integer = 0 To Model.ListCoreValueSheet.Count - 1
                                    @Code
                                        Dim indexI = i
                                    End Code
                                    @<th>
                                        @Html.CustomCheckBoxFor(Function(m) Model.評価者一覧(indexI).IsChecked, id:="terms-of-use") @Html.Raw(Model.ListCoreValueSheet(indexI).評価対象者名)
                                    </th>
                                Next
                            </tr>
                            @If Model.ListCoreValueSheet.Count > 0 Then
                                @For i As Integer = 0 To Model.ListCoreValueSheet(0).コアバリュー一覧.Count - 1
                                    @Code
                                        Dim indexCoreVal = i
                                    End Code
                                    @<tr>
                                        <td class="index-core-list">@(indexCoreVal + 1)</td>
                                        <td>@Model.ListCoreValueSheet(0).コアバリュー一覧(indexCoreVal).コアバリュー目標.説明</td>
                                        @For j As Integer = 0 To Model.ListCoreValueSheet.Count - 1
                                            @Code
                                                Dim indexI = j
                                                Dim item As CoreValueEvaluationSheetViewModel = Model.ListCoreValueSheet(indexI)
                                            End Code
                                            @Html.HiddenFor(Function(m) Model.ListCoreValueSheet(indexI).年度評価個人設定Id)
                                            @Html.HiddenFor(Function(m) Model.ListCoreValueSheet(indexI).コアバリュー評価Id)
                                            @Html.HiddenFor(Function(m) Model.ListCoreValueSheet(indexI).Status)
                                            @<td>
                                                @Html.HiddenFor(Function(m) Model.ListCoreValueSheet(indexI).コアバリュー一覧(indexCoreVal).No)
                                                @Html.CustomDropDownListFor(Function(m) m.ListCoreValueSheet(indexI).コアバリュー一覧(indexCoreVal).評価, FormatUtil.ConvertList(Model.ListCoreValueSheet(indexI).グレード一覧, Model.ListCoreValueSheet(indexI).コアバリュー一覧(indexCoreVal).評価), optionlLabel:="-", clazz:="grade")
                                            </td>
                                        Next
                                    </tr>
                                Next
                            End If
                            <tr>
                                @If Model.ListCoreValueSheet.Count > 0 Then
                                    @<td colspan="2" Class="text-center">最終評価</td>
                                End If
                                @For i As Integer = 0 To Model.ListCoreValueSheet.Count - 1
                                    @<td class="t-eva widthauto grade-text-sum">@Model.ListCoreValueSheet(i).評価</td>
                                Next
                            </tr>
                            @Html.Hidden("operation", "save", New With {.id = "operation"})
                        </table>
                    </div>
                </text>
            End Using
            @If Model.評価者一覧.Count > 0 Then
                @<div class="flex-center l-buttons-wrapp">
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 grey-dark")
                        @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="mar-l-20 red")
                    </div>
                </div>
            End If

        </section><!-- /l-contents-wrapp -->
    </div><!-- /l-page_white -->
</div><!-- /l-page-wrapp -->
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/core-value/core-value-list.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="/Content/CoreValueList.css">
