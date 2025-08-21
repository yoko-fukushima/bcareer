@ModelType EmployeeViewModel
<div class="l-wrapp-colomn1on1">
    @If ViewBag.isDashboard1on1 Then
        @<section Class="l-page-ttl-wrapp">
            <div Class="l-page-ttl_in">
            </div>
        </section>
        @<aside Class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1Dashboard")
        </aside>
    Else
        @<aside Class="column-sidebar">
            @Html.Partial("Parts/_Nav1on1General")
        </aside>
    End If

<aside class="column-content1on1" id="content-area">
    <div class="breadcrumb-1on1-content">
        @Html.Partial("Parts/_BreadCrumb")
    </div>
</aside>
</div>