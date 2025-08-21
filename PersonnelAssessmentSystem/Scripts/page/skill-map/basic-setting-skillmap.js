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

$(document).ready(function () {
    $('.EvaDropDown').change(function () {
        var selectedEvaluationCriteria = $(this).val();
        if (!selectedEvaluationCriteria) {
            let m = $('.skill-map-basic-table');
            if (m) {
                m.remove();
            }
            return;
        }

        $.ajax({
            url: "/SettingSkillMap/GetEvaluationCriteriaDetails",
            data: { selectedEvaluationCriteria: selectedEvaluationCriteria },
            success: function (result) {
                let m = $('.skill-map-basic-table');
                if (m) {
                    m.remove();
                }
                let newDiv = $('<div>', { class: 'skill-map-basic-table' });
                $('div .skill-map-basic-table-box').append(newDiv);
                $('.skill-map-basic-table').html(result);
            },
            error: function () {
                alert('Something went wrong');
            }
        });
    });

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#main-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $("#delete-button").click(function (event) {
        event.preventDefault();
        page.setDelete();
        const targetForm = $("#Delete-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

    $('.EvaDropDown').trigger('change');
});
