<section class="l-contents-wrapp">
    <div class="l-top-others">
        <div class="l-top-ttl-wrapp">
            <h3 class="m-topnews">
                <img src="/img/svg/contact-2784_782fa6ba-ef00-437a-abea-9df29a89499a.svg" />
                他者を評価する
            </h3>
        </div>
        <div class="l-wrapp-colomn2">
            <div class="btn-banner blue">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_TARGET})">
                    <img src="/img/svg/flag-2822_10318957-0d35-4228-87ad-39528322ca83_w.svg" />
                    <p>目標管理を<br />承認する</p>
                    <img src="/img/illust-othes.png" />
                </a>
            </div>
            <div class="btn-banner blue">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_COMPETENCY})">
                    <img src="/img/svg/move-hand-1539_5430f9eb-95ff-4aaa-a59b-62a6acba5eee_w.svg" />
                    <p>コンピテンシーを<br />承認する</p>
                    <img src="/img/illust-othes.png" />
                </a>
            </div>
        </div>
        <div class="l-wrapp-colomn2 mar-t-30">
            <div class="btn-banner blue">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_COREVALUE})">
                    <img src="/img/svg/star-2849_a8bb1aa2-c6fb-42cb-9c24-7bee73d7b769.svg" />
                    <p>コアバリューを<br />承認する</p>
                    <img src="/img/illust-othes.png" />
                </a>
            </div>
            <div class="btn-banner blick">
                <a href="@Url.Action("CoreValueList", "CoreValue")">
                    <img src="/img/svg/star-2849_a8bb1aa2-c6fb-42cb-9c24-7bee73d7b769.svg" /><p>コアバリューを<br>評価する</p>
                    <img src="/img/illust-conpitency.png" />
                </a>
            </div>
        </div>
        <div class="l-wrapp-colomn2 mar-t-30">
            <div class="btn-banner blue">
                <a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_TOTAL})">
                    <img src="/img/svg/edit-1469_a4744fad-fda8-4efe-a217-4f9521002523.svg" />
                    <p>総合評価をする</p>
                    <img src="/img/illust-othes.png" />
                </a>
            </div>
            <div class="btn-banner blue">
                <a href="@Url.Action("ReviewerAll", "Reviewer")">
                    <img src="/img/svg/edit-1469_a4744fad-fda8-4efe-a217-4f9521002523.svg" />
                    <p>すべて表示する</p>
                    <img src="/img/illust-othes.png" />
                </a>
            </div>
        </div>
    </div>
</section>
