<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta name="viewport" content="width=1124">
    <title>@ViewBag.Title - B-CAREER Supporting a business career</title>

    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.1.0/css/all.css" integrity="sha384-lKuwvrZot6UHsBSfcMvOkWwlCMgc0TaWr+30HWe3a4ltaBwTZhyTEggF5tJv8tbt" crossorigin="anonymous">

    @If ViewBag.IsAdminPage Then
        @Styles.Render("~/Content/css/administrator")
    Else
        @Styles.Render("~/Content/css/employee")
    End If
    @RenderSection("css", required:=False)
    @Scripts.Render("~/bundles/modernizr")
    <link rel="stylesheet" type="text/css" media="print" href="/Content/common/print.css">
    <link rel="stylesheet" type="text/css" href="/Content/common/form.css">
    <link rel="stylesheet" type="text/css" href="/Content/common/autoFadeOutAlert.css">
</head>
<body>
    <div class="nav_drawer_menu">
        <div class="nav_drawer_bg"></div><!-- スマホドローワー用背景 -->
        <!-- ヘッダー -->
        @If Not ViewBag.IsWideScreen Then
            @Html.Partial("Parts/_Header")
        End If

        <!-- メイン -->
        @RenderBody()
    </div>

    <!-- フッター -->
    @If Not ViewBag.IsWideScreen Then
        @Html.Partial("Parts/_Footer")
    End If

    <!-- modal -->
    @If Not ViewBag.IsWideScreen Then
        @Html.Partial("Parts/_Modal")
    End If

    <!-- scripts -->
    <!-- IE Promise -->
    <script src="~/Scripts/util/promise-7.0.4.min.js" charset="UTF-8"></script>
    <script src="~/Scripts/util/promise-done-7.0.4.min.js" charset="UTF-8"></script>
    <script src="~/Scripts/util/sortable.min.js" charset="UTF-8"></script>
    @Scripts.Render("~/bundles/jquery")
    @Scripts.Render("~/bundles/bootstrap")
    @Scripts.Render("~/bundles/common")
    @RenderSection("scripts", required:=False)

    @If Not ViewBag.is1on1 Then
        @<script type="text/javascript">
             $(document).ready(function () {

                 const send_url = "/Notification/Notifications";
                 let result = document.querySelector("#notifi");

                 $.ajax({
                     type: "GET",
                     cache: false,
                     url: send_url,
                     dataType: "json",
                     success: function (results) {
                         if (results) {
                             result.textContent = results;

                             if (results > 0 || results == '99+') {
                                 result.style.display = "flex";
                             }
                         }
                     }
                 });
             });
        </script>
    End If

</body>

@Html.Partial("autoFadeOutAlert")
</html>
