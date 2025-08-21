@ModelType EmployeeViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.EmployeeTagActive = 1
    ViewBag.EmployeeIsShowCSVExport = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Employee")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">社員一覧</h6>

    @Html.Partial("_EmployeeTabPartial")

    <section class="l-contents-wrapp">

        <div Class="flex-center">
            @Url.Button("新規登録", "CreateEmployeeSheetDetail", "Employee", clazz:="red mar-r-10")
        </div>

        @Using Html.CustomBeginForm("EmployeeSheet", "Employee", method:=FormMethod.Get)
            @<div Class="flex-center">
                @Html.CustomDropDownListFor(Function(model) model.sort, Model.ソート一覧, clazz:="")
                @MyFormHelper.CustomSubmit("並び替え", clazz:="btn-default")
            </div>
        End Using

        @Using Html.CustomBeginForm("EmployeeSheet", "Employee", id:="employee-sheet-form")

            @Html.AntiForgeryToken()
            @<text>
                <div class="l-middle-wrapp">
                    <table class="t-employeelist">
                        <thead>
                            <tr>
                                <th><input type="checkbox" id="select-all"></th>
                                <th>No.</th>
                                <th>写真</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).社員番号)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).氏名)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).キャリアパス名)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).役職)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).所属部署)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).性別)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).年齢)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).勤務年数)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).メール受信区分)</th>
                                <th>@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).ユーザ登録)</th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            @For i As Integer = 0 To Model.社員一覧.Count - 1
                                @Code
                                    Dim indexI = i
                                    Dim employee As EmployeeListViewModel = Model.社員一覧(i)
                                End Code
                                @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                    <td>
                                        @Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).チェック, clazz:="employee-check")
                                        @Html.HiddenFor(Function(m) Model.社員一覧(indexI).UserSEQ)
                                    </td>
                                    <td>@(i + 1)</td>
                                    <td>
                                        <img width="50" height="50" src="/EmployeeProfile/Image?userSEQ=@employee.UserSEQ" onerror="this.src='/img/noimage.png'" />
                                    </td>
                                    <td>@employee.社員番号</td>
                                    <td>@employee.氏名</td>
                                    <td>@employee.キャリアパス名</td>
                                    <td>@employee.役職</td>
                                    <td>@employee.所属部署</td>
                                    <td>@employee.性別</td>
                                    <td>@employee.年齢</td>
                                    <td>@employee.勤務年数</td>
                                    <td>
                                        @EmployeeService.GetMailReceiveCategory(employee.メール受信区分)
                                        @Html.HiddenFor(Function(m) Model.社員一覧(indexI).メール受信区分)
                                    </td>
                                    <td>
                                        @If employee.ユーザ登録 Then
                                            @<text>登録済</text>
                                        Else
                                            @<text>未登録</text>
                                        End If
                                        @Html.HiddenFor(Function(m) Model.社員一覧(indexI).ユーザ登録)
                                    </td>
                                    <td>
                                        @Url.Button("編集", "EmployeeSheetDetail", "Employee", New With {.userSEQ = employee.UserSEQ})
                                    </td>
                                </tr>
                            Next
                        </tbody>
                    </table>
                </div>
                <input type="hidden" id="operation" name="operation" value="" />
            </text>
        End Using

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>
    </section>
</div><!-- /l-page-wrapp -->

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/employee/employee-sheet.js" charset="UTF-8"></script>
End Section
