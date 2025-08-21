//VisualStudio2013ではIntelliSenseが出ないので注意(2019では問題無し)

//同画面で使用するタイマーを保持
let af_resultInActiveTimmer;

//名前空間(name space)を宣言
var ns_af = ns_af || {

    // afを表示
    af_Show(msg) {
        if (msg == undefined) {
            return
        }
        if (msg == "") {
            return
        }

        // 自動非表示のタイマー呼び出し
        setTimeout(function () {
            let resBar = document.getElementById("af_TimeBar");
            resBar.classList.add("ad_TimeBar5");
            ns_af.startTimer();
        }, 10);
    },

    //タイマーの開始
    startTimer() {
        clearTimeout(af_resultInActiveTimmer);
        af_resultInActiveTimmer = setTimeout(function resultInactive() {
            ns_af.af_Close();
        }, 5010);
    },

    // afを消す
    af_Close() {
        clearTimeout(af_resultInActiveTimmer);
        let targetObj = document.getElementById("af_Base");
        targetObj.classList.add("fade-out");

        setTimeout(function () {
            targetObj.remove();
        }, 270);
    }
};