@ModelType TargetSheetViewModel
@Code
    ' ラムダ内で繰り返し変数を利用すると予期しないエラーが発生する警告が出力されたため定義
    Dim indexI = ViewBag.indexI
    Dim itemModel As TargetViewModel = Model.目標一覧(indexI)
End Code

@If Model.Status >= G.TARGET_STATUS_01_PLAN Then
    @<td class="">@(indexI + 1)</td>
    @<td class="">
        <!-- view modelでrequireとしているためダミーデータを送る -->
        @Html.HiddenFor(Function(m) Model.目標一覧(indexI).役割)
        @If Model.D.editSelfPlan And Model.OnlyDisplay = False Then
            @<!-- 編集可能 -->
            @itemModel.役割
            @Url.Button("編集", "Target", "Target", options:=New With {.i = itemModel.TargetId})
        Else
            @<!-- 編集不可 -->
            @itemModel.役割
        End If
    </td>
    @<td class="">@itemModel.具体的目標</td>
    @<td class="">
        @For Each a In itemModel.達成度一覧
            @<div Class="goalset"><p><span>@a.名前</span>@a.達成基準</p></div>
        Next
    </td>
    @<td class="">@Model.目標一覧(indexI).手段_手法</td>
    @<td class="weight">
        @(itemModel.ウエイト)%
        @Html.HiddenFor(Function(m) Model.目標一覧(indexI).ウエイト)
    </td>
End If

