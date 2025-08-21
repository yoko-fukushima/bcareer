@ModelType CompetencySheetViewModel

@Code
    Dim indexI = ViewBag.indexI
    Dim indexJ = ViewBag.indexJ
    Dim itemModel As CompetencyViewModel = Model.コンピテンシー一覧(indexI)
    Dim subItemModel As CompetencyAchievementViewModel = itemModel.達成目標一覧(indexJ)
End Code

@If Model.Status >= G.COMPETENCY_STATUS_01_PLAN Then
    @<td class="t-barL t-left">@subItemModel.理想的な行動</td>
    @If Model.Status >= G.COMPETENCY_STATUS_05_CHECK Then
        @<td class="t-center">
            @If Model.D.editSelfGrade And Not Model.OnlyDisplay Then
                @<!-- 編集の場合 -->
                @Html.CustomDropDownListFor(Function(m) m.コンピテンシー一覧(indexI).達成目標一覧(indexJ).評価対象者評価グレード, FormatUtil.ConvertList(Model.グレード一覧, Model.コンピテンシー一覧(indexI).達成目標一覧(indexJ).評価対象者評価グレード), optionlLabel:="-", clazz:="self-grade self-grade-" + indexI.ToString())

            Else
                @<!-- 閲覧の場合 -->
                @Code
                    Dim 自己評価 = Model.グレード一覧.Find(Function(a) a.Value = subItemModel.評価対象者評価グレード)
                    Dim 自己評価表示 = "-"
                    If 自己評価 IsNot Nothing Then
                        自己評価表示 = 自己評価.Text
                    End If
                End Code
                @<span class="self-grade-@(indexI)">@(自己評価表示)</span>
            End If
        </td>
    End If
End If

@If Model.Status >= G.COMPETENCY_STATUS_06_CHECK_END Then
    @<td class="t-yellow t-center">
        @If Not Model.評価公開 And PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
            @<!-- 評価非公開の場合 -->
            @<span class="boss-grade-@(indexI)">-</span>

        ElseIf Model.D.editBossGrade And Not Model.OnlyDisplay Then
            @<!-- 編集の場合 -->
            @Html.CustomDropDownListFor(Function(m) m.コンピテンシー一覧(indexI).達成目標一覧(indexJ).二次評価者評価グレード, FormatUtil.ConvertList(Model.グレード一覧, Model.コンピテンシー一覧(indexI).達成目標一覧(indexJ).二次評価者評価グレード), optionlLabel:="-", clazz:="boss-grade boss-grade-" + indexI.ToString())

        Else
            @<!-- 閲覧の場合 -->
            @Code Dim 上長評価 = Model.グレード一覧.Find(Function(a) a.Value = subItemModel.二次評価者評価グレード)
                Dim 上長評価表示 = "-"
                If 上長評価 IsNot Nothing Then
                    上長評価表示 = 上長評価.Text
                End If
            End Code
            @<span class="boss-grade-@(indexI)">@(上長評価表示)</span>
        End If
    </td>
End If
