@ModelType SheetMasterViewModel
@Code
    ViewBag.isHistory = True

    Dim isDisabled As Boolean = False

    If (Model.selectedUserId IsNot Nothing AndAlso Model.selectedUserId <> Model.UserSEQ) Then
        isDisabled = True
    End If
End Code

<div class="l-page-wrapp notoppad">
    @Html.Partial("Parts/_Header1on1")
    <section Class="l-page-ttl-wrapp l-height-dashboard-second-header">
        @Html.Partial("_HeaderCommon1on1", Model)
    </section>
    <div class="l-wrapp-colomn1on1-dashboard wrap-content-sheet1on1">
        <aside class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1Dashboard", New EmployeeViewModel())
        </aside>

        <aside class="column-content1on1" id="content-area">
            <div class="l-top-dashboard-content wrap-form-sheet1on1">
                @Html.Partial("Parts/_BreadCrumb")
                <h2 class="l-page1on1-subttl">実施履歴</h2>
                @Using Html.CustomBeginForm("ImplementHistory", "Evaluation1on1", id:="implement-history-form")
                    @Html.AntiForgeryToken()
                    @<input type="hidden" name="SheetEvaluationManagements.FilterByTime" />
                    @<input type="hidden" name="SheetEvaluationManagements.FilterByStatus" />
                    @<input type="hidden" name="SheetEvaluationManagements.FilterByMentor" />
                    @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                    @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)
                End Using

                <div Class="l-middle-wrapp">
                    @Using Html.CustomBeginForm("UpdateImplementHistory", "Evaluation1on1")
                        @Html.AntiForgeryToken()
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)
                        @<input type="hidden" id="operation_history" name="operation_history" value="" />
                        @<div Class="implement-history">
                            <div Class="form-action">
                                <div Class="display-name">
                                    <div Class="sort-display-name" id="btnSort">
                                        <i Class="fas fa-sort-amount-down">
                                            <span>並べ替え:&nbsp</span>
                                        </i>
                                        @If Not String.IsNullOrEmpty(Model.SheetEvaluationManagements.Sort) Then
                                            @<span>
                                                <strong>&nbsp @Model.SheetEvaluationManagements.Sort &nbsp</strong>
                                            </span>
                                        Else
                                            @<span>
                                                <strong>日付昇順&nbsp</strong>
                                            </span>
                                        End If
                                    </div>
                                    <div Class="filter-display-name">
                                        <i Class="fa fa-filter">
                                            <span>絞り込み:&nbsp</span>
                                        </i>
                                        @Code
                                            If ViewBag.isHistory = True Then
                                                @<strong>&nbsp @Model.SheetEvaluationManagements.FilterCondition</strong>
                                            End If
                                        End Code
                                    </div>
                                </div>
                                <div class="button-action">
                                    @Url.ButtonJS("実施済みにする", "", id:="implement-button", clazz:="mar-l-20")
                                    @Url.ButtonJS("未実施にする", "", id:="notImplement-button", clazz:="mar-l-20")
                                    @Url.ButtonJS("削除", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                                </div>
                            </div>
                        </div>
                        @Code
                            Dim sortOptions As New List(Of SelectListItem) From {
                            New SelectListItem With {.Value = "Status", .Text = "ステータス"},
                            New SelectListItem With {.Value = "実施日時", .Text = "実施予定日"},
                            New SelectListItem With {.Value = "メンタ一", .Text = "メンター"}
                            }
                        End Code
                        @Html.Partial("Parts/_SortModal", sortOptions)
                        @<table class="t-employeelist" data-page="history">
                            <thead class="l-head-list">
                                <tr>
                                    <th Class="t-implement-history-header"> <input type="checkbox" class="@(If(isDisabled, "disabled", ""))" id="select-all"></th>
                                    <th class="t-implement-history-header">
                                        <div class="header-status">
                                            <div class="header">
                                                <div class="title-header">
                                                    @Html.CustomNormalLabelFor(Function(m) m.SheetEvaluationManagements.シートリスト(0).Status)
                                                </div>
                                                <div class="icon-filter">
                                                    <i id="filterIconStatus" class="fa fa-filter"></i>
                                                </div>
                                            </div>
                                            <div id="filterHiddenStatus" class="filter-hidden">
                                                <div class="fiter-input-dropdown">
                                                    @Html.ComponentDropDownListFor(Function(m) Model.SheetEvaluationManagements.FilterByStatus, Model.SheetEvaluationManagements.StatusSelectList, optionlLabel:="検索値を入力", clazz:="filter-status-dropdown", id:="FilterByStatus")
                                                    <button class="button-dropdown" id="filter-status" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </div>
                                    </th>
                                    <th class="t-implement-history-header">
                                        <div>
                                            <div class="header">
                                                <div class="title-header">
                                                    @Html.CustomNormalLabelFor(Function(m) m.SheetEvaluationManagements.シートリスト(0).実施予定日)
                                                </div>
                                                <div class="icon-filter">
                                                    <i id="filterIconTime" class="fa fa-filter"></i>
                                                </div>
                                            </div>
                                            <div id="filterHiddenTime" class="filter-hidden">
                                                @Html.TextBoxFor(Function(m) Model.SheetEvaluationManagements.FilterByTime, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                <button id="filter-time" type="button" class="filter-search-btn"><i class="fas fa-search"></i></button>
                                            </div>
                                        </div>
                                    </th>
                                    <th class="t-implement-history-header">
                                        <div>
                                            <div class="header">
                                                <div class="title-header">
                                                    @Html.CustomNormalLabelFor(Function(m) m.SheetEvaluationManagements.シートリスト(0).メンタ一)
                                                </div>
                                                <div class="icon-filter">
                                                    <i id="filterIconMentor" class="fa fa-filter"></i>
                                                </div>
                                            </div>
                                            <div id="filterHiddenMentor" class="filter-hidden">
                                                @Html.TextBoxFor(Function(m) Model.SheetEvaluationManagements.FilterByMentor, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                <button id="filter-mentor" type="button" class="filter-search-btn"><i class="fas fa-search"></i></button>
                                            </div>
                                        </div>
                                    </th>
                                </tr>
                            </thead>
                            <tbody class="l-body-list">
                                @For i As Integer = 0 To Model.SheetEvaluationManagements.シートリスト.Count - 1
                                    @Code
                                        Dim indexI = i
                                        Dim employee As SheetEvaluationManagementViewModel = Model.SheetEvaluationManagements.シートリスト(i)
                                    End Code
                                    @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                        <td>@Html.CustomCheckBoxFor(Function(m) Model.SheetEvaluationManagements.シートリスト(indexI).StatusChecked, clazz:=If(isDisabled, "evaluator-check disabled", "evaluator-check"))</td>
                                        @Html.HiddenFor(Function(m) Model.SheetEvaluationManagements.シートリスト(indexI).Id, New With {.class = "todo-id"})
                                        @Code
                                            Dim backgroundColor As String = ""
                                            If employee.Status = Enums.Status.未実施 Then
                                                backgroundColor = "background-color: #32CD32;"
                                            ElseIf employee.Status = Enums.Status.実施済 Then
                                                backgroundColor = "background-color: #A9A9A9;"
                                            End If
                                        End Code
                                        <td>
                                            <button class="button-status" disabled style="@Html.Raw(backgroundColor)">@[Enum].GetName(GetType(Enums.Status), employee.Status)</button>
                                        </td>
                                        <td>@employee.実施日時</td>
                                        <td>@employee.メンタ一</td>
                                    </tr>
                                Next
                            </tbody>
                        </table>
                        @Html.HiddenFor(Function(m) m.selectedUserId)
                    End Using
                </div>
            </div>
        </aside>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/evaluation1on1/implement-history.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/popup-employee1on1.js" charset="UTF-8"></script>
    <script>
        window.SheetMasterViewModel = {
        Name: "@Model.Name",
        Position: "@Model.Position",
        DateStart: "@Model.DateStart"
    };
    </script>
    <script src="~/Scripts/page/evaluation1on1/print1on1.js" charset="UTF-8"></script>
End Section

<link rel="stylesheet" type="text/css" href="~/Content/implement-history.css">
<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
<link rel="stylesheet" type="text/css" href="~/Content/popup-evaluation1on1.css">
