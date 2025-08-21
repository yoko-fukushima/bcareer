const page = {};

page.showZipSelectWindw = function () {
    $("#modal-address").show();
};

page.hideZipSelectWindw = function () {
    $("#modal-address").hide();
};

page.setAddress = function (preficture, address, address_kana) {
    $("#preficture").val(preficture);
    $("#address").val(address);
    $("#address-kana").val(converter.hankaku2zenkaku(address_kana));
};

page.setAddressSelectEventAction = function () {
    $(".address-item-button").click(function () {
        const parent = $(this).parent();
        const preficture = parent.find(".address-item-preficture").text();
        const address = parent.find(".address-item-address").text();
        const address_kana = parent.find(".address-item-address-kana").text();
        page.setAddress(preficture, address, address_kana);
        page.hideZipSelectWindw();
    });
};

$(function () {
    $("#search-zip").click(function () {
        const send_url = "/ZipCode/Address";
        const zip1 = $('#zip1').val();
        const zip2 = $('#zip2').val();
        const params = {zipCode: '' + zip1 + zip2};
        $.ajax({
            type: "GET",
            cache: false,
            data: params,
            url: send_url,
            dataType: "json",
            success: function (results) {
                if (results.length === 0) {
                    alert('住所が取得できませんでした。');
                } else if (results.length === 1) {
                    // 表示
                    const result = results[0];
                    const preficture = result.Address1;
                    const address = result.Address2 + result.Address3;
                    const address_kana = result.Kana1 + result.Kana2 + result.Kana3;
                    page.setAddress(preficture, address, address_kana);
                } else {
                    // 選択ウィンドウを表示
                    $("#address-items").text("");
                    for (var i = 0; i < results.length; i++) {
                        const result = results[i];
                        const preficture = result.Address1;
                        const address = result.Address2 + result.Address3;
                        const address_kana = result.Kana1 + result.Kana2 + result.Kana3;
                        const address_item_html = '<div class="address-item">' +
                            '<div class="address-item-preficture">' + preficture + '</div>' +
                            '<div class="address-item-address">' + address + '</div>' +
                            '<div class="address-item-address-kana">' + address_kana + '</div>' +
                            '<button type="button" class="address-item-button btn btn-info category-account-button">選択</button>' +
                            '</div>';
                        $("#address-items").append(address_item_html);
                    }
                    page.setAddressSelectEventAction();
                    page.showZipSelectWindw(); 
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                alert('住所が取得できませんでした。');
                console.log(XMLHttpRequest);
            }
        });
    });
});