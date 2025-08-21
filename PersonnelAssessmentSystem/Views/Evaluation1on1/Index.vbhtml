@ModelType EmployeeViewModel

<div class="row">
    @If (PolicyUtil.IsGeneral()) Then
        @Html.Partial("_General1on1")
    End If
</div>