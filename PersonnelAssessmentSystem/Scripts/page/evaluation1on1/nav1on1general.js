document.addEventListener("DOMContentLoaded", function () {
    
    var links = document.querySelectorAll(".sidebar-link");

    // check current url to set active  class
    links.forEach(function (link) {
        if (link.href === window.location.href) {
            link.classList.add("active");
        }

        // remove another active class when click link 
        link.addEventListener("click", function () {
            links.forEach(l => l.classList.remove("active"));
            this.classList.add("active");
        });

    });

    var links = document.querySelectorAll(".sidebar-link");

    links.forEach(function (link) {
        link.addEventListener("click", function () {
            localStorage.setItem("selectedPageDashboard", this.getAttribute("data-target"));
        });
    });

    // get current controller and action
    var controller = $("#currentController").val();
    var action = $("#currentAction").val();

    $("#datepicker-start-sidebar").change(function (event) {
        event.preventDefault();
        $(".error-message").hide();

        let isValid = true;
        var dateToValue = $("#datepicker-end-sidebar").val();
        var dateFromValue = $(this).val();
        let convertedDateToValue = toDateObject(dateToValue);
        let convertedDateFromValue = toDateObject(dateFromValue);

        if (convertedDateToValue < convertedDateFromValue) {
            $("#dateError").text("開始時間は終了時間より短くなければなりません").show();
            isValid = false;
        }
        
        if (!isValid) return;
        if (dateFromValue.trim() !== "" && dateToValue.trim() !== "") {
            var url = `/${controller}/${action}?TargetPeriodFrom=` + encodeURIComponent(dateFromValue) + "&TargetPeriodTo=" + encodeURIComponent(dateToValue);
            window.location.href = url;
        }

    });
    $("#datepicker-end-sidebar").change(function () {
        var dateFromValue = $("#datepicker-start-sidebar").val();
        var dateToValue = $(this).val();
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
    let dateFromInput = document.getElementById("datepicker-start-sidebar");
    let dateToInput = document.getElementById("datepicker-end-sidebar");

    if (dateFromInput && dateToInput) {
        let dateFrom = toDateObject(dateFromInput.value);
        let dateTo = toDateObject(dateToInput.value);

        if (dateFromInput.value && dateToInput.value) {
            if (dateFrom > dateTo) {
                $("#dateError").text("開始時間は終了時間より短くなければなりません").show();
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