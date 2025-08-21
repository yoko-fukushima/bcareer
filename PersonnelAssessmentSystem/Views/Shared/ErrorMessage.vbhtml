@ModelType System.Web.Mvc.HandleErrorInfo

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-pink">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5></h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">
        <div class="flex-center">
            @Html.Partial("_MessagePartial")
        </div>

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonJS("戻る", "button.backToHistory()")
        </div>
    </div>
</div><!-- /l-page-wrapp -->
