@ModelType EmployeeViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="popup-header">シート登録</div>
@Using Html.CustomBeginForm("CreateUpdateSheet", "Evaluation1on1", id:="createSheetForm", clazz:="popup-createSheet-form")
    @Html.AntiForgeryToken()
    @<text>
        <span class="error-message"></span>
        <div class="input-area">
            <div class="flex-center">
                <label>対象期間</label>
                <div class="input-group">
                    @Html.TextBoxFor(Function(m) m.シート登録.対象期間From, New With {.id = "datepicker-start", .placeholder = Model.DateFrom})
                    <span> - </span>
                    @Html.TextBoxFor(Function(m) m.シート登録.対象期間To, New With {.id = "datepicker-end", .placeholder = Model.DateTo})
                </div>
            </div>
            <div class="flex-center">
                <div class="input-group">
                    @Html.ComponentDatePickerFor(Function(m) m.シート登録.実施予定日, clazz:="datepicker Input-picker", id:="datepicker", clazzInputWrapp:="", clazzLabel:="")
                </div>
            </div>
            <span id="scheduledDateError" class="error-message-scheduledDate text-danger"></span>
            <div class="flex-center">
                <label>実施時間</label>
                <div class="input-group">
                    @Html.TextBoxFor(Function(m) Model.シート登録.実施時間From, New With {.id = "startTime", .class = "js-time-picker-start", .pattern = "([01][0-9]|2[0-3]):[0-5][0-9]", .placeholder = "00:00"})
                    <span> ー </span>
                    @Html.TextBoxFor(Function(m) Model.シート登録.実施時間To, New With {.id = "endTime", .class = "js-time-picker-end", .pattern = "([01][0-9]|2[0-3]):[0-5][0-9]", .placeholder = "00:00"})
                </div>
            </div>

            <div class="flex-center">
                <label>対象者</label>
                @Html.CustomDropDownListFor(Function(m) m.シート登録.対象者, Model.List氏名1, optionlLabel:="-", id:="employee", clazz:="employee-input")
            </div>

            <div class="flex-center">
                <label>メンター</label>
                @Html.CustomDropDownListFor(Function(m) m.シート登録.メンタ一, Model.List氏名2, optionlLabel:="-", id:="mentor")
            </div>
            @Html.HiddenFor(Function(m) m.シート登録.Id)
            @Html.HiddenFor(Function(m) m.DateFrom)
            @Html.HiddenFor(Function(m) m.DateTo)
        </div>

        <div class="popup-buttons">
            <button type="button" class="btn btn-default" id="close-popup2">戻る</button>
            <button type="submit" class="btn btn-default red mar-r-10">登録する</button>
        </div>
    </text>
End Using



