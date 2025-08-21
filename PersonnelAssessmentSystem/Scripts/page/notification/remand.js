const page = {};

page.setRemand = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('差し戻しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setRemand();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.removeCommaFromDelimiterYen();
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});