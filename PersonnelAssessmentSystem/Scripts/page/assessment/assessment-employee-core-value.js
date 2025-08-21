const page = {};

page.setUpdateModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("コアバリュー評価者を保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.checkAll = function () {
    $(".evaluator-check").each(function (element) {
        this.checked = true;
    });
};

page.clearAll = function () {
    $(".evaluator-check").each(function (element) {
        this.checked = false;
    });
};

$(function () {
    $("#select-all").change(function () {
        if (this.checked) {
            page.checkAll();
        } else {
            page.clearAll();
        }
    });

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