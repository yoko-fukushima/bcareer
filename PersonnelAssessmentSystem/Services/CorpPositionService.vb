Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception
Imports System.Data.Entity
Imports PersonnelAssessmentSystem.IdentityExtension
Imports Microsoft.AspNet.Identity
Imports System.Data.Entity.Infrastructure

Public Class CorpPositionService
    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpPositionService")
    Private ReadOnly corpPositionSQL As CorpPositionSQL

    Sub New(db)
        corpPositionSQL = New CorpPositionSQL(db)
    End Sub

    ' 権限チェック
    Private Async Function Can(id As Integer) As Task(Of Boolean)
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()
        Dim position = Await corpPositionSQL.GetPositionDbAsync(id)

        If (corpSEQ <> position.事業所SEQ) Then
            Throw New ResourceNotFoundException("役職が存在しません。")
        End If

        Return True
    End Function

    ' [list] 会社役職 オプション
    Public Async Function ListPositionOptionsAsync(corpSEQ As Integer) As Task(Of List(Of SelectListItem))
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim options = Await corpPositionSQL.ListPositionOptionsAsync(corpSEQ)

        Return options
    End Function

    ' [list] 会社役職
    Public Async Function ListPositionAsync(corpSEQ As Integer) As Task(Of PositionViewModel)
        ' 権限チェック
        PolicyUtil.CanSameCorp(corpSEQ)

        Dim sections = Await corpPositionSQL.ListPositionAsync(corpSEQ)
        Return sections
    End Function

    ' [get] 会社役職 空
    Public Function GeEmptySectionDetail() As PositionDetailViewModel
        Dim section = New PositionDetailViewModel
        Return section
    End Function

    ' [get] 会社役職
    Public Async Function GetPositionAsync(id As Integer) As Task(Of PositionDetailViewModel)
        ' 権限チェック
        Await Can(id)

        Dim section = Await corpPositionSQL.GetPositionAsync(id)
        Return section
    End Function

    ' [delete] 会社役職
    Public Async Function DeletePositionAsync(id As Integer) As Task
        ' 権限チェック
        Await Can(id)

        ' 役職を削除する
        Await corpPositionSQL.DeletePositionAsync(id)
    End Function

    ' [update/create] 会社役職
    Public Async Function UpdateOrCreatePositionAsync(corpSEQ As Integer, viewModel As PositionDetailViewModel) As Task(Of 会社役職)
        ' 権限チェック
        If viewModel.Id <> 0 Then
            Await Can(viewModel.Id)
        End If

        Dim section = Await corpPositionSQL.UpdateOrCreatePositionAsync(corpSEQ, viewModel)

        Return section
    End Function
End Class