const page = {};

page.getBaseList = function (stageNum) {
    const baseList = [];
    for (let i = 0; i < stageNum; i++) {
        let  value = $("#b" + (i + 1)).val();
        value = converter.changeYen2number(value)
        if (value === "") {
            baseList[i] = 0;
        } else {
            baseList[i] = parseInt(value, 10);
        }
    }
    return baseList
};

page.getCoefficientList = function (stageNum, gradeNum) {
    const coefficientList = new Array(stageNum);
    for (let i = 0; i < stageNum; i++) {
        coefficientList[i] = new Array(gradeNum);
        for (let j = 0; j < gradeNum; j++) {
            const value = $("#c" + (i + 1) + "-" + (j + 1)).val();
            if (value === "") {
                coefficientList[i][j] = 0;
            } else {
                coefficientList[i][j] = parseFloat(value, 10);
            }
        }
    }
    return coefficientList;
};

page.getStageNum = function () {
    const stageNum = $("#stage-num");
    return stageNum.val()
};

page.getGradeNum = function () {
    const gradeNum = $("#grade-num");
    return gradeNum.val()
};

page.createBonusTableHeader = function (stageNum) {
    const stages = page.getStageNames(stageNum);
    let headContents = "";
    for (let i = 0; i < stageNum; i++) {
        headContents += "<th>" + stages[i] + "</th>";
    }
    let head = "<thead><tr><th>Stage</th>" + headContents + "</tr></thead>"
    return head;
};

page.getStageNames = function (stageNum) {
    const names = [];
    for (let i = 0; i < stageNum; i++) {
        const name = $("#sName" + (i + 1)).val();
        names.push(name)
    }
    return names;
}

page.getGradeNames = function (gradeNum) {
    const names = [];
    for (let i = 0; i < gradeNum; i++) {
        const name = $("#gName" + (i + 1)).val();
        names.push(name)
    }
    return names;
}

page.createBonusTableBody = function (stageNum, gradeNum, baseList, coefficientList) {
    const grades = page.getGradeNames(gradeNum);
    let bodyContents = "<tbody>"
    for (let i = 0; i < gradeNum; i++) {
        bodyContents += "<tr><td class='width-80px'>" + grades[i] + "</td>";
        for (let j = 0; j < stageNum; j++) {
            // 浮動小数点誤差が生じるため、小数点以下を四捨五入する
            let value = Math.round(baseList[j] * coefficientList[j][i]);
            // 100円単位に切り上げする
            value = calc.roundup100(value);
            value = converter.changeNumber2yen(value);
            bodyContents += "<td class='width-80px'>" + value + "</td>";
        }
        bodyContents += "</tr>"
    }
    bodyContents += "</tbody>"
    return bodyContents
}

page.createBonusTable = function () {
    const stageNum = page.getStageNum();
    const gradeNum = page.getGradeNum();
    const baseList = page.getBaseList(stageNum);
    const coefficientList = page.getCoefficientList(stageNum, gradeNum);
    const head = page.createBonusTableHeader(stageNum);
    const body = page.createBonusTableBody(stageNum, gradeNum, baseList, coefficientList);
    const build = head + body;
    $("#bonus-table").html(build);
};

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
    page.createBonusTable();

    $("#update-table").click(function () {
        page.createBonusTable();
    });

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.removeCommaFromDelimiterYen();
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