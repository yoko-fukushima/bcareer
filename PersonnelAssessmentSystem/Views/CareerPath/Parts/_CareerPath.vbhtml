@ModelType CareerPathTablePageViewModel

<div class="l-crpath-table">
    <Table>
        <colgroup>
            <col class="col-arrow" style="width:150px;">
            <col class="col1" style="width:180px;">
            <col class="col2" style="width:265px;">
            <col class="col3" style="width:265px;">
            <col class="col4" style="width:265px;">
            <col class="col5" style="width:265px;">
            <col class="col6" style="width:265px;">
            <col class="col7" style="width:265px;">
            <col class="col8" style="width:265px;">
            <col class="col9" style="width:265px;">
            <col class="col10" style="width:265px;">
            <col class="col11" style="width:265px;">
            <col class="col12" style="width:265px;">
            <col class="col13" style="width:265px;">
            <col class="col14" style="width:265px;">
            <col class="col15" style="width:265px;">
            <col class="col16" style="width:265px;">
        </colgroup>
        <tbody id="table-body">
            @Code ViewBag.displayStageItemCount = 1 End Code

            @Html.Partial("Parts/_CareerPathStage")
            @Html.Partial("Parts/_CareerPathMedal")

            @For i = 0 To 16
                Select Case i
                    Case Model.CareerPathDisplayOrder.役割責任
                        @<tr Class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="役割責任">
                            @If Model.キャリアパス.表示設定.役割_責任表示 Then
                                @Html.Partial("Parts/_CareerPath_役割責任")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>

                    Case Model.CareerPathDisplayOrder.理念共感
                        @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="理念共感">
                            @If Model.キャリアパス.表示設定.理念共感表示 Then
                                @Html.Partial("Parts/_CareerPath_理念共感")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>

                    Case Model.CareerPathDisplayOrder.業務
                        @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="業務">
                            @If Model.キャリアパス.表示設定.業務表示 Then
                                @Html.Partial("Parts/_CareerPath_業務")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>

                    Case Model.CareerPathDisplayOrder.求める成果
                        @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="求める成果">
                            @If Model.キャリアパス.表示設定.求める成果表示 Then
                                @Html.Partial("Parts/_CareerPath_求める成果")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>

                    Case Model.CareerPathDisplayOrder.コンピテンシー
                        @<tr class="competency-table @If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="コンピテンシー">
                            @If Model.キャリアパス.表示設定.コンピテンシー表示 Then
                                @Html.Partial("Parts/_CareerPath_コンピテンシー")
                        End If
                        </tr>
                    Case Model.CareerPathDisplayOrder.ステージを卒業する状態
                        @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="ステージを卒業する状態">
                            @If Model.キャリアパス.表示設定.ステージを卒業する状態表示 Then
                                @Html.Partial("Parts/_CareerPath_ステージを卒業する状態")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>
                    Case Model.CareerPathDisplayOrder.組織での格付
                        @<tr class="tac @If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="組織での格付">
                            @If Model.キャリアパス.表示設定.組織での格付表示 Then
                                @Html.Partial("Parts/_CareerPath_組織での格付")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>
                    Case Model.CareerPathDisplayOrder.習得標準期間
                        @<tr class="tac @If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="習得標準期間">
                            @If Model.キャリアパス.表示設定.期間表示 Then
                                @Html.Partial("Parts/_CareerPath_習得標準期間")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>
                    Case Model.CareerPathDisplayOrder.想定年齢
                        @<tr class="tac @If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="想定年齢">
                            @If Model.キャリアパス.表示設定.想定年齢表示 Then
                                @Html.Partial("Parts/_CareerPath_想定年齢")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>
                    Case Model.CareerPathDisplayOrder.プレマネバランス
                        @<tr class="tac @If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="プレマネバランス">
                            @If Model.キャリアパス.表示設定.プレマネ比表示 Then
                                @Html.Partial("Parts/_CareerPath_プレマネバランス")
                                @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                        </tr>

                    Case Model.CareerPathDisplayOrder.年収
                            @<tr class="tac @If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="年収">
                                @If Model.キャリアパス.表示設定.年収レンジ表示 Then
                                    @Html.Partial("Parts/_CareerPath_年収")
                                    @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                            </tr>

                    Case Model.CareerPathDisplayOrder.拡張1
                            @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="拡張1">
                                @If Model.キャリアパス.表示設定.拡張1表示 Then
                                    @Html.Partial("Parts/_CareerPath_拡張1")
                                    @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                            </tr>

                    Case Model.CareerPathDisplayOrder.拡張2
                            @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="拡張2">
                                @If Model.キャリアパス.表示設定.拡張2表示 Then
                                    @Html.Partial("Parts/_CareerPath_拡張2")
                                    @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                            </tr>

                    Case Model.CareerPathDisplayOrder.拡張3
                            @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="拡張3">
                                @If Model.キャリアパス.表示設定.拡張3表示 Then
                                    @Html.Partial("Parts/_CareerPath_拡張3")
                                    @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                            </tr>

                    Case Model.CareerPathDisplayOrder.拡張4
                            @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="拡張4">
                                @If Model.キャリアパス.表示設定.拡張4表示 Then
                                    @Html.Partial("Parts/_CareerPath_拡張4")
                                    @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                            </tr>

                    Case Model.CareerPathDisplayOrder.拡張5
                            @<tr class="@If ViewBag.displayStageItemCount Mod 2 = 0 Then @<text>t-greycell</text> End If" data-id="拡張5">
                                @If Model.キャリアパス.表示設定.拡張5表示 Then
                                    @Html.Partial("Parts/_CareerPath_拡張5")
                                    @Code ViewBag.displayStageItemCount += 1 End Code
                        End If
                            </tr>
                End Select
            Next
        </tbody>
    </Table>
           
    <input id="partial_役割責任" type="hidden" name="numberOrderList.役割責任">
    <input id="partial_理念共感" type="hidden" name="numberOrderList.理念共感">
    <input id="partial_業務" type="hidden" name="numberOrderList.業務">
    <input id="partial_求める成果" type="hidden" name="numberOrderList.求める成果">
    <input id="partial_コンピテンシー" type="hidden" name="numberOrderList.コンピテンシー">
    <input id="partial_ステージを卒業する状態" type="hidden" name="numberOrderList.ステージを卒業する状態">

    <input id="partial_組織での格付" type="hidden" name="numberOrderList.組織での格付">
    <input id="partial_習得標準期間" type="hidden" name="numberOrderList.習得標準期間">
    <input id="partial_想定年齢" type="hidden" name="numberOrderList.想定年齢">
    <input id="partial_プレマネバランス" type="hidden" name="numberOrderList.プレマネバランス">
    <input id="partial_年収" type="hidden" name="numberOrderList.年収">
    <input id="partial_拡張1" type="hidden" name="numberOrderList.拡張1">

    <input id="partial_拡張2" type="hidden" name="numberOrderList.拡張2">
    <input id="partial_拡張3" type="hidden" name="numberOrderList.拡張3">
    <input id="partial_拡張4" type="hidden" name="numberOrderList.拡張4">
    <input id="partial_拡張5" type="hidden" name="numberOrderList.拡張5">
</div>
