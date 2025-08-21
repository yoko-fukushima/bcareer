@ModelType string
<nav class="menu">
    <ul>
        <li class="menu-title">スキルマップ</li>
        <li>@Html.ActionLink("スキルマップ基本設定", "SkillBasicSetting", "SettingSkillMap", Nothing, New With {.class = If(Model.Equals("SkillBasicSetting"), "active", "")})</li>
        <li>@Html.ActionLink("スキルマップ詳細登録", "SettingSkillMapDetail", "SettingSkillMap", Nothing, New With {.class = If(Model.Equals("SettingSkillMapDetail"), "active", "")})</li>
        <li>@Html.ActionLink("スキルマップ検索", "ListSkillMap", "SettingSkillMap", Nothing, New With {.class = If(Model.Equals("ListSkillMap"), "active", "")})</li>
        <li class="menu-title">評価基準</li>
        <li>@Html.ActionLink("評価基準セット登録", "EvaluationCriteria", "SettingSkillMap", Nothing, New With {.Class = If(Model.Equals("EvaluationCriteria"), "active", "")})</li>
        <li class="menu-title">俯瞰表</li>
        <li>@Html.ActionLink("俯瞰表基本設定", "BasicSettingOverview", "SettingSkillMap", New With {.class = If(Model.Equals("BasicSettingOverview"), "active", "")})</li>
        <li>@Html.ActionLink("ステージ詳細設定", "StageDetailSetting", "SettingSkillMap", New With {.class = If(Model.Equals("StageDetailSetting"), "active", "")})</li>
        <li class="menu-title">評価</li>
        <li>@Html.ActionLink("被評価者の設定", "SettingAssessee", "SettingSkillMap", Nothing, New With {.class = If(Model.Equals("SettingAssessee"), "active", "")})</li>
        <li>@Html.ActionLink("自分に対する評価の閲覧権限", "SettingPermissionViewEvaluate", "SettingSkillMap", New With {.class = If(Model.Equals("SettingPermissionViewEvaluate"), "active", "")})</li>
    </ul>
</nav>