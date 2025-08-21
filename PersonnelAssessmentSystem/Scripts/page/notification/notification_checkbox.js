const page = {};

page.setRead = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("既読にする");
    modalConfirmation.setInfo("選択された通知を既読にしました。？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setUnRead = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("未読にする");
    modalConfirmation.setInfo("選択された通知を未読にしました。？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("削除する");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.checkAll = function () {
    $(".evaluator-check").each(function () {
        this.checked = true;
    });
    statusButtons();
};

page.clearAll = function () {
    $(".evaluator-check").each(function () {
        this.checked = false;
    });
    statusButtons();
};

function statusButtons() {
    let anyChecked = $(".evaluator-check:checked").length > 0;

    if (anyChecked) {
        $('#read-button').prop('disabled', false);
        $('#unRead-button').prop('disabled', false);
        $('#delete-button').prop('disabled', false);
    } else {
        $('#read-button').prop('disabled', true);
        $('#unRead-button').prop('disabled', true);
        $('#delete-button').prop('disabled', true);
    }
}

$(document).ready(function () {
    $('#select-all').change(function () {
        if (this.checked) {
            page.checkAll();
        } else {
            page.clearAll();
        }
        statusButtons();
    });

    $(".evaluator-check").change(function () {
        let allChecked = $(".evaluator-check").length === $(".evaluator-check:checked").length;
        $('#select-all').prop('checked', allChecked);
        statusButtons();
    });
    statusButtons();
});

page.setOperation = function (value) {
    $('#operation').val(value);
};

$("#read-button").click(function (event) {
    event.preventDefault();
    page.setRead();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperation("read");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#unRead-button").click(function (event) {
    event.preventDefault();
    page.setUnRead();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperation("unRead");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#delete-button").click(function (event) {
    event.preventDefault();
    page.setDelete();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperation("delete");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$(".t-news>tbody>tr").click(function () {
    let id = $(this).find("input[name*='Id']").val();
    window.location.href = '/Notification/NotificationDetail?i=' + id;
});

$(".evaluator-check").click(function (e) {
    e.stopPropagation();
})











