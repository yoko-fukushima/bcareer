const page = {};

page.isAnyChecked = function () {
    const checks = $(".employee-check");
    for (let i = 0; i < checks.length; i++) {
        if (checks[i].checked) {
            return true;
        }
    }
    return false;
};

page.checkAll = function () {
    $(".employee-check").each(function (element) {
        this.checked = true;
    });
};

page.clearAll = function () {
    $(".employee-check").each(function (element) {
        this.checked = false;
    });
};

page.setCSVExport = function () {
    modalConfirmation.clear();
    modalConfirmation.disableButtonOK();
    modalConfirmation.setTitleButtonNG("はい");
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("エクスポート可能な社員が見つかりません。");
}

$(function () {
    $("#select-all").change(function () {
        if (this.checked) {
            page.checkAll();
        } else {
            page.clearAll();
        }
    });

    // CSVエクスポート
    $("#csv-export-button").click(function (event) {
        event.preventDefault();
        page.setCSVExport();
        const targetForm = $("#employee-sheet-form");
        if (page.isAnyChecked()) {
            submitAction.targetForm = targetForm;
            targetForm.submit();
        } else {
            modalConfirmation.show();
        }
    });
});
