@ModelType Integer

<div class="wrapper-tab">
    <a href="@Url.Action("EvaluationTarget", "CareerPathEvaluation", New With {.careerPathId = Model})">
        <div class="tab @if ViewBag.EvaluationTagActive = 1 Then @<text>active</text> end if">
            評価対象
        </div>
    </a>
    <a href="@Url.Action("EvaluationCoreValue", "CareerPathEvaluation", New With {.careerPathId = Model})">
        <div class="tab @if ViewBag.EvaluationTagActive = 2 Then @<text>active</text> end if">
            コアバリュー
        </div>
    </a>
</div>

