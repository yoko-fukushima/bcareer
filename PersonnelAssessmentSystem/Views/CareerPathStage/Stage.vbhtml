@ModelType CareerPathStagePageViewModel

@Code
    ViewBag.IsAdminPage = True
    ViewBag.CareerPathTagActive = 1
    ViewBag.CareerPathStageTagActive = 2
End Code

<div class="l-page-wrapp notoppad">

    @Html.Partial("Headers/_CareerPathSetting")

    @Html.Partial("Parts/_BreadCrumb")

    <h6 class="l-page-subttl">キャリアパス設定</h6>

    @Using Html.CustomBeginForm("Stage", "CareerPathStage", method:=FormMethod.Get, id:="careerpath-select-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, clazz:="combobox")
            @Url.ButtonJS("検索", "", clazz:="btn-default mar-l-40")
        </div>
    End Using

    @Html.Partial("CareerPath/_CareerPathTabPartial", Model.CareerPathId)
    @Html.Partial("CareerPath/_CareerPathStageTabPartial", Model.CareerPathId)

    <section class="l-contents-wrapp">

        <div class="l-midashi">
            <p>@Model.キャリアパスタイトル</p>
        </div>

        <div class="wrapper-stage-nav">
            @For x As Integer = 1 To Model.ステージ数
                @<a onclick="page.stageLink(@x)" class="stage-nav @If x = Model.ステージ.ステージコード Then @<text>active</text> End If">@x</a>
            Next
        </div>

        @Using Html.CustomBeginForm("Stage", "CareerPathStage")
            @Html.AntiForgeryToken()
            @Html.HiddenFor(Function(m) m.CareerPathId)
            @Html.HiddenFor(Function(m) m.ステージ.ステージコード)
            @Html.HiddenFor(Function(m) m.TabIndex, New With {.id = "tabIndex"})
            @Html.HiddenFor(Function(m) m.EvalCountSetting)

            @<text>
                <div class="wrapper-tab">
                    <div id="tab-stage-button" class="tab">
                        ステージ内容
                    </div>
                    <div id="tab-competency-button" class="tab">
                        コンピテンシー
                    </div>
                    <div id="tab-weight-button" class="tab">
                        ウエイト
                    </div>
                    <div id="tab-notification-button" class="tab">
                        通知書設定
                    </div>
                </div>

                <div id="tab-stage">
                    @Html.ComponentTextBoxFor(Function(m) m.ステージ.ステージタイトル, clazz:="w100")
                    @If Model.表示設定.ステージ名表示 Then
                        @Html.ComponentTextBoxFor(Function(m) m.ステージ.ステージ名, clazz:="w100")
                    End If

                    @If Model.表示設定.役割_責任表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.役割_責任, rows:=10, clazz:="w100")
                    End If

                    @If Model.表示設定.理念共感表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.理念共感, rows:=5, clazz:="w100")
                    End If

                    @If Model.表示設定.求める成果表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.求める成果, rows:=5, clazz:="w100")
                    End If

                    @If Model.表示設定.業務表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.業務, rows:=10, clazz:="w100")
                    End If

                    @If Model.表示設定.組織での格付表示 Then
                        @Html.ComponentDropDownListFor(Function(m) m.ステージ.役職Id, Model.役職一覧, optionlLabel:="選択してください", clazz:="w100")
                    End If

                    @If Model.表示設定.想定年齢表示 Then
                        @Html.ComponentTextBoxFor2(Function(m) m.ステージ.想定年齢下限, Function(m) m.ステージ.想定年齢上限, customLabel:="想定年齢", middleString:="歳～", endString:="歳", clazz:="quater")
                    End If

                    @If Model.表示設定.期間表示 Then
                        @Html.ComponentTextBoxFor2(Function(m) m.ステージ.期間下限, Function(m) m.ステージ.期間上限, customLabel:="標準期間", middleString:="年～", endString:="年", clazz:="quater")
                    End If

                    @If Model.表示設定.年収レンジ表示 Then
                        @Html.ComponentTextBoxFor2(Function(m) m.ステージ.年収レンジ下限, Function(m) m.ステージ.年収レンジ上限, customLabel:="年収レンジ", middleString:="万円～", endString:="万円", clazz:="quater delimiter-yen")
                        @Html.ComponentTextBoxFor(Function(m) m.ステージ.年収備考, clazz:="w100")
                    End If

                    @If Model.表示設定.プレマネ比表示 Then
                        @Html.ComponentDropDownListFor(Function(m) m.ステージ.プレマネ比_プレ, Model.プレマネ比一覧, optionlLabel:=Nothing, clazz:="w100")
                    End If

                    @If Model.表示設定.ステージを卒業する状態表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.ステージを卒業する状態, rows:=5, clazz:="w100")
                    End If

                    @If Model.表示設定.拡張1表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.拡張1, cols:=2, clazz:="w100", labelName:=Model.拡張タイトル1)
                    End If

                    @If Model.表示設定.拡張2表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.拡張2, cols:=2, clazz:="w100", labelName:=Model.拡張タイトル2)
                    End If

                    @If Model.表示設定.拡張3表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.拡張3, cols:=2, clazz:="w100", labelName:=Model.拡張タイトル3)
                    End If

                    @If Model.表示設定.拡張4表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.拡張4, cols:=2, clazz:="w100", labelName:=Model.拡張タイトル4)
                    End If

                    @If Model.表示設定.拡張5表示 Then
                        @Html.ComponentTextAreaFor(Function(m) m.ステージ.拡張5, cols:=2, clazz:="w100", labelName:=Model.拡張タイトル5)
                    End If
                </div>

                <div id="tab-competency">
                    @Code Dim indexC = 0 End code
                    @For indexC = 0 To Model.ステージ.コンピテンシー一覧.Count - 1
                        @Html.HiddenFor(Function(m) m.ステージ.コンピテンシー一覧(indexC).コンピテンシーNo)
                        @Html.ComponentDropDownListFor(
                              Function(m) Model.ステージ.コンピテンシー一覧(indexC).コンピテンシー項目Id,
                              FormatUtil.ConvertList(Model.コンピテンシー一覧, Model.ステージ.コンピテンシー一覧(indexC).コンピテンシー項目Id),
                              clazz:="combobox",
                              clazzLabel:="half",
                              clazzInputWrapp:="half",
                              label:=String.Format("コンピテンシー{0}", indexC + 1))
                    Next
                </div>

                <div id="tab-weight">
                    @If Model.評価対象.目標管理評価回数 = G.MAX_TARGET_EVALUATION_COUNT Then
                        @Html.ComponentTextBoxFor(Function(m) m.ステージ.ウェイト.個人目標_上期_ウェイト, clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100", id:="first-half-weight")
                    End If
                    @Html.ComponentTextBoxFor(Function(m) m.ステージ.ウェイト.個人目標_下期_ウェイト, clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100", id:="second-half-weight")
                    @If Model.評価対象.コンピテンシー評価フラグ Then
                        @Html.ComponentTextBoxFor(Function(m) m.ステージ.ウェイト.コンピテンシー_ウェイト, clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100", id:="competency-weight")
                    End If
                    @If Model.評価対象.コアバリュー評価フラグ Then
                        @Html.ComponentTextBoxFor(Function(m) m.ステージ.ウェイト.コアバリュー_ウェイト, clazzInputWrapp:="half", clazzLabel:="half", clazz:="w100", id:="core-value-weight")
                    End If
                </div>

                <div id="tab-notification">
                    <div class="tab-header">
                        <h3 class="tab-title">昇給・賞与通知書</h3>
                        <input type="hidden" id="operation" name="operation" value="" />
                        <input type="hidden" id="optionTab4" name="optionTab4" value="" />
                        <button class="tab-button" id="promo-download-pdf-button">▶ プレビュー</button>
                    </div>
                    <div class="tab-content">
                        <div class="selection-container">
                            <div class="selection-box">
                                <p class="selection-title">項目候補</p>
                                <select id="leftListFirst" multiple class="selection-list">
                                    @For Each item In Model.ListNoticePromo
                                        @<option value=@item.ValueString>@item.DisplayName</option>
                                    Next
                                </select>
                            </div>
                            <div class="button-group">
                                <button type="button" class="arrow-button" id="button-right-first">▶</button>
                                <button type="button" class="arrow-button" id="button-left-first">◀</button>
                            </div>
                            <div class="selection-box">
                                <p class="selection-title">表示内容</p>
                                <select id="rightListFirst" multiple class="selection-list" name="RightListFirst">
                                    @For Each item In Model.ListSettingNoticePromo
                                        @<option value=@item.ValueString>@item.DisplayName</option>
                                    Next
                                </select>
                                <select multiple id="rightListFirstText" name="RightListFirstText" style="display: none"></select>
                            </div>
                        </div>
                    </div>
                    <hr style="margin:40px">
                    <div class="tab-header">
                        <h3 class="tab-title">賞与支給通知書</h3>
                        <button class="tab-button" id="bonus-download-pdf-button">▶ プレビュー</button>
                    </div>
                    <div class="tab-content">
                        <div class="selection-container">
                            <div class="selection-box">
                                <p class="selection-title">項目候補</p>
                                <select id="leftListSecond" multiple class="selection-list">
                                    @For Each item In Model.ListNoticeBonus
                                        @<option value=@item.ValueString>@item.DisplayName</option>
                                    Next
                                </select>
                            </div>
                            <div class="button-group">
                                <button type="button" class="arrow-button" id="button-right-second">▶</button>
                                <button type="button" class="arrow-button" id="button-left-second">◀</button>
                            </div>
                            <div class="selection-box">
                                <p class="selection-title">表示内容</p>
                                <select id="rightListSecond" multiple class="selection-list" name="rightListSecond">
                                    @For Each item In Model.ListSettingNoticeBonus
                                        @<option value=@item.ValueString>@item.DisplayName</option>
                                    Next
                                </select>
                                <select multiple id="rightListSecondText" name="RightListSecondText" style="display: none"></select>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="flex-center l-buttons-wrapp">
                    @Url.ButtonReturn()
                    @Url.ButtonJS("設定する", "", id:="save-button", clazz:="mar-l-20 red")
                </div>
            </text>
        End Using
    </section>
</div>

<link rel="stylesheet" type="text/css" href="~/Content/stage.css">
@section Scripts
    @Scripts.Render("~/bundles/jqueryval")
    <script src="~/Scripts/page/careerpath-stage/stage.js" charset="UTF-8"></script>
End Section


