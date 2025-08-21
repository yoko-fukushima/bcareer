@ModelType EmployeeViewModel
@code
    If ViewBag.selectedUserId IsNot Nothing Then
        Model.selectedUserId = ViewBag.selectedUserId
    End If
    If ViewBag.targetPeriodFrom IsNot Nothing AndAlso ViewBag.targetPeriodTo IsNot Nothing Then

        Model.DateFrom = ViewBag.targetPeriodFrom
        Model.DateTo = ViewBag.targetPeriodTo
    End If
End Code

<ul class="nav_drawer_nav nav_drawer_nav_1on1 l-top-dashboard-nav">
    <li class="mar-b-40">
        <a href="@Url.Action("ListEmployee1on1", "Evaluation1on1", New With {.TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link home-link">
            <i class="fas fa-home icon-home"></i> ホームへ戻る
        </a>
    </li>

    <li>
        <div class="duedate-item">対象期間</div>
        <div class="flex-center">
            <div class="input-group">
                <div id="targetDateDashboard">
                    @Html.TextBoxFor(Function(model) model.DateFrom, New With {.class = "input-duedate-sidebar", .id = "datepicker-start-sidebar", .placeholder = "2024/12", .readonly = "readonly"})
                    <span class="line-between"> - </span>
                    @Html.TextBoxFor(Function(model) model.DateTo, New With {.class = "input-duedate-sidebar", .id = "datepicker-end-sidebar", .placeholder = "2024/12", .readonly = "readonly"})
                </div>
            </div>
        </div>
        <span id="dateErrorDashboard" class="error-message-dashboard text-danger"></span>
    </li>
    <li class="mar-b-40">
        <ul class="">
            <li class="link-align-end background-color-hoverul"><a href="@Url.Action("Dashboard1on1", "Evaluation1on1", New With {.No = Model.selectedUserId, .TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-page="dashboard">ダッシュボード</a></li>
        </ul>
    </li>
    <li class="mar-b-40">
        <ul>
            <li class="link-align-end background-color-hoverul"><a href="@Url.Action("Sheet1on1", "Evaluation1on1", New With {.selectedUserId = Model.selectedUserId, .TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-page="sheet1on1">1on1シート</a></li>
        </ul>
    </li>
    <li class="mar-b-40">
        <ul>
            <li class="link-align-end background-color-hoverul"><a href="@Url.Action("ImplementHistory", "Evaluation1on1", New With {.selectedUserId = Model.selectedUserId, .TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-page="implementHistory">実施履歴</a></li>
        </ul>
    </li>
    <li class="mar-b-40">
        <ul>
            <li class="link-align-end background-color-hoverul"><a href="@Url.Action("GetToDo", "Evaluation1on1", New With {.selectedUserId = Model.selectedUserId, .TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-page="todo">ToDo</a></li>
        </ul>
    </li>
    <input type="hidden" id="currentController" value="@ViewContext.RouteData.Values("controller")">
    <input type="hidden" id="currentAction" value="@ViewContext.RouteData.Values("action")">
</ul>

<link rel="stylesheet" type="text/css" href="~/Content/nav1on1dashboard.css">

<script src="~/Scripts/page/evaluation1on1/nav1on1dashboard.js" charset="UTF-8"></script>



