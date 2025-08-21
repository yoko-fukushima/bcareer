@ModelType TargetSheetViewModel
@Code
    ' ラムダ内で繰り返し変数を利用すると予期しないエラーが発生する警告が出力されたため定義
    Dim indexI = ViewBag.indexI
    Dim itemModel As TargetViewModel = Model.目標一覧(indexI)
End Code

@If Model.Status >= G.TARGET_STATUS_01_PLAN Then
    @If Model.D.editBossPlan And Model.OnlyDisplay = False Then
        @<!-- 編集可能 -->
        @<td class="t-barR t-pre">
            @Html.CustomTextAreaFor(Function(m) Model.目標一覧(indexI).共通コメント, rows:=10, cols:=10, clazz:="fix-height w100")
            @Html.CustomValidationMessageFor(Function(m) Model.目標一覧(indexI).共通コメント)
        </td>
    Else
        @<!-- 編集不可 -->
        @<!-- 空白を表示のため、スペースや改行は禁止 -->
        @<td class="t-barR t-pre">@Model.目標一覧(indexI).共通コメント</td>
    End If
End If

