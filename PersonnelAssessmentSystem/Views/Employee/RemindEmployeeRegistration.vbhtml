@ModelType EmployeeViewModel

@Code ViewBag.IsAdminPage = True
    ViewBag.EmployeeTagActive = 4
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Employee")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">社員の一括登録</h6>

    @Html.Partial("_EmployeeTabPartial")

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("RemindEmployeeRegistrationExec", "Employee")

            @Html.AntiForgeryToken()

            @<text>

                <h4 class="l-page-midashittl">メールによる通知</h4>

                <div class="l-middle-wrapp" id="table-wrapper">
                    <table class="t-employeeregister">
                        <thead>
                            <tr>
                                <th class="">No.</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).社員番号)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).氏名)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).メール受信区分)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).ユーザ登録)</th>
                            </tr>
                        </thead>

                        <tbody>
                            @Code Dim count = 0 End Code
                            @For i As Integer = 0 To Model.社員一覧.Count - 1
                                @Code Dim indexI = i
                                    Dim employee As EmployeeListViewModel = Model.社員一覧(indexI)
                                End Code
                                @If Not (employee.メール受信区分 = G.EMAIL_CATEGORY_DISABLE) And Not employee.ユーザ登録 Then

                                    @Code count = count + 1 End Code

                                    @<tr>
                                        <td>@(count)</td>
                                        <td>@employee.社員番号</td>
                                        <td>@employee.氏名</td>
                                        <td>@EmployeeService.GetMailReceiveCategory(employee.メール受信区分)</td>
                                        <td>
                                            @If employee.ユーザ登録 Then
                                                @<text>登録済</text> Else
                                                @<text>未登録</text>
                                            End If
                                        </td>
                                    </tr>
                                End If
                            Next
                        </tbody>
                    </table>
                </div>

                <h4 class="l-page-midashittl">PDFファイルによる通知</h4>

                <div class="l-middle-wrapp" id="table-wrapper">
                    <table class="t-employeeregister">

                        <thead>
                            <tr>
                                <th class="">No.</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).社員番号)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).氏名)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).メール受信区分)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).ユーザ登録)</th>
                            </tr>
                        </thead>
                        <tbody>
                            @Code count = 0 End Code
                            @For i As Integer = 0 To Model.社員一覧.Count - 1
                                @Code Dim indexI = i
                                    Dim employee As EmployeeListViewModel = Model.社員一覧(indexI)
                                End Code
                                @If employee.メール受信区分 = G.EMAIL_CATEGORY_DISABLE And Not employee.ユーザ登録 Then

                                    @Code count = count + 1 End Code

                                    @<tr>
                                        <td>@(count)</td>
                                        <td>@employee.社員番号</td>
                                        <td>@employee.氏名</td>
                                        <td>@EmployeeService.GetMailReceiveCategory(employee.メール受信区分)</td>
                                        <td>
                                            @If employee.ユーザ登録 Then
                                                @<text>登録済</text>
                                            Else
                                                @<text>未登録</text>
                                            End If
                                        </td>
                                    </tr>
                                End If
                            Next
                        </tbody>
                    </table>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @MyFormHelper.CustomSubmit("通知する", clazz:="red mar-l-20")
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
End Section
