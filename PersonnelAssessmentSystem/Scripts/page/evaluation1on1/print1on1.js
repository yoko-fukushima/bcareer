document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("printButton").addEventListener("click", function () {

        let activeTable = document.querySelector("table[data-page]");
        let activePage = activeTable ? activeTable.getAttribute("data-page") : null;

        let activeDiv = document.querySelector("div[data-page]");
        let activeDivPage = activeDiv ? activeDiv.getAttribute("data-page") : null;

        let titlePrint = `${window.SheetMasterViewModel.Name} - ${window.SheetMasterViewModel.Position} <br><br> ${window.SheetMasterViewModel.DateStart}入社`

        if (activeDivPage === "dashboard") {
            printDivWithTables(activeDiv, titlePrint);
        }
        else if (activeDivPage === "sheet1on1") {
            printDivWithTables(activeDiv, titlePrint);
        }
        else if (activePage === "history") {
            printTableWithStyles(activeTable, titlePrint);
        }
        else if (activePage === "todo") {
            printTableWithStyles(activeTable, titlePrint);
        }
        window.location.reload();
    });
});

function printTableWithStyles(table, headerText) {
    let clonedTable = table.cloneNode(true);
    let newWindow = window.open("", "_blank");

    newWindow.document.write(getPrintStyles());

    document.querySelectorAll("link[rel='stylesheet'], style").forEach(style => {
        newWindow.document.write(style.outerHTML);
    });
    newWindow.document.write('</head><body>');
    newWindow.document.write(`<div class="print-header">${headerText.replace(/\n/g, "<br>")}</div>`);
    newWindow.document.write(clonedTable.outerHTML);
    newWindow.document.write('<div class="print-footer"></div>');
    newWindow.document.write('<script>window.print(); window.onafterprint = function() { window.close(); };<\/script>');
    newWindow.document.write('</body></html>');
    newWindow.document.close();
}

function printDivWithTables(divElement, headerText) {
    let clonedDiv = divElement.cloneNode(true);

    let sidebarContentDivs = clonedDiv.querySelectorAll('.sidebar-content-sheet1on1');
    sidebarContentDivs.forEach(div => {
        div.remove();
    });

    let buttonDivs = clonedDiv.querySelectorAll('div.button-container.actions');
    buttonDivs.forEach(div => {
        div.remove();
    });

    let buttonDisabled = clonedDiv.querySelectorAll('.custom-button');
    buttonDisabled.forEach(link => {
        link.setAttribute('disabled', 'disabled');
    });

    let textareaDisabled = clonedDiv.querySelectorAll('textarea');
    textareaDisabled.forEach(textarea => {
        textarea.setAttribute('disabled', 'disabled');
    });
   
    let newWindow = window.open("", "_blank");
    newWindow.document.write(getPrintStyles());

    document.querySelectorAll("link[rel='stylesheet'], style").forEach(style => {
        newWindow.document.write(style.outerHTML);
    });

    newWindow.document.write('</head><body>');
    newWindow.document.write(`<div class="print-header">${headerText.replace(/\n/g, "<br>")}</div>`);

    newWindow.document.write(clonedDiv.outerHTML);

    newWindow.document.write('<div class="print-footer"></div>');
    newWindow.document.write('<script>window.print(); window.onafterprint = function() { window.close(); };<\/script>');
    newWindow.document.write('</body></html>');

    newWindow.document.close();
}

function getPrintStyles() {
    return `
        <style>
            @media print {
            @page {
                margin: 10mm;
            }

            @page {
                @bottom-center {
                    content: counter(page) " / " counter(pages);
                    font-size: 12px;
                }

                @top-left {
                    content: "";
                }
            }
        }
            .print-header{
                padding-top: 25px;
                padding-bottom: 25px;
                text-align: center;
                font-size: 20px;
                white-space: pre-line;
            }
            .print-footer {
                text-align: center;
            }
        </style>
    `;
}
