@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td class="t-midashi2">
    @Model.キャリアパス.表示設定.拡張タイトル5
</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @<td class="t-pre">@stage.拡張5</td>
Next
