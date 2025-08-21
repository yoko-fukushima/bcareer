const page = {};

var dateValue = $("#datepicker-start").val();
if (dateValue) {
    var dateObj = new Date(dateValue);
    var formatter = new Intl.DateTimeFormat("ja-JP", { year: "numeric", month: "2-digit" });
    var formattedDate = formatter.format(dateObj);

    $("#datepicker-start").val(formattedDate);
}
var dateValue = $("#datepicker-end").val();
if (dateValue) {
    var dateObj = new Date(dateValue);
    var formatter = new Intl.DateTimeFormat("ja-JP", { year: "numeric", month: "2-digit" });
    var formattedDate = formatter.format(dateObj);
    $("#datepicker-end").val(formattedDate);
}
var dateValue = $("#datepicker").val();
if (dateValue) {
    var dateObj = new Date(dateValue);  
    var formatter = new Intl.DateTimeFormat("ja-JP", { year: "numeric", month: "2-digit", day: "2-digit" });
    var formattedDate = formatter.format(dateObj);
    $("#datepicker").val(formattedDate);
}
var dateValue = $("#startTime").val();
if (dateValue) {
    var dateObj = new Date(dateValue);  
    var formatter = new Intl.DateTimeFormat("ja-JP", { hour: "2-digit", minute: "2-digit" });
    var formattedDate = formatter.format(dateObj);
    $("#startTime").val(formattedDate);
}
var dateValue = $("#endTime").val();
if (dateValue) {
    var dateObj = new Date(dateValue);  
    var formatter = new Intl.DateTimeFormat("ja-JP", { hour: "2-digit", minute: "2-digit" });
    var formattedDate = formatter.format(dateObj);
    $("#endTime").val(formattedDate);
}

const id =  $('#CreateSheet input[name="シート登録.Id"][type="hidden"]').val()
const dueDateStart = $('#CreateSheet input[name="シート登録.対象期間From"]').val()
const dueDateEnd = $('#CreateSheet input[name="シート登録.対象期間To"]').val()
const planTime = $('#CreateSheet input[name="シート登録.実施予定日"]').val()
const evaluationTimeFrom = $('#CreateSheet input[name="シート登録.実施時間From"]').val()
const evaluationTimeTo = $('#CreateSheet input[name="シート登録.実施時間To"]').val()
const mentee = $('#CreateSheet select[name="シート登録.対象者"]').val()
const mentor = $('#CreateSheet select[name="シート登録.メンタ一"]').val()

popUpClearTask = function () {
    $('#CreateSheet input[name="シート登録.Id"][type="hidden"]').val('')
    $('#CreateSheet input[name="シート登録.対象期間From"]').val($('#datepicker-start-sidebar').val());
    $('#CreateSheet input[name="シート登録.対象期間To"]').val($('#datepicker-end-sidebar').val());
    $('#CreateSheet input[name="シート登録.実施予定日"]').val('')
    $('#CreateSheet input[name="シート登録.実施時間From"]').val('')
    $('#CreateSheet input[name="シート登録.実施時間To"]').val('')
    $('#CreateSheet select[name="シート登録.対象者"]').val('')
    $('#CreateSheet select[name="シート登録.メンタ一"]').val('')
}

popUpRevertTask = function () {
    $('#CreateSheet input[name="シート登録.Id"][type="hidden"]').val(id)
    $('#CreateSheet input[name="シート登録.対象期間From"]').val(dueDateStart)
    $('#CreateSheet input[name="シート登録.対象期間To"]').val(dueDateEnd)
    $('#CreateSheet input[name="シート登録.実施予定日"]').val(planTime)
    $('#CreateSheet input[name="シート登録.実施時間From"]').val(evaluationTimeFrom)
    $('#CreateSheet input[name="シート登録.実施時間To"]').val(evaluationTimeTo)
    $('#CreateSheet select[name="シート登録.対象者"]').val(mentee)
    $('#CreateSheet select[name="シート登録.メンタ一"]').val(mentor)
}

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('保存しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}
page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

$(document).ready(function () {
    let countListPlan = document.getElementById("data-container").getAttribute("data-count");
    var rowIndex = parseInt(countListPlan, 10);
    $("#addRowBtn").click(function () {
        var newRow = `
               <tr>
                    <td><textarea  name="SettingPlans.ListPlan[${rowIndex}].PreviousPlan" class="form-control textarea-size" rows="1"></textarea></td>
                    <td><textarea name="SettingPlans.ListPlan[${rowIndex}].Review" class="form-control textarea-size" rows="1"></textarea></td>
                    <td><textarea name="SettingPlans.ListPlan[${rowIndex}].NextPlan" class="form-control textarea-size" rows="1"></textarea></td>
                    <input type="hidden" name="SettingPlans.ListPlan[${rowIndex}].Id" value="0">
                </tr>`;
        $("#actionPlanTable tbody").append(newRow);
        rowIndex++;
    });
    $("#EvaluationId").change(function () {
        var selectedValue = $(this).val();
        var selectedUserId = $("#selectedUserId").val();
        var targetDateFrom = $("#EmployeeViewModel_DateFrom").val();
        var targetDateTo = $("#EmployeeViewModel_DateTo").val();
        var url = "/Evaluation1on1/Sheet1on1?EvaluationId=" + encodeURIComponent(selectedValue);
        if (selectedUserId.trim() !== "") {
            url += "&selectedUserId=" + encodeURIComponent(selectedUserId);
        }
        if (targetDateFrom.trim() !== "" && targetDateTo.trim() !== "") {
            url += "&TargetPeriodFrom=" + encodeURIComponent(targetDateFrom) + "&TargetPeriodTo=" + encodeURIComponent(targetDateTo);
        }

        window.location.href = url;
    });
    $(".temp-save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        $("#Status").val(2);
        const targetForm = $("#sheet1on1-form");
        if (targetForm.valid()) {
            submitAction.removeCommaFromDelimiterYen();
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
        $("#statusField").val(2);
    });
    $(".submit-evaluation-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        $("#Status").val(1);
        const targetForm = $("#sheet1on1-form");
        if (targetForm.valid()) {
            submitAction.removeCommaFromDelimiterYen();
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#implemented-evaluation-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        $("#Status").val(1);
        const targetForm = $("#sheet1on1-form");
        if (targetForm.valid()) {
            submitAction.removeCommaFromDelimiterYen();
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#btnTask1on1").click(function () {
        $("#popupOverlay").fadeIn();
    });
    $(".close-btn, #popupOverlay").click(function (event) {
        if (event.target.id === "popupOverlay" || $(event.target).hasClass("close-btn")) {
            $("#popupOverlay").fadeOut();
        }
    });    

    $("#triggerAddSheet").click(function (event) {
        event.preventDefault();
        popUpClearTask();
        $("#popupOverlay").fadeOut("fast", function () {
            $("#createSheetPoppup")
                .prop("disabled", false)
                .css("visibility", "visible")
                .show();

            setTimeout(function () {
                $("#createSheetPoppup").trigger("click");
            }, 300);
        });

        $("#createSheetPoppup").on("click", createSheetTask);
    });

    $("#triggerEditSheet").click(function (event) {
        event.preventDefault();
        popUpRevertTask();
        $("#popupOverlay").fadeOut("fast", function () {
            $("#createSheetPoppup")
                .prop("disabled", false)
                .css("visibility", "visible")
                .show();

            setTimeout(function () {
                $("#createSheetPoppup").trigger("click");
            }, 300);
        });

        $("#createSheetPoppup").on("click", editSheet);;
    });

    $("#triggerDeleteSheet").click(function (event) {
        event.preventDefault();
        $("#popupOverlay").fadeOut();
        var sheetId = $(this).data("sheet-id");
        $("input[name='Id']").val(sheetId);
        var dateFrom = $("#EmployeeViewModel_DateFrom").val();
        $("input[name='DateFrom']").val(dateFrom);
        var dateTo = $("#EmployeeViewModel_DateTo").val();
        $("input[name='DateTo']").val(dateTo);
        page.setDelete();
        const targetForm = $("#delete-sheet-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });   


    $("#triggerDownloadPdfSheet").click(function (event) {
        event.preventDefault();      
        $("#popupOverlay").fadeOut("fast", function () {
            $("#createSheetPoppup")
                .prop("disabled", false)
                .css("visibility", "visible")
                .show();

            setTimeout(function () {
                $("#printButton").trigger("click");
            }, 300);
        });       
    });



});
function showPopup() {
    $("body").addClass("no-scroll");
    document.getElementById("popup").style.display = "block";
    document.querySelectorAll("[id=close-popup1]").forEach(element => {
        element.style.display = "block";
    });
}

function closePopup1() {
    $("body").removeClass("no-scroll");
    document.getElementById("popup").style.display = "none";
    document.querySelectorAll("[id=close-popup1]").forEach(element => {
        element.style.display = "none";
    });
}
function editSheet() {
    $("body").addClass("no-scroll");
    popUpRevertTask();
    document.getElementById("CreateSheet").style.display = "block";
    document.querySelectorAll("[id=close-popup2]").forEach(element => {
        element.style.display = "block";
    });
}
function createSheetTask() {
    $("body").addClass("no-scroll");
    popUpClearTask();
    document.getElementById("CreateSheet").style.display = "block";
    document.querySelectorAll("[id=close-popup2]").forEach(element => {
        element.style.display = "block";
    });
}
function focusTextarea(textareaId) {
    var textarea = document.getElementById(textareaId);
    if (textarea) {
        textarea.focus();
        textarea.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }
}