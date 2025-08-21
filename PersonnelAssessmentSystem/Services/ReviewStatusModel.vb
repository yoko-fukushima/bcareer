Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Class ReviewStatusModel
    Public 進捗 As String
    Public ボタン表示 As Boolean
    Public ボタンクラス As String

    Sub New(進捗 As String, ボタン表示 As Boolean, ボタンクラス As String)
        Me.進捗 = 進捗
        Me.ボタン表示 = ボタン表示
        Me.ボタンクラス = ボタンクラス
    End Sub
End Class

Class AbstractReviewStatus
    Protected ReadOnly A As AssessmentSQL.ReviewAssessmentModel

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        Me.A = A
    End Sub

    Public Overridable Function First() As ReviewStatusModel
        Throw New ErrorPageException("Firstが実装されていません。")
    End Function

    Public Overridable Function Second() As ReviewStatusModel
        Throw New ErrorPageException("Secondが実装されていません。")
    End Function

    Public Overridable Function FirstAndSecond() As ReviewStatusModel
        Throw New ErrorPageException("FirstAndSecondが実装されていません。")
    End Function

    Public Function GetStatus() As ReviewStatusModel
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        If A.A.一次評価者SEQ = loginUserSEQ And A.A.二次評価者SEQ = loginUserSEQ Then
            Return FirstAndSecond()

        ElseIf A.A.一次評価者SEQ = loginUserSEQ Then
            Return First()

        ElseIf A.A.二次評価者SEQ = loginUserSEQ Then
            Return Second()
        End If

        Throw New ErrorPageException("アクセス権限がありません。")
    End Function
End Class

Class ReviewStatus00Init
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価準備", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価準備", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価準備", False, "")
    End Function
End Class

Class ReviewStatus01Plan
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("本人作成中", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("本人作成中", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("本人作成中", False, "")
    End Function
End Class

Class ReviewStatus01PlanRemand
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function
End Class

Class ReviewStatus02PlanEnd
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("承認する", True, "red")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("承認待ち", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("承認する", True, "red")
    End Function
End Class

Class ReviewStatus02PlanEndRemand
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function
End Class

Class ReviewStatus03PlanApprovalEnd01
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("承認待ち", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("承認する", True, "red")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("承認する", True, "red")
    End Function
End Class

Class ReviewStatus04PlanApprovalEnd02
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価開始", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価開始", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価開始", False, "")
    End Function
End Class

Class ReviewStatus05Check
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function
End Class

Class ReviewStatus05CheckRemand
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function
End Class

Class ReviewStatus06CheckEnd
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価する", True, "red")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("上長評価中", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価する", True, "red")
    End Function
End Class

Class ReviewStatus06CheckEndRemand
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", True, "black")
    End Function
End Class

Class ReviewStatus07CheckApprovalEnd01
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("上長評価中", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価する", True, "red")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価する", True, "red")
    End Function
End Class

Class ReviewStatus08CheckApprovalEnd02
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function
End Class

Class ReviewStatus09AssessmentEnd
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function
End Class

Class ReviewStatus10AssessmentOpen
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return Nothing
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return Nothing
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return Nothing
    End Function
End Class

Class ReviewCoreValueStatus05Check
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function
End Class

Class ReviewCoreValueStatus05CheckRemand
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("自己評価中", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", False, "")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("差戻中", False, "")
    End Function
End Class

Class ReviewCoreValueStatus06CheckEnd
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Return New ReviewStatusModel("評価する", True, "red")
        End If

        Return New ReviewStatusModel("評価中", False, "red")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            Return New ReviewStatusModel("評価する", True, "red")

        End If

        Return New ReviewStatusModel("評価中", False, "red")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Return New ReviewStatusModel("評価する", True, "red")

        ElseIf A.C.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            Return New ReviewStatusModel("評価する", True, "red")

        End If

        Return New ReviewStatusModel("評価中", True, "red")
    End Function
End Class

Class ReviewCoreValueStatus06CheckEndRemand
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Return New ReviewStatusModel("差戻中", True, "black")
        End If

        Return New ReviewStatusModel("評価中", False, "red")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            Return New ReviewStatusModel("差戻中", True, "black")
        End If

        Return New ReviewStatusModel("評価中", False, "red")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Return New ReviewStatusModel("差戻中", True, "black")
        End If

        Return New ReviewStatusModel("評価中", True, "red")
    End Function
End Class

Class ReviewCoreValueStatus07CheckApprovalEnd01
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("上長評価中", False, "")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価する", True, "red")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        If A.C.コアバリュー設定 = G.EVALUATION_TYPE_FIXED Then
            Return New ReviewStatusModel("評価する", True, "red")

        ElseIf A.C.コアバリュー設定 = G.EVALUATION_TYPE_360 Then
            Return New ReviewStatusModel("評価する", True, "red")

        End If

        Return New ReviewStatusModel("評価中", False, "red")
    End Function
End Class

Class ReviewCoreValueStatus08CheckApprovalEnd02
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function
End Class

Class ReviewCoreValueStatus09AssessmentEnd
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return New ReviewStatusModel("評価確認", True, "blue")
    End Function
End Class

Class ReviewCoreValueStatus10AssessmentOpen
    Inherits AbstractReviewStatus

    Sub New(A As AssessmentSQL.ReviewAssessmentModel)
        MyBase.New(A)
    End Sub

    Public Overrides Function First() As ReviewStatusModel
        Return Nothing
    End Function

    Public Overrides Function Second() As ReviewStatusModel
        Return Nothing
    End Function

    Public Overrides Function FirstAndSecond() As ReviewStatusModel
        Return Nothing
    End Function
End Class


