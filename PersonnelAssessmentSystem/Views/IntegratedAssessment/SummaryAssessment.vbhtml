@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

@ModelType List(Of IntegratedAssessmentPageViewModel)
<div class="l-page-wrapp">

    @Html.Partial("Headers/_SummaryAssessment")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")
            <div class="title-summary-page">
                <span class="title-summary-header-year"></span>
                <span class="title-summary-header-title">Summary</span>
            </div>
            <div class="header-summary-page">
                <img class="header-summary-icon" src="@Url.Action("Image", "EmployeeProfile", New With {.userSEQ = User.Identity.GetUserId()})" onerror="this.src='/img/noimage.png'" />
                <div class="header-summary-button">
                    <div class="btn btn-solid">
                        <a class="summary-button-link" href="#" id="printButton">
                            プリントアウト
                        </a>
                    </div>
                    <p class="summary-button-header-1">@User.Identity.GetFurigana()</p>
                    <p class="summary-button-header-2">@User.Identity.GetName()</p>
                </div>
                <table class="header-summary-table">
                    <tr class="summary-table-header">
                        <th>STAGE</th>
                        <th>役職</th>
                        <th>部署</th>
                    </tr>
                    <tr class="summary-table-body">
                        <td class="summary-stage-value-header">-</td>
                        <td class="summary-position-value-header">-</td>
                        <td class="summary-depart-value-header">-</td>
                    </tr>
                </table>
            </div>
            <div class="body-summary-page">
                <div class="body-summary-content">
                    <div class="body-summary-content-child">
                        <p class="body-summary-title">総合評価</p>
                        <p class="body-summary-final">-</p>
                    </div>
                    <div class="body-summary-content-child">
                        <p class="body-summary-title">コンピテンシー</p>
                        <div class="body-summary-competency">
                            <h4>最終評価</h4>
                            <div class="body-summary-separator"></div>
                            <h4 class="summary-competency-value">-</h4>
                        </div>
                    </div>
                    <div class="body-summary-content-child">
                        <p class="body-summary-title">コアバリュー</p>
                        <div class="body-summary-core">
                            <h4>最終評価</h4>
                            <div class="body-summary-separator"></div>
                            <h4 class="summary-core-value">-</h4>
                        </div>
                    </div>
                    <div class="body-summary-content-child">
                        <p class="body-summary-title">スキルマップ</p>
                        <div class="body-summary-skill">
                            <h4>平均点</h4>
                            <div class="body-summary-separator"></div>
                            <h4 class="summary-skillmap-value">-</h4>
                        </div>
                    </div>
                </div>
                <div class="body-summary-content">
                    <div class="body-summary-content-child">
                        <p class="body-summary-title">目標達成</p>
                        <div class="body-summary-goal-first body-summary-goal-hidden">
                            <p class="summary-first-value">-</p>
                        </div>
                        <div class="body-summary-goal-second">
                            <div>
                                <p>上期</p>
                                <p class="summary-first-value">-</p>
                            </div>
                            <div class="body-summary-separator"></div>
                            <div>
                                <p>下期</p>
                                <p class="summary-second-value">-</p>
                            </div>
                        </div>
                    </div>
                    <div class="body-summary-content-child">
                        <canvas id="summary-chart-competency"></canvas>
                    </div>
                    <div class="body-summary-content-child">
                        <canvas id="summary-chart-core"></canvas>
                    </div>
                    <div class="body-summary-content-child">
                        <canvas id="summary-chart-skillmap"></canvas>
                    </div>
                </div>
            </div>
            <div class="table-summary-page">
                <p class="table-summary-title">過去の評価の推移</p>
                <table>
                    <thead>
                        <tr>
                            <th colspan="2" rowspan="2">年度</th>
                            <th rowspan="2">STAGE</th>
                            <th colspan="2">目標達成</th>
                            <th rowspan="2">コンピテンシー</th>
                            <th rowspan="2">コアバリュー</th>
                            <th rowspan="2">スキルマップ</th>
                            <th rowspan="2">総合評価</th>
                            <th rowspan="2"></th>
                        </tr>
                        <tr>
                            <th>上期</th>
                            <th>下期</th>
                        </tr>
                    </thead>
                    <tbody>
                        @if Model IsNot Nothing AndAlso Model.Count > 0 Then
                            @For each item In Model
                                @Code
                                    Dim rowSpan = ""
                                    Dim colSpan = ""
                                    Dim mboFirstE2 = "-"
                                    Dim mboSecondE2 = "-"
                                    Dim competencyE2 = "-"
                                    Dim coreE2 = "-"
                                    Dim skillMapE2 = "-"
                                    Dim totalE2 = "-"
                                    Dim mboFirstE1 = "-"
                                    Dim mboSecondE1 = "-"
                                    Dim competencyE1 = "-"
                                    Dim coreE1 = "-"
                                    Dim skillMapE1 = "-"
                                    Dim totalE1 = "-"
                                    Dim position = "-"
                                    Dim depart = "-"
                                    Dim stage = "-"
                                    Dim timeEval = "-"
                                    If item.E2 IsNot Nothing Then
                                        rowSpan = "3"
                                        If item.E2.目標管理評価回数 = 1 Then
                                            colSpan = "2"
                                        End If
                                        mboFirstE2 = If(item.E2.目標管理_上期評価公開, item.E2.目標管理_上期最終評価, "-")
                                        mboSecondE2 = If(item.E2.目標管理_下期評価公開, item.E2.目標管理_下期最終評価, "-")
                                        competencyE2 = If(item.E2.コンピテンシー評価公開, item.E2.コンピテンシー_最終評価, "-")
                                        coreE2 = If(item.E2.コアバリュー評価公開, item.E2.コアバリュー_最終評価, "-")
                                        skillMapE2 = If(item.E2.スキルマップ_ウエイト点数 <> 0, item.E2.スキルマップ_ウエイト点数, "-")
                                        totalE2 = If(item.E2.評価公開, item.E2.総合評価, "-")
                                        position = item.E2.役職
                                        depart = item.E2.所属部署
                                        stage = item.E2.期初ステージ
                                        timeEval = item.E2.目標管理評価回数
                                    End If
                                    If item.E1 IsNot Nothing Then
                                        If item.E1.目標管理評価回数 = 1 Then
                                            colSpan = "2"
                                        End If
                                        mboFirstE1 = If(item.E1.目標管理_上期評価公開, item.E1.目標管理_上期最終評価, "-")
                                        mboSecondE1 = If(item.E1.目標管理_下期評価公開, item.E1.目標管理_下期最終評価, "-")
                                        competencyE1 = If(item.E1.コンピテンシー評価公開, item.E1.コンピテンシー_最終評価, "-")
                                        coreE1 = If(item.E1.コアバリュー評価公開, item.E1.コアバリュー_最終評価, "-")
                                        skillMapE1 = If(item.E1.スキルマップ_ウエイト点数 <> 0, item.E1.スキルマップ_ウエイト点数, "-")
                                        totalE1 = If(item.E1.評価公開, item.E1.総合評価, "-")
                                        position = item.E1.役職
                                        depart = item.E1.所属部署
                                        stage = item.E1.期初ステージ
                                        timeEval = item.E1.目標管理評価回数
                                    End If
                                    Dim mboFirstF = If(item.F.目標管理_上期評価公開, item.F.目標管理_上期最終評価, "-")
                                    Dim mboSecondF = If(item.F.目標管理_下期評価公開, item.F.目標管理_下期最終評価, "-")
                                    Dim skillMapF = If(item.F.スキルマップ_ウエイト点数 <> 0, item.F.スキルマップ_ウエイト点数, "-")
                                    Dim totalF = If(item.F.評価公開, item.F.総合評価, "-")
                                End Code
                                @If item.F IsNot Nothing Then
                                    @<tr>
                                        <td class="table-td-year" rowspan=@rowSpan>@String.Format("{0}年", item.Year) </td>
                                        <td>
                                            総合
                                            @Html.Hidden("summary-year-value", item.Year)
                                            @Html.Hidden("summary-chart-comprank", item.CompetenciesRank)
                                            @Html.Hidden("summary-chart-compname", item.CompetenciesName)
                                            @Html.Hidden("summary-chart-corerank", item.CoreValueRank)
                                            @Html.Hidden("summary-chart-corename", item.CoreValueName)
                                            @Html.Hidden("summary-chart-skillmap-rank", item.SkillMapRank)
                                            @Html.Hidden("summary-chart-skillmap-name", item.SkillMapName)
                                            @Html.Hidden("summary-position-value", position)
                                            @Html.Hidden("summary-depart-value", depart)
                                        </td>
                                        <td class="summary-stage-value">@stage</td>
                                        @Html.Hidden("summary-time-eval", timeEval)
                                        @If item.E2 Is Nothing Then
                                            @If colSpan = "2" Then
                                                @<td colspan=@colSpan class="summary-second-value">@mboSecondE1</td>
                                            Else
                                                @<td class="summary-first-value">@mboFirstE1</td>
                                                @<td class="summary-second-value">@mboSecondE1</td>
                                            End If
                                            @<td class="summary-competency-value">@competencyE1</td>
                                            @<td class="summary-core-value">@coreE1</td>
                                            @<td class="summary-skillmap-value">@skillMapE1</td>
                                            @<td class="summary-final-value">@totalE1</td>
                                            @<td>
                                                @Url.ButtonJS("表示", "", clazz:="selected-row-summary")
                                            </td>
                                        Else
                                            @If colSpan = "2" Then
                                                @<td colspan=@colSpan class="summary-second-value">@mboSecondF</td>
                                            Else
                                                @<td class="summary-first-value">@mboFirstF</td>
                                                @<td class="summary-second-value">@mboSecondF</td>
                                            End If
                                            @<td class="summary-competency-value">@item.F.コンピテンシー_最終評価</td>
                                            @<td class="summary-core-value">@item.F.コアバリュー_最終評価</td>
                                            @<td class="summary-skillmap-value">@skillMapF</td>
                                            @<td class="summary-final-value">@totalF</td>
                                            @<td>
                                                @Url.ButtonJS("表示", "", clazz:="selected-row-summary")
                                            </td>
                                        End If
                                    </tr>
                                End If
                                @If item.E2 IsNot Nothing Then
                                    @<tr>
                                        <td>
                                            2回目
                                        </td>
                                        <td class="summary-stage-value">@item.E2.期初ステージ</td>
                                        @If colSpan = "2" Then
                                            @<td colspan=@colSpan class="summary-second-value">@mboSecondE2</td>
                                        Else
                                            @<td class="summary-first-value">@mboFirstE2</td>
                                            @<td class="summary-second-value">@mboSecondE2</td>
                                        End If
                                        <td class="summary-competency-value">@competencyE2</td>
                                        <td class="summary-core-value">@coreE2</td>
                                        <td class="summary-skillmap-value">@skillMapE2</td>
                                        <td class="summary-final-value">
                                            @totalE2
                                            @Html.Hidden("summary-position-value", position)
                                            @Html.Hidden("summary-depart-value", depart)
                                        </td>
                                        <td>
                                            @Url.ButtonJS("表示", "", clazz:="selected-row-summary")
                                        </td>
                                    </tr>
                                    @<tr>
                                        @If item.E1 IsNot Nothing Then
                                            @<td>
                                                1回目
                                            </td>
                                            @<td class="summary-stage-value">@item.E1.期初ステージ</td>
                                            @If colSpan = "2" Then
                                                @<td colspan=@colSpan class="summary-second-value">@mboSecondE1</td>
                                            Else
                                                @<td class="summary-first-value">@mboFirstE1</td>
                                                @<td class="summary-second-value">@mboSecondE1</td>
                                            End If
                                            @<td class="summary-competency-value">@competencyE1</td>
                                            @<td class="summary-core-value">@coreE1</td>
                                            @<td class="summary-skillmap-value">@skillMapE1</td>
                                            @<td class="summary-final-value">
                                                @totalE1
                                                @Html.Hidden("summary-position-value", position)
                                                @Html.Hidden("summary-depart-value", depart)
                                            </td>
                                            @<td>
                                                @Url.ButtonJS("表示", "", clazz:="selected-row-summary")
                                            </td>
                                        End If
                                    </tr>
                                End If
                                    Next
                        End If
                    </tbody>
                </table>
            </div>
        </section>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script src="~/Scripts/page/integrated-assessment/summary-assessment.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/integrated-assessment/summary-assessment-print.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/summary-assessment.css">
