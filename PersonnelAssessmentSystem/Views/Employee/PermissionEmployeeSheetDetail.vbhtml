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

    <h6 class="l-page-subttl">個別権限設定</h6>

    @Html.Partial("_EmployeeTabPartial")

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("UpdatePermissionEmployeeSheetDetail", "Employee")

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
                <div class="l-middle-wrapp" id="table-wrapper">
                    <table class="t-permission-employeelist">
                        <thead>
                            <tr>
                                <th colspan="4">従業員情報</th>
                                <th colspan="7">権限</th>
                            </tr>
                            <tr>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).社員番号)</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).氏名)</th>
                                <th class="">部署</th>
                                <th class="">@Html.CustomNormalLabelFor(Function(m) Model.社員一覧(0).役職)</th>
                                <th class="">
                                    <input type="checkbox" id="goal-permission">
                                    <label for="goal-permission" class="ex-form-label">目標</label>
                                </th>
                                <th class="">
                                    <div class="group-checkbox-permission">
                                        <input type="checkbox" id="competencies-permission">
                                        <label for="competencies-permission" class="ex-form-label">コンピテンシー</label>
                                    </div>
                                </th>
                                <th class="">
                                    <input type="checkbox" id="oneonone-permission">
                                    <label for="oneonone-permission" class="ex-form-label">1on1</label>
                                </th>
                                <th class="">
                                    <input type="checkbox" id="evaluation-permission">
                                    <label for="evaluation-permission" class="ex-form-label">評価結果</label>
                                </th>
                                <th class="">
                                    <input type="checkbox" id="stage-permission">
                                    <label for="stage-permission" class="ex-form-label">ステージ</label>
                                </th>
                                <th class="">
                                    <input type="checkbox" id="management-permission">
                                    <label for="management-permission" class="ex-form-label">進捗管理</label>
                                </th>
                                <th class="">
                                    <div class="group-checkbox-permission">
                                        <input type="checkbox" id="corevalue-permission">
                                        <label for="corevalue-permission" class="ex-form-label">コアバリューシート</label>
                                    </div>
                                </th>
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
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).目標, clazz:="goal-permission-check")</td>
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).コンピテンシー, clazz:="competencies-permission-check")</td>
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).OneOnOne, clazz:="oneonone-permission-check")</td>
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).評価結果, clazz:="evaluation-permission-check")</td>
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).ステージ, clazz:="stage-permission-check")</td>
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).進捗管理, clazz:="management-permission-check")</td>
                                    <td>@Html.CustomCheckBoxFor(Function(m) Model.社員一覧(indexI).コアバリューシート, clazz:="corevalue-permission-check")</td>
                                </tr>
                                @Html.HiddenFor(Function(m) Model.社員一覧(indexI).UserSEQ)
                            Next
                        </tbody>
                    </table>
                </div>
                <div class="flex-center l-buttons-wrapp">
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
    <script src="~/Scripts/page/employee/permission-employee.js" charset="UTF-8"></script>
    <Script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></Script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/permission-employee.css">