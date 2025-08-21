@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

@Using Html.BeginForm("LogOff", "Account", FormMethod.Post, New With {.id = "logoutForm", .class = "navbar-right"})
    @Html.AntiForgeryToken()
End Using

<ul class="sideMenuList">
    <li class="l-header_id">
        <img src="@Url.Action("Image", "EmployeeProfile", New With {.userSEQ = User.Identity.GetUserId})" onerror="this.src='/img/noimage.png'" />
    </li>
    <li class="l-header_name">
        @User.Identity.GetName()
    </li>
    <li Class="l-header_icon">
        <a href="javascript:document.getElementById('logoutForm').submit()">
            <i class="fas fa-sign-out-alt"></i>
            <p>ログアウト</p>
        </a>
    </li>
    <li class="l-header_icon">
        <a href="@Url.Action("ImportImage", "EmployeeProfile")">
            <i class="fas fa-cog"></i>
            <p>アカウント</p>
        </a>
    </li>
    <li class="l-header_icon">
        <span class="number-notification" id="notifi"></span>
        <a href="@Url.Action("News", "Home")">
            <i class="fas fa-envelope"></i>
            <p> お知らせ</p>
        </a>
    </li>
    <li class="l-header_lines">
        <button type="button" class="nav_drawer_button" style="width:100%;height:100%;">
            <span class="nav_drawer_bar nav_drawer_bar1" style="margin-left:auto;margin-right:auto"></span>
            <span class="nav_drawer_bar nav_drawer_bar2" style="margin-left:auto;margin-right:auto"></span>
            <span class="nav_drawer_bar nav_drawer_bar3" style="margin-left:auto;margin-right:auto"></span>
            <span class="nav_drawer_menu_text nav_drawer_text">メニュー</span>
            <span class="nav_drawer_close nav_drawer_text">CLOSE</span>
        </button>
    </li>
</ul>