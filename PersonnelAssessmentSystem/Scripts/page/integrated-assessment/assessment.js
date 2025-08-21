const page = {};

page.setSaveModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価決定しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setDecisionModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価決定しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setOpenModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価公開しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $(".decision-button").click(function (event) {
        event.preventDefault();
        page.setDecisionModal();
        const targetForm = this.closest("form");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    });

    $(".open-button").click(function (event) {
        event.preventDefault();
        page.setOpenModal();
        const targetForm = this.closest("form");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    });
});