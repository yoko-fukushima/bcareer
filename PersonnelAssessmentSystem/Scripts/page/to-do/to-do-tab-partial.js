page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("現在のステータスを保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
}

page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setOperation = function (value) {
    $('#operation').val(value);
};

$("#create-update").click(function (event) {
    event.preventDefault();

    $(".error-message").hide();

    let isValid = true;

    if (!$("#taskContent").val().trim()) {
        $("#contentError").text("実施内容の項目は空欄にできません。").show();
        isValid = false;
    }

    if (!$("#DueDate").val().trim()) {
        $("#dueDateError").text("実施期限の項目は空欄にできません。").show();
        isValid = false;
    }

    if (!isValid) return;
    var dateFrom = $("#EmployeeViewModel_DateFrom").val().toString("yyyy/MM");    
    $("input[name='DateFrom']").val(dateFrom);
    var dateTo = $("#EmployeeViewModel_DateTo").val().toString("yyyy/MM");   
    $("input[name='DateTo']").val(dateTo);


    $('#modal-confirmation').css('z-index', '999');
    page.setSave();

    const targetForm = $("#update-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#delete").click(function (event) {
    event.preventDefault();

    $(".error-message").hide();

    let isValid = true;

    if (!$("#taskContent").val().trim()) {
        $("#contentError").text("実施内容の項目は空欄にできません").show();
        isValid = false;
    }

    if (!$("#DueDate").val().trim()) {
        $("#dueDateError").text("実施期限の項目は空欄にできません。").show();
        isValid = false;
    }

    if (!isValid) return;

    $('#modal-confirmation').css('z-index', '999');
    page.setDelete();
    const targetForm = $("#delete-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#btn-close").click(function (event) {
    event.preventDefault();
    $(".error-message").hide(); 
    page.finishModal(event, 'screenLock');
});


function toggleDropdown(element) {
    var dropdownContent = element.nextElementSibling;
    dropdownContent.style.display = dropdownContent.style.display === 'block' ? 'none' : 'block';
}

