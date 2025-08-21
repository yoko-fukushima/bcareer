let api = {};

api.post = function (url, data) {
    return new Promise(function (resolve, reject) {
        $.ajax({
            type: "POST",
            url: url,
            data : data
        }).done(function (response) {
            resolve(response);
        }).fail(function (error) {
            reject("データ取得の通信に失敗しました。");
        });
    });
};

api.get = function (url) {
    return new Promise(function (resolve, reject) {
        $.ajax({
            type: "GET",
            url: url
        }).done(function (response) {
            resolve(response);
        }).fail(function (error) {
            reject("データ取得の通信に失敗しました。");
        });
    });
};

