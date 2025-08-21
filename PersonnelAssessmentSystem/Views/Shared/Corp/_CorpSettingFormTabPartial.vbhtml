<section class="l-contents-wrapp">
    <!-- タブ・メニュー -->
    <div class="l-subnav m-blick">
        <ul class="">
            <li class="@if ViewBag.CorpTagActive = 1 Then @<text>active</text> end if">
                <a href="@Url.Action("Competencies", "CorpCompetency")">コンピテンシー設定</a>
            </li>
            <li class="@if ViewBag.CorpTagActive = 2 Then @<text>active</text> end if">
                <a href="@Url.Action("CoreValue", "CorpCoreValue")">コアバリュー設定</a>
            </li>
        </ul>
    </div>
</section>