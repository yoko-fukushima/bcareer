@ModelType GeneralCareerPathViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.IsWideScreen = True
End Code

<div class="content-print">
    <section class="horizontal_scroll">
        @Html.Partial("GeneralParts/_GeneralCareerPath")
    </section>
</div>

<link rel="stylesheet" type="text/css" href="~/Content/print.css">
@section Scripts
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            
            document.title = "キャリアパス";
            window.print({ saveAsPDF: true });
        });
    </script>
End Section