@ModelType CareerPathTablePageViewModel

<tr class="t-medal">
    <td scope="col" class="border2">&nbsp;</td>
    <td scope="col" class="border2">&nbsp;</td>
    @For Each stage In Model.キャリアパス.ステージ一覧
        @Code
            Dim alt = "stage" + stage.ステージコード.ToString
            ViewBag.careerpathStageCode = stage.ステージコード
        End Code
        @<td scope="col" alt="@(alt)">
            @Html.Partial("Parts/_CareerpathGetStageImage")
        </td>
    Next
</tr>
