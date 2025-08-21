@ModelType SheetMasterViewModel
<div class="l-page-wrapp notoppad">
    @Html.Partial("Parts/_Header1on1")
    <section Class="l-page-ttl-wrapp l-height-dashboard-second-header">
        @Html.Partial("_HeaderCommon1on1", Model)
    </section>
    <div class="l-wrapp-colomn1on1-dashboard">
        <aside class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1Dashboard", Model.EmployeeViewModel)
        </aside>
        @code
            Dim statusInfoList = New List(Of StatusInfo) From {
                New StatusInfo With {
                    .Id = 0,
                    .Text = "未実施",
                    .BackgroundColor = "green"
                },
                New StatusInfo With {
                    .Id = 1,
                    .Text = "実施済",
                    .BackgroundColor = "gray-status"
                }
            }

        End Code

        <aside class="column-content1on1 wrap-content-sheet1on1" id="content-area">
            <div class="l-top-dashboard-content wrap-form-sheet1on1">
                @Html.Partial("Parts/_BreadCrumb")
                @If Model.SheetEvaluationManagements IsNot Nothing AndAlso Model.SheetEvaluationManagements.SheetEvaluationManagement.Count > 0 AndAlso Model.SettingSheetQuestions.ListQuestion.Count > 0 Then
                    @code
                        Dim isDisabled As Boolean = False
                        Dim isImplementedButton As Boolean = False
                        If (Model.selectedUserId Is Nothing AndAlso Model.SheetEvaluationManagements.SheetEvaluationManagementNoneList.Status = 1) OrElse (Model.selectedUserId IsNot Nothing AndAlso Model.UserSEQ <> Model.SheetEvaluationManagements.SheetEvaluationManagementNoneList.対象者) OrElse (Model.selectedUserId IsNot Nothing AndAlso Model.UserSEQ <> Model.SheetEvaluationManagements.SheetEvaluationManagementNoneList.対象者) OrElse Model.SheetEvaluationManagements.SheetEvaluationManagementNoneList.Status = 1 Then
                            isDisabled = True
                        End If

                        If (Model.selectedUserId IsNot Nothing AndAlso Model.UserSEQ = Model.SheetEvaluationManagements.SheetEvaluationManagementNoneList.対象者) Then
                            isImplementedButton = True
                        End If
                    End Code
                    @Using Html.CustomBeginForm("InsertUpdateSheet1on1", "Evaluation1on1", FormMethod.Post, id:="sheet1on1-form")
                        @Html.AntiForgeryToken()


                        @<div class="container" data-page="sheet1on1">
                            <label class="l-title-sheet1on1">実施日時</label>
                            <div class="execution-time">

                                <div class="row-container">
                                    <div class="dropdown-status">
                                        @Html.ComponentDropDownListAndStatusInsideFor(Function(m) m.EvaluationId, Model.EvaluationListNew, statusInfoList, optionlLabel:=Nothing)
                                    </div>

                                    <div id="@(If(isDisabled, "", "btnTask1on1"))" class="icon-btn popup-btn">
                                        <i class="fas fa-ellipsis-v"></i>
                                    </div>
                                </div>
                                @Html.Partial("Parts/_TaskSheet1on1Modal", Model)
                            </div>
                            <div class="container-content-sheet1on1">
                                <div class="main-content-sheet1on1">
                                    <div class="section">
                                        <div class="row-container-aftersixm">
                                            <div class="label-container">
                                                <span class="label-bar"></span>
                                                <span class="label-text"><h2>6か月後の理想の姿</h2></span>
                                            </div>
                                            <div class="button-group l-left-sixmbutton">
                                                @Url.Button("目標シートを開", "TargetSheet", "Target", New With {.i = Model.AssessmentEmployeeId, .h = Model.Half}, isOpenTab:=True, clazz:="btn btn-default custom-button")
                                                @Url.Button("現在のキャリアパス", "CareerPath", "CareerPath", New With {.careerPathId = Model.キャリアパスId}, isOpenTab:=True, clazz:="btn btn-default custom-button")

                                            </div>
                                        </div>
                                        @Html.TextAreaFor(Function(m) m.SheetMaster.IdealImageAfter6M, If(isDisabled, New With {.rows = "10", .class = "full-width", .disabled = "disabled", .maxlength = "1000"}, New With {.rows = "10", .class = "full-width", .maxlength = "1000"}))
                                    </div>
                                    <div class="section">
                                        <div class="label-container">
                                            <span class="label-bar"></span>
                                            <span class="label-text" id="question-1"><h2>質問１）@Model.SettingSheetQuestions.ListQuestion(0).質問内容</h2></span>
                                        </div>
                                        <table>
                                            <thead>
                                                <tr>
                                                    <th></th>
                                                    <th class="l-center-header">成果／経験したこと</th>
                                                    <th class="l-center-header"> 重要性</th>
                                                    <th class="l-center-header"> 次のアクション</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @For i As Integer = 0 To Model.AnswerNo1Sheets.AnswerNo1Sheet.Count - 1
                                                    @<tr>
                                                        <td class="l-center-header l-category-1on1">@Html.DisplayFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).Category)</td>
                                                        <td>@Html.TextAreaFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).Experience, If(isDisabled, New With {.style = "width: 100%; height: 100%; border:none;", .rows = "1", .disabled = "disabled", .maxlength = "1000"}, New With {.style = "width: 100%; height: 100%; border:none;", .rows = "1", .maxlength = "1000"}))</td>
                                                        <td>@Html.TextAreaFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).Importance, If(isDisabled, New With {.style = "width: 100%; height: 100%; border:none;", .rows = "1", .disabled = "disabled", .maxlength = "1000"}, New With {.style = "width: 100%; height: 100%; border:none;", .rows = "1", .maxlength = "1000"}))</td>
                                                        <td>@Html.TextAreaFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).NextAction, If(isDisabled, New With {.style = "width: 100%; height: 100%; border:none;", .rows = "1", .disabled = "disabled", .maxlength = "1000"}, New With {.style = "width: 100%; height: 100%; border:none;", .rows = "1", .maxlength = "1000"}))</td>
                                                        @Html.HiddenFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).Id)
                                                        @Html.HiddenFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).SheetEvaluationManagementId)
                                                        @Html.HiddenFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).StaffNo)
                                                        @Html.HiddenFor(Function(m) m.AnswerNo1Sheets.AnswerNo1Sheet(i).Category)
                                                    </tr>
                                                Next

                                            </tbody>
                                        </table>
                                    </div>
                                    @For i As Integer = 1 To Model.SettingSheetQuestions.ListQuestion.Count() - 1
                                        @<div class="section">
                                            <div class="label-container">
                                                <span class="label-bar"></span>
                                                <span class="label-text"><h2> 質問 @Model.SettingSheetQuestions.ListQuestion(i).No ) 質問 @Model.SettingSheetQuestions.ListQuestion(i).質問内容</h2></span>
                                            </div>
                                            @If i > Model.AnswerSheets.AnswerSheet.Count() Then
                                                @Html.TextArea("AnswerSheets.AnswerSheet[" & (i - 1) & "].Answer", "", If(isDisabled, New With {.rows = "10", .class = "full-width", .disabled = "disabled", .maxlength = "1000"}, New With {.rows = "10", .class = "full-width", .maxlength = "1000"}))
                                            Else

                                                @Html.TextAreaFor(Function(m) m.AnswerSheets.AnswerSheet(i - 1).Answer, If(isDisabled, New With {.rows = "10", .class = "full-width", .disabled = "disabled", .maxlength = "1000"}, New With {.rows = "10", .class = "full-width", .maxlength = "1000"}))
                                                @Html.HiddenFor(Function(m) m.AnswerSheets.AnswerSheet(i - 1).Id)
                                                @Html.HiddenFor(Function(m) m.AnswerSheets.AnswerSheet(i - 1).SheetEvaluationManagementId)
                                                @Html.HiddenFor(Function(m) m.AnswerSheets.AnswerSheet(i - 1).StaffNo)
                                                @Html.HiddenFor(Function(m) m.AnswerSheets.AnswerSheet(i - 1).No)

                                            End If

                                        </div>
                                    Next
                                    <div class="section">
                                        <div class="plan-header">
                                            <div class="label-container">
                                                <span class="label-bar"></span>
                                                <span class="label-text"><h2> 前回設定したアクションプランの振り返りと次回アクションプラン</h2></span>
                                            </div>
                                            <button type="button" id="addRowBtn" class="add-btn @(If(isDisabled, "disabled-view", ""))">＋ 行追加</button>
                                        </div>
                                        <table id="actionPlanTable" class="table-setting-plan">
                                            <thead>
                                                <tr>
                                                    <th class="l-center-header"> 前回設定したアクションプラン</th>
                                                    <th class="l-center-header"> 振り返り</th>
                                                    <th class="l-center-header"> 次回アクションプラン</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                @Code
                                                    If Model.SettingPlans.ListPlan().Count() > 0 Then

                                                        For i As Integer = 0 To Model.SettingPlans.ListPlan.Count - 1
                                                            @<tr>
                                                                <td>@Html.TextAreaFor(Function(m) m.SettingPlans.ListPlan(i).PreviousPlan, If(isDisabled, New With {.Class = "textarea-size", .rows = "2", .disabled = "disabled", .maxlength = "1000"}, New With {.Class = "textarea-size", .rows = "2", .maxlength = "1000"}))</td>
                                                                <td>@Html.TextAreaFor(Function(m) m.SettingPlans.ListPlan(i).Review, If(isDisabled, New With {.Class = "textarea-size", .rows = "2", .disabled = "disabled", .maxlength = "1000"}, New With {.Class = "textarea-size", .rows = "2", .maxlength = "1000"}))</td>
                                                                <td>@Html.TextAreaFor(Function(m) m.SettingPlans.ListPlan(i).NextPlan, If(isDisabled, New With {.Class = "textarea-size", .rows = "2", .disabled = "disabled", .maxlength = "1000"}, New With {.Class = "textarea-size", .rows = "2", .maxlength = "1000"}))</td>
                                                                @Html.Hidden("SettingPlans.ListPlan[" & i & "].Id", Model.SettingPlans.ListPlan(i).Id)
                                                                @Html.Hidden("SettingPlans.ListPlan[" & i & "].Id", Model.SettingPlans.ListPlan(i).SheetEvaluationManagementId)
                                                                @Html.Hidden("SettingPlans.ListPlan[" & i & "].Id", Model.SettingPlans.ListPlan(i).StaffNo)

                                                            </tr>
                                                        Next
                                                    End If

                                                End Code
                                            </tbody>
                                        </table>
                                    </div>
                                    <div class="section">
                                        <div class="label-container">
                                            <span class="label-bar"></span>
                                            <span class="label-text"><h2>議事録</h2></span>
                                        </div>
                                        @Html.TextAreaFor(Function(m) m.SheetMaster.MemoMeeting, If(isDisabled, New With {.rows = "10", .class = "full-width", .disabled = "disabled", .maxlength = "1000"}, New With {.rows = "10", .class = "full-width", .maxlength = "1000"}))
                                    </div>
                                    <div class="section">
                                        <div class="label-container">
                                            <span class="label-bar"></span>
                                            <span class="label-text"><h2>本人メモ</h2></span>
                                        </div>
                                        @Html.TextAreaFor(Function(m) m.SheetMaster.StaffMemo, If(isDisabled, New With {.rows = "10", .class = "full-width", .disabled = "disabled", .maxlength = "1000"}, New With {.rows = "10", .class = "full-width", .maxlength = "1000"}))
                                    </div>
                                    <div class="button-container actions">
                                        @If isImplementedButton Then
                                            @Url.ButtonJS("実施済み", "", id:="implemented-evaluation-button", clazz:=If(isDisabled, "mar-l-20 submit-evaluation-button btn btn-default red mar-r-10 disabled-view", "mar-l-20 submit-evaluation-button btn btn-default red mar-r-10"))
                                            @Url.ButtonJS("一時保存する", "", id:="temp-save-button", clazz:=If(isDisabled, "mar-l-20 temp-save-button disabled-view", "mar-l-20 temp-save-button"))
                                        ElseIf Model.selectedUserId Is Nothing Then
                                            @Url.ButtonJS("提出する", "", id:="submit-evaluation-button", clazz:=If(isDisabled, "mar-l-20 submit-evaluation-button btn btn-default red mar-r-10 disabled-view", "mar-l-20 submit-evaluation-button btn btn-default red mar-r-10"))
                                            @Url.ButtonJS("一時保存する", "", id:="temp-save-button", clazz:=If(isDisabled, "mar-l-20 temp-save-button disabled-view", "mar-l-20 temp-save-button"))
                                        End If
                                    </div>
                                </div>
                                <div class="sidebar-content-sheet1on1">
                                    @If isImplementedButton Then
                                        @Url.ButtonJS("実施済み", "", id:="implemented-evaluation-button", clazz:=If(isDisabled, "mar-l-20 submit-evaluation-button mar-b-20 btn btn-default red mar-r-10 disabled-view", "mar-l-20 submit-evaluation-button mar-b-20 btn btn-default red mar-r-10"))
                                        @Url.ButtonJS("一時保存する", "", id:="temp-save-button", clazz:=If(isDisabled, "mar-l-20 temp-save-button vertical-margin disabled-view", "mar-l-20 temp-save-button vertical-margin"))
                                    ElseIf Model.selectedUserId Is Nothing Then
                                        @Url.ButtonJS("提出する", "", id:="submit-evaluation-button", clazz:=If(isDisabled, "mar-l-20 submit-evaluation-button mar-b-20 btn btn-default red mar-r-10 disabled-view", "mar-l-20 submit-evaluation-button mar-b-20 btn btn-default red mar-r-10"))
                                        @Url.ButtonJS("一時保存する", "", id:="temp-save-button", clazz:=If(isDisabled, "mar-l-20 temp-save-button vertical-margin disabled-view", "mar-l-20 temp-save-button vertical-margin"))
                                    End If

                                    <ul class="sidebar-menu">
                                        <li onclick="focusTextarea('SheetMaster_IdealImageAfter6M')" class="vertical-margin">
                                            ↓ 6か月後の理想の姿
                                        </li>
                                        <li onclick="focusTextarea('question-1')" Class="vertical-margin">↓ 質問 1</li>
                                        @For i As Integer = 1 To Model.SettingSheetQuestions.ListQuestion.Count() - 1
                                            Dim indexAnswer As Integer = i - 1
                                            @<li onclick="focusTextarea('AnswerSheets_AnswerSheet_@indexAnswer.ToString()__Answer')" Class="vertical-margin">↓ 質問 @(i + 1)</li>
                                        Next
                                        <li onclick="focusTextarea('actionPlanTable')" Class="vertical-margin">↓ アクションプラン</li>
                                        <li onclick="focusTextarea('SheetMaster_MemoMeeting')" Class="vertical-margin">↓ 議事録</li>
                                        <li onclick="focusTextarea('SheetMaster_StaffMemo')" Class="vertical-margin">↓ 本人メモ</li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                        @<div id="data-container" data-count="@Model.SettingPlans.ListPlan.Count"></div>
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.シート登録.Id)
                        @Html.HiddenFor(Function(m) m.SheetEvaluationManagements.SheetEvaluationManagementNoneList.Id)
                        @Html.HiddenFor(Function(m) m.SheetEvaluationManagementId)
                        @Html.HiddenFor(Function(m) m.SheetMaster.Id)
                        @Html.HiddenFor(Function(m) m.SheetMaster.SheetEvaluationManagementId)
                        @Html.HiddenFor(Function(m) m.UserSEQ)
                        @Html.HiddenFor(Function(m) m.社員番号)
                        @Html.HiddenFor(Function(m) m.isSelf)
                        @Html.HiddenFor(Function(m) m.selectedUserId)
                        @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)
                        @Html.HiddenFor(Function(m) m.キャリアパスId)
                        @Html.HiddenFor(Function(m) m.Half)
                        @Html.HiddenFor(Function(m) m.Status)
                        @Html.HiddenFor(Function(m) m.SheetEvaluationManagements.SheetEvaluationManagementNoneList.Id)
                        @Html.HiddenFor(Function(m) m.EvaluationId)
                        @Html.HiddenFor(Function(m) m.SheetMaster.DueDate)
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateFrom)
                        @Html.HiddenFor(Function(m) m.EmployeeViewModel.DateTo)

                    End Using
                End If

            </div>
            @Using Html.CustomBeginForm("DeleteSheet1on1", "Evaluation1on1", id:="delete-sheet-form")
                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.Id)
                @Html.HiddenFor(Function(m) m.DateFrom)
                @Html.HiddenFor(Function(m) m.DateTo)
            End Using
        </aside>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/evaluation1on1/sheet1on1.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/sort-modal.js" charset="UTF-8"></script>
    <script src="~/Scripts/page/evaluation1on1/popup-employee1on1.js" charset="UTF-8"></script>
    <script src="~/scripts/page/evaluation1on1/monthpicker.js"></script>
    <script src="~/Scripts/page/evaluation1on1/mothpicker-event.js" charset="UTF-8"></script>
    <script>
        window.SheetMasterViewModel = {
        Name: "@Model.Name",
        Position: "@Model.Position",
        DateStart: "@Model.DateStart"
    };
    </script>
    <script src="~/Scripts/page/evaluation1on1/print1on1.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/sheet1on1.css">
<link rel="stylesheet" type="text/css" href="~/Content/popup-evaluation1on1.css">
<link rel="stylesheet" type="text/css" href="~/Content/employee-evaluation1on1.css">
<link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/flick/jquery-ui.css">
