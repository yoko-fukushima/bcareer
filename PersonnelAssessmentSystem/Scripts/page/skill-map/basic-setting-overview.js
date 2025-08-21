const page = {};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};
page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setOperation = function (value) {
    $('#operation').val(value);
}

page.finishModal = function (e, id_name) {
    if (e == null) {
        let md = document.getElementById("overviewModal");
        md.style.display = "none";
        return;
    }
    if (e.target == e.currentTarget) {
        //クリックした要素とイベントを設定した要素が一致している場合
        let md = document.getElementById("overviewModal");
        md.style.display = "none";
    };
}

$(function () {
    $('#add').click(function () {
        $('input[id="Id"]').val('');
        $('#Name').val('');

        let md = document.getElementById("overviewModal");
        md.style.display = "block";
    });

    $('#edit').click(function () {      

        let val = $("#overview-setting-dropdown option:selected").val();
        let text = $("#overview-setting-dropdown option:selected").text();
        if (val == '') {
            return;
        }

        $('input[id="Id"]').val(val);
        $('#Name').val(text);

        let md = document.getElementById("overviewModal");
        md.style.display = "block";
    });

    $('#overview-setting-dropdown').change(function () {
        let val = $('#overview-setting-dropdown').val();
        let param = val == '' ? '' : '?id=' + val;
        window.location.replace("/SettingSkillMap/BasicSettingOverview" + param);
    })

    $("#btn-regist-basic-overview").click(function (event) {
        event.preventDefault();
        if (!$("#Name").val().trim()) {
            $("#overview-error").text("概要セットの名前を入力します。").show();
            return;
        }else {
            $("#overview-error").hide();
        }

        if ($("#Name").val().length > 100) {
            $("#overview-error").text("俯瞰表名は100文字以内で入力してください。").show();
            return;
        }

        $('#modal-confirmation').css('z-index', '999');
        page.setSave();
        const targetForm = $("#regist-basic-overview");
        if (targetForm.valid()) {
            page.setOperation("popup");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#delete-button").click(function (event) {
        event.preventDefault();

        let dropdownValue = $("#overview-setting-dropdown option:selected").val();
        if (dropdownValue == '') {
            $('.form-item_validation').empty();
            let errMsg = "俯瞰表名は必須です。";
            $('.form-item_validation').append('<span class="field-validation-error form-validation ">' + errMsg + '</span>')
            return;
        }

        page.setDelete();
        const targetForm = $("#delete-form");
        if (targetForm.valid()) {
            $('input[name="id"]').val(dropdownValue)
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#save-button").click(function (event) {
        event.preventDefault();

        let dropdownValue = $("#overview-setting-dropdown option:selected").val();
        if (dropdownValue == '') {
            $('.form-item_validation').empty();
            let errMsg = "俯瞰表名は必須です。";
            $('.form-item_validation').append('<span class="field-validation-error form-validation ">' + errMsg + '</span>')
            return;
        }

        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            page.setOperation("mainpage");
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    
    new Sortable(document.querySelector('#setting-sort-table tbody'), {
        handle: '.drag-handle',
        animation: 150,
        onEnd: function () {
            const rows = document.querySelectorAll('#setting-sort-table tbody tr');
            rows.forEach((row, index) => {
                const orderInput = row.querySelector(`input[type="hidden"][name^="並べ替え["][name$=".Order"]`);
                if (orderInput) {
                    orderInput.value = index + 1;
                }
            });
        }
    });

    new Sortable(document.querySelector('#stage-list-table tbody'), {
        handle: '.drag-handle',
        animation: 150,
        onEnd: function () {
            const rowsStage = document.querySelectorAll('#stage-list-table tbody tr');
            rowsStage.forEach((rowStage, indexStage) => {
                const orderInputStage = rowStage.querySelector(`input[type="hidden"][name^="ステージ一覧["][name$=".DetailOrder"]`);
                if (orderInputStage) {
                    orderInputStage.value = indexStage + 1;
                }
            });
        }
    });
    
    const $selectAllCheckbox = $("#select-all-checkbox");
    const $rowCheckboxes = $(".row-checkbox");
    
    if ($rowCheckboxes.length > 0 && $(".row-checkbox:checked").length === $rowCheckboxes.length) {
        $selectAllCheckbox.prop("checked", true);
    }
    
    $selectAllCheckbox.on("click", function () {
        $rowCheckboxes.prop("checked", this.checked);
    });
    
    $rowCheckboxes.on("click", function () {
        $selectAllCheckbox.prop("checked", $(".row-checkbox:checked").length === $rowCheckboxes.length);
    });
});