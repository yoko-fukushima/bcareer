$(function () {
    $.datepicker.setDefaults($.datepicker.regional["ja"]);
    $('.datepicker').datepicker({
        dateFormat: 'yy-mm-dd',
        showOn: "button",
        buttonText: "<i class='fa fa-calendar'></i>",
        changeYear: true,
        changeMonth: true,
        yearRange: '-100:+0',
    });
})