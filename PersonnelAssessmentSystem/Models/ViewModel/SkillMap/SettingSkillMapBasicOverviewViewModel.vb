Public Class SettingSkillMapBasicOverviewViewModel
    Public Property Id As Integer
    Public Property Name As String
    Public Property SkillMapBasicSetting As SkillMapBasicSettingViewModel
    Public Property 俯瞰表名 As List(Of 俯瞰表名)
    Public Property BasicOverviewListSelection As List(Of SelectListItem)
    Public Property 並べ替え As List(Of 並べ替え)
    Public Property ステージ一覧 As List(Of SkillMapBasicSettingDetailResult)
    Public Property RowCount As Integer?
End Class

Public Class 俯瞰表名
    Public Property Id As Integer
    Public Property Name As String
End Class
Public Class 並べ替え
    Public Property Id As Integer
    Public Property Name As String
    Public Property Order As String
    Public Property Display As Boolean
    Public Property SkillMapBasicSettingDetailId As Integer
End Class

Public Class ステージ一覧
    Public Property Name As String
    Public Property Content As String
End Class

Public Class SkillMapBasicSettingDetailViewModel
    Public Property Id As Integer
    Public Property SkillMapBasicSettingId As Integer
    Public Property Order As Integer
    Public Property 更新日時 As Integer
    Public Property 更新者Id As Integer
End Class
Public Class SkillMapBasicSettingExpansionViewModel
    Public Property Id As Integer
    Public Property SkillMapBasicSettingDetailId As Integer
    Public Property ExpansionTitle As String
    Public Property Content As String
    Public Property Display As Boolean
    Public Property Order As Integer
    Public Property 更新日時 As String
    Public Property 更新者Id As DateTime
End Class

Public Class SkillMapBasicSettingViewModel
    Public Property Id As Integer
    Public Property CorpId As Integer
    Public Property Name As String
    Public Property 削除フラグ As Boolean
    Public Property 更新日時 As String
    Public Property 更新者Id As Integer
End Class

Public Class SkillMapBasicSettingDetailResult
    Public Property DetailId As Integer
    Public Property DetailOrder As Integer
    Public Property SkillMapBasicSettingId As Integer
    Public Property ExpansionDetails As List(Of Tuple(Of String, String))
End Class
