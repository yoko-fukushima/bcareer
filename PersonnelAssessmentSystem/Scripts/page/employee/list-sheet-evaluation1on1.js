function submitFilter() {
    $('input[name="FilterByTime"]').val($('#FilterByTime').val());
    $('input[name="FilterByMentor"]').val($('#FilterByMentor').val());
    $('input[name="FilterByStatus"]').val($('#FilterByStatus').val());

    document.getElementById("list-sheet-form").submit();
}

$("#filter-status").click(function () {
    submitFilter();
});

$("#filter-mentor").click(function () {
    submitFilter();
});

$("#filter-time").click(function () {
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

    $(".button-status").click(function (e) {     
        e.stopPropagation();
        e.preventDefault();
        var selectedNo = this.value;      
        var url = "/Evaluation1on1/Dashboard1on1?No=" + encodeURIComponent(selectedNo);
        var targetDateFrom = $("#datepicker-start-sidebar").val();
        var targetDateTo = $("#datepicker-end-sidebar").val();
        if (targetDateFrom) {
            url += `&TargetPeriodFrom=${encodeURIComponent(targetDateFrom)}`;
        }
        if (targetDateTo) {
            url += `&TargetPeriodTo=${encodeURIComponent(targetDateTo)}`;
        }
        window.location.href = url;
    });

    setupToggle("filterIconTime", "filterHiddenTime");
    setupToggle("filterIconMentor", "filterHiddenMentor");
    setupToggle("filterIconStatus", "filterHiddenStatus");
});