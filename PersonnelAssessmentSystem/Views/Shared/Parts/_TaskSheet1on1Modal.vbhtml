@ModelType SheetMasterViewModel

<!-- Popup Overlay -->
<div id="popupOverlay" class="popup-overlay">
    <div class="popup-content">
        <ul class="popup-menu">
            <li>
                <i class="fa fa-plus"></i>
                <a href="#" id="triggerAddSheet" class="sidebar-link">新しいシートを追加</a>
            </li>
            <li>
                <i class="fa fa-pen"></i>
                <a href="#" id="triggerEditSheet" data-sheet-id="@Model.SheetEvaluationManagementId" class="sidebar-link">シート情報修正</a>
              
            </li>
            <li>
                <i class="fa fa-download"></i>
                <a href="#" id="triggerDownloadPdfSheet" data-sheet-id="@Model.SheetEvaluationManagementId" class="sidebar-link">PDFをダウンロード</a>
                
            </li>
            <li>
                <i class="fa fa-trash"></i>
                <a href="#" id="triggerDeleteSheet" data-sheet-id="@Model.SheetEvaluationManagementId" class="sidebar-link">シートの削除</a>
               
            </li>
        </ul>
    </div>
</div>
