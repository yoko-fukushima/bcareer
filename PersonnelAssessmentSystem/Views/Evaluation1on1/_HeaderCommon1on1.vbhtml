@ModelType SheetMasterViewModel
<div class="form-item-popup">
    <div class="wrap-btn-profile">
        <div class="form-item-link">
            <button class="btn btn-default" id="listSheet">
                社員切替
            </button>
            <button class="btn btn-print" id="printButton">
                プリントアウト
            </button>
        </div>
        @Code           
            Dim now As DateTime = DateTime.Now

            Dim years As Integer = now.Year - Model.JoinDate.Year
            Dim months As Integer = now.Month - Model.JoinDate.Month

            If months < 0 Then
                years -= 1
                months += 12
            End If
        End Code
        <div class="profile">
            <img src="@Url.Action("Image", "EmployeeProfile", New With {.userSEQ = Model.UserSEQ})" onerror="this.src='/img/noimage.png'" />
            <div class="profile-img">
                <div class="profile-inf">
                    <strong>@Model.Name</strong>
                    <p>@Model.Position</p>
                    <span>&nbsp</span>
                    <p>@Model.Section</p>
                </div>
                <div class="info-date">
                    @Model.DateStart 入社（@years 年 @months ヶ月）
                </div>
            </div>
        </div>
    </div>
    <div class="form-item-link">
        <a href="#" id="createSheetPoppup"><span style="margin-right:15px">+</span> 新しいシートを追加</a>
    </div>
</div>
<div class="overlay" id="close-popup1"></div>
<div class="overlay" id="close-popup2"></div>

<div class="popup-createSheet" id="CreateSheet">
    @Html.Partial("Parts/_CreateSheet", Model.EmployeeViewModel)
</div>


<div class="popup" id="popup">
    @Html.Partial("Parts/_ListEmployeePopup", Model.EmployeeViewModel)
</div>
<link rel="stylesheet" type="text/css" href="~/Content/common-header-1on1.css">