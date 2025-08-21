@ModelType CareerPathTablePageViewModel

<tr>
    <th scope="col">&nbsp;</th>
    <th scope="col">&nbsp;</th>
    @For Each stage In Model.キャリアパス.ステージ一覧
        @Code
            Dim clazz = "s" + stage.ステージコード.ToString
        End Code
        @<th scope="col">
            <div class="bar-stage @(clazz)"></div>
        </th>
    Next
</tr>

<tr class="t-medal">
    <td scope="col" class="border0">&nbsp;</td>
    <td scope="col" class="border0">&nbsp;</td>
    @For Each stage In Model.キャリアパス.ステージ一覧
        @Code
            Dim alt = "stage" + stage.ステージコード.ToString
            Dim clazz = "red" + stage.ステージコード.ToString
        End Code
        @<td scope="col" alt="@(alt)" class="@(clazz)"></td>
    Next
</tr>

<tr class="t-stageing">
    <td scope="col" class="border0"></td>
    <td scope="col" class="border0"></td>
    @For Each stage In Model.キャリアパス.ステージ一覧
        @<td scope="col">@(stage.ステージタイトル)</td>
    Next
</tr>