@ModelType string
<nav class="menu">
    <ul>
        <li class="menu-title">スキルマップを確認する</li>
        <li>@Html.ActionLink("自分のスキルマップ", "Evaluate", "EvaluateSkillMap", New With {.self = 0, .type = 0}, New With {.class = If(Model.Equals("自分のスキルマップ"), "active", "")})</li>
        <li>@Html.ActionLink("他者のスキルマップ（個別）", "Evaluate", "EvaluateSkillMap", New With {.self = 1, .type = 0}, New With {.class = If(Model.Equals("他者のスキルマップ（個別）"), "active", "")})</li>
        <li>@Html.ActionLink("他者のスキルマップ（一覧）", "Evaluate", "EvaluateSkillMap", New With {.self = 2, .type = 0}, New With {.class = If(Model.Equals("他者のスキルマップ（一覧）"), "active", "")})</li>
        <li class="menu-title">評価する</li>
        <li>@Html.ActionLink("自分を評価する", "Evaluate", "EvaluateSkillMap", New With {.self = 0, .type = 1}, New With {.class = If(Model.Equals("自分を評価する"), "active", "")})</li>
        <li>@Html.ActionLink("他者を評価する", "Evaluate", "EvaluateSkillMap", New With {.self = 2, .type = 1}, New With {.class = If(Model.Equals("他者を評価する"), "active", "")})</li>
        <li class="menu-title">評価を確定する</li>
        <li>@Html.ActionLink("評価者を選んで確認する", "Evaluate", "EvaluateSkillMap", New With {.type = 2}, New With {.class = If(Model.Equals("評価者を選んで確認する"), "active", "")})</li>
        <li>@Html.ActionLink("被評価者を選んで確認する", "Evaluate", "EvaluateSkillMap", New With {.type = 3}, New With {.class = If(Model.Equals("被評価者を選んで確認する"), "active", "")})</li>
    </ul>
</nav>