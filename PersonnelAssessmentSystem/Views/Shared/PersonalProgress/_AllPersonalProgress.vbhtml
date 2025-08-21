@ModelType PersonalProgressViewModel

@If Model.目標管理_上期進捗 <> -1 AndAlso (Model.IsReviewer OrElse PolicyUtil.IsGoalPermission() OrElse PolicyUtil.IsManagementPermission() OrElse PolicyUtil.IsEvaluationPermission()) AndAlso Model.OrderDisplaySheet = "MBOシート_上期" Then
    @Html.Partial("PersonalProgress/_AllPersonalProgressTargetHalfFirst")
End If
@If Model.目標管理_下期進捗 <> -1 AndAlso (Model.IsReviewer OrElse PolicyUtil.IsGoalPermission() OrElse PolicyUtil.IsManagementPermission() OrElse PolicyUtil.IsEvaluationPermission()) AndAlso Model.OrderDisplaySheet = "MBOシート_下期" Then
    @Html.Partial("PersonalProgress/_AllPersonalProgressTargetHalfSecond")
End If
@If Model.コンピテンシー進捗 <> -1 AndAlso (Model.IsReviewer OrElse PolicyUtil.IsCompetenciesPermission() OrElse PolicyUtil.IsManagementPermission() OrElse PolicyUtil.IsEvaluationPermission()) AndAlso Model.OrderDisplaySheet = "コンピテンシーシート" Then
    @Html.Partial("PersonalProgress/_AllPersonalProgressCompetency")
End If
@If Model.コアバリュー進捗 <> -1 AndAlso (Model.IsReviewer OrElse PolicyUtil.IsCorevaluePermission() OrElse PolicyUtil.IsManagementPermission() OrElse PolicyUtil.IsEvaluationPermission()) AndAlso Model.OrderDisplaySheet = "コアバリューシート" Then
    @Html.Partial("PersonalProgress/_AllPersonalProgressCorevalue")
End If
