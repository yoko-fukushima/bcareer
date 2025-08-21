@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td class="t-midashi2">習得標準期間</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @<td>
        @stage.標準期間
    </td>
Next
