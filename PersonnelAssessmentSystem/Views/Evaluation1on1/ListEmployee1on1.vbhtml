@ModelType EmployeeViewModel
<div class="l-page-wrapp notoppad">
    @Html.Partial("Parts/_Header1on1")
    <div class="l-wrapp-colomn1on1">
        <aside class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1General")
        </aside>

        <aside class="column-content1on1" id="content-area">
            <div class="l-wrap-top-content">
                @Html.Partial("Parts/_BreadCrumb")
                <h2 class="l-page1on1-subttl">社員一覧</h2>
                @Using Html.CustomBeginForm("ListEmployee1on1", "Evaluation1on1", id:="employee-sheet-form")
                    @Html.AntiForgeryToken()
                    @<input type="hidden" name="FilterId" />
                    @<input type="hidden" name="FilterName" />
                    @<input type="hidden" name="FilterPosition" />
                    @<input type="hidden" name="FilterSection" />
                    @Html.HiddenFor(Function(m) m.DateFrom)
                    @Html.HiddenFor(Function(m) m.DateTo)
                    @<text>
                        <div class="l-middle-wrapp">
                            <div class="employee-form">
                                <div class="display-name">
                                    <div class="sort-display-name" id="btnSort">
                                        <i class="fas fa-sort-amount-down">
                                            <span>並べ替え:&nbsp</span>
                                        </i>
                                        @If Not String.IsNullOrEmpty(Model.Sort) Then
                                            @<span>
                                                <strong>&nbsp @Model.Sort &nbsp</strong>
                                            </span>
                                        Else
                                            @<span>
                                                <strong>&nbsp 未設定 &nbsp</strong>
                                            </span>
                                        End If
                                    </div>
                                    <div class="filter-display-name">
                                        <i class="fa fa-filter">
                                            <span>絞り込み:&nbsp</span>
                                        </i>
                                        <div>
                                            <strong>&nbsp @Model.FilterCondition</strong>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            @Code
                                Dim sortOptions As New List(Of SelectListItem) From {
                                    New SelectListItem With {.Value = "社員番号", .Text = "No"},
                                    New SelectListItem With {.Value = "氏名", .Text = "社員名"},
                                    New SelectListItem With {.Value = "役職", .Text = "役職"},
                                    New SelectListItem With {.Value = "所属部署", .Text = "部署"}
                                }
                            End Code
                            @Html.Partial("Parts/_SortModal", sortOptions)

                            <table class="t-employeelist">
                                <thead class="l-head-employee1on1">
                                    <tr>
                                        <th class="t-employeelist-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        No
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconNo" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenNo" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.FilterId, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button id="filter-id" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-employeelist-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).氏名)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconName" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenName" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.FilterName, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button id="filter-name" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-employeelist-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).役職)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconPosition" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenPosition" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.FilterPosition, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button id="filter-position" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-employeelist-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).所属部署)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconSection" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenSection" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.FilterSection, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button id="filter-section" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                    </tr>
                                </thead>
                                <tbody class="l-body-employee1on1">
                                    @For i As Integer = 0 To Model.社員一覧.Count - 1
                                        @Code
                                            Dim indexI = i
                                            Dim employee As EmployeeListViewModel = Model.社員一覧(i)
                                        End Code
                                        @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                            <td>@employee.社員番号</td>
                                            <td>@employee.氏名</td>
                                            <td>@employee.役職</td>
                                            <td>@employee.所属部署</td>
                                        </tr>
                                    Next
                                </tbody>
                            </table>
                        </div>
                        <input type="hidden" id="operation" name="operation" value="" />
                    </text>
                End Using
            </div>
        </aside>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/employee/employee-evaluation1on1.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
End Section

<link rel="stylesheet" type="text/css" href="~/Content/employee-evaluation1on1.css">
<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
