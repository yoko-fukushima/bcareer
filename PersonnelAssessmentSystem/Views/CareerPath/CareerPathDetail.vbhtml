@ModelType CareerPathDetailViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 4
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Html.Partial("_MessagePartial")

    @Using Html.CustomBeginForm("CareerPathDetail", "CareerPath", method:=FormMethod.Get, id:="careerpath-select-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazz:="combobox")
            @Url.ButtonJS("検索", "", clazz:="btn-default mar-l-40")
        </div>
    End Using

    <section class="l-contents-wrapp">

        @Html.Partial("CareerPath/_CareerPathTabPartial", Model.CareerPathId)

        <div class="l-midashi">
            <p>@Model.キャリアパスタイトル</p>
        </div>

        <h2 class="t-title">キャリアパス設定</h2>

        <div class="t-wrapper">
            <h3 class="t-subtitle">概要</h3>
            <table class="t-detail">
                <tr>
                    <th>コード</th>
                    <td>@Model.キャリアパス.キャリアパスコード</td>
                </tr>
                <tr>
                    <th>キャリアパス名</th>
                    <td>@Model.キャリアパス.キャリアパス名</td>
                </tr>
                <tr>
                    <th>ステージ数</th>
                    <td>@(Model.キャリアパス.ステージ一覧.Count)ステージ</td>
                </tr>
                <tr>
                    <th>総合評価回数</th>
                    <td>
                        @(Model.キャリアパス.評価期間設定.評価回数設定)回 <br />
                    </td>
                </tr>
                <tr>
                    <th>評価期間</th>
                    <td>
                        <div class="m-text">1回目: @(Model.キャリアパス.評価期間設定.上期開始月_1回目)月～@(Model.キャリアパス.評価期間設定.下期開始月_1回目)月</div>
                        @If Model.キャリアパス.評価期間設定.評価回数設定 = 2 Then
                            @<div class="m-text">2回目: @(Model.キャリアパス.評価期間設定.上期開始月_2回目)月～@(Model.キャリアパス.評価期間設定.下期開始月_2回目)月</div>
                        End If
                    </td>
                </tr>
                <tr>
                    <th>評価対象</th>
                    <td>
                        @If Model.キャリアパス.評価設定.評価対象.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                            @<div class="m-text">目標評価上期</div>
                            @<div class="m-text">目標評価下期</div>
                        Else
                            @<div class="m-text">目標評価</div>
                        End If
                        @If Model.キャリアパス.評価設定.評価対象.コンピテンシー評価フラグ Then
                            @<div class="m-text">コンピテンシー</div>
                        End If

                        @If Model.キャリアパス.評価設定.評価対象.コアバリュー評価フラグ Then
                            @<div class="m-text">コアバリュー</div>
                        End If
                    </td>
                </tr>
                @If Model.キャリアパス.評価設定.評価対象.コアバリュー評価フラグ Then
                    @<tr>
                        <th>コアバリュー</th>
                        <td>
                            @If Model.キャリアパス.評価設定.コアバリュー.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
                                @<div class="m-text">固定評価</div>
                            ElseIf Model.キャリアパス.評価設定.コアバリュー.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
                                @<div class="m-text">360度評価</div>
                            End If
                        </td>
                    </tr>
                End if
            </table>
        </div>


        @If Model.キャリアパス.評価設定.評価対象.コアバリュー評価フラグ Then
            @<div class="t-wrapper">
                <h3 class="t-subtitle">コアバリュー</h3>
                <table class="t-detail">
                    <tr>
                        <th>コアバリュー数</th>
                        <td>
                            @if Model.コアバリュー目標一覧.Count = 0 Then
                                @<div class="warning flex">
                                    未設定です。
                                    @Url.Button("設定を変更する", "CoreValue", "CorpCoreValue", options:=New With {.YearEvaluationCount = String.Format("{0}-{1}", Model.キャリアパス.年度, Model.キャリアパス.評価回数)}, clazz:="mar-l-20", isOpenTab:=True)
                                    をクリックして設定を完了してください。
                                </div>
                            Else
                                @<div class="flex">
                                    @(Model.コアバリュー目標一覧.Count)個
                                    @Url.Button("設定を変更する", "CoreValue", "CorpCoreValue", options:=New With {.YearEvaluationCount = String.Format("{0}-{1}", Model.キャリアパス.年度, Model.キャリアパス.評価回数)}, clazz:="mar-l-20", isOpenTab:=True)
                                </div>
                            End If
                        </td>
                    </tr>
                    <tr>
                        <th>コアバリュータイトル</th>
                        <td class="number">
                            <ol>
                                @For Each coreValue In Model.コアバリュー目標一覧
                                    @<li>@coreValue.タイトル</li>
                                Next
                            </ol>
                        </td>
                    </tr>
                </table>
            </div>
        End If

        <div class="t-wrapper">
            <h3 class="t-subtitle">支払</h3>
            <table class="t-detail">
                <tr>
                    <th>賞与計算方法</th>
                    <td>
                        @If Model.キャリアパス.会計設定.賞与支払い方法 = G.BONUS_TYPE_TABLE Then
                            @<text>テーブル</text>
                        Else
                            @<text>基本給×@(Model.キャリアパス.会計設定.賞与支払い月数)カ月分</text>
                        End If
                    </td>
                </tr>
                <tr>
                    <th>賞与支払</th>
                    <td>
                        @If Model.キャリアパス.会計設定.賞与支払い方法 = G.BONUS_TYPE_MONTH Then
                            @<div style="margin-bottom: 5px">
                                @If Model.キャリアパス.会計設定.賞与月数1回目支払 Then
                                    @<text>1回目賞与: ○</text>
                                Else
                                    @<text>1回目賞与: ー</text>
                                End If
                            </div>
                            @<div style="margin-bottom: 5px">
                                @If Model.キャリアパス.会計設定.賞与月数2回目支払 Then
                                    @<text>2回目賞与: ○</text>
                                Else
                                    @<text>2回目賞与: ー</text>
                                End If
                            </div>
                        Else
                            @<div style="margin-bottom: 5px">
                                @If Model.キャリアパス.会計設定.賞与上期支払 Then
                                    @<text>上期賞与: ○</text>
                                Else
                                    @<text>上期賞与: ー</text>
                                End If
                            </div>
                            @<div style="margin-bottom: 5px">
                                @If Model.キャリアパス.会計設定.賞与下期支払 Then
                                    @<text>下期賞与: ○</text>
                                Else
                                    @<text>下期賞与: ー</text>
                                End If
                            </div>
                        End If
                    </td>
                </tr>
                <tr>
                    <th>賞与支払備考<br />(PDFに記載されます)</th>
                    <td>
                        <div class="m-text">1回目支払: @(Model.キャリアパス.会計設定.賞与1支給メモ)</div>
                        <div class="m-text">2回目支払: @(Model.キャリアパス.会計設定.賞与2支給メモ)</div>
                    </td>
                </tr>
            </table>
        </div>

        <hr />

        <h2 class="t-title">ステージ別設定</h2>
        @For Each stage In Model.キャリアパス.ステージ一覧
            @<div class="t-wrapper">
                <h3 class="t-subtitle">@stage.ステージタイトル</h3>
                <table class="t-detail">
                    <tr>
                        <th>ステージ名</th>
                        <td>@stage.ステージ名</td>
                    </tr>
                    <tr>
                        <th>コンピテンシー数</th>
                        <td>
                            @If stage.設定コンピテンシー数 = 0 Then
                                @<div class="warning flex">
                                    未設定です。
                                    @Url.Button("設定する", "Stage", "CareerPathStage", options:=New With {Model.CareerPathId, .stageCode = stage.ステージコード, .tabIndex = 2}, clazz:="red", isOpenTab:=True)
                                    をクリックして設定を完了してください。
                                </div>
                            Else
                                @<div class="flex">
                                    @(stage.設定コンピテンシー数)個
                                    @Url.Button("設定を変更する", "Stage", "CareerPathStage", options:=New With {Model.CareerPathId, .stageCode = stage.ステージコード, .tabIndex = 2}, clazz:="mar-l-20", isOpenTab:=True)
                                </div>
                            End If
                        </td>
                    </tr>
                    <tr>
                        <th>コンピテンシー項目名</th>
                        <td class="number">
                            <ol>
                                @For Each comp In stage.コンピテンシー一覧
                                    @If comp.コンピテンシー項目Id IsNot Nothing Then
                                        @<li class="m-text m-border">@comp.項目名</li>
                                    End If
                                Next
                            </ol>
                        </td>
                    </tr>
                    <tr>
                        <th>ウェイト</th>
                        <td>
                            @If stage.ウエイト合計 <> 100 Then
                                @<div class="warning flex">
                                    未設定です。
                                    @Url.Button("設定する", "Stage", "CareerPathStage", options:=New With {Model.CareerPathId, .stageCode = stage.ステージコード, .tabIndex = 3}, clazz:="red", isOpenTab:=True)
                                    をクリックして設定を完了してください。
                                </div>
                            Else
                                @If Model.キャリアパス.評価設定.評価対象.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                                    @<div class="m-text ">
                                        上期目標: @(stage.ウエイト.個人目標_上期_ウェイト)%
                                    </div>
                                    @<div class="m-text">
                                        下期目標: @(stage.ウエイト.個人目標_下期_ウェイト)%
                                    </div>
                                Else
                                    @<div class="m-text">
                                        目標: @(stage.ウエイト.個人目標_下期_ウェイト)%
                                    </div>
                                End If
                                @If Model.キャリアパス.評価設定.評価対象.コンピテンシー評価フラグ Then
                                    @<div class="m-text">
                                        コンピテンシー: @(stage.ウエイト.コンピテンシー_ウェイト)%
                                    </div>
                                End If
                                @If Model.キャリアパス.評価設定.評価対象.コアバリュー評価フラグ Then
                                    @<div class="m-text">
                                        コアバリュー: @(stage.ウエイト.コアバリュー_ウェイト)%
                                    </div>
                                End If
                            End If
                        </td>
                    </tr>
                </table>
            </div>
        Next

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>

        @If Not (Model.キャリアパス.年度 = 0 And Model.キャリアパス.キャリアパスコード = 1) Then
            @<div class="flex-center">
                <div id="create-annual-data" class="">
                    <p class="l-note">
                        「削除」ボタンを押すと、設定したキャリアパスが全て削除されます。<br />
                        キャリアパスを利用して評価を開始している場合は、この操作は実施できません。
                    </p>
                    @Using Html.CustomBeginForm("DeleteCareerPath", "CareerPath")
                        @Html.HiddenFor(Function(m) m.CareerPathId)
                        @<div class="flex-center">
                            @Url.ButtonJS("削除", "", clazz:="black-dark", id:="delete-button")
                        </div>
                    End Using
                </div>
            </div>
        End If
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath/careerpath-detail.js" charset="UTF-8"></script>
End Section

@section css
    <style>
        .t-title {
            margin: auto;
            margin-bottom: 20px;
            width: 80%;
        }

        .t-subtitle {
            margin: 5px auto;
            font-size: 1.1rem;
        }

        .t-wrapper {
            margin: auto;
            margin-bottom: 50px;
            width: 80%;
        }

        .m-text {
            margin-bottom: 5px;
        }

        td, tr {
            border: 1px solid black;
        }

        td {
            background-color: white;
            font-size: 1.2rem;
        }

        th {
            background-color: #e4e4e4;
            width: 30%;
        }

        hr {
            margin: 50px auto;
            width: 80%;
        }

        .warning {
            color: #ca3935;
        }

        .flex {
            display: flex;
            align-items: center;
        }

        .number ol {
            counter-reset: count 0;
        }

        .number li:before {
            content: "(" counter(count) ") ";
            counter-increment: count 1;
        }
    </style>
End Section
