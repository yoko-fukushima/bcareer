@ModelType List(Of EvaluationScoreGradeViewModel)

@Code
    ViewBag.IsWideScreen = True
End Code

<div class="l-page-white mar-t-30">
    <section class="l-contents-wrapp">

        <h1 class="mar-b-30">コアバリューシートの評価</h1>

        <table class="t-rank-explain">
            <thead>
                <tr>
                    <th>評価</th>
                    <th>定義</th>
                </tr>
            </thead>
            <tbody>
                @For i As Integer = 0 To Model.Count - 1
                    @<tr>
                        <td>@Model(i).名前</td>
                        <td>@Model(i).定義</td>
                    </tr>
                Next
            </tbody>
        </table>
    </section>
</div>

