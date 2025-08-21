@ModelType MasterCompetenciesViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Master")

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-page-white pad">
        <section class="l-contents-wrapp">

            <div class="flex-center l-buttons-wrapp">
                @Url.Button("新規登録", "CreateCompetencyDetail", "Master", clazz:="btn-default red")
            </div>

            <div class="">
                @If Model.コンピテンシー一覧.Count = 0 Then
                    @<div style="text-align: center">
                        コンピテンシーが存在しません。
                    </div>
                Else
                    @<table class="t-competency-list">
                        <thead>
                            <tr>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).Code)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).コンピテンシー項目名)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.コンピテンシー一覧(0).コンピテンシー定義)</th>
                                <th>理想的な行動1</th>
                                <th>理想的な行動2</th>
                                <th>理想的な行動3</th>
                                <th>理想的な行動4</th>
                                <th>理想的な行動5</th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            @For Each item In Model.コンピテンシー一覧
                                @<tr>
                                    <td Class="">@item.Code</td>
                                    <td Class="">@item.コンピテンシー項目名</td>
                                    <td Class="">@item.コンピテンシー定義</td>
                                    <td Class="">@item.理想的な行動1</td>
                                    <td Class="">@item.理想的な行動2</td>
                                    <td Class="">@item.理想的な行動3</td>
                                    <td Class="">@item.理想的な行動4</td>
                                    <td Class="">@item.理想的な行動5</td>
                                    <td Class="">
                                        <div Class="btn-black">
                                            @Html.CustomActionLink("詳細", "CompetencyDetail", New With {.id = item.Id})
                                        </div>
                                    </td>
                                </tr>
                            Next
                        </tbody>
                    </table>
                End If
            </div>
        </section>
    </div>
</div><!-- /l-page-wrapp -->

