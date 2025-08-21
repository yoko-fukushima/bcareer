const page = {};

page.is100 = function () {
    const weights = $(".weight");
    let sum = 0;
    for (let i = 0; i < weights.length; i++) {
        const weight = (weights[i].textContent).trim().slice(0, -1);
        if (weight === "") {
            return false;
        }
        sum += parseInt(weight, 10);
    }
    return (sum === 100);
};

page.isCompleteAttainmentCriterion = function () {
    const criterions = $(".attainment-criterion");
    for (let i = 0; i < criterions.length; i++) {
        const criterion = (criterions[i].textContent).trim();
        if (!criterion) {
            return false;
        }
    }
    return true;
};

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

page.setCopyTargetModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("前回の目標をコピーしますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setSubmitModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("目標管理シートを提出しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setSaveModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("一次保存します。");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setRemandModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("差し戻しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setApproveModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("承認しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setOpenModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価を公開しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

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
};

page.calcBossGrade = function () {
    const url = "/Target/CalculateGradesJson";
    const gradeSelector = ".boss-grade";
    const finalGradeSelector = "#boss-final-grade";
    page.calcGrade(url, gradeSelector, finalGradeSelector);
};

page.calcSelfGrade = function () {
    const url = "/Target/CalculateGradesJson";
    const gradeSelector = ".self-grade";
    const finalGradeSelector = "#self-final-grade";
    page.calcGrade(url, gradeSelector, finalGradeSelector);
};

page.calcGrade = function (url, gradeSelector, finalGradeSelector) {
    const weightElements = $(".weight");
    const targetIdElements = $(".target-id");
    const gradeElements = $(gradeSelector);
    const careerPathId = $("#CareerPathId").val();
    const half = $("#Half").val();

    if (weightElements.length === 0 || gradeElements.length === 0) {
        return;
    };

    if (weightElements.length !== gradeElements.length) {
        alert("エラーが発生しました。再度読み込みください。");
        return;
    };

    const weights = [];
    for (let weightElement of weightElements) {
        let weight = weightElement.textContent.trim().slice(0, -1);
        if (weight === "" || isNaN(weight)) {
            weight = 0;
        }
        weights.push(weight)
    };

    const grades = [];
    for (let gradeElement of gradeElements) {
        const v = gradeElement.value;
        grades.push(v);
    };

    const targetIds = [];
    for (let targetIdElement of targetIdElements) {
        const v = targetIdElement.value;
        targetIds.push(v);
    };

    const data = {
        CareerPathId: careerPathId,
        Half: half,
        Grades: []
    };
    for (let i = 0; i < weights.length; i++) {
        const grade = {
            Id: targetIds[i],
            W: weights[i],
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

$(function () {
    // 評価対象者グレード
    $(".self-grade").change(function () {
        page.calcSelfGrade();
    });

    // 評価者グレード
    $(".boss-grade").change(function () {
        page.calcBossGrade();
    });

    // 評価者グレード更新
    page.calcSelfGrade();
    page.calcBossGrade();

    // 追加
    $("#add-target-button").click(function (event) {
        event.preventDefault();
        const targetForm = $("#add-target-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            submitAction.targetForm.submit();
        }
    });

    // 前回のコピー
    $("#copy-target-button").click(function (event) {
        event.preventDefault();
        page.setCopyTargetModal();
        const targetForm = $("#copy-target-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 提出
    $("#submit-button").click(function (event) {
        event.preventDefault();

        // ウェイトのチェック
        const is100 = page.is100();
        if (!is100) {
            page.setWarningModal("ウエイトの合計が100になるように入力してください。");
            modalConfirmation.show();
            return;
        }

        // 達成基準のチェック
        const isCompleteAttainmentCriterion = page.isCompleteAttainmentCriterion();
        if (!isCompleteAttainmentCriterion) {
            page.setWarningModal("全ての達成基準を入力してください。");
            modalConfirmation.show();
            return;
        }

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
        const targetForm = $("#save-target-form");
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
        const targetForm = $("#save-target-form");
        if (targetForm.valid()) {
            page.setOperation("save");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 差戻
    $("#remand-button").click(function (event) {
        event.preventDefault();

        let md = document.getElementById("remand");
        md.style.display = "block";

        //page.showModalBack();           // モーダルの背景等の準備
        //page.createModalScreen();   // モーダルの本体を表示

        //page.setRemandModal();
        //const targetForm = $("#remand-form");
        //if (targetForm.valid()) {
        //    submitAction.targetForm = targetForm;
        //    modalConfirmation.show();
        //}
    });

    // 差し戻しの送信
    $("#btnSendRemand").click(function (event) {
        event.preventDefault();
        page.setRemandModal();
        let sendDialog = document.getElementById("modal-confirmation");
        sendDialog.style.zIndex = "999999";
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        };
    });

    //操作禁止の為に生成したdivを削除
    page.finishModal = function (e, id_name) {
        if (e == null) {
            let md = document.getElementById("remand");
            md.style.display = "none";
            return;
        }
        if (e.target == e.currentTarget) {
            //クリックした要素とイベントを設定した要素が一致している場合
            let md = document.getElementById("remand");
            md.style.display = "none";
        };
    }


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
        const targetForm = $("#save-target-form");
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
        const targetForm = $("#save-target-form");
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
        const targetForm = $("#save-target-form");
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
        const targetForm = $("#save-target-form");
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
        const targetForm = $("#save-target-form");
        if (targetForm.valid()) {
            page.setOperation("save-remand02");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 評価を始めから実施する
    $("#reset-target-button").click(function (event) {
        event.preventDefault();
        page.setResetModal();
        const targetForm = $("#reset-target-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#btnSendRemand").click(function (event) {
        const reviewComment = $("#ReviewComment");
        const commentArea = $("#PostBackValue_____");
        reviewComment.val(commentArea.val());
    });

    $(document).ready(function () {
        $(document).on("change", "textarea[name^='目標一覧'][name$='共通コメント']", function () {
            const nameAttrCommon = $(this).attr("name");
            const matchCommon = nameAttrCommon.match(/\[(\d+)\]/);
            const indexCommon = matchCommon ? matchCommon[1] : null;
            const valueCommon = $(this).val();

            $(`input[name='TableViewComment[${indexCommon}].共通コメント']`).val(valueCommon);
        });
        $(document).on("change", "textarea[name^='目標一覧'][name$='二次評価者コメント']", function () {
            const nameAttrSecondComments = $(this).attr("name");
            const matchSecondComments = nameAttrSecondComments.match(/\[(\d+)\]/);
            const indexSecondComments = matchSecondComments ? matchSecondComments[1] : null;
            const valueSecondComments = $(this).val();

            $(`input[name='TableViewComment[${indexSecondComments}].二次評価者コメント']`).val(valueSecondComments);
        });
        $(document).on("change", "textarea[name^='目標一覧'][name$='評価対象者コメント']", function () {
            const nameAttrReviewComments = $(this).attr("name");
            const matchReviewComments = nameAttrReviewComments.match(/\[(\d+)\]/);
            const indexReviewComments = matchReviewComments ? matchReviewComments[1] : null;
            const valueReviewComments = $(this).val();

            $(`input[name='TableViewComment[${indexReviewComments}].評価対象者コメント']`).val(valueReviewComments);
        });
    });

    $("#check-saved-comment-button").click(function (event) {
        event.preventDefault();

        let modal = document.getElementById("targetSavedComment");
        modal.style.display = "block";
       
    });

    page.finishModalComment = function (e, id_name) {
        if (e == null) {
            let md = document.getElementById("targetSavedComment");
            md.style.display = "none";
            return;
        }
        if (e.target == e.currentTarget) {
            let md = document.getElementById("targetSavedComment");
            md.style.display = "none";
        };
    }
});
