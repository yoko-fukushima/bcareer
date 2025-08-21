@ModelType EmployeeViewModel
<div class="l-page-wrapp notoppad">
    @Html.Partial("Parts/_Header1on1")
    <div class="l-wrapp-colomn1on1">
        <aside class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1General")
        </aside>

        <aside class="column-content1on1" id="content-area">
            <div class="l-wrap-top-content">
                @Html.Partial("Parts/_BreadCrumb")
                <h2 class="l-page1on1-subttl">質問の設定をする</h2>
                @Using Html.CustomBeginForm("SettingSheet", "Evaluation1on1")
                    @Html.AntiForgeryToken()
                    @<text>

                        <div class="container-setting-sheet">
                            <div class="top-table-action-question">
                                <span>※No1の質問は固定です。</span>
                                <div class="btn-above">
                                    <span id="add-line" class="">
                                        <svg xmlns="http://www.w3.org/2000/svg" x="0px" y="0px" width="24" height="24" viewBox="0 0 24 24" style="padding-top: 11px;">
                                            <path fill-rule="evenodd" d="M 11 2 L 11 11 L 2 11 L 2 13 L 11 13 L 11 22 L 13 22 L 13 13 L 22 13 L 22 11 L 13 11 L 13 2 Z"></path>
                                        </svg>行の追加
                                    </span>
                                </div>
                            </div>
                            <table id="data-table" class="t-question t-question-criteria">
                                <thead class="l-head-question1on1">
                                    <tr>
                                        <th class="">
                                        </th>
                                        <th class="t-questionlist-header">
                                            <div class="header">
                                                @Html.CustomNormalLabelFor(Function(m) m.SettingSheetQuestionViewModel(0).No)
                                            </div>
                                        </th>
                                        <th class="t-questionlist-header">
                                            <div class="header">
                                                @Html.CustomNormalLabelFor(Function(m) m.SettingSheetQuestionViewModel(0).質問内容)
                                            </div>
                                        </th>
                                        <th class="">
                                        </th>
                                    </tr>
                                </thead>
                                <tbody class="l-body-question1on1">
                                    @For i As Integer = 0 To Model.SettingSheetQuestionViewModel.Count - 1
                                        @Code
                                            Dim indexI = i
                                            Dim question As SettingSheetQuestionViewModel = Model.SettingSheetQuestionViewModel(i)
                                        End Code
                                        If i = 0 Then
                                            @<tr>
                                                <td class="icon-move"> <i class="fa fa-ellipsis-v" aria-hidden="false"></i> </td>
                                                <td Class="no-val"><input type="hidden" id="id-val-@question.No" value="@question.No" name="SettingSheetQuestionViewModel[@(i)].No" />@question.No</td>
                                                @Html.HiddenFor(Function(m) Model.SettingSheetQuestionViewModel(i).Id, New With {.class = "setting-sheet-id"})
                                                @Html.HiddenFor(Function(m) Model.SettingSheetQuestionViewModel(i).No, New With {.class = "setting-sheet-No"})
                                                <td class="question-val first-question"><input type="hidden" id="SettingSheetQuestionViewModel[@(i)].質問内容" value="この1ヶ月間を振り返って、うまくいったことや成果を出せたこと、 頑張ったことを教えてください。" name="SettingSheetQuestionViewModel[@(i)].質問内容" /> この1ヶ月間を振り返って、うまくいったことや成果を出せたこと、 頑張ったことを教えてください。</td>
                                                <td class="remove-row"> <i class="fa fa-minus"></i></td>
                                            </tr>
                                        Else
                                            @<tr>
                                                <td class="icon-move"> <i class="fa fa-ellipsis-v" aria-hidden="false"></i> </td>
                                                <td Class="no-val"><input type="hidden" id="id-val-@question.No" value="@question.No" name="SettingSheetQuestionViewModel[@(i)].No" />@question.No</td>
                                                @Html.HiddenFor(Function(m) Model.SettingSheetQuestionViewModel(i).Id, New With {.class = "setting-sheet-id"})
                                                @Html.HiddenFor(Function(m) Model.SettingSheetQuestionViewModel(i).No, New With {.class = "setting-sheet-No"})
                                                <td class="question-val"> @Html.CustomTextBoxFor(Function(x) x.SettingSheetQuestionViewModel(i).質問内容, Model.SettingSheetQuestionViewModel(i).質問内容)</td>
                                                <td class="remove-row"> <i class="fa fa-minus"></i></td>
                                            </tr>
                                        End If
                                    Next
                                </tbody>
                            </table>
                            <div class="flex-center l-buttons-wrapp">
                                @Url.ButtonJS("登録する", "", id:="registration-btn", clazz:="mar-l-20 red")
                            </div>
                        </div>

                        @Html.HiddenFor(Function(m) m.DateFrom)
                        @Html.HiddenFor(Function(m) m.DateTo)
                    </text>
                End Using

                @Using Html.CustomBeginForm("DeleteSettingSheet", "Evaluation1on1", id:="delete-form")
                    @Html.AntiForgeryToken()
                    @Html.Hidden("questionId", "")
                    @Html.HiddenFor(Function(m) m.DateFrom)
                    @Html.HiddenFor(Function(m) m.DateTo)

                End Using

            </div>
        </aside>
    </div>
</div>
<link rel="stylesheet" type="text/css" href="~/Content/employee/style.css">
<link rel="stylesheet" type="text/css" href="~/Content/setting-sheet.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/setting-sheet/setting-sheet.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
End Section

<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
