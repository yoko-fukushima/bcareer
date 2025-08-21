@ModelType SimulationPageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-year">
        @Using Html.CustomBeginForm("IncomeSimulation", "Payment", method:=FormMethod.Get)
            @<div class="flex-center">
                @Html.CustomDropDownListFor(Function(m) m.SimulationId, Model.シミュレーション一覧, optionlLabel:=Nothing, clazz:="")
                @Url.ButtonJS("検索", "")
            </div>
        End Using
    </div>

    <section>
        <h6 class="l-page-subttl">
            @(Model.タイトル)
            @Html.ValidationSummary(False)
        </h6>
    </section>

    <div class="l-income-simulation-input-wrapp">
        @Using Html.CustomBeginForm("IncomeSimulationDetail", "Payment", id:="save-form")
            @Html.HiddenFor(Function(m) m.Sim.Id)
            @Html.HiddenFor(Function(m) m.Sim.CareerPathId)

            @<div class="flex-center payroll-name">
                @Html.CustomNormalLabelFor(Function(m) m.Sim.シミュレーション名)
                @Html.CustomTextBoxFor(Function(m) m.Sim.シミュレーション名)
            </div>

            @<div style="text-align: center; font-size: 1.2em; font-weight: bold; padding: 10px"> 賞与設定</div>
            @<div class="l-income-simulation-input-top-wrapp">
                <div Class="l-income-simulation-input-top">
                    <Label>支払方法</Label>
                    <div>
                        @Html.CustomRadioButtonFor(Function(m) m.Sim.BonusPaymentType, G.BONUS_TYPE_TABLE, clazz:="bonus-type", id:="bonus-type-table")
                        <Label for="bonus-type-table">賞与テーブルを使う</Label>
                    </div>
                    <div>
                        @Html.CustomRadioButtonFor(Function(m) m.Sim.BonusPaymentType, G.BONUS_TYPE_MONTH, clazz:="bonus-type", id:="bonus-type-month")
                        <Label for="bonus-type-month">基本給×月数にする</Label>
                    </div>
                </div>
                <div id="number-bonus-type-month" class="l-income-simulation-input-top">
                    <Label>支払月数</Label>
                    @Html.CustomTextBoxFor(Function(m) m.Sim.BonusPaymentMonth, clazz:="half")
                    @Html.CustomValidationMessageFor(Function(m) m.Sim.BonusPaymentMonth)
                </div>
                <div id="grade-bonus-type-table" Class="l-income-simulation-input-top">
                    <div>
                        <label>上期評価</label>
                        @Html.CustomDropDownListFor(Function(m) m.Sim.FirstRankCode, Model.評価一覧, clazz:="mar-b-20")
                        @Html.CustomValidationMessageFor(Function(m) m.Sim.FirstRankCode)
                    </div>
                    <div>
                        <label>下期評価</label>
                        @Html.CustomDropDownListFor(Function(m) m.Sim.SecondRankCode, Model.評価一覧, clazz:="mar-b-20")
                        @Html.CustomValidationMessageFor(Function(m) m.Sim.SecondRankCode)
                    </div>
                </div>
            </div>

            @<hr />

            @<section class="l-income-simulation-input-bottom-wrapp">
                @For i As Integer = 0 To Model.Sim.ステージ一覧.Count - 1
                    @Code
                        Dim indexI = i
                        Dim checkboxIdName = "use-dynamic-allowance-" + indexI.ToString
                        Dim displayStyle As String = If(Model.Sim.ステージ一覧(indexI).SalaryFormatHourly, "", "display: none;")
                        Dim hourTextboxClass = "hour-textbox-class-" + indexI.ToString
                    End Code

                    @Html.HiddenFor(Function(m) m.Sim.ステージ一覧(indexI).StageCode)
                    @Html.HiddenFor(Function(m) m.Sim.ステージ一覧(indexI).SalaryFormatHourly)

                    @<div class="l-income-simulation-input-bottom">
                        <div class="title">
                            @Model.Sim.ステージ一覧(indexI).StageTitle
                        </div>

                        <div class="guard">
                            <label>基本給</label>
                            <select class="form-control ex-form-drop-down-list basic-salary-dropdown" id="@String.Format("Sim_ステージ一覧_{0}_SalaryId", indexI)" name="@String.Format("Sim.ステージ一覧[{0}].SalaryId", indexI)">
                                <option value>選択してください。</option>
                                @For Each item As BasicSalaryViewModel In Model.給与一覧
                                    If item.Value = Model.Sim.ステージ一覧(indexI).SalaryId Then
                                        @<option value="@item.Value" data-isSalaryFormatHourly="@item.IsSalaryFormatHourly" selected>@item.Text</option>
                                    Else
                                        @<option value="@item.Value" data-isSalaryFormatHourly="@item.IsSalaryFormatHourly">@item.Text</option>
                                    End If
                                Next
                            </select>
                        </div>

                        <div class="guard @hourTextboxClass" style="@displayStyle">
                            <label>所定労働時間</label>
                            <div class="input-group">
                                @Html.CustomTextBoxFor(Function(m) m.Sim.ステージ一覧(indexI).SalaryPerHour, clazz:="format-salary")
                                <span class="text-year">時間 / 日</span>
                            </div>
                        </div>

                        <div class="guard @hourTextboxClass" style="@displayStyle">
                            <label>労働日数</label>
                            <div class="input-group">
                                @Html.CustomTextBoxFor(Function(m) m.Sim.ステージ一覧(indexI).WorkingDays, clazz:="format-salary")
                                <span class="text-year">日 / 年</span>
                            </div>
                        </div>

                        <div class="guard">
                            <label>賞与</label>
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).Bonus1Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Sim.ステージ一覧(indexI).Bonus1Id), clazz:="bonus-dropdown")
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).Bonus2Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Sim.ステージ一覧(indexI).Bonus2Id), clazz:="bonus-dropdown")
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).Bonus3Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Sim.ステージ一覧(indexI).Bonus3Id), clazz:="bonus-dropdown")
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).Bonus4Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Sim.ステージ一覧(indexI).Bonus4Id), clazz:="bonus-dropdown")
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).Bonus5Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Sim.ステージ一覧(indexI).Bonus5Id), clazz:="bonus-dropdown")
                        </div>

                        <div class="guard">
                            <label for="@(checkboxIdName)">連動手当を利用する</label>
                            @Html.CustomCheckBoxFor(Function(m) m.Sim.ステージ一覧(indexI).ApplyDynamic, id:=checkboxIdName)
                        </div>

                        <div class="guard">
                            <label>連動手当</label>
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).DynamicId, FormatUtil.ConvertList(Model.業績連動手当一覧, Model.Sim.ステージ一覧(indexI).DynamicId))
                        </div>

                        <div class="guard">
                            <label>固定手当</label>
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).StaticId1, FormatUtil.ConvertList(Model.固定手当一覧, Model.Sim.ステージ一覧(indexI).StaticId1))
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).StaticId2, FormatUtil.ConvertList(Model.固定手当一覧, Model.Sim.ステージ一覧(indexI).StaticId2))
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).StaticId3, FormatUtil.ConvertList(Model.固定手当一覧, Model.Sim.ステージ一覧(indexI).StaticId3))
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).StaticId4, FormatUtil.ConvertList(Model.固定手当一覧, Model.Sim.ステージ一覧(indexI).StaticId4))
                            @Html.CustomDropDownListFor(Function(m) m.Sim.ステージ一覧(indexI).StaticId5, FormatUtil.ConvertList(Model.固定手当一覧, Model.Sim.ステージ一覧(indexI).StaticId5))
                        </div>
                    </div>
                Next
            </section>

            @<div Class="flex-center l-buttons-wrapp">
                @Url.ButtonJS("更新", "", id:="save-button", clazz:="black")
            </div>
        End Using
    </div>

    <section>
        <div class="l-t-income-simulation-wrapp">
            @If Model.Sim.ランクステージ一覧(0).ステージ.Count <> 0 Then
                @Html.Partial("Incomesimulation/_IncomeSimulationIncomeYearly")
                @If Model.Sim.BonusPaymentType = G.BONUS_TYPE_TABLE Then
                    @Html.Partial("Incomesimulation/_IncomeSimulationBonus")
                Else
                    @Html.Partial("Incomesimulation/_IncomeSimulationBonusMonthBase")
                End If
                @Html.Partial("Incomesimulation/_IncomeSimulationIncomeMonthly")
                @Html.Partial("Incomesimulation/_IncomeSimulationStaticAllowance")
                @Html.Partial("Incomesimulation/_IncomeSimulationDynamicAllowance")
                @Html.Partial("Incomesimulation/_IncomeSimulationSalary")
            Else
                @<div style="text-align:center; padding: 20px;">ステージ数を設定すると表示されます。</div>
            End If

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>

            <div Class="flex-center l-buttons-wrapp">
                @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="black-dark")
            </div>
        </div>
    </section>
</div><!-- /l-page-wrapp -->
<!-- Form -->
@Using Html.CustomBeginForm("DeleteIncomeSimulation", "Payment", id:="delete-form")
    @Html.AntiForgeryToken()
    @Html.Hidden("id", Model.Sim.Id)
End Using

<link rel="stylesheet" type="text/css" href="~/Content/income-simulation.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/income-simulation.js" charset="UTF-8"></script>
End Section
