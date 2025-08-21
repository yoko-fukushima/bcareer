@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td class="t-midashi2">
    <p>プレーヤーと<br />マネージメント比</p>
</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @<td>
        @stage.プレマネ比
    </td>
Next