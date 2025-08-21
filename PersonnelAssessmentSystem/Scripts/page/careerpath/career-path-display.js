document.addEventListener("DOMContentLoaded", function () {

    const tableBody = document.getElementById('table-body');
    const sortable = new Sortable(tableBody, {
        handle: '.drag-handle',
        animation: 150,
        onEnd: function () {
            const rows = Array.from(tableBody.querySelectorAll('tr:has(td.drag-handle)'));

            $("#partial_役割責任").val(rows.findIndex(row => row.dataset.id === "役割責任") + 1);
            $("#partial_理念共感").val(rows.findIndex(row => row.dataset.id === "理念共感") + 1);
            $("#partial_業務").val(rows.findIndex(row => row.dataset.id === "業務") + 1);
            $("#partial_求める成果").val(rows.findIndex(row => row.dataset.id === "求める成果") + 1);
            $("#partial_コンピテンシー").val(rows.findIndex(row => row.dataset.id === "コンピテンシー") + 1);
            $("#partial_ステージを卒業する状態").val(rows.findIndex(row => row.dataset.id === "ステージを卒業する状態") + 1);

            $("#partial_組織での格付").val(rows.findIndex(row => row.dataset.id === "組織での格付") + 1);
            $("#partial_習得標準期間").val(rows.findIndex(row => row.dataset.id === "習得標準期間") + 1);
            $("#partial_想定年齢").val(rows.findIndex(row => row.dataset.id === "想定年齢") + 1);
            $("#partial_プレマネバランス").val(rows.findIndex(row => row.dataset.id === "プレマネバランス") + 1);
            $("#partial_年収").val(rows.findIndex(row => row.dataset.id === "年収") + 1);
            $("#partial_拡張1").val(rows.findIndex(row => row.dataset.id === "拡張1") + 1);

            $("#partial_拡張2").val(rows.findIndex(row => row.dataset.id === "拡張2") + 1);
            $("#partial_拡張3").val(rows.findIndex(row => row.dataset.id === "拡張3") + 1);
            $("#partial_拡張4").val(rows.findIndex(row => row.dataset.id === "拡張4") + 1);
            $("#partial_拡張5").val(rows.findIndex(row => row.dataset.id === "拡張5") + 1);

            $("#career-path-display-form").submit();
        }
    });
});