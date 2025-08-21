@ModelType EvaluateSkillMapViewModel
<div class="overall-avarage-score partition">
    @code
        Dim cssClas = If(Model.DisplayItem.Sort, "space-between", "")
    End Code
    <div class="overall-avarage-score-header @cssClas partition-title">
        <div class="title-header">
            <h2 class="sub-title-header">【スキルマップ】</h2>
        </div>
        @If Model.DisplayItem.全体の平均点 AndAlso Model.SkillMapEvaluationInfo.EvaluationList.Count > 0 AndAlso Model.SkillMapEvaluationInfo.ShowTotalAverageScore Then
            @<div Class="score-number-header">
                <h2> 全体の平均点 :     &nbsp</h2>
                <label class="score-number">@Model.SkillMapEvaluationInfo.AverageScore.ToString("F2")</label>
            </div>
        End If

        <div class="form-action">
            <div class="display-name">
                @If Model.DisplayItem.Sort Then
                    @<div Class="sort-display-name" data-sort="@Model.SkillMapEvaluationInfo.SortCondition" id="btnSort">
                        @If Model.SkillMapEvaluationInfo.SortCondition.Equals("昇順") Then
                            @<i Class="fas fa-sort-amount-up"></i>
                        Else
                            @<i Class="fas fa-sort-amount-down"></i>
                        End If
                    </div>
                    @<span style="margin-left: 3px;"> 並べ替え:</span>@<strong>&nbsp @Model.SkillMapEvaluationInfo.SortCondition</strong>
                End If

                @If Model.DisplayItem.Filter Then
                    @<div Class="filter-display-name" id="btn-filter">
                        <i Class="fas fa-filter"></i>
                    </div>
                    @<div class="hidden-filter">
                        <div class="filter-box-search">
                            @Html.CustomTextBoxFor(Function(m) Model.SkillMapEvaluationInfo.FilterCondition, clazz:="filter-input", placeholder:="検索値を入力")
                            <i class="fas fa-search"></i>
                        </div>
                    </div>
                    @<span style="margin-left: 3px;"> 絞り込み : </span>
                    @<strong>@Model.SkillMapEvaluationInfo.FilterConditionDisplay</strong>
                End If
            </div>

            @If Model.DisplayItem.ExplainText_Evaluator Then
                @<div style="font-size: 12px">※一覧に名前がある社員は、<strong>「上で選択された社員に、評価された人（被評価者）」</strong>です。</div>
            End If
            @If Model.DisplayItem.ExplainText_Evaluated Then
                @<div style="font-size: 12px">※一覧に名前がある社員は、<strong>「上で選択した社員を、評価した人（評価者）」</strong>です。</div>
            End If
        </div>
    </div>

    <div class="table-wrapper partition-element">
        <table class="red-table">
            <thead>
                <tr>
                    <th data-column-index="1" Class="header-table-evaluation-skillmap" rowspan="2"> 大分類</th>
                    <th data-column-index="2" class="header-table-evaluation-skillmap" rowspan="2"> 中分類</th>
                    <th data-column-index="3" class="header-table-evaluation-skillmap" rowspan="2"> 小分類</th>
                    <th data-column-index="4" class="header-table-evaluation-skillmap" rowspan="2"> スキル</th>
                    @For i As Integer = 0 To Model.SkillMapEvaluationInfo.EvaluationList.Count - 1
                        @code
                            Dim userName = If((Model.DisplayItem.自己評価_confirm OrElse Model.DisplayItem.自己評価_evaluate) AndAlso i = 0, "自己評価",
                                FormatUtil.UserName(If(Model.SkillMapEvaluationInfo.IsUsedEvaluatorList, Model.SkillMapEvaluationInfo.EvaluationList(i).EvaluatorInfo, Model.SkillMapEvaluationInfo.EvaluationList(i).EvaluatedInfo)))
                        End Code
                        @<th>
                            @If Model.DisplayItem.IsHideCheckbox OrElse userName = "自己評価" Then
                                @<label>@userName</label>
                            Else
                                @<div class="th-checked">
                                    @Html.CustomCheckBoxFor(Function(m) Model.SkillMapEvaluationInfo.EvaluationList(i).IsChecked, id:=String.Format("Model.SkillMapEvaluationInfo.EvaluationList[{0}].IsChecked", i))
                                    <label for="@String.Format("Model.SkillMapEvaluationInfo.EvaluationList[{0}].IsChecked", i)" class="lbl-checkbox">@userName</label>
                                </div>
                            End If
                        </th>
                    Next
                </tr>
                <tr>
                    @For i As Integer = 0 To Model.SkillMapEvaluationInfo.EvaluationList.Count - 1
                        @code
                            Dim background = Model.SkillMapEvaluationInfo.EvaluationList(i).BackgroundColor
                            Dim textColor = Model.SkillMapEvaluationInfo.EvaluationList(i).TextColor
                        End Code
                        @<th data-evaluate-index="@i" Class="average-score border-top-table @background @textColor">@Model.SkillMapEvaluationInfo.EvaluationList(i).AverageScore.ToString("F2")</th>
                        @Html.HiddenFor(Function(x) Model.SkillMapEvaluationInfo.EvaluationList(i).Evaluation.Id)
                        @Html.HiddenFor(Function(x) Model.SkillMapEvaluationInfo.EvaluationList(i).Evaluation.EvaluatedId)
                        @Html.HiddenFor(Function(x) Model.SkillMapEvaluationInfo.EvaluationList(i).Evaluation.EvaluatorId)
                    Next
                </tr>
            </thead>
            <tbody>
                @For i As Integer = 0 To Model.SkillMapSettingInfo.Majors.Count - 1
                    @For j As Integer = 0 To Model.SkillMapSettingInfo.Majors(i).Middles.Count - 1
                        @For k As Integer = 0 To Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls.Count - 1
                            @For h As Integer = 0 To Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls(k).Skills.Count - 1
                                @<tr>
                                    @If j = 0 AndAlso k = 0 AndAlso h = 0 Then
                                        @code
                                            Dim majorRowSpan = 0
                                            Model.SkillMapSettingInfo.Majors(i).Middles.ForEach(Sub(x)
                                                                                                    x.Smalls.ForEach(Sub(y)
                                                                                                                         majorRowSpan += y.Skills.Count
                                                                                                                     End Sub)
                                                                                                End Sub)
                                        End Code
                                        @<td rowspan="@majorRowSpan" data-column-index="1">@Model.SkillMapSettingInfo.Majors(i).Major.Name</td>
                                    End If

                                    @If k = 0 AndAlso h = 0 Then
                                        @code
                                            Dim middleRowSpan = 0
                                            Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls.ForEach(Sub(x)
                                                                                                              middleRowSpan += x.Skills.Count
                                                                                                          End Sub)
                                        End Code
                                        @<td rowspan="@middleRowSpan" data-column-index="2" class="bl-none">@Model.SkillMapSettingInfo.Majors(i).Middles(j).Middle.Name</td>
                                    End If

                                    @If h = 0 Then
                                        @code
                                            Dim smallRowSpan = Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls(k).Skills.Count
                                        End Code
                                        @<td rowspan="@smallRowSpan" data-column-index="3" class="bl-none">@Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls(k).Small.Name</td>
                                    End If
                                    <td data-column-index="4" class="bl-none">@Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls(k).Skills(h).Content</td>
                                    @For emp As Integer = 0 To Model.SkillMapEvaluationInfo.EvaluationList.Count - 1
                                        For evalua As Integer = 0 To Model.SkillMapEvaluationInfo.EvaluationList(emp).EvaluationDetails.Count - 1
                                            If Model.SkillMapEvaluationInfo.EvaluationList(emp).EvaluationDetails(evalua).SkillMapSkillId = Model.SkillMapSettingInfo.Majors(i).Middles(j).Smalls(k).Skills(h).Id Then
                                                @If Model.DisplayItem.自己評価_evaluate OrElse Model.DisplayItem.Evaluate_Others_Score_evaluate Then
                                                    @<td data-evaluate-index="@emp" class="text-center">@Html.ComponentDropDownListFor(Function(m) Model.SkillMapEvaluationInfo.EvaluationList(emp).EvaluationDetails(evalua).Score, FormatUtil.ConvertList(Model.ScoreList, Model.SkillMapEvaluationInfo.EvaluationList(emp).EvaluationDetails(evalua).Score), clazzInputWrapp:="half", clazzLabel:="half", idParent:="dropdown-select-evaluate", optionlLabel:=Nothing)</td>
                                                    @Html.HiddenFor(Function(m) Model.SkillMapEvaluationInfo.EvaluationList(emp).EvaluationDetails(evalua).Id)
                                                End If
                                                @If Model.DisplayItem.自己評価_confirm OrElse Model.DisplayItem.Evaluate_Others_Score_confirm Then
                                                    @<td data-evaluate-index="@emp" class="text-center">@Model.SkillMapEvaluationInfo.EvaluationList(emp).EvaluationDetails(evalua).Score</td>
                                                End If
                                            End If
                                        Next
                                    Next
                                </tr>
                            Next
                        Next
                    Next
                Next
            </tbody>
        </table>
    </div>
</div>
