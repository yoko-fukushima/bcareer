const page = {};

page.setUpdateModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("インポートしますか？");
    submitAction.removeCommaFromDelimiterYen();
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {

    // 保存ボタン
    $("#main-form input[type=submit]").click(function (event) {
        event.preventDefault();
        page.setUpdateModal();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});