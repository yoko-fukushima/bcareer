const page = {};

page.switchBonus = function (value, valueNumMonthRadio) {
    if (value == 1) {
        $("#number-bonus-type-table").show();
        $("#number-month-cal-radio").hide();
        $("#number-month-cal-table").hide();
        $("#fix-allowance-table").hide();    
        $("#number-bonus-type-month").hide();
    } else {
        $("#number-bonus-type-table").hide();
        $("#number-month-cal-radio").show();
        $("#fix-allowance-table").show();   
        $("#number-bonus-type-month").show();

        if (valueNumMonthRadio == 'True') {
            $("#number-month-cal-table").show();
            $("#bonus-payment-month-textbox").hide();
        }
        else {
            $("#number-month-cal-table").hide();
            $("#bonus-payment-month-textbox").show();
        }
    }
};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('保存しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    $('input[name="会計設定.賞与支払い方法"]').change(function() {
        let value = $(this).val();
        let valueNumMonthRadio = $('input[name="評価別で月数を設定"]:checked').val();
        page.switchBonus(value, valueNumMonthRadio);
    })

    let valueNumMonthRadio = $('input[name="評価別で月数を設定"]:checked').val();
    let value = $('input[name="会計設定.賞与支払い方法"]:checked').val();
    page.switchBonus(value, valueNumMonthRadio);

    $('input[name="評価別で月数を設定"]').change(function () {
        let valueNumMonthRadio = $(this).val();
        let value = $('input[name="会計設定.賞与支払い方法"]:checked').val();
        page.switchBonus(value, valueNumMonthRadio);
    })

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});