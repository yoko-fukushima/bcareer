Imports PersonnelAssessmentSystem.DictionaryExtensions
Public Class PaymentLib
    Private ReadOnly salarySQL As PaymentSalarySQL
    Private ReadOnly bonusSQL As PaymentBonusSQL
    Private ReadOnly staticAllowanceSQL As PaymentStaticAllowanceSQL
    Private ReadOnly dynamicAllowanceSQL As PaymentDynamicAllowanceSQL

    Private salaries As Dictionary(Of Integer, SalaryViewModel)
    Private bonuses As Dictionary(Of Integer, BonusViewModel)
    Private staticAllowances As Dictionary(Of Integer, StaticAllowanceViewModel)
    Private dynamicAllowances As Dictionary(Of Integer, DynamicAllowanceViewModel)


    Private salariesCode As Dictionary(Of Integer, SalaryViewModel)
    Private bonusesCode As Dictionary(Of Integer, BonusViewModel)
    Private staticAllowancesCode As Dictionary(Of Integer, StaticAllowanceViewModel)
    Private dynamicAllowancesCode As Dictionary(Of Integer, DynamicAllowanceViewModel)

    Sub New(db As ApplicationDbContext)
        salarySQL = New PaymentSalarySQL(db)
        bonusSQL = New PaymentBonusSQL(db)
        staticAllowanceSQL = New PaymentStaticAllowanceSQL(db)
        dynamicAllowanceSQL = New PaymentDynamicAllowanceSQL(db)
    End Sub

    Public Async Function Init(careerPathId As Integer) As Threading.Tasks.Task
        salaries = New Dictionary(Of Integer, SalaryViewModel)
        bonuses = New Dictionary(Of Integer, BonusViewModel)
        staticAllowances = New Dictionary(Of Integer, StaticAllowanceViewModel)
        dynamicAllowances = New Dictionary(Of Integer, DynamicAllowanceViewModel)
        salariesCode = New Dictionary(Of Integer, SalaryViewModel)
        bonusesCode = New Dictionary(Of Integer, BonusViewModel)
        staticAllowancesCode = New Dictionary(Of Integer, StaticAllowanceViewModel)
        dynamicAllowancesCode = New Dictionary(Of Integer, DynamicAllowanceViewModel)


        Dim ss = Await salarySQL.ListSalaryAsync(careerPathId)
        For Each s In ss
            salaries(s.Id) = s
            salariesCode(s.コード) = s
        Next

        Dim bs = Await bonusSQL.ListBonusAsync(careerPathId)
        For Each b In bs
            bonuses(b.Id) = b
            bonusesCode(b.コード) = b
        Next

        Dim sas = Await staticAllowanceSQL.ListStaticAllowanceAsync(careerPathId)
        For Each sa In sas
            staticAllowances(sa.Id) = sa
            staticAllowancesCode(sa.コード) = sa
        Next

        Dim das = Await dynamicAllowanceSQL.ListDynamicAllowanceAsync(careerPathId)
        For Each da In das
            dynamicAllowances(da.Id) = da
            dynamicAllowancesCode(da.コード) = da
        Next
    End Function

    Public Function CalculateMonthFromIdsWithAjusted(
        salaryId As Integer?,
        stId1 As Integer?,
        stId2 As Integer?,
        stId3 As Integer?,
        stId4 As Integer?,
        stId5 As Integer?,
        dynamicAllowanceId As Integer?,
        useDynamicAllowance As Boolean,
        ajustedSalary As Integer,
        stageCode As Integer,
        rank As Integer
    ) As Integer
        Dim salary = CalculateSalary(salaryId, stageCode, rank)
        Dim staticAllowance = CalculateStaticAllowance(stId1, stId2, stId3, stId4, stId5)
        Dim dynamicAllowance = CalculateDynamicAllowance(useDynamicAllowance, dynamicAllowanceId, staticAllowance, salary, ajustedSalary)

        Dim total = CalculateMonthWithAjusted(salary, staticAllowance, dynamicAllowance, ajustedSalary)
        Return total
    End Function

    Public Function CalculateMonthWoAjusted(
        salary As Integer,
        staticAllowance As Integer,
        dynamicAllowance As Integer
    ) As Integer
        ' 基本給 + 固定手当 + 業務手当
        Dim v = salary + staticAllowance + dynamicAllowance
        Return v
    End Function

    Public Function CalculateMonthWithAjusted(
        salary As Integer,
        staticAllowance As Integer,
        dynamicAllowance As Integer,
        ajustedSalary As Integer
    ) As Integer
        ' 基本給 + 固定手当 + 業務手当 + 調整給
        Dim v = salary + staticAllowance + dynamicAllowance + ajustedSalary
        Return v
    End Function

    Public Function CalculateYearWithAjusted(
        salary As Integer,
        bonus1 As Integer,
        bonus2 As Integer,
        staticAllowance As Integer,
        dynamicAllowance As Integer,
        ajustedSalary As Integer,
        ajustedBonus1 As Integer,
        ajustedBonus2 As Integer
    ) As Integer
        Dim m = CalculateMonthWithAjusted(salary, staticAllowance, dynamicAllowance, ajustedSalary)

        ' 年収 = 調整給含む月収 * 12 + 上期ボーナス + 下期ボーナス + 調整賞与1 + 調整賞与2
        Dim y = m * 12 + bonus1 + bonus2 + ajustedBonus1 + ajustedBonus2

        Return y
    End Function

    Public Function CalculateSalary(
        salaryId As Integer?,
        stageCode As Integer?,
        rank As Integer?
    ) As Integer
        If stageCode Is Nothing Then
            Return 0
        End If

        If rank Is Nothing Then
            Return 0
        End If

        ' 基本給を取得
        If Not salaries.ContainsKeyNullable(salaryId) Then
            Return 0
        End If

        Dim salary = salaries(salaryId)

        ' 基本給(ステージ)を取得
        Dim stage = salary.ステージ一覧.Find(Function(s) s.ステージコード = stageCode)
        If stage Is Nothing Then
            Return 0
        End If

        ' 基本給 + (ピッチ * (ランク - 1))
        Dim v = stage.ランク + stage.ピッチ * (rank - 1)

        Return v
    End Function

    Public Function CalculateBonus(
        bonusId As Integer?,
        stageCode As Integer?,
        bonusType As Integer,
        gradeNo As Integer,
        Optional salaryValue As Integer = 0,
        Optional paymentMonths As Decimal = 0
    ) As Integer
        Dim v As Decimal = 0.0
        If bonusType = G.BONUS_TYPE_TABLE Then
            v = CalculateBonusTable(bonusId, stageCode, gradeNo)
        ElseIf bonusType = G.BONUS_TYPE_MONTH Then
            v = CalculateBonusMonth(salaryValue, paymentMonths)
        End If

        ' 浮動小数点誤差が生じるため、小数点以下を四捨五入する
        v = Math.Round(v, MidpointRounding.AwayFromZero)
        ' 10円単位に切り上げする
        v = CalcUtil.Roundup10(v)

        Return v
    End Function

    Private Function CalculateBonusTable(
        bonusId As Integer?,
        stageCode As Integer?,
        gradeNo As Integer
    ) As Integer
        If stageCode Is Nothing Then
            Return 0
        End If

        ' ボーナスを取得
        If Not bonuses.ContainsKeyNullable(bonusId) Then
            Return 0
        End If
        Dim bonus = bonuses(bonusId)

        ' ボーナス(ステージ)を取得
        Dim stage = bonus.ステージ一覧.Find(Function(s) s.ステージコード = stageCode)
        If stage Is Nothing Then
            Return 0
        End If

        Dim grade = stage.グレード一覧.Find(Function(g) g.グレードNo = gradeNo)
        If grade Is Nothing Then
            Return 0
        End If

        ' 基準額 * 係数
        Dim v = stage.賞与金額基準 * grade.係数

        Return v
    End Function

    Private Function CalculateBonusMonth(
        salaryValue As Integer,
        paymentMonths As Decimal
    ) As Integer
        ' 月の基本給 * 月数 / 2
        Dim v = salaryValue * paymentMonths / 2

        ' 浮動小数点誤差が生じるため、小数点以下を四捨五入する
        v = Math.Round(v, MidpointRounding.AwayFromZero)
        ' 10円単位に切り上げする
        v = CalcUtil.Roundup10(v)

        Return v
    End Function

    Public Function CalculateDynamicAllowance(
        use As Boolean,
        allowanceId As Integer?,
        staticAllowanceValue As Integer,
        salaryValue As Integer,
        ajusstedSalary As Integer
    ) As Integer
        ' 業務手当の利用
        If Not use Then
            Return 0
        End If

        ' 業務手当を取得
        If Not dynamicAllowances.ContainsKeyNullable(allowanceId) Then
            Return 0
        End If

        Dim allowance = dynamicAllowances(allowanceId)

        ' 労働基準時間 が 0 の場合は 0 を返す
        If allowance.労働基準時間 = 0 Then
            Return 0
        End If

        ' ((基本給 + 固定手当 + 調整給)/ 労働基準時間) * ((時間外労働時間 * 割増率) + (時間外労働時間2 * 割増率2))
        Dim base As Decimal = (salaryValue + staticAllowanceValue + ajusstedSalary) / allowance.労働基準時間
        Dim a1 As Decimal = allowance.時間外労働時間 * allowance.割増率
        Dim a2 As Decimal = allowance.時間外労働時間2 * allowance.割増率2
        Dim v As Decimal = base * (a1 + a2)

        ' 浮動小数点誤差が生じるため、小数点以下を四捨五入する
        v = Math.Round(v, MidpointRounding.AwayFromZero)
        ' 100円単位に切り上げする
        v = CalcUtil.Roundup100(v)

        Return v
    End Function

    Public Function CalculateStaticAllowance(id1 As Integer?, id2 As Integer?, id3 As Integer?, id4 As Integer?, id5 As Integer?) As Integer
        Dim v1 = GetStaticAllowanceValue(id1)
        Dim v2 = GetStaticAllowanceValue(id2)
        Dim v3 = GetStaticAllowanceValue(id3)
        Dim v4 = GetStaticAllowanceValue(id4)
        Dim v5 = GetStaticAllowanceValue(id5)

        Return v1 + v2 + v3 + v4 + v5
    End Function

    Public Function GetStaticAllowanceValue(id As Integer?) As Integer
        If Not staticAllowances.ContainsKeyNullable(id) Then
            Return 0
        End If

        Dim allowance = staticAllowances(id)

        Return allowance.手当金額
    End Function

    Public Function GetSalary(id As Integer?) As SalaryViewModel
        If Not salaries.ContainsKeyNullable(id) Then
            Return Nothing
        End If

        Return salaries(id)
    End Function

    Public Function GetBonus(id As Integer?) As BonusViewModel
        If Not bonuses.ContainsKeyNullable(id) Then
            Return Nothing
        End If

        Return bonuses(id)
    End Function

    Public Function GetStaticAllowance(id As Integer?) As StaticAllowanceViewModel
        If Not staticAllowances.ContainsKeyNullable(id) Then
            Return Nothing
        End If

        Return staticAllowances(id)
    End Function

    Public Function GetDynamicAllowance(id As Integer?) As DynamicAllowanceViewModel
        If Not dynamicAllowances.ContainsKeyNullable(id) Then
            Return Nothing
        End If

        Return dynamicAllowances(id)
    End Function

    Private Function GetSalaryIdFromCode(code As Integer) As Integer?
        If Not salariesCode.ContainsKeyNullable(code) Then
            Return Nothing
        End If

        Return salariesCode(code).Id
    End Function

    Private Function GetBonusIdFromCode(code As Integer?) As Integer?
        If Not bonusesCode.ContainsKeyNullable(code) Then
            Return Nothing
        End If

        Return bonusesCode(code).Id
    End Function

    Private Function GetStaticAllowanceIdFromCode(code As Integer?) As Integer?
        If Not staticAllowancesCode.ContainsKeyNullable(code) Then
            Return Nothing
        End If

        Return staticAllowancesCode(code).Id
    End Function

    Private Function GetDynamicAllowanceIdFromCode(code As Integer?) As Integer?
        If Not dynamicAllowancesCode.ContainsKeyNullable(code) Then
            Return Nothing
        End If

        Return dynamicAllowancesCode(code).Id
    End Function

    Public Function GetSalaryIdFromCode(obj As SalaryViewModel) As Integer?
        If obj Is Nothing Then
            Return Nothing
        End If

        Return GetSalaryIdFromCode(obj.コード)
    End Function

    Public Function GetBonusIdFromCode(obj As BonusViewModel) As Integer?
        If obj Is Nothing Then
            Return Nothing
        End If

        Return GetBonusIdFromCode(obj.コード)
    End Function

    Public Function GetStaticAllowanceIdFromCode(obj As StaticAllowanceViewModel) As Integer?
        If obj Is Nothing Then
            Return Nothing
        End If

        Return GetStaticAllowanceIdFromCode(obj.コード)
    End Function

    Public Function GetDynamicAllowanceIdFromCode(obj As DynamicAllowanceViewModel) As Integer?
        If obj Is Nothing Then
            Return Nothing
        End If

        Return GetDynamicAllowanceIdFromCode(obj.コード)
    End Function
End Class