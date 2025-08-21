@ModelType ReviewerPageViewModel
@Code
    ViewBag.ReviewTagActive = Model.Type
    ViewBag.ReviewTagYear = Model.Year
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_BossProgressReview")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        @Html.Partial("Reviewer/_ReviewerTabPartial")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <div class="l-year">
                @Using Html.CustomBeginForm("Reviewer", "Reviewer", method:=FormMethod.Get, id:="change-year-form")
                    @Html.HiddenFor(Function(m) m.Type)
                    @<div class="flex-center">
                        @Html.CustomDropDownListFor(Function(m) m.Year, Model.年度一覧, optionlLabel:="-")
                        @Url.ButtonJS("検索", "", id:="change-year-button")
                    </div>
                End Using
            </div>

            @If ViewBag.ReviewTagActive = "cmp" Or ViewBag.ReviewTagActive = "tgt" Then
                @<div Class="flex-center">
                    @Html.CustomDropDownListFor(Function(m) Model.Status, Model.StatusCollection, optionlLabel:="")

                    @Url.ButtonJS("一括チェック", "", id:="change-status-button", clazz:="mar-l-10")

                    @Url.ButtonJS("プリントアウト", "", id:="pdf-export-button", clazz:="black-dark mar-l-20 btn-solid")
                </div>           
            End If
            @code
                Dim addClass = If(ViewBag.ReviewTagActive = "cmp" Or ViewBag.ReviewTagActive = "tgt", "custom", "")
            End Code
            <div class="l-xslimtable-wrapp">
                <div class="content-print">
                    <table class="otherstable_4 @addClass">
                        <thead>
                            <tr>
                                @if ViewBag.ReviewTagActive = "cmp" Or ViewBag.ReviewTagActive = "tgt" Then
                                    @<th> <input type="checkbox" id="select-all"></th>
                                End If
                                <th colspan="4">@(Model.Year)年度<br />@(Model.Title)</th>
                            </tr>
                        </thead>

                        @For i As Integer = 0 To Model.評価一覧.Count - 1
                            @Code
                                Dim item = Model.評価一覧(i)
                                Dim isCheckboxEnabled As Boolean = (New List(Of String) From {"評価開始", "評価する", "評価確認"}).Contains(item.進捗)
                            End Code

                            @<tr class="@If i Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                @if (ViewBag.ReviewTagActive = "cmp" Or ViewBag.ReviewTagActive = "tgt") AndAlso isCheckboxEnabled Then
                                    @<td>
                                        <input type="checkbox" class="@item.進捗" id="@item.進捗">
                                    </td>
                                ElseIf (ViewBag.ReviewTagActive = "cmp" Or ViewBag.ReviewTagActive = "tgt") AndAlso Not isCheckboxEnabled Then
                                    @<td>
                                        <input type="checkbox" class="@item.進捗" id="@item.進捗" disabled>
                                    </td>
                                End If
                                <td>@(i + 1)</td>
                                <td>@item.社員名</td>
                                <td>@item.評価シート名</td>
                                <td>
                                    @If item.ボタン表示 Then
                                        @Url.Button(item.進捗, item.アクション, item.コントローラ, options:=item.パラメータ, clazz:=item.ボタンクラス)
                                    Else
                                        @item.進捗
                                    End If
                                    @Html.HiddenFor(Function(m) Model.評価一覧(i).パラメータ)
                                </td>
                            </tr>
                        Next
                    </table>
                </div>
            </div>

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section><!-- /l-contents-wrapp -->
    </div><!-- /l-page_white -->
</div><!-- /l-page-wrapp -->
@section Scripts
    <script src="~/Scripts/page/reviewer/reviewer-sheet.js" charset="UTF-8"></script>
End Section
<style>
    .btn-solid::before {
        top: 6px !important;
    }
    .btn-solid {
        padding-left: 34px;
    }
</style>