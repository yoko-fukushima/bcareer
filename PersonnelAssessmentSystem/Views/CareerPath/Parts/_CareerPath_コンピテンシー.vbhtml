@ModelType CareerPathTablePageViewModel

@Code
    Dim i As Integer = 0
End Code

<td class="drag-handle t-midashi2" style="height: 300px;cursor: grab;">&#x2630;</td>
<td class="t-vertical" style="height: 300px;"><p>コンピテンシー</p></td>

@For Each stage In Model.キャリアパス.ステージ一覧
    @<td>
        @For i = 0 To Model.キャリアパス.最大コンピテンシー数 - 1
            @Code
                Dim clazz = ""
                If i Mod 2 = 0 Then
                    clazz = "t-bluecell"
                End If
                Dim divHeight = "height: " & 300 / Model.キャリアパス.最大コンピテンシー数 & "px;"
            End Code
            @<div class="competency-item @(clazz)" style="@(divHeight)">
                @If stage.コンピテンシー一覧.Count > i Then
                    @stage.コンピテンシー一覧(i).項目名
                Else
                    @<td></td>
                End If
            </div>
        Next
    </td>
Next
