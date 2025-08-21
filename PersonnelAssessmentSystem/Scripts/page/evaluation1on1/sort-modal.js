$(document).ready(function () {
    $("#btnSort").click(function (event) {
        event.stopPropagation();
        $("#sortPopup").fadeIn(); 
    });
    $("#btnSortInPopup").click(function (event) {
        event.stopPropagation();
        $("#sortPopupInPopup").fadeIn();
    });
    
    $(".cancel-sort-popup").click(function (event) {
        event.stopPropagation();
        $("#sortPopupInPopup").fadeOut();
    }); 
    $(".sort-icon").click(function () {
        var currentState = $(this).attr("data-state");

        if (currentState === "asc") {
            $(this).removeClass("fa-sort-alpha-down").addClass("fa-sort-alpha-up");
            $(this).attr("data-state", "desc");
        } else {
            $(this).removeClass("fa-sort-alpha-up").addClass("fa-sort-alpha-down");
            $(this).attr("data-state", "asc");
        }
    });

    // hide popup when click outside 
    $(document).click(function (event) {
        //  check whether not click in popup or button open popup 
        if (!$(event.target).closest("#sortPopup,#btnSort").length) {
            $("#sortPopup").fadeOut();
        }
    });

    // hide popup when click outside 
    $(document).click(function (event) {
        //  check whether not click in popup or button open popup 
        if (!$(event.target).closest("#sortPopupInPopup,#btnSortInPopup").length) {
            $("#sortPopupInPopup").fadeOut();
        }
    });

    // send request sort
    $(".submit-sort").click(function (event) {
        event.stopPropagation();
        var sortParams = [];

        $(".sort-field").each(function () {
            var field = $(this).find(".sort-select").val();
            var order = $(this).find(".sort-icon").attr("data-state");

            if (field) {
                sortParams.push({ field: field, order: order });
            }
        });
        var targetDateFrom = $("#datepicker-start-sidebar").val();
        var targetDateTo = $("#datepicker-end-sidebar").val();
        // convert list to query string
        var queryString = sortParams.map((s, index) => `sortField${index + 1}=${s.field}&sortOrder${index + 1}=${s.order}`).join("&");
        if (targetDateFrom) {
            queryString += `&TargetPeriodFrom=${encodeURIComponent(targetDateFrom)}`;
        }
        if (targetDateTo) {
            queryString += `&TargetPeriodTo=${encodeURIComponent(targetDateTo)}`;
        }
        // get current controller and action
        var controller = $("#currentController").val();
        var action = $("#currentAction").val();

        // redirect 
        window.location.href = `/${controller}/${action}?` + queryString;      
    });  

    // send request sort
    $(".submit-sort-popup").click(function (event) {
        event.stopPropagation();
        var sortParams = [];

        $(".sort-field").each(function () {
            var field = $(this).find(".sort-select").val();
            var order = $(this).find(".sort-icon").attr("data-state");

            if (field) {
                sortParams.push({ field: field, order: order });
            }
        });

        // convert list to query string
        var queryString = sortParams.map((s, index) => `sortField${index + 1}=${s.field}&sortOrder${index + 1}=${s.order}`).join("&");

        // get current controller and action
        var controller = $("#currentController").val();
        var action = $("#currentAction").val();

        // redirect 
        window.location.href = `/${controller}/${action}?` + queryString;
    });

    // clear
    $(document).ready(function () {
        $(".cancel-sort").click(function () {
            $(".sort-select").prop("selectedIndex", 0);

            $(".sort-icon").removeClass("fa-sort-alpha-up fa-sort-alpha-down").addClass("fa-sort-alpha-down");
            $(".sort-icon").attr("data-state", "asc");
        });
    });
});