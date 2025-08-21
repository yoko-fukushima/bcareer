@ModelType HomeViewModel

<div class="l-top-graphbar">
    <div class="l-top-grapfbar_in tab-group">
        <ul class="g-bar-wrapp">
            @For Each stage In Model.Careerpath.キャリアパス.ステージ一覧
                @Code
                    ViewBag.careerpathStageCode = stage.ステージコード
                    Dim classS = "s" + stage.ステージコード.ToString
                    Dim altStage = stage.ステージタイトル
                    Dim isActive = ""
                    If stage.ステージコード = Model.Careerpath.期初ステージ Then
                        isActive = "is-active"
                    End If
                End Code
                @<li class="tab @isActive" alt="@altStage">
                    <div class="g-bar">
                        <div class="thebar @classS"></div>
                    </div>
                    <div class="g-info">
                        @Html.Partial("Parts/_CareerpathGetStageImageHome")
                        <p><span>@stage.ステージタイトル</span></p>
                        <div class="g-subinfo">
                            @If Model.Careerpath.キャリアパス.表示設定.組織での格付表示 Then
                                @<p>@stage.組織での格付</p>
                            End If
                            @If Model.Careerpath.キャリアパス.表示設定.年収レンジ表示 Then
                                @<p>@stage.年収レンジ</p>
                            End If
                        </div>
                    </div>
                </li>
            Next
        </ul>
    </div>
</div>
