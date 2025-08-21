@ModelType PersonalProgressPageViewModel
@Code
    Dim sortValue As String = "未設定"
    Dim isSortSheet As Boolean = False
    Dim isEvaluation As Boolean = False
    Dim isManagement As Boolean = False
    Dim isSheetValue As Boolean = False
    If Model.SortFields IsNot Nothing AndAlso Model.SortFields.Count > 0 Then
        sortValue = String.Join(", ", Model.SortFields)
    End If
    If sortValue.Contains("シート") AndAlso Model.SortOrders.Contains("desc") Then
        isSortSheet = True
    End If
    Dim filterSheetOptions As New List(Of SelectListItem) From {
        New SelectListItem With {.Value = "MBOシート_上期", .Text = "MBOシート_上期"},
        New SelectListItem With {.Value = "MBOシート_下期", .Text = "MBOシート_下期"},
        New SelectListItem With {.Value = "コンピテンシーシート", .Text = "コンピテンシーシート"},
        New SelectListItem With {.Value = "コアバリューシート", .Text = "コアバリューシート"}
    }
    Dim filterProgressOptions As New List(Of SelectListItem) From {
        New SelectListItem With {.Value = "0", .Text = "評価準備"},
        New SelectListItem With {.Value = "1", .Text = "目標入力中"},
        New SelectListItem With {.Value = "2", .Text = "目標承認待ち"},
        New SelectListItem With {.Value = "4", .Text = "目標承認済み"},
        New SelectListItem With {.Value = "5", .Text = "自己評価中"},
        New SelectListItem With {.Value = "6", .Text = "一次評価中"},
        New SelectListItem With {.Value = "7", .Text = "二次評価中"},
        New SelectListItem With {.Value = "8", .Text = "評価済"},
        New SelectListItem With {.Value = "9", .Text = "公開済"}
    }
End Code
<div class="l-page-wrapp">

    @Html.Partial("Headers/_AllProgress")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <div class="l-year">
                @Using Html.CustomBeginForm("AllProgress", "PersonalProgress", method:=FormMethod.Get)
                    @<div class="flex-left">
                        @Html.Hidden("userSEQ", Model.UserSEQ)
                        @Html.Hidden("year-all-progress-input", Model.Year)

                        @Html.CustomDropDownListFor(Function(m) m.Year, Model.年度一覧, id:="year-all-progress")
                    </div>
                End Using
                <div class="filter-and-sort-allprogress">
                    <div class="sort-display-name" id="btnSort">
                        <i class="fas fa-sort-amount-down">並べ替え:&nbsp @sortValue</i>
                        @Code
                            Dim sortOptions As New List(Of SelectListItem) From {
                                New SelectListItem With {.Value = "社員番号", .Text = "社員番号"},
                                New SelectListItem With {.Value = "氏名", .Text = "氏名"},
                                New SelectListItem With {.Value = "所属部署", .Text = "部門"},
                                New SelectListItem With {.Value = "役職", .Text = "役職"},
                                New SelectListItem With {.Value = "シート", .Text = "シート"}
                            }
                        End Code
                        @Html.Partial("Parts/_SortModal", sortOptions)
                    </div>
                    <div class="filter-display-name">
                        <i class="fa fa-filter">絞り込み:&nbsp @Model.FilterModel.FilterCondition</i>

                        <div id="filter-popup" class="modal fade" role="dialog">
                            <div class="modal-dialog" role="document">
                                <div class="modal-content">
                                    <div class="modal-body">
                                        <div Class="flex-center sort-field">
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">氏名</label>
                                                @Html.TextBoxFor(Function(m) m.FilterModel.氏名, New With {.class = "form-control sort-select filter-input-name", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">部門</label>
                                                @Html.TextBoxFor(Function(m) m.FilterModel.部署, New With {.class = "form-control sort-select filter-input-depart", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">役職</label>
                                                @Html.TextBoxFor(Function(m) m.FilterModel.役職, New With {.class = "form-control sort-select filter-input-position", .placeholder = "検索値を入力"})
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">シート</label>
                                                @Html.CustomDropDownListFor(Function(m) m.FilterModel.シート, filterSheetOptions, optionlLabel:="選択してください", clazz:="form-control sort-select filter-input-sheet", id:="Sheet")
                                            </div>
                                            <div class="filter-input-box">
                                                <label Class="mr-sort-item">進捗</label>
                                                @Html.CustomDropDownListFor(Function(m) m.FilterModel.進捗, filterProgressOptions, optionlLabel:="選択してください", id:="Progress", clazz:="form-control sort-select filter-input-progress")
                                            </div>
                                        </div>
                                    </div>
                                    <div class="modal-footer">
                                        <button type="button" class="btn btn-secondary clear-filter" data-dismiss="modal">クリア</button>
                                        <button type="button" class="btn btn-primary submit-filter">絞り込み</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="l-top-process">
                <table class="t-all-process">
                    <tr class="darkbg">
                        <th colspan="3" class="t-all-item">被評価者名</th>
                        <th>部門</th>
                        <th>役職</th>
                        @If Model.IsReviewer OrElse PolicyUtil.IsCorevaluePermission() OrElse PolicyUtil.IsGoalPermission() OrElse PolicyUtil.IsCompetenciesPermission() Then
                            isSheetValue = True
                            @<th>シート名</th>
                        End If
                        @If Model.IsReviewer OrElse PolicyUtil.IsManagementPermission() Then
                            isManagement = True
                            @<th>評価準備</th>
                            @<th>目標入力中</th>
                            @<th>目標承認待ち</th>
                            @<th>目標承認済み</th>
                            @<th>自己評価中</th>
                            @<th>一次評価中</th>
                            @<th>二次評価中</th>
                            If Model.IsReviewer OrElse PolicyUtil.IsEvaluationPermission() Then
                                isEvaluation = True
                                @<th>評価済</th>
                            End If
                            @<th>公開済</th>
                        End If
                    </tr>
                    @If Model.Exists Then
                        @code
                            Dim sortList = New List(Of String) From {"コンピテンシーシート", "コアバリューシート", "MBOシート_下期", "MBOシート_上期"}
                            If isSortSheet Then
                                sortList = New List(Of String) From {"MBOシート_上期", "MBOシート_下期", "コンピテンシーシート", "コアバリューシート"}
                            End If
                        End Code
                        @For Each name In sortList
                            @For Each item In Model.ListProgress
                                @code
                                    item.OrderDisplaySheet = name
                                    item.IsEvaluation = isEvaluation
                                    item.IsManagement = isManagement
                                    item.IsSheetValue = isSheetValue
                                End Code
                                @If item.IsReviewer OrElse PolicyUtil.IsGoalPermission() OrElse PolicyUtil.IsCompetenciesPermission() OrElse PolicyUtil.IsManagementPermission() OrElse PolicyUtil.IsEvaluationPermission() Then
                                    @Html.Partial("PersonalProgress/_AllPersonalProgress", item)
                                End If
                            Next
                        Next
                    End If
                </table>
            </div>
            <div Class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section>
    </div>
</div>
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <Script src="~/Scripts/page/assessment/all-progress.js" charset="UTF-8"></Script>
End Section
<link rel="stylesheet" type="text/css" href="~/Content/all-progress.css">