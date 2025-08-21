@ModelType AssessmentEmployeesViewModel
@code
    ViewBag.AssessmentTagActive = 1
    ViewBag.CareerPathId = Model.CareerPathId
End Code

@Html.Hidden("careerpath-title", Model.キャリアパスタイトル, New With {.id = "careerpath-title"})

@Html.Partial("_AssessmentTab")

<section class="l-contents-wrapp">
    <div class="flex-center">
        @Html.CustomDropDownListFor(Function(m) m.CareerPathTempleteId, Model.テンプレート一覧, optionlLabel:=Nothing, id:="careerpath-template-selector")
        の社員総合評価を確認する
    </div>

    @Using Html.CustomBeginForm("AssessmentEmployees", "Assessment", method:=FormMethod.Get, id:="change-careerpath-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:=Nothing)
            @Url.ButtonJS("設定", "")
        </div>
    End Using

    <div class="l-page-midashittl mb20">@Model.キャリアパスタイトル</div>

    <div class="flex-center">
        @If Model.一括ボタン表示 Then
            @Using Html.CustomBeginForm("CreateAssessmentEmployees", "Assessment", id:="user-all-add-form")
                @Html.AntiForgeryToken()
                @Html.Hidden("careerPathId", Model.CareerPathId)
                @<text>
                    @Url.ButtonJS("社員の総合評価シートを作成する", "", id:="user-all-add-button")
                </text>
            End Using
        End If
    </div>

    <div class="l-xlargetable-wrapp">
        <table class="t-annual-evaluation-generic">
            <thead>
                <tr>
                    <th class="">
                        No.
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).社員番号)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).氏名)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).部署)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).期初ステージ)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).期初ランク)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).評価者1)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).評価者2)
                    </th>
                    <th class="">
                        @Html.CustomNormalLabelFor(Function(m) m.社員一覧(0).評価)
                    </th>
                    <!-- 追加ボタン -->
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @Code Dim i = 0 End Code
                @For Each employee In Model.社員一覧
                    @Code i += 1 End Code
                    @<tr class="@If i Mod 2 = 0 Then @<text>t-greycell</text> End If">
                        <td>@i</td>
                        <td>@employee.社員番号</td>
                        <td>@employee.氏名</td>
                        <td>@employee.部署</td>
                        <td>@employee.期初ステージ名</td>
                        <td>@employee.期初ランク</td>
                        <td>@employee.評価者1</td>
                        <td>@employee.評価者2</td>
                        <td>@employee.評価</td>
                        <td>
                            @If employee.追加フラグ Then
                                @Using Html.CustomBeginForm("CreateAssessmentEmployee", "Assessment", id:="user-add-form")
                                    @Html.AntiForgeryToken()
                                    @<text>
                                        @Html.Hidden("careerPathId", Model.CareerPathId)
                                        @Html.Hidden("userSEQ", employee.ユーザSEQ)
                                        @Url.ButtonJS("追加", "", clazz:="user-add-button black")
                                    </text>
                                End Using
                            Else
                                @Using Html.CustomBeginForm("AssessmentEmployee", "Assessment", method:=FormMethod.Get, id:="")
                                    @<text>
                                        @Html.Hidden("AssessmentEmployeeId", employee.AssessmentEmployeeId)
                                        @Url.ButtonJS("編集", "", clazz:="black")
                                    </text>
                                End Using
                            End If
                        </td>
                    </tr>
                Next
            </tbody>
        </table>
    </div>

    <div class=flex-center l-buttons-wrapp">
        @Url.ButtonReturn()
    </div>
</section>
