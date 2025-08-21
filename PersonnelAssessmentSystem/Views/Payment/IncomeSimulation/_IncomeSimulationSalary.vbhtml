@ModelType SimulationPageViewModel
<div class="l-t-income-simulation">
    <div class="l-t-income-simulation-left">
        基本給
    </div>
    <table class="t-income-simulation">
        <colgroup>
            <col style="width: 100px">
            @For i As Integer = 1 To Model.Sim.ランクステージ一覧(0).ステージ.Count
                @<col style="width: 200px">
                @<col style="width: 200px">
            Next
        </colgroup>

        <tbody>
            <tr>
                <th class="t-barB t-barR" rowspan="2">ランク</th>
                @For i As Integer = 0 To Model.Sim.ステージ一覧.Count - 1
                    @<th class="t-barB t-barR" colspan="2">@Model.Sim.ステージ一覧(i).StageTitle</th>
                Next
            </tr>
            <tr>
                @For i As Integer = 1 To Model.Sim.ランクステージ一覧(0).ステージ.Count
                    @<th class="t-barB t-barR">年額</th>
                    @<th class="t-barB">月額</th>
                Next
            </tr>
            @For Each stages In Model.Sim.ランクステージ一覧
                @<tr>
                    <th class="t-barR">@stages.ランク</th>
                    @For Each stage In stages.ステージ
                        @code
                            Dim salaryYear = If(stage.SalaryYear = -1, "-", stage.SalaryYear)
                            Dim salaryMonth = If(stage.SalaryMonth = -1, "-", stage.SalaryMonth)
                        End Code
                        @<td class="delimiter-yen-element">@salaryYear</td>
                        @<td class="delimiter-yen-element t-barR">@salaryMonth</td>
                    Next
                </tr>
            Next
        </tbody>
    </table>
</div>
