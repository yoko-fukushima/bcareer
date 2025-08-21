@ModelType CompetencySheetViewModel

@For i As Integer = 0 To Model.コンピテンシー一覧.Count - 1
    @Code
        ViewBag.indexI = i
        Dim indexI = i
    End Code
    @Html.HiddenFor(Function(m) m.コンピテンシー一覧(indexI).No)
    @Html.HiddenFor(Function(m) m.コンピテンシー一覧(indexI).コンピテンシーコード)
    @For j As Integer = 0 To Model.コンピテンシー一覧(i).達成目標一覧.Count - 1
        @Code
            ViewBag.indexJ = j
            Dim indexJ = j
        End Code
        @Html.HiddenFor(Function(m) m.コンピテンシー一覧(indexI).達成目標一覧(indexJ).No)
        @Html.HiddenFor(Function(m) m.コンピテンシー一覧(indexI).達成目標一覧(indexJ).Index)
        @If j = 0 Then
            @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                <!-- 目標設定 -->
                @Html.Partial("_CompetencySheetBodyPlan")
                <!-- 目標コメント -->
                @Html.Partial("_CompetencySheetBodyPlanComment")
                <!-- 達成基準 -->
                @Html.Partial("_CompetencySheetBodyCheckGrade")
                <!-- 目標達成と振り返り -->
                @Html.Partial("_CompetencySheetBodyCheckComment")
            </tr>
        Else
            @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If">
                <!-- 達成基準 -->
                @Html.Partial("_CompetencySheetBodyCheckGrade")
            </tr>
        End If
    Next
Next
