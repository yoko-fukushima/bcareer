@ModelType BonusPageViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">賞与の設定</h6>
    </section>

    @Using Html.CustomBeginForm("Bonus", "Payment", id:="save-form")

        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.Bonus.Id)
        @Html.HiddenFor(Function(m) m.Bonus.CareerPathId)
        @Html.HiddenFor(Function(m) m.Bonus.ステージ数, New With {.id = "stage-num"})
        @Html.HiddenFor(Function(m) m.Bonus.グレード一覧.Count, New With {.id = "grade-num"})

        @<text>
            <section>
                <div class="flex-center">
                    @Html.CustomNormalLabelFor(Function(m) m.Bonus.賞与体系名)&ensp;
                    @Html.CustomTextBoxFor(Function(m) m.Bonus.賞与体系名)
                </div>
            </section>

            <section class="l-contents-wrapp">
                <div class="l-largetable-wrapp">
                    <table class="t-paymentsalary t-redframe">
                        <thead>
                            <tr>
                                <th>
                                    Stage
                                </th>
                                @For Each stage In Model.Bonus.ステージ一覧
                                    @<th>
                                        @(stage.ステージタイトル)
                                    </th>
                                Next
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td class="width-120px">A評価賞与金額</td>

                                @Code Dim indexI = 0 End Code
                                @For indexI = 0 To Model.Bonus.ステージ数 - 1
                                    @<td>
                                        @Html.HiddenFor(Function(m) m.Bonus.ステージ一覧(indexI).ステージコード)
                                        @Html.Hidden(String.Format("sName{0}", Model.Bonus.ステージ一覧(indexI).ステージコード), Model.Bonus.ステージ一覧(indexI).ステージタイトル)
                                        @Html.CustomTextBoxFor(Function(m) m.Bonus.ステージ一覧(indexI).賞与金額基準, clazz:="delimiter-yen", id:=String.Format("b{0}", indexI + 1))
                                        @Html.CustomValidationMessageFor(Function(m) m.Bonus.ステージ一覧(indexI).賞与金額基準)
                                    </td>
                                Next
                            </tr>
                        </tbody>
                    </table>
                </div>
                <div class="text-center table-responsive">
                    <table class="t-paymentsalary t-redframe">
                        <thead>
                            <tr>
                                <th class="">係数</th>
                                @For indexI = 0 To Model.Bonus.グレード一覧.Count - 1
                                    @<th>
                                        @Model.Bonus.グレード一覧(indexI)
                                        @Html.Hidden(String.Format("gName{0}", indexI + 1), Model.Bonus.グレード一覧(indexI))
                                    </th>
                                Next
                            </tr>
                        </thead>
                        <tbody>
                            @For indexI = 0 To Model.Bonus.ステージ数 - 1
                                @<tr>
                                    <td>@Model.Bonus.ステージ一覧(indexI).ステージタイトル</td>
                                    @Code Dim indexJ = 0 End Code
                                    @For indexJ = 0 To Model.Bonus.ステージ一覧(indexI).グレード一覧.Count - 1
                                        @<td>
                                            @Html.HiddenFor(Function(m) m.Bonus.ステージ一覧(indexI).グレード一覧(indexJ).グレードNo)
                                            @Html.CustomTextBoxFor(Function(m) m.Bonus.ステージ一覧(indexI).グレード一覧(indexJ).係数, id:=String.Format("c{0}-{1}", indexI + 1, indexJ + 1), clazz:="w100")
                                            @Html.CustomValidationMessageFor(Function(m) m.Bonus.ステージ一覧(indexI).グレード一覧(indexJ).係数)
                                        </td>
                                    Next
                                </tr>
                            Next
                        </tbody>
                    </table>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonNoAction("更新", id:="update-table")
                </div>

                <!-- Bonus Table -->
                <div class="l-largetable-wrapp mar-t-70">
                    <table class="t-paymentsalary" id="bonus-table"></table>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @If Model.Bonus.Id <> 0 Then
                        @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                    End If
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </section>
        </text>
    End Using

    <!-- Form -->
    @Using Html.CustomBeginForm("DeleteBonus", "Payment", id:="delete-form")
        @Html.AntiForgeryToken()
        @Html.Hidden("id", Model.Bonus.Id)
    End Using

</div>

<link rel="stylesheet" type="text/css" href="~/Content/bonus.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/bonus.js" charset="UTF-8"></script>
End Section
