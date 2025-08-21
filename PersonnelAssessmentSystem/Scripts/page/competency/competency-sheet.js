const page = {};

page.isAllGradeChecked = function (gradeSelector) {
    const grades = $(gradeSelector);
    for (let i = 0; i < grades.length; i++) {
        const grade = grades[i].value;
        if (!grade) {
            return false;
        }
    }
    return true;
};

page.setSubmitModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("コンピテンシーシートを提出しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setSaveModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("一次保存します。");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setRemandModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("差し戻しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setApproveModal = function () {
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

page.setResetModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価を始めから実施しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setWarningModal = function (warningMessage) {
    modalConfirmation.clear();
    modalConfirmation.disableButtonOK();
    modalConfirmation.setTitleButtonNG("閉じる");
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo(warningMessage);
}

page.setOperation = function (value) {
    $('#operation').val(value);
}

page.calcBossGrade = function () {
    const url = "/Competency/CalculateGradesJson";
    const itemsCountSelector = ".item-count";
    const gradeSelector = ".boss-grade";
    const avgGradeSelector = ".boss-avg-grade";
    const finalGradeSelector = "#boss-final-grade";
    page.calcGrade(url, itemsCountSelector, gradeSelector, avgGradeSelector, finalGradeSelector);
};

page.calcSelfGrade = function () {
    const url = "/Competency/CalculateGradesJson";
    const itemsCountSelector = ".item-count";
    const gradeSelector = ".self-grade";
    const avgGradeSelector = ".self-avg-grade";
    const finalGradeSelector = "#self-final-grade";
    page.calcGrade(url, itemsCountSelector, gradeSelector, avgGradeSelector, finalGradeSelector);
};

page.calcGrade = function (url, itemsCountSelector, gradeSelector, avgGradeSelector, finalGradeSelector) {
    const countElements = $(itemsCountSelector);
    const gradeElements = $(gradeSelector);
    const careerPathId = $("#CareerPathId").val();

    if (countElements.length === 0 || gradeElements.length === 0) {
        return
    }

    const grades = [];
    let countSum = 0;
    for (let i = 0; i < countElements.length; i++) {
        let count = parseInt(countElements[i].value, 10);
        let nos = [];
        for (let j = 0; j < count; j++) {
            let index = countSum + j;
            let v = gradeElements[index].value;
            nos.push(v);
        };
        grades.push({ Nos: nos })
        countSum += count;
    }

    const data = {
        CareerPathId: careerPathId,
        Grades: grades
    };
    api.post(url, data).then(function (response) {
        // 各評価
        const subGrades = $(avgGradeSelector);
        const subNames = response.SubNames;
        if (subGrades.length !== subNames.length) {
            alert("データ取得の通信に失敗しました。");
            return;
        }
        for (let i = 0; i < subGrades.length; i++) {
            let subGrade = subGrades[i];
            subGrade.textContent = subNames[i];
        }

        // 最終評価
        const e = $(finalGradeSelector);
        e.text(response.Name);
    }).catch(function (error) {
        console.log(error);
        alert("データ取得の通信に失敗しました。");
    });
};

$(window).on('load', function () {
    // 評価対象者グレード
    $(".self-grade").change(function () {
        page.calcSelfGrade();
    });

    // 評価者グレード
    $(".boss-grade").change(function () {
        page.calcBossGrade();
    });

    // グレード更新
    page.calcSelfGrade();
    page.calcBossGrade();

    // 提出
    $("#submit-button").click(function (event) {
        event.preventDefault();

        // グレードのチェック
        const isAllGradeCheckedSelf = page.isAllGradeChecked(".self-grade");
        if (!isAllGradeCheckedSelf) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        // グレードのチェック
        const isAllGradeCheckedBoss = page.isAllGradeChecked(".boss-grade");
        if (!isAllGradeCheckedBoss) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        // バリデーション
        page.setSubmitModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("submit");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 一次保存
    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("save");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

     // 差戻
    $("#remand-button").click(function (event) {
        event.preventDefault();
        page.setRemandModal();
        const targetForm = $("#remand-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 承認
    $("#approve-button").click(function (event) {
        event.preventDefault();

        // グレードのチェック
        const isAllGradeCheckedSelf = page.isAllGradeChecked(".self-grade");
        if (!isAllGradeCheckedSelf) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        // グレードのチェック
        const isAllGradeCheckedBoss = page.isAllGradeChecked(".boss-grade");
        if (!isAllGradeCheckedBoss) {
            page.setWarningModal("全ての評価を入力してください。");
            modalConfirmation.show();
            return;
        }

        // バリデーション
        page.setApproveModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("approve");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 評価公開
    $("#open-button").click(function (event) {
        event.preventDefault();
        page.setOpenModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("open");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 差戻時に保存1次評価者
    $("#save-remand01-button").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("save-remand01");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 差戻時に保存1次評価者
    $("#save-submit-remand01-button").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("save-submit-remand01");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 差戻時に保存2次評価者
    $("#save-remand02-button").click(function (event) {
        event.preventDefault();
        page.setSaveModal();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            page.setOperation("save-remand02");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 評価を始めから実施する
    $("#reset-button").click(function (event) {
        event.preventDefault();
        page.setResetModal();
        const targetForm = $("#reset-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});