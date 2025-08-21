@ModelType TargetSheetViewModel

@If Model.D.header = DisplayHeader.Plan Then
    @<tr>
        <th colspan="7" Class="t-red t-barR">@(Model.キャリアパスタイトル) 個人目標</th>
    </tr>
    @<tr>
        <th colspan="6" Class="t-grey">目標設定</th>
        <th Class="t-grey t-barR">目標コメント</th>
    </tr>
    @<tr>
        <th colspan="2"> 役割・所属機能</th>
        <th Class="">具体的目標</th>
        <th Class="">達成基準</th>
        <th Class="">手段・手法</th>
        <th Class="">ウエイト</th>
        <th Class="t-barR">上長コメント</th>
    </tr>

ElseIf Model.D.header = DisplayHeader.SelfCheck Then
    @<tr>
        <th colspan="7" Class="t-red t-barR">@(Model.キャリアパスタイトル) 個人目標</th>
        <th colspan="2" Class="t-red">目標達成と振り返り</th>
    </tr>
    @<tr>
        <th colspan="6" Class="t-grey">目標設定</th>
        <th Class="t-grey t-barR">目標コメント</th>
        <th colspan="2"> 自己評価</th>
    </tr>
    @<tr>
        <th colspan="2" Class="">役割・所属機能</th>
        <th Class="">具体的目標</th>
        <th Class="">達成基準</th>
        <th Class="">手段・手法</th>
        <th Class="">ウエイト</th>
        <th Class="t-barR">上長コメント</th>
        <th Class="">自己評価・振り返り</th>
        <th Class="">達成度</th>
    </tr>

ElseIf Model.D.header = DisplayHeader.All Then
    @<tr>
        <th colspan="7" Class="t-red t-barR">@(Model.キャリアパスタイトル) 個人目標</th>
        <th colspan="4" Class="t-red">目標達成と振り返り</th>
    </tr>
    @<tr>
        <th colspan="6" Class="t-grey">目標設定</th>
        <th Class="t-grey t-barR">目標コメント</th>
        <th colspan="2" Class="t-grey">自己評価</th>
        <th colspan="2" Class="t-black t-barL">上長評価</th>
    </tr>
    @<tr>
        <th colspan="2"> 役割・所属機能</th>
        <th Class="">具体的目標</th>
        <th Class="">達成基準</th>
        <th Class="">手段・手法</th>
        <th Class="">ウエイト</th>
        <th Class="t-barR">上長コメント</th>
        <th Class="">自己評価・振り返り</th>
        <th Class="">達成度</th>
        <th Class="t-barL">上長評価</th>
        <th Class="">評価</th>
    </tr>
End If

