@ModelType List(Of EmployeeListViewModel)
<div id="screenLockEmployee" class="viewModalScreenLockEmployee" onclick="page.finishModal(event,'screenLockEmployee', 'close')">
    <div id="modalEl" class="viewModal">
        <div class="viewModalHead">
            <label class="viewModalHeadTitle">社員検索</label>
        </div>
        @Using Html.CustomBeginForm("Evaluate", "SkillMap", id:="search-employee-modal")
            @Html.AntiForgeryToken()
            @<text>
                <div id="divModalTab" class="viewModalTableDiv">
                    <div id="tablePrent" class="viewModalTableParent">
                        <div class="tableParentTable">
                            <div class="l-middle-wrapp">
                                <table id="myTable" class="t-employeelist">
                                    <thead class="l-head-employee1on1">
                                        <tr>
                                            <th class="t-employeelist-header">
                                                No
                                            </th>
                                            <th class="t-employeelist-header">
                                                氏名
                                            </th>
                                            <th class="t-employeelist-header">
                                                役職
                                            </th>
                                            <th class="t-employeelist-header">
                                                所属部署
                                            </th>
                                        </tr>
                                    </thead>
                                    <tbody class="l-body-employee1on1">
                                        @For i As Integer = 0 To Model.Count - 1
                                            @<tr>
                                                <td>@Model(i).社員番号</td>
                                                <td>@Model(i).氏名</td>
                                                <td>@Model(i).所属部署</td>
                                                <td>@Model(i).役職</td>
                                                @Html.HiddenFor(Function(x) Model(i).UserSEQ)
                                            </tr>
                                        Next
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                    <div id="divModalBtn" Class="viewModalButtonDiv">
                        <Button id="btn-close-employee" onclick="event.preventDefault(); page.finishModal(event,'screenLockEmployee', 'close')" class="btn btn-default">戻る</Button>
                        <Button id="btn-choose-employee" onclick="event.preventDefault(); page.finishModal(event,'screenLockEmployee', 'choose')" class="btn btn-default red">選択する</Button>
                    </div>
                </div>
            </text>
        End Using
    </div>
</div>