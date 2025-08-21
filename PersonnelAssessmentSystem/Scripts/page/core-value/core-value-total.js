const page = {};

page.setRemandModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("差し戻しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.isFirstAllGradeChecked = function () {
    const grades = $(".first-grade");
    for (let i = 0; i < grades.length; i++) {
        const grade = grades[i].value;
        if (!grade) {
            return false;
        }
    }
    return true;
};

page.isSecondAllGradeChecked = function () {
    const grades = $(".second-grade");
    for (let i = 0; i < grades.length; i++) {
        const grade = grades[i].value;
        if (!grade) {
            return false;
        }
    }
    return true;
};

page.calcFirstGrade = function () {
    const url = "/CoreValue/CalculateGradesJson";
    const gradeSelector = ".first-grade";
    const finalGradeSelector = "#first-grade-sum";
    page.calcGrade(url, gradeSelector, finalGradeSelector);
};

page.calcSecondGrade = function () {
    const url = "/CoreValue/CalculateGradesJson";
    const gradeSelector = ".second-grade";
    const finalGradeSelector = "#second-grade-sum";
    page.calcGrade(url, gradeSelector, finalGradeSelector);
};

page.calcGrade = function (url, gradeSelector, finalGradeSelector) {
    const gradeElements = $(gradeSelector);
    const careerPathId = $("#CareerPathId").val();

    if (gradeElements.length === 0) {
        return;
    }

    const grades = [];
    for(let gradeElement of gradeElements) {
        const v = gradeElement.value;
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

page.setApprove1Modal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("承認しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setApprove2Modal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("承認しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setOpenModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価を公開しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setSaveModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    // 評価対象者グレード
    $(".first-grade").change(function () {
        page.calcFirstGrade();
    });

    $(".second-grade").change(function () {
        page.calcSecondGrade();
    });

    // 承認 1次評価者
    $("#approve1").click(function (event) {
        event.preventDefault();

        // グレードのチェック
        if (!page.isFirstAllGradeChecked()) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        page.setApprove1Modal();
        const targetForm = $("#main-form");
        $("#operation").val("approve1");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 承認 2次評価者
    $("#approve2").click(function (event) {
        event.preventDefault();

        // グレードのチェック
        if (!page.isSecondAllGradeChecked()) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        page.setApprove2Modal();
        $("#operation").val("approve2");
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 保存
    $("#save").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        $("#operation").val("save");
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });


    // 公開
    $("#open").click(function (event) {
        event.preventDefault();
        page.setOpenModal();
        $("#operation").val("open");
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 差戻1
    $("#remand-button1").click(function (event) {
        event.preventDefault();
        page.setRemandModal();
        const targetForm = $("#remand-form1");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 差戻2
    $("#remand-button2").click(function (event) {
        event.preventDefault();
        page.setRemandModal();
        const targetForm = $("#remand-form2");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});
$(".360-core-revert-button").click(function (event) {
    event.preventDefault();
    page.setSaveModal();

    const targetForm = $("#self-core-value-evaluation");
    if (targetForm.valid()) {
        $('input[name="reviewedEmployeeId"]').val($(this).val());
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

