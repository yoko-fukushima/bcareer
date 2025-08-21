const page = {};

let S1 = document.querySelectorAll("#評価開始");
let S2 = document.querySelectorAll("#評価する");
let S3 = document.querySelectorAll("#評価確認");
let dropdown = document.querySelector('#Status');

$('#DropDownList').val('blank');
page.isAnyChecked = function () {
    const checks = $("#評価開始, #評価する, #評価確認");
    for (let i = 0; i < checks.length; i++) {
        if (checks[i].checked) {
            return true;
        }
    }
    return false;
};

page.setPDFExport = function () {
    modalConfirmation.clear();
    modalConfirmation.disableButtonOK();
    modalConfirmation.setTitleButtonNG("OK");
    modalConfirmation.setTitle("通知");
    modalConfirmation.setInfo("プリントアウトを行うには、少なくとも1つの項目にチェックを入れてください。");
}

$(function () {
    $("#select-all").change(function () {
        if (this.checked) {
            checkAll();
        } else {
            clearAll();
        }
    });
    $(document).on('change', '#評価開始, #評価する, #評価確認', function () {
        let allChecked = true;

        $("#評価開始").each(function () {
            if (!this.checked) allChecked = false;
        });

        $("#評価する").each(function () {
            if (!this.checked) allChecked = false;
        });

        $("#評価確認").each(function () {
            if (!this.checked) allChecked = false;
        });

        if (allChecked) {
            $("#select-all").prop("checked", true);
        } else {
            $("#select-all").prop("checked", false);
        }
    });
    $("#change-status-button").click(function (event) {
        let selectedValue = dropdown.value;
        if (selectedValue === "1") {
            $("#select-all").prop("checked", true);
            clearS2();
            clearS3();
            S1.forEach(function (item) {
                item.checked = true;
            });
        } else if (selectedValue === "2") {
            $("#select-all").prop("checked", true);
            clearS1();
            clearS3();
            S2.forEach(function (item) {
                item.checked = true;
            });
        } else if (selectedValue === "3") {
            $("#select-all").prop("checked", true);
            clearS1();
            clearS2();
            S3.forEach(function (item) {
                item.checked = true;
            });
        } else if (selectedValue === "4") {
            $("#select-all").prop("checked", true);
            checkAll();
        } else if (selectedValue === "") {
            $("#select-all").prop("checked", false);
            clearAll();
        }
    });
    // CSVエクスポート
    $("#pdf-export-button").click(function (event) {
        event.preventDefault();

        if (!page.isAnyChecked()) {
            page.setPDFExport();
            modalConfirmation.show();
            return;
        }

        exportCheckedRows();
    });
});


function checkAll() {
    S1.forEach(function (item) {
        item.checked = true;
    });
    S2.forEach(function (item) {
        item.checked = true;
    });
    S3.forEach(function (item) {
        item.checked = true;
    });
}
function clearAll() {
    S1.forEach(function (item) {
        item.checked = false;
    });
    S2.forEach(function (item) {
        item.checked = false;
    });
    S3.forEach(function (item) {
        item.checked = false;
    });
}
function clearS1() {
    S1.forEach(function (item) {
        item.checked = false;
    });
}
function clearS2() {
    S2.forEach(function (item) {
        item.checked = false;
    });
}
function clearS3() {
    S3.forEach(function (item) {
        item.checked = false;
    });
}

const exportCheckedRows = () => {
    const checkedRows = document.querySelectorAll("tbody input[type='checkbox']:checked");

    checkedRows.forEach((checkbox, index) => {
        let row = checkbox.closest("tr");
        let param = $(row).find('input[type=hidden]').val().replace("{", "").replace("}", "").replace(/\s+/g, "");
        let type = $("#Type").val();
        let url = "";
        if (type === "cmp") {
            url = "/Competency/CompetencySheetPrints?" + param;
        } else if (type === "tgt") {
            param = param.replace(/,/g, "&");
            url = "/Target/TargetSheetPrints?" + param;
        }
        window.open(url, "_blank");

    });
};
