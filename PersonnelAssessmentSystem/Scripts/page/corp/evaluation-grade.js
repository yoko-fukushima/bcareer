const page = {};

page.grades = ['c', 'b', 'aminus', 'a', 'aplus', 's', 'ss'];
page.gradeNames = ['C', 'B', 'A-', 'A', 'A+', 'S', 'SS'];
page.MAX_GUARD_VALUE = 101;

page.showDialog = function (message) {
    modalConfirmation.clear();
    modalConfirmation.disableButtonNG();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo(message);
    modalConfirmation.setAction(function () {
        modalConfirmation.hide();
    });
    modalConfirmation.show()
};

page.setChangeEvent = function (evaluation, grade) {
    let prevGrade = page.prevGrade(grade);
    let from = "#lower_" + evaluation + "_" + grade;
    $(from).change(function (event) {
        let message = page.invalidValue(evaluation, grade);
        if (message != '') {
            page.showDialog(message);
            $(from).val('');
            return;
        }
    });
};

page.invalidValue = function (evaluation, grade) {
    let currGradeElement = "#lower_" + evaluation + "_" + grade;
    let currGradeValue = parseFloat($(currGradeElement).val());
    let prevGradeValue = page.getPrevGradeValue(evaluation, grade);
    if (currGradeValue < prevGradeValue) {
        let nextValue = parseFloat(page.getPrevGradeValue(evaluation, grade));
        return page.getGradeName(grade) + "には" + nextValue + "をより大きい数字を入力してください。";;
    }

    let nextGradeValue = page.getNextGradeValue(evaluation, grade);
    if (currGradeValue > nextGradeValue) {
        let nextValue = parseFloat(page.getNextGradeValue(evaluation, grade));
        return page.getGradeName(grade) + "には" + nextValue + "より小さい数字を入力してください。";;
    }

    return '';
};

page.getPrevGradeValue = function (evaluation, grade) {
    let prevGrade = page.prevGrade(grade);
    let prevGradeElement = "#lower_" + evaluation + "_" + prevGrade;
    let prevGradeValue = (prevGrade === 'c') ? 0 : $(prevGradeElement).val();
    return parseFloat(prevGradeValue);
};

page.prevGrade = function (grade) {
    if (grade === 'c') { return '';}
    for (let i = 0; i < page.grades.length; i++) {
        if (page.grades[i] === grade) return page.grades[i - 1];
    }
    return '';
};

page.getNextGradeValue = function (evaluation, grade) {
    let nextGrade = page.nextGrade(grade);
    if (nextGrade == '') return page.MAX_GUARD_VALUE;
    let nextGradeElement = "#lower_" + evaluation + "_" + nextGrade;
    let nextGradeValue = $(nextGradeElement).val();
    return parseFloat(nextGradeValue);
};

page.nextGrade = function (grade) {
    if (grade === 'ss') { return ''; }
    for (let i = 0; i < page.grades.length; i++) {
        if (page.grades[i] === grade) return page.grades[i + 1];
    }
    return '';
};

page.getGradeName = function (grade) {
    if (grade === 'c') { return ''; }
    for (let i = 0; i < page.grades.length; i++) {
        if (page.grades[i] === grade) return page.gradeNames[i];
    }
    return '';
};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo('保存しますか？');
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

$(function () {
    for (let i = 1; i < page.grades.length; i++) {
        page.setChangeEvent("targetfirst", page.grades[i]);
        page.setChangeEvent("targetsecond", page.grades[i]);
        page.setChangeEvent("competency", page.grades[i]);
        page.setChangeEvent("corevalue", page.grades[i]);
        page.setChangeEvent("total", page.grades[i]);
    }

    $("#save-button").click(function (event) {
        event.preventDefault();
        page.setSave();
        const targetForm = $("#save-form");
        if (targetForm.valid()) {
            submitAction.targetForm = targetForm;
            modalConfirmation.show();
        }
    });

});