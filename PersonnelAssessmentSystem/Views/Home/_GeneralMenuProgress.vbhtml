@ModelType HomeViewModel

<section class="l-contents-wrapp">
    <div class="l-top-process">
        <div class="l-top-ttl-wrapp">
            <h3>
                <img src="/img/svg/user-address-2736_fae25acb-1ba4-4da0-9734-fa4e5f3add30.svg" />自分を評価する
            </h3>
        </div>

        <div class="l-greenbox">
            <div class="l-top-process_in">
                <div class="l-top-process_text">
                    <h5><img src="/img/svg/refresh-document-3905_a9eddcc2-79c4-4ed6-b059-61ddce65bb62.svg" />進捗管理</h5>
                </div>
                <div class="l-top-process_img">
                    <img src="/img/illust-process.png" />
                </div>
            </div>
            <div Class="t-white-wrapp">
                @If Model.Progress IsNot Nothing Then
                    @Html.Partial("PersonalProgress/_PersonalProgress", Model.Progress)
                Else
                    @If Model.CareerPath IsNot Nothing Then
                        @<text>「@(Model.CareerPath.キャリアパスタイトル)」の評価が開始されていません。</text>
                    Else
                        @<text> 評価が開始されていません。</text>
                    End If

                End If
            </div>
            <div class="btn-lined">
                <a href="@Url.Action("Progress", "PersonalProgress", New With {Model.CareerPathId, Model.UserSEQ})">過去の年号を見る</a>
            </div>
        </div>
</section>