const page = {};

page.getPitchList = function (stageNum) {
    const pitchList = [];
    for (let i = 0; i < stageNum; i++) {
        let value = $("#p" + (i + 1)).val();
        value = converter.changeYen2number(value)
        if (value === "") {
            pitchList[i] = 0;
        } else {
            pitchList[i] = parseInt(value, 10);
        }
    }
    return pitchList
};

page.getSalaryList = function (stageNum) {
    const salaryList = [];
    for (let i = 0; i < stageNum; i++) {
        let value = $("#s" + (i + 1)).val();
        value = converter.changeYen2number(value)
        if (value === "") {
            salaryList[i] = 0
        } else {
            salaryList[i] = parseInt(value, 10);
        }
    }
    return salaryList;
};

page.getStageNum = function () {
    const stageNum = $("#stage-num");
    return stageNum.val()
};

page.getRankMaxCount = function () {
    const rankMaxCount = $("#rank-max-count");
    return rankMaxCount.val()
};

page.getIncreasePercentValue = function () {
    const increasePercentValue = $("#increase-percentage-value");
    return increasePercentValue.val()
};

page.getStageNames = function (stageNum) {
    const names = [];
    for (let i = 0; i < stageNum; i++) {
        const name = $("#sName" + (i + 1)).val();
        names.push(name)
    }
    return names;
}

page.updateIncreaseSettings = function () {
    let selectedRadioIdIncrease = $(".radio-group-increase input[type='radio']:checked").attr("id");
    let increasePercentaValue = $("#increase-percentage-value");
    let percentageSetting = $(".percent-setting");

    if (selectedRadioIdIncrease === "fixed-bonus") {
        increasePercentaValue.val("0");
        percentageSetting.removeClass("increase-row");
        $(".percent-setting .side-text").text("");
    } else if (selectedRadioIdIncrease === "percentage-bonus") {
        increasePercentaValue.val("1");
        percentageSetting.addClass("increase-row");
        $(".percent-setting .side-text").text("%");
    }
};

page.createSalaryTableHeader = function (stageNum) {
    const stageNames = page.getStageNames(stageNum)
    let headContents = "";
    for (let i = 0; i < stageNum; i++) {
        headContents += "<th class='t-black'>" + stageNames[i] + "</th>";
    }
    let head = "<thead><tr><th class='t-black'>Stage</th>" + headContents + "</tr></thead>"
    return head;
};

page.createSalaryTableBody = function (stageNum, salaryList, pitchList, rankMaxCount, increasePercentValue) {
    let bodyContents = "<tbody><tr><td>上がり幅</td>";
    for (let i = 0; i < stageNum; i++) {
        if (increasePercentValue == "1" && converter.changeNumber2yen(pitchList[i]) > 0) {
            bodyContents += "<td>" + converter.changeNumber2yen(pitchList[i]) + "%" + "</td>";
        }
        else {
            bodyContents += "<td>" + converter.changeNumber2yen(pitchList[i]) + "</td>";
        }
    }
    bodyContents += "</tr>"
    if (increasePercentValue === "0") {
        for (let i = rankMaxCount; i > 0; i--) {
            bodyContents += `<tr><td class='width-100px'>ランク${i}</td>`;

            for (let j = 0; j < stageNum; j++) {
                let value = (salaryList[j] + (pitchList[j] * (i - 1)));
                value = converter.changeNumber2yen(Math.ceil(value));
                bodyContents += "<td class='width-100px'>" + value + "</td>";
            }

            bodyContents += `</tr>`;
        }
    } else {
        for (let i = rankMaxCount; i > 0; i--) {
            bodyContents += `<tr><td class='width-100px'>ランク${i}</td>`;

            for (let j = 0; j < stageNum; j++) {
                let value = salaryList[j];
                for (let step = 1; step < i; step++) {
                    value += value * (pitchList[j] / 100); 
                }
                value = converter.changeNumber2yen(Math.round(value));
                bodyContents += "<td class='width-100px'>" + value + "</td>";
            }

            bodyContents += `</tr>`;
        }
    }
    bodyContents += "</tbody>"
    return bodyContents
}

page.createSalaryTable = function () {
    const stageNum = page.getStageNum();
    const rankMaxCount = page.getRankMaxCount();
    const increasePercentValue = page.getIncreasePercentValue();
    const salaryList = page.getSalaryList(stageNum);
    const pitchList = page.getPitchList(stageNum);
    const head = page.createSalaryTableHeader(stageNum);
    const body = page.createSalaryTableBody(stageNum, salaryList, pitchList, rankMaxCount, increasePercentValue);
    const build = head + body;
    $("#salary-table").html(build);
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

page.switchBonus = function (value) {
    if (value == 1) {
        $("#maxRankDropDown").show();
    }
    else {
        $("#maxRankDropDown").hide();
    }
};

$(function () {
    page.createSalaryTable();
    $("#update-table").click(function () {
        let selectedRadioId = $(".radio-group input[type='radio']:checked").attr("id");
        let maxCountInput = $("#rank-max-count");

        let selectedOptionValue = $("#numOfRank option:selected").val();

        if (selectedRadioId === "monthly-wage") {
            maxCountInput.val(30);
        } else if (selectedRadioId === "hourly-wage") {
            maxCountInput.val(selectedOptionValue);
        }

        $(".radio-group-increase input[type='radio']").change(page.updateIncreaseSettings());
        page.createSalaryTable();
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

    $('input[name="Salary.給与の形式"]').change(function () {
        let value = $(this).val();
        page.switchBonus(value);

        $("#numOfRank").val(1);
    })

    $('input[name="Salary.上がり幅"]').change(function () {
        page.updateIncreaseSettings();
    })

    let value = $('input[name="Salary.給与の形式"]:checked').val();
    page.switchBonus(value);

    page.updateIncreaseSettings();
});
