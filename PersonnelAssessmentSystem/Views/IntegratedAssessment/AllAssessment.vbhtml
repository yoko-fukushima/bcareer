@ModelType AllIntegratedAssessmentPageViewModel
@Code
    Dim sortValue As String = "未設定"
    If Model.SortFields IsNot Nothing AndAlso Model.SortFields.Count > 0 Then
        sortValue = String.Join(", ", Model.SortFields)
    End If
    Dim isStage = False
    Dim isEvaluation = False
End Code
<div class="l-page-wrapp">

    @Html.Partial("Headers/_AllAssessment")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <div class="l-year">
                @Using Html.CustomBeginForm("AllAssessment", "IntegratedAssessment", method:=FormMethod.Get)
                    @<div class="flex-left">
                        @Html.Hidden("year-all-assessment-input", Model.Year)
                        @Html.CustomDropDownListFor(Function(m) m.Year, Model.年度一覧, id:="year-all-assessment")
                    </div>
                End Using
                <div class="filter-and-sort-allassessment">
                    <div class="sort-display-name" id="btnSort">
                        <i class="fas fa-sort-amount-down">並べ替え:&nbsp @sortValue</i>
                        @Code
                            Dim sortOptions As New List(Of SelectListItem) From {
                                New SelectListItem With {.Value = "社員番号", .Text = "社員番号"},
                                New SelectListItem With {.Value = "氏名", .Text = "氏名"},
                                New SelectListItem With {.Value = "所属部署", .Text = "部門"},
                                New SelectListItem With {.Value = "役職", .Text = "役職"},
                                New SelectListItem With {.Value = "期", .Text = "期"},
                                New SelectListItem With {.Value = "ステージ（ランク）", .Text = "ステージ（ランク）"},
                                New SelectListItem With {.Value = "次期ステージ（ランク）", .Text = "次期ステージ（ランク）"}
                            }
                        End Code
                        @Html.Partial("Parts/_SortModal", sortOptions)
                    </div>
                    <div class="filter-display-name">
                        <i class="fa fa-filter">絞り込み:&nbsp @Model.FilterCondition</i>

                        <div id="filter-popup" class="modal fade" role="dialog">
                            <div class="modal-dialog" role="document">
                                <div class="modal-content">
                                    <div class="modal-body">
                                        <div Class="flex-center sort-field">
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">氏名</label>
                                                @Html.TextBoxFor(Function(m) m.FilterName, New With {.class = "form-control sort-select filter-input-name", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">部門</label>
                                                @Html.TextBoxFor(Function(m) m.FilterDepart, New With {.class = "form-control sort-select filter-input-depart", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">役職</label>
                                                @Html.TextBoxFor(Function(m) m.FilterPosition, New With {.class = "form-control sort-select filter-input-position", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">期</label>
                                                @Html.TextBoxFor(Function(m) m.FilterPeriod, New With {.class = "form-control sort-select filter-input-period", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">ステージ</label>
                                                @Html.TextBoxFor(Function(m) m.FilterCurrentStage, New With {.class = "form-control sort-select filter-input-current-stage", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">次期ステージ</label>
                                                @Html.TextBoxFor(Function(m) m.FilterNextStage, New With {.class = "form-control sort-select filter-input-next-stage", .placeholder = "検索値を入力"})
                                            </div>
                                        </div>
                                    </div>
                                    <div class="modal-footer">
                                        <button type="button" class="btn btn-secondary clear-filter" data-dismiss="modal">クリア</button>
                                        <button type="button" class="btn btn-primary submit-filter">絞り込み</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="l-top-process">
                <table class="t-all-process">
                    <tr class="darkbg">
                        <th colspan="3" class="t-all-item">被評価者名</th>
                        <th>部門</th>
                        <th>役職</th>
                        <th>期</th>
                        @If Model.IsReviewer OrElse PolicyUtil.IsEvaluationPermission() Then
                            isEvaluation = True
                            @<th>目標</th>
                            @<th>コンピテンシー </th>
                            @<th>コアバリュー</th>
                            @<th>総合評価</th>
                        End If
                        @If Model.IsReviewer OrElse PolicyUtil.IsStagePermission() Then
                            isStage = True
                            @<th>ステージ</th>
                            @<th>ランク</th>
                            @<th>次期ステージ</th>
                            @<th>次期ラング</th>
                        End If
                    </tr>
                    @If Model.AllAssessment IsNot Nothing AndAlso Model.AllAssessment.Count > 0 Then
                        @For Each item In Model.AllAssessment
                            @<tr>
                                <td class="t-item t-border">
                                    <img class="icon-user-all-progress" src="@Url.Action("AllImage", "EmployeeProfile", New With {.userSEQ = item.UserSEQ})" onerror="this.src='/img/noimage.png'" />
                                </td>
                                <td class="t-item t-border">@item.社員番号</td>
                                <td class="t-item t-border">@item.氏名</td>
                                <td class="t-item t-border">@item.所属部署</td>
                                <td class="t-item t-border">@item.役職</td>
                                <td class="t-item t-border">
                                    @item.Period
                                </td>
                                @If item.IsReviewer OrElse PolicyUtil.IsEvaluationPermission() Then
                                    @If item.目標管理_上期評価公開 OrElse item.目標管理_下期評価公開 Then
                                        @<td>
                                            @code
                                                Dim goalValue
                                                If item.評価回数 = 1 Then
                                                    goalValue = item.目標管理_上期最終評価
                                                Else
                                                    goalValue = item.目標管理_下期最終評価
                                                End If
                                            End Code
                                            @Html.CustomActionLink(goalValue.ToString(), "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                        </td>
                                    Else
                                        If isEvaluation Then
                                            @<td class="assessment-content">-</td>
                                        End If
                                    End If

                                    @If item.コンピテンシー評価公開 Then
                                        @<td>
                                            @Html.CustomActionLink(item.コンピテンシー_最終評価, "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                        </td>
                                    Else
                                        If isEvaluation Then
                                            @<td class="assessment-content">-</td>
                                        End If
                                    End If

                                    @If item.コアバリュー評価公開 Then
                                        @<td>
                                            @Html.CustomActionLink(item.コアバリュー_最終評価, "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                        </td>
                                    Else
                                        If isEvaluation Then
                                            @<td class="assessment-content">-</td>
                                        End If
                                    End If

                                    @If item.総合評価公開 Then
                                        @<td>
                                            @Html.CustomActionLink(item.総合評価, "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                        </td>
                                    Else
                                        If isEvaluation Then
                                            @<td class="assessment-content">-</td>
                                        End If
                                    End If
                                End If
                                @If item.IsReviewer OrElse PolicyUtil.IsStagePermission() Then
                                    @<td>
                                        @code
                                            Dim currentStage = If(item.期初ステージ > 0, String.Format("stage{0}", item.期初ステージ), "")
                                            Dim nextStage = If(item.来期ステージ > 0, String.Format("stage{0}", item.来期ステージ), "")
                                        End Code
                                        @Html.CustomActionLink(currentStage, "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                    </td>
                                    @<td>
                                        @Html.CustomActionLink(String.Format("{0}", item.期初ランク), "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                    </td>
                                    @<td>
                                        @Html.CustomActionLink(nextStage, "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                    </td>
                                    @<td>
                                        @Html.CustomActionLink(String.Format("{0}", item.来期ランク), "AssessmentDetail", "IntegratedAssessment", New With {Model.Year, .userSEQ = item.UserSEQ, .isEdit = False}, New With {.class = "assessment-content"})
                                    </td>
                                Else
                                    If isStage Then
                                        @<td class="assessment-content">-</td>
                                        @<td class="assessment-content">-</td>
                                        @<td class="assessment-content">-</td>
                                        @<td class="assessment-content">-</td>
                                    End If
                                End If
                            </tr>
                        Next
                    End If
                </table>
            </div>
            <div Class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/integrated-assessment/all-assessment.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/all-assessment.css">