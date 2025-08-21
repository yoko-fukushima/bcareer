@ModelType GeneralCareerPathViewModel

<div class="l-top-graphbar">
    <div class="l-top-grapfbar_in tab-group" style="height:150px;padding-top: 0px">
        <ul class="g-bar-wrapp" style="justify-content: unset;">
            @Code
                Dim targetStage As Object = Nothing
                Dim classS As String = ""
                Dim altStage As String = ""
                Dim isActive As String = ""

                For Each stage In Model.CareerPath.キャリアパス.ステージ一覧
                    If stage.ステージコード.ToString() = Model.StageChoose Then
                        targetStage = stage
                        ViewBag.careerpathStageCode = stage.ステージコード
                        classS = "s" + stage.ステージコード.ToString()
                        altStage = stage.ステージタイトル
                        If stage.ステージコード = Model.CareerPath.期初ステージ Then
                            isActive = "is-active"
                        End If
                        Exit For
                    End If
                Next
            End Code
            @If targetStage IsNot Nothing Then
                @<li class="tab @isActive" alt="@altStage">
                    <div class="g-bar">
                        <div class="thebar @classS"></div>
                    </div>
                    <div class="g-info">
                        @Html.Partial("GeneralParts/_CareerpathGetStageImage")
                        <p><span>@targetStage.ステージタイトル</span></p>
                    </div>
                </li>
            End If
        </ul>
    </div>
</div>
