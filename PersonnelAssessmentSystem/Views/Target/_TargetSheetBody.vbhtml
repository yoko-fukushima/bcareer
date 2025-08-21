@ModelType TargetSheetViewModel

@For i As Integer = 0 To Model.目標一覧.Count - 1
    @Code
        Dim indexI = i
        ViewBag.indexI = i
    End Code

    @Html.HiddenFor(Function(m) Model.目標一覧(indexI).目標No)
    ' 達成基準がすべて入力されていることを確認するため持たせる
    @For j As Integer = 0 To Model.目標一覧(indexI).達成度一覧.Count - 1
        @Code
            Dim indexJ = j
        End Code
        @Html.HiddenFor(Function(m) m.目標一覧(indexI).達成度一覧(indexJ).達成基準)
    Next

    @<tr class="@If i Mod 2 <> 0 Then @<text>t-greycell</text> End If">
        <!-- 計画 -->
        @Html.Partial("_TargetSheetBodyPlan")

        <!-- 計画コメント -->
        @Html.Partial("_TargetSheetBodyPlanComment")

        <!-- セルフチェック -->
        @Html.Partial("_TargetSheetBodySelfCheck")

        <!-- 上長チェック -->
        @Html.Partial("_TargetSheetBodyBossCheck")
    </tr>
Next
