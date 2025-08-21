@ModelType CompetencySheetViewModel

@If Model.D.header = DisplayHeader.Plan Then
    @<tr>
        <th colspan="6" class="t-red">@(Model.キャリアパスタイトル) コンピテンシー（能力）</th>
    </tr>
    @<tr>
        <th colspan="4" class="t-grey">目標設定</th>
        <th class="t-barL t-grey">目標コメント</th>
        <th class="t-barL t-grey">達成基準</th>
    </tr>
    @<tr>
        <th></th>
        <th>コンピテンシー項目</th>
        <th>定義</th>
        <th>目標</th>
        <th class="t-barL">上長コメント</th>
        <th class="t-barL">理想的な行動</th>
    </tr>


ElseIf Model.D.header = DisplayHeader.SelfCheck Then
    @<tr>
        <th colspan="9" class="t-red">@(Model.キャリアパスタイトル) コンピテンシー（能力）</th>
    </tr>
    @<tr>
        <th colspan="4" class="t-grey">目標設定</th>
        <th class="t-barL t-grey">目標コメント</th>
        <th colspan="2" class="t-barL t-grey">達成基準</th>
        <th colspan="2" class="t-barL t-grey">目標達成と振り返り</th>
    </tr>
    @<tr>
        <th></th>
        <th>コンピテンシー項目</th>
        <th>定義</th>
        <th>目標</th>
        <th class="t-barL">上長コメント</th>
        <th class="t-barL">理想的な行動</th>
        <th>自己<br />評価</th>
        <th class="t-barL">自己目標・振り返り</th>
        <th>評価</th>
    </tr>


ElseIf Model.D.header = DisplayHeader.All Then
    @<tr>
        <th colspan="12" class="t-red">@(Model.キャリアパスタイトル) コンピテンシー（能力）</th>
    </tr>
    @<tr>
        <th colspan="4" class="t-grey">目標設定</th>
        <th class="t-barL t-grey">目標コメント</th>
        <th colspan="3" class="t-barL t-grey">達成基準</th>
        <th colspan="4" class="t-barL t-grey">目標達成と振り返り</th>
    </tr>
    @<tr>
        <th></th>
        <th>コンピテンシー項目</th>
        <th>定義</th>
        <th>目標</th>
        <th class="t-barL">上長コメント</th>
        <th class="t-barL">理想的な行動</th>
        <th>自己<br />評価</th>
        <th class="t-black">上長<br />評価</th>
        <th class="t-barL">自己評価・振り返り</th>
        <th>評価</th>
        <th colspan="2" class="t-barL t-black">上長からのコメントと評価</th>
    </tr>
End If
