@ModelType AssessmentEmployeePageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Assessment")

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">社員総合評価詳細</h6>
    </section>

    <section class="l-contents-wrapp">
        @Using Html.CustomBeginForm("AssessmentEmployee", "Assessment")

            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.Employee.Id)
            @Html.Hidden("userSEQ", Model.Employee.評価対象者SEQ, New With {.id = "userSEQ"})

            @<Text>
            <div Class="flex-center">
                <h4>@(Model.Employee.キャリアパスタイトル)</h4>
            </div>
            @Html.ComponentDisplayTextFor(Function(m) m.Employee.氏名, clazzInputWrapp:="half", clazzLabel:="half")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.期初ステージ, FormatUtil.ConvertList(Model.期初ステージ一覧, Model.Employee.期初ステージ), clazzInputWrapp:="half", clazzLabel:="half", id:="stageCode")
            @Html.Hidden("Displayed_Stage", Model.Employee.期初ステージ)
            @Html.HiddenFor(Function(m) m.Employee.初期表示_期初ステージ)
            @Html.ComponentDropDownListFor(Function(m) m.Employee.期初ランク, FormatUtil.ConvertList(Model.期初ランク一覧, Model.Employee.期初ランク), clazzInputWrapp:="half", clazzLabel:="half")
            @Html.ComponentRadioButtonBooleanFor(Function(m) m.Employee.調整給, text1:=" する　", text2:=" しない", id1:="use-ajusted-salary", id2:="non-use-ajusted-salary", clazzInputWrapp:="half", clazzLabel:="half")
            <div id="ajusted-salary-form">
                @Html.ComponentTextBoxWithPullDownFor(Function(m) m.Employee.調整給額, Function(m) m.Employee.調整給_符号, FormatUtil.ConvertList(Model.調整額符号一覧, G.PLUS_ADJUSTED_SALARY), clazzInputWrapp:="half", clazzLabel:="half", clazz:="delimiter-yen half", ddlId:="adjust-1")
                @Html.ComponentTextBoxWithPullDownFor(Function(m) m.Employee.調整賞与1, Function(m) m.Employee.調整賞与1_符号, FormatUtil.ConvertList(Model.調整額符号一覧, G.PLUS_ADJUSTED_SALARY), clazzInputWrapp:="half", clazzLabel:="half", clazz:="delimiter-yen half")
                @Html.ComponentTextBoxWithPullDownFor(Function(m) m.Employee.調整賞与2, Function(m) m.Employee.調整賞与2_符号, FormatUtil.ConvertList(Model.調整額符号一覧, G.PLUS_ADJUSTED_SALARY), clazzInputWrapp:="half", clazzLabel:="half", clazz:="delimiter-yen half")
            </div>
            @Html.ComponentDropDownListFor(Function(m) m.Employee.給与Id, FormatUtil.ConvertList(Model.給与一覧, Model.Employee.給与Id), clazzInputWrapp:="half", clazzLabel:="half", id:="salaryCode")

            @Html.ComponentDropDownListFor(Function(m) m.Employee.賞与1Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Employee.賞与1Id), clazzInputWrapp:="half", clazzLabel:="half", id:="bonusCode1")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.賞与2Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Employee.賞与2Id), clazzInputWrapp:="half", clazzLabel:="half", id:="bonusCode2")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.賞与3Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Employee.賞与3Id), clazzInputWrapp:="half", clazzLabel:="half", id:="bonusCode3")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.賞与4Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Employee.賞与4Id), clazzInputWrapp:="half", clazzLabel:="half", id:="bonusCode4")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.賞与5Id, FormatUtil.ConvertList(Model.賞与一覧, Model.Employee.賞与5Id), clazzInputWrapp:="half", clazzLabel:="half", id:="bonusCode5")

            @Html.ComponentRadioButtonBooleanFor(Function(m) m.Employee.連動手当適用, text1:=" する　", text2:=" しない", id1:="use-dynamic-allowance", id2:="non-use-dynamic-allowance", clazzInputWrapp:="half", clazzLabel:="half")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.連動手当Id, FormatUtil.ConvertList(Model.連動手当一覧, Model.Employee.連動手当Id), idParent:="dynamic-allowance", clazzInputWrapp:="half", clazzLabel:="half", id:="dynamicAllowanceCode")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.固定手当1Id, FormatUtil.ConvertList(Model.固定手当一覧, Model.Employee.固定手当1Id), clazzInputWrapp:="half", clazzLabel:="half", id:="staticAllowanceCode1")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.固定手当2Id, FormatUtil.ConvertList(Model.固定手当一覧, Model.Employee.固定手当2Id), clazzInputWrapp:="half", clazzLabel:="half", id:="staticAllowanceCode2")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.固定手当3Id, FormatUtil.ConvertList(Model.固定手当一覧, Model.Employee.固定手当3Id), clazzInputWrapp:="half", clazzLabel:="half", id:="staticAllowanceCode3")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.固定手当4Id, FormatUtil.ConvertList(Model.固定手当一覧, Model.Employee.固定手当4Id), clazzInputWrapp:="half", clazzLabel:="half", id:="staticAllowanceCode4")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.固定手当5Id, FormatUtil.ConvertList(Model.固定手当一覧, Model.Employee.固定手当5Id), clazzInputWrapp:="half", clazzLabel:="half", id:="staticAllowanceCode5")
            @Html.ComponentDropDownListAndButtonFor(Function(m) m.Employee.部署Id, FormatUtil.ConvertList(Model.部署一覧, Model.Employee.部署Id), clazzInputWrapp:="half", clazzLabel:="half", id:="sectionCode", buttonName:="評価者を設定する", idButton:="update-section-button")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.役職Id, FormatUtil.ConvertList(Model.役職一覧, Model.Employee.役職Id), clazzInputWrapp:="half", clazzLabel:="half")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.一次評価者SEQ, FormatUtil.ConvertList(Model.評価者一覧, Model.Employee.一次評価者SEQ), clazzInputWrapp:="half", clazzLabel:="half", id:="evaluatorSEQ1")
            @Html.ComponentDropDownListFor(Function(m) m.Employee.二次評価者SEQ, FormatUtil.ConvertList(Model.評価者一覧, Model.Employee.二次評価者SEQ), clazzInputWrapp:="half", clazzLabel:="half", id:="evaluatorSEQ2")
            @If Model.Employee.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
                @<div class="form-item">
                    <label class="form-item_ttl half">360度評価者</label>
                    <div class="form-item_validation_wrapper half">
                        <div class="form-item_answer half">
                            @Url.Button("選択画面を別タブで開く", "AssessmentEmployeeCoreValue", "Assessment", options:=New With {.assessmentEmployeeId = Model.Employee.Id}, isOpenTab:=True)
                        </div>
                    </div>
                </div>
            End If

            @Html.ComponentRadioButtonBooleanFor(Function(m) m.Employee.評価必要フラグ, text1:=" する　", text2:=" しない", id1:="do-evaluation", id2:="do-not-evaluation", clazzInputWrapp:="half", clazzLabel:="half")

            <div class="l-buttons-wrapp">
                <div class="flex-center">
                    @Url.ButtonReturn()
                    @MyFormHelper.CustomSubmit(value:="保存", clazz:="mar-l-20 red")
                </div>

                <div class="flex-center">
                    <div id="create-annual-data" class="">
                        <p class="l-note">
                            「削除」ボタンを押すと、設定した目標、本人・上長が実施した評価が全て削除されます。<br />
                            この操作は取り消しができません。
                        </p>
                        <div class="flex-center">
                            @Url.ButtonJS("削除", "", id:="delete-button", clazz:="black-dark")
                        </div>
                    </div>
                </div>
            </div>
            </text>
        End Using

        @Using Html.CustomBeginForm("DeleteAssessment", "Assessment", id:="delete-form")
            @Html.AntiForgeryToken()
            @Html.Hidden("assessmentEmployeeId", Model.Employee.Id)
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/assessment/assessment-employee.js" charset="UTF-8"></script>
End Section
