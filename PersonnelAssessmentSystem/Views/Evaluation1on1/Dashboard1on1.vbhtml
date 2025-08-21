@ModelType SheetMasterViewModel
<div class="l-page-wrapp notoppad">
    @Html.Partial("Parts/_Header1on1")
    <section Class="l-page-ttl-wrapp l-height-dashboard-second-header">
        @Html.Partial("_HeaderCommon1on1", Model)
    </section>
    <div class="l-wrapp-colomn1on1-dashboard">
        <aside class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1Dashboard", Model.EmployeeViewModel)
        </aside>

        <aside class="column-content1on1 wrap-content-sheet1on1" id="content-area">
            <div class="l-top-dashboard-content wrap-form-sheet1on1">
                @Html.Partial("Parts/_BreadCrumb")
                <div class="container" data-page="dashboard">
                    <div class="container-content-sheet1on1">
                        <div class="main-content-sheet1on1">
                            <div class="section">
                                <div class="row-container-aftersixm">
                                    <div class="label-container">
                                        <span class="label-bar"></span>
                                        <span class="label-text"><h2>6か月後の理想の姿</h2></span>
                                    </div>
                                </div>
                                @Html.TextAreaFor(Function(m) m.SheetMaster.IdealImageAfter6M, New With {.rows = "7", .class = "full-width ideal-6month", .disabled = "disabled"})
                            </div>
                            <div class="section sheet1on1-section">
                                <div class="label-container">
                                    <span class="label-bar"></span>
                                    <span class="label-text" id="question-1"><h2>実施履歴</h2></span>
                                </div>
                                <table class="table-sheet-1on1">
                                    <tbody class="l-body-list l-body-sheet-1on1">
                                        @If Model.SheetEvaluationManagements IsNot Nothing AndAlso Model.SheetEvaluationManagements.シートリスト.Count > 0 Then
                                            @For i As Integer = 0 To Model.SheetEvaluationManagements.シートリスト.Count - 1
                                                @Code
                                                    Dim indexI = i
                                                    Dim employee As SheetEvaluationManagementViewModel = Model.SheetEvaluationManagements.シートリスト(i)
                                                End Code
                                                @<tr class="header-sheet-1on1 @If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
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
                                                        <button class="button-status" style="@Html.Raw(backgroundColor)">@[Enum].GetName(GetType(Enums.Status), employee.Status)</button>
                                                    </td>
                                                    <td>@employee.実施日時</td>
                                                    <td>@employee.メンタ一</td>
                                                </tr>
                                            Next
                                        End If
                                    </tbody>
                                </table>
                            </div>
                            <div class="todo-section">
                                <div class="label-container">
                                    <span class="label-bar"></span>
                                    <span class="label-text" id="question-1"><h2 class="todo-title-h2">Todo</h2></span>
                                </div>
                                <table class="todo-table">
                                    <tbody class="l-body-list l-body-todo">
                                        @If Model.TaskManagement IsNot Nothing AndAlso Model.TaskManagement.タスク一覧.Count > 0 Then
                                            @If Model.TaskManagement IsNot Nothing Then
                                                @For i As Integer = 0 To Model.TaskManagement.タスク一覧.Count - 1
                                                    @Code
                                                        Dim indexI = i
                                                        Dim employee As TaskManagementViewModel = Model.TaskManagement.タスク一覧(i)
                                                        Dim taskDate As String = employee.DueDate
                                                        Dim isExpired As Boolean = (employee.DueDate < DateTime.Now) AndAlso employee.Status = 0
                                                    End Code
                                                    @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If l-row-dashboard">
                                                        @Html.HiddenFor(Function(m) Model.TaskManagement.タスク一覧(indexI).Id, New With {.class = "todo-id"})
                                                        @Code
                                                            Dim backgroundColor As String = ""
                                                            If employee.Status = Enums.Status.未実施 Then
                                                                backgroundColor = "status-white background-color: white;"
                                                            ElseIf employee.Status = Enums.Status.実施済 Then
                                                                backgroundColor = "status-gray background-color: gray;"
                                                            End If
                                                        End Code
                                                        <td class="warning-status l-td-todo-dashboard">
                                                            @If isExpired Then
                                                                @<i class='fas fa-exclamation-circle icon-warning-deadline'></i>
                                                            End If
                                                        </td>
                                                        <td class="l-td-todo-dashboard icon-todo-status">
                                                            <span class="todo-status @backgroundColor"></span>
                                                        </td>
                                                        <td class="l-td-todo-dashboard todo-duedate">@employee.DueDate.ToString("yyyy/MM/dd")</td>
                                                        <td class="l-td-todo-dashboard todo-content">@employee.Content</td>
                                                    </tr>
                                                Next
                                            End If

                                        End If

                                    </tbody>
                                </table>
                            </div>
                            <div class="section next-plan-section">
                                <div class="plan-header">
                                    <div class="label-container">
                                        <span class="label-bar"></span>
                                        <span class="label-text"><h2>次回アクションプラン</h2></span>
                                    </div>
                                </div>
                                <table id="actionPlanTable" class="table-setting-plan">
                                    <tbody class="l-body-plan">
                                        @Code
                                            @If Model.SettingPlans IsNot Nothing AndAlso Model.SettingPlans.ListPlan.Count > 0 Then
                                                If Model.SettingPlans.ListPlan().Count() > 0 Then

                                                    For i As Integer = 0 To Model.SettingPlans.ListPlan.Count - 1
                                                        @<tr class="l-row-dashboard">
                                                            <td class="next-plan no-next-plan">@(i + 1) .</td>
                                                            <td class="next-plan content-next-plan"> @Model.SettingPlans.ListPlan(i).NextPlan</td>
                                                            @Html.Hidden("SettingPlans.ListPlan[" & i & "].Id", Model.SettingPlans.ListPlan(i).Id)
                                                            @Html.Hidden("SettingPlans.ListPlan[" & i & "].SheetEvaluationManagementId", Model.SettingPlans.ListPlan(i).SheetEvaluationManagementId)
                                                            @Html.Hidden("SettingPlans.ListPlan[" & i & "].StaffNo", Model.SettingPlans.ListPlan(i).StaffNo)

                                                        </tr>
                                                    Next
                                                End If
                                            End If
                                        End Code
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </aside>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/evaluation1on1/nav1on1dashboard.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/popup-employee1on1.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
    <script>
    window.SheetMasterViewModel = {
    Name: "@Model.Name",
    Position: "@Model.Position",
    DateStart: "@Model.DateStart"
};
    </script>
    <script src="~/Scripts/page/evaluation1on1/print1on1.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/employee-evaluation1on1.css">
<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
<link rel="stylesheet" type="text/css" href="~/Content/implement-history.css">
<link rel="stylesheet" type="text/css" href="~/Content/to-do.css">
<link rel="stylesheet" type="text/css" href="~/Content/dashboard1on1.css">
<link rel="stylesheet" type="text/css" href="~/Content/popup-evaluation1on1.css">
