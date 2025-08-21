@ModelType Integer

<div class="wrapper-tab">
    <a href="@Url.Action("GradeCount", "CareerPathEvaluation", New With {.careerPathId = Model})">
        <div class="tab @if ViewBag.GradeTagActive = 1 Then @<text>active</text> end if">
            評価数
        </div>
    </a>
    <a href="@Url.Action("GradeValue", "CareerPathEvaluation", New With {.careerPathId = Model})">
        <div class="tab @if ViewBag.GradeTagActive = 2 Then @<text>active</text> end if">
            選択評価点
        </div>
    </a>
    <a href="@Url.Action("GradeEvaluation", "CareerPathEvaluation", New With {.careerPathId = Model})">
        <div class="tab @if ViewBag.GradeTagActive = 3 Then @<text>active</text> end if">
            最終評価点
        </div>
    </a>
</div>

