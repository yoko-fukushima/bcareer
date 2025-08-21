@ModelType DynamicAllowancePageViewModel
@Code
    ViewBag.IsAdminPage = True
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    @Html.Partial("_MessagePartial")

    <section>
        <h6 class="l-page-subttl">業務（ステージ連動）手当の設定</h6>
    </section>

    @Using Html.CustomBeginForm("DynamicAllowance", "Payment", id:="save-form")
        @Html.AntiForgeryToken()
        @Html.HiddenFor(Function(m) m.Allowance.Id)
        @Html.HiddenFor(Function(m) m.Allowance.CareerPathId)

        @<text>
            <section>
                <div class="l-slimtable-wrapp">
                    @Html.ComponentTextBoxFor(Function(m) m.Allowance.連動手当名, clazzLabel:="half", clazzInputWrapp:="half")
                    @Html.ComponentTextBoxFor(Function(m) m.Allowance.労働基準時間, clazzLabel:="half", clazzInputWrapp:="half")
                    @Html.ComponentTextBoxFor2(Function(m) m.Allowance.時間外労働時間, Function(m) m.Allowance.割増率, middleString:="/　", clazzLabel:="half", clazzInputWrapp:="half", customLabel:="時間外労働時間/割増率１")
                    @Html.ComponentTextBoxFor2(Function(m) m.Allowance.時間外労働時間2, Function(m) m.Allowance.割増率2, middleString:="/　", clazzLabel:="half", clazzInputWrapp:="half", customLabel:="時間外労働時間/割増率2")
                </div>
            </section>

            <section class="l-contents-wrapp">
                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @If Model.Allowance.Id <> 0 Then
                        @Url.ButtonJS("削除する", "", id:="delete-button", clazz:="mar-l-20 black-dark")
                    End If
                    @Url.ButtonJS("保存する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </section>
        </text>
    End Using
</div><!-- /l-page-wrapp -->

@Using Html.CustomBeginForm("DeleteDynamicAllowance", "Payment", id:="delete-form")
    @Html.AntiForgeryToken()
    @Html.Hidden("id", Model.Allowance.Id)
End Using

@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/payment/daynamic-allowance.js" charset="UTF-8"></script>
End Section
