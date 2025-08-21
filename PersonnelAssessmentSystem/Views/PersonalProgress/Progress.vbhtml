@ModelType PersonalProgressPageViewModel

<div class="l-page-wrapp">

    @Html.Partial("Headers/_SelfProgressManagement")

    <div class="l-page-white">

        @Html.Partial("Parts/_BreadCrumb")

        <section class="l-contents-wrapp">

            @Html.Partial("_MessagePartial")

            <div class="l-year">
                @Using Html.CustomBeginForm("Progress", "PersonalProgress", method:=FormMethod.Get)
                    @<div class="flex-center">
                        @Html.Hidden("userSEQ", Model.UserSEQ)
                        @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:="-")
                        @MyFormHelper.CustomSubmit("検索")
                    </div>
                End Using
            </div>

            @If Model.exists Then
                @<div class="l-attention-box">
                    ステージ<span>@Model.Progress.ステージ名</span>
                    @If Model.Progress.個人ランク表示フラグ Then
                        @<p style="display:inline">ランク</p>@<span>@Model.Progress.ランク</span>
                    End If
                </div>
                @<div class="l-top-process">
                    @Html.Partial("PersonalProgress/_PersonalProgress", Model.Progress)
                </div>
            Else
                @<div Class="flex-center">
                    評価がありません。
                </div>
            End If

            <div class="flex-center l-buttons-wrapp">
                @Url.ButtonReturn()
            </div>
        </section>
    </div>
</div>


@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script>
        $(function () {
            submitAction.setLoadingAndSubmit();
        });
    </script>
End Section
