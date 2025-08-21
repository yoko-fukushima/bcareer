@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

@ModelType CompetencySheetViewModel

<div class="l-page-wrapp @If PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then @<text> notoppad</text> End If">

    @If PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
        @Html.Partial("Headers/_SelfProgressManagement")
    Else
        @Html.Partial("Headers/_BossProgressReview")
    End If

    <input type="hidden" id="CareerPathId" value="@(Model.CareerPathId)" />

    <div Class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp_wide">

            @Html.Partial("_MessagePartial")

            <h6 class="l-page-subttl-space-between">
                <p></p>
                <div>
                    <img src="/img/svg/move-hand-1539_5430f9eb-95ff-4aaa-a59b-62a6acba5eee.svg" />
                    @(Model.評価対象者名)さんのコンピテンシーシート
                </div>
                <a href="@Url.Action("CompetencySheetExplation", "Competency", New With {.careerPathId = Model.CareerPathId})"
                   target="_blank"
                   rel="noopener noreferrer">
                    <i class="far fa-question-circle"></i>
                </a>
            </h6>

            <div class="l-page-white mar-t-30">
                <section class="l-contents-wrapp">
                    <table class="t-rank-explain">
                        <thead>
                            <tr>
                                <th colspan="2">評価基準</th>
                            </tr>
                        </thead>
                        <tbody>
                            @For i = Model.コンピテンシー.Grades.Count - 1 To 0 Step -1
                                @<tr>
                                    <td>@Model.コンピテンシー.Grades(i).名前</td>
                                    <td>@Model.コンピテンシー.Grades(i).定義</td>
                                </tr>
                            Next
                        </tbody>
                    </table>
                </section>
            </div>
            @If Model.CurrentStatus > G.COMPETENCY_STATUS_07_CHECK_APPROVAL_END01 Then
                @<div Class="flex-center">
                    <div Class="btn-solid">
                        <a href="@Url.Action("CompetencySheetPrints", "Competency", New With {Key .i = Model.AssessmentEmployeeId, Key .s = Model.Status})"
                           id="competency-print-button"
                           target="_blank">
                            プリントアウト
                        </a>
                    </div>
                </div>
            End If

            <h6 class="l-page-subttl">
            </h6>

            @Using Html.CustomBeginForm("CompetencySheet", "Competency", id:="save-form")

                @Html.AntiForgeryToken()

                @<text>
                    @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)
                    @Html.HiddenFor(Function(m) m.Status)
                    @Html.Hidden("competency-count", Model.コンピテンシー一覧.Count, New With {.id = "competency-count"})

                    @CODE
                        Dim divClass = "l-xlargetable-wrapp"
                        Dim tableClass = "comp-review"
                    End Code
                    <div class="@divClass">
                        <table class="@tableClass">
                            <!-- ヘッダー -->
                            @Html.Partial("_CompetencySheetHeader")

                            <!-- ボディー -->
                            @Html.Partial("_CompetencySheetBody")
                        </table>
                    </div>

                    @If Model.Status >= G.COMPETENCY_STATUS_05_CHECK Then
                        @Html.Partial("_CompetencySheetCommentTableSelf")
                    End If

                    @If Model.Status >= G.COMPETENCY_STATUS_06_CHECK_END Then
                        @Html.Partial("_CompetencySheetCommentTableBoss")
                    End If

                    @If Model.差戻中 Then
                        @Html.Partial("_CompetencySheetCommentTableRemand")
                    End If

                    <input type="hidden" id="operation" name="operation" value="" />

                </text>
            End Using

            @Using Html.CustomBeginForm("Remand", "Notification", FormMethod.Get, id:="remand-form")
                @Html.Hidden("i", Model.AssessmentEmployeeId)
                @Html.Hidden("sheet", G.PROCEDURE_TYPE_COMPETENCY_REMAND)
            End Using

            <div class="l-buttons-wrapp">
                <div class="flex-center">
                    @Url.ButtonReturn()
                </div>

                @If Not Model.onlyDisplay Then
                    @<div class="flex-center">
                        @If Model.D.button = DisplayCompetencyButton.SelfPlan Then
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="black-dark")
                            @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayCompetencyButton.BossPlan Then
                            @Url.ButtonJS("差し戻しする", "", id:="remand-button", clazz:="grey-dark")
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("承認する", "", id:="approve-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayCompetencyButton.SelfCheck Then
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="black-dark")
                            @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayCompetencyButton.BossCheck Then
                            @Url.ButtonJS("差し戻しする", "", id:="remand-button", clazz:="grey-dark")
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("承認する", "", id:="approve-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayCompetencyButton.BossOpen Then
                            @Url.ButtonJS("評価公開する", "", id:="open-button", clazz:="red")

                        ElseIf Model.D.button = DisplayCompetencyButton.BossSaveOpen Then
                            @Url.ButtonJS("保存する", "", id:="save-button", clazz:="black-dark")
                            @Url.ButtonJS("評価公開する", "", id:="open-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayCompetencyButton.SaveRemand01 Then
                            @Url.ButtonJS("一次保存する", "", id:="save-remand01-button", clazz:="black-dark")

                        ElseIf Model.D.button = DisplayCompetencyButton.SaveSubmitRemand01 Then
                            @Url.ButtonJS("差し戻しする", "", id:="remand-button", clazz:="grey-dark")
                            @Url.ButtonJS("一次保存する", "", id:="save-remand01-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("承認する", "", id:="approve-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayCompetencyButton.SaveRemand02 Then
                            @Url.ButtonJS("一次保存する", "", id:="save-remand02-button", clazz:="black-dark")

                        End If
                    </div>
                End If

                @If G.COMPETENCY_STATUS_02_PLAN_END <= Model.CurrentStatus And Model.CurrentStatus <= G.TARGET_STATUS_07_CHECK_APPROVAL_END01 And Model.IsSelf Then
                    @<div class="flex-center">
                        <div class="">
                            <p class="l-note">
                                期の途中で目標を変更して、承認プロセスを始めからやり直す場合は下記ボタンを押してください。<br />
                                この操作は取り消しができません。
                            </p>
                            <div class="flex-center">
                                @Url.ButtonJS("評価を始めから実施する", "", id:="reset-button", clazz:="black-dark")
                            </div>
                        </div>
                    </div>
                End If
            </div>
        </section>
    </div>

    <!-- Reset Competency Form -->
    @Using Html.CustomBeginForm("ResetPlan", "Competency", id:="reset-form")
        @Html.AntiForgeryToken()
        @Html.Hidden("i", Model.AssessmentEmployeeId)
    End Using
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/competency/competency-sheet.js" charset="UTF-8"></script>
End Section
<style>
    .btn-solid::before {
        top: 10px !important;
    }
</style>