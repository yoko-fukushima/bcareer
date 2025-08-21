@Imports PersonnelAssessmentSystem.IdentityExtension
@Imports Microsoft.AspNet.Identity

<section class="l-contents-wrapp">
    <div class="l-top-hello">
        <div class="l-top-hello_text">
            <h5>こんにちは、@User.Identity.GetName さん！</h5>
            <p>
                さあ、仕事の計画を立てて効率的にすすめましょう。
            </p>
        </div>
        <div class="l-top-hello_img">
            <img src="/img/illust-hello.png" />
        </div>
    </div>
</section>