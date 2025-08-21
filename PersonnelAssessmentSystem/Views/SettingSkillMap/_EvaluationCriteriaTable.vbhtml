@ModelType List(Of SkillMapEvaluationCriteriaDetail)
<table border="1">
    <thead>
        <tr>
            <th>Lv</th>
            <th>評価基準</th>
            <th>点数</th>
        </tr>
    </thead>
    <tbody>
        @For Each item In Model
            @<tr>
                <td>@item.Level</td>
                <td>@item.Content</td>
                <td>@item.Score</td>
            </tr>
        Next
    </tbody>
</table>
