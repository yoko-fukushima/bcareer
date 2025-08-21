@ModelType CareerPathGradePageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 3
    ViewBag.CareerPathEvaluationTagActive = 3
    ViewBag.GradeTagActive = 3
    Dim indexI = 0
    Dim indexJ = 0
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Html.Partial("_MessagePartial")

    @Using Html.CustomBeginForm("GradeEvaluation", "CareerPathEvaluation", method:=FormMethod.Get, id:="careerpath-select-form")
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

        @Using Html.CustomBeginForm("GradeEvaluation", "CareerPathEvaluation")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.評価グレード一覧.CareerPathId)

            @<text>
                @Html.Partial("_GradeTabPartial", Model.CareerPathId)

                <!-- 目標上期 -->
                @If Model.評価対象.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                    @Html.HiddenFor(Function(m) m.評価グレード一覧.目標上期.CareerPathId)
                    @<h3 Class="evaluation-grade-sub-title">目標上期</h3>
                    @<table Class="t-evaluation-grade">
                        <tr>
                            <th> 評価名</th>
                            @For indexI = 0 To Model.評価グレード一覧.目標上期.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).名前, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">下限値</th>
                            @For indexI = 0 To Model.評価グレード一覧.目標上期.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).下限点数, id:=String.Format("lower_targetfirst_{0}", indexI + 1))
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).下限点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">-</th>
                            @For indexI = 0 To Model.評価グレード一覧.目標上期.Grades.Count - 1
                                @<td>↓</td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">総合評価点数</th>
                            @For indexI = 0 To Model.評価グレード一覧.目標上期.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">定義</th>
                            @For indexI = 0 To Model.評価グレード一覧.目標上期.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextAreaFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).定義, clazz:="w100")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標上期.Grades(indexI).定義)
                                </td>
                            Next
                        </tr>
                    </table>
                End If

                <!-- 目標下期 -->
                @Html.HiddenFor(Function(m) m.評価グレード一覧.目標下期.CareerPathId)
                <h3 class="evaluation-grade-sub-title">目標下期</h3>
                <table class="t-evaluation-grade">
                    <tr>
                        <th>評価名</th>
                        @For indexI = 0 To Model.評価グレード一覧.目標下期.Grades.Count - 1
                            @<th>
                                @Html.HiddenFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).No)
                                @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).名前, clazz:="")
                                @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).名前)
                            </th>
                        Next
                    </tr>
                    <tr>
                        <th class="t-barR">下限値</th>
                        @For indexI = 0 To Model.評価グレード一覧.目標下期.Grades.Count - 1
                            @<td>
                                @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).下限点数, id:=String.Format("lower_targetfirst_{0}", indexI + 1))
                                @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).下限点数)
                            </td>
                        Next
                    </tr>
                    <tr>
                        <th Class="t-barR">-</th>
                        @For indexI = 0 To Model.評価グレード一覧.目標下期.Grades.Count - 1
                            @<td>↓</td>
                        Next
                    </tr>
                    <tr>
                        <th Class="t-barR">総合評価点数</th>
                        @For indexI = 0 To Model.評価グレード一覧.目標下期.Grades.Count - 1
                            @<td>
                                @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).点数)
                                @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).点数)
                            </td>
                        Next
                    </tr>
                    <tr>
                        <th Class="t-barR">定義</th>
                        @For indexI = 0 To Model.評価グレード一覧.目標下期.Grades.Count - 1
                            @<td>
                                @Html.CustomTextAreaFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).定義, clazz:="w100")
                                @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.目標下期.Grades(indexI).定義)
                            </td>
                        Next
                    </tr>
                </table>

                <!-- コンピテンシー -->
                @If Model.評価対象.コンピテンシー評価フラグ Then
                    @<!-- コンピテンシー項目 -->
                    @Html.HiddenFor(Function(m) m.評価グレード一覧.コンピテンシー.CareerPathId)
                    @<h3 class="evaluation-grade-sub-title">コンピテンシー項目</h3>
                    @<table class="t-evaluation-grade">
                        <tr>
                            <th>評価名</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシー.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).名前, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">下限値</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).下限点数, id:=String.Format("lower_targetsecond_{0}", indexI + 1))
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).下限点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">-</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシー.Grades.Count - 1
                                @<td>↓</td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">コンピテンシー最終点数</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">定義</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextAreaFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).定義, clazz:="w100")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシー.Grades(indexI).定義)
                                </td>
                            Next
                        </tr>
                    </table>

                    @<!-- コンピテンシー最終 -->
                    @Html.HiddenFor(Function(m) m.評価グレード一覧.コンピテンシートータル.CareerPathId)
                    @<h3 class="evaluation-grade-sub-title">コンピテンシー最終</h3>
                    @<table class="t-evaluation-grade">
                        <tr>
                            <th>評価名</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシートータル.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).名前, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">下限値</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシートータル.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).下限点数, id:=String.Format("lower_competency_{0}", indexI + 1))
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).下限点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">-</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシートータル.Grades.Count - 1
                                @<td>↓</td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">総合評価点数</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシートータル.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">定義</th>
                            @For indexI = 0 To Model.評価グレード一覧.コンピテンシートータル.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextAreaFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).定義, clazz:="w100")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コンピテンシートータル.Grades(indexI).定義)
                                </td>
                            Next
                        </tr>
                    </table>
                End If

                <!-- コアバリュー -->
                @If Model.評価対象.コアバリュー評価フラグ Then
                    @Html.HiddenFor(Function(m) m.評価グレード一覧.コアバリュー.CareerPathId)
                    @<h3 Class="evaluation-grade-sub-title">コアバリュー</h3>
                    @<table Class="t-evaluation-grade">
                        <tr>
                            <th> 評価名</th>
                            @For indexI = 0 To Model.評価グレード一覧.コアバリュー.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).名前, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">下限値</th>
                            @For indexI = 0 To Model.評価グレード一覧.コアバリュー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).下限点数, id:=String.Format("lower_corevalue_{0}", indexI + 1))
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).下限点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">-</th>
                            @For indexI = 0 To Model.評価グレード一覧.コアバリュー.Grades.Count - 1
                                @<td>↓</td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">総合評価点数</th>
                            @For indexI = 0 To Model.評価グレード一覧.コアバリュー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">定義</th>
                            @For indexI = 0 To Model.評価グレード一覧.コアバリュー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextAreaFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).定義, clazz:="w100")
                                    @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.コアバリュー.Grades(indexI).定義)
                                </td>
                            Next
                        </tr>
                    </table>
                End If

                <!-- 総合評価 -->
                @Html.HiddenFor(Function(m) m.評価グレード一覧.総合.CareerPathId)
                <h3 class="evaluation-grade-sub-title">総合評価</h3>
                <table class="t-evaluation-grade">
                    <tr>
                        <th>評価名</th>
                        @For indexI = 0 To Model.評価グレード一覧.総合.Grades.Count - 1
                            @<th>
                                @Html.HiddenFor(Function(m) m.評価グレード一覧.総合.Grades(indexI).No)
                                @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.総合.Grades(indexI).名前, clazz:="")
                                @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.総合.Grades(indexI).名前)
                            </th>
                        Next
                    </tr>
                    <tr>
                        <th class="t-barR">下限値</th>
                        @For indexI = 0 To Model.評価グレード一覧.総合.Grades.Count - 1
                            @<td>
                                @Html.CustomTextBoxFor(Function(m) m.評価グレード一覧.総合.Grades(indexI).下限点数, id:=String.Format("lower_total_{0}", indexI + 1))
                                @Html.CustomValidationMessageFor(Function(m) m.評価グレード一覧.総合.Grades(indexI).下限点数)
                            </td>
                        Next
                    </tr>
                </table>

                <div style="width: 80%; margin: 10px auto; padding: 20px; border: 1px solid black; font-size: 1.2em;">
                    <span style="font-weight: bold;">総合評価点数 = t1 + t2 + cp + cv </span><br /><br />
                    t1 = 目標上期の総合評価点数 × 目標上期ウエイト <br />
                    t2 = 目標下期の総合評価点数 × 目標下期ウエイト <br />
                    cp = コンピテンシーの総合評価点数 × コンピテンシーウエイト <br />
                    cv = コアバリューの総合評価点数 × コアバリューウエイト <br />
                </div>

                <!-- 評価昇降テーブル -->
                @Html.HiddenFor(Function(m) m.評価グレード一覧.総合ステージ.CareerPathId)
                <h3 class="evaluation-grade-sub-title">評価昇降テーブル</h3>
                <table Class="t-evaluation-grade">
                    <tr>
                        <th></th>
                        @For indexI = 0 To Model.ステージ名一覧.Count - 1
                            @<th>
                                @(Model.ステージ名一覧(indexI))
                            </th>
                        Next
                    </tr>
                    @For indexI = 0 To Model.評価グレード一覧.総合ステージ.グレード一覧.Count - 1
                        @<tr>
                            @Html.HiddenFor(Function(m) Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).No)
                            <th>@(Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).グレード名)</th>
                            @Code
                                Dim stageCount = Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).ステージ一覧.Count
                                Dim className = If(stageCount <= 10, "input-large", "input-small")
                            End Code
                            @For indexJ = 0 To Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).ステージ一覧.Count - 1
                                @<td>
                                    @Html.HiddenFor(Function(m) Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).ステージ一覧(indexJ).ステージコード)
                                    @Html.CustomTextBoxFor(Function(m) Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).ステージ一覧(indexJ).加算ランク, clazz:=className)
                                    @Html.CustomValidationMessageFor(Function(m) Model.評価グレード一覧.総合ステージ.グレード一覧(indexI).ステージ一覧(indexJ).加算ランク)
                                </td>
                            Next
                        </tr>
                    Next
                </table>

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
    <script src="~/Scripts/page/careerpath-evaluation/evaluation-grade-evaluation.js" charset="UTF-8"></script>
End Section
@section css
    <style type="text/css">
        .input-small {
            width: 40px !important;
        }

        .input-large {
            width: 60px !important;
        }
    </style>
End Section
