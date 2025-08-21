@ModelType CareerPathEvaluationPageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 3
    ViewBag.CareerPathEvaluationTagActive = 2
    ViewBag.EvaluationTagActive = 1
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("EvaluationTarget", "CareerPathEvaluation", method:=FormMethod.Get, id:="careerpath-select-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazz:="combobox")
            @Url.ButtonJS("検索", "", clazz:="btn-default mar-l-40")
        </div>
    End Using

    @Html.Partial("CareerPath/_CareerPathTabPartial", Model.CareerPathId)
    @Html.Partial("CareerPath/_CareerPathEvaluationTabPartial", Model.CareerPathId)

    <section class="l-contents-wrapp">
        <div class="l-midashi">
            <p>@Model.キャリアパスタイトル</p>
        </div>

        @Using Html.CustomBeginForm("EvaluationTarget", "CareerPathEvaluation")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)

            @<text>
                @Html.Partial("_EvaluationTabPartial", Model.CareerPathId)

                @Html.ComponentRadioButtonBooleanFor(Function(m) m.評価設定.評価対象.コンピテンシー評価フラグ, clazzLabel:="half", clazzInputWrapp:="half", id1:="comp1", id2:="comp2")
                @Html.ComponentRadioButtonBooleanFor(Function(m) m.評価設定.評価対象.コアバリュー評価フラグ, clazzLabel:="half", clazzInputWrapp:="half", id1:="corevalue1", id2:="corevalue2")
                @Html.ComponentRadioButtonBooleanFor(Function(m) m.評価設定.評価対象.目標達成を評価フラグ, clazzLabel:="half", clazzInputWrapp:="half", id1:="goalachive1", id2:="goalachive2")
                @Html.ComponentDropDownListFor(Function(m) m.評価設定.評価対象.目標管理評価回数, Model.目標管理評価回数一覧, clazzLabel:="half", clazzInputWrapp:="half", optionlLabel:=Nothing)
                @Code
                    ' エラーメッセージ
                    Dim errorMessage As String = TempData(Message.ERROR_MESSAGE_BOX)
                    Dim errorMessage1 As String = ""
                    Dim errorMessage2 As String = ""
                    If Not String.IsNullOrWhiteSpace(errorMessage) Then
                        Dim errorMessages As String() = errorMessage.Split(New String() {vbCrLf}, StringSplitOptions.None)
                        errorMessage1 = errorMessages(0)
                        errorMessage2 = errorMessages(1)
                    End If
                End Code

                @If Not String.IsNullOrWhiteSpace(errorMessage) Then
                    @<section class="error-box-eval-target">
                        <div>
                            <p>@errorMessage1</p>
                            <p>@errorMessage2</p>
                        </div>
                    </section>
                End If

                @Code
                    ' 添付メッセージを削除
                    TempData(Message.ERROR_MESSAGE_BOX) = ""
                End Code

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("設定する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath-evaluation/evaluation-target.js" charset="UTF-8"></script>
End Section
<style>
    .error-box-eval-target {
        margin: auto;
        width: 80%;
    }

        .error-box-eval-target > div > p {
            line-height: 100%;
            padding: 10px;
            color: red;
        }
</style>
