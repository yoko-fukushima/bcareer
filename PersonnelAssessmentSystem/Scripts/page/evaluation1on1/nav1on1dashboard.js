document.addEventListener("DOMContentLoaded", function () {

    var links = document.querySelectorAll(".sidebar-link");
    var selectedPage = localStorage.getItem("selectedPageDashboard");

    if (selectedPage) {
        links.forEach(function (link) {
            if (link.getAttribute("data-page") === selectedPage) {
                link.classList.add("active");
            }
        });
    }
    localStorage.removeItem("selectedPageDashboard");

    var links = document.querySelectorAll(".sidebar-link");

    // set class active
    links.forEach(function (link) {
        if (link.href === window.location.href) {
            link.classList.add("active");
        }

        // remove another active link
        link.addEventListener("click", function () {
            links.forEach(l => l.classList.remove("active"));
            this.classList.add("active");
        });

    });
    // get current controller and action
    var controller = $("#currentController").val();
    var action = $("#currentAction").val();

    $("#targetDateDashboard").on("change", "#datepicker-start-sidebar", function (event) {
        event.preventDefault();
        $("#dateErrorDashboard").hide();

        let isValid = true;
        var dateToValue = $("#targetDateDashboard #datepicker-end-sidebar").val();
        var dateFromValue = $(this).val();
        let convertedDateToValue = toDateObject(dateToValue);
        let convertedDateFromValue = toDateObject(dateFromValue);

        if (convertedDateToValue < convertedDateFromValue) {
            $("#dateErrorDashboard").text("開始時間は終了時間より短くなければなりません").show();
            isValid = false;
        }
        if (!isValid) return;

        if (dateFromValue.trim() !== "" && dateToValue.trim() !== "") {
            var url = `/${controller}/${action}?TargetPeriodFrom=` + encodeURIComponent(dateFromValue) + "&TargetPeriodTo=" + encodeURIComponent(dateToValue);
            window.location.href = url;
        }
    });
    $("#targetDateDashboard").on("change", "#datepicker-end-sidebar", function (event) {
        event.preventDefault();
        $("#dateErrorDashboard").hide();

        let isValid = true;
        var dateFromValue = $("#targetDateDashboard #datepicker-start-sidebar").val();
        var dateToValue = $(this).val();
        let convertedDateToValue = toDateObject(dateToValue);
        let convertedDateFromValue = toDateObject(dateFromValue);

        if (convertedDateToValue < convertedDateFromValue) {
            $("#dateErrorDashboard").text("開始時間は終了時間より短くなければなりません").show();
            isValid = false;
        }
        if (!isValid) return;
      
        if (dateFromValue.trim() !== "" && dateToValue.trim() !== "") {
            var url = `/${controller}/${action}?TargetPeriodFrom=` + encodeURIComponent(dateFromValue) + "&TargetPeriodTo=" + encodeURIComponent(dateToValue);
            window.location.href = url;
        }
    });
    function toDateObject(dateStr) {
        let parts = dateStr.split("/");
        if (parts.length === 2) {
            return new Date(`${parts[0]}-${parts[1]}-01`);
        }
        return new Date(`${parts[0]}-${parts[1]}-${parts[2]}`);
    }
    let dateFromInput = document.querySelector("#targetDateDashboard #datepicker-start-sidebar");
    let dateToInput = document.querySelector("#targetDateDashboard #datepicker-end-sidebar"); 

    if (dateFromInput && dateToInput) {
        let dateFrom = toDateObject(dateFromInput.value);
        let dateTo = toDateObject(dateToInput.value);

        if (dateFromInput.value && dateToInput.value) {
            if (dateFrom > dateTo) {
                $("#dateErrorDashboard").text("開始時間は終了時間より短くなければなりません").show();
            }
        }
    }
    var pathname = window.location.pathname;
    $(".sidebar-link").each(function () {
        if ($(this).attr("href").split("?")[0] === pathname) {
            $(this).addClass("active");
        }
    });

});