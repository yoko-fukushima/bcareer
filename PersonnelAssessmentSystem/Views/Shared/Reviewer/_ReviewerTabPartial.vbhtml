<section class="l-contents-wrapp">
    <div class="l-subnav">
        <ul class="">
            <li class="@if ViewBag.ReviewTagActive = G.REVIEW_TYPE_All Then @<text>active</text> end if">
                <a href="@Url.Action("ReviewerAll", "Reviewer", New With {.year = ViewBag.ReviewTagYear})">すべて</a>
            </li>
            <li class="@if ViewBag.ReviewTagActive = G.REVIEW_TYPE_TARGET Then @<text>active</text> end if">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.year = ViewBag.ReviewTagYear, .type = G.REVIEW_TYPE_TARGET})">目標管理</a>
            </li>
            <li class="@if ViewBag.ReviewTagActive = G.REVIEW_TYPE_COMPETENCY Then @<text>active</text> end if">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.year = ViewBag.ReviewTagYear, .type = G.REVIEW_TYPE_COMPETENCY})">コンピテンシー</a>
            </li>
        </ul>
    </div>
    <div class="l-subnav">
        <ul class="">
            <li class="@if ViewBag.ReviewTagActive = G.REVIEW_TYPE_TOTAL Then @<text>active</text> end if">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.year = ViewBag.ReviewTagYear, .type = G.REVIEW_TYPE_TOTAL})">総合評価</a>
            </li>
            <li class="@if ViewBag.ReviewTagActive = G.REVIEW_TYPE_COREVALUE Then @<text>active</text> end if">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.year = ViewBag.ReviewTagYear, .type = G.REVIEW_TYPE_COREVALUE})">コアバリュー承認</a>
            </li>
            <li class="orange @if ViewBag.ReviewTagActive = "" Then @<text>active</text> end if">
                <a href="@Url.Action("CoreValueList", "CoreValue", New With {.year = ViewBag.ReviewTagYear})">コアバリュー評価</a>
            </li>
        </ul>
    </div>
</section>