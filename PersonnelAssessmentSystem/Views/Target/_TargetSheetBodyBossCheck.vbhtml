@ModelType TargetSheetViewModel
@Code
    ' ラムダ内で繰り返し変数を利用すると予期しないエラーが発生する警告が出力されたため定義
    Dim indexI = ViewBag.indexI
    Dim itemModel As TargetViewModel = Model.目標一覧(indexI)
End Code

@If Model.Status >= G.TARGET_STATUS_06_CHECK_END Then
    @If Not Model.評価公開 And Model.IsSelf Then
        @<td>-</td>
        @<td>-</td>
    ElseIf Model.D.editBossGrade And Not Model.OnlyDisplay Then
        @<!-- 編集可能 -->
        @<td class="">
            @Html.CustomTextAreaFor(Function(m) Model.目標一覧(indexI).二次評価者コメント, rows:=10, cols:=10, clazz:="fix-height")
            @Html.CustomValidationMessageFor(Function(m) Model.目標一覧(indexI).二次評価者コメント)
        </td>
        @<!-- ワークアラウンド: ドロップダウンリストに配列要素を参照すると初期参照ができない -->
        @<td class="">
            @Html.CustomDropDownListFor(Function(m) Model.目標一覧(indexI).二次評価者評価グレード, FormatUtil.ConvertList(Model.グレード一覧, Model.目標一覧(indexI).二次評価者評価グレード), optionlLabel:="-", clazz:="boss-grade fix-height")
        </td>
    Else
        @<!-- 編集不可 -->
        @<!-- 空白を表示のため、スペースや改行は禁止 -->
        @<td class="t-pre">@Model.目標一覧(indexI).二次評価者コメント</td>
        @<td class="">
            @Code
                Dim 上長達成度 = Model.グレード一覧.Find(Function(a) a.Value = itemModel.二次評価者評価グレード)
                Dim 上長達成度表示 = "-"
                If 上長達成度 IsNot Nothing Then
                    上長達成度表示 = 上長達成度.Text
                End If
            End Code
            @(上長達成度表示)
        </td>
    End If
End If
