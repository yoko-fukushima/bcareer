<section class="l-contents-wrapp">
    <!-- タブ・メニュー -->
    <div class="l-subnav m-viridian">
        <ul class="">
            <li class="@if ViewBag.AssessmentTagActive = 1 Then @<text>active</text> end if">
                <a href="@Url.Action("AssessmentEmployees", "Assessment", New With {ViewBag.CareerPathId})">
                    社員総合評価シート
                </a>
            </li>
            <li class="@if ViewBag.AssessmentTagActive = 2 Then @<text>active</text> end if">
                <a href="@Url.Action("AssessmentProgresses", "Assessment", New With {ViewBag.CareerPathId})">
                    進捗管理
                </a>
            </li>
            <li class="@if ViewBag.AssessmentTagActive = 3 Then @<text>active</text> end if">
                <a href="@Url.Action("AssessmentImportCSV", "Assessment", New With {ViewBag.CareerPathId})">
                    目標管理CSVインポート
                </a>
            </li>
        </ul>
    </div>
</section>