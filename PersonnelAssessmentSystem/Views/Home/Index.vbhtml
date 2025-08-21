@ModelType HomeViewModel

<div class="row">
    @If (PolicyUtil.IsAdmin() OrElse Model.AdminPermission) Then
        @Code
            ViewBag.IsAdminPage = True
        End Code
        @Html.Partial("_Admin")
    ElseIf (PolicyUtil.IsMaster()) Then
        @Code
            ViewBag.IsAdminPage = True
        End Code
        @Html.Partial("_Master")
    Else
        @Html.Partial("_General")
    End If
</div>
<script src="~/Scripts/page/careerpath/general-career-path-print.js" charset="UTF-8"></script>
