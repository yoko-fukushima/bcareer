@ModelType TargetSheetViewModel
@Code
    ' ラムダ内で繰り返し変数を利用すると予期しないエラーが発生する警告が出力されたため定義
    Dim indexI = ViewBag.indexI
    Dim itemModel As TargetViewModel = Model.目標一覧(indexI)
End Code

@If Model.Status >= G.TARGET_STATUS_05_CHECK Then
    @If Model.D.editSelfGrade And Not Model.OnlyDisplay Then
        @<!-- 編集可能 -->
        @<td class="text-center">
            @Html.CustomTextAreaFor(Function(m) Model.目標一覧(indexI).評価対象者コメント, rows:=10, cols:=30, clazz:="fix-height")
            @Html.CustomValidationMessageFor(Function(m) Model.目標一覧(indexI).評価対象者コメント)
        </td>
        @<!-- ワークアラウンド: ドロップダウンリストに配列要素を参照すると初期参照ができない -->
        @<td class="">
            <input type="hidden" class="target-id" value="@(Model.目標一覧(indexI).TargetId)" />
            @Html.CustomDropDownListFor(Function(m) Model.目標一覧(indexI).評価対象者評価グレード, FormatUtil.ConvertList(Model.グレード一覧, Model.目標一覧(indexI).評価対象者評価グレード), optionlLabel:="-", clazz:="self-grade fix-height")
        </td>
    Else
        @<!-- 編集不可 -->
        @<!-- 空白を表示のため、スペースや改行は禁止 -->
        @<td class="t-pre">@itemModel.評価対象者コメント</td>
        @<td class="">
            @Code
                Dim 自己達成度 = Model.グレード一覧.Find(Function(a) a.Value = itemModel.評価対象者評価グレード)
                Dim 自己達成度表示 = "-"
                If 自己達成度 IsNot Nothing Then
                    自己達成度表示 = 自己達成度.Text
                End If
            End Code
            @(自己達成度表示)
        </td>
    End If
End If

