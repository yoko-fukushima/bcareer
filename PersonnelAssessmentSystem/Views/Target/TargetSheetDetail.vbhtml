@ModelType TargetViewModel

<div class="l-page-wrapp">

    @Html.Partial("Headers/_SelfProgressManagement")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @*@Html.Partial("_MessagePartial")*@

            <h6 class="l-page-subttl">
                <img src="/img/svg/flag-2822_10318957-0d35-4228-87ad-39528322ca83.svg" />目標管理シート
            </h6>

            @Using Html.CustomBeginForm("Target", "Target", id:="save-target-form")

                @Html.AntiForgeryToken()

                @<text>
                    @Html.HiddenFor(Function(m) m.TargetId)
                    @Html.HiddenFor(Function(m) m.年度評価個人設定Id)
                    @Html.HiddenFor(Function(m) m.Half)

                    <div class="l-slimtable-wrapp">
                        <table class="target-self">
                            <tr>
                                <th colspan="6" class="t-grey fs-midlarge">追加目標設定</th>
                            </tr>
                            <tr>
                                <th>役割・所属機能</th>
                                <th>具体的目標</th>
                                <th colspan="2">達成基準</th>
                                <th>手段・手法</th>
                                <th>ウエイト</th>
                            </tr>
                            <tr>
                                <td rowspan="@Model.達成度一覧.Count" class="">
                                    @Html.CustomTextAreaFor(Function(m) m.役割, rows:="10", tabindex:=1, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.役割)
                                </td>
                                <td rowspan="@Model.達成度一覧.Count" class="">
                                    @Html.CustomTextAreaFor(Function(m) m.具体的目標, rows:="10", tabindex:=2)
                                    @Html.CustomValidationMessageFor(Function(m) m.具体的目標)
                                </td>
                                <td class="erase-border-right">@Model.達成度一覧(0).名前</td>
                                <td class="form-inline erase-border-left">
                                    @Html.HiddenFor(Function(m) m.達成度一覧(0).No)
                                    @Html.CustomTextBoxFor(Function(m) m.達成度一覧(0).達成基準, tabindex:=3)
                                    @Html.CustomValidationMessageFor(Function(m) m.達成度一覧(0).達成基準)
                                </td>
                                <td rowspan="@Model.達成度一覧.Count" class="">
                                    @Html.CustomTextAreaFor(Function(m) m.手段_手法, rows:="10", tabindex:=8)
                                    @Html.CustomValidationMessageFor(Function(m) m.手段_手法)
                                </td>
                                <td rowspan="@Model.達成度一覧.Count" class="form-inline">
                                    @Html.CustomTextBoxFor(Function(m) m.ウエイト, clazz:="", tabindex:=9)&ensp;%
                                    <div>
                                        @Html.CustomValidationMessageFor(Function(m) m.ウエイト)
                                    </div>
                                </td>
                            </tr>

                            @For i = 1 To Model.達成度一覧.Count - 1
                                @Code Dim indexI = i End Code
                                @<tr>
                                    <td Class="erase-border-right">@Model.達成度一覧(indexI).名前</td>
                                    <td Class="form-inline erase-border-left">
                                        @Html.HiddenFor(Function(m) m.達成度一覧(indexI).No)
                                        @Html.CustomTextBoxFor(Function(m) m.達成度一覧(indexI).達成基準, tabindex:=4)
                                        @Html.CustomValidationMessageFor(Function(m) m.達成度一覧(indexI).達成基準)
                                    </td>
                                </tr>
                            Next
                        </table>
                    </div>

                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @If Model.TargetId <> 0 Then
                            @Url.ButtonJS("削除する", "", id:="delete-target-button", clazz:="mar-l-20 black-dark", tabindex:=11)
                        End If
                        @Url.ButtonJS("保存する", "", id:="save-target-button", clazz:="mar-l-20 red", tabindex:=10)
                    </div>
                </text>
            End Using

            @Using Html.CustomBeginForm("DeleteTarget", "Target", id:="delete-target-form")
                @Html.AntiForgeryToken()
                @Html.Hidden("i", Model.TargetId)
            End Using
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/target/target-sheet-detail.js" charset="UTF-8"></script>
End Section

