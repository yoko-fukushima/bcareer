@ModelType EvaluateSkillMapViewModel
<div class="show-skill-map partition">
    <div class="show-skill-map-header partition-title">
        <div class="title-header">
            <h2 class="sub-title-header">スキルマップの表示</h2>
        </div>
        <div class="action-header">
            @If Model.DisplayItem.次の評価者を表示する Then
                @Url.ButtonJS("次の評価者を表示する", "", id:="next-evaluator", clazz:="search-btn mar-l-20 btn-default")
            End If

            @If Model.DisplayItem.次の被評価者を表示する Then
                @Url.ButtonJS("次の被評価者を表示する", "", id:="next-evaluated", clazz:="search-btn mar-l-20 btn-default")
            End If

            @If Model.DisplayItem.次のスキルマップを表示する Then
                @Url.ButtonJS("次のスキルマップを表示する", "", id:="next-skillmap", clazz:="search-btn mar-l-20 btn-default")
            End If
        </div>
    </div>

    <div class="skill-map-name partition-element">
        <div class="skill-map-title">
            <label>【スキルマップ名称】</label>
        </div>
        <div class="skill-map-content">
            <label class="">@Model.SkillMapSettingInfo.SkillMap.Name</label>
        </div>
    </div>

    <div class="select-explanation partition-element">
        <div class="select-explanation-title">
            <label>【説明】</label>
        </div>
        <div class="select-explanation-content">
            <label class="explanation-content">@Model.SkillMapSettingInfo.SkillMap.Explanation</label>
        </div>
    </div>

    <div class="example-of-use partition-element">
        <div class="example-of-use-title">
            <label>【活用例】</label>
        </div>
        <div class="example-of-use-content">@Model.SkillMapSettingInfo.SkillMap.Example</div>
    </div>

    <div class="table-skill-map partition-element">
        <div class="table-skill-map-title">
            <label class="">【評価基準】</label>
        </div>
        <table class="tbl-criteria">
            <thead>
                <tr>
                    <th class="">Lv</th>
                    <th class="">評価基準</th>
                    <th class="">点数</th>
                </tr>
            </thead>
            <tbody>
                @For i As Integer = 0 To Model.SkillMapSettingInfo.Criteria.Details.Count - 1
                    @<tr>
                        <td>@Model.SkillMapSettingInfo.Criteria.Details(i).Level</td>
                        <td>@Model.SkillMapSettingInfo.Criteria.Details(i).Content</td>
                        <td>@Model.SkillMapSettingInfo.Criteria.Details(i).Score</td>
                    </tr>
                Next
            </tbody>
        </table>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/show-skillmap.js" charset="UTF-8"></script>
End Section

