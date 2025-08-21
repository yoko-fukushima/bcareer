const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

$(function () {
    // 保存する
    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            event.preventDefault();
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    // 削除する
    $("#delete-button").click(function (event) {
        event.preventDefault();
        page.setDelete();
        const targetForm = $("#delete-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});
