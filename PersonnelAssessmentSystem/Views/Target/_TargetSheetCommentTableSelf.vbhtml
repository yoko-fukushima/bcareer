@ModelType TargetSheetViewModel

<div Class="l-lslimtable-wrapp">
    <table class="target-evaluation">
        <tr>
            <th colspan="3" class="t-red">自己評価</th>
        </tr>
        <tr>
            <th>主な成果</th>
            <th class="t-black t-barL">振り返りと今後の目標</th>
            <th>最終評価点</th>
        </tr>
        <tr>
            @If Model.D.editSelfGrade And Not Model.OnlyDisplay Then
                @<!-- 編集可能 -->
                @<td class="">
                    @Html.CustomTextAreaFor(Function(m) m.自己成長コメント, rows:=10, clazz:="w100")
                    @Html.CustomValidationMessageFor(Function(m) m.自己成長コメント)
                </td>
                @<td class="">
                    @Html.CustomTextAreaFor(Function(m) m.自己課題コメント, rows:=10, clazz:="w100")
                    @Html.CustomValidationMessageFor(Function(m) m.自己課題コメント)
                </td>
                @<td class="">
                    <span id="self-final-grade"></span>
                </td>
            Else
                @<!-- 編集不可 -->
                @<!-- 空白を表示のため、スペースや改行は禁止 -->
                @<td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.自己成長コメント)</td>
                @<td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.自己課題コメント)</td>
                @<td class="" id="self-final-grade">@Model.自己最終評価</td>
            End If
        </tr>
    </table>
</div>
