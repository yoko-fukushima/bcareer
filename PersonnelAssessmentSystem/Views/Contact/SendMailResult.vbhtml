@ModelType ContactSendMailViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-pink">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5>お問い合わせ確認</h5>
            </div>
        </div>
    </section>

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">
        <p class="mar-b-10 l-note">
            お問い合わせありがとうございます。<br />
            確認のため自動返信メールをお送りいたしました。
        </p>

        @Html.Partial("_MessagePartial")
        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
            @Url.Button("ホームへ戻る", "Index", "Home", clazz:="mar-l-20 red")
        </div>
    </section>
</div>
