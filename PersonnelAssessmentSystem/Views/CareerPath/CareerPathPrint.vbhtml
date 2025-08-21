@ModelType CareerPathTablePageViewModel
@Code
    ViewBag.IsAdminPage = True
    ViewBag.IsWideScreen = True
End Code

<div class="content-print">

    <section class="l-careerpath-wrapp">
        <h4 class="l-year-ttl">
            @(Model.キャリアパスタイトル)
        </h4>
    </section>

    <section class="horizontal_scroll">
        @Html.Partial("Parts/_CareerPath")
    </section>
</div>

@section Scripts
    <script>
        $(function () {
            window.print();
        });
    </script>
End Section

