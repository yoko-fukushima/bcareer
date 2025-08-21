const page = {};

page.useAjustedSalary = $("#use-ajusted-salary");
page.ajustedSalaryForm = $("#ajusted-salary-form");

page.getSection = function () {
    const sectionCode = $("#sectionCode").val()
    const url = "/CorpRole/SectionDetailJson/" + sectionCode;

    api.post(url).then(function (response) {
        const userSEQ = $("#userSEQ").val();

        if (!response['所属長SEQ1']) {
            $("#evaluatorSEQ1").val(null);
        } else if (response['所属長SEQ1'] && response['所属長SEQ1'] != userSEQ) {
            $("#evaluatorSEQ1").val(response['所属長SEQ1']);
        } else {
            $("#evaluatorSEQ1").val(null);
        }

        if (!response['所属長SEQ2']) {
            $("#evaluatorSEQ2").val(null);
        } else if (response['所属長SEQ2'] && response['所属長SEQ2'] != userSEQ) {
            $("#evaluatorSEQ2").val(response['所属長SEQ2']);
        } else {
            $("#evaluatorSEQ2").val(null);
        }
    }).catch(function (error) {
        console.log(error);
        alert("データ取得の通信に失敗しました。");
    });
};

page.showDynamicAllowance = function () {
    $("#dynamic-allowance").show();
};

page.hideDynamicAllowance = function () {
    $("#dynamic-allowance").hide();
};

page.switchAjustedSalary = function () {
    const isAjustedSalary = page.useAjustedSalary.prop("checked");
    if (isAjustedSalary) {
        page.ajustedSalaryForm.show();
    } else {
        page.ajustedSalaryForm.hide();
    }
}

page.setUpdateModal = function () {

    // 最初に表示されたステージ
    let dispStage = document.getElementById("Displayed_Stage").value;

    // 選択されたステージ
    let selectStage = document.getElementById("stageCode").value;

    let messageText = String("");

    // 他にも条件があるはずなので検討すること！
    // 例えば最初は選択が無かった場合、新しく評価を開始した直後は空になっているはず
    if (dispStage == -1) {
        // ステージが選択されていない場合「-1」が取得される
        messageText = "保存しますか？"
    } else if (dispStage == selectStage) {
        messageText = "保存しますか？"
    } else {
        // 選択されたステージが変更されていたら専用のメッセージを表示
        messageText = "保存しますか？\nステージが変更される場合、既に開始されている評価の内容がクリアされます。"
    };

    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo(messageText);
    submitAction.removeCommaFromDelimiterYen();
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setDeleteModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか。");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    const isChecked = $("#use-dynamic-allowance").prop("checked");
    if (isChecked) {
        page.showDynamicAllowance();
    } else {
        page.hideDynamicAllowance();
    }

    page.switchAjustedSalary();

    // 保存ボタン
    $("#main-form input[type=submit]").click(function (event) {
        event.preventDefault();
        page.setUpdateModal();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 削除ボタン 
    $("#delete-button").click(function (event) {
        event.preventDefault();
        page.setDeleteModal();
        const targetForm = $("#delete-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    // 業務手当を利用する
    $("#use-dynamic-allowance").click(function (element) {
        page.showDynamicAllowance();
    });

    // 業務手当を利用しない
    $("#non-use-dynamic-allowance").click(function (element) {
        page.hideDynamicAllowance();
    });

    // 調整給を利用する
    $("#use-ajusted-salary").click(function (element) {
        page.switchAjustedSalary();
    });

    // 調整給を利用しない
    $("#non-use-ajusted-salary").click(function (element) {
        page.switchAjustedSalary();
    });

    // 部署の上長取得ボタン
    $("#update-section-button").click(function (element) {
        page.getSection();
    });
});