@ModelType CompetencySheetViewModel


@If Model.計画_1次差戻 Or Model.評価_1次差戻 Then
    @<div Class="l-lslimtable-wrapp">
        <table Class="target-evaluation">
            <tr>
                <th Class="t-red">上長 差し戻し</th>
            </tr>
            <tr>
                <th> コメント</th>
            </tr>

            @If Model.計画_1次差戻 Then
                @<tr>
                    @If Model.IsOnlyFirstEvaluator And Model.Status = G.COMPETENCY_STATUS_01_PLAN_REMAND Then
                        ' 編集可能
                        @<td>
                            @Html.CustomTextAreaFor(Function(m) m.計画_1次差戻コメント, rows:=10, clazz:="w100")
                            @Html.CustomValidationMessageFor(Function(m) m.計画_1次差戻コメント)
                        </td>
                    Else
                        ' 編集不可
                        @<!-- 空白を表示のため、スペースや改行は禁止 -->
                        @<td class="t-pre">@Model.計画_1次差戻コメント</td>
                    End If
                </tr>
            End If

            @If Model.評価_1次差戻 Then
                @<tr>
                    @If Model.IsOnlyFirstEvaluator And Model.Status = G.TARGET_STATUS_05_CHECK_REMAND Then
                        ' 編集可能
                        @<td>
                            @Html.CustomTextAreaFor(Function(m) m.評価_1次差戻コメント, rows:=10, clazz:="w100")
                            @Html.CustomValidationMessageFor(Function(m) m.評価_1次差戻コメント)
                        </td>
                    Else
                        ' 編集不可
                        @<!-- 空白を表示のため、スペースや改行は禁止 -->
                        @<td class="t-pre">@Model.評価_1次差戻コメント</td>
                    End If
                </tr>
            End If
        </table>
    </div>
End If

@If (Model.計画_2次差戻 Or Model.評価_2次差戻) And (Model.IsOnlyFirstEvaluator Or Model.IsSecondEvaluator) Then
    @<div Class="l-lslimtable-wrapp">
        <Table Class="target-evaluation">
            <tr>
                <th Class="t-red">二次評価者 差し戻し</th>
            </tr>
            <tr>
                <th> コメント</th>
            </tr>

            @If Model.計画_2次差戻 Then
                @<tr>
                    @If Model.IsSecondEvaluator And Model.Status = G.COMPETENCY_STATUS_02_PLAN_END_REMAND Then
                        ' 編集可能
                        @<td>
                            @Html.CustomTextAreaFor(Function(m) m.計画_2次差戻コメント, rows:=10, clazz:="w100")
                            @Html.CustomValidationMessageFor(Function(m) m.計画_2次差戻コメント)
                        </td>
                    Else
                        ' 編集不可
                        @<!-- 空白を表示のため、スペースや改行は禁止 -->
                        @<td class="t-pre">@Model.計画_2次差戻コメント</td>
                    End If
                </tr>
            End If

            @If Model.評価_2次差戻 Then
                @<tr>
                    @If Model.IsSecondEvaluator And Model.Status = G.TARGET_STATUS_06_CHECK_END_REMAND Then
                        ' 編集可能
                        @<td>
                            @Html.CustomTextAreaFor(Function(m) m.評価_2次差戻コメント, rows:=10, clazz:="w100")
                            @Html.CustomValidationMessageFor(Function(m) m.評価_2次差戻コメント)
                        </td>
                    Else
                        ' 編集不可
                        @<!-- 空白を表示のため、スペースや改行は禁止 -->
                        @<td class="t-pre">@Model.評価_2次差戻コメント</td>
                    End If
                </tr>
            End If
        </Table>
    </div>
End If
