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
};

page.ShowStageNameModal = function (operation) {
    let url = 'ShowBasicSettingStageNameModal?';

    let SkillMapBasicSettingId = $('#SkillMapBasicSettingId').val();

    if (SkillMapBasicSettingId) {
        url += '&basicSettingId=' + SkillMapBasicSettingId;
    }

    if (operation == 'edit') {

        let StageNameId = $('#StageNameId').val();
        if (StageNameId) {
            url += '&StageNameId=' + StageNameId;
        }
    }

    $.ajax({
        url: url,
        type: 'GET',
        success: function (result) {
            let m = $('#modal');
            if (m) {
                m.remove();
            }
            var newDiv = $('<div>', { id: 'modal' });
            $('body').append(newDiv);

            $('#modal').html(result);
            $('#modal').modal('show');
        },
        error: function () {
            alert("Something went wrong");
        }
    });
}

$(function () {

    $("#add-line").click(function () {
        let index = $("table#data-table tbody tr").length;
        var maxLength = parseInt(index) + 1;
        let newRow = `
                <tr>
                    <td><input class="form-control ex-form-text colName-val" id="OtherSettingExpansions[` + index + `].ColumnName" name="OtherSettingExpansions[` + index + `].ColumnName" type="text" /></td>
                    <td><input class="form-control ex-form-text content-val" id="OtherSettingExpansions[` + index + `].Content" name="OtherSettingExpansions[` + index + `].Content" type="text" /></td>
                    <input id="OtherSettingExpansions_` + index + `__IsDeleted" name="OtherSettingExpansions[` + index + `].IsDeleted" type="hidden" value="False">
                    <td class="remove-row"><i class="fa fa-minus"></i></td>
                </tr>`;
        $("table#data-table tbody").append(newRow);
    });

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        page.setOperation("update");
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $('#delete-button').click(function (e) {
        e.preventDefault();
        page.setDelete();
        page.setOperation("delete");

        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    })

    $('#StageNameId').change(function () {
        let SkillMapBasicSettingId = $('#SkillMapBasicSettingId').val();
        let StageNameId = $('#StageNameId').val();

        if (!SkillMapBasicSettingId) {
            return;
        }

        let url = 'StageDetailSetting';
        if (SkillMapBasicSettingId) {
            url += '?SkillMapBasicSettingId=' + SkillMapBasicSettingId;

        }
        if (StageNameId) {
            url += '&stageNameId=' + StageNameId;
        }

        window.location.replace(url);
    });

    $(".stage-setting-detail").on("click", ".remove-row", function () {
        $(this).closest("tr").find('input[name*="IsDeleted"]').val('true')
        $(this).closest("tr").hide();
    });

    $('body').on('click', '#btn-regist-stage-name', function (e) {
        e.preventDefault();
        if (!$("#StageName").val().trim()) {
            $("#StageName-error").text("ステージ名称を入力してください。").show();
            return;
        }
        if ($("#StageName").val().length > 100) {
            $("#StageName-error").text("ステージ名称は100文字以内で入力してください。").show();
            return;
        }

        $('#modal-confirmation').css('z-index', '999');

        page.setSave();
        page.setOperation("save");

        const targetForm = $("#regist-stage-name");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $('body').on('click', '#btn-close', function (e) {
        e.preventDefault();
        let m = $('#modal');
        if (m) {
            m.remove();
        }
    })


    $('#add').click(function (e) {
        e.preventDefault();
        if ($('#SkillMapBasicSettingId').val()) {
            page.ShowStageNameModal('add');
        }
    });

    $('#edit').click(function (e) {
        e.preventDefault();

        if ($('#SkillMapBasicSettingId').val() && $('#StageNameId').val()) {
            page.ShowStageNameModal('edit');
        }
    });

    $('#SkillMapBasicSettingId').change(function () {
        let SkillMapBasicSettingId = $('#SkillMapBasicSettingId').val();

        if (SkillMapBasicSettingId == '') {
            let url = window.location.href.replace(/\?.*/, '');
            window.location.replace(url);
            return;
        }

        $('#add').prop('disabled', false);

        let url = 'GetStageNameDropdown';

        if (SkillMapBasicSettingId) {
            url += '?stageBasicSettingId=' + SkillMapBasicSettingId;
        }

        $.ajax({
            url: url,
            type: 'GET',
            dataType: 'json',
            success: function (result) {
                $('#StageNameId option').each(function (i, e) {
                    if ($(e).attr('value') == '') return;
                    $(e).remove();
                });

                $.each(result, function (i, e) {
                    $('#StageNameId').append('<option value="' + e.Value + '">' + e.Text + '</option>');
                });

                $('#StageNameId').trigger('change');
            },
            error: function () {
                console.log("Something went wrong");
            }
        });
    })

    new Sortable(document.querySelector('.t-stage-detail-setting table tbody'), {
        handle: '.icon-move',
        animation: 150
    });
})