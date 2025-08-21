const page = {};

page.CATEGORY_EMAIL_DISABLE = "0";
page.CATEGORY_EMAIL_ENABLE = "1";
page.CATEGORY_BOSS_EMAIL_ENABLE = "9";

page.setSend = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("送信しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setPDF = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("PDFファイルを出力しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndForceSubmitAction);
};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setOperation = function (value) {
    $('#operation').val(value);
};

page.setRadioButton = function(value) {
    if (value === page.CATEGORY_EMAIL_DISABLE) {
         $("#input-email").hide();
         $("#send-button").hide();
         $("#pdf-button").show();
    } else if(value === page.CATEGORY_EMAIL_ENABLE) {
        $("#input-email").show();
        $("#send-button").show();
        $("#pdf-button").hide();
    } else if(value === page.CATEGORY_BOSS_EMAIL_ENABLE) {
        $("#input-email").hide();
        $("#send-button").show();
        $("#pdf-button").hide();
    }
};

page.formatDate = function(date) {
    const d = new Date(date);
    const formatedDate = d.getFullYear() + '-' + (d.getMonth() + 1) + '-' + d.getDate();
    return formatedDate;
};

$(function () {
    // datepicker
    let birthDay = $("#birth-day").val();
    let joiningDay = $("#joining-day").val();
    let retirementDay = $("#retirement-day").val();
    birthDay = page.formatDate(birthDay);
    joiningDay = page.formatDate(joiningDay);

    if (retirementDay) {
        retirementDay = page.formatDate(retirementDay);
    }

    $("#input-birth-day").datepicker("setDate", birthDay);
    $("#input-joining-day").datepicker("setDate", joiningDay);

    if (retirementDay) {
        $("#input-retirement-day").datepicker("setDate", retirementDay);
    }

    // メール受信区分初期設定
    const radioValue = $('input[name="メール受信区分"]:checked').val();
    page.setRadioButton(radioValue);

    // メール受信区分
    $('input[name="メール受信区分"]:radio').change(function() {
        const value = $(this).val();
        page.setRadioButton(value);
     });

    // 送信する
    $("#send-button").click(function (event) {
        event.preventDefault();
        page.setSend();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            page.setOperation("send");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    // 認証情報をPDFで出力する
    $("#pdf-button").click(function (event) {
        event.preventDefault();
        page.setPDF();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            page.setOperation("pdf");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    // 削除する
    $("#delete-button").click(function (event) {
        event.preventDefault();
        page.setDelete();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            page.setOperation("delete");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    // 保存する
    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            page.setOperation("save");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});
