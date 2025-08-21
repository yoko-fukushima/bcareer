@ModelType SalaryPageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">基本給の設定</h6>
    </section>

    @Using Html.CustomBeginForm("Salary", "Payment", id:="save-form")

        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.Salary.Id)
        @Html.HiddenFor(Function(m) m.Salary.CareerPathId)
        @Html.HiddenFor(Function(m) m.Salary.ステージ数, New With {.id = "stage-num"})
        @Html.HiddenFor(Function(m) m.Salary.rankMaxCount, New With {.id = "rank-max-count"})
        @Html.HiddenFor(Function(m) m.Salary.上がり幅, New With {.id = "increase-percentage-value"})

        @<text>
            <section>
                <div class="flex-center">
                    @Html.CustomNormalLabelFor(Function(m) m.Salary.給与体系名)&ensp;
                    @Html.CustomTextBoxFor(Function(m) m.Salary.給与体系名)
                </div>
                <div class="salary-form">
                    <label class="form-label">給与の形式</label>
                    <div class="radio-group" id="radio-group_item">
                        <div class="radio-item">
                            @Html.CustomRadioButtonFor(Function(m) m.Salary.給与の形式, G.MONTHLY_WAGE, id:="monthly-wage", clazz:="half")
                            <label for="monthly-wage">月給</label>
                        </div>
                        <div class="radio-item">
                            @Html.CustomRadioButtonFor(Function(m) m.Salary.給与の形式, G.HOURLY_WAGE, id:="hourly-wage", clazz:="half")
                            <label for="hourly-wage">時給</label>
                        </div>
                    </div>
                </div>
                <div class="salary-form increase-2">
                    <label class="form-label-increase">上がり幅</label>
                    <div class="radio-group-increase" id="radio-group_item">
                        <div class="radio-item">
                            @Html.CustomRadioButtonFor(Function(m) m.Salary.上がり幅, G.FIXED_BONUS, id:="fixed-bonus", clazz:="half")
                            <label for="fixed-bonus">金額を指定して設定</label>
                        </div>
                        <div class="radio-item">
                            @Html.CustomRadioButtonFor(Function(m) m.Salary.上がり幅, G.PERCENTAGE_BONUS, id:="percentage-bonus", clazz:="half")
                            <label for="percentage-bonus">％で設定</label>
                        </div>
                    </div>
                </div>

                <div class="flex-center" id="maxRankDropDown">
                    @Html.ComponentDropDownListFor(Function(m) m.Salary.rankMaxCount, FormatUtil.ConvertList(Model.ListNumberOfRank, Model.Salary.rankMaxCount), clazzLabel:="half", id:="numOfRank", label:="ランク数を指定", optionlLabel:= Nothing)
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
                                @For Each stage In Model.Salary.ステージ一覧
                                    @<th>
                                        @Html.Hidden(String.Format("sName{0}", stage.ステージコード), stage.ステージタイトル)
                                        @(stage.ステージタイトル)
                                    </th>
                                Next
                            </tr>

                        </thead>
                        <tbody>
                            <tr>
                                <td class="">上がり幅</td>
                                @Code Dim indexI = 0 End Code
                                @For indexI = 0 To Model.Salary.ステージ一覧.Count - 1
                                    @<td>
                                        <div class="percent-setting increase-row">
                                            @Html.CustomTextBoxFor(Function(m) Model.Salary.ステージ一覧(indexI).ピッチ, id:=String.Format("p{0}", indexI + 1), sideText:="%")
                                            @Html.CustomValidationMessageFor(Function(m) Model.Salary.ステージ一覧(indexI).ピッチ)
                                            @Html.HiddenFor(Function(m) Model.Salary.ステージ一覧(indexI).ステージコード)
                                        </div>                                        
                                    </td>
                                Next
                            </tr>
                            <tr>
                                <td class="">ランク1給与</td>
                                @For indexI = 0 To Model.Salary.ステージ一覧.Count - 1
                                    @<td>
                                        @Html.CustomTextBoxFor(Function(m) Model.Salary.ステージ一覧(indexI).ランク, clazz:="delimiter-yen", id:=String.Format("s{0}", indexI + 1))
                                        @Html.CustomValidationMessageFor(Function(m) Model.Salary.ステージ一覧(indexI).ランク)
                                    </td>
                                Next
                            </tr>
                        </tbody>
                    </table>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonNoAction("更新", id:="update-table", clazz:="")
                </div>

                <div class="l-largetable-wrapp mar-t-70">
                    <table class="t-paymentsalary" id="salary-table">
                    </table>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @If Model.Salary.Id <> 0 Then
                        @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                    End If
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </section>
        </text>
    End Using
</div><!-- /l-page-wrapp -->
<!-- Form -->
@Using Html.CustomBeginForm("DeleteSalary", "Payment", id:="delete-form")
    @Html.AntiForgeryToken()
    @Html.Hidden("id", Model.Salary.Id)
End Using

<link rel="stylesheet" type="text/css" href="~/Content/salary-format.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/salary.js" charset="UTF-8"></script>
End Section
