$(document).ready(function () {
    let selectElement = $('#year-all-progress');
    let inputElement = $('#year-all-progress-input');

    if (selectElement.val() === "") {
        if (inputElement.length && inputElement.val()) {
            selectElement.val(inputElement.val());
        }
    }
    $("#year-all-progress").on("change", function () {
        const selectedId = $(this).val();
        const targetURL = "?year=" + selectedId;
        if (targetURL !== "") {
            window.location.href = targetURL;
        }
    });

    $(".filter-display-name").click(function () {
        $("#filter-popup").fadeIn(); //show popup
    });

    // hide popup when click outside 
    $(document).click(function (event) {
        //  check whether not click in popup or button open popup 
        if (!$(event.target).closest("#filter-popup, .filter-display-name").length) {
            $("#filter-popup").fadeOut();
        }
    });

    $(".submit-filter").on("click", function () {
        let targetURL;
        const filterName = $('.filter-input-name').val();
        const filterDepart = $('.filter-input-depart').val();
        const filterPosition = $('.filter-input-position').val();
        const filterSheet = $('.filter-input-sheet').val();
        const filterProgress = $('.filter-input-progress').val();

        targetURL = "?filterName=" + encodeURIComponent(filterName) +
            "&filterDepart=" + encodeURIComponent(filterDepart) +
            "&filterPosition=" + encodeURIComponent(filterPosition) +
            "&filterSheet=" + encodeURIComponent(filterSheet) +
            "&filterProgress=" + encodeURIComponent(filterProgress);

        if (inputElement.val()) {
            targetURL += "&year=" + inputElement.val();
        }

        if (targetURL !== "") {
            window.location.href = targetURL;
        }
    });

    $("#btnSort").click(function () {
        $("#sortPopup").fadeIn(); //show popup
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
        if (!$(event.target).closest("#sortPopup, #btnSort").length) {
            $("#sortPopup").fadeOut();
        }
    });

    // send request sort
    $(".submit-sort").click(function () {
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

        if (inputElement.val()) {
            queryString += "&year=" + inputElement.val();
        }
        // redirect 
        window.location.href = `/${controller}/${action}?` + queryString;
    });

    // clear   
    $(".clear-filter").click(function () {
        $(".sort-select").val('');
        $("#Sheet").prop("selectedIndex", 0);
        $("#Progress").prop("selectedIndex", 0);
    });
});
