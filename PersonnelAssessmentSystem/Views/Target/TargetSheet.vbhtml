@ModelType TargetSheetViewModel

<div class="l-page-wrapp @If Not PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then @<text> notoppad</text> End If">

    @If PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
        @Html.Partial("Headers/_SelfProgressManagement")
    Else
        @Html.Partial("Headers/_BossProgressReview")
    End If

    <input type="hidden" id="Half" value="@(Model.Half)" />
    <input type="hidden" id="CareerPathId" value="@(Model.CareerPathId)" />

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp_wide">

            @*@Html.Partial("_MessagePartial")*@

            <h6 class="l-page-subttl-space-between">
                <p></p>
                <div>
                    <img src="/img/svg/flag-2822_10318957-0d35-4228-87ad-39528322ca83.svg" />
                    @(Model.評価対象者名)さんの目標管理シート
                </div>
                <a href="@Url.Action("TargetSheetExplation", "Target", New With {.careerPathId = Model.CareerPathId, .half = Model.Half})"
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
                        @If Model.Half = 1 Then
                            @<tbody>
                                @For i = Model.目標上期.Grades.Count - 1 To 0 Step -1
                                    @<tr>
                                        <td>@Model.目標上期.Grades(i).名前</td>
                                        <td>@Model.目標上期.Grades(i).定義</td>
                                    </tr>
                                Next
                            </tbody>
                        ElseIf Model.Half = 2 Then
                            @<tbody>
                                @For i = Model.目標下期.Grades.Count - 1 To 0 Step -1
                                    @<tr>
                                        <td>@Model.目標下期.Grades(i).名前</td>
                                        <td>@Model.目標下期.Grades(i).定義</td>
                                    </tr>
                                Next
                            </tbody>
                        End If
                    </table>
                </section>
            </div>
            @If Model.D.editSelfPlan And Not Model.OnlyDisplay Then
                @<div class="flex-center">
                    @Url.ButtonJS("新規目標追加", "", id:="add-target-button")
                    @Url.ButtonJS("前回の目標をコピーして追加", "", id:="copy-target-button", clazz:="mar-l-20")
                    @If Model.FlagTargetComment Then
                        @Url.ButtonJS("保存されている振り返りコメントを確認", "", id:="check-saved-comment-button", clazz:="mar-l-20")
                    End If
                    @If Model.CurrentStatus > G.TARGET_STATUS_07_CHECK_APPROVAL_END01 Then
                        @<div Class="btn-solid">
                            <a href="@Url.Action("TargetSheetPrints", "Target", New With {Key .i = Model.AssessmentEmployeeId, Key .h = Model.Half})"
                               id="target-print-button"
                               target="_blank">
                                プリントアウト
                            </a>
                        </div>
                    End If
                </div>

                @<!-- Add Target Form -->
                @Using Html.CustomBeginForm("AddTarget", "Target", id:="add-target-form", method:=FormMethod.Get)
                    @Html.Hidden("i", Model.AssessmentEmployeeId)
                    @Html.Hidden("h", Model.Half)
                End Using

                @<!-- Copy Target Form -->
                @Using Html.CustomBeginForm("CopyTarget", "Target", id:="copy-target-form")
                    @Html.AntiForgeryToken()
                    @Html.Hidden("i", Model.AssessmentEmployeeId)
                    @Html.Hidden("h", Model.Half)
                End Using
            End If

            <!-- Form -->
            @Using Html.CustomBeginForm("TargetSheet", "Target", id:="save-target-form")

                @Html.AntiForgeryToken()
                @<text>
                    @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)
                    @Html.HiddenFor(Function(m) m.Half)
                    @Html.HiddenFor(Function(m) m.Status)

                    <div class="l-xlargetable-wrapp">
                        <table class="target-review">
                            <!-- ヘッダー -->
                            @Html.Partial("_TargetSheetHeader")

                            <!-- データ -->
                            @Html.Partial("_TargetSheetBody")

                            <!-- ウェイト合計 -->
                            @If Model.Status < G.TARGET_STATUS_05_CHECK Then
                                @<tr>
                                    <td colspan="5">ウェイト合計</td>
                                    <td id="total-weight" class="total-weight">@(Model.ウエイト合計)%</td>
                                    <td></td>
                                </tr>
                            End If
                        </table>
                    </div>

                    @If Model.Status >= G.TARGET_STATUS_05_CHECK Then
                        @Html.Partial("_TargetSheetCommentTableSelf")
                    End If

                    @If Model.Status >= G.TARGET_STATUS_06_CHECK_END Then
                        @Html.Partial("_TargetSheetCommentTableBoss")
                    End If

                    @If Model.差戻中 Then
                        @Html.Partial("_TargetSheetCommentTableRemand")
                    End If

                    <input type="hidden" id="operation" name="operation" value="" />
                </text>
            End Using

            @Using Html.CustomBeginForm("Remand", "Notification", FormMethod.Get, id:="remand-form")
                @Html.Hidden("i", Model.AssessmentEmployeeId)
                @Html.Hidden("h", Model.Half)
                @Html.Hidden("sheet", G.PROCEDURE_TYPE_TARGET_REMAND)
            End Using

            <div class="l-buttons-wrapp">
                <div class="flex-center">
                    @Url.ButtonReturn()
                </div>

                @If Not Model.onlyDisplay Then
                    @<div class="flex-center">
                        @If Model.D.button = DisplayButton.SelfPlan Then
                            @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="red")

                        ElseIf Model.D.button = DisplayButton.BossPlan Then
                            @Url.ButtonJS("差し戻しする", "", id:="remand-button", clazz:="grey-dark")
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("承認する", "", id:="approve-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayButton.SelfCheck Then
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="black-dark")
                            @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayButton.BossCheck Then
                            @Url.ButtonJS("差し戻しする", "", id:="remand-button", clazz:="grey-dark")
                            @Url.ButtonJS("一次保存する", "", id:="save-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("承認する", "", id:="approve-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayButton.BossOpen Then
                            @Url.ButtonJS("評価公開する", "", id:="open-button", clazz:="red")


                        ElseIf Model.D.button = DisplayButton.BossSaveOpen Then
                            @Url.ButtonJS("保存する", "", id:="save-button", clazz:=" black-dark")
                            @Url.ButtonJS("評価公開する", "", id:="open-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayButton.SaveRemand01 Then
                            @Url.ButtonJS("一次保存する", "", id:="save-remand01-button", clazz:="black-dark")

                        ElseIf Model.D.button = DisplayButton.SaveSubmitRemand01 Then
                            @Url.ButtonJS("差し戻しする", "", id:="remand-button", clazz:="grey-dark")
                            @Url.ButtonJS("一次保存する", "", id:="save-remand01-button", clazz:="mar-l-20 black-dark")
                            @Url.ButtonJS("承認する", "", id:="approve-button", clazz:="mar-l-20 red")

                        ElseIf Model.D.button = DisplayButton.SaveRemand02 Then
                            @Url.ButtonJS("一次保存する", "", id:="save-remand02-button", clazz:="black-dark")
                        End If
                    </div>
                End If

                @If G.TARGET_STATUS_02_PLAN_END <= Model.CurrentStatus And Model.CurrentStatus <= G.TARGET_STATUS_07_CHECK_APPROVAL_END01 And Model.IsSelf Then
                    @<div class="flex-center">
                        <div class="">
                            <p class="l-note">
                                期の途中で目標を変更して、承認プロセスを始めからやり直す場合は下記ボタンを押してください。<br />
                                この操作は取り消しができません。
                            </p>
                            <p class="l-note-add">
                                ※記入済みのコメントは削除されません。
                            </p>
                            <div class="flex-center">
                                @Url.ButtonJS("評価を始めから実施する", "", id:="reset-target-button", clazz:="black-dark")
                            </div>
                        </div>
                    </div>
                End If
            </div>
        </section>
    </div>

    <!-- Reset Target Form -->
    @Using Html.CustomBeginForm("ResetPlan", "Target", id:="reset-target-form")
        @Html.AntiForgeryToken()
        @Html.Hidden("i", Model.AssessmentEmployeeId)
        @Html.Hidden("h", Model.Half)
    End Using
</div>

<link rel="stylesheet" type="text/css" href="/Content/employee/remandModal.css">
<div id="remand" style="display:none">
    @Html.Partial("_RemandModal")
</div>

<div id="targetSavedComment" style="display:none">
    @Html.Partial("_SavedCommentModal")
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/target/target-sheet.js" charset="UTF-8"></script>
End Section
<style>
    .btn-solid::before {
        top: 10px !important;
    }

    .btn-solid {
        margin-left: 15px !important;
    }
</style>