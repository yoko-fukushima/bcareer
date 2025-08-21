@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td class="t-midashi2">
    <p>年収</p>
    <span></span>
</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @<td>
        @stage.年収レンジ
        @If Not String.IsNullOrWhiteSpace(stage.年収備考) Then
            @<br />
            @stage.年収備考
        End If
    </td>
Next
