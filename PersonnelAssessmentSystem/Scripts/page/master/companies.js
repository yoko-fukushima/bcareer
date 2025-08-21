const page = {};

$(function () {
    $('.save-button').click(function() {
        const token = $("[name='__RequestVerificationToken']").val();
        const row = $(this).closest('tr');
        const companyId= row.find('.company-id').val();
        let note1Value = row.find('.note1').val();
        let note2Value = row.find('.note2').val();
        $.ajax({
            type: 'POST',
            url: '/Master/UpdateCompanyNoteJson',
            data: {
                corpSEQ: companyId,
                note1: note1Value,
                note2: note2Value,
                __RequestVerificationToken: token
            },
            success: function(result) {
                alert("保存しました");
                console.log(result);
            },
            error: function(xhr, status, error) {
                alert("保存に失敗しました。");
                console.log(result);
            }
        });
    });
});

