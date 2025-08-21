@ModelType CompetencySheetViewModel

@Code
    Dim indexI = ViewBag.indexI
    Dim itemModel As CompetencyViewModel = Model.コンピテンシー一覧(indexI)
    Dim count As Integer = itemModel.達成目標一覧.Count
End Code

@If Model.Status >= G.COMPETENCY_STATUS_01_PLAN Then
    @<td rowspan="@count" class="t-fwb t-center">
        <input type="hidden" class="item-count" value="@count" />
        @(indexI + 1)
    </td>
    @<td rowspan="@count">@itemModel.コンピテンシー項目名</td>
    @<td rowspan="@count" class="t-pre">@itemModel.コンピテンシー定義</td>
    @If Model.D.editSelfPlan And Not Model.OnlyDisplay Then
        @<!-- 編集の場合 -->
        @<td rowspan="@count" class="t-left">
            @Html.CustomTextAreaFor(Function(m) m.コンピテンシー一覧(indexI).目標, rows:=10, clazz:="w100")
            @Html.CustomValidationMessageFor(Function(m) m.コンピテンシー一覧(indexI).目標)
        </td>

    Else
        @<!-- 閲覧の場合 -->
        @<!-- 空白を表示のため、スペースや改行は禁止 -->
        @<td rowspan="@count" class="t-left t-pre">@itemModel.目標</td>
    End If
End If
