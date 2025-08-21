@Imports PersonnelAssessmentSystem.IdentityExtension

<div class="l-header_wrapp">
    <div class="l-header_in">

        <div class="l-header_logo">
            <a href="/"><img src="/img/SiteLogo2.png" alt="Bキャリ ロゴ" /></a>
            @If PolicyUtil.IsAdminPermission() Then
                @<div class="switch-button">
                    @Url.Button("管理者", "Index", "Home", New With {.adminPermission = True}, id:="header-admin-button")
                    @Url.Button("社員", "Index", "Home", New With {.adminPermission = False}, id:="header-general-button")
                </div>
            End If
        </div>

        @If Request.IsAuthenticated Then
            @Html.Partial("Parts/_HeaderLogin")
        Else
            @Html.Partial("Parts/_HeaderNoLogin")
        End If

    </div><!-- l-header_in -->

    <nav Class="nav_drawer_nav_wrapper" style="overflow-y: scroll;">
        @Code
            Dim isAdminPermission As Boolean = HttpContext.Current.Session("IsAdminPermission")
        End Code
        @If Request.IsAuthenticated Then
            @If PolicyUtil.IsGeneral() AndAlso Not isAdminPermission Then
                @Html.Partial("Parts/_NavGeneral")
            ElseIf PolicyUtil.IsAdmin() OrElse isAdminPermission Then
                @Html.Partial("Parts/_NavAdmin")
            ElseIf PolicyUtil.IsMaster() Then
                @Html.Partial("Parts/_NavMaster")
            End If
        End If
    </nav>
    <input type="hidden" value="0" class="scrollPos" />
    @Html.Hidden("header-admin-permission", HttpContext.Current.Session("IsAdminPermission"))
</div><!-- l-header_wrapp -->
