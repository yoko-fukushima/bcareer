@ModelType CareerPathPeriodPageViewModel
<div class="table-wrapper">
    <table class="table-period">
        <thead>
            <tr>
                <th>総合評価</th>
                <th>期</th>
                <th>評価開始月</th>
                <th>評価終了月</th>
                <th>目標管理　提出納期</th>
                <th>目標管理　自己評価　提出納期</th>
                <th class="col-th">
                    ・コアバリュー
                    <br />
                    ・コンピテンシー　　自己評価　提出納期
                </th>
                <th>
                    社員通知設定
                    <br />
                    <span class="bottom-th">
                        ※提出期日近に未提出の社員に通知します。
                    </span>
                </th>
                <th>通知時刻</th>
            </tr>
        </thead>
        <tbody>
            @For i As Integer = 0 To Model.CareerPathDeadline.Details.Count - 1
                @code
                    Dim rowSpan = Model.目標管理評価回数
                End Code
                @<tr>
                    @If i Mod rowSpan = 0 Then
                        @<td rowspan="@rowSpan">@String.Format("{0}回目", Model.CareerPathDeadline.Details(i).EvaluatingGoals)</td>
                    End If
                    @If rowSpan = 1 Then
                        @<td>-</td>
                    Else
                        @If Model.CareerPathDeadline.Details(i).Half = 1 Then
                            @<td>上期</td>
                        Else
                            @<td>下期</td>
                        End If
                    End If
                    <td>@Html.ComponentDropDownListFor(Function(m) Model.CareerPathDeadline.Details(i).StartMonth, FormatUtil.ConvertList(Model.CareerPathDeadline.月一覧, Model.CareerPathDeadline.Details(i).StartMonth), optionlLabel:=Nothing, clazzLabel:="hidden", label:="")</td>
                    <td>@Html.ComponentDropDownListFor(Function(m) Model.CareerPathDeadline.Details(i).EndMonth, FormatUtil.ConvertList(Model.CareerPathDeadline.月一覧, Model.CareerPathDeadline.Details(i).EndMonth), optionlLabel:=Nothing, clazzLabel:="hidden", label:="")</td>
                    <td>@Html.ComponentDatePickerFor(Function(m) Model.CareerPathDeadline.Details(i).TargetDeadline, clazz:="datepicker form-control", clazzLabel:="hidden")</td>
                    <td>@Html.ComponentDatePickerFor(Function(m) Model.CareerPathDeadline.Details(i).TargetEvaluationDeadline, clazz:="datepicker form-control", clazzLabel:="hidden")</td>

                    @If i Mod rowSpan = 0 Then
                        @<td rowspan="@rowSpan">@Html.ComponentDatePickerFor(Function(m) Model.CareerPathDeadline.Details(i).CmpCoreEvaluationDeadline, clazz:="datepicker form-control", clazzLabel:="hidden")</td>
                    End If
                    @If i = 0 Then
                        @<td rowspan="@Model.CareerPathDeadline.Details.Count">
                            <div class="checkbox-group">
                                @Html.ComponentCheckBoxFor(Function(m) Model.CareerPathDeadline.Remind1Week, clazzLabel:="")
                                @Html.ComponentCheckBoxFor(Function(m) Model.CareerPathDeadline.Remind3Day, clazzLabel:="")
                                @Html.ComponentCheckBoxFor(Function(m) Model.CareerPathDeadline.Remind1Day, clazzLabel:="")
                                @Html.ComponentCheckBoxFor(Function(m) Model.CareerPathDeadline.RemindToday, clazzLabel:="")
                            </div>
                        </td>
                        @<td rowspan="@Model.CareerPathDeadline.Details.Count">
                            <div class="form-item_validation_wrapper ">
                                <div class="form-item_answer">
                                    <select class="form-control ex-form-drop-down-list " id="CareerPathDeadline_NoticeTime" name="CareerPathDeadline.NoticeTime">
                                        @For Each item In Model.CareerPathDeadline.通知時刻
                                            @code
                                                Dim selected = (item.Value = New DateTime(Model.CareerPathDeadline.NoticeTime.Ticks).ToString("HH:mm")) OrElse (item.Value = "09:00" AndAlso Model.CareerPathDeadline.NoticeTime.Ticks = 0)
                                            End Code
                                            @If selected Then
                                                @<option value="@item.Value" selected>@item.Text</option>
                                            Else
                                                @<option value="@item.Value">@item.Text</option>
                                            End If
                                        Next
                                    </select>
                                </div>
                            </div>
                        </td>
                    End If
                    @Html.HiddenFor(Function(x) Model.CareerPathDeadline.Details(i).Half)
                    @Html.HiddenFor(Function(x) Model.CareerPathDeadline.Details(i).EvaluatingGoals)
                </tr>
            Next
        </tbody>
    </table>
</div>
<div Class="error-message-area">
    <span id="error-message" Class="error-message"></span>
</div>