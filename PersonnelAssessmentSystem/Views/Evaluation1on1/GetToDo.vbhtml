@ModelType SheetMasterViewModel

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
                @If Model.TaskManagement IsNot Nothing AndAlso Model.TaskManagement.タスク一覧 IsNot Nothing Then
                    @<div Class="title-header">
                        <h2 class="l-page1on1-subttl">ToDo</h2>
                        <Button type="submit" id="show-create-task-modal">+&nbsp&nbspタスクを追加</Button>
                    </div>
                    @Using Html.CustomBeginForm("GetToDo", "Evaluation1on1", id:="search-form")
                        @Html.AntiForgeryToken()
                        @<input type="hidden" name="TaskManagement.FilterByStatus" />
                        @<input type="hidden" name="TaskManagement.FilterByDueDate" />
                        @<input type="hidden" name="TaskManagement.FilterByContent" />
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)
                    End Using
                    @<div id="create-task-modal" style="display: none">
                        @Html.Partial("_ToDoTabPartial", New TaskManagementPageViewModel())
                    </div>

                    @<div Class="l-middle-wrapp">
                        @Using Html.CustomBeginForm("UpdateToDoTask", "Evaluation1on1")
                            @Html.AntiForgeryToken()
                            @<input type="hidden" id="operation_to_do" name="operation_to_do" value="" />
                            @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                            @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)
                            @<div Class="todo-form">
                                <div Class="form-action">
                                    <div Class="display-name">
                                        <div Class="sort-display-name" id="btnSort">
                                            <i Class="fas fa-sort-amount-down">
                                                <span> 並べ替え: &nbsp</span>
                                            </i>
                                            @If Not String.IsNullOrEmpty(Model.TaskManagement.Sort) Then
                                                @<span>
                                                    <strong>&nbsp @Model.TaskManagement.Sort&nbsp</strong>
                                                </span>
                                            Else
                                                @<span>
                                                    <strong>&nbsp 未設定 &nbsp</strong>
                                                </span>
                                            End If
                                            @Code
                                                Dim sortOptions As New List(Of SelectListItem) From {
                                                New SelectListItem With {.Value = "Status", .Text = "ステータス"},
                                                New SelectListItem With {.Value = "DueDate", .Text = "期限"},
                                                New SelectListItem With {.Value = "Content", .Text = "内容"}
                                                }
                                            End Code
                                            @Html.Partial("Parts/_SortModal", sortOptions)
                                        </div>
                                        <div Class="filter-display-name">
                                            <i Class="fa fa-filter">
                                                <span> 絞り込み: &nbsp</span>
                                            </i>
                                            <strong>&nbsp @Model.TaskManagement.FilterCondition</strong>
                                        </div>
                                    </div>
                                    <div class="button-action">
                                        @Url.ButtonJS("完了にする", "", id:="implement-button", clazz:="mar-l-20")
                                        @Url.ButtonJS("未完了にする", "", id:="notImplement-button", clazz:="mar-l-20")
                                        @Url.ButtonJS("削除", "", id:="delete-button", clazz:="black-dark")
                                    </div>
                                </div>
                            </div>
                            @<table Class="t-employeelist" data-page="todo">
                                <thead class="l-head-list">
                                    <tr>
                                        <th Class="t-todo-header"> <input type="checkbox" id="select-all"></th>
                                        <th Class="t-todo-header">
                                            <div class="header-status">
                                                <div Class="header">
                                                    <div class="title-header">
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconStatus" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenStatus" class="filter-status-hidden">
                                                    <div class="fiter-input-dropdown">
                                                        @Html.ComponentDropDownListFor(Function(m) Model.TaskManagement.FilterByStatus, Model.TaskManagement.StatusSelectList, optionlLabel:="検索値を入力", clazz:="filter-status-dropdown", id:="FilterByStatus", idParent:="id-filter-dropdown")
                                                        <button class="button-dropdown" id="filter-status" type="button"><i class="fas fa-search"></i></button>
                                                    </div>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-todo-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.TaskManagement.タスク一覧(0).DueDate)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconDueDate" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenDueDate" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.TaskManagement.FilterByDueDate, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button class="button-icon-search" id="filter-duedate" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th class="t-todo-header">
                                            <div>
                                                <div class="header">
                                                    <div class="title-header">
                                                        @Html.CustomNormalLabelFor(Function(m) m.TaskManagement.タスク一覧(0).Content)
                                                    </div>
                                                    <div class="icon-filter">
                                                        <i id="filterIconContent" class="fa fa-filter"></i>
                                                    </div>
                                                </div>
                                                <div id="filterHiddenContent" class="filter-hidden">
                                                    @Html.TextBoxFor(Function(m) Model.TaskManagement.FilterByContent, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                                    <button class="button-icon-search" id="filter-content" type="button"><i class="fas fa-search"></i></button>
                                                </div>
                                            </div>
                                        </th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody class="l-body-list">
                                    @For i As Integer = 0 To Model.TaskManagement.タスク一覧.Count - 1
                                        @Code
                                            Dim indexI = i
                                            Dim employee As TaskManagementViewModel = Model.TaskManagement.タスク一覧(i)
                                        End Code
                                        @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                                            <td>@Html.CustomCheckBoxFor(Function(m) Model.TaskManagement.タスク一覧(indexI).StatusChecked, clazz:="evaluator-check")</td>
                                            @Html.HiddenFor(Function(m) Model.TaskManagement.タスク一覧(indexI).Id, New With {.class = "todo-id"})
                                            @Code
                                                Dim backgroundColor As String = ""
                                                If employee.Status = Enums.Status.未実施 Then
                                                    backgroundColor = "status-white background-color: white;"
                                                ElseIf employee.Status = Enums.Status.実施済 Then
                                                    backgroundColor = "status-gray background-color: gray;"
                                                End If
                                            End Code
                                            <td>
                                                <span class="todo-status @backgroundColor"></span>
                                            </td>
                                            <td class="todo-duedate">@employee.DueDateJP</td>
                                            <td class="todo-content">@employee.Content</td>
                                            <td>
                                                <div class="dropdown">
                                                    <i class="fas fa-ellipsis-v"></i>
                                                    <div class="dropdown-content">
                                                        @Url.ButtonJS("編集", "", clazz:="show-edit-task-modal btn-default")
                                                        @Url.ButtonJS("削除", "", id:="button-delete-table", clazz:="btn-default btn-delete")
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                    Next
                                </tbody>
                            </table>
                            @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                            @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)
                        End Using
                    </div>

                    @Using Html.CustomBeginForm("DeleteToDoTask", "Evaluation1on1", id:="delete-table-form")
                        @Html.AntiForgeryToken()
                        @Html.HiddenFor(Function(m) m.Id)
                        @Html.HiddenFor(Function(m) m.DateFrom)
                        @Html.HiddenFor(Function(m) m.DateTo)
                        @Html.HiddenFor(Function(m) m.selectedUserId)
                    End Using

                End If
            </div>
        </aside>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/to-do/to-do.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/to-do/to-do-tab-partial.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/popup-employee1on1.js" charset="UTF-8"></script>
    <script>
        window.SheetMasterViewModel = {
        Name: "@Model.Name",
        Position: "@Model.Position",
        DateStart: "@Model.DateStart"
    };
    </script>
    <script src="~/Scripts/page/evaluation1on1/print1on1.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
End Section

<link rel="stylesheet" type="text/css" href="~/Content/to-do.css">
<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
<link rel="stylesheet" type="text/css" href="~/Content/popup-evaluation1on1.css">
