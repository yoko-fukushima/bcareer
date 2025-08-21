@ModelType List(Of SelectListItem)

<div id="sortPopupInPopup" class="modal fade" role="dialog">
    <div class="modal-dialog" role="document">
        <div class="modal-content">
            <div class="modal-body">
                @For i As Integer = 1 To Model.Count
                    @<div Class="flex-center sort-field">
                        <label Class="mr-sort-item">@i</label>
                        @Html.DropDownList("SortField" & i, New SelectList(Model, "Value", "Text"), "並び順を指定", New With {.class = "form-control sort-select"})
                        <span id="sortIcon@(i)" Class="fas fa-sort-alpha-down sort-icon" data-state="asc"></span>
                    </div>
                Next
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary cancel-sort-popup" data-dismiss="modal">クリア</button>
                <button type="button" class="btn btn-primary submit-sort-popup">並べ替え</button>
                <input type="hidden" id="currentController" value="@ViewContext.RouteData.Values("controller")" />
                <input type="hidden" id="currentAction" value="@ViewContext.RouteData.Values("action")" />
            </div>
        </div>
    </div>
</div>
<link rel="stylesheet" type="text/css" href="~/Content/sort-modal.css">