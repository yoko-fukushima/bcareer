
document.addEventListener("DOMContentLoaded", function () {
    var listSheet = document.getElementById("listSheet");
    listSheet.addEventListener("click", showPopup);

    document.querySelectorAll("[id=close-popup1]").forEach(element => {
        element.addEventListener("click", closePopup1);
    });

    var createSheetPoppup = document.getElementById("createSheetPoppup");
    createSheetPoppup.addEventListener("click", createSheet);

    document.querySelectorAll("[id=close-popup2]").forEach(element => {
        element.addEventListener("click", closePopup2);
    });
});
function showPopup() {
    $("body").addClass("no-scroll");
    document.getElementById("popup").style.display = "block";
    document.querySelectorAll("[id=close-popup1]").forEach(element => {
        element.style.display = "block";
    });
}

popUpClear = function () {
    $('#CreateSheet input[name="シート登録.Id"][type="hidden"]').val('')
    $('#CreateSheet input[name="シート登録.対象期間From"]').val($('#datepicker-start-sidebar').val());
    $('#CreateSheet input[name="シート登録.対象期間To"]').val($('#datepicker-end-sidebar').val());
    $('#CreateSheet input[name="シート登録.実施予定日"]').val('')
    $('#CreateSheet input[name="シート登録.実施時間From"]').val('')
    $('#CreateSheet input[name="シート登録.実施時間To"]').val('')
    $('#CreateSheet select[name="シート登録.対象者"]').val('')
    $('#CreateSheet select[name="シート登録.メンタ一"]').val('')
}

function closePopup1() {
    $("body").removeClass("no-scroll");
    document.getElementById("popup").style.display = "none";
    document.querySelectorAll("[id=close-popup1]").forEach(element => {
        element.style.display = "none";
    });
}
function createSheet() {
    $("body").addClass("no-scroll");
    popUpClear();
    document.getElementById("CreateSheet").style.display = "block";
    document.querySelectorAll("[id=close-popup2]").forEach(element => {
        element.style.display = "block";
    });
}

function closePopup2() {
    $("body").removeClass("no-scroll");
    document.getElementById("CreateSheet").style.display = "none";
    document.querySelectorAll("[id=close-popup2]").forEach(element => {
        element.style.display = "none";
    });
}

let selectedId = null;
$("#employeeTable tbody").on("click", "tr", function () {
    $("#employeeTable tbody tr").removeClass("selected");
    $(this).addClass("selected");
    selectedId = $(this).attr("data-id");
    enableTransEmployee();
});
enableTransEmployee();
function enableTransEmployee() {
    if (selectedId !== null) {
        $('.trans-employee-btn').prop('disabled', false);

    } else {
        $('.trans-employee-btn').prop('disabled', true);
    }
}


$("#submit").on("click", function (event) {
    var dateFromValue = $("#targetDateDashboard #datepicker-start-sidebar").val();
    var dateToValue = $("#targetDateDashboard #datepicker-end-sidebar").val();

    var url = "/Evaluation1on1/Dashboard1on1?No=" + encodeURIComponent(selectedId);
    if (dateFromValue.trim() !== "" && dateToValue.trim() !== "") {
        url += "&TargetPeriodFrom=" + encodeURIComponent(dateFromValue) + "&TargetPeriodTo=" + encodeURIComponent(dateToValue);
    }
    window.location.href = url;
});

$("#datepicker").change(function (event) {
    event.preventDefault();
    $(".error-message").hide();
    let isValid = true;
    let dateFromInput = document.getElementById("datepicker-start");
    let dateToInput = document.getElementById("datepicker-end");
    var planDateValue = $(this).val();
    if (dateFromInput && dateToInput && planDateValue) {
        let dateFrom = toDateObject(dateFromInput.value);
        let dateTo = toDateObject(dateToInput.value, true);
        let planDate = toDateObject(planDateValue);
        if (planDate > dateTo || planDate < dateFrom) {
            $("#scheduledDateError").text("実施予定日の値は対象期間Fromと対象期間Toの範囲内でなければなりません。").show();
            isValid = false;
        }
    }
    if (!isValid) return;
    $("#scheduledDateError").hide();
});

function toDateObject(dateStr, isToDate) {
    let slashParts = dateStr.split("/");
    let hyphenParts = dateStr.split("-");
    if (slashParts.length > 1) {
        if (slashParts.length === 2) {
            if (isToDate === true) {
                var year = parseInt(slashParts[0]);
                var month = parseInt(slashParts[1]);
                var lastDay = new Date(year, month, 0).getDate();
                return new Date(`${slashParts[0]}-${slashParts[1]}-${lastDay}`);
            }
            return new Date(`${slashParts[0]}-${slashParts[1]}-01`);
        }
        return new Date(`${slashParts[0]}-${slashParts[1]}-${slashParts[2]}`);
    } else if (hyphenParts.length > 1) {
        if (hyphenParts.length === 2) {
            return new Date(`${hyphenParts[0]}-${hyphenParts[1]}-01`);
        }
        return new Date(`${hyphenParts[0]}-${hyphenParts[1]}-${hyphenParts[2]}`);
    }

}

document.getElementById("createSheetForm").addEventListener("submit", function (event) {
    event.preventDefault();

    $(".error-message").text("");
    var isValid = true;
    if ($('#datepicker-start').val().trim() === "" || $('#datepicker-end').val().trim() === ""
        || $('#datepicker').val().trim() === "" || $('#employee').val().trim() === ""
        || $('#mentor').val().trim() === "" || $('#startTime').val().trim() === ""
        || $('#endTime').val().trim() === "") {

        $(".error-message").html("完全な情報を入力してください。").show();
        isValid = false;
    }
    let dateFromInput = $('#datepicker-start').val().trim();
    let dateToInput = $('#datepicker-end').val().trim()
    var planDateValue = $('#datepicker').val().trim()
    if (dateFromInput && dateToInput && planDateValue) {
        let dateFrom = toDateObject(dateFromInput);
        let dateTo = toDateObject(dateToInput, true);
        let planDate = toDateObject(planDateValue);
        if (planDate > dateTo || planDate < dateFrom) {
            $(".error-message").text("実施予定日の値は対象期間Fromと対象期間Toの範囲内でなければなりません。").show();
            $("#scheduledDateError").hide();
            isValid = false;
            event.preventDefault();
            return;
        }
    }
    if ($('#startTime').val().trim() > $('#endTime').val().trim()) {

        $(".error-message").html("実施時間Fromの値は実施時間Toより大きくてはいけません。").show();
        isValid = false;
        event.preventDefault();
        return;
    }
    if ($('#employee').val().trim() === $('#mentor').val().trim()) {

        $(".error-message").html("対象者はメンターと重複してはいけません。").show();
        isValid = false;
        event.preventDefault();
        return;
    }

    if (!isValid) {
        event.preventDefault();
        return;
    } else {
        $(".error-message").hide();
    }
    var formData = $(this).serialize();

    $.ajax({
        url: "/Evaluation1on1/CreateUpdateSheet",
        type: "POST",
        data: formData,
        success: function (response) {
            location.reload();
        }
    });
});


$(document).ready(function () {
    $('#datepicker-start, #datepicker-end').monthpicker({
        altFormat: 'yy/mm',
        ShowMonthAfterYear: true,
        stepMonths: 1,
        monthNames: [
            '1月', '2月', '3月', '4月', '5月', '6月',
            '7月', '8月', '9月', '10月', '11月', '12月'
        ],
        monthNamesShort: [
            '1月', '2月', '3月', '4月', '5月', '6月',
            '7月', '8月', '9月', '10月', '11月', '12月'
        ],
        OnMonthSelect: function (selectedDate) {
            var formattedDate = selectedDate.getFullYear() + "/" + ('0' + (selectedDate.getMonth() + 1)).slice(-2);
            $(this).val(formattedDate);
        }
    });
    $('#datepicker-start, #datepicker-end').on('change', function () {
        var selectedValue = $(this).val();
        if (/^\d{4}\/\d{2}$/.test(selectedValue)) {
            return;
        } else {
            var parts = selectedValue.split("/");
            if (parts.length === 3) {
                $(this).val(parts[0] + "/" + parts[1]);
            }
        }
        let dateFromInput = $('#datepicker-start').val().trim();
        let dateToInput = $('#datepicker-end').val().trim()
        var planDateValue = $('#datepicker').val().trim()
        if (dateFromInput && dateToInput && planDateValue) {
            let dateFrom = toDateObject(dateFromInput);
            let dateTo = toDateObject(dateToInput, true);
            let planDate = toDateObject(planDateValue);
            if (planDate <= dateTo && planDate >= dateFrom) {
                $("#scheduledDateError").hide();
            } else {
                $("#scheduledDateError").text("実施予定日の値は対象期間Fromと対象期間Toの範囲内でなければなりません。").show();
            }
        }
    });
    $(".js-time-picker-start, .js-time-picker-end").on("input", function () {
        var value = this.value;
        value = value.replace(/[^0-9:]/g, "");

        if (value.length > 5) {
            value = value.substring(0, 5);
        }
        if (value.length > 2 && value.indexOf(":") === -1) {
            value = value.substring(0, 2) + ":" + value.substring(2);
        }
        var timeParts = value.split(":");

        if (timeParts[0]) {
            var hours = parseInt(timeParts[0], 10);
            if (hours > 23) {
                timeParts[0] = "23";
            }
        }

        if (timeParts[1]) {
            var minutes = parseInt(timeParts[1], 10);
            if (minutes > 59) {
                timeParts[1] = "59";
            }
        }

        this.value = timeParts.join(":");
    });

});