@ModelType List(Of SelectListItem)

<div id="screenLockSkillMap" class="viewModalScreenLock" onclick="page.finishModal(event,'screenLockSkillMap', 'close')">
    <div id="modalEl" class="viewModal">
        <div class="viewModalHead">
            <label class="viewModalHeadTitle">スキルマップ検索</label>
        </div>
        @Using Html.CustomBeginForm("EvaluationCriteria", "SettingSkillMap", id:="regist-criteria")
            @Html.AntiForgeryToken()
            @<text>
                <div id="divModalTab" class="viewModalTableDiv">
                    <div id="tablePrent" class="viewModalTableParent">
                        <h4 class="evaluation-grade-sub-title">対象のスキルマップ一覧</h4>
                        <div class="tableParentTable">
                            <table id="myTable" class="tableParentTableContent">
                                <tr>
                                    <th>スキルマップ名称</th>
                                </tr>
                                @For i As Integer = 0 To Model.Count - 1
                                    @<tr>
                                        <td>@Model(i).Text</td>
                                        @Html.HiddenFor(Function(x) Model(i).Value)
                                    </tr>
                                Next
                            </table>
                        </div>
                    </div>
                    <div id="divModalBtn" Class="viewModalButtonDiv">
                        <Button id="btn-close-skill-map" onclick="event.preventDefault(); page.finishModal(event,'screenLockSkillMap', 'close')" class="btn btn-default">戻る</Button>
                        <Button id="btn-regist-criteria" onclick="event.preventDefault(); page.finishModal(event,'screenLockSkillMap', 'choose')" class="btn btn-default red">選択する</Button>
                    </div>
                </div>
            </text>
        End Using
    </div>
</div>

