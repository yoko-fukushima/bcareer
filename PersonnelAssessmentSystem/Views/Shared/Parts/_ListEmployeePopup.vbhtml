@ModelType EmployeeViewModel

<div class="popup-header">社員検索</div>
@Using Html.CustomBeginForm("Dashboard1on1", "Evaluation1on1", id:="employee-sheet-form")
    @Html.AntiForgeryToken()
    @<input type="hidden" name="FilterId" />
    @<input type="hidden" name="FilterName" />
    @<input type="hidden" name="FilterPosition" />
    @<input type="hidden" name="FilterSection" />
    @<text>
        <div class="l-middle-wrapp">
            <div class="list-sheet-table">
                <table class="t-employeelist" id="employeeTable">
                    <thead class="l-head-employee1on1">
                        <tr>
                            <th class="t-employeelist-header">
                                <div>
                                    <div class="header">
                                        <div class="title-header">
                                            No
                                        </div>
                                    </div>
                                    <div id="filterHiddenNo" class="filter-hidden">
                                        @Html.TextBoxFor(Function(m) Model.FilterId, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                    </div>
                                </div>
                            </th>
                            <th class="t-employeelist-header">
                                <div>
                                    <div class="header">
                                        <div class="title-header">
                                            @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).氏名)
                                        </div>
   
                                    </div>
                                    <div id="filterHiddenName" class="filter-hidden">
                                        @Html.TextBoxFor(Function(m) Model.FilterName, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                    </div>
                                </div>
                            </th>
                            <th class="t-employeelist-header">
                                <div>
                                    <div class="header">
                                        <div class="title-header">
                                            @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).役職)
                                        </div>
                                    </div>
                                    <div id="filterHiddenPosition" class="filter-hidden">
                                        @Html.TextBoxFor(Function(m) Model.FilterPosition, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                    </div>
                                </div>
                            </th>
                            <th class="t-employeelist-header">
                                <div>
                                    <div class="header">
                                        <div class="title-header">
                                            @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).所属部署)
                                        </div>
                                    </div>
                                    <div id="filterHiddenSection" class="filter-hidden">
                                        @Html.TextBoxFor(Function(m) Model.FilterSection, New With {.class = "fiter-input", .placeholder = "検索値を入力"})
                                    </div>
                                </div>
                            </th>
                        </tr>
                    </thead>
                    <tbody class="l-body-employee1on1">
                        @For i As Integer = 0 To Model.社員一覧.Count - 1
                            @Code
                                Dim indexI = i
                                Dim employee As EmployeeListViewModel = Model.社員一覧(i)
                            End Code
                            @<tr class="@If indexI Mod 2 <> 0 Then @<text>t-greycell</text> End If" data-id="@employee.UserSEQ">
                                <td>@employee.社員番号</td>
                                <td>@employee.氏名</td>
                                <td>@employee.役職</td>
                                <td>@employee.所属部署</td>
                            </tr>
                        Next
                    </tbody>
                </table>
            </div>
        </div>
        <input type="hidden" id="operation" name="operation" value="" />
        <input type="hidden" id="userSEQ" name="userSEQ" value="" />
    </text>
End Using
<div class="popup-buttons">
    <button class="btn btn-default" id="close-popup1">戻る</button>
    <button class="trans-employee-btn btn btn-default red mar-r-10" id="submit">提出する</button>
</div>

