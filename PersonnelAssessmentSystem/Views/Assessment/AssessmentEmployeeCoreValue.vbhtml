@ModelType AssessmentEmployeeCoreValuesViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Assessment")

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">社員総合評価コアバリュー評価者</h6>
    </section>

    <div class="flex-center">
        <h4>@(Model.キャリアパスタイトル) @(Model.評価対象者名)</h4>
    </div>

    <section class="l-contents-wrapp">
        @Using Html.CustomBeginForm("AssessmentEmployeeCoreValue", "Assessment")

            @Html.AntiForgeryToken()

            @<text>
                @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)

                <div class="l-xlargetable-wrapp">
                    <table class="t-annual-evaluatin-core-value-list">
                        <thead>
                            <tr>
                                <th><input type="checkbox" id="select-all"></th>
                                <th class="">部署</th>
                                <th class="">氏名</th>
                            </tr>
                        </thead>
                        <tbody>
                            @For i As Integer = 0 To Model.評価者一覧.Count - 1
                                @Code Dim indexI = i End Code
                                @<tr class="@If i Mod 2 <> 0 Then @<text>t-grey</text> End If">
                                    <td>
                                        @Html.CustomCheckBoxFor(Function(m) Model.評価者一覧(indexI).評価フラグ, clazz:="evaluator-check")
                                        @Html.HiddenFor(Function(m) Model.評価者一覧(indexI).評価者SEQ)
                                    </td>
                                    <td>@(Model.評価者一覧(indexI).部署)</td>
                                    <td>@(Model.評価者一覧(indexI).氏名)</td>
                                </tr>
                            Next
                        </tbody>
                    </table>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @MyFormHelper.CustomSubmit(value:="保存", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/assessment/assessment-employee-core-value.js" charset="UTF-8"></script>
End Section
