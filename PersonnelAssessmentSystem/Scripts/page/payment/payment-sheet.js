const page = {};

$(function () {
    $("#change-year-button").click(function (event) {
        event.preventDefault();
        const targetForm = $("#change-year-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            submitAction.targetForm.submit();
        }
    });
});