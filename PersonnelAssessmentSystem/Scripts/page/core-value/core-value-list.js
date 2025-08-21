const page = {};

page.isAllGradeChecked = function () {
    const grades = $(".grade");
    for (let i = 0; i < grades.length; i++) {
        const grade = grades[i].value;
        if (!grade) {
            return false;
        }
    }
    return true;
};

page.calcSelfGrade = function (index) {
    const url = "/CoreValue/CalculateGradesJson";
    const gradeSelector = `.core-self-360 tr td:nth-of-type(${index})`;
    const finalGradeSelector = `.grade-text-sum:nth-of-type(${index-1})`;
    page.calcGrade(url, gradeSelector, finalGradeSelector);
};

page.calcGrade = function (url, gradeSelector, finalGradeSelector) {
    const gradeElements = $(gradeSelector).not(':last');
    const careerPathId = $("#CareerPathId").val();

    if (gradeElements.length === 0) {
        return;
    }

    const grades = [];
    for (let gradeElement of gradeElements) {
        const v = $(gradeElement).find('select').val();
        grades.push(v);
    };

    const data = {
        CareerPathId: careerPathId,
        Grades: []
    };
    for (let i = 0; i < grades.length; i++) {
        const grade = {
            No: grades[i]
        }

        data.Grades.push(grade);
    }

    api.post(url, data).then(function (response) {
        const e = $(finalGradeSelector);
        e.text(response);
    }).catch(function (error) {
        console.log(error);
        alert("データ取得の通信に失敗しました。");
    });
};

page.setSaveModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setSubmitModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("提出しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setWarningModal = function (warningMessage) {
    modalConfirmation.clear();
    modalConfirmation.disableButtonOK();
    modalConfirmation.setTitleButtonNG("閉じる");
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo(warningMessage);
}

$(document).ready(function () {
    // 評価対象者グレード
    $(".grade").change(function () {
        let td = $(this).closest('td')
        let index = $($(td).closest('tr')).find('td').index(td) + 1;
        page.calcSelfGrade(index);
    });
    $(".custom-control-input.ex-form-checkbox").change(function () {
        var allUnchecked = $('.custom-control-input.ex-form-checkbox').not(':checked').length === $('.custom-control-input.ex-form-checkbox').length;
        if (allUnchecked) {
            $('#save-button').prop('disabled', true);
            $('#submit-button').prop('disabled', true);
        } else {
            $('#save-button').prop('disabled', false);
            $('#submit-button').prop('disabled', false);
        }
    });

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        const targetForm = $("#main-form");
        $("#operation").val("save");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#submit-button").click(function (event) {
        event.preventDefault();

        // グレードのチェック
        if (!page.isAllGradeChecked()) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        // バリデーションチェック
        page.setSubmitModal();
        $("#operation").val("submit");
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    $("#Year").on("change", function () {
        const selectedId = $(this).val();
        const targetURL = "?year=" + selectedId;
        if (targetURL !== "") {
            window.location.href = targetURL; 
        }
    });
});

$(document).ready(function () {
    var allUnchecked = $('.custom-control-input.ex-form-checkbox').not(':checked').length === $('.custom-control-input.ex-form-checkbox').length;
    if (allUnchecked) {
        $('#save-button').prop('disabled', true);
        $('#submit-button').prop('disabled', true);
    } else {
        $('#save-button').prop('disabled', false);
        $('#submit-button').prop('disabled', false);
    }
});

