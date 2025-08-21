@ModelType EmployeeDetailViewModel

@Code
    ViewBag.IsAdminPage = True
    Dim pre1Action = New BreadCrumbUtil(Request, Session).GetPreAction()
    If pre1Action = "employeesheetretirees" Then
        ViewBag.EmployeeTagActive = 6
    Else
        ViewBag.EmployeeTagActive = 1
    End If
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Employee")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">社員情報詳細</h6>

    @Html.Partial("_EmployeeTabPartial")

    @Html.Partial("_MessagePartial")

    <section class="l-contents-wrapp">

        @Using Html.CustomBeginForm("EmployeeSheetDetail", "Employee")

            @Html.AntiForgeryToken()

            @<text>
                <input type="hidden" id="birth-day" value="@Model.生年月日" />
                <input type="hidden" id="joining-day" value="@Model.入社年月日" />
                <input type="hidden" id="retirement-day" value="@Model.退職年月日" />
                @Html.HiddenFor(Function(m) m.userSEQ)
                @Html.ComponentTextBoxFor(Function(m) m.社員番号, clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextBoxFor2(Function(m) m.姓, Function(m) m.名, customLabel:="姓 名", clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextBoxFor2(Function(m) m.姓カナ, Function(m) m.名カナ, customLabel:="姓 名(カナ)", clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentDropDownListFor(Function(m) m.性別, Model.性別一覧, clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentDropDownListFor(Function(m) m.キャリアパスId, Model.キャリアパス一覧, clazzInputWrapp:="half", clazzLabel:="half", optionlLabel:=Nothing)
                @Html.ComponentTextBoxFor(Function(m) m.所定労働時間, clazz:="custom-width", clazzInputWrapp:="half", clazzLabel:="half", sideText:="時間 / 日")
                @Html.ComponentTextBoxFor(Function(m) m.労働日数, clazz:="custom-width", clazzInputWrapp:="half", clazzLabel:="half", sideText:="日 / 年")
                @Html.ComponentDatePickerFor(Function(m) m.生年月日, clazz:="datepicker form-control", id:="input-birth-day", clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentDatePickerFor(Function(m) m.入社年月日, clazz:="datepicker form-control", id:="input-joining-day", clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentDatePickerFor(Function(m) m.退職年月日, clazz:="datepicker form-control", id:="input-retirement-day", clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextAreaFor(Function(m) m.退職理由, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:="10")
                @If (ViewBag.ErrorMessage > 0) Then
                    @<div>
                        <span>ViewBag.ErrorMessage</span>
                    </div>
                End If
                <div class="form-item">
                    @Html.CustomLabelFor(Function(m) m.メール受信区分, clazz:="half")
                    <div class="form-item_answer_vertical half">
                        <div class="mar-b-10" style="display:flex">
                            <div class="mar-r-10">
                                @Html.CustomRadioButtonFor(Function(m) m.メール受信区分, G.EMAIL_CATEGORY_ENABLE, id:="email-receive-employee")
                            </div>
                            <label for="email-receive-employee">社員のメールアドレスに送信します</label>
                        </div>
                        <div class="mar-b-10" style="display:flex">
                            <div class="mar-r-10">
                                @Html.CustomRadioButtonFor(Function(m) m.メール受信区分, G.EMAIL_CATEGORY_DISABLE, id:="email-receive-disable")
                            </div>
                            <label for="email-receive-disable">メールアドレスを登録しません</label>
                        </div>
                    </div>
                </div>
                @Html.ComponentTextBoxFor(Function(m) m.メールアドレス, idParent:="input-email", clazzInputWrapp:="half", clazzLabel:="half")

                <input type="hidden" id="operation" name="operation" value="" />

                <div class="l-buttons-wrapp">
                    <div class="flex-center">
                        @Url.ButtonReturn()
                    </div>

                    <div class="flex-center">
                        @If Model.userSEQ <> 0 Then
                            @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="black-dark")
                        End If

                        @Code
                            Dim css = "red "
                            If Model.UserSEQ <> 0 Then
                                css += "mar-l-20"
                            End If
                        End Code

                        @Url.ButtonJS("保存する", "", id:="save-button", clazz:=css)

                        @If Model.メール受信区分 = G.EMAIL_CATEGORY_ENABLE Then
                            @If Model.UserSEQ <> 0 Then
                                @Url.ButtonJS("送信する", "", id:="send-button", clazz:="mar-l-20 grey-dark")
                            End If
                        ElseIf Model.メール受信区分 = G.EMAIL_CATEGORY_DISABLE Then
                            @If Model.UserSEQ <> 0 Then
                                @Url.ButtonJS("認証情報をPDFで出力する", "", id:="pdf-button", clazz:="mar-l-20 grey-dark")
                            End If
                        End If
                    </div>
                </div>
            </text>
        End Using
    </section>
</div>

<link rel="stylesheet" type="text/css" href="~/Content/employee-sheet-detail.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/employee/employee-sheet-detail.js" charset="UTF-8"></script>
End Section
