@ModelType AssessmentProgressesViewModel
@code
    ViewBag.AssessmentTagActive = 2
    ViewBag.CareerPathId = Model.CareerPathId
End Code

@Html.Hidden("careerpath-title", Model.キャリアパスタイトル, New With {.id = "careerpath-title"})

@Html.Partial("_AssessmentTab")

<section class="l-contents-wrapp">
    <div class="flex-center">
        @Html.CustomDropDownListFor(Function(m) m.CareerPathTempleteId, Model.テンプレート一覧, optionlLabel:=Nothing, id:="careerpath-template-selector")
        の評価進捗を確認する
    </div>

    @Using Html.CustomBeginForm("AssessmentProgresses", "Assessment", method:=FormMethod.Get, id:="change-careerpath-form")
        @<div class="flex-center">
            @Html.CustomDropDownListFor(Function(m) m.CareerPathId, Model.キャリアパス一覧, optionlLabel:=Nothing)
            @Url.ButtonJS("設定", "")
        </div>
    End Using

    <div Class="l-page-midashittl mb20">@(Model.キャリアパスタイトル)</div>

    <div Class="flex-center">
        @If Model.一括ボタン表示 Then
            @Using Html.CustomBeginForm("CreateAssessmentProgresses", "Assessment", id:="user-all-add-form")
                @Html.AntiForgeryToken()
                @Html.HiddenFor(Function(m) m.CareerPathId)
                @<text>
                    @Url.ButtonJS("年度評価を開始する", "", id:="user-all-add-button", clazz:="")
                </text>
            End Using
        End If
    </div>

    <div Class="l-xlargetable-wrapp">
        <Table Class="t-annual-evaluation-generic">
            <thead>
                <tr>
                    <th Class="">
                        No.
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).社員番号)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).氏名)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).部署)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).評価開始)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).目標管理_上期進捗)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).目標管理_下期進捗)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).コンピテンシー進捗)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).コアバリュー進捗)
                    </th>
                    <th Class="">
                        @Html.CustomNormalLabelFor(Function(model) model.進捗一覧(0).昇給査定進捗)
                    </th>
                    <!-- 追加ボタン -->
                    <th></th>
                </tr>
            </thead>
            <tbody>
                @Code
                    Dim i = 0
                End Code
                @For Each 進捗 In Model.進捗一覧
                    @Code
                        i += 1
                    End Code
                    @<tr class="@If i Mod 2 = 0 Then @<text>t-greycell</text> End If">
                        <td>@i</td>
                        <td>@進捗.社員番号</td>
                        <td>@進捗.氏名</td>
                        <td>@進捗.部署</td>
                        <td>@進捗.評価開始</td>
                        <td>@進捗.目標管理_上期進捗</td>
                        <td>@進捗.目標管理_下期進捗</td>
                        <td>@進捗.コンピテンシー進捗</td>
                        <td>@進捗.コアバリュー進捗</td>
                        <td>@進捗.昇給査定進捗</td>
                        <td>
                            @If 進捗.評価開始状態 = AssessmentProgressTableViewModel.STATUS_01_WAIT_START Then
                                @<text>未設定</text>
                            ElseIf 進捗.評価開始状態 = AssessmentProgressTableViewModel.STATUS_02_WAIT_SETTING Then
                                @<text>未設定</text>
                            ElseIf 進捗.評価開始状態 = AssessmentProgressTableViewModel.STATUS_03_WAIT_ADD Then
                                @Using Html.CustomBeginForm("CreateAssessmentProgress", "Assessment", id:="", clazz:="user-add-form")
                                    @Html.AntiForgeryToken()
                                    @Html.Hidden("assessmentEmployeeId", 進捗.年度評価個人設定Id)
                                    @<text>
                                        @Url.ButtonJS("追加", "", clazz:="user-add-button black")
                                    </text>
                                End Using
                            ElseIf 進捗.評価開始状態 = AssessmentProgressTableViewModel.STATUS_04_START Then
                                @Using Html.CustomBeginForm("AssessmentProgress", "Assessment", method:=FormMethod.Get)
                                    @Html.Hidden("assessmentEmployeeId", 進捗.年度評価個人設定Id)
                                    @<text>
                                        @Url.ButtonJS("変更", "", clazz:="black")
                                    </text>
                                End Using
                            End If
                        </td>
                    </tr>
                Next
            </tbody>
        </Table>
    </div>

    <div Class="flex-center l-buttons-wrapp">
        @Url.ButtonReturn()
    </div>
</section>
