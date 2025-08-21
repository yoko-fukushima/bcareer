/* ローディングモーダル */
let modal = {};
modal.show = function () {
    $('#modal').show()
    /* IE11対応 */
    setTimeout(function () {
        $("#modal-loading-gif").html('<img src="/img/loading.gif" />');
    }, 100);
};
modal.hide = function () {
    $('#modal').hide()
};

/* 確認モーダル */
let modalConfirmation = {};
modalConfirmation.action = function () { console.log("no action"); }
modalConfirmation.show = function () {
    $('#modal-confirmation').show()
};
modalConfirmation.hide = function () {
    $('#modal-confirmation').hide()
};
modalConfirmation.clear = function () {
    modalConfirmation.setAction(function () { console.log("no action"); });
    modalConfirmation.setTitle("");
    modalConfirmation.setInfo("");
    modalConfirmation.enableButtonOK();
    modalConfirmation.enableButtonNG();
    modalConfirmation.setTitleButtonOK("はい");
    modalConfirmation.setTitleButtonNG("いいえ");
};
modalConfirmation.setAction = function (func) {
    modalConfirmation.action = func;
};
modalConfirmation.setTitle = function (title) {
    $('#modal-confirmation-title').text(title);
};
modalConfirmation.setInfo = function (info) {
    $('#modal-confirmation-info').text(info);
};
modalConfirmation.disableButtonOK = function () {
    $('#modal-confirmation-button-ok').hide();
};
modalConfirmation.disableButtonNG = function () {
    $('#modal-confirmation-button-ng').hide();
};
modalConfirmation.enableButtonOK = function () {
    $('#modal-confirmation-button-ok').show();
};
modalConfirmation.enableButtonNG = function () {
    $('#modal-confirmation-button-ng').show();
};
modalConfirmation.setTitleButtonOK = function (title) {
    $('#modal-confirmation-button-ok').val(title);
};
modalConfirmation.setTitleButtonNG = function (title) {
    $('#modal-confirmation-button-ng').val(title);
};
