const page = {};

page.showBonusTypeMonthEvaluation = function () {
    $("#number-bonus-type-month").show();
};

page.hideBonusTypeMonthEvaluation = function () {
    $("#number-bonus-type-month").hide();
};

page.showBonusTypeTableEvaluation = function () {
    $("#grade-bonus-type-table").show();
};

page.hideBonusTypeTableEvaluation = function () {
    $("#grade-bonus-type-table").hide();
};

page.init = function () {
    const types = $(".bonus-type");
    for (let index in types) {
        const type = types[index];
        const id = type.id;
        const checked = type.checked;
        if (id === "bonus-type-table" && checked) {
            page.hideBonusTypeMonthEvaluation();
            page.showBonusTypeTableEvaluation();
        }
        if (id === "bonus-type-month" && checked) {
            page.showBonusTypeMonthEvaluation();
            page.hideBonusTypeTableEvaluation();
        }
    }
}

$(".bonus-type").click(function (element) {
    const id = element.target.id;
    if (id === "bonus-type-table") {
        page.hideBonusTypeMonthEvaluation();
        page.showBonusTypeTableEvaluation();
    } else {
        page.showBonusTypeMonthEvaluation();
        page.hideBonusTypeTableEvaluation();
    }
});

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('保存しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('削除しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    page.init();

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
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

    $(".basic-salary-dropdown").change(function (event) {
        let index = this.id.match(/\d+/)[0];
        $("#use-dynamic-allowance-" + index).prop("checked", false);
        $("#Sim________" + index + "__Bonus1Id").val("");
        $("#Sim________" + index + "__Bonus2Id").val("");
        $("#Sim________" + index + "__Bonus3Id").val("");
        $("#Sim________" + index + "__Bonus4Id").val("");
        $("#Sim________" + index + "__Bonus5Id").val("");

        $("#Sim________" + index + "__DynamicId").val("");

        $("#Sim________" + index + "__StaticId1").val("");
        $("#Sim________" + index + "__StaticId2").val("");
        $("#Sim________" + index + "__StaticId3").val("");
        $("#Sim________" + index + "__StaticId4").val("");
        $("#Sim________" + index + "__StaticId5").val("");

        $("#Sim________" + index + "__SalaryPerHour").val("");
        $("#Sim________" + index + "__WorkingDays").val("");

        let selectedOption = $(this).find("option:selected");
        let isSalaryFormatHourly = selectedOption.attr("data-isSalaryFormatHourly");
        
        if (isSalaryFormatHourly === "True") {
            $(".hour-textbox-class-" + index).show();
        } else {
            $(".hour-textbox-class-" + index).hide();
        }

    });
    
});
