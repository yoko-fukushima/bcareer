const page = {};
page.setDelete = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("削除しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};

page.setSave = function () {
    modalConfirmation.clear();
    modalConfirmation.setTitle("確認");
    modalConfirmation.setInfo("保存しますか？");
    modalConfirmation.setAction(submitAction.confirmeAndSubmitAction);
};



$('#FileCSV').change(function () {
    let fileInput = document.getElementById('FileCSV');
    let hiddenFileInput = document.getElementById('hiddenFile');

    hiddenFileInput.files = fileInput.files;
    hiddenFileInput.form.submit();
});

$(document).ready(function () {
    function submitFormData() {
        let url = getControllerAndActionUrl();
        let formData = $('#main-form').serialize();
        $.ajax({
            url: url,
            type: 'POST',
            data: formData,
            success: function (result) {

                let m = $('#modal');
                if (m) {
                    m.remove();
                }

                if (result == '') {
                    window.location.reload();
                    return;
                }

                let newDiv = $('<div>', { id: 'modal' });
                $('body').append(newDiv);
                $('#modal').html(result);
                if ($('input[type="hidden"][name$="Id"]').val() != 0) {
                    $('#CurrentMajor').prop('disabled', true)
                    $('#CurrentMiddle').prop('disabled', true)
                    $('#CurrentSmall').prop('disabled', true)
                }
                $('#modal').modal('show');
                modalConfirmation.hide();
            },
            error: function (errMsg) {
                modalConfirmation.hide();
                $("#setting-skillmap-detail-error").text(errMsg.responseJSON).show();
            }
        });
    }

    function getControllerAndActionUrl() {
        let formData = $('#main-form');
        let actionUrl = formData.attr('action');
        let urlParts = actionUrl.split('/');
        let controller = urlParts[urlParts.length - 2];
        let action = urlParts[urlParts.length - 1].split('?')[0];
        let url = '/' + controller + '/' + action;
        return url;
    }
    $('body').on('click', '#btn-update-return', function (event) {
        event.preventDefault();
        page.setSave();
        let url = getControllerAndActionUrl();
        if (!validationDropdown(url)) {
            return;
        }

        if (!$(".setting-skillmap-detail-name").val().trim()) {
            $("#setting-skillmap-detail-error").text("カテゴリ名を入力してください。").show();
            return;
        }

        let category = getCategory()
        if (["大分類", "中分類", "小分類"].includes(category) && $(".setting-skillmap-detail-name").val().length > 100) {
            $("#setting-skillmap-detail-error").text(category + "は100文字以内で入力してください。").show();
            return;
        }

        if ($(".setting-skillmap-detail-name").val().length > 800) {
            $("#setting-skillmap-detail-error").text(category + "は800文字以内で入力してください。").show();
            return;
        }

        $('#operation').val('return');
        modalConfirmation.setAction(submitFormData)

        modalConfirmation.show();
    });

    getCategory = function () {
        let result = '';
        $(".setting-skillmap-detail-name").parents().each(function (i, e) {
            result = $(e).find('div.viewModalHead label').text()
        });

        return result.replace('登録', '').replace('画面', '');
    }

    $('body').on('click', '#btn-update-continue', function (event) {
        event.preventDefault();
        page.setSave();
        let url = getControllerAndActionUrl();
        if (!validationDropdown(url)) {
            return;
        }

        if (!$(".setting-skillmap-detail-name").val().trim()) {
            $("#setting-skillmap-detail-error").text("カテゴリ名を入力してください。").show();
            return;
        }
        $('#operation').val('continue');
        modalConfirmation.setAction(submitFormData)

        modalConfirmation.show();
    });

    $('body').on('click', '#btn-update-continue-subcategory', function (event) {
        event.preventDefault();
        page.setSave();
        let url = getControllerAndActionUrl();
        if (!validationDropdown(url)) {
            return;
        }

        if (!$(".setting-skillmap-detail-name").val().trim()) {
            $("#setting-skillmap-detail-error").text("カテゴリ名を入力してください。").show();
            return;
        }
        $('#operation').val('subcategory');
        modalConfirmation.setAction(submitFormData)

        modalConfirmation.show();
    });

    function validationDropdown(action) {
        let majorId = $('#CurrentMajor').val()
        let middleId = $('#CurrentMiddle').val()
        let skillId = $('#CurrentSmall').val()
        if (action.indexOf("UpdateSkillMapMiddleDetail") !== -1) {
            if (!majorId) {
                $("#major-skillmap-detail-error").text("大分類カテゴリーを選択してください").show();
                return false;
            } else if (!$(".setting-skillmap-detail-name").val().trim()) {
                $("#setting-skillmap-detail-error").text("中分類を入力してください").show();
                $("#major-skillmap-detail-error").hide();
                return false;
            }
        } else if (action.indexOf("UpdateSkillMapSmallDetail") !== -1) {
            if (!majorId) {
                $("#major-skillmap-detail-error").text("大分類カテゴリーを選択してください").show();
                return false
            } else if (!middleId) {
                $("#middle-skillmap-detail-error").text("中分類カテゴリーを選択してください").show();
                $("#major-skillmap-detail-error").hide();
                return false
            } else if (!$(".setting-skillmap-detail-name").val().trim()) {
                $("#setting-skillmap-detail-error").text("小分類を入力してください").show();
                $("#major-skillmap-detail-error").hide();
                $("#middle-skillmap-detail-error").hide();
                return false;
            }
        } else if (action.indexOf("UpdateSkillMapSkillDetail") !== -1) {
            if (!majorId) {
                $("#major-skillmap-detail-error").text("大分類カテゴリーを選択してください").show();
                return false
            } else if (!middleId) {
                $("#middle-skillmap-detail-error").text("中分類カテゴリーを選択してください").show();
                $("#major-skillmap-detail-error").hide();
                return false
            } else if (!skillId) {
                $("#small-skillmap-detail-error").text("小分類カテゴリーを選択してください").show();
                $("#major-skillmap-detail-error").hide();
                $("#middle-skillmap-detail-error").hide();
                return false
            } else if (!$(".setting-skillmap-detail-name").val().trim()) {
                $("#setting-skillmap-detail-error").text("スキルを入力してください").show();
                $("#major-skillmap-detail-error").hide();
                $("#middle-skillmap-detail-error").hide();
                $("#small-skillmap-detail-error").hide();
                return false;
            }
        } else if (action.indexOf("UpdateSkillMapMajorDetail") !== -1) {
            if (!$(".setting-skillmap-detail-name").val().trim()) {
                $("#setting-skillmap-detail-error").text("大分類を入力してください").show();
                return false;
            }
        }
        return true
    }
    $("#CurrentReference").on("change", function () {
        const selectedId = $(this).val();
        const targetURL = "?currentReference=" + selectedId;
        if (targetURL !== "") {
            window.location.href = targetURL;
        }
    });

    $("#add").click(function () {
        if ($(".skillmap-detail-dialog").css("display") === "none") {
            $(".skillmap-detail-dialog")[0].style.setProperty("display", "flex", "important");
        } else {
            $(".skillmap-detail-dialog")[0].style.setProperty("display", "none", "important");
        }
    });

    $('body').on('click', '.btn-close', function () {
        let m = $('#modal');
        if (m) {
            m.remove();
            window.location.reload();
        }
    })

    $('.major-popup-add').click(function () {
        $.ajax({
            url: 'ShowModalMajor?reference=' + $('#CurrentReference').val(),
            type: 'GET',
            success: function (result) {
                let m = $('#modal');
                if (m) {
                    m.remove();
                }
                let newDiv = $('<div>', { id: 'modal' });
                $('body').append(newDiv);

                $('#modal').html(result);
                $('#modal').modal('show');
            },
            error: function () {
                console.log("Something went wrong");
            }
        });
    });

    $('.middle-popup-add').click(function () {
        $.ajax({
            url: 'ShowModalMiddle?reference=' + $('#CurrentReference').val(),
            type: 'GET',
            success: function (result) {
                let m = $('#modal');
                if (m) {
                    m.remove();
                }
                let newDiv = $('<div>', { id: 'modal' });
                $('body').append(newDiv);

                $('#modal').html(result);
                $('#modal').modal('show');
            },
            error: function () {
                console.log("Something went wrong");
            }
        });
    });

    $('.small-popup-add').click(function () {
        $.ajax({
            url: 'ShowModalSmall?reference=' + $('#CurrentReference').val(),
            type: 'GET',
            success: function (result) {
                let m = $('#modal');
                if (m) {
                    m.remove();
                }
                let newDiv = $('<div>', { id: 'modal' });
                $('body').append(newDiv);

                $('#modal').html(result);
                $('#modal').modal('show');
            },
            error: function () {
                console.log("Something went wrong");
            }
        });
    });

    $('.skill-popup-add').click(function () {
        $.ajax({
            url: 'ShowModalSkill?reference=' + $('#CurrentReference').val(),
            type: 'GET',
            success: function (result) {
                let m = $('#modal');
                if (m) {
                    m.remove();
                }
                let newDiv = $('<div>', { id: 'modal' });
                $('body').append(newDiv);

                $('#modal').html(result);
                $('#modal').modal('show');
            },
            error: function () {
                console.log("Something went wrong");
            }
        });
    });
    $('body').on("change", '.major-category-dropdown', function () {
        let dropdownValue = $(this).val();
        if (!dropdownValue) {
            $('#CurrentMiddle option').each(function (i, e) {
                if ($(e).attr('value') == '') return;
                $(e).remove();
            });
            $('#CurrentSmall option').each(function (i, e) {
                if ($(e).attr('value') == '') return;
                $(e).remove();
            });
            return;
        }
        getDropDownList('#CurrentMiddle')
    });

    $('body').on("change", '.middle-category-dropdown', function () {
        let dropdownValue = $(this).val();
        if (!dropdownValue) {
            $('#CurrentSmall option').each(function (i, e) {
                if ($(e).attr('value') == '') return;
                $(e).remove();
            });
            return;
        }
        getDropDownList('#CurrentSmall')
    });

    function getDropDownList(dropdownId) {
        let currentReference = $('#CurrentReference').val() ? $('#CurrentReference').val() : 0;
        let currentMajor = $('#CurrentMajor').val() ? $('#CurrentMajor').val() : 0;
        let currentMiddle = $('#CurrentMiddle').val() ? $('#CurrentMiddle').val() : 0;
        let currentSmall = $('#CurrentSmall').val() ? $('#CurrentSmall').val() : 0;
        let urlAction = `GetUpdateDropDown?currentReference=${currentReference}&currentMajor=${currentMajor}&currentMiddle=${currentMiddle}&currentSmall=${currentSmall}`

        $.ajax({
            url: urlAction,
            type: 'GET',
            success: function (data) {
                let dropdown = $(dropdownId);
                $(dropdownId + ' option').each(function (i, e) {
                    if ($(e).attr('value') == '') return;
                    $(e).remove();
                });

                $.each(data, function (index, item) {
                    dropdown.append($('<option>', {
                        value: item.Value,
                        text: item.Text
                    }));
                });
            },
            error: function () {
            }
        });
    }
});

$('body').on('click', '.major-td', function () {
    $.ajax({
        url: 'ShowModalMajor?reference=' + $('#CurrentReference').val() + '&majorId=' + $(this).find('input[type="hidden"][name$="Id"]').val(),
        type: 'GET',
        success: function (result) {
            let m = $('#modal');
            if (m) {
                m.remove();
            }
            let newDiv = $('<div>', { id: 'modal' });
            $('body').append(newDiv);

            $('#modal').html(result);
            $('#modal').modal('show');
        },
        error: function () {
            alert("Something went wrong");
        }
    });
})

$('body').on('click', '.middle-td', function () {
    let middleId = $(this).find('input[type="hidden"][name$="Id"]').val();

    $.ajax({
        url: 'ShowModalMiddle?reference=' + $('#CurrentReference').val() + '&middleId=' + middleId,
        type: 'GET',
        success: function (result) {
            let m = $('#modal');
            if (m) {
                m.remove();
            }
            let newDiv = $('<div>', { id: 'modal' });
            $('body').append(newDiv);

            $('#modal').html(result);
            if (middleId != 0) {
                $('#CurrentMajor').prop('disabled', true)
            }
            $('#modal').modal('show');
        },
        error: function () {
            alert("Something went wrong");
        }
    });
})

$('body').on('click', '.small-td', function () {
    let smallId = $(this).find('input[type="hidden"][name$="Id"]').val();

    $.ajax({
        url: 'ShowModalSmall?reference=' + $('#CurrentReference').val() + '&smallId=' + smallId,
        type: 'GET',
        success: function (result) {
            let m = $('#modal');
            if (m) {
                m.remove();
            }
            let newDiv = $('<div>', { id: 'modal' });
            $('body').append(newDiv);
            $('#modal').html(result);
            if (smallId != 0) {
                $('#CurrentMajor').prop('disabled', true)
                $('#CurrentMiddle').prop('disabled', true)
            }
            $('#modal').modal('show');
        },
        error: function () {
            alert("Something went wrong");
        }
    });
})

$('body').on('click', '.skill-td', function () {
    let skillId = $(this).find('input[type="hidden"][name$="Id"]').val();
    $.ajax({
        url: 'ShowModalSkill?reference=' + $('#CurrentReference').val() + '&skillId=' + skillId,
        type: 'GET',
        success: function (result) {
            let m = $('#modal');
            if (m) {
                m.remove();
            }
            let newDiv = $('<div>', { id: 'modal' });
            $('body').append(newDiv);
            $('#modal').html(result);
            if (skillId != 0) {
                $('#CurrentMajor').prop('disabled', true)
                $('#CurrentMiddle').prop('disabled', true)
                $('#CurrentSmall').prop('disabled', true)
            }
            $('#modal').modal('show');
        },
        error: function () {
            alert("Something went wrong");
        }
    });
})
$('body').on('click', '.btn-delete', function (event) {
    event.preventDefault();
    page.setDelete();
    const targetForm = $("#delete-form");
    if (targetForm.valid()) {
        submitAction.targetForm = targetForm;
        modalConfirmation.show();
    }
});

function updateOrderAfterSort(tableSelector, className) {
    const rows = document.querySelectorAll(tableSelector + ' tbody tr .' + className);
    rows.forEach((row, index) => {
        const orderInput = row.querySelector(`input.${className}-order`);
        if (orderInput) {
            orderInput.value = index + 1;
        }
    });

    document.querySelector("#update-skillmap-detail-form").submit();
}

new Sortable(document.querySelector('table.major tbody'), {
    handle: '.drag-handle-major',
    animation: 150,
    onEnd: function (evt) {
        updateOrderAfterSort('table.major', 'major-td');
    }
});

document.querySelectorAll('table.middle tbody').forEach(function (e, i) {
    new Sortable(e, {
        handle: '.drag-handle-middle',
        animation: 150,
        onEnd: function (evt) {
            if (evt.from.closest('table.skill')) {
                updateOrderAfterSort('table.skill', 'skill-td');
            } else if (evt.from.closest('table.small')) {
                updateOrderAfterSort('table.small', 'small-td');
            } else {
                updateOrderAfterSort('table.middle', 'middle-td');
            }
        }
    });
});





