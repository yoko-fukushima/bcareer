const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('ログインユーザ名を変更しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $("#submit-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#submit-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});
