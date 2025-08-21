@ModelType SettingSkillMapBasicOverviewViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">
<link rel="stylesheet" type="text/css" href="~/Content/basic-setting-overview.css">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "BasicSettingOverview")
        <main class="main-content">
            @Html.Partial("Parts/_BreadCrumb")
            @Html.Partial("_MessagePartial")
            <section>
                <h6 class="l-page-subttl">俯瞰表の基本設定</h6>
            </section>
            @Using Html.CustomBeginForm("BasicSettingOverview", "SettingSkillMap")
                @Html.AntiForgeryToken()
                @<text>
                    <div class="table-wrapper-skill-map">
                        <div class="head-content-wrap">
                            <h4 class="" style="width:20%">俯瞰表名</h4>
                            <div class="form-item btn-above">
                                <span id="add"><i class="fas fa-plus"></i>追加</span>
                                <span id="edit"><i class="far fa-edit"></i>編集</span>
                            </div>
                        </div>
                        @Html.ComponentDropDownListFor(Function(m) Model.Id, Model.BasicOverviewListSelection, optionlLabel:="俯瞰表名を選択してください。", clazz:="hide-label", id:="overview-setting-dropdown")
                        <h4 class="overview-setting-sub-title">表示設定・並べ替え</h4>
                        <table Class="setting-overview" id="setting-sort-table">
                            <thead>
                                <tr>
                                    <th class=""></th>
                                    <th class="checkbox">
                                        <input type="checkbox" id="select-all-checkbox">
                                    </th>
                                    <th class="header-title">評価基準</th>
                                </tr>
                            </thead>
                            <tbody>
                                @For i As Integer = 0 To Model.並べ替え.Count - 1
                                    @<tr data-id="test_@i">
                                        <td class="drag-handle icon-move"> <i Class="fa fa-ellipsis-v"></i></td>
                                        <td class="checkbox-row">
                                            @Html.CustomCheckBoxFor(Function(m) Model.並べ替え(i).Display, clazz:="check row-checkbox")
                                        </td>
                                        <td class="">@Model.並べ替え(i).Name</td>
                                        @Html.HiddenFor(Function(m) Model.並べ替え(i).Order)
                                        @Html.HiddenFor(Function(m) Model.並べ替え(i).Id)
                                        @Html.HiddenFor(Function(m) Model.並べ替え(i).SkillMapBasicSettingDetailId)
                                        @Html.HiddenFor(Function(m) Model.並べ替え(i).Name)
                                    </tr>
                                Next
                            </tbody>
                        </table>

                        <h4 class="overview-setting-sub-title">ステージ一覧</h4>
                        <table Class="setting-overview t-basicSetting-flex" id="stage-list-table">
                            <thead>
                                <tr>
                                    <th></th>
                                    <th>ステージ名称</th>
                                    <th>スキル向上ステップ</th>
                                    <th>平均点</th>
                                    <th>合計人数</th>
                                    <th>状態・役割</th>
                                </tr>
                            </thead>
                            <tbody>
                                @If Model.RowCount.HasValue AndAlso Model.RowCount > 0 Then
                                    @For i As Integer = 0 To Model.ステージ一覧.Count - 1
                                        @<tr data-id="test_DetailId_@i">
                                            <td class="drag-handle icon-move"><i class="fa fa-ellipsis-v"></i></td>
                                            @For Each column As Tuple(Of String, String) In Model.ステージ一覧(i).ExpansionDetails
                                                @<td>@column.Item2</td>
                                            Next
                                            @Html.HiddenFor(Function(m) Model.ステージ一覧(i).DetailOrder)
                                            @Html.HiddenFor(Function(m) Model.ステージ一覧(i).DetailId)
                                            @Html.HiddenFor(Function(m) Model.ステージ一覧(i).SkillMapBasicSettingId)
                                        </tr>
                                    Next
                                End If
                            </tbody>
                        </table>
                    </div>
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                        @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                        @Url.ButtonJS("登録する", "", id:="save-button", clazz:="mar-l-20 red")
                    </div>
                </text>
            End Using

            @Using Html.CustomBeginForm("DeleteBasicSettingOverview", "SettingSkillMap", FormMethod.Post, id:="delete-form")
                @Html.AntiForgeryToken()
                @<input type="hidden" name="id" />
            End Using
        </main>
    </div>
</div>
<div id="overviewModal" style="display:none">
    @Html.Partial("_RegistSkillMapBasicSettingModal", New SettingSkillMapBasicOverviewViewModel)
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/basic-setting-overview.js" charset="UTF-8"></script>
End Section

