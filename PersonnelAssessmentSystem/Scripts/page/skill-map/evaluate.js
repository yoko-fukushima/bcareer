const page = {};
const maxHeightStage = 200; //px
let preRatioSum = 0;

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setSubmitModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("提出しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setRemandModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("差し戻しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setPublicModal = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("評価公開しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.GetEvaluateInfo = function () {
    let employeeId = $('#EmployeeId').val();
    let careerPathId = $('#CareerPathId').val();
    let skillMapId = $('#SkillMapId').val();
    let self = $('input[type="hidden"][name="_self"]').val();
    let type = $('input[type="hidden"][name="_type"]').val();

    if (employeeId == '' || careerPathId == '' || skillMapId == '') {
        $('.show-skill-map').hide();
        $('.table-levels-kill-map').hide();
        $('.table-overall-avaragescore').hide();
        $('.overall-avarage-score').hide();
        $('.l-buttons-wrapp').hide();
        return;
    }

    let targetURL = "?self=" + self + "&type=" + type;
    if (employeeId) {
        targetURL += "&userSEQ=" + employeeId
    }
    if (careerPathId) {
        targetURL += "&careerPathId=" + careerPathId
    }
    if (skillMapId) {
        targetURL += "&skillMapId=" + skillMapId
    }

    if (targetURL !== "") {
        window.location.href = targetURL;
    }
}

page.finishModal = function (e, id_name, operation) {
    let md;

    if (e == null) {
        md = document.getElementById(id_name);
    }
    if (e.target == e.currentTarget) {
        //クリックした要素とイベントを設定した要素が一致している場合
        md = document.getElementById(id_name);
    };

    if (!md) return;

    let id = $(md).find('tbody tr.selected input[type="hidden"]').val();
    if (!id || operation == 'close') {
        page.closeModal(id_name);
        return;
    }
    let title = $(md).find('.viewModalHeadTitle').text();

    if (title == '社員検索') {
        $('#EmployeeId').val(id);
        $('#EmployeeId').trigger('change');
    } else if (title == 'スキルマップ検索') {
        $('#SkillMapId').val(id);
        $('#SkillMapId').trigger('change');
    }

    page.closeModal(id_name);
}

page.closeModal = function (id_name) {
    let md = $('#' + id_name).parent();
    md.css('display', 'none');
    return;
}

page.ClearCareerPathDropdown = function () {
    $('#CareerPathId option').each(function (i, e) {
        if ($(e).attr('value') == '') return;
        $(e).remove();
    });
}
page.ClearSkillMapDropdown = function () {
    $('#SkillMapId option').each(function (i, e) {
        if ($(e).attr('value') == '') return;
        $(e).remove();
    });
}

page.SetCareerPathDropdown = function () {
    let employeeId = $('#EmployeeId').val();
    if (employeeId == '') {
        page.ClearCareerPathDropdown();
        page.ClearSkillMapDropdown();

        return;
    }

    $.ajax({
        url: 'GetCarrerPathDropdown?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val() + '&EmployeeId=' + employeeId,
        type: 'GET',
        dataType: 'json',
        success: function (result) {
            page.ClearCareerPathDropdown();
            page.ClearSkillMapDropdown();

            $.each(result, function (i, e) {
                $('#CareerPathId').append('<option value="' + e.Value + '">' + e.Text + '</option>');
            });
        },
        error: function () {
            console.log("Something went wrong");
        }
    });
}

page.SetSkillMapDropdown = function () {
    let employeeId = $('#EmployeeId').val();
    let careerPathId = $('#CareerPathId').val();
    if (careerPathId == '') {
        page.ClearSkillMapDropdown();
        return;
    }

    let url = 'GetSkillMapDropdown?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val();
    if (employeeId) {
        url += '&EmployeeId=' + employeeId;
    }
    if (careerPathId) {
        url += '&careerPathId=' + careerPathId;
    }

    $.ajax({
        url: url,
        type: 'GET',
        dataType: 'json',
        success: function (result) {
            page.ClearSkillMapDropdown();
            $.each(result, function (i, e) {
                $('#SkillMapId').append('<option value="' + e.Value + '">' + e.Text + '</option>');
            });
        },
        error: function () {
            console.log("Something went wrong");
        }
    });
}

$('input.check').on('click', function (e) {
    e.stopPropagation();
})

$('tr td.check').on('click', function () {
    $(this).find(':checkbox').prop('checked', (i, checked) => !checked);
});

$("#save-button").click(function (event) {
    event.preventDefault();
    page.setSave();
    $('#operation').val('temp-save');
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#submit-button").click(function (event) {
    event.preventDefault();
    page.setSubmitModal();
    $('#operation').val('submit');
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#return-button").click(function (event) {
    event.preventDefault();
    page.setRemandModal();
    $('#operation').val('remand');
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#public-button").click(function (event) {
    event.preventDefault();
    page.setPublicModal();
    $('#operation').val('public');
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$('.red-line').get().reverse().forEach(function (e, i) {
    let ratio = $(e).attr('data-ratio');
    $(e).css('height', maxHeightStage * (ratio - preRatioSum));
    preRatioSum = ratio;
});

$('#EmployeeId').change(function () {
    page.SetCareerPathDropdown();
    page.GetEvaluateInfo();
});

$('#CareerPathId').change(function () {
    page.SetSkillMapDropdown();
    page.GetEvaluateInfo();
});

$('#SkillMapId').change(function () {
    page.GetEvaluateInfo();
});

$('.red-table .ex-form-drop-down-list').change(function () {
    let td = $(this).closest('td')
    const index = $(td).attr('data-evaluate-index');
    const gradeElements = $('.red-table td[data-evaluate-index="' + index + '"]')
    const finalGradeSelector = $('.red-table th.average-score[data-evaluate-index="' + index + '"]')

    if (gradeElements.length === 0) {
        return;
    }

    const grades = [];
    for (let gradeElement of gradeElements) {
        const v = $(gradeElement).find('select').val();
        grades.push(v);
    };

    const sum = grades.reduce((acc, current) => acc * 1 + current * 1, 0);
    const average = sum / grades.length;

    $(finalGradeSelector).text(average.toFixed(2));
});

$('#btnSort').click(function (e) {
    e.preventDefault();
    let isAsc = $(this).attr('data-sort') === '昇順';

    let url = window.location.href;
    if (url.includes('sort')) {
        url = url.replace(/&sort=(asc|desc)/g, '');
    }
    url += '&sort=' + (isAsc ? 'desc' : 'asc');

    window.location.href = url;
});

$('#btn-filter').click(function () {
    $('.hidden-filter').toggle();
})

$('.filter-box-search .fa-search').click(function () {
    let filter = $('#SkillMapEvaluationInfo_FilterCondition').val();
    let url = window.location.href;
    if (url.includes('filter')) {
        url = url.replace(/&filter=.*/g, '');
    }
    url += '&filter=' + filter;

    window.location.href = url;
});

$('#next-evaluated').click(function (e) {
    e.preventDefault();

    let value = $($('#EmployeeId  option:selected').next()).val();
    if (!value) return;
    let url = 'NextEvaluate?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val() + '&userSEQ=' + value;
    window.location.href = url;
});
$('#next-evaluator').click(function (e) {
    e.preventDefault();

    let value = $($('#EmployeeId  option:selected').next()).val();
    if (!value) return;
    let url = 'NextEvaluate?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val() + '&userSEQ=' + value;
    window.location.href = url;
});
$('#next-skillmap').click(function (e) {
    e.preventDefault();

    let carrerPathId = $('#CareerPathId').val();
    let skillmapId = $($('#SkillMapId  option:selected').next()).val();

    if (!skillmapId) {
        carrerPathId = $($('#CareerPathId  option:selected').next()).val();
        if (!carrerPathId) return;

        let url = 'NextEvaluate?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val() + '&userSEQ=' + $('#EmployeeId').val() + '&careerPathId=' + carrerPathId;
        window.location.href = url;
        return;
    }

    let url = 'NextEvaluate?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val() + '&userSEQ=' + $('#EmployeeId').val() + '&careerPathId=' + carrerPathId + '&SkillMapId=' + skillmapId;
    window.location.href = url;
});

$('#search-skillmap-button').click(function (e) {
    e.preventDefault();

    let url = 'ShowSkillMapModal?self=' + $('input[name="_self"]').val() + '&type=' + $('input[name="_type"]').val();
    let employeeId = $('#EmployeeId').val();
    if (employeeId) {
        url += '&userSEQ=' + employeeId;
    }
    let careerPathId = $('#CareerPathId').val();
    if (careerPathId) {
        url += '&careerPathId=' + careerPathId;
    }

    $.ajax({
        url: url,
        type: 'GET',
        success: function (result) {
            let m = $('#skill-map-modal');
            if (m) {
                m.remove();
            }
            let newDiv = $('<div>', { id: 'skill-map-modal' });
            $('body').append(newDiv);

            $('#skill-map-modal').html(result);
            $('#skill-map-modal').modal('show');
        },
        error: function () {
            alert("Something went wrong");
        }
    });
});
$(document).on('keydown', function (event) {
    if (event.key === 'Enter') {
        event.preventDefault();
        $('.fa-search').click();
    }
});