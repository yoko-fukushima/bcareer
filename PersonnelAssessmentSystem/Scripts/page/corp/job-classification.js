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

page.setWarningModal = function () {
    modalConfirmation.clear();
    modalConfirmation.disableButtonOK();
    modalConfirmation.setTitleButtonNG("はい");
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("ウエイトの合計が100になるように入力してください。");
}

page.is100 = function () {
    const firstHalfWeight = parseInt($("#first-half-weight").val(), 10);
    const secondHalfWeight = parseInt($("#second-half-weight").val(), 10);
    const competencyWeight = parseInt($("#competency-weight").val(), 10);
    const coreValueWeight = parseInt($("#core-value-weight").val(), 10);
    const sum = firstHalfWeight + secondHalfWeight + competencyWeight + coreValueWeight;
    if (sum === 100) {
        return true;
    } else {
        return false;
    }
};

$(function () {
    // 保存する
    $("#save-button").click(function (event) {
        event.preventDefault();

        if (page.is100()) {
            page.setSave();
            const targetForm = $("#main-form");
            if (targetForm.valid()) {
                submitAction.targetForm = targetForm;
                modalConfirmation.show();
            }
        } else {
            page.setWarningModal();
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
