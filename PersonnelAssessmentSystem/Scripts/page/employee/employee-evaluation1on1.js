function submitFilter() {
    $('input[name="FilterId"]').val($('#FilterId').val());
    $('input[name="FilterName"]').val($('#FilterName').val());
    $('input[name="FilterPosition"]').val($('#FilterPosition').val());
    $('input[name="FilterSection"]').val($('#FilterSection').val());
    $('input[name="DateFrom"]').val($('#DateFrom').val());
    $('input[name="DateTo"]').val($('#DateTo').val());

    document.getElementById("employee-sheet-form").submit();
}

$("#filter-id").click(function () {
    submitFilter();
});

$("#filter-name").click(function () {
    submitFilter();
});

$("#filter-position").click(function () {
    submitFilter();
});

$("#filter-section").click(function () {
    submitFilter();
});

document.addEventListener("DOMContentLoaded", function () {
    function setupToggle(filterIconId, filterHiddenId) {
        const icon = document.getElementById(filterIconId);
        const filter = document.getElementById(filterHiddenId);

        filter.style.display = "none";

        icon.addEventListener("click", function () {
            if (filter.style.display === "none" || filter.style.display === "") {
                filter.style.display = "flex";
            } else {
                filter.style.display = "none";
            }
        });
    }

    setupToggle("filterIconNo", "filterHiddenNo");
    setupToggle("filterIconName", "filterHiddenName");
    setupToggle("filterIconPosition", "filterHiddenPosition");
    setupToggle("filterIconSection", "filterHiddenSection");
});