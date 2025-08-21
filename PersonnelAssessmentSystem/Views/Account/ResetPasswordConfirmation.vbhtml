<div class="l-page-wrapp notoppad">
    <section class="l-page-ttl-wrapp m-red">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/orion_lock-opened.svg" />パスワードのリセットの確認</h5>
            </div>
        </div>
    </section>

    <div class="l-page-white pad">

        <div class="flex-center">
            <p>
                パスワードがリセットされました。@Html.ActionLink("ここをクリックしてログイン", "Login", "Account", routeValues:=Nothing, htmlAttributes:=New With {Key .id = "loginLink", .class = "under"})してください
            </p>
        </div>
    </div><!-- /l-page_white -->
</div><!-- /l-page-wrapp -->
