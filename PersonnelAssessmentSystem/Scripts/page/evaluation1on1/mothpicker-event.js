$('#datepicker-start-sidebar, #datepicker-end-sidebar').monthpicker({
    altFormat: 'yy/mm',
    ShowMonthAfterYear: true,
    stepMonths: 1,
    monthNames: [
        '1月', '2月', '3月', '4月', '5月', '6月',
        '7月', '8月', '9月', '10月', '11月', '12月'
    ],
    monthNamesShort: [
        '1月', '2月', '3月', '4月', '5月', '6月',
        '7月', '8月', '9月', '10月', '11月', '12月'
    ],
    OnMonthSelect: function (selectedDate) {
        var formattedDate = selectedDate.getFullYear() + "/" + ('0' + (selectedDate.getMonth() + 1)).slice(-2);
        $(this).val(formattedDate);
    }
});
$('#datepicker-start-sidebar, #datepicker-end-sidebar').on('change', function () {
    var selectedValue = $(this).val();
    if (/^\d{4}\/\d{2}$/.test(selectedValue)) {
        return;
    } else {
        var parts = selectedValue.split("/");
        if (parts.length === 3) {
            $(this).val(parts[0] + "/" + parts[1]);
        }
    }
});
