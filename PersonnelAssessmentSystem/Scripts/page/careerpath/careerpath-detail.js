const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

$(function () {
    // 削除する
    $("#delete-button").click(function () {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});
