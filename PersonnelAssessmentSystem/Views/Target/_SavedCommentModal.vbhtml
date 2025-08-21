@ModelType TargetSheetViewModel

<div id="screenLock" class="viewModalScreenLock" onclick="page.finishModalComment(event,'screenLock')">
    <div id="modalEl" class="viewModalComment">
        <div class="viewModalHead">
            <label style="width:100%">目標達成と振り返り</label>
        </div>

        <div id="divModalTab" class="viewModalTableDiv" style="height: calc(100% - 100px);">
            <div id="tablePrent" class="viewModalTableParent">
                @If Model.FlagTargetComment AndAlso Model.SavedCommentList.Count > 0 Then
                    @<table id="saved-comment-table">
                        <thead>
                            <tr>
                                <th rowspan="1" style="width: 5%;"></th>
                                <th rowspan="1" style="width: 45%;">@Model.キャリアパスタイトル 個人目標</th>
                                <th colspan="2">目標達成と振り返り</th>
                            </tr>
                            <tr>
                                <th class="highlight"></th>
                                <th class="highlight">具体的目標</th>
                                <th class="highlight">自己評価・振り返り</th>
                                <th class="highlight">達成度</th>
                            </tr>
                        </thead>
                        <tbody>
                            @For i As Integer = 0 To Model.SavedCommentList.Count - 1
                                @<tr>
                                    <td class="center">@Model.SavedCommentList(i).目標No</td>
                                    <td>@Model.SavedCommentList(i).目標設定具体的目標</td>
                                    <td>@Model.SavedCommentList(i).評価対象者コメント</td>
                                    <td class="center">@Model.SavedCommentList(i).名前</td>
                                </tr>
                            Next
                        </tbody>
                    </table>
                End If
                <div Class="l-lslimtable-wrapp">
                    <table Class="target-evaluation">
                        <tr>
                            <th colspan="3" Class="t-red">自己評価</th>
                        </tr>
                        <tr>
                            <th> 主な成果</th>
                            <th class="t-black t-barL">振り返りと今後の目標</th>
                            <th> 最終評価点</th>
                        </tr>
                        <tr>
                            <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.自己成長コメント)</td>
                            <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.自己課題コメント)</td>
                            <td class="" id="self-final-grade">@Model.自己最終評価</td>
                        </tr>
                    </table>
                </div>
                <div Class="l-lslimtable-wrapp">
                    <table Class="target-evaluation">
                        <tr>
                            <th colspan="2" Class="t-red">一次評価者</th>
                        </tr>
                        <tr>
                            <th> コメント</th>
                            <th class="">最終評価点</th>
                        </tr>
                        <tr>
                            <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.一次評価者コメント)</td>
                            <td class="t-eva">@Model.一次評価者最終評価</td>
                        </tr>
                    </table>
                </div>

                <div Class="l-lslimtable-wrapp">
                    <table Class="target-evaluation">
                        <tr>
                            <th colspan="2" Class="t-red">二次評価者</th>
                        </tr>
                        <tr>
                            <th> コメント</th>
                            <th class="">最終評価点</th>
                        </tr>
                        <tr>
                            <td class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.二次評価者コメント)</td>
                            <td class="t-eva">@Model.二次評価者最終評価</td>
                        </tr>
                    </table>
                </div>
            </div>
            <div id="divModalBtn" Class="viewModalButtonDiv">
                <Button id="btnClose" onclick="page.finishModalComment(event,'screenLock')" Class="btn btn-default" style="height:37px;margin-right: 10px;">閉じる</Button>
            </div>
        </div>
    </div>
</div>
