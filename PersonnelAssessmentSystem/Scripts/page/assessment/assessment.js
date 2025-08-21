const page = {};

page.setCreate = function () {
    modalConfirmation.clear();
    const year = $("#start-evaluation-year").val();
    const count = $("#start-evaluation-count").val();
    modalConfirmation.setTitle("確認");
    let name = year + '年度の評価を開始しますか？'
    if (count !== undefined && count !== "") {
        name = year + '年度の' + count + '回目の評価を開始しますか？'
    }
    modalConfirmation.setInfo(name);
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $("#start-evaluation-button").click(function (event) {
        event.preventDefault();
        page.setCreate();
        const targetForm = $("#start-evaluation-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});