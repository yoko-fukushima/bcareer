@ModelType CompetencySheetViewModel

<div class="l-slimtable-wrapp">
    <table class="target-total">
        <tr>
            <th>上長評価</th>
            <th>最終評価点</th>
        </tr>
        @If Not Model.評価公開 And PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
            @<!-- 評価非公開の場合 -->
            @<tr>
                <th class="t-grey">コメント</th>
                <td rowspan="2" class="t-eva">-</td>
            </tr>
            @<tr>
                <td>-</td>
            </tr>

        ElseIf Model.D.editBossGrade And Not Model.OnlyDisplay Then
            @<!-- 編集の場合 -->
            @<tr>
                <th class="t-grey">コメント</th>
                <td rowspan="2" class="t-eva">
                    <span id="boss-final-grade"></span>
                </td>
            </tr>
            @<tr>
                <td>
                    @Html.CustomTextAreaFor(Function(m) m.二次評価者コメント, rows:=5, cols:=20, clazz:="w100")
                    @Html.CustomValidationMessageFor(Function(m) m.二次評価者コメント)
                </td>
            </tr>

        Else
            @<!-- 閲覧の場合-->
            @<tr>
                <th class="t-grey">コメント</th>
                <td rowspan="2" class="t-eva">@Model.二次評価者最終評価</td>
            </tr>
            @<tr>
                <!-- 空白を表示のため、スペースや改行は禁止 -->
                <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.二次評価者コメント)</td>
            </tr>
        End If
    </table>
</div>
