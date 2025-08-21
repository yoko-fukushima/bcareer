const page = {};

page.setImplement = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setNotImplement = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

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
        let md = document.getElementById("create-task-modal");
        md.style.display = "none";
        return;
    }
    if (e.target == e.currentTarget) {
        //クリックした要素とイベントを設定した要素が一致している場合
        let md = document.getElementById("create-task-modal");
        md.style.display = "none";
    };
}

page.checkAll = function () {
    $(".evaluator-check").each(function () {
        this.checked = true;
    });
    statusButtons();
};

page.clearAll = function () {
    $(".evaluator-check").each(function () {
        this.checked = false;
    });
    statusButtons();
};

function statusButtons() {
    let anyChecked = $(".evaluator-check:checked").length > 0;

    if (anyChecked) {
        $('#implement-button').prop('disabled', false);
        $('#notImplement-button').prop('disabled', false);
        $('#delete-button').prop('disabled', false);
    } else {
        $('#implement-button').prop('disabled', true);
        $('#notImplement-button').prop('disabled', true);
        $('#delete-button').prop('disabled', true);
    }
}

$(document).ready(function () {
    $('#select-all').change(function () {
        if (this.checked) {
            page.checkAll();
        } else {
            page.clearAll();
        }
        statusButtons();
    });

    $(".evaluator-check").change(function () {
        let allChecked = $(".evaluator-check").length === $(".evaluator-check:checked").length;
        $('#select-all').prop('checked', allChecked);
        statusButtons();
    });
    statusButtons();
});

page.setOperationToDo = function (value) {
    $('#operation_to_do').val(value);
};


$("#implement-button").click(function (event) {
    event.preventDefault();
    page.setImplement();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperationToDo("implement");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#notImplement-button").click(function (event) {
    event.preventDefault();
    page.setNotImplement();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperationToDo("notImplement");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$(".btn-delete").click(function (event) {
    event.preventDefault();
    let row = $(this).closest("tr");
    let taskId = row.find("input[class='todo-id']").val();
    $("input[name='Id']").val(taskId);
    var dateFrom = $("#EmployeeViewModel_DateFrom").val();
    $("input[name='DateFrom']").val(dateFrom);
    var dateTo = $("#EmployeeViewModel_DateTo").val();
    $("input[name='DateTo']").val(dateTo);
    page.setDelete();
    const targetForm = $("#delete-table-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$("#delete-button").click(function (event) {
    event.preventDefault();
    page.setDelete();
    const targetForm = $("#main-form");
    if (targetForm.valid()) {
        page.setOperationToDo("delete");
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

$(".evaluator-check").click(function (e) {
    e.stopPropagation();
})

$(document).ready(function () {
    $(".fas.fa-ellipsis-v").click(function (event) {
        event.stopPropagation();

        $(".dropdown-content").not($(this).next()).removeClass("show");

        $(this).next(".dropdown-content").toggleClass("show");
    });

    $(document).click(function () {
        $(".dropdown-content").removeClass("show");
    });
});

function submitFilter(operation) {
    $('input[name="TaskManagement.FilterByDueDate"]').val($('#TaskManagement_FilterByDueDate').val());
    $('input[name="TaskManagement.FilterByStatus"]').val($('#FilterByStatus').val());
    $('input[name="TaskManagement.FilterByContent"]').val($('#TaskManagement_FilterByContent').val());

    document.getElementById("search-form").submit();
}

$("#filter-status").click(function () {
    submitFilter();
});

$("#filter-duedate").click(function () {
    submitFilter();
});

$("#filter-content").click(function () {
    submitFilter();
});

document.addEventListener("DOMContentLoaded", function () {
    function setupToggle(filterIconId, filterHiddenId) {
        const icon = document.getElementById(filterIconId);
        const filter = document.getElementById(filterHiddenId);

        filter.style.display = "none";

        icon.addEventListener("click", function () {
            if (filter.style.display === "none" || filter.style.display === "") {
                filter.style.display = "flex";
            } else {
                filter.style.display = "none";
            }
        });

    }

    document.getElementById("show-create-task-modal").addEventListener("click", function (e) {
        e.preventDefault();
        let formContainer = document.getElementById("create-task-modal");
        if (formContainer.style.display === "none" || formContainer.style.display === "") {
            formContainer.style.display = "block";
        } else {
            formContainer.style.display = "none";
        }

        $("textarea[name='Content']").val('')
        $("input[name='DueDate']").val('')
        $("input[name='Id']").val('');   
        document.getElementById("delete").disabled = true;
    });   
    setupToggle("filterIconStatus", "filterHiddenStatus");
    setupToggle("filterIconDueDate", "filterHiddenDueDate");
    setupToggle("filterIconContent", "filterHiddenContent");
});

$(".show-edit-task-modal").click(function (e) {
    e.preventDefault();
    let formContainer = document.getElementById("create-task-modal");
    if (formContainer.style.display === "none" || formContainer.style.display === "") {
        formContainer.style.display = "block";
    } else {
        formContainer.style.display = "none";
    }
    let row = $(this).closest("tr");
    let taskContent = row.find(".todo-content").text().trim();
    let taskDueDate = row.find(".todo-duedate").text().trim();
    let taskId = row.find(".todo-id").val();
    let formattedDate = taskDueDate.substring(0, 10).replace(/\//g, "-");
    $("textarea[name='Content']").val(taskContent)
    $("input[name='DueDate']").val(formattedDate)
    $("input[name='Id']").val(taskId);
    document.getElementById("delete").disabled = false;
});