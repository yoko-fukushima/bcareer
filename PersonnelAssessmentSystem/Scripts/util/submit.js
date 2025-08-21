let submitAction = {};

/* Submit対象のフォーム */
submitAction.targetForm = {};

/**
 * delimiter-yenが付与されているエレメントは、日本円の形式に合わせて自動的に「,」が付与される。
 * 自動的に付与された「,」を取り除いてから送信する。
 */
submitAction.removeCommaFromDelimiterYen = function() {
    const delimiterYens = $(".delimiter-yen");
    for (let i = 0; i < delimiterYens.length; i++){
        const value = delimiterYens[i].value;
        delimiterYens[i].value = converter.changeYen2number(value);
    }
};

/**
 * Submit時に検証に成功していた場合、以下処理を実施するアクションをイベントを登録する。
 * 1. 日本円の形式を数字に変換する。
 * 2. ローディングモーダルウィンドウを表示する。
 * 3. 送信する。
 */
submitAction.setLoadingAndSubmit = function() {
    $("#main-form input[type=submit]").click(function (event) {
        event.preventDefault();
        const form = $("#main-form");
        submitAction.removeCommaFromDelimiterYen();
        if (form.valid()) {
            modal.show();
            form.submit();
        }
    });
};

/**
 * Submit時に検証に成功していた場合、以下処理を実施するアクションをイベントを登録する。
 * 1. 日本円の形式を数字に変換する。
 * 2. 確認モーダルウィンドウを表示する。
 */
submitAction.setConfirmAndSubmit = function () {
    $("#main-form input[type=submit]").click(function (event) {
        event.preventDefault();
        const targetForm = $("#main-form");
        submitAction.removeCommaFromDelimiterYen();
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
            modalConfirmation.show();
        }
    });
};

submitAction.confirmeAndSubmitAction = function () {
    modalConfirmation.hide();
    modal.show();
    submitAction.targetForm.submit();
};

submitAction.confirmeAndForceSubmitAction = function () {
    modalConfirmation.hide();
    submitAction.targetForm.submit();
};