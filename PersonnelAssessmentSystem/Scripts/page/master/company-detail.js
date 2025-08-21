const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("契約プランを変更してメールで通知しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

$(function () {
    // 保存する
    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});
