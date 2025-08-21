Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Data.Entity
Imports PersonnelAssessmentSystem.IdentityExtension
Imports Microsoft.AspNet.Identity
Imports System.Data.Entity.Infrastructure

Public Class CorpSectionService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpSectionService")
    Private ReadOnly corpSectionSQL As CorpSectionSQL
    Private ReadOnly userService As UserService

    Sub New(db)
        corpSectionSQL = New CorpSectionSQL(db)
        userService = New UserService(db)
    End Sub

    Private Class EmployeeListTmpViewModel
        Public Property チェック As Boolean
        Public Property UserSEQ As Integer
        Public Property 社員番号 As String
        Public Property 姓 As String
        Public Property 名 As String
        Public Property 役職コード As Integer?
        Public Property 部署コード As Integer?
        Public Property 役職 As String
        Public Property 部署 As String
        Public Property 性別 As String
        Public Property 生年月日 As Date
        Public Property 年齢 As Integer
        Public Property 入社年月日 As Date
        Public Property 勤務年数 As Integer
        Public Property メール受信区分 As Integer
        Public Property ユーザ登録 As Boolean
    End Class

    ' 権限チェック
    Private Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim section = Await corpSectionSQL.GetSectionDbAsync(id)

        If (corpSEQ <> section.事業所SEQ) Then
            Throw New ResourceNotFoundException("部署が存在しません。")
        End If

        Return True
    End Function

    ' [list] 会社部署 レベル オプション
    Public Function ListSectionLevelOptions() As List(Of SelectListItem)
        Dim list = New List(Of SelectListItem) From {
            New SelectListItem With {.Text = "01", .Value = "01"},
            New SelectListItem With {.Text = "02", .Value = "02"}
        }

        Return list
    End Function

    ' [list] 会社部署
    Public Async Function ListSectionAsync(corpSEQ As Integer) As Task(Of SectionViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim sections = Await corpSectionSQL.ListSectionAsync(corpSEQ)
        Return sections
    End Function

    ' [get] 会社部署 空
    Public Async Function GeEmptySectionDetailAsync(corpSEQ As Integer, code As Integer?) As Task(Of SectionDetailViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        ' 部署レベル一覧を取得する
        Dim levelOptions = ListSectionLevelOptions()

        ' 親部署コード一覧01を取得する
        Dim parentSectionCodeList1 = Await corpSectionSQL.ListParentSectionOptionsAsync(corpSEQ, code, "01")

        ' 親部署コード一覧02を取得する
        Dim parentSectionCodeList2 = Await corpSectionSQL.ListParentSectionOptionsAsync(corpSEQ, code, "02")

        ' 所属長一覧を取得する
        Dim usersWithDeleted = Await userService.ListUserWithDeletedOptionsAsync(corpSEQ)

        Dim viewModel = New SectionDetailViewModel With {
            .部署レベル一覧 = levelOptions,
            .親部署コード一覧01 = parentSectionCodeList1,
            .親部署コード一覧02 = parentSectionCodeList2,
            .所属長一覧 = usersWithDeleted
        }

        Return viewModel
    End Function

    ' [get] 会社部署
    Public Async Function GetSectionAsync(id As Integer) As Task(Of SectionDetailViewModel)
        ' 権限チェック
        Await Can(id)

        Dim section = Await corpSectionSQL.GetSectionAsync(id)
        Dim corpSEQ = (Await corpSectionSQL.GetSectionDbAsync(id)).事業所SEQ

        ' 部署レベル一覧を取得する
        Dim levelOptions = ListSectionLevelOptions()

        ' 親部署コード一覧01を取得する
        Dim parentSectionCodeList1 = Await corpSectionSQL.ListParentSectionOptionsAsync(corpSEQ, section.部署コード, "01")

        ' 親部署コード一覧02を取得する
        Dim parentSectionCodeList2 = Await corpSectionSQL.ListParentSectionOptionsAsync(corpSEQ, section.部署コード, "02")

        ' 所属長一覧を取得する
        Dim usersWithDeleted = Await userService.ListUserOptionsAsync(corpSEQ, False)

        ' ビューモデルを設定する
        section.親部署 = String.Format("{0}:{1}", FormatUtil.Pad0(section.部署コード, 4), section.部署名称)
        section.部署レベル一覧 = levelOptions
        section.親部署コード一覧01 = parentSectionCodeList1
        section.親部署コード一覧02 = parentSectionCodeList2
        section.所属長一覧 = usersWithDeleted

        Return section
    End Function

    ' [delete] 会社部署
    Public Async Function DeleteSectionAsync(id As Integer) As Task
        ' 権限チェック
        Await Can(id)

        ' 部署を削除する
        Await corpSectionSQL.DeleteSectionAsync(id)
    End Function

    ' [update/create] 会社部署
    Public Async Function UpdateOrCreateSectionAsync(corpSEQ As Integer, viewModel As SectionDetailViewModel) As Task(Of 会社部署)
        ' 権限チェック
        If viewModel.Id <> 0 Then
            Await Can(viewModel.Id)
        End If

        ' 所属長が異なる事業所の場合、例外を発生する
        Dim same1 = Await userService.IsSameCorpAsync(viewModel.所属長SEQ1)
        Dim same2 = Await userService.IsSameCorpAsync(viewModel.所属長SEQ2)
        If viewModel.所属長SEQ1 IsNot Nothing And Not same1 Then
            Throw New ErrorPageException(String.Format("所属長1が不正なユーザです。"))
        End If
        If viewModel.所属長SEQ2 IsNot Nothing And Not same2 Then
            Throw New ErrorPageException(String.Format("所属長2が不正なユーザです。"))
        End If

        Dim section = Await corpSectionSQL.UpdateOrCreateSectionAsync(corpSEQ, viewModel)

        Return section
    End Function
End Class