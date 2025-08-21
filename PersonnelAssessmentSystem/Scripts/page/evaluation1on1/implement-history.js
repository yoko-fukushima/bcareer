const page = {};

page.setImplement = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setNotImplement = function () {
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
        $('#implement-button').prop('disabled', false);
        $('#notImplement-button').prop('disabled', false);
        $('#delete-button').prop('disabled', false);
    } else {
        $('#implement-button').prop('disabled', true);
        $('#notImplement-button').prop('disabled', true);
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
    $('#operation_history').val(value);
};

$("#implement-button").click(function (event) {
    event.preventDefault();
    page.setImplement();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperation("implement");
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

$("#notImplement-button").click(function (event) {
    event.preventDefault();
    page.setNotImplement();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperation("notImplement");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$(".evaluator-check").click(function (e) {
    e.stopPropagation();
})

function submitFilter() {
    $('input[name="SheetEvaluationManagements.FilterByStatus"]').val($('#FilterByStatus').val());
    $('input[name="SheetEvaluationManagements.FilterByTime"]').val($('#SheetEvaluationManagements_FilterByTime').val());
    $('input[name="SheetEvaluationManagements.FilterByMentor"]').val($('#SheetEvaluationManagements_FilterByMentor').val());

    document.getElementById("implement-history-form").submit();
}

$("#filter-status").click(function () {
    submitFilter();
});

$("#filter-mentor").click(function () {
    submitFilter();
});

$("#filter-time").click(function () {
    submitFilter();
});

document.addEventListener("DOMContentLoaded", function () {
    function setupToggle(filterIconId, filterHiddenId) {
        const icon = document.getElementById(filterIconId);
        const filter = document.getElementById(filterHiddenId);

        filter.style.display = "none";

        icon.addEventListener("click", function () {
            if (filter.style.display === "none" || filter.style.display === "") {
                filter.style.display = "flex";
            } else {
                filter.style.display = "none";
            }
        });

    }

    setupToggle("filterIconStatus", "filterHiddenStatus");
    setupToggle("filterIconTime", "filterHiddenTime");
    setupToggle("filterIconMentor", "filterHiddenMentor");
});