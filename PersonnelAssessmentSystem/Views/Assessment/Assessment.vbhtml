@ModelType AssessmentViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Assessment")

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">年度を管理</h6>
    </section>

    <section class="l-contents-wrapp">
        <section>
            @Using Html.CustomBeginForm("Assessment", "Assessment", method:=FormMethod.Get, id:="change-careerpath-form")
                @<div class="flex-center">
                    @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:=Nothing)
                    @Url.ButtonJS("設定", "")
                </div>
            End Using
        </section>

        <div class="l-midashi">
            <p>@Model.キャリアパスタイトル</p>
        </div>

        <section>
            @Using Html.CustomBeginForm("CreateAssessment", "Assessment", id:="start-evaluation-form")
                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.CareerPathId)
                @<div class="flex-center">
                    @Html.CustomTextBoxFor(Function(m) m.year, id:="start-evaluation-year", clazz:="input_year")
                    <span class="text_year">
                        年
                    </span>

                    @If Model.評価回数設定 <> 1 Then
                        @Html.CustomDropDownListFor(Function(m) m.evaluationCount, Model.評価回数一覧, optionlLabel:=Nothing, id:="start-evaluation-count")
                    Else
                        @Html.HiddenFor(Function(m) m.evaluationCount)
                    End If
                    @Url.ButtonJS("年度評価を開始", "", clazz:="user-add-button", id:="start-evaluation-button")
                </div>

                @If Model.評価回数設定 <> 1 Then
                    @<b class="flex-center">年度評価開始時のキャリアパスの設定について</b>
                    @<div class="flex-center" style="line-height: 1.5em;">
                        ■「1回目」の年度評価を開始する場合 <br />
                        ・「テンプレートのキャリアパス」設定が「1回目」のキャリアパス設定としてコピーされます。<br />
                        ■「2回目」の年度評価を開始する場合<br />
                        ・「評価対象年度の1回目のキャリアパス」設定が「2回目」のキャリアパス設定としてコピーされます。
                    </div>
                Else
                    @<b class="flex-center">年度評価開始時のキャリアパスの設定について</b>
                    @<div class="flex-center" style="line-height: 1.5em;">
                        ・「テンプレートのキャリアパス」設定が「評価対象年度のキャリアパス」設定としてコピーされます。<br />
                    </div>
 
                End If

                @<div class="flex-center">
                    @Html.CustomValidationMessageFor(Function(model) model.year)
                </div>
            End Using
        </section>

        <div class="l-slimtable-wrapp">
            <table class="t-evaluation-confirm">
                <thead>
                    <tr>
                        <th>
                            キャリアパス名
                        </th>
                        <th>
                            年度/回数
                        </th>
                        <th>
                            評価管理
                        </th>
                        <th>
                            進捗管理
                        </th>
                    </tr>
                </thead>
                @Code
                    Dim i = 0
                End Code
                @For Each 総合評価 In Model.総合評価一覧
                    @If 総合評価.年度 <> 0 Then
                        @Code
                            i += 1
                        End Code
                        @<tr Class="@If i Mod 2 = 0 Then @<text>t-greycell</text> End If">
                            <td>
                                @総合評価.キャリアパス名
                            </td>
                            <td>
                                @If 総合評価.評価回数設定 = 1 Then
                                    @String.Format("{0}年度 (年1回評価)", 総合評価.年度)
                                Else
                                    @String.Format("{0}年度/{1}回目 (年2回評価)", 総合評価.年度, 総合評価.評価回数)
                                End If
                            </td>
                            <td>
                                <div Class="btn-black">
                                    @Html.CustomActionLink("社員総合評価シート管理", "AssessmentEmployees", New With {.CareerPathId = 総合評価.CareerPathId})
                                </div>
                            </td>
                            <td>
                                <div Class="btn-black">
                                    @Html.CustomActionLink("社員評価進捗管理", "AssessmentProgresses", New With {.CareerPathId = 総合評価.CareerPathId})
                                </div>
                            </td>
                        </tr>
                    End If
                Next
            </table>
        </div>
        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
        </div>
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/assessment/assessment.js" charset="UTF-8"></script>
End Section

@section css
    <style type="text/css">
        .input_year {
            width: 100px;
            margin: 0px;
        }
        .text_year {
            display: inline-block;
            margin: 0px 10px;
        }
    </style>
End Section

