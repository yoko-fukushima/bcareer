@ModelType CareerPathGradePageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 3
    ViewBag.CareerPathEvaluationTagActive = 3
    ViewBag.GradeTagActive = 2
    Dim indexI As Integer = 0
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Html.Partial("_MessagePartial")

    @Using Html.CustomBeginForm("GradeValue", "CareerPathEvaluation", method:=FormMethod.Get, id:="careerpath-select-form")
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

        @Using Html.CustomBeginForm("GradeValue", "CareerPathEvaluation")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.グレード一覧.CareerPathId)

            @<text>
                @Html.Partial("_GradeTabPartial", Model.グレード一覧.CareerPathId)

                <!-- 目標上期 -->
                @If Model.評価対象.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                    @Html.HiddenFor(Function(m) m.グレード一覧.目標上期.CareerPathId)
                    @<h3 class="evaluation-grade-sub-title">目標上期</h3>
                    @<table class="t-evaluation-grade">
                        <tr>
                            <th>評価名</th>
                            @For indexI = 0 To Model.グレード一覧.目標上期.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.グレード一覧.目標上期.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.グレード一覧.目標上期.Grades(indexI).名前)
                                    @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.目標上期.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">点数</th>
                            @For indexI = 0 To Model.グレード一覧.目標上期.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.グレード一覧.目標上期.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.目標上期.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                    </table>
                End If

                <!-- 目標下期 -->
                @Html.HiddenFor(Function(m) m.グレード一覧.目標下期.CareerPathId)
                <h3 class="evaluation-grade-sub-title">目標下期</h3>
                <table class="t-evaluation-grade">
                    <tr>
                        <th>評価名</th>
                        @For indexI = 0 To Model.グレード一覧.目標下期.Grades.Count - 1
                            @<th>
                                @Html.HiddenFor(Function(m) m.グレード一覧.目標下期.Grades(indexI).No)
                                @Html.CustomTextBoxFor(Function(m) m.グレード一覧.目標下期.Grades(indexI).名前, clazz:="")
                                @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.目標下期.Grades(indexI).名前)
                            </th>
                        Next
                    </tr>
                    <tr>
                        <th class="t-barR">点数</th>
                        @For indexI = 0 To Model.グレード一覧.目標下期.Grades.Count - 1
                            @<td>
                                @Html.CustomTextBoxFor(Function(m) m.グレード一覧.目標下期.Grades(indexI).点数)
                                @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.目標下期.Grades(indexI).点数)
                            </td>
                        Next
                    </tr>
                </table>

                <!-- コンピテンシー -->
                @If Model.評価対象.コンピテンシー評価フラグ Then
                    @Html.HiddenFor(Function(m) m.グレード一覧.コンピテンシー.CareerPathId)
                    @<h3 class="evaluation-grade-sub-title">コンピテンシー</h3>
                    @<table class="t-evaluation-grade">
                        <tr>
                            <th>評価名</th>
                            @For indexI = 0 To Model.グレード一覧.コンピテンシー.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.グレード一覧.コンピテンシー.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.グレード一覧.コンピテンシー.Grades(indexI).名前, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.コンピテンシー.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">点数</th>
                            @For indexI = 0 To Model.グレード一覧.コンピテンシー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.グレード一覧.コンピテンシー.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.コンピテンシー.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                    </table>
                End If

                <!-- コアバリュー -->
                @If Model.評価対象.コアバリュー評価フラグ Then
                    @Html.HiddenFor(Function(m) m.グレード一覧.コアバリュー.CareerPathId)
                    @<h3 class="evaluation-grade-sub-title">コアバリュー</h3>
                    @<table class="t-evaluation-grade">
                        <tr>
                            <th>評価名</th>
                            @For indexI = 0 To Model.グレード一覧.コアバリュー.Grades.Count - 1
                                @<th>
                                    @Html.HiddenFor(Function(m) m.グレード一覧.コアバリュー.Grades(indexI).No)
                                    @Html.CustomTextBoxFor(Function(m) m.グレード一覧.コアバリュー.Grades(indexI).名前, clazz:="")
                                    @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.コアバリュー.Grades(indexI).名前)
                                </th>
                            Next
                        </tr>
                        <tr>
                            <th Class="t-barR">点数</th>
                            @For indexI = 0 To Model.グレード一覧.コアバリュー.Grades.Count - 1
                                @<td>
                                    @Html.CustomTextBoxFor(Function(m) m.グレード一覧.コアバリュー.Grades(indexI).点数)
                                    @Html.CustomValidationMessageFor(Function(m) m.グレード一覧.コアバリュー.Grades(indexI).点数)
                                </td>
                            Next
                        </tr>
                    </table>
                End If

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
    <script src="~/Scripts/page/careerpath-evaluation/evaluation-grade-value.js" charset="UTF-8"></script>
End Section
