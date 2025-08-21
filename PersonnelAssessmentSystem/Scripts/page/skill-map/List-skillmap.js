document.getElementById("add").addEventListener("click", function () {
    window.location.href = "/SettingSkillMap/SkillBasicSetting";
});

var rows = document.querySelectorAll(".skill-map-row");

rows.forEach(function (row) {
    row.addEventListener("click", function () {
        var referenceId = row.getAttribute("data-id");
        window.location.href = "/SettingSkillMap/SkillBasicSetting?referenceId=" + referenceId;
    });
});