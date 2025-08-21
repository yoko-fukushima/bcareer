@Code
    ViewData("Title") = "Manual Download Table"
    Dim isAdminPermission As Boolean = HttpContext.Current.Session("IsAdminPermission")
End Code
<div class="l-page-wrapp notoppad">
    @If PolicyUtil.IsAdmin() OrElse isAdminPermission Then
        @Code
            ViewBag.IsAdminPage = True
        End Code
    ElseIf PolicyUtil.IsGeneral() AndAlso Not isAdminPermission Then
        @Code
            ViewBag.IsAdminPage = True
        End Code
    Else
        @Code
            ViewBag.IsGuest = True
        End Code
    End If

    <div class="l-middle-wrapp">
        <div class="title" style="margin-bottom: 20px">
            <h1 class="table-title-small">マニュアルダウンロード</h1>
        </div>
        <table class="t-employeelist" style="text-align: center">
            <thead>
                <tr>
                    <th>No</th>
                    <th>マニュアル名</th>
                    <th>更新日</th>
                    <th>容量</th>
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @If (PolicyUtil.IsAdmin()) OrElse (isAdminPermission = True) Then
                    @<tr>
                        <td>1</td>
                        <td>社員用マニュアル</td>
                        <td>2023/10/05</td>
                        <td>5.5MB</td>
                        <td>
                            <a href="@Url.Action("ManualDownloadGeneral", "Home")">
                                <i Class="fa-solid fa-download"></i>
                            </a>
                        </td>
                    </tr>
                    @<tr>
                        <td>2</td>
                        <td>管理者用マニュアル</td>
                        <td>2023/10/05</td>
                        <td>9.8MB</td>
                        <td>
                            <a href="@Url.Action("ManualDownloadAdmin", "Home")">
                                <i Class="fa-solid fa-download"></i>
                            </a>
                        </td>
                    </tr>
                ElseIf (PolicyUtil.IsGeneral()) OrElse (isAdminPermission = False) Then
                    @<tr>
                        <td>1</td>
                        <td>社員用マニュアル</td>
                        <td>2023/10/05</td>
                        <td>5.5MB</td>
                        <td>
                            <a href="@Url.Action("ManualDownloadGeneral", "Home")">
                                <i Class="fa-solid fa-download"></i>
                            </a>
                        </td>
                    </tr>
                End If
            </tbody>
        </table>
    </div>
    <div class="l-middle-wrapp">
        @If (PolicyUtil.IsAdmin()) OrElse (isAdminPermission = True) Then
            @<div Class="l-middle-wrapp">
                <div class="title" style="margin-bottom:20px">
                    <h1 class="table-title-small">動画マニュアル</h1>
                </div>
                <Table Class="t-employeelist" style="text-align: center">
                    <thead>
                        <tr>
                            <th width="5%">No</th>
                            <th width="25%">カテゴリ</th>
                            <th width="35%">マニュアル名</th>
                            <th width="15%">更新日</th>
                            <th width="10%">再生時間</th>
                            <th width="10%"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>1</td>
                            <td rowspan="2">【1】初期設定</td>
                            <td>１．ユーザー登録</td>
                            <td>2023/11/16</td>
                            <td>1:27</td>
                            <td>
                                <a href="https://vimeo.com/885033571/648dfb43a4?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>2</td>
                            <td>２．ログイン後の画面説明</td>
                            <td>2023/11/16</td>
                            <td>4:25</td>
                            <td>
                                <a href="https://vimeo.com/885034024/65ba8f1d58?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>3</td>
                            <td>【2】目標の作成</td>
                            <td>３．目標の作成方法</td>
                            <td>2023/11/16</td>
                            <td>5:20</td>
                            <td>
                                <a href="https://vimeo.com/885034534/1a4e2d8f9c?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>4</td>
                            <td rowspan="2" class="red-text">【2】目標の作成と評価<br>（評価者向け / 評価実施ごとに行う）</td>
                            <td class="red-text">４．目標の承認方法</td>
                            <td>2023/11/16</td>
                            <td>4:38</td>
                            <td>
                                <a href="https://vimeo.com/885034673/54a16372f1?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>5</td>
                            <td class="red-text">５．目標の評価方法～１次評価者の方～</td>
                            <td>2023/11/16</td>
                            <td>4:02</td>
                            <td>
                                <a href="https://vimeo.com/885035110/3c78acf23a?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>6</td>
                            <td rowspan="3">【3】目標の自己評価</td>
                            <td>５．目標の評価方法～一般の方～</td>
                            <td>2023/11/16</td>
                            <td>5:03</td>
                            <td>
                                <a href="https://vimeo.com/885125416/c77ae08670?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>7</td>
                            <td>５．コンピテンシーの評価方法～一般の方～</td>
                            <td>2023/11/16</td>
                            <td>3:38</td>
                            <td>
                                <a href="https://vimeo.com/885035571/802ad4cdf6?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>8</td>
                            <td>６．コアバリューの評価方法～一般の方～</td>
                            <td>2023/11/16</td>
                            <td>2:11</td>
                            <td>
                                <a href="https://vimeo.com/885036039/ed92ab75c6?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>9</td>
                            <td rowspan="3" class="red-text">【3】年間評価<br>（評価者向け / 1年に1度）</td>
                            <td class="red-text">６．コンピテンシーの評価方法～1次評価者の方～</td>
                            <td>2023/11/16</td>
                            <td>3:22</td>
                            <td>
                                <a href="https://vimeo.com/885035721/ab593c1a53?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>10</td>
                            <td class="red-text">７．コアバリューの評価方法～1次評価者の方～</td>
                            <td>2023/11/16</td>
                            <td>1:42</td>
                            <td>
                                <a href="https://vimeo.com/885036219/0010e8fc62?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                    </tbody>
                </Table>
            </div>
        ElseIf (PolicyUtil.IsGeneral()) OrElse (isAdminPermission = False) Then
            @<div Class="l-middle-wrapp">
                <div class="title" style="margin-bottom:20px">
                    <h1 class="table-title-small">動画マニュアル</h1>
                </div>
                <div>
                    <h1 class="table-title-general">【一般ユーザー向け】</h1>
                </div>
                <Table Class="t-employeelist" style="text-align: center">
                    <thead>
                        <tr>
                            <th> No</th>
                            <th width="16%"> カテゴリ</th>
                            <th width="16%"> マニュアル名</th>
                            <th> 更新日</th>
                            <th> 再生時間</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>1</td>
                            <td rowspan="2">【１】初期設定</td>
                            <td> ユーザー登録</td>
                            <td>2023/11/16</td>
                            <td>1:27</td>
                            <td>
                                <a href="https://vimeo.com/885033571/648dfb43a4?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>2</td>
                            <td> ログイン後の画面説明</td>
                            <td>2023/11/16</td>
                            <td>4:25</td>
                            <td>
                                <a href="https://vimeo.com/885034024/65ba8f1d58?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>3</td>
                            <td>【２】目標の作成</td>
                            <td> 目標の作成方法</td>
                            <td>2023/11/16</td>
                            <td>5:20</td>
                            <td>
                                <a href="https://vimeo.com/885034534/1a4e2d8f9c?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>4</td>
                            <td rowspan="3">【３】目標の自己評価</td>
                            <td> 目標の評価方法</td>
                            <td>2023/11/16</td>
                            <td>5:03</td>
                            <td>
                                <a href="https://vimeo.com/885125416/c77ae08670?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>5</td>
                            <td> コンピテンシーの評価方法</td>
                            <td>2023/11/16</td>
                            <td>3:38</td>
                            <td>
                                <a href="https://vimeo.com/885035571/802ad4cdf6?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>6</td>
                            <td> コアバリューの評価方法</td>
                            <td>2023/11/16</td>
                            <td>2:11</td>
                            <td>
                                <a href="https://vimeo.com/885036039/ed92ab75c6?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                    </tbody>
                </Table>
            </div>
            @<div Class="l-middle-wrapp">
                <div>
                    <h1 class="table-title-small">動画マニュアル</h1>
                </div>
                <div class="title" style="margin-bottom: 20px">
                    <h1 class="table-title-reviewer">【1次評価者向け】</h1>
                </div>
                <Table Class="t-employeelist" style="text-align: center">
                    <thead>
                        <tr>
                            <th> No</th>
                            <th width="16%"> カテゴリ</th>
                            <th width="16%"> マニュアル名</th>
                            <th> 更新日</th>
                            <th> 再生時間</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>1</td>
                            <td rowspan="2">【１】初期設定</td>
                            <td> ユーザー登録</td>
                            <td>2023/11/16</td>
                            <td>1:30</td>
                            <td>
                                <a href="https://vimeo.com/885033571/648dfb43a4?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>2</td>
                            <td> ログイン後の画面説明</td>
                            <td>2023/11/16</td>
                            <td>4:25</td>
                            <td>
                                <a href="https://vimeo.com/885034024/65ba8f1d58?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>3</td>
                            <td rowspan="3">【２】目標の作成と評価（半年に１度）</td>
                            <td> 目標の作成方法</td>
                            <td>2023/11/16</td>
                            <td>5:20</td>
                            <td>
                                <a href="https://vimeo.com/885034534/1a4e2d8f9c?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>4</td>
                            <td> 目標の承認方法</td>
                            <td>2023/11/16</td>
                            <td>4:38</td>
                            <td>
                                <a href="https://vimeo.com/885034673/54a16372f1?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>5</td>
                            <td> 目標の評価方法</td>
                            <td>2023/11/16</td>
                            <td>4:02</td>
                            <td>
                                <a href="https://vimeo.com/885035110/3c78acf23a?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>6</td>
                            <td rowspan="2">【３】年間評価（１年に１度）</td>
                            <td> コンピテンシーの評価方法</td>
                            <td>2023/11/16</td>
                            <td> 3:22</td>
                            <td>
                                <a href="https://vimeo.com/885035721/ab593c1a53?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                        <tr>
                            <td>7</td>
                            <td> コアバリューの評価方法</td>
                            <td>2023/11/16</td>
                            <td>1:42</td>
                            <td>
                                <a href="https://vimeo.com/885036219/0010e8fc62?share=copy" target="_blank">
                                    <i Class="fa-solid fa-film"></i>
                                </a>
                            </td>
                        </tr>
                    </tbody>
                </Table>
            </div>
        End If
    </div><!-- /l-page-wrapp -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <link rel="stylesheet" type="text/css" href="~/Content/manual.css">
