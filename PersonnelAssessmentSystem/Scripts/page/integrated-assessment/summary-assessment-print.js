document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("printButton").addEventListener("click", function (event) {
        let element = document.querySelector("section.l-contents-wrapp");
        printDivWithTables(element);
    });
});

function printDivWithTables(element, headerText) {
    let clonedDiv = element.cloneNode(true);
    let button = clonedDiv.querySelectorAll('.btn-solid');
    button.forEach(div => {
        div.remove();
    });
    let newWindow = window.open("", "_blank");

    newWindow.document.write(getPrintStyles());

    document.querySelectorAll("link[rel='stylesheet'], style").forEach(style => {
        newWindow.document.write(style.outerHTML);
    });

    newWindow.document.write('</head><body>');
    newWindow.document.write(clonedDiv.outerHTML);

    newWindow.document.write('<div class="print-footer"></div>');
    newWindow.document.write(`
        <script>
            window.onload = function() {
                let originalCanvases = document.querySelectorAll("canvas");
                let clonedCanvases = window.opener.document.querySelectorAll("canvas");

                originalCanvases.forEach((canvas, index) => {
                    let clonedCanvas = clonedCanvases[index];
                    if (clonedCanvas) {
                        let ctx = canvas.getContext("2d");
                        canvas.width = clonedCanvas.width;
                        canvas.height = clonedCanvas.height;
                        ctx.drawImage(clonedCanvas, 0, 0);
                    }
                });

                window.print();
                window.onafterprint = function() { window.close(); };
            };
        <\/script>
    `);
    newWindow.document.write('</body></html>');

    newWindow.document.close();
}

function getPrintStyles() {
    return `
        <style>
            @media print {
            @page {
                margin: 10mm 5mm;
                size: A3 landscape;
                @bottom-center {
                    content: counter(page) " / " counter(pages);
                    font-size: 12px;
                }

                @top-left {
                    content: "";
                }
            }
            canvas { max-width: 100%; }
        }
            .print-footer {
                text-align: center;
            }
        </style>
    `;
}
