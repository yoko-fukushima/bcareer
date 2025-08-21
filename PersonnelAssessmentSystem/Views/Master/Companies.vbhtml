@ModelType CompaniesViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Master")

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-page-white pad">
        
        @Html.AntiForgeryToken()

        <div class="flex-center l-buttons-wrapp">
            @Url.Button("新規会社登録", "RegistEmail", "Account", clazz:="btn-default red")
        </div>

        <section style="margin:auto; margin-bottom: 50px; width: 90%;">
            <div class="">
                @If Model.会社一覧.Count = 0 Then
                    @<div style="text-align: center">
                        会社が存在しません。
                    </div>
                Else
                    @<table class="">
                        <thead>
                            <tr>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).会社名称)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).代表者職名)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).住所)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).電話番号)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).契約プラン)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).登録人数)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).備考1)</th>
                                <th>@Html.CustomNormalLabelFor(Function(model) model.会社一覧(0).備考2)</th>
                                <th></th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            @For Each item In Model.会社一覧
                                @<tr>
                                    <td Class="t-name">
                                        <input type="hidden" class="company-id" value=@item.corpSEQ />
                                        @item.会社名称
                                    </td>
                                    <td Class="">@item.代表者職名</td>
                                    <td Class="">@item.住所</td>
                                    <td Class="">@item.電話番号</td>
                                    <td Class="">
                                        @ChargingPlanService.GetChargingPlanName(item.契約プラン)
                                    </td>
                                    <td Class="">
                                        @If item.登録人数 Is Nothing Then
                                            @<text>0</text>
                                        Else
                                            @item.登録人数
                                        End If
                                    </td>
                                    <td Class="">
                                        @Html.CustomTextAreaFor(Function(m) item.備考1, clazz:="note1 w100")
                                    </td>
                                    <td Class="">
                                        @Html.CustomTextAreaFor(Function(m) item.備考2, clazz:="note2 w100")
                                    </td>
                                    <td class="">
                                        <button type='button' class='btn btn-default save-button'>保存</button>
                                    </td>
                                    <td Class="">
                                        <div class="btn-black">
                                            @Html.CustomActionLink("詳細", "CompanyDetail", New With {.corpSEQ = item.corpSEQ})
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

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/master/companies.js" charset="UTF-8"></script>
End Section


@section css
    <style type="text/css">
        table {
            width: 100%;
            border: 2px solid black;
        }

        th, td {
            border: 1px solid #6f6f6f;
        }

        th {
            text-align: center;
            border-bottom: 2px solid black;
            background-color: #e4e4e4;
        }

        td {
            background-color: white;
        }

            td:nth-child(6) {
                text-align: center;
            }

            td:nth-child(9) {
                text-align: center;
            }
    </style>
End Section
