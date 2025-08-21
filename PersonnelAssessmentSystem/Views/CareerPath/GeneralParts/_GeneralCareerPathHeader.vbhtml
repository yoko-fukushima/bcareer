@ModelType GeneralCareerPathViewModel

<table class="career-path-table">
    <!-- Header -->
    <tr>
        <td colspan="4" class="header">
            @Model.CareerYear　@Model.CareerTimes　@Model.CareerName
        </td>
    </tr>
    <tr>
        <td class="staff-info">@Model.StaffNo　@Model.StaffName　@Model.Gender　@Model.StaffAge</td>
    </tr>
    <tr>
        <td class="staff-info">@Model.Department</td>
    </tr>
    <tr>
        <td class="staff-info">@Model.Position</td>
    </tr>
    <tr>
        <td colspan="3" class="join-date">@Model.JoinDate　(@Model.YearWorking)　</td>
        <td class="career-path-date">@Model.CareerPathDate</td>
    </tr>
</table>
