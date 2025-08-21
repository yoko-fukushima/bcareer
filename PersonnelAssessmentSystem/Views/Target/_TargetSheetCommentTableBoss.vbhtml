@ModelType TargetSheetViewModel

<div class="l-lslimtable-wrapp">
    <table class="target-evaluation">
        <tr>
            <th colspan="2" class="t-red">上長 評価</th>
        </tr>
        <tr>
            <th>コメント</th>
            <th class="">最終評価点</th>
        </tr>
        <tr>
            @If Not Model.評価公開 And PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
                @<td>-</td>
                @<td class="t-eva">-</td>
            ElseIf Model.D.editBossGrade And Not Model.OnlyDisplay Then
                @<td class="">
                    @Html.CustomTextAreaFor(Function(m) m.二次評価者コメント, rows:=10, clazz:="w100")
                    @Html.CustomValidationMessageFor(Function(m) m.二次評価者コメント)
                </td>
                @<td class="t-eva">
                    <span id="boss-final-grade"></span>
                </td>
            Else
                @<!-- 空白を表示のため、スペースや改行は禁止 -->
                @<td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.二次評価者コメント)</td>
                @<td class="t-eva">@Model.二次評価者最終評価</td>
            End If
        </tr>
    </table>
</div>

