const page = {};

page.setSearch = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("検索しますか?");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setCopy = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("このキャリアパスを複製しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

$(function () {
    $("#search-button").click(function (event) {
        event.preventDefault();
        page.setSearch();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    $("#copy-career-path-button").click(function (event) {
        event.preventDefault();
        page.setCopy();
        const targetForm = $("#copy-career-path-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});

document.addEventListener('DOMContentLoaded', function () {
    var dropdown = document.getElementById('career-path-dropdown');
    var button = document.getElementById('copy-career-path-button');
    var hiddenField = document.querySelector('input[id="careerPathId"]');
    if (button) {
        button.addEventListener('click', function () {
            var selectedValue = dropdown.value;
            hiddenField.value = selectedValue;
        });
    }
});