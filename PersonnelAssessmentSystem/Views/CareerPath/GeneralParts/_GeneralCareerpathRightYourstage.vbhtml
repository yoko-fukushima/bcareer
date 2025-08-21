@ModelType GeneralCareerPathViewModel

@Code
    ViewBag.careerpathStageCode = Model.CareerPath.期初ステージ
End Code

@If Model.CareerPath.期初ステージ > Model.CareerPath.キャリアパス.ステージ一覧.Count Then
    @<div Class="l-yourstage">
        <h4> あなたは<span>Stage@(Model.CareerPath.期初ステージ)</span>です。</h4>
        <div Class="m-statas">
            <div Class="m-statas-img">
                @Html.Partial("GeneralParts/_CareerpathGetStageImage")
            </div>
            <p> Stage@(Model.CareerPath.期初ステージ)は定義されていません。</p>
        </div>
    </div>  Else
    @<div Class="l-yourstage">
        <h4> あなたは<span>@(Model.CareerPath.期初ステージタイトル)</span>です。</h4>
        <div Class="m-statas">
            <div Class="m-statas-img">
                @Html.Partial("GeneralParts/_CareerpathGetStageImage")
            </div>

            @If Model.CareerPath.キャリアパス.表示設定.個人_組織での格付表示 And Not String.IsNullOrWhiteSpace(Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).組織での格付) Then
                @<p>役職：<span>@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).組織での格付</span></p>
            End If
        </div>
        <div Class="m-statas-info">
            <Table cellpadding="0" cellspacing="0" style="table-layout: fixed; word-wrap: break-word;">

                @If Model.CareerPath.キャリアパス.表示設定.個人_ステージ名表示 Then
                    @<tr>
                        <th>ステージ名</th>
                        <td>@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).ステージ名</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_役割_責任表示 Then
                    @<tr>
                        <th>役割・責任</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).役割_責任</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_理念共感表示 Then
                    @<tr>
                        <th>理念共感</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).理念共感</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_業務表示 Then
                    @<tr>
                        <th>具体的なスキル例</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).業務</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_コンピテンシー表示 Then
                    @For Each competency In Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).コンピテンシー一覧
                        @if competency.コンピテンシー項目Id IsNot Nothing Then
                            @<tr>
                                <th>@competency.項目名</th>
                                <td class="t-pre">@competency.定義</td>
                            </tr>
                        End If
                    Next
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_求める成果表示 Then
                    @<tr>
                        <th>求める成果</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).求める成果</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_ステージを卒業する状態表示 Then
                    @<tr>
                        <th>ステージを卒業する状態</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).ステージを卒業する状態</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_期間表示 Then
                    @<tr>
                        <th>習得標準機間</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).標準期間</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_想定年齢表示 Then
                    @<tr>
                        <th>想定年齢</th>
                        <td>@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).想定年齢</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_プレマネ比表示 Then
                    @<tr>
                        <th>プレマネバランス</th>
                        <td>@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).プレマネ比</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_年収レンジ表示 Then
                    @<tr>
                        <th>年収</th>
                        <td>
                            @Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).年収レンジ
                            <br />
                            @Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).年収備考
                        </td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_拡張1表示 Then
                    @<tr>
                        <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル1</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).拡張1</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_拡張2表示 Then
                    @<tr>
                        <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル2</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).拡張2</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_拡張3表示 Then
                    @<tr>
                        <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル3</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).拡張3</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_拡張4表示 Then
                    @<tr>
                        <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル4</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).拡張4</td>
                    </tr>
                End If

                @If Model.CareerPath.キャリアパス.表示設定.個人_拡張5表示 Then
                    @<tr>
                        <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル5</th>
                        <td class="t-pre">@Model.CareerPath.キャリアパス.ステージ一覧(Model.CareerPath.期初ステージ - 1).拡張5</td>
                    </tr>
                End If
            </Table>
        </div>
    </div>
End If
