const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("設定しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

$("#total-evaluation-count").on("change", function () {
    var value = $(this).val();
    if (!value) return;
    goalVal = value;

    $.ajax({
        url: '/CareerPathEvaluation/ShowPeriodTable?careerPathId=' + $('#init-careerPathId').val() + '&総合評価回数=' + value,
        success: function (result) {

            let m = $('#table');
            if (m) {
                m.children().remove();
            }

            if (result == '') {
                window.location.reload();
                return;
            }

            $('#table').html(result);
            $('.datepicker').datepicker({
                dateFormat: 'yy-mm-dd',
                showOn: "button",
                buttonText: "<i class='fa fa-calendar'></i>",
                changeYear: true,
                changeMonth: true,
                yearRange: '-100:+0',
            });

            $('.table-period .datepicker').each(function (i, e) {
                $(e).val(convertDateFormat($(e).val()))
            })

            $('.table-period').on('change', 'select[name*="StartMonth"]', function (e) {
                setEndMonth(e.currentTarget);
            })
        },
        error: function () {
            console.log("Something went wrong");
        }
    });
});
$('body').on('click', '#save-button', function (event) {
    event.preventDefault();

    //if (!isValid()) {
    //    return;
    //}

    page.setSave();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

function isValid() {
    let isValid = true;
    $('.table-period tbody tr').each(function (i, e) {
        let targetDeadline = $(e).find('input[name*="TargetDeadline"]').val();
        let targetEvaluationDeadline = $(e).find('input[name*="TargetEvaluationDeadline"]').val();
        let coreEvaluationDeadline = $(e).find('input[name*="CoreEvaluationDeadline"]').val();

        if (targetDeadline != undefined && targetDeadline == '') {
            showMessageErrorTargetDeadline()
            isValid = false;
            return false;
        }
        if (targetEvaluationDeadline != undefined && targetEvaluationDeadline == '') {
            showMessageErrorEvaluationDeadline();
            isValid = false;
            return false;
        }
        if (coreEvaluationDeadline != undefined && coreEvaluationDeadline == '') {
            showMessageErrorCoreEvaluationDeadline();
            isValid = false;
            return false;
        }
    })

    return isValid;
}

function calculateEndMonth(startMonth, addMonths) {
    let endMonth = (parseInt(startMonth) + addMonths - 1) % 12 + 1;
    return endMonth;
}
function showMessageErrorTargetDeadline() {
    $("#error-message").text("目標管理提出納期を入力してください。").show();
}
function showMessageErrorEvaluationDeadline() {
    $("#error-message").text("目標管理自己評価提出納期を入力してください。").show();
}
function showMessageErrorCoreEvaluationDeadline() {
    $("#error-message").text("コアバリューコンピテンシー自己評価提出納期を入力してください。").show();
}

function setEndMonth(e) {
    let year = $('#total-evaluation-count').val();
    let half = $('input[name="目標管理評価回数"]').val();

    if (year == 2 && half == 2) {
        addMonths = 2;
    }
    if (year == 1 && half == 2) {
        addMonths = 5;
    }
    if (year == 1 && half == 1) {
        addMonths = 11;
    }
    if (year == 2 && half == 1) {
        addMonths = 5;
    }
    let startMonth = $(e).val() 
    let endMonth = $(e).closest('tr').find('select[name*="EndMonth"]');
    return $(endMonth).val(calculateEndMonth(startMonth, addMonths));
}

function changeDateFormat(e) {
    $(e).val(convertDateFormat($(e).val()))
}
function convertDateFormat(inputDate) {
    if (!inputDate) return '';
    const date = new Date(inputDate.replace(/^(\d{4})\/(\d{2})\/(\d{2}) .*/, '$1-$2-$3'));

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
}

$(function () {
    var goalVal = $('#init-evaluation-count-value').val();
    var halfVal = $('#init-half-value').val();

    $('.table-period').on('change', '.datepicker', function (e) {
        changeDateFormat(e.currentTarget);
    })

    $('.table-period').on('change', 'select[name*="StartMonth"]', function (e) {
        setEndMonth(e.currentTarget);
    })

    $('.table-period .datepicker').each(function (i, e) {
        $(e).trigger('change');
    })
});