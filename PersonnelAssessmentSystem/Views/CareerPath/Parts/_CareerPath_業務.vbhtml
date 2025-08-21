@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td class="t-midashi2">具体的なスキル例</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @<td class="t-pre">@stage.業務</td>
Next
