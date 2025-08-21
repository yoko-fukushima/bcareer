@ModelType EmployeeViewModel

@code
    If ViewBag.targetPeriodFrom IsNot Nothing AndAlso ViewBag.targetPeriodTo IsNot Nothing Then

        Model.DateFrom = ViewBag.targetPeriodFrom
        Model.DateTo = ViewBag.targetPeriodTo
    End If
End Code
<ul class="nav_drawer_nav nav_drawer_nav_1on1">
    <li>
        <div class="duedate-item">対象期間</div>
        <div class="flex-center">
            <div class="input-group">
                @Html.TextBoxFor(Function(model) model.DateFrom, New With {.class = "input-duedate-sidebar", .id = "datepicker-start-sidebar", .readonly = "readonly"})
                <span> - </span>
                @Html.TextBoxFor(Function(model) model.DateTo, New With {.class = "input-duedate-sidebar", .id = "datepicker-end-sidebar", .readonly = "readonly"})
            </div>
        </div>
        <span id="dateError" class="error-message text-danger"></span>
    </li>
    <li class="mar-b-40">
        <p class="hightlight-point">自分のシートを確認する</p>
        <ul class="backgound-color-hoverul">
            <li class="link-align-end"><a href="@Url.Action("Dashboard1on1", "Evaluation1on1", New With {.TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-target="dashboard">ダッシュボード</a></li>
        </ul>
    </li>
    <li class="mar-b-40">
        <p class="hightlight-point">他者のシートを確認する</p>
        <ul>
            <li class="link-align-end backgound-color-hoverul"><a href="@Url.Action("ListEmployee1on1", "Evaluation1on1", New With {.TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-target="listemployee">社員一覧</a></li>
            <li class="link-align-end backgound-color-hoverul"> <a href="@Url.Action("ListSheet", "Evaluation1on1", New With {.TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-target="listsheet">シート一覧</a></li>
        </ul>
    </li>
    <li class="mar-b-40">
        <p class="hightlight-point">シートの設定をする</p>
        <ul class="backgound-color-hoverul">
            <li class="link-align-end"><a href="@Url.Action("SettingSheet", "Evaluation1on1", New With {.TargetPeriodFrom = Model.DateFrom, .TargetPeriodTo = Model.DateTo})" class="sidebar-link" data-target="settingsheet">シートの設定をする</a></li>
        </ul>
    </li>
    <input type="hidden" id="currentController" value="@ViewContext.RouteData.Values("controller")" />
    <input type="hidden" id="currentAction" value="@ViewContext.RouteData.Values("action")" />
</ul>

<link rel="stylesheet" type="text/css" href="~/Content/nav1on1General.css">
<script src="~/Scripts/page/evaluation1on1/nav1on1general.js" charset="UTF-8"></script>


