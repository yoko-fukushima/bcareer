const page = {};
page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setDeleteModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか。");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(document).ready(function () {
    $("#add-line").click(function () {
        let index = $("table.t-question-criteria tbody tr").length;
        var maxLength = parseInt(index) + 1;
        let newRow = `
                <tr>
                   <td class="icon-move"> <i class="fa fa-ellipsis-v" aria-hidden="false"></i> </td>
                    <td class="value-no"><input type="hidden" id="id-val-@question.No" value="`+ maxLength + `" name="SettingSheetQuestionViewModel[` + index + `].No" />` + maxLength + `</td>
                 <input type="hidden" class="setting-sheet-No" id="SettingSheetQuestionViewModel_`+ index + `__No" value="` + maxLength + `" name="SettingSheetQuestionViewModel[` + index + `].No" />
                    <td><input class="form-control ex-form-text question-val" id="Question`+ index + `__Content" name="SettingSheetQuestionViewModel[` + index + `].質問内容" type="text" /></td>
                    <td class="remove-row"><i class="fa fa-minus"></i></td>
                </tr>`;
        $("table.t-question-criteria tbody").append(newRow);
    });

    //$("table.t-question-criteria").on("click", ".remove-row", function () {
    //    $(this).closest("tr").remove();
    //});
    new Sortable(document.querySelector('table.t-question-criteria tbody'), {
        handle: '.icon-move',
        animation: 150
    });

    $(".remove-row").click(function () {
        let row = $(this).closest("tr");
        let value = row.find(".setting-sheet-id").val();
        let questionId = $('#questionId');
        questionId.val(value);
        event.preventDefault();
        page.setDeleteModal();
        const targetForm = $("#delete-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#registration-btn").click(function (event) {
        event.preventDefault();
        var newNo = 0;
        $("#data-table tbody tr").each(function (index) {
            newNo += 1;
            $(this).find(".setting-sheet-No").val(newNo);
            $(this).find(".no-val").text(newNo);
            $(this).find(".value-no").text(newNo);
        });
        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });
});