@ModelType GeneralCareerPathViewModel

<div class="panel-group">
    @Code
        Dim targetStage As Object = Nothing
        Dim classS As String = ""
        Dim style As String = ""
        For Each stage In Model.CareerPath.キャリアパス.ステージ一覧
            If stage.ステージコード.ToString() = Model.StageChoose Then
                targetStage = stage
                classS = "s" + stage.ステージコード.ToString
                If stage.ステージコード = Model.CareerPath.期初ステージ Then
                    classS += " is-show"
                End If
                style = If(Model.CareerPath.キャリアパス.ステージ一覧.IndexOf(stage) = 0, "display: block;", "")
                Exit For
            End If
        Next
    End Code
    @If targetStage IsNot Nothing Then
        @<div class="l-stageinfo @classS panel" style="@style">

            @If Model.CareerPath.キャリアパス.表示設定.ステージ名表示 Then
                @<h4>@targetStage.ステージ名</h4>
            End If

            <div class="l-stageinfo-cont">
                <table>
                    @If Model.CareerPath.キャリアパス.表示設定.役割_責任表示 Then
                        @<tr>
                            <th>役割・責任</th>
                            <td>@targetStage.役割_責任</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.理念共感表示 Then
                        @<tr>
                            <th>理念共感</th>
                            <td>@targetStage.理念共感</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.業務表示 Then
                        @<tr>
                            <th>具体的なスキル例</th>
                            <td>@targetStage.業務</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.コンピテンシー表示 Then
                        @For Each competency In targetStage.コンピテンシー一覧
                            @if competency.コンピテンシー項目Id IsNot Nothing Then
                                @<tr>
                                    <th>@competency.項目名</th>
                                    <td>@competency.定義</td>
                                </tr>
                            End If
                        Next
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.求める成果表示 Then
                        @<tr>
                            <th>求める成果</th>
                            <td>@targetStage.求める成果</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.ステージを卒業する状態表示 Then
                        @<tr>
                            <th>ステージを卒業する状態</th>
                            <td>@targetStage.ステージを卒業する状態</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.期間表示 Then
                        @<tr>
                            <th>習得標準期間</th>
                            <td>@targetStage.標準期間</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.想定年齢表示 Then
                        @<tr>
                            <th>想定年齢表示</th>
                            <td>@targetStage.想定年齢</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.プレマネ比表示 Then
                        @<tr>
                            <th>プレマネバランス</th>
                            <td>@targetStage.プレマネ比</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.拡張1表示 Then
                        @<tr>
                            <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル1</th>
                            <td>@targetStage.拡張1</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.拡張2表示 Then
                        @<tr>
                            <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル2</th>
                            <td>@targetStage.拡張2</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.拡張3表示 Then
                        @<tr>
                            <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル3</th>
                            <td>@targetStage.拡張3</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.拡張4表示 Then
                        @<tr>
                            <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル4</th>
                            <td>@targetStage.拡張4</td>
                        </tr>
                    End If

                    @If Model.CareerPath.キャリアパス.表示設定.拡張5表示 Then
                        @<tr>
                            <th>@Model.CareerPath.キャリアパス.表示設定.拡張タイトル5</th>
                            <td>@targetStage.拡張5</td>
                        </tr>
                    End If
                </table>
            </div>
        </div>
    End If
</div>
