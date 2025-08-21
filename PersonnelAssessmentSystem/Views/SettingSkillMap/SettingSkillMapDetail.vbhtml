@ModelType SettingSkillMapDetailViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<link rel="stylesheet" type="text/css" href="~/Content/skill-map.css">

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_SettingSkillMap")
    <div style="display:flex">
        @Html.Partial("_Sidebar", "SettingSkillMapDetail")

        <main class="main-content">

            @Html.Partial("Parts/_BreadCrumb")

            @Html.Partial("_MessagePartial")

            <section>
                <h6 class="l-page-subttl">スキルマップ詳細登録</h6>
            </section>
            @Using Html.CustomBeginForm("UpdateSkillMapDetail", "SettingSkillMap", id:="update-skillmap-detail-form")
                @<div Class="table-wrapper-skill-map">
                    <h4 class="evaluation-grade-sub-title">スキルマップ</h4>
                    <div class="flex-left skill-map-input-form">
                        @Html.CustomDropDownListFor(Function(m) m.CurrentReference, Model.ListReferences, clazz:="")
                    </div>
                    <h4 class="evaluation-grade-sub-title">スキルマップ詳細</h4>
                    @If Model.CurrentReference > 0 Then
                        @<div class="skillmap-detail-btn-above">
                            <div class="skillmap-detail-btn-dialog">
                                <span id="add"><i class="fas fa-plus"></i>項目の追加</span>
                                <div class="skillmap-detail-dialog" role="dialog">
                                    <span class="major-popup-add">大分類</span>
                                    <span class="middle-popup-add">中分類</span>
                                    <span class="small-popup-add">小分類</span>
                                    <span class="skill-popup-add">スキル</span>
                                </div>
                            </div>
                            <span id="edit" onclick="document.getElementById('FileCSV').click();">
                                <i class="far fa-edit"></i>CSVインポート
                            </span>
                            <div class="flex-center">
                                <input type="file" id="FileCSV" name="File" style="display:none;" accept=".csv" />
                                @Html.CustomValidationMessageFor(Function(m) m.File)
                            </div>
                        </div>
                        @Html.AntiForgeryToken()
                        @<table Class="major">
                            <thead>
                                <tr>
                                    <th> 大分類</th>
                                    <th> 中分類</th>
                                    <th> 小分類</th>
                                    <th> スキル</th>
                                </tr>
                            </thead>
                            @For Each itemMajor In Model.ListMajor
                                @Code
                                    Dim majorIndex As Integer = Model.ListMajor.IndexOf(itemMajor)
                                End Code
                                @<tr>
                                    <td class="major-td">
                                        <div class="icon-drag-content">
                                            <i Class="fa fa-ellipsis-v drag-handle-major"></i>
                                            <p>@itemMajor.Name</p>
                                        </div>
                                        @Html.HiddenFor(Function(m) Model.ListMajor(majorIndex).Name)
                                        @Html.Hidden("ListMajor[" & majorIndex & "].Id", itemMajor.Id)
                                        @Html.Hidden("ListMajor[" & majorIndex & "].Order", itemMajor.Order, New With {.class = "major-td-order"})
                                    </td>
                                    <td colspan="3">
                                        <table class="middle">
                                            @If itemMajor.ListMiddle IsNot Nothing AndAlso itemMajor.ListMiddle.Count > 0 Then
                                                @For Each itemMiddle In itemMajor.ListMiddle
                                                    @Code
                                                        Dim middleIndex As Integer = itemMajor.ListMiddle.IndexOf(itemMiddle)
                                                    End Code
                                                    @<tr>
                                                        <td class="middle-td">
                                                            <div class="icon-drag-content">
                                                                <i Class="fa fa-ellipsis-v drag-handle-middle"></i>
                                                                <p>@itemMiddle.Name</p>
                                                            </div>
                                                            @Html.HiddenFor(Function(m) Model.ListMajor(majorIndex).ListMiddle(middleIndex).Name)
                                                            @Html.Hidden("ListMajor[" & majorIndex & "].ListMiddle[" & middleIndex & "].Id", itemMiddle.Id)
                                                            @Html.Hidden("ListMajor[" & majorIndex & "].ListMiddle[" & middleIndex & "].Order", itemMiddle.Order, New With {.class = "middle-td-order"})
                                                        </td>
                                                        <td colspan="2">
                                                            <table class="small">
                                                                @If itemMiddle.ListSmall IsNot Nothing AndAlso itemMiddle.ListSmall.Count > 0 Then
                                                                    @For Each itemSmall In itemMiddle.ListSmall
                                                                        @Code
                                                                            Dim smallIndex As Integer = itemMiddle.ListSmall.IndexOf(itemSmall)
                                                                        End Code
                                                                        @<tr>
                                                                            <td class="small-td">
                                                                                <div class="icon-drag-content">
                                                                                    <i Class="fa fa-ellipsis-v drag-handle-middle"></i>
                                                                                    <p>@itemSmall.Name</p>
                                                                                </div>
                                                                                @Html.HiddenFor(Function(m) Model.ListMajor(majorIndex).ListMiddle(middleIndex).ListSmall(smallIndex).Name)
                                                                                @Html.Hidden("ListMajor[" & majorIndex & "].ListMiddle[" & middleIndex & "].ListSmall[" & smallIndex & "].Id", itemSmall.Id)
                                                                                @Html.Hidden("ListMajor[" & majorIndex & "].ListMiddle[" & middleIndex & "].ListSmall[" & smallIndex & "].Order", itemSmall.Order, New With {.class = "small-td-order"})
                                                                            </td>
                                                                            <td>
                                                                                <table class="skill">
                                                                                    @If itemSmall.ListSkill IsNot Nothing AndAlso itemSmall.ListSkill.Count > 0 Then
                                                                                        @For Each itemSkill In itemSmall.ListSkill
                                                                                            @Code
                                                                                                Dim skillIndex As Integer = itemSmall.ListSkill.IndexOf(itemSkill)
                                                                                            End Code
                                                                                            @<tr>
                                                                                                <td class="skill-td">
                                                                                                    <div class="icon-drag-content">
                                                                                                        <i Class="fa fa-ellipsis-v drag-handle-middle"></i>
                                                                                                        <p>@itemSkill.Content</p>
                                                                                                    </div>
                                                                                                    @Html.HiddenFor(Function(m) Model.ListMajor(majorIndex).ListMiddle(middleIndex).ListSmall(smallIndex).ListSkill(skillIndex).Content)
                                                                                                    @Html.Hidden("ListMajor[" & majorIndex & "].ListMiddle[" & middleIndex & "].ListSmall[" & smallIndex & "].ListSkill[" & skillIndex & "].Id", itemSkill.Id)
                                                                                                    @Html.Hidden("ListMajor[" & majorIndex & "].ListMiddle[" & middleIndex & "].ListSmall[" & smallIndex & "].ListSkill[" & skillIndex & "].Order", itemSkill.Order, New With {.class = "skill-td-order"})
                                                                                                </td>
                                                                                            </tr>
                                                                                        Next
                                                                                    Else
                                                                                        @<tr>
                                                                                            <td>-</td>
                                                                                        </tr>
                                                                                    End If
                                                                                </table>
                                                                            </td>
                                                                        </tr>
                                                                    Next
                                                                Else
                                                                    @<tr>
                                                                        <td>-</td>
                                                                    </tr>
                                                                End If
                                                            </table>
                                                        </td>
                                                    </tr>
                                                Next
                                            Else
                                                @<tr>
                                                    <td>-</td>
                                                </tr>
                                            End If
                                        </table>
                                    </td>
                                </tr>
                            Next
                        </table>
                    End If
                    <div class="flex-center l-buttons-wrapp">
                        @Url.ButtonReturn()
                    </div>
                </div>
            End Using
            @Using Html.CustomBeginForm("SkillMapImportCSV", "SettingSkillMap", id:="form-csv-skillmap", enctype:="multipart/form-data")
                @Html.AntiForgeryToken()
                @<input type="file" id="hiddenFile" name="File" style="display:none;" />
                @Html.HiddenFor(Function(m) m.CurrentReference)
            End Using
        </main>
    </div>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/skill-map/skillmap-detail.js" charset="UTF-8"></script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/skillmap-detail.css">
