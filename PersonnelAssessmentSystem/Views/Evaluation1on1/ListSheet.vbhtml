@ModelType SheetEvaluationManagementPageViewModel

<div class="l-page-wrapp notoppad">
    @Html.Partial("Parts/_Header1on1")
    <div class="l-wrapp-colomn1on1">
        <aside class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1General", Model.EmployeeViewModel)
        </aside>

        <aside class="column-content1on1" id="content-area">
            <div class="l-wrap-top-content">
                @Html.Partial("Parts/_BreadCrumb")
                <h2 class="l-page1on1-subttl">シート一覧</h2>
                @Using Html.CustomBeginForm("ListSheet", "Evaluation1on1", id:="list-sheet-form")
                    @Html.AntiForgeryToken()
                    @<input type="hidden" name="FilterByTime" />
                    @<input type="hidden" name="FilterByStatus" />
                    @<input type="hidden" name="FilterByMentor" />
                    @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                    @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)
                End Using
                <div Class="l-middle-wrapp">
                    @Using Html.CustomBeginForm("ListSheet", "Evaluation1on1", id:="list-sheet-form")
                        @Html.AntiForgeryToken()
                        @<input type="hidden" id="operation" name="operation" value="" />
                        @<text>
                            <div class="list-sheet">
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
                                        <strong>&nbsp @Model.FilterCondition</strong>
                                    </div>
                                </div>
                            </div>
                            @Code
                                Dim sortOptions As New List(Of SelectListItem) From {
                                New SelectListItem With {.Value = "社員番号", .Text = "社員番号"},
                                New SelectListItem With {.Value = "氏名", .Text = "氏名"},
                                New SelectListItem With {.Value = "部署", .Text = "部署"},
                                New SelectListItem With {.Value = "役職", .Text = "役職"},
                                New SelectListItem With {.Value = "実施予定日", .Text = "実施日時"}}
                            End Code
                            @Html.Partial("Parts/_SortModal", sortOptions)
                            <table class="t-employeelist">
                                <thead class="l-head-list">
                                    <tr>
                                        <th class="t-list-sheet-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.シートリスト(0).社員名)
                                                    </div>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-list-sheet-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.シートリスト(0).実施予定日)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconTime" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenTime" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.FilterByTime, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button id="filter-time" type="button" class="filter-search-btn"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-list-sheet-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.シートリスト(0).メンタ一)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconMentor" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenMentor" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.FilterByMentor, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button id="filter-mentor" type="button" class="filter-search-btn"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-list-sheet-header">
                                            <div class="header-status">
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.シートリスト(0).Status)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconStatus" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenStatus" class="filter-hidden">
                                                    <div class="fiter-input-dropdown">
                                                        @Html.ComponentDropDownListFor(Function(m) Model.FilterByStatus, Model.StatusSelectList, optionlLabel:="検索値を入力", clazz:="filter-status-dropdown", id:="FilterByStatus", idParent:="id-filter-dropdown")
                                                        <button class="button-dropdown" id="filter-status" type="button"><i class="fas fa-search"></i></button>
                                                    </div>
                                                </div>
                                            </div>
                                        </th>
                                    </tr>
                                </thead>
                                <tbody class="l-body-list">
                                    @For i As Integer = 0 To Model.シートリスト.Count - 1
                                        @Code
                                            Dim indexI = i
                                            Dim employee As SheetEvaluationManagementViewModel = Model.シートリスト(i)
                                        End Code
                                        @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                            <td>@employee.社員名</td>
                                            <td>@employee.実施日時</td>
                                            <td>@employee.メンタ一</td>
                                            @Code
                                                Dim backgroundColor As String = ""
                                                If employee.Status = Enums.Status.未実施 Then
                                                    backgroundColor = "background-color: #32CD32;"
                                                ElseIf employee.Status = Enums.Status.実施済 Then
                                                    backgroundColor = "background-color: #A9A9A9;"
                                                End If
                                            End Code
                                            <td>
                                                <button id="redirect-dashboard" value="@Model.シートリスト(i).対象者" class="button-status" style="@Html.Raw(backgroundColor)">@[Enum].GetName(GetType(Enums.Status), employee.Status)</button>
                                                <div id="data-container-no" data-no="@Model.シートリスト(i).対象者"></div>
                                            </td>
                                        </tr>
                                                Next
                                </tbody>
                            </table>
                        </text>
                    End Using
                </div>
            </div>
        </aside>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/employee/list-sheet-evaluation1on1.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
End Section

<link rel="stylesheet" type="text/css" href="~/Content/list-sheet.css">
<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
