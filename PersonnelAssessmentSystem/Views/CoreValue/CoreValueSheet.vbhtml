@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

@ModelType CoreValueEvaluationSheetViewModel

@Code
    Dim headerColumn = 4
    If Model.評価公開 Then
        headerColumn += 1
        headerColumn += Model.コアバリュー他者評価一覧.Count
    End If
    Dim tableRowWidth = String.Format("{0}%", 50 / (headerColumn - 2))
End Code

<div class="l-page-wrapp @If Model.評価対象者SEQ <> User.Identity.GetUserId() Then @<text> notoppad</text> End If">

    @If Model.評価対象者SEQ = User.Identity.GetUserId() Then
        @Html.Partial("Headers/_SelfProgressManagement")
    Else
        @Html.Partial("Headers/_BossCoreValueReview")
    End If

    <input type="hidden" id="CareerPathId" value="@(Model.CareerPathId)" />

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp_wide">

            @*@Html.Partial("_MessagePartial")*@

            <h6 class="l-page-subttl-space-between" style="width: 1124px; margin:auto;">
                <p></p>
                <div>
                    <img src="/img/svg/message-bubble-4744_1092cefe-65d5-44e1-b6ff-4f1b0a4e231c.svg" />
                    @(Model.評価対象者名)さんのコアバリューシート
                </div>
                <a href="@Url.Action("CoreValueSheetExplation", "CoreValue", New With {.careerPathId = Model.CareerPathId})"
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
                            @For i = Model.コアバリュー.Grades.Count - 1 To 0 Step -1
                                @<tr>
                                    <td>@Model.コアバリュー.Grades(i).名前</td>
                                    <td>@Model.コアバリュー.Grades(i).定義</td>
                                </tr>
                            Next
                        </tbody>
                    </table>
                </section>
            </div>
            @Using Html.CustomBeginForm("CoreValueSheet", "CoreValue")
                @<div class="l-slimtable-wrapp">

                    @Html.AntiForgeryToken()
                    @Html.HiddenFor(Function(m) m.Status)
                    @Html.HiddenFor(Function(m) m.年度評価個人設定Id)
                    @Html.HiddenFor(Function(m) m.コアバリュー評価Id)

                    <table class="core-self">
                        <tbody>
                            <tr>
                                <th colspan="@headerColumn" class="t-red">@Model.年度 コアバリュー</th>
                            </tr>
                            <tr>
                                <th colspan="2" class="text-center">タイトル</th>
                                <th class="text-center">コアバリュー内容</th>
                                <th class="text-center" style="width: @tableRowWidth">評価入力</th>
                                @If Model.評価公開 Then
                                    @<th class="text-center" style="width: @tableRowWidth">最終評価</th>
                                End If
                            </tr>

                            @For i = 0 To Model.コアバリュー一覧.Count - 1
                                @Code
                                    Dim indexI = i
                                    Dim c = Model.コアバリュー一覧(indexI)
                                End Code
                                @Html.HiddenFor(Function(m) m.コアバリュー一覧(indexI).No)
                                @If Model.評価公開 Then
                                    @<tr>
                                        <td>@(indexI + 1)</td>
                                        <td>@c.コアバリュー目標.タイトル</td>
                                        <td>@c.コアバリュー目標.説明</td>
                                        <td class='t-red'>@Model.グレード一覧.FirstOrDefault(Function(a) a.Value = Model.コアバリュー一覧(indexI).評価).Text</td>
                                        <td class='t-red'>@Model.コアバリュー最終評価一覧(indexI).評価ランク</td>
                                    </tr>
                                Else
                                    @Html.ComponentCoreValueSheetEvaluationFor(indexI + 1, Function(m) c.コアバリュー目標.タイトル, Function(m) c.コアバリュー目標.説明, Function(m) Model.コアバリュー一覧(indexI).評価, Model.グレード一覧, clazz:="grade", onlyDisplay:=Model.OnlyDisplay)
                                End If
                            Next

                            <tr>
                                <td colspan="3" class="text-center widthauto">評価点</td>
                                @If Model.OnlyDisplay Then
                                    @<td class="t-eva widthauto" id="grade-text-sum">@Model.評価</td>
                                Else
                                    @<td class="t-eva widthauto" id="grade-sum"></td>
                                End If
                                @If Model.評価公開 Then
                                    @<td class="t-eva widthauto">@Model.最終評価</td>
                                End If
                            </tr>
                            @Html.Hidden("operation", "save", New With {.id = "operation"})
                            @Html.Hidden("assessmentEmployeeId", Model.年度評価個人設定Id)
                            @Html.Hidden("reviewerId", Model.評価対象者SEQ)
                        </tbody>
                    </table>
                    <div class="mar-t-10" style="text-align: right;">
                        @If Model.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
                            @<text>コアバリュー評価点は自身を除いた評価者全員の平均が点数となります。</text>
                        Else
                            @<text>コアバリュー評価点は最終評価者の点数が反映されます。</text>
                        End If
                    </div>
                </div>

                @<!-- 差戻 -->
                @If Model.差戻中 Then
                    @<div class="l-slimtable-wrapp">
                        <table class="t-corevalue-comment">
                            <tr>
                                <th class="t-grey">差戻コメント</th>
                            </tr>
                            <tr>
                                <!-- 空白を表示のため、スペースや改行は禁止 -->
                                <td Class="t-pre">@Html.CustomDisplayTextFor(Function(m) m.差戻コメント)</td>
                            </tr>
                        </table>
                    </div>
                End If

                @<!-- 評価者コメント -->
                @If PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
                    @<div class="l-slimtable-wrapp">
                        <Table Class="t-corevalue-comment">
                            <tr>
                                <th Class="t-grey">コメント</th>
                            </tr>
                            <tr>
                                @If Not Model.二次評価者評価完了 And Not Model.OnlyDisplay Then
                                    @<td>
                                        @Html.CustomTextAreaFor(Function(m) m.本人コメント, rows:=5, cols:=20, clazz:="w100")
                                        @Html.CustomValidationMessageFor(Function(m) m.本人コメント)
                                    </td>
                                Else
                                    @<!-- 空白を表示のため、スペースや改行は禁止 -->
                                    @<td class="t-pre">@Model.本人コメント</td>
                                End If
                            </tr>
                        </Table>
                    </div>
                End If

                @<!-- 評価者コメント -->
                @If Model.評価公開 And PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
                    @<div class="l-slimtable-wrapp">
                        <table class="t-corevalue-comment">
                            <tr>
                                <th class="t-grey">評価者コメント</th>
                            </tr>
                            <tr>
                                <!-- 空白を表示のため、スペースや改行は禁止 -->
                                <td class="t-pre">@Model.二次評価者コメント</td>
                            </tr>
                        </table>
                    </div>
                End If

                @<div Class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @If Not Model.OnlyDisplay Then
                        @If Model.評価済み Then
                            @Url.ButtonJS("再提出する", "", id:="submit-button", clazz:="mar-l-20 red")
                        ElseIf Not Model.OnlyDisplay Then
                            @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 grey-dark")
                            @Url.ButtonJS("提出する", "", id:="submit-button", clazz:="mar-l-20 red")
                        End If
                    End If
                </div>
            End Using
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/core-value/core-value-sheet.js" charset="UTF-8"></script>
End Section


