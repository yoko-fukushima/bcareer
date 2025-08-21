document.addEventListener('DOMContentLoaded', function () {
    const printButton = document.getElementById('general-print-button');

    if (printButton) {
        printButton.addEventListener('click', function (event) {
            const tabs = document.querySelectorAll('.g-bar-wrapp .tab');
            tabs.forEach(function (tab) {
                if (tab.classList.contains('is-active')) {
                    let stageValue = tab.getAttribute('alt').trim().replace(/[\r\n\t～]+/g, '').replace(/\s+/g, '').replace(/\D/g, '');

                    const baseUrl = printButton.getAttribute('data-url');
                    const separator = baseUrl.includes('?') ? '&' : '?';
                    const url = `${baseUrl}${separator}stageChoose=${encodeURIComponent(stageValue)}`;
                    printButton.href = url;
                }
            });
        });
    }
});