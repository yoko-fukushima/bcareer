<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_Master")

    @Html.Partial("Parts/_BreadCrumb")

    <div class="l-page-white pad">
        <section class="l-contents-wrapp">
            <div class="l-wrapp-colomn">
                <div class="btn-banner_three green">
                    <a href="@Url.Action("Companies", "Master")">
                        <p>会社一覧</p>
                    </a>
                </div>

                <div class="btn-banner_three green">
                    <a href="@Url.Action("RegistEmail", "Account")">
                        <p>新規会社登録</p>
                    </a>
                </div>

                <div class="btn-banner_three green">
                    <a href="@Url.Action("Competencies", "Master")">
                        <p>コンピテンシー一覧</p>
                    </a>
                </div>
            </div>
        </section>
    </div>
</div>
