@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td class="t-midashi2">組織での格付</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @<td>
        @stage.組織での格付
    </td>
Next