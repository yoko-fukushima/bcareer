const page = {};

page.tabStageButton = null;
page.tabCompetencyButton = null;
page.tabWeightButton = null;
page.tabStage = null;
page.tabCompetency = null;
page.tabWeight = null;
page.tabIndex = null;
page.tabNotificationButton = null;
page.tabNotification = null;

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("設定しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.clearTab = function () {
    page.tabStageButton.classList.remove("active");
    page.tabStage.classList.remove("hide");
    page.tabCompetencyButton.classList.remove("active");
    page.tabCompetency.classList.remove("hide");
    page.tabWeightButton.classList.remove("active");
    page.tabWeight.classList.remove("hide");
    page.tabNotificationButton.classList.remove("active");
    page.tabNotification.classList.remove("hide");
};

page.clickTabStage = function () {
    page.clearTab();
    page.tabStageButton.classList.add("active");
    page.tabCompetency.classList.add("hide");
    page.tabWeight.classList.add("hide");
    page.tabNotification.classList.add("hide");
    page.tabIndex.value = 1;
    page.setOption("");
};

page.clickTabCompetency = function () {
    page.clearTab();
    page.tabCompetencyButton.classList.add("active");
    page.tabStage.classList.add("hide");
    page.tabWeight.classList.add("hide");
    page.tabNotification.classList.add("hide");
    page.tabIndex.value = 2;
    page.setOption("");
};

page.clickTabWeight= function () {
    page.clearTab();
    page.tabWeightButton.classList.add("active");
    page.tabStage.classList.add("hide");
    page.tabCompetency.classList.add("hide");
    page.tabNotification.classList.add("hide");
    page.tabIndex.value = 3;
    page.setOption("");
};
page.clickTabNotification = function () {
    page.clearTab();
    page.tabNotificationButton.classList.add("active");
    page.tabStage.classList.add("hide");
    page.tabCompetency.classList.add("hide");
    page.tabWeight.classList.add("hide");
    page.tabIndex.value = 4;
    page.setOption("optionTab4");
};

page.setWarningModal = function () {
    modalConfirmation.clear();
    modalConfirmation.disableButtonOK();
    modalConfirmation.setTitleButtonNG("はい");
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("ウエイトの合計が100になるように入力してください。");
}

page.is100 = function () {
    const firstHalfWeight = parseInt($("#first-half-weight").val(), 10) || 0;
    const secondHalfWeight = parseInt($("#second-half-weight").val(), 10) || 0;
    const competencyWeight = parseInt($("#competency-weight").val(), 10) || 0;
    const coreValueWeight = parseInt($("#core-value-weight").val(), 10) || 0;
    const sum = firstHalfWeight + secondHalfWeight + competencyWeight + coreValueWeight;
    if (sum === 100) {
        return true;
    } else {
        return false;
    }
};

page.stageLink = function (stageCode) {
    const careerPathId = document.getElementById("CareerPathId").value;
    let href = "/CareerPathStage/Stage?";
    href += "careerPathId=" + careerPathId;
    href += "&stageCode=" + stageCode;
    href += "&tabIndex=" + page.tabIndex.value;
    location.href = href;
};
page.setOperation = function (value) {
    $('#operation').val(value);
};

page.setOption = function (value) {
    $('#optionTab4').val(value);
};

$(function () {
    page.tabStageButton = document.getElementById("tab-stage-button");
    page.tabCompetencyButton = document.getElementById("tab-competency-button");
    page.tabWeightButton = document.getElementById("tab-weight-button");
    page.tabNotificationButton = document.getElementById("tab-notification-button");
    page.tabStage = document.getElementById("tab-stage");
    page.tabCompetency = document.getElementById("tab-competency");
    page.tabWeight = document.getElementById("tab-weight");
    page.tabNotification = document.getElementById("tab-notification");
    page.tabIndex = document.getElementById("tabIndex");

    if (page.tabIndex.value == 1) {
        page.clickTabStage();
    } else if (page.tabIndex.value == 2) {
        page.clickTabCompetency();
    } else if (page.tabIndex.value == 3) {
        page.clickTabWeight();
    } else if (page.tabIndex.value == 4) {
        page.clickTabNotification();
    }

    page.tabStageButton.addEventListener('click', function () {
        page.clickTabStage();
    });

    page.tabCompetencyButton.addEventListener('click', function () {
        page.clickTabCompetency();
    });

    page.tabWeightButton.addEventListener('click', function () {
        page.clickTabWeight();
    });

    page.tabNotificationButton.addEventListener('click', function () {
        page.clickTabNotification();
    });

    // 保存する
    $("#save-button").click(function (event) {
        event.preventDefault();

        if (!page.is100()) {
            page.setWarningModal();
            modalConfirmation.show();
            return;
        }

        page.setSave();
        const targetForm = $("#main-form");
        $('#rightListFirst option').prop('selected', true); 
        $('#rightListSecond option').prop('selected', true);
        page.setOperation("");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#button-right-first").click(function (event) {
        event.preventDefault();
        $("#leftListFirst option:selected").each(function () {
            $("#rightListFirst").append($(this));
        });
    });

    $("#button-left-first").click(function (event) {
        event.preventDefault();
        $("#rightListFirst option:selected").each(function () {
            $("#leftListFirst").append($(this));
        });
    });

    $("#button-right-second").click(function (event) {
        event.preventDefault();
        $("#leftListSecond option:selected").each(function () {
            $("#rightListSecond").append($(this));
        });
    });

    $("#button-left-second").click(function (event) {
        event.preventDefault();
        $("#rightListSecond option:selected").each(function () {
            $("#leftListSecond").append($(this));
        });
    });

    $("#promo-download-pdf-button").click(function (event) {
        page.setOperation("PromoDownload");
        $('#rightListFirst option').prop('selected', true); 

        $("#rightListFirstText option").remove();
        $('#rightListFirst option:selected').each(function () {
            let option = "<option>" + $(this).text() + "</option>";
            $("#rightListFirstText").append(option);
        })
        $('#rightListFirstText option').prop('selected', true); 
    });

    $("#bonus-download-pdf-button").click(function (event) {
        page.setOperation("BonusDownload");
        $('#rightListSecond option').prop('selected', true); 

        $("#rightListSecondText option").remove();
        $('#rightListSecond option:selected').each(function () {
            let option = "<option>" + $(this).text() + "</option>";
            $("#rightListSecondText").append(option);
        })
        $('#rightListSecondText option').prop('selected', true); 
    });
});
