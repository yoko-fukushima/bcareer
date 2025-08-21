@ModelType HomeViewModel
@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

<section class="l-contents-wrapp">
    <div class="l-top-careerpath">
        <div class="l-top-ttl-wrapp">
            <h3>
                <img src="/img/svg/sales-performance-up-2504_4d4a7eea-006f-486a-ac7a-3df6faf48d67.svg" />キャリアパスプラン
            </h3>
            <div class="btn-framed">              
                <a href="#" id="general-print-button"
                   data-url="@Url.Action("GeneralCareerPathPrint", "CareerPath", New With {Key .careerPathId = Model.CareerPathId})"
                   target="_blank">プリントアウト</a>
            </div>
            <div class="btn-framed">
                <a href="@Url.Action("CareerPath", "CareerPath", New With {.careerPathId = User.Identity.GetCareerPathId})">全体像を見る</a>
            </div>
        </div>

        <div class="l-whitebox">
            @If Model.CareerPath Is Nothing Then
                @<text>評価が開始されていません。</text>
            Else
                @<div Class="l-top-careerpath_left">
                    @Html.Partial("_GeneralCareerpathLeftGraphbar")
                    @Html.Partial("_GeneralCareerpathLeftStageinfo")
                </div>
                @If Model.CareerPath.期初ステージ IsNot Nothing Then
                    @<div Class="l-top-careerpath_right">
                        @Html.Partial("_GeneralCareerpathRightYourstage")
                    </div>
                End If

            End If
        </div><!-- /whitebox -->
    </div><!-- /l-contents-wrapp -->
</section>
