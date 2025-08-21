const page = {};

page.setCreatPersonAllModal = function () {
    modalConfirmation.clear();
    const name = $("#careerpath-title").val();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("「" + name + "」の個人評価シートを追加しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setCreatePersonModal = function () {
    modalConfirmation.clear();
    const name = $("#careerpath-title").val();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("「" + name + "」の個人評価シートを追加しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $("#user-all-add-button").click(function (event) {
        event.preventDefault();
        page.setCreatPersonAllModal();
        const targetForm = $("#user-all-add-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    $(".user-add-button").click(function (event) {
        page.setCreatePersonModal();
        const targetForm = event.currentTarget.parentNode.parentNode
        event.preventDefault();
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    });

    $("#careerpath-template-selector").on("change", function() {
        const selectedId= $(this).val();
        const targetURL = "?careerPathId=" + selectedId;
        
        if (targetURL !== "") {
            window.location.href = targetURL;
        }
    });
});