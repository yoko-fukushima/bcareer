@ModelType Integer

<section class="l-contents-wrapp" style="padding-bottom: 0px;">
    <div class="l-subnav sub">
        <ul class="">
            <li class="@if ViewBag.CareerPathStageTagActive = 1 Then @<text>active</text> end if"><a href="@Url.Action("StageCount", "CareerPathStage", New With {.careerPathId = Model})">ステージ数設定</a></li>
            <li class="@if ViewBag.CareerPathStageTagActive = 2 Then @<text>active</text> end if"><a href="@Url.Action("Stage", "CareerPathStage", New With {.careerPathId = Model})">内容設定</a></li>
            <li class="@if ViewBag.CareerPathStageTagActive = 3 Then @<text>active</text> end if"><a href="@Url.Action("StageDisplay", "CareerPathStage", New With {.careerPathId = Model})">表示設定</a></li>
        </ul>
    </div>
</section>