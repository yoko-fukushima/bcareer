var preWidth = 0;

$('body').on('click', '.viewModal tbody tr', function (e) {
    $(e.currentTarget).siblings('tr:has(td)').each(function (i, el) {
        el.classList.remove('selected')
    });
    e.currentTarget.classList.add('selected');
});

$(document).ready(function () {
    $(".search-employee-btn").click(function (e) {
        e.preventDefault();
        let formModal = document.getElementById("employee-modal");
        if (formModal.style.display === "none" || formModal.style.display === "") {
            formModal.style.display = "block";
        } else {
            formModal.style.display = "none";
        }
    });

    let firstRowHeight = $(".red-table tr:first-child th:nth-child(5)").outerHeight(true);
    $("thead tr:nth-child(2) th").css("top", firstRowHeight + "px");

    getWidth = function (columnIndex) {
        if (columnIndex == 1) return 0;

        let result = 0;
        $('.red-table tr th').each(function (i, e) {
            let index = $(e).attr('data-column-index');
            if (!index) return;
            if (index == 1) return;

            result += $($(".header-table-evaluation-skillmap")[index - 2]).outerWidth();
            if (index == columnIndex) return false;
        })

        return result;
    }

    $('.red-table tr > *').each(function (i, e) {
        let width = 0;
        let columnIndex = $(e).attr('data-column-index');
        if (!columnIndex) return;

        width = getWidth(columnIndex);

        $(e).css({
            'left': width + "px",
            'position': "sticky"
        });
    });
})