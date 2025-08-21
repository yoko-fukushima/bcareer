@ModelType TaskManagementPageViewModel

@Html.AntiForgeryToken()

<div id="screenLock" class="viewModalScreenLock task-container" onclick="page.finishModal(event,'screenLock')">

    <div id="modalEl" class="viewModal">
        <div class="viewModalHead">
            <label style="width:100%">タスク登録</label>
        </div>
        @Using Html.CustomBeginForm("CreateOrUpdateToDoTask", "Evaluation1on1", id:="update-form")
            @Html.AntiForgeryToken()
            @<input type="hidden" name="Id" id="delete-id" class="todo-id" />
            @<text>
                <div id="divModalTab" class="viewModalTableDiv" style="max-height: calc(100% - 100px)">
                    <div class="form-group">
                        @Html.LabelFor(Function(m) m.Content, "タスク内容")
                        @Html.TextAreaFor(Function(m) m.Content, New With {.class = "form-control", .rows = "4", .id = "taskContent"})
                        <span id="contentError" class="error-message text-danger"></span>
                    </div>

                    <div class="form-group">
                        @Html.LabelFor(Function(m) m.DueDate, "期限")
                        <div class="date-picker-container">
                            @Html.TextBoxFor(Function(m) m.DueDate, New With {.type = "date", .class = "form-control", .id = "DueDate"})
                        </div>
                        <span id="dueDateError" class="error-message text-danger"></span>
                    </div>
                </div>
                <div id="divModalBtn" class="viewModalButtonDiv">
                    <Button id="btn-close" onclick="event.preventDefault(); page.finishModal(event,'screenLock')" Class="btn btn-default" style="height:37px;">戻る</Button>
                    @Url.ButtonJS("登録する", "", id:="create-update", clazz:="save-button mar-l-20 red")
                    @Url.ButtonJS("削除する", "", id:="delete", clazz:="delete-button mar-l-20 black-dark")
                </div>
            </text>
            @Html.HiddenFor(Function(m) m.DateFrom)
            @Html.HiddenFor(Function(m) m.DateTo)
        End Using

        @Using Html.CustomBeginForm("DeleteToDoTask", "Evaluation1on1", id:="delete-form")
            @Html.AntiForgeryToken()
            @<input type="hidden" name="Id" id="delete-id" class="todo-id" />
        End Using
    </div>
</div>

<link rel="stylesheet" type="text/css" href="~/Content/to-do-tab-partial.css">
