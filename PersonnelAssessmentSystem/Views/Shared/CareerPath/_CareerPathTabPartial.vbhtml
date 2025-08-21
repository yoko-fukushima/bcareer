@ModelType Integer

<section class="l-contents-wrapp" style="padding-bottom: 0px;">
    <div class="l-subnav">
        <ul class="">
            <li class="@if ViewBag.CareerPathTagActive = 4 Then @<text>active</text> end if"><a href="@Url.Action("CareerPathDetail", "CareerPath", New With {.careerPathId = Model})">評価設定確認</a></li>
            <li class="@if ViewBag.CareerPathTagActive = 1 Then @<text>active</text> end if"><a href="@Url.Action("StageCount", "CareerPathStage", New With {.careerPathId = Model})">ステージ設定</a></li>
            <li class="@if ViewBag.CareerPathTagActive = 2 Then @<text>active</text> end if"><a href="@Url.Action("Payment", "Payment", New With {.careerPathId = Model})">支払設定</a></li>
            <li class="@if ViewBag.CareerPathTagActive = 3 Then @<text>active</text> end if"><a href="@Url.Action("Period", "CareerPathEvaluation", New With {.careerPathId = Model})">評価設定</a></li>
        </ul>
    </div>
</section>