@ModelType ContactSendMailViewModel

@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">
    <section class="l-page-ttl-wrapp m-pink">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5>お問い合わせ</h5>
            </div>
        </div>
    </section>

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">

        @Html.Partial("_MessagePartial")

        <p class="mar-b-10 l-note">
            ご質問、ご相談などは下記フォームからお問い合わせください。<br />
            確認のため自動返信メールをお送りいたします。
        </p>

        @Using Html.CustomBeginForm("SendMail", "Contact", id:="send-form")
            @Html.AntiForgeryToken()
            @Html.ComponentTextBoxFor(Function(m) m.会社名, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.お名前, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.お電話番号, clazz:="w100")
            @Html.ComponentTextBoxFor(Function(m) m.メールアドレス, clazz:="w100")
            @Html.ComponentTextAreaFor(Function(m) m.お問い合わせ内容, clazz:="w100", rows:=10)

            @<div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
                @Url.ButtonJS("メールを送信する", "", id:="send-button", clazz:="mar-l-20 red")
            </div>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/contact/send-mail.js" charset="UTF-8"></script>
End Section
