@ModelType GeneralCareerPathViewModel
@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

<section class="l-contents-wrapp">
    <div class="l-whitebox" style="padding: 20px 30px;">
        @If Model Is Nothing Then
            @<text>評価が開始されていません。</text>
        Else
            @<div Class="l-top-careerpath">
                @Html.Partial("GeneralParts/_GeneralCareerPathHeader")
            </div>
            @<div Class="l-top-careerpath_left">
                @Html.Partial("GeneralParts/_GeneralCareerpathLeftGraphbar")
                @Html.Partial("GeneralParts/_GeneralCareerpathLeftStageinfo")
            </div>
            @If Model.CareerPath.期初ステージ IsNot Nothing Then
                @<div Class="l-top-careerpath_right" style="width: 28%;">
                    @Html.Partial("GeneralParts/_GeneralCareerpathRightYourstage")
                </div>
            End If

        End If
    </div><!-- /whitebox -->
</section>
