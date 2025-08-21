@ModelType SimulationPageViewModel
<div class="l-t-income-simulation">
    <div class="l-t-income-simulation-left">
        賞与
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
                <th class="t-barB t-barR" rowspan="2">ランク</th>
                @For i As Integer = 0 To Model.Sim.ステージ一覧.Count - 1
                    @<th class="t-barB t-barR" colspan="3">@Model.Sim.ステージ一覧(i).StageTitle</th>
                Next
            </tr>
            <tr>
                @For i As Integer = 1 To Model.Sim.ランクステージ一覧(0).ステージ.Count
                    @<th class="t-barB t-barR">係数</th>
                    @<th class="t-barB t-barR">通年</th>
                    @<th class="t-barB t-barR">半期</th>
                Next
            </tr>
            @For Each stages In Model.Sim.賞与ステージ一覧
                @<tr>
                    <th class="t-barR">@stages.ランク</th>
                    @For Each stage In stages.ステージ
                        @code
                            Dim bonusYear = If(stage.BonusYear = -1, "-", stage.BonusYear)
                            Dim bonusHalf = If(stage.BonusHalf = -1, "-", stage.BonusHalf)
                            Dim bonusFactor = If(stage.BonusFactor = -1, "-", stage.BonusFactor)
                        End Code
                        @<td class="t-barR">@bonusFactor</td>
                        @<td class="delimiter-yen-element t-barR">@bonusYear</td>
                        @<td class="delimiter-yen-element t-barR">@bonusHalf</td>
                     Next
                </tr>
            Next
        </tbody>
    </table>
</div>
