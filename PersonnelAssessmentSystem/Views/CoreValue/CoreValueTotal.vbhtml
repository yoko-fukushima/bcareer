@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

@code
    Dim headerCount = 2

    If Model.評価対象者評価 IsNot Nothing Then
        headerCount += 1
    End If

    headerCount += Model.評価者評価一覧.Count

    If Model.一次評価者評価 IsNot Nothing Then
        headerCount += 1
    End If

    If Model.二次評価者評価 IsNot Nothing Then
        headerCount += 1
    End If

    headerCount += 1
End Code

@ModelType CoreValueTotalSheetViewModel

<div class="l-page-wrapp @If PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then @<text> notoppad</text> End If">

    @If PolicyUtil.IsSameUser(Model.評価対象者SEQ) Then
        @Html.Partial("Headers/_SelfProgressManagement")
    Else
        @Html.Partial("Headers/_BossCoreValueReview")
    End If

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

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

        <section class="l-contents-wrapp">

            @*@Html.Partial("_MessagePartial")*@

            <div class="l-lslimtable-wrapp">

                @Using Html.CustomBeginForm("CoreValueTotal", "CoreValue")

                    @Html.AntiForgeryToken()

                    @<text>
                        @Html.HiddenFor(Function(m) m.year, New With {.id = "year"})
                        @Html.HiddenFor(Function(m) m.評価対象者SEQ)
                        @Html.HiddenFor(Function(m) m.CareerPathId)
                        @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)
                        @Html.HiddenFor(Function(m) m.Status)

                        @If Model.コアバリュー設定 = 0 Then
                            '<!-- Fixed evaluate -->
                            @<table Class="otherstable_evaluation">
                                <tr>
                                    <th colspan="@(headerCount) " class="t-red">@(Model.Year)年度 評価対象者：@(Model.評価対象者名)</th>
                                </tr>
                                <!-- 氏名 -->
                                <th></th>
                                <th></th>
                                <!-- 評価対象者 -->
                                @If Model.評価対象者評価 IsNot Nothing Then
                                    @<th>@Model.評価対象者評価.評価者名</th>
                                End If
                                <!-- 1次評価者 -->
                                @If Model.一次評価者評価 IsNot Nothing Then
                                    @<th>@Model.一次評価者評価.評価者名</th>
                                End If

                                <!-- 2次評価者 -->
                                @If Model.二次評価者評価 IsNot Nothing Then
                                    @<th>@Model.二次評価者評価.評価者名</th>
                                End If

                                <!-- 評価 -->
                                @For j = 0 To Model.コアバリュー目標一覧.Count - 1
                                    @code Dim indexJ = j End Code
                                    @<tr class="evaluator @If (j + 1) = Model.評価者評価一覧.Count Then @<text>t-border</text> End If">
                                        <td>@(j + 1)</td>
                                        <td>@Model.コアバリュー目標一覧(j).タイトル</td>
                                        @If Model.評価対象者評価 IsNot Nothing Then
                                            @<td>@Model.評価対象者評価.評価一覧(j).グレード</td>
                                        End If

                                        <!-- 1次評価者 -->
                                        @If Model.一次評価者評価 IsNot Nothing Then
                                            @If Model.一次評価者評価入力 Then
                                                @<td>
                                                    @Html.HiddenFor(Function(m) m.一次評価者評価.評価一覧(indexJ).No)
                                                    @Html.CustomDropDownListFor(Function(m) m.一次評価者評価.評価一覧(indexJ).評価, FormatUtil.ConvertList(Model.グレード一覧, Model.一次評価者評価.評価一覧(indexJ).評価), optionlLabel:="-", clazz:="first-grade w100")
                                                </td>
                                            Else
                                                @<td>
                                                    @Code
                                                        Dim value = ""
                                                        Dim grade = Model.グレード一覧.Find(Function(m) m.Value = Model.一次評価者評価.評価一覧(indexJ).評価)
                                                        If grade IsNot Nothing Then
                                                            value = grade.Text
                                                        End If
                                                    End Code
                                                    @value
                                                </td>
                                            End If

                                        End If

                                        <!-- 2次評価者 -->
                                        @If Model.二次評価者評価 IsNot Nothing Then
                                            @If Model.二次評価者評価入力 Then
                                                @<td>
                                                    @Html.HiddenFor(Function(m) m.二次評価者評価.評価一覧(indexJ).No)
                                                    @Html.CustomDropDownListFor(Function(m) m.二次評価者評価.評価一覧(indexJ).評価, FormatUtil.ConvertList(Model.グレード一覧, Model.二次評価者評価.評価一覧(indexJ).評価), optionlLabel:="-", clazz:="second-grade w100")
                                                </td>
                                            Else
                                                @<td>
                                                    @Code
                                                        Dim value = ""
                                                        Dim grade = Model.グレード一覧.Find(Function(m) m.Value = Model.二次評価者評価.評価一覧(indexJ).評価)
                                                        If grade IsNot Nothing Then
                                                            value = grade.Text
                                                        End If
                                                    End Code
                                                    @value
                                                </td>
                                            End If
                                        End If
                                    </tr>
                                Next
                                <tr>
                                    <td colspan="2"> 総合評価</td>
                                    <!-- 評価対象者 -->
                                    @If Model.評価対象者評価 IsNot Nothing Then
                                        @<td class="t-yellow t-red">@Model.評価対象者評価.最終評価</td>
                                    End If

                                    <!-- 1次評価者 -->
                                    @If Model.一次評価者評価 IsNot Nothing Then
                                        @<td id="first-grade-sum" class="t-yellow t-red">@Model.一次評価者評価.最終評価</td>
                                    End If

                                    <!-- 2次評価者 -->
                                    @If Model.二次評価者評価 IsNot Nothing Then
                                        @<td id="second-grade-sum" class="t-yellow t-red">@Model.二次評価者評価.最終評価</td>
                                    End If
                                </tr>
                            </table>
                        Else
                            '<!-- 360 evaluate -->
                            @<div class="table-container">
                                <table class="otherstable_evaluation_360">
                                    <tr>
                                        <th colspan="@(headerCount)" class="t-red sticky-header">@(Model.year)年度 評価対象者 ：@(Model.評価対象者名)</th>
                                    </tr>

                                    <!-- 氏名 -->
                                    <tr>
                                        <th></th>
                                        <th></th>
                                        <!-- 評価対象者 -->
                                        @If Model.評価対象者評価 IsNot Nothing Then
                                            @<th>@Model.評価対象者評価.評価者名</th>
                                        End If

                                        <!-- 評価者 -->
                                        @For Each item In Model.評価者評価一覧
                                            @<th>@item.評価者名</th>
                                        Next
                                        <!-- 最終評価	 -->
                                        @If Model.評価対象者評価 IsNot Nothing Then
                                            @<th>最終評価</th>
                                        End If

                                    </tr>

                                    <!-- 評価 -->
                                    @For j = 0 To Model.コアバリュー目標一覧.Count - 1
                                        @code Dim indexJ = j End Code
                                        @<tr class="evaluator @If (j + 1) = Model.評価者評価一覧.Count Then @<text>t-border</text> End If">
                                            <td>@(j + 1)</td>
                                            <td>@Model.コアバリュー目標一覧(j).タイトル</td>
                                            @If Model.評価対象者評価 IsNot Nothing Then
                                                @<td>@Model.評価対象者評価.評価一覧(j).グレード</td>
                                            End If

                                            <!-- 評価者 -->
                                            @For Each a In Model.評価者評価一覧
                                                @<td>@a.評価一覧(j).グレード</td>
                                            Next
                                            <!-- 最終評価	 -->
                                            @If Model.評価対象者評価 IsNot Nothing Then
                                                @<td id="final-evaluation " class="t-yellow t-red">@Model.ListTotalCriteria(j)</td>
                                            End If
                                        </tr>
                                    Next
                                    <!-- 最終評価 -->
                                    <tr>
                                        <td colspan="2"> 評価者別最終評価</td>
                                        <!-- 評価対象者 -->
                                        @If Model.評価対象者評価 IsNot Nothing Then
                                            @<td class="t-yellow t-red">@Model.評価対象者評価.最終評価</td>
                                        End If

                                        <!-- 評価者 -->
                                        @For Each a In Model.評価者評価一覧
                                            @<td class="t-yellow t-red">@(a.最終評価)</td>
                                        Next
                                        <!-- 最終評価 -->
                                        @If Model.Final360Evaluate IsNot Nothing Then
                                            @<td id="final-evaluation " class="t-yellow t-red">@Model.Final360Evaluate</td>
                                        End If
                                    </tr>
                                    <tr>
                                        <!-- 評価者 -->
                                        <td colspan="2"></td>
                                        <!-- 評価対象者 -->
                                        @If Model.評価対象者評価 IsNot Nothing AndAlso Not Model.IsShowOpenButton AndAlso Not Model.IsShowSaveFinalGradeButton Then
                                            @<td>
                                                @If Model.評価対象者評価.評価済み AndAlso Not Model.評価公開 Then
                                                    @Url.ButtonJS("差し戻しする", "", clazz:="360-core-revert-button grey-dark", value:=Model.評価対象者評価.UserSEQ)
                                                End If
                                            </td>
                                        End If

                                        <!-- 評価者 -->
                                        @For i As Integer = 0 To Model.評価者評価一覧.Count - 1
                                            @If Model.評価者評価一覧 IsNot Nothing AndAlso Not Model.IsShowOpenButton AndAlso Not Model.IsShowSaveFinalGradeButton Then
                                                @<td>
                                                    @If Model.評価者評価一覧(i).評価済み AndAlso Not Model.評価公開 Then
                                                        @Url.ButtonJS("差し戻しする", "", clazz:="360-core-revert-button grey-dark", value:=Model.評価者評価一覧(i).UserSEQ)
                                                    End If
                                                </td>
                                            End If
                                        Next
                                    </tr>
                                </table>
                            </div>
                        End If

                        <table class="otherstable_unevaluation">
                            <tr>
                                <th>未評価者一覧</th>
                            </tr>
                            @For Each name In Model.未評価者名一覧
                                @<tr>
                                    <td>@name</td>
                                </tr>
                            Next
                        </table>

                        <!-- 本人コメント -->
                        <div Class="mar-t-50">
                            <table Class="t-corevalue-comment">
                                <tr>
                                    <th>本人コメント</th>
                                </tr>
                                <tr>
                                    <!-- 空白を表示のため、スペースや改行は禁止 -->
                                    <td class="t-pre">@Model.本人コメント</td>
                                </tr>
                            </table>
                        </div>

                        <!-- 上長コメント -->
                        <div Class="mar-t-50">
                            <table Class="t-corevalue-comment">
                                <tr>
                                    <th>上長コメント</th>
                                </tr>
                                <tr>
                                    @If Model.IsShowApprove1Button Or Model.IsShowApprove2Button Or (Model.IsShowSaveFinalGradeButton And Model.IsShowOpenButton) Then
                                        @<!-- 編集の場合 -->
                                        @<td class="t-barL t-left">
                                            @Html.CustomTextAreaFor(Function(m) m.二次評価者コメント, rows:=10, clazz:="w100")
                                            @Html.CustomValidationMessageFor(Function(m) m.二次評価者コメント)
                                        </td>
                                    Else
                                        @<!-- 閲覧の場合 -->
                                        @<!-- 空白を表示のため、スペースや改行は禁止 -->
                                        @<td class="t-pre">@Model.二次評価者コメント</td>
                                    End If
                                </tr>
                            </table>
                        </div>

                        <input type="hidden" id="operation" name="operation" value="" />

                        <div class="l-buttons-wrapp">
                            <div class="flex-center">
                                @Url.ButtonReturn()
                            </div>

                            <div class="flex-center">
                                @If Model.IsShowApprove1Button Then
                                    @If Not Model.IsShowRemand1Button Then
                                        @Url.ButtonJS("承認する", "", id:="approve1", clazz:="red")
                                    Else
                                        @Url.ButtonJS("差し戻しする", "", id:="remand-button1", clazz:="grey-dark")
                                        @Url.ButtonJS("承認する", "", id:="approve1", clazz:="mar-l-20 red")
                                    End If
                                ElseIf Model.IsShowApprove2Button Then
                                    @If Not Model.IsShowRemand2Button Then
                                        @Url.ButtonJS("承認する", "", id:="approve2", clazz:="red")
                                    Else
                                        @Url.ButtonJS("差し戻しする", "", id:="remand-button2", clazz:="grey-dark")
                                        @Url.ButtonJS("承認する", "", id:="approve2", clazz:="mar-l-20 red")
                                    End If
                                ElseIf Model.IsShowSaveFinalGradeButton Or Model.IsShowOpenButton Then
                                    If Model.IsShowSaveFinalGradeButton And Model.IsShowOpenButton Then
                                        @Url.ButtonJS("評価保存する", "", id:="save", clazz:="grey-dark")
                                        @Url.ButtonJS("評価公開する", "", id:="open", clazz:="mar-l-20 red")
                                    ElseIf Model.IsShowOpenButton Then
                                        @Url.ButtonJS("評価公開する", "", id:="open", clazz:="red")
                                    End If
                                End If
                            </div>
                        </div>
                    </text>
                End Using
            </div>
        </section>
    </div>

    @If Model.評価対象者評価 IsNot Nothing Then
        @Using Html.CustomBeginForm("RemandCoreValue", "Notification", FormMethod.Get, id:="remand-form1")
            @Html.Hidden("i", Model.AssessmentEmployeeId)
            @Html.Hidden("notificationUserSEQ", Model.評価対象者評価.UserSEQ)
        End Using
    End If

    @If Model.一次評価者評価 IsNot Nothing Then
        @Using Html.CustomBeginForm("RemandCoreValue", "Notification", FormMethod.Get, id:="remand-form2")
            @Html.Hidden("i", Model.AssessmentEmployeeId)
            @Html.Hidden("notificationUserSEQ", Model.一次評価者評価.UserSEQ)
        End Using
    ElseIf Model.評価対象者評価 IsNot Nothing Then
        @<!-- 一次評価者が Nothing の場合は一次評価者と二次評価者が同じ場合のため、評価対象者に差戻する -->
        @Using Html.CustomBeginForm("RemandCoreValue", "Notification", FormMethod.Get, id:="remand-form2")
            @Html.Hidden("i", Model.AssessmentEmployeeId)
            @Html.Hidden("notificationUserSEQ", Model.評価対象者評価.UserSEQ)
        End Using
    End If
</div>

@Using Html.CustomBeginForm("CoreValueRevert", "CoreValue", id:="self-core-value-evaluation")
    @Html.AntiForgeryToken()
    @Html.HiddenFor(Function(m) Model.AssessmentEmployeeId)
    @<input type="hidden" name="reviewedEmployeeId" />
End Using

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/core-value/core-value-total.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="/Content/CoreValueTotal.css">