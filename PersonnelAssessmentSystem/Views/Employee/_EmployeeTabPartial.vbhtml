<section class="l-contents-wrapp">
    <!-- タブ・メニュー -->
    <div class="l-subnav m-orange">
        <ul class="">
            <li class="@if ViewBag.EmployeeTagActive = 1 Then @<text>active</text> end if">
                <a href="@Url.Action("EmployeeSheet", "Employee")">社員一覧</a>
            </li>
            <li id="csv-export-button" class="@if ViewBag.EmployeeTagActive = 2 Then @<text>active</text> end if @If Not ViewBag.EmployeeIsShowCSVExport Then @<text>disabled</text> End IF">
                <a href="@Url.Action("StageSet", "Employee")">CSVエクスポート</a>
            </li>
            <li Class="@If ViewBag.EmployeeTagActive = 3 Then @<text>active</text> end if">
                <a href="@Url.Action("EmployeeImportCSV", "Employee")">CSVインポート</a>
            </li>
            <li id="remind-employee-registration-button" class="@if ViewBag.EmployeeTagActive = 4 Then @<text>active</text> end if">
                <a href="@Url.Action("RemindEmployeeRegistration", "Employee")">社員の一括登録</a>
            </li>
            <li class="@if ViewBag.EmployeeTagActive = 5 Then @<text>active</text> end if">
                <a href="@Url.Action("PermissionEmployee", "Employee")">権限設定</a>
            </li>
            <li class="@if ViewBag.EmployeeTagActive = 6 Then @<text>active</text> end if">
                <a href="@Url.Action("EmployeeSheetRetirees", "Employee")">統計情報</a>
            </li>
        </ul>
    </div>
</section>
