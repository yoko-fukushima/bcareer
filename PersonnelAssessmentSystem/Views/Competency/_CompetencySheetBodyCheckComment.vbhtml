@ModelType CompetencySheetViewModel

@Code
    Dim indexI = ViewBag.indexI
    Dim indexJ = ViewBag.indexJ
    Dim itemModel As CompetencyViewModel = Model.コンピテンシー一覧(indexI)
    Dim count As Integer = itemModel.達成目標一覧.Count
End Code

@If Model.Status >= G.COMPETENCY_STATUS_05_CHECK Then
    @If Model.D.editSelfGrade And Not Model.OnlyDisplay Then
        @<!-- 編集の場合 -->
        @<td rowspan="@count" class="t-barL t-left">
            @Html.CustomTextAreaFor(Function(m) m.コンピテンシー一覧(indexI).評価対象者コメント, rows:=10, clazz:="follow_parent_height")
            @Html.CustomValidationMessageFor(Function(m) m.コンピテンシー一覧(indexI).評価対象者コメント)
        </td>

    Else
        @<!-- 閲覧の場合 -->
        @<!-- 空白を表示のため、スペースや改行は禁止 -->
        @<td rowspan="@count" class="t-barL t-left t-pre">@itemModel.評価対象者コメント</td>
    End If
    @<td rowspan="@count" class="t-barR t-look">
        <span class="self-avg-grade" id="self-avg-grade-@(indexI)">@itemModel.自己評価</span>
    </td>
End If

@If Model.Status >= G.COMPETENCY_STATUS_06_CHECK_END Then
    @If Not Model.評価公開 And PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
        @<!-- 閲覧不可の場合 -->
        @<td rowspan="@count" class="t-left t-yellow">-</td>
        @<td rowspan="@count" class="t-yellow t-look">-</td>

    ElseIf Model.D.editBossGrade And Not Model.OnlyDisplay Then
        @<!-- 編集の場合 -->
        @<td rowspan="@count" class="t-left t-yellow">
            @Html.CustomTextAreaFor(Function(m) m.コンピテンシー一覧(indexI).二次評価者コメント, rows:=10, clazz:="follow_parent_height")
            @Html.CustomValidationMessageFor(Function(m) m.コンピテンシー一覧(indexI).二次評価者コメント)
        </td>
        @<td rowspan="@count" class="t-yellow t-look">
            <span class="boss-avg-grade" id="boss-avg-grade-@(indexI)">@itemModel.二次評価者評価</span>
        </td>

    Else
        @<!-- 閲覧の場合 -->
        @<!-- 空白を表示のため、スペースや改行は禁止 -->
        @<td rowspan="@count" class="t-left t-yellow t-pre">@itemModel.二次評価者コメント</td>
        @<td rowspan="@count" class="t-yellow t-look">
            <span class="boss-avg-grade" id="boss-avg-grade-@(indexI)">@itemModel.二次評価者評価</span>
        </td>
    End If
End If