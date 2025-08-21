@ModelType SimulationPageViewModel
<div class="l-t-income-simulation">
    <div class="l-t-income-simulation-left">
        固定手当
    </div>
    <table class="t-income-simulation">
        <colgroup>
            <col style="width: 100px">
            @For i As Integer = 1 To Model.Sim.ランクステージ一覧(0).ステージ.Count
                @<col style="width: 100px">
                @<col style="width: 150px">
                @<col style="width: 150px">
            Next
        </colgroup>

        <tbody>
            <tr>
                <th class="t-barB t-barR" rowspan="2">手当</th>
                @For i As Integer = 0 To Model.Sim.ステージ一覧.Count - 1
                    @<th class="t-barB t-barR" colspan="3">@Model.Sim.ステージ一覧(i).StageTitle</th>
                Next
            </tr>
            <tr>
                @For i As Integer = 1 To Model.Sim.固定手当ステージ一覧(0).ステージ.Count
                    @<th class="t-barB">手当名</th>
                    @<th class="t-barB">年額</th>
                    @<th class="t-barB t-barR">月額</th>
                Next
            </tr>
            @Code
                Dim count = 0
            End Code
            @For Each stages In Model.Sim.固定手当ステージ一覧
                @Code
                    count = count + 1
                End Code
                @<tr>
                    <th class="t-barR">@count</th>
                    @For Each stage In stages.ステージ
                        @<td class="delimiter-yen-element">@stage.Name</td>
                        @<td class="delimiter-yen-element">@stage.SaticAllowanceYear</td>
                        @<td class="delimiter-yen-element t-barR">@stage.SaticAllowanceMonth</td>
                    Next
                </tr>
            Next
        </tbody>
    </table>
</div>
