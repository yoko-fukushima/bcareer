@ModelType HomeViewModel
@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

@If Model.Progress IsNot Nothing Then
    @Code
        Dim half = G.HALF_FIRST
        If Model.Progress.目標管理_下期進捗 >= 1 Then
            half = G.HALF_SECOND
        End If

        Dim targetUrl = Url.Action("TargetSheet", "Target", New With {.i = Model.Progress.AssessmentEmployeeId, .h = half})
        Dim competencyUrl = Url.Action("CompetencySheet", "Competency", New With {.i = Model.Progress.AssessmentEmployeeId})
    End Code

    @<section class="l-contents-wrapp">
        <div class="l-wrapp-colomn">
            @If (half = G.HALF_FIRST And Model.Progress.目標管理_上期進捗 >= TargetStatus._01_Plan) Or (half = G.HALF_SECOND And Model.Progress.目標管理_下期進捗 >= TargetStatus._01_Plan) Then
                @<div class="btn-banner_short green">
                    <a href="@targetUrl">
                        <img src="/img/svg/flag-2822_10318957-0d35-4228-87ad-39528322ca83_w.svg" /><p>@(User.Identity.GetName())さんの<br>目標はこちら</p>
                    </a>
                </div>
            End If
            @If Model.Progress.コンピテンシー評価フラグ And Model.Progress.コンピテンシー進捗 >= CompetencyStatus._01_Plan Then
                @<div Class="btn-banner_short green">
                    <a href="@competencyUrl">
                        <img src="/img/svg/move-hand-1539_5430f9eb-95ff-4aaa-a59b-62a6acba5eee_w.svg" /> <p>@(User.Identity.GetName())さんの<br>コンピテンシーはこちら</p>
                    </a>
                </div>
            End If
        </div>
        <div class="l-wrapp-colomn" style="margin-top: 15px;">
            <div class="btn-banner_short green">
                <a href="@Url.Action("Evaluate", "EvaluateSkillMap", New With {.self = 0, .type = 1})">
                    <img src="/img/svg/スキルマップアイコン.svg" /><p>@(User.Identity.GetName())さんの<br>スキルマップはこちら</p>
                </a>
            </div>
        </div>
    </section>
Else
    @<section class="l-contents-wrapp">
        <div class="l-wrapp-colomn" style="margin-top: 15px;">
            <div class="btn-banner_short green">
                <a href="@Url.Action("Evaluate", "EvaluateSkillMap", New With {.self = 0, .type = 1})">
                    <img src="/img/svg/スキルマップアイコン.svg" /><p>@(User.Identity.GetName())さんの<br>スキルマップはこちら</p>
                </a>
            </div>
        </div>
    </section>
End If
