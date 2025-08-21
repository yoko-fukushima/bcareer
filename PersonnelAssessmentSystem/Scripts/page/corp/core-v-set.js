const page = {};

page.showNumberOfFixedEvaluation = function () {
    $("#number-of-evaluation-fixed").show();
};

page.hideNumberOfFixedEvaluation = function () {
    $("#number-of-evaluation-fixed").hide();
};

page.setTableTdEvaluation = function () {
    const isCheckedFixed = $("#evaluation-fixed").prop("checked");
    if (isCheckedFixed) {
        $("#table-td-evaluation").attr("rowspan", "2");
    } else {
        $("#table-td-evaluation").attr("rowspan", "1");
    }
}

$(function () {
    page.hideNumberOfFixedEvaluation();
    page.setTableTdEvaluation();
    const methods = $(".evaluation-method");
    for (let index in methods) {
        const method = methods[index];
        const id = method.id;
        const checked = method.checked;
        if (id === "evaluation-fixed" && checked) {
            page.showNumberOfFixedEvaluation();
        }
    }

    $(".evaluation-method").click(function (element) {
        const id = element.target.id;
        if (id === "evaluation-360") {
            page.hideNumberOfFixedEvaluation();
        } else {
            page.showNumberOfFixedEvaluation();
        }
        page.setTableTdEvaluation();
    });
});