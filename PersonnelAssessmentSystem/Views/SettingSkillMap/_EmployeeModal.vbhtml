@ModelType string
<nav class="menu">
    <ul>
        <li class="menu-title">スキルマップ</li>
        <li><a href="#">スキルマップ基本設定</a></li>
        <li><a href="#">スキルマップ詳細登録</a></li>
        <li><a href="#">スキルマップ検索</a></li>
        <li class="menu-title">評価基準</li>
        <li>@Html.ActionLink("評価基準セット登録", "EvaluationCriteria", "SettingSkillMap", New With {.class = If(Model.Equals("EvaluationCriteria"), "active", "")})</li>
        <li class="menu-title">俸職表</li>
        <li><a href="#">俸職表基本設定</a></li>
        <li><a href="#">ステージ詳細設定</a></li>
        <li class="menu-title">評価</li>
        <li>@Html.ActionLink("被評価者の設定", "SettingAssessee", "SettingSkillMap", New With {.class = If(Model.Equals("SettingAssessee"), "active", "")})</li>
    </ul>
</nav>