@ModelType CompetencySheetViewModel

<div class="l-slimtable-wrapp">
    <table class="target-total">
        <tr>
            <th colspan="2">自己評価</th>
            <th>最終評価点</th>
        </tr>
        @If Model.D.editSelfGrade And Not Model.OnlyDisplay Then
            @<!-- 編集の場合 -->
            @<tr>
                <th Class="t-grey">主な成果</th>
                <th Class="t-grey">振り返りと今後の目標</th>
                <td rowspan="2">
                    <span id="self-final-grade"></span>
                </td>
            </tr>
            @<tr>
                <td>
                    @Html.CustomTextAreaFor(Function(m) m.自己成長コメント, rows:=5, cols:=20, clazz:="w100")
                    @Html.CustomValidationMessageFor(Function(m) m.自己成長コメント)
                </td>
                <td>
                    @Html.CustomTextAreaFor(Function(m) m.自己課題コメント, rows:=5, cols:=20, clazz:="w100")
                    @Html.CustomValidationMessageFor(Function(m) m.自己課題コメント)
                </td>
            </tr>

        Else
            @<!-- 閲覧の場合 -->
            @<tr>
                <th Class="t-grey">主な成果</th>
                <th Class="t-grey">振り返りと今後の目標</th>
                <td rowspan="2">@Model.自己最終評価</td>
            </tr>
            @<tr>
                <!-- 空白を表示のため、スペースや改行は禁止 -->
                <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.自己成長コメント)</td>
                <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.自己課題コメント)</td>
            </tr>
        End If
    </table>
</div>