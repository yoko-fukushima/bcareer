﻿@ModelType CorpCompetenciesViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.CorpTagActive = 1
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CompetencySetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">コンピテンシーデータベース設定</h6>

    @Html.Partial("Corp/_CorpSettingFormTabPartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("Competencies", "CorpCompetency", method:=FormMethod.Get, id:="change-year-form")
            @<div class="flex-center">
                @Html.CustomDropDownListFor(Function(m) m.YearEvaluationCount, Model.年度回数一覧, optionlLabel:=Nothing, clazz:="")
                @Url.ButtonJS("検索", "", id:="change-year-button", clazz:="btn-default")
            </div>
        End Using

        <div class="flex-center">
            @Url.Button("新規登録", "CreateCompetencyDetail", "CorpCompetency", clazz:="btn-default red", options:=New With {.year = Model.Year, .evaluationCount = Model.EvaluationCount})
        </div>

        <div Class="l-midashi wide">
            @If (Model.Year <> 0) Then
                @<p Class="">@(Model.Year)年度</p>
            Else
                @<p>テンプレートの設定</p>
            End If
        </div>

        <div class="">
            <table class="t-competency-list">
                <thead>
                    <tr>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).code)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).コンピテンシー項目名)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).コンピテンシー定義)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).理想的な行動1)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).理想的な行動2)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).理想的な行動3)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).理想的な行動4)</th>
                        <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).理想的な行動5)</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    @For Each item In Model.コンピテンシー一覧
                        @<tr>
                            <td class="">@item.code</td>
                            <td class="">@item.コンピテンシー項目名</td>
                            <td class="">@item.コンピテンシー定義</td>
                            <td class="" style="@(If(String.IsNullOrWhiteSpace(item.理想的な行動1), "background-color: lightgray;", ""))">@item.理想的な行動1</td>
                            <td class="" style="@(If(String.IsNullOrWhiteSpace(item.理想的な行動2), "background-color: lightgray;", ""))">@item.理想的な行動2</td>
                            <td class="" style="@(If(String.IsNullOrWhiteSpace(item.理想的な行動3), "background-color: lightgray;", ""))">@item.理想的な行動3</td>
                            <td class="" style="@(If(String.IsNullOrWhiteSpace(item.理想的な行動4), "background-color: lightgray;", ""))">@item.理想的な行動4</td>
                            <td class="" style="@(If(String.IsNullOrWhiteSpace(item.理想的な行動5), "background-color: lightgray;", ""))">@item.理想的な行動5</td>
                            <td class="">
                                <div class="btn-black">
                                    @Html.CustomActionLink("詳細", "CompetencyDetail", New With {.id = item.Id})
                                </div>
                            </td>
                        </tr>
                    Next
                </tbody>
            </table>
        </div>

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>
    </section>
</div><!-- /l-page-wrapp -->