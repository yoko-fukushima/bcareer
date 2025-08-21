@ModelType StaticAllowancePageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <section class="l-contents-wrapp">

        @Html.Partial("_MessagePartial")

        <h6 class="l-page-subttl">固定手当の設定</h6>

        @Using Html.CustomBeginForm("StaticAllowance", "Payment", id:="save-form")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.Allowance.Id)
            @Html.HiddenFor(Function(m) m.Allowance.CareerPathId)

            @<text>
                @Html.ComponentTextBoxFor(Function(m) m.Allowance.固定手当名, clazzInputWrapp:="half", clazzLabel:="half")
                @Html.ComponentTextBoxFor(Function(m) m.Allowance.手当金額, clazzInputWrapp:="half", clazzLabel:="half", clazz:="delimiter-yen")
            </text>
        End Using

        @Using Html.CustomBeginForm("DeleteStaticAllowance", "Payment", id:="delete-form")
            @Html.AntiForgeryToken()
            @Html.Hidden("id", Model.Allowance.Id)
        End Using

        <div class="flex-center l-buttons-wrapp">
            @Url.ButtonReturn()
            @If Model.Allowance.Id <> 0 Then
                @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
            End If
            @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
        </div>
    </section>
</div>

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/static-allowance.js" charset="UTF-8"></script>
End Section
