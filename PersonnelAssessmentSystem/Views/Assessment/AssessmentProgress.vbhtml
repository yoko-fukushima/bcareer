@ModelType AssessmentProgressPageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Assessment")

    @Html.Partial("Parts/_BreadCrumb")

    <section>
        <h6 class="l-page-subttl">社員評価進捗詳細</h6>
    </section>

    <section class="l-contents-wrapp">

        @If Model.Progress.isFinished Then
            @Using Html.CustomBeginForm("ReAssessment", "Assessment", id:="re-assessment-form")
                @Html.AntiForgeryToken()
                @Html.Hidden("assessmentEmployeeId", Model.Progress.年度評価個人設定Id)

                @<text>
                    <div class="flex-center l-buttons-wrapp">
                        <p>査定済みです。再評価する場合は「再評価する」ボタンを押してください。</p>
                    </div>
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @MyFormHelper.CustomSubmit(value:="再評価する", clazz:="mar-l-20 red", id:="re-assessment-button")
                    </div>
                </text>
            End Using
        Else
            @Using Html.CustomBeginForm("AssessmentProgress", "Assessment", id:="save-form")

                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.Progress.年度評価個人設定Id)

                @<text>
                    @If Model.Progress.目標達成を評価フラグ Then
                        @If Model.Progress.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                            @Html.ComponentDropDownListFor(Function(m) m.Progress.目標管理_上期進捗, Model.進捗一覧, clazzInputWrapp:="half", clazzLabel:="half", optionlLabel:=Nothing)
                            @Html.ComponentRadioButtonBooleanFor(Function(m) m.Progress.目標管理_上期評価公開, clazzLabel:="half", clazzInputWrapp:="half", id1:="target_open01_01", id2:="comp_open01_02")
                        End If

                        @Html.ComponentDropDownListFor(Function(m) m.Progress.目標管理_下期進捗, Model.進捗一覧, clazzInputWrapp:="half", clazzLabel:="half", optionlLabel:=Nothing)
                        @Html.ComponentRadioButtonBooleanFor(Function(m) m.Progress.目標管理_下期評価公開, clazzLabel:="half", clazzInputWrapp:="half", id1:="target_open02_01", id2:="comp_open02_02")
                    End If
                    <hr style="width:80%" />

                    @If Model.Progress.コンピテンシー評価フラグ Then
                        @Html.ComponentDropDownListFor(Function(m) m.Progress.コンピテンシー進捗, Model.進捗一覧, clazzInputWrapp:="half", clazzLabel:="half", optionlLabel:=Nothing)
                        @Html.ComponentRadioButtonBooleanFor(Function(m) m.Progress.コンピテンシー評価公開, clazzLabel:="half", clazzInputWrapp:="half", id1:="comp_open01", id2:="comp_open02")
                        @<hr style="width:80%" />
                    End If

                    @If Model.Progress.コアバリュー評価フラグ Then
                        @Html.ComponentDropDownListFor(Function(m) m.Progress.コアバリュー進捗, Model.コアバリュー進捗一覧, clazzInputWrapp:="half", clazzLabel:="half", optionlLabel:=Nothing)
                        @Html.ComponentRadioButtonBooleanFor(Function(m) m.Progress.コアバリュー評価公開, clazzLabel:="half", clazzInputWrapp:="half", id1:="cv_open01", id2:="cv_open02")
                        @<hr style="width:80%" />
                    End If

                    @Html.ComponentRadioButtonBooleanFor(Function(m) m.Progress.総合評価公開, clazzLabel:="half", clazzInputWrapp:="half", id1:="total_open01", id2:="total_open02")

                    <div Class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @MyFormHelper.CustomSubmit(value:="保存", clazz:="mar-l-20 red", id:="save-button")
                    </div>
                </text>
            End Using
        End If
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/assessment/assessment-progress.js" charset="UTF-8"></script>
End Section

