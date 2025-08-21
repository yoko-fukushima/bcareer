@ModelType SimulationPageViewModel
<div class="l-t-income-simulation">
    <div class="l-t-income-simulation-left">
        <div class="mar-b-10">
            業務手当
        </div>
        <div class="fs-midlarge">
            {(基本給＋固定手当) ÷ 労働基準時間} × {(時間外労働時間1 × 割増率1) + (時間外労働時間2 × 割増率2)}
        </div>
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
                    @<th class="t-barB">年額</th>
                    @<th class="t-barB t-barR">月額</th>
                Next
            </tr>
            @For Each salaryPitch In Model.Sim.ランクステージ一覧
                @<tr>
                    <th class="t-barR">@salaryPitch.ランク</th>
                    @For Each stage In salaryPitch.ステージ
                        @code
                            Dim dynamicAllowanceYear = If(stage.DynamicAllowanceYear = -1, "-", stage.DynamicAllowanceYear)
                            Dim dynamicAllowanceMonth = If(stage.DynamicAllowanceMonth = -1, "-", stage.DynamicAllowanceMonth)
                        End Code
                        @<td class="delimiter-yen-element">@dynamicAllowanceYear</td>
                        @<td class="delimiter-yen-element t-barR">@dynamicAllowanceMonth</td>
                    Next
                </tr>
            Next
        </tbody>
    </table>
</div>
