@ModelType RemandViewModel

<div class="l-page-wrapp notoppad">

    <section class="l-page-ttl-wrapp m-blue">
        <div class="l-page-ttl_in">
            <div class="l-page-ttl_text">
                <h5><img src="/img/svg/star-2849_a8bb1aa2-c6fb-42cb-9c24-7bee73d7b769.svg" />目標管理・コンピテンシーの評価</h5>
            </div>
            <div class="l-page-ttl_img_reg">
                <img src="/img/illust-conpitency.png" />
            </div>
        </div>
    </section>

    <div class="mar-t-20">
        @Html.Partial("Parts/_BreadCrumb")
    </div>

    <section class="l-contents-wrapp">

        @Html.Partial("_MessagePartial")

        <h6 class="l-page-subttl bg-grey">
            差し戻し
        </h6>

        @Using Html.CustomBeginForm("Remand", "Notification", id:="save-form")

            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.手続き種別)
            @Html.HiddenFor(Function(m) m.AssessmentEmployeeId)
            @Html.HiddenFor(Function(m) m.Half)
            @<text>
                @Html.ComponentDisplayTextFor(Function(m) m.シート名, clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentDisplayTextFor(Function(m) m.通知対象者名, clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextAreaFor(Function(m) m.コメント, clazz:="w100", clazzInputWrapp:="half", clazzLabel:="half", rows:=10)

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("差し戻しする", "", id:="save-button", clazz:="red mar-l-20")
                </div>
            </text>
        End Using
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/notification/remand.js" charset="UTF-8"></script>
End Section

