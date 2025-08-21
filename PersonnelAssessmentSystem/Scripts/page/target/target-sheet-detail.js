const page = {};

page.setSaveTargetModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setDeleteTargetModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("この目標を削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $("#save-target-button").click(function (event) {
        event.preventDefault();
        page.setSaveTargetModal();
        const targetForm = $("#save-target-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    $("#delete-target-button").click(function (event) {
        event.preventDefault();
        page.setDeleteTargetModal();
        const targetForm = $("#delete-target-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    /* 暗黙のsubmitを防止する */
    /* .allow_submitが付与されている場合は、デフォルトの動作 */
    $(document).on("keypress", "input:not(.allow_submit)", function (event) {
        return event.which !== 13;
    });
});
