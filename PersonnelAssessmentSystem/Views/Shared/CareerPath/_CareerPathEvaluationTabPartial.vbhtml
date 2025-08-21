@ModelType Integer

<section class="l-contents-wrapp" style="padding-bottom: 0px;">
    <div class="l-subnav sub">
        <ul class="">
            <li class="@if ViewBag.CareerPathEvaluationTagActive = 1 Then @<text>active</text> end if"><a href="@Url.Action("Period", "CareerPathEvaluation", New With {.careerPathId = Model})">期間設定</a></li>
            <li class="@if ViewBag.CareerPathEvaluationTagActive = 2 Then @<text>active</text> end if"><a href="@Url.Action("EvaluationTarget", "CareerPathEvaluation", New With {.careerPathId = Model})">内容設定</a></li>
            <li class="@if ViewBag.CareerPathEvaluationTagActive = 3 Then @<text>active</text> end if"><a href="@Url.Action("GradeCount", "CareerPathEvaluation", New With {.careerPathId = Model})">基準点設定</a></li>
        </ul>
    </div>
</section>