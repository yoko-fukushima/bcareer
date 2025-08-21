@ModelType EmployeeViewModel

@Code ViewBag.IsAdminPage = True
    ViewBag.EmployeeTagActive = 5
    Dim sortValue = "未設定"
    @If Not String.IsNullOrEmpty(Model.Sort) Then
        sortValue = Model.Sort
    End If
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Permission")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">権限管理</h6>

    @Html.Partial("_EmployeeTabPartial")

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("UpdatePermissionEmployee", "Employee")

            @Html.AntiForgeryToken()

            @<text>
                <div class="filter-and-sort-permission">
                    <div class="sort-display-permission-page" id="btnSort">
                        <i class="fas fa-sort-amount-down">並べ替え:&nbsp @sortValue</i>
                        @Code
                            Dim sortOptions As New List(Of SelectListItem) From {
                                New SelectListItem With {.Value = "社員番号", .Text = "社員番号"},
                                New SelectListItem With {.Value = "氏名", .Text = "氏名"},
                                New SelectListItem With {.Value = "所属部署", .Text = "部署"},
                                New SelectListItem With {.Value = "役職", .Text = "役職"}
                            }
                        End Code
                        @Html.Partial("Parts/_SortModal", sortOptions)
                    </div>
                    <div class="filter-box-search">
                        @Html.CustomTextBoxFor(Function(m) Model.FilterAllColumn, clazz:="filter-input", placeholder:="検索値を入力")
                        <i class="fas fa-search"></i>
                    </div>
                </div>
                <div Class="l-middle-wrapp" id="table-wrapper">
                    <table Class="t-employeelist">
                        <thead>
                            <tr>
                                <th colspan="4"> 従業員情報</th>
                                <th colspan="4"> 権限</th>
                            </tr>
                            <tr>
                                <th Class="">@Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).社員番号)</th>
                                <th Class="">@Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).氏名)</th>
                                <th Class="">部署</th>
                                <th Class="">@Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).役職)</th>
                                <th Class="">
                                    <input type="checkbox" id="admin-permission">
                                    @Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).管理画面)
                                </th>
                                <th Class="">
                                    <input type="checkbox" id="viewcareer">
                                    @Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).キャリアパス閲覧)
                                </th>
                                <th Class="">個別設定</th>
                            </tr>
                        </thead>
                        <tbody>
                            @For i As Integer = 0 To Model.社員一覧.Count - 1
                                @Code Dim indexI = i
                                    Dim employee As EmployeeListViewModel = Model.社員一覧(indexI)
                                End Code
                                @<tr>
                                    <td>@employee.社員番号</td>
                                    <td>@employee.氏名</td>
                                    <td>@employee.所属部署</td>
                                    <td>@employee.役職</td>
                                    <td Class="check">@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).管理画面, clazz:="admin-permission-check check")</td>
                                    <td Class="check">@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).キャリアパス閲覧, clazz:="viewcareer-check check")</td>
                                    <td>@Url.Button("設定する", "PermissionEmployeeSheetDetail", "Employee")</td>
                                </tr>
                                @Html.HiddenFor(Function(m) Model.社員一覧(indexI).UserSEQ)
                            Next
                        </tbody>
                    </table>
                </div>
                <div Class="flex-center l-buttons-wrapp">
                    @Code
                        Dim css = "red mar-l-20"
                    End Code
                    @Url.ButtonReturn()
                    @Url.ButtonJS("登録する", "", id:="save-button", clazz:=css)
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <Script src="~/Scripts/page/employee/permission-employee.js" charset="UTF-8"></Script>
    <Script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></Script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/permission-employee.css">