const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.checkAll = function (className) {
    $(className).each(function (element) {
        this.checked = true;
    });
};

page.clearAll = function (className) {
    $(className).each(function (element) {
        this.checked = false;
    });
};

$(function () {
    function handleCheckChange(inputId) {
        let className = `.${inputId}-check`;
        if ($(`#${inputId}`).prop('checked')) {
            page.checkAll(className);
        } else {
            page.clearAll(className);
        }
    }

    $("#admin-permission, #viewcareer, #final-review, #management-permission, " +
        "#stage-permission, #evaluation-permission, #oneonone-permission, " +
        "#competencies-permission, #goal-permission, #corevalue-permission")
        .change(function () {
            handleCheckChange(this.id);
        });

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

    $('input.check').on('click', function (e) {
        e.stopPropagation();
    })
    $('tr td.check').on('click', function () {
        $(this).find(':checkbox').prop('checked', (i, checked) => !checked);
    });

    $('#FilterAllColumn').on('keypress', function (e) {
        if (e.which == 13) {
            e.preventDefault();
            $('.fas.fa-search').click();
        }
    });

    $('.fas.fa-search').on('click', function () {
        const filterValue = $('#FilterAllColumn').val();
        const targetURL = "?sortCondition=" + filterValue;
        if (targetURL !== "") {
            window.location.href = targetURL;
        }
    });

    function handleCheck(className) {
        let allCheckbox = $(`.${className}`);
        let allChecked = allCheckbox.toArray().every(input => input.checked);
        let inputId = className.replace('-check', '');
        if (allChecked) {
            $(`#${inputId}`).prop('checked', true);
        } else {
            $(`#${inputId}`).prop('checked', false);
        }
    }

    let checkList = [
        "admin-permission-check",
        "viewcareer-check",
        "final-review-check",
        "management-permission-check",
        "stage-permission-check",
        "evaluation-permission-check",
        "oneonone-permission-check",
        "competencies-permission-check",
        "goal-permission-check",
        "corevalue-permission-check"
    ];
    checkList.forEach(function (item) {
        handleCheck(item);
        $(`.${item}`).on('change', function () {
            handleCheck(item);
        });
    });
});
