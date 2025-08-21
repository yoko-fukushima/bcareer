const page = {};

page.hideAll = function () {
    $("#parent-section01").hide();
    $("#parent-section02").hide();
};

page.showLevel01 = function () {
    page.hideAll();
    $("#parent-section01").show();
};

page.showLevel02 = function () {
    page.hideAll();
    $("#parent-section02").show();
};

page.changeEvent = function (value) {
    if (value === "01" || value === "") {
        page.hideAll();
    } else if (value === "02") {
        page.showLevel01();
    } else if (value === "03") {
        page.showLevel02();
    }
}

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('保存しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    const value = $("#section-level-input").val();
    page.changeEvent(value);

    $("#section-level-input").change(function (element) {
        const value = element.target.value;
        page.changeEvent(value);
    });

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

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