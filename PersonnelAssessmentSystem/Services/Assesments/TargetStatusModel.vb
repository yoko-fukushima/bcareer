Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity

Class TargetStatusManager
    Private ReadOnly A As 年度評価個人設定
    Private ReadOnly P As 年度評価個人進捗
    Private ReadOnly Half As Integer
    Public status As Dictionary(Of Integer, AbstractTargetStatus)

    Sub New(A As 年度評価個人設定, P As 年度評価個人進捗, Half As Integer)
        Me.A = A
        Me.P = P
        Me.Half = Half
        status = New Dictionary(Of Integer, AbstractTargetStatus)
        status(G.TARGET_STATUS_00_INIT) = New TargetStatus00Init(A)
        status(G.TARGET_STATUS_01_PLAN) = New TargetStatus01Plan(A)
        status(G.TARGET_STATUS_01_PLAN_REMAND) = New TargetStatus01PlanRemand(A)
        status(G.TARGET_STATUS_02_PLAN_END) = New TargetStatus02PlanEnd(A)
        status(G.TARGET_STATUS_02_PLAN_END_REMAND) = New TargetStatus02PlanEndRemand(A)
        status(G.TARGET_STATUS_03_PLAN_APPROVAL_END01) = New TargetStatus03PlanApprovalEnd01(A)
        status(G.TARGET_STATUS_04_PLAN_APPROVAL_END02) = New TargetStatus04PlanApprovalEnd02(A)
        status(G.TARGET_STATUS_05_CHECK) = New TargetStatus05Check(A)
        status(G.TARGET_STATUS_05_CHECK_REMAND) = New TargetStatus05CheckRemand(A)
        status(G.TARGET_STATUS_06_CHECK_END) = New TargetStatus06CheckEnd(A)
        status(G.TARGET_STATUS_06_CHECK_END_REMAND) = New TargetStatus06CheckEndRemand(A)
        status(G.TARGET_STATUS_07_CHECK_APPROVAL_END01) = New TargetStatus07CheckApprovalEnd01(A)
        status(G.TARGET_STATUS_08_CHECK_APPROVAL_END02) = New TargetStatus08CheckApprovalEnd02(A)
        status(G.TARGET_STATUS_09_ASSESSMENT_END) = New TargetStatus09AssessmentEnd(A)
        status(G.TARGET_STATUS_10_ASSESSMENT_OPEN) = New TargetStatus10AssessmentOpen(A)
    End Sub

    Public Function GetStatus(s As Integer) As TargetStatusModel
        Dim loginUserSEQ = HttpContext.Current.User.Identity.GetUserId()
        Dim ss = status(s)
        Dim t = ss.GetStatus()
        Return t
    End Function
End Class

Public Enum DisplayHeader
    Plan
    SelfCheck
    All
End Enum

Public Enum DisplayButton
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

Public Class TargetStatusModel
    ' 全体
    Public header As DisplayHeader
    Public button As DisplayButton

    ' 計画
    Public editSelfPlan As Boolean
    Public editBossPlan As Boolean

    ' 評価
    Public editSelfGrade As Boolean
    Public editBossGrade As Boolean

    Sub New()
        header = DisplayHeader.All
        button = DisplayButton.None
        editSelfPlan = False
        editBossPlan = False
        editSelfGrade = False
        editBossGrade = False
    End Sub
End Class

Class AbstractTargetStatus
    Private ReadOnly A As 年度評価個人設定
    Public S As TargetStatusModel

    Sub New(A As 年度評価個人設定)
        Me.A = A
        S = New TargetStatusModel()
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

    Public Function GetStatus() As TargetStatusModel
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

Class TargetStatus00Init
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SelfPlan
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub
End Class

Class TargetStatus01Plan
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SelfPlan
        S.editSelfPlan = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub
End Class

Class TargetStatus01PlanRemand
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SelfPlan
        S.editSelfPlan = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SaveRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SaveRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub
End Class

Class TargetStatus02PlanEnd
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.BossPlan
        S.editBossPlan = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.BossPlan
        S.editBossPlan = True
    End Sub
End Class

Class TargetStatus02PlanEndRemand
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SaveSubmitRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
    End Sub
End Class

Class TargetStatus03PlanApprovalEnd01
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.BossPlan
        S.editBossPlan = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.BossPlan
        S.editBossPlan = True
    End Sub
End Class

Class TargetStatus04PlanApprovalEnd02
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.Plan
        S.button = DisplayButton.None
    End Sub
End Class

Class TargetStatus05Check
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.SelfCheck
        S.editSelfGrade = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.None
    End Sub
End Class

Class TargetStatus05CheckRemand
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.SelfCheck
        S.editSelfGrade = True
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.SaveRemand01
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.SelfCheck
        S.button = DisplayButton.SaveRemand01
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class TargetStatus06CheckEnd
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossCheck
        S.editBossGrade = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossCheck
        S.editBossGrade = True
    End Sub
End Class

Class TargetStatus06CheckEndRemand
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.All
        S.button = DisplayButton.SaveSubmitRemand01
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.All
        S.button = DisplayButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.All
        S.button = DisplayButton.SaveRemand02
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class TargetStatus07CheckApprovalEnd01
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossCheck
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossCheck
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class TargetStatus08CheckApprovalEnd02
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossOpen
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class TargetStatus09AssessmentEnd
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossOpen
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.All
        S.button = DisplayButton.BossSaveOpen
        S.editSelfPlan = True
        S.editBossPlan = True
        S.editSelfGrade = True
        S.editBossGrade = True
    End Sub
End Class

Class TargetStatus10AssessmentOpen
    Inherits AbstractTargetStatus

    Sub New(A As 年度評価個人設定)
        MyBase.New(A)
    End Sub

    Public Overrides Sub Self()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub First()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub Second()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub

    Public Overrides Sub FirstAndSecond()
        S.header = DisplayHeader.All
        S.button = DisplayButton.None
    End Sub
End Class

