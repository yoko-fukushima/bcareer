@ModelType CareerPathTablePageViewModel

<td class="drag-handle t-midashi2" style="cursor: grab;">&#x2630;</td>
<td scope="col" class="t-midashi2">役割・責任</td>
@For Each stage In Model.キャリアパス.ステージ一覧
    @Code
        Dim clazz = "ill-" + stage.ステージコード.ToString
    End Code
    @<td class="@clazz">
        <p class="t-intile">@stage.ステージ名</p>
        <p class="t-pre">@stage.役割_責任</p>
    </td>
Next
