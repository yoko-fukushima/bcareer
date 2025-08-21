@ModelType SimulationPageViewModel
<div class="l-t-income-simulation">
    <div class="l-t-income-simulation-left">
        <div class="mar-b-10">
            想定年収
        </div>
        <div class="fs-midlarge">
            基本給＋業務手当＋固定手当＋賞与
        </div>
    </div>
    <table class="t-income-simulation">
        <colgroup>
            <col style="width: 100px">
            @For i As Integer = 1 To Model.Sim.ランクステージ一覧(0).ステージ.Count
                @<col style="width: 400px" >
            Next
        </colgroup>

        <tbody>
            <tr>
                <th class="t-barB t-barR" rowspan="2">ランク</th>
                @For i As Integer = 0 To Model.Sim.ステージ一覧.Count - 1
                    @<th class="t-barB t-barR">@Model.Sim.ステージ一覧(i).StageTitle</th>
                Next
            </tr>
            <tr>
                @For i As Integer = 1 To Model.Sim.ランクステージ一覧(0).ステージ.Count
                    @<th class="t-barB t-barR">年収</th>
                Next
            </tr>
            @For Each stages In Model.Sim.ランクステージ一覧
                @<tr>
                    <th class="t-barR">@stages.ランク</th>
                    @For Each stage In stages.ステージ
                        @code
                            Dim total = If(stage.Total = -1, "-", stage.Total)
                        End Code
                        @<td class="delimiter-yen-element t-barR">@total </td>
                    Next
                </tr>
            Next
        </tbody>
    </table>
</div>

