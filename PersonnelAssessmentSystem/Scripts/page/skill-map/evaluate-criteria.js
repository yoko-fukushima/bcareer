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
page.finishModal = function (e, id_name) {
    if (e == null) {
        let md = document.getElementById("regist");
        md.style.display = "none";
        return;
    }
    if (e.target == e.currentTarget) {
        //クリックした要素とイベントを設定した要素が一致している場合
        let md = document.getElementById("regist");
        md.style.display = "none";
    };
}

page.validate = function () {
    return $('#CriteriaId').val() == '';
}

$(function () {
    if ($('#CriteriaId').val() == '') {
        $('#add-line').hide();
    }

    $("#add-line").click(function () {
        let index = $("table.evaluation-criteria tbody tr").length;
        let newRow = `
                <tr>
                    <td class="drag-handle"><i class="fa fa-ellipsis-v"></i></td>
                    <td><input class="form-control ex-form-text" id="EvaluationCriterias_`+ index + `__Level" name="EvaluationCriterias[` + index + `].Level" type="text" /></td>
                    <td><input class="form-control ex-form-text" id="EvaluationCriterias_`+ index + `__Content" name="EvaluationCriterias[` + index + `].Content" type="text" /></td>
                    <td><input class="form-control ex-form-text" id="EvaluationCriterias_`+ index + `__Score" name="EvaluationCriterias[` + index + `].Score" type="text" /></td>
                    <input id="EvaluationCriterias_`+ index + `__IsDeleted" name="EvaluationCriterias[` + index + `].IsDeleted" type="hidden" value="False">
                    <input id="EvaluationCriterias_`+ index + `__Order" name="EvaluationCriterias[` + index + `].Order" type="hidden" value="999">
                    <td class="remove-row"><i class="fa fa-minus"></i></td>
                </tr>`;
        $("table.evaluation-criteria tbody").append(newRow);
    });

    $("table.evaluation-criteria").on("click", ".remove-row", function () {
        $(this).closest("tr").find('input[name*="IsDeleted"]').val('true')
        $(this).closest("tr").hide();
    });

    new Sortable(document.querySelector('table.evaluation-criteria tbody'), {
        handle: '.drag-handle',
        animation: 150,
        onEnd: function () {
            const rows = document.querySelectorAll('.evaluation-criteria tbody tr');
            rows.forEach((row, index) => {
                const orderInput = row.querySelector(`input[type="hidden"][name*="Order"]`);
                if (orderInput) {
                    orderInput.value = index + 1;
                }
            });
        }
    });

    $("#save-button").click(function (event) {
        event.preventDefault();

        if (page.validate()) {
            $('.evaluation-criteria-dropdown .form-item_validation').empty();
            let errMsg = "評価基準セット名を選択してください。";
            $('.evaluation-criteria-dropdown .form-item_validation').append('<span class="field-validation-error form-validation ">' + errMsg + '</span>')
            return;
        }

        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
    $("#btn-regist-criteria").click(function (event) {
        event.preventDefault();
        if (!$("#CriteriaName").val().trim()) {
            $("#criteriaName-error").text("評価基準セット名を入力してください。").show();
            return;
        }

        $('#modal-confirmation').css('z-index', '999');
        page.setSave();
        const targetForm = $("#regist-criteria");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#delete-button").click(function (event) {
        event.preventDefault();

        if (page.validate()) {
            $('.evaluation-criteria-dropdown .form-item_validation').empty();
            let errMsg = "評価基準セット名を選択してください。";
            $('.evaluation-criteria-dropdown .form-item_validation').append('<span class="field-validation-error form-validation ">' + errMsg + '</span>')
            return;
        }

        page.setDelete();
        const targetForm = $("#delete-form");
        if (targetForm.valid()) {
            $('input[name="id"]').val($('#CriteriaId').val())
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $('#add').click(function () {
        $('input[id="CriteriaId"]').val('');
        $('#CriteriaName').val('');

        let md = document.getElementById("regist");
        md.style.display = "block";
    });

    $('#edit').click(function () {
        let val = $('#CriteriaId').val();
        let text = $("#CriteriaId option:selected").text();
        if (val == '') {
            return;
        }

        $('input[id="CriteriaId"]').val(val);
        $('#CriteriaName').val(text);

        let md = document.getElementById("regist");
        md.style.display = "block";
    });

    $('#CriteriaId').change(function () {
        let val = $('#CriteriaId').val();
        let param = val == '' ? '' : '?id=' + val;
        window.location.replace("/SettingSkillMap/EvaluationCriteria" + param);
    });
});