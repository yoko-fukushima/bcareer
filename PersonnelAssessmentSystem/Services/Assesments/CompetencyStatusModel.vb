Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Class CompetencyStatusManager
    Private ReadOnly A As 年度評価個人設定
    Private ReadOnly P As 年度評価個人進捗
    Private ReadOnly Half As Integer
    Public status As Dictionary(Of Integer, AbstractCompetencyStatus)

    Sub New(A As 年度評価個人設定, P As 年度評価個人進捗)
        Me.A = A
        Me.P = P
        status = New Dictionary(Of Integer, AbstractCompetencyStatus)
        status(G.COMPETENCY_STATUS_00_INIT) = New CompetencyStatus00Init(A)
        status(G.COMPETENCY_STATUS_01_PLAN) = New CompetencyStatus01Plan(A)
        status(G.COMPETENCY_STATUS_01_PLAN_REMAND) = New CompetencyStatus01PlanRemand(A)
        status(G.COMPETENCY_STATUS_02_PLAN_END) = New CompetencyStatus02PlanEnd(A)
        status(G.COMPETENCY_STATUS_02_PLAN_END_REMAND) = New CompetencyStatus02PlanEndRemand(A)
        status(G.COMPETENCY_STATUS_03_PLAN_APPROVAL_END01) = New CompetencyStatus03PlanApprovalEnd01(A)
        status(G.COMPETENCY_STATUS_04_PLAN_APPROVAL_END02) = New CompetencyStatus04PlanApprovalEnd02(A)
        status(G.COMPETENCY_STATUS_05_CHECK) = New CompetencyStatus05Check(A)
        status(G.COMPETENCY_STATUS_05_CHECK_REMAND) = New CompetencyStatus05CheckRemand(A)
        status(G.COMPETENCY_STATUS_06_CHECK_END) = New CompetencyStatus06CheckEnd(A)
        status(G.COMPETENCY_STATUS_06_CHECK_END_REMAND) = New CompetencyStatus06CheckEndRemand(A)
        status(G.COMPETENCY_STATUS_07_CHECK_APPROVAL_END01) = New CompetencyStatus07CheckApprovalEnd01(A)
        status(G.COMPETENCY_STATUS_08_CHECK_APPROVAL_END02) = New CompetencyStatus08CheckApprovalEnd02(A)
        status(G.COMPETENCY_STATUS_09_ASSESSMENT_END) = New CompetencyStatus09AssessmentEnd(A)
        status(G.COMPETENCY_STATUS_10_ASSESSMENT_OPEN) = New CompetencyStatus10AssessmentOpen(A)
    End Sub

    Public Function GetStatus(s As Integer) As CompetencyStatusModel
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim ss = status(s)
        Dim t = ss.GetStatus()

        Return t
    End Function
End Class

Public Enum DisplayCompetencyHeader
    Plan
    SelfCheck
    All
End Enum

Public Enum DisplayCompetencyButton
    SelfPlan
    BossPlan
    SelfCheck
    BossCheck
    BossOpen
    BossSaveOpen
    SaveRemand01
    SaveSubmitRemand01
    SaveRemand02
    None
End Enum

Public Class CompetencyStatusModel
    ' 全体
    Public header As DisplayCompetencyHeader
    Public button As DisplayCompetencyButton

    ' 計画
    Public editSelfPlan As Boolean
    Public editBossPlan As Boolean

    ' 評価
    Public editSelfGrade As Boolean
    Public editBossGrade As Boolean

    Sub New()
        header = DisplayCompetencyHeader.All
        button = DisplayCompetencyButton.None
        editSelfPlan = False
        editBossPlan = False
        editSelfGrade = False
        editBossGrade = False
    End Sub
End Class

Class AbstractCompetencyStatus
    Private ReadOnly A As 年度評価個人設定
    Public S As CompetencyStatusModel

    Sub New(A As 年度評価個人設定)
        Me.A = A
        S = New CompetencyStatusModel()
    End Sub

    Public Overridable Sub Self()
        Throw New ErrorPageException("Selfが実装されていません。")
    End Sub

    Public Overridable Sub First()
        Throw New ErrorPageException("Firstが実装されていません。")
    End Sub

    Public Overridable Sub Second()
        Throw New ErrorPageException("Secondが実装されていません。")
    End Sub

    Public Overridable Sub FirstAndSecond()
        Throw New ErrorPageException("FirstAndSecondが実装されていません。")
    End Sub

    Public Function GetStatus() As CompetencyStatusModel
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        If A.評価対象者SEQ = loginUserSEQ Then
            Self()

        ElseIf A.一次評価者SEQ = loginUserSEQ And A.二次評価者SEQ = loginUserSEQ Then
            FirstAndSecond()

        ElseIf A.一次評価者SEQ = loginUserSEQ Then
            First()

        ElseIf A.二次評価者SEQ = loginUserSEQ Then
            Second()
        End If

        Return S

        Throw New ErrorPageException("アクセス権限がありません。")
    End Function
End Class

Class CompetencyStatus00Init
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SelfPlan
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub
End Class

Class CompetencyStatus01Plan
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SelfPlan
        S.editSelfPlan = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub
End Class

Class CompetencyStatus01PlanRemand
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SelfPlan
        S.editSelfPlan = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SaveRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SaveRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub
End Class

Class CompetencyStatus02PlanEnd
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.BossPlan
        S.editBossPlan = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.BossPlan
        S.editBossPlan = True
    End Sub
End Class

Class CompetencyStatus02PlanEndRemand
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SaveSubmitRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub
End Class

Class CompetencyStatus03PlanApprovalEnd01
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.BossPlan
        S.editBossPlan = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.BossPlan
        S.editBossPlan = True
    End Sub
End Class

Class CompetencyStatus04PlanApprovalEnd02
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.Plan
        S.button = DisplayCompetencyButton.None
    End Sub
End Class

Class CompetencyStatus05Check
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.SelfCheck
        S.editSelfGrade = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.None
    End Sub
End Class

Class CompetencyStatus05CheckRemand
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.SelfCheck
        S.editSelfGrade = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.SaveRemand01
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.SelfCheck
        S.button = DisplayCompetencyButton.SaveRemand01
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class CompetencyStatus06CheckEnd
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossCheck
        S.editBossGrade = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossCheck
        S.editBossGrade = True
    End Sub
End Class

Class CompetencyStatus06CheckEndRemand
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.SaveSubmitRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class CompetencyStatus07CheckApprovalEnd01
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossCheck
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossCheck
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class CompetencyStatus08CheckApprovalEnd02
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossOpen
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class CompetencyStatus09AssessmentEnd
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossOpen
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class CompetencyStatus10AssessmentOpen
    Inherits AbstractCompetencyStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayCompetencyHeader.All
        S.button = DisplayCompetencyButton.None
    End Sub
End Class

