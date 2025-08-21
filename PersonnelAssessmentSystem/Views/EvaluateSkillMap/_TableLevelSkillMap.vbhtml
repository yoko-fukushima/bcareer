@ModelType EvaluateSkillMapViewModel
@code
    Dim isShowTable = True
    For i As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count - 1
        If Model.SkillMapSettingInfo.Stage.Details(i).Expansions.Count = 0 Then
            isShowTable = False
        End If
    Next
End Code
@If isShowTable Then
    @<div class="level-skill-map partition">
        <div class="level-skill-map-header partition-title">
            <div Class="title-header">
                <h2 class="sub-title-header">【チームの総合スキルレベル俯瞰表】</h2>
            </div>
        </div>
        @If Model.SkillMapSettingInfo.Stage.Details.Count > 0 AndAlso Model.SkillMapSettingInfo.Stage.Details(0).Expansions.Count > 0 Then
            @<div class="table-wrapper partition-element" style="max-height: unset">
                <table class="level-skill-map-table">
                    <thead>
                        <tr>
                            @For i As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count - 1
                                If i = 0 Then
                                    @<th class="level-skill-map-table-title">@Model.SkillMapSettingInfo.Stage.Details(i).Expansions(0).ExpansionTitle</th>
                                End If
                                @<th Class="level-skill-map-table-title">@Model.SkillMapSettingInfo.Stage.Details(i).Expansions(0).Content</th>
                            Next
                        </tr>
                    </thead>
                    <tbody>
                        @code
                            Dim maxRow = 0
                            For i As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count - 1
                                If Model.SkillMapSettingInfo.Stage.Details(i).Expansions.Count > maxRow Then
                                    maxRow = Model.SkillMapSettingInfo.Stage.Details(i).Expansions.Count
                                End If
                            Next
                        End Code
                        @For row As Integer = 1 To maxRow - 1
                            If row = 1 Then
                                @For rowInside As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count
                                    @<tr class="none-first-column">
                                        @If rowInside = 0 Then
                                            @For col As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count - 1
                                                @code
                                                    Dim currentStageClass = If(Model.SkillMapSettingInfo.Stage.Details(col).IsCurrentStage, "current-stage", "")
                                                End Code
                                                @If col = 0 Then
                                                    @code
                                                        Dim rowSpan = Model.SkillMapSettingInfo.Stage.Details.Count + 1
                                                    End Code
                                                    @If Model.SkillMapSettingInfo.Stage.Details(rowInside).Expansions.Count <= row Then
                                                        @<td></td>
                                                    Else
                                                        @<td rowspan="@rowSpan">@Model.SkillMapSettingInfo.Stage.Details(rowInside).Expansions(row).ExpansionTitle</td>
                                                    End If
                                                End If
                                                @If Model.SkillMapSettingInfo.Stage.Details(col).Expansions.Count <= row Then
                                                    @<td></td>
                                                Else
                                                    @<td class="@currentStageClass">@Model.SkillMapSettingInfo.Stage.Details(col).Expansions(row).Content</td>
                                                End If
                                            Next
                                        Else
                                            @code

                                                Dim key As Integer = -1
                                                Dim value As Single = -1
                                                Dim enumerator As IEnumerator(Of KeyValuePair(Of Integer, Single)) = Model.SkillMapSettingInfo.Stage.StageRatio.GetEnumerator()
                                                If enumerator.MoveNext() Then
                                                    key = enumerator.Current.Key
                                                    value = enumerator.Current.Value
                                                    Model.SkillMapSettingInfo.Stage.StageRatio.Remove(key)
                                                End If
                                            End Code
                                            @For col As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count - 1
                                                @code
                                                    Dim redLineClass = If(Model.SkillMapSettingInfo.Stage.Details(col).Detail.Order = key, "red-line", "")
                                                    Dim currentStageClass = If(Model.SkillMapSettingInfo.Stage.Details(col).IsCurrentStage, "current-stage", "")
                                                End Code
                                                @<td class="@redLineClass @currentStageClass" data-ratio="@value"></td>
                                            Next
                                        End If
                                    </tr>
                                Next
                                Continue For
                            End If

                            @<tr>
                                @For col As Integer = 0 To Model.SkillMapSettingInfo.Stage.Details.Count - 1
                                    If col = 0 Then
                                        @If Model.SkillMapSettingInfo.Stage.Details(col).Expansions.Count <= row Then
                                            @<td></td>
                                        Else
                                            @<td>@Model.SkillMapSettingInfo.Stage.Details(col).Expansions(row).ExpansionTitle</td>
                                        End If
                                    End If
                                    @code
                                        Dim currentStageClass = If(Model.SkillMapSettingInfo.Stage.Details(col).IsCurrentStage, "current-stage", "")
                                    End Code
                                    @If Model.SkillMapSettingInfo.Stage.Details(col).Expansions.Count <= row Then
                                        @<td></td>
                                    Else
                                        @<td class="@currentStageClass">@Model.SkillMapSettingInfo.Stage.Details(col).Expansions(row).Content</td>
                                    End If
                                Next
                            </tr>
                        Next
                    </tbody>
                </table>
            </div>
        End If
    </div>
End If
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/table-level-skill-map.js" charset="UTF-8"></script>
End Section
