Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension
Imports PersonnelAssessmentSystem.Exception
Imports Microsoft.AspNet.Identity
Imports System.Data.Entity.Infrastructure


Public Class CorpSectionSQL

    Private ReadOnly logger As ILog = LogManager.GetLogger("CorpSectionSQL")
    Private ReadOnly db As ApplicationDbContext
    Private ReadOnly userSQL As UserSQL

    Sub New(db)
        Me.db = db
        Me.userSQL = New UserSQL(db)
    End Sub

    ' [query: list] 会社部署
    Public Function QueryListSections(corpSEQ As Integer, Optional withDelete As Boolean? = False) As IQueryable(Of 会社部署)
        Dim query = From a In db.会社部署
                    Where a.事業所SEQ = corpSEQ AndAlso (Not withDelete.HasValue OrElse a.削除フラグ = withDelete)

        Return query
    End Function

    ' [list] 会社 DB
    Public Async Function ListSectionsDbAsync(corpSEQ As Integer, Optional withDelete As Boolean? = False) As Task(Of List(Of 会社部署))
        Dim sections = Await QueryListSections(corpSEQ, withDelete).ToListAsync()
        Return sections
    End Function

    ' [get] 会社部署 DB
    Public Async Function GetSectionDbAsync(id As Integer) As Task(Of 会社部署)
        Dim section = Await (From pos In db.会社部署 Where pos.Id = id AndAlso Not pos.削除フラグ).FirstOrDefaultAsync()

        If section Is Nothing Then
            Throw New ResourceNotFoundException("会社部署が存在しません。")
        End If

        Return section
    End Function

    ' [dict] 会社部署 DB
    Public Async Function DictSectionAsync(corpSEQ As Integer) As Task(Of Dictionary(Of Integer, 会社部署))
        Dim map = New Dictionary(Of Integer, 会社部署)
        Dim sections = Await ListSectionsDbAsync(corpSEQ)
        For Each s In sections
            map(s.Id) = s
        Next

        Return map
    End Function

    ' [list] 会社部署 オプション
    Public Async Function ListSectionOptionsAsync(corpSEQ As Integer) As Task(Of List(Of SelectListItem))
        Dim sections = Await ListSectionAsync(corpSEQ)
        Dim options = New List(Of SelectListItem)
        For Each section In sections.list
            options.Add(New SelectListItem With {.Text = section.部署名称, .Value = section.Id})
        Next

        Return options
    End Function

    ' [list] 親部署 オプション
    Public Async Function ListParentSectionOptionsAsync(
        corpSEQ As Integer,
        code As Integer?,
        sectionLevel As String
    ) As Task(Of List(Of SelectListItem))
        Dim sections = Await (From pos In db.会社部署
                              Where pos.事業所SEQ = corpSEQ And
                                   pos.部署レベル = sectionLevel And
                                   pos.部署コード <> code).ToListAsync

        Dim itemList = New List(Of SelectListItem)
        For Each item In sections
            itemList.Add(New SelectListItem With {.Text = String.Format("{0}:{1}", FormatUtil.Pad0(item.部署コード, 4), item.部署名称), .Value = item.Id})
        Next

        Return itemList
    End Function

    ' [list] 会社部署
    Public Async Function ListSectionAsync(corpSEQ As Integer) As Task(Of SectionViewModel)
        ' ユーザ取得
        Dim usersWithDeleted = Await userSQL.ListUserOptionsAsync(corpSEQ, True)
        Dim mapId2UserName = New Dictionary(Of Integer, String)
        For Each user In usersWithDeleted
            mapId2UserName(user.Value) = user.Text
        Next

        ' 会社部署取得
        Dim sectionsDb = Await ListSectionsDbAsync(corpSEQ)
        Dim mapId2Section = New Dictionary(Of Integer, 会社部署)
        For Each sectionDb In sectionsDb
            mapId2Section(sectionDb.Id) = sectionDb
        Next

        ' 会社部署作成
        Dim sections = New List(Of SectionDetailViewModel)
        For Each sectionDb In sectionsDb
            Dim s = GetSectionDetailViewModel(sectionDb, mapId2UserName, mapId2Section)
            sections.Add(s)
        Next

        ' ビューモデルを設定する
        Dim viewModel As New SectionViewModel With {
            .list = sections
        }

        ' ビューモデルを返す
        Return viewModel
    End Function

    ' [get] 会社部署
    Public Async Function GetSectionAsync(id As Integer) As Task(Of SectionDetailViewModel)
        ' 会社部署取得
        Dim sectionDb = Await GetSectionDbAsync(id)
        Dim corpSEQ = sectionDb.事業所SEQ

        ' ユーザ取得
        Dim usersWithDeleted = Await userSQL.ListUserOptionsAsync(corpSEQ, True)
        Dim mapId2UserName = New Dictionary(Of Integer, String)
        For Each user In usersWithDeleted
            mapId2UserName(user.Value) = user.Text
        Next

        ' 会社部署取得
        Dim sectionsDb = Await ListSectionsDbAsync(corpSEQ)
        Dim mapId2Section = New Dictionary(Of Integer, 会社部署)
        For Each sDb In sectionsDb
            mapId2Section(sDb.Id) = sDb
        Next

        Dim s = GetSectionDetailViewModel(sectionDb, mapId2UserName, mapId2Section)
        Return s
    End Function

    ' [get] 会社部署 モデル
    Private Function GetSectionDetailViewModel(
        sectionDb As 会社部署,
        mapId2UserName As Dictionary(Of Integer, String),
        mapId2Section As Dictionary(Of Integer, 会社部署)
    ) As SectionDetailViewModel
        Dim 所属長1_評価者1 = ""
        If sectionDb.所属長1SEQ IsNot Nothing Then
            If mapId2UserName.ContainsKeyNullable(sectionDb.所属長1SEQ) Then
                Dim name = mapId2UserName(sectionDb.所属長1SEQ)
                所属長1_評価者1 = name
            End If
        End If

        Dim 所属長2_評価者2 = ""
        If mapId2UserName.ContainsKeyNullable(sectionDb.所属長2SEQ) Then
            Dim name = mapId2UserName(sectionDb.所属長2SEQ)
            所属長2_評価者2 = name
        End If

        Dim 親部署Id01 As Integer? = Nothing
        Dim 親部署Id02 As Integer? = Nothing
        Dim 親部署 = "-"
        If mapId2Section.ContainsKeyNullable(sectionDb.親部署Id) And sectionDb.部署コード <> "01" Then
            Dim parentSection = mapId2Section(sectionDb.親部署Id)
            親部署Id01 = parentSection.Id
            親部署Id02 = parentSection.Id
            親部署 = String.Format("{0}:{1}", FormatUtil.Pad0(parentSection.部署コード, 4), parentSection.部署名称)
        End If

        Dim s = New SectionDetailViewModel With {
                .Id = sectionDb.Id,
                .部署コード = sectionDb.部署コード,
                .部署名称 = sectionDb.部署名称,
                .部署レベル = sectionDb.部署レベル,
                .親部署Id01 = 親部署Id01,
                .親部署Id02 = 親部署Id02,
                .親部署 = 親部署,
                .所属長SEQ1 = sectionDb.所属長1SEQ,
                .所属長SEQ2 = sectionDb.所属長2SEQ,
                .所属長1_評価者1 = 所属長1_評価者1,
                .所属長2_評価者2 = 所属長2_評価者2
            }

        Return s
    End Function

    ' [delete] 会社部署
    Public Async Function DeleteSectionAsync(id As Integer) As Task
        Try
            Dim dbModel = Await GetSectionDbAsync(id)
            db.会社部署.Remove(dbModel)
            Await db.SaveChangesAsync()
        Catch ex As DbUpdateException
            If SQLUtil.IsForeignkeyViolaion(ex) Then
                Throw New ErrorPageException("他で参照されているため削除できません。")
            End If
            logger.Error(ex.Message)
            Throw New ErrorPageException("削除に失敗しました。")
        End Try
    End Function

    ' [update/create] 会社部署
    Public Async Function UpdateOrCreateSectionAsync(corpSEQ As Integer, viewModel As SectionDetailViewModel) As Task(Of 会社部署)
        Dim dbModel As 会社部署
        If (viewModel.Id = 0) Then
            ' 部署を作成する
            dbModel = Await CreateSectionAsync(corpSEQ)
        Else
            ' 部署を更新する
            dbModel = Await GetSectionDbAsync(viewModel.Id)

            ' 部署が他に参照されている場合は変更できない
            If dbModel.部署レベル <> viewModel.部署レベル Then
                Dim enableChange = Await EnableChangeLevel(corpSEQ, viewModel.Id)
                If Not enableChange Then
                    Throw New ErrorPageException(String.Format("部署が他で参照されているためレベルを変更できません。"))
                End If
            End If
        End If

        If dbModel Is Nothing Then
            Throw New ResourceNotFoundException("部署は存在しません")
        End If

        ' DBモデルを設定する
        dbModel.部署名称 = viewModel.部署名称
        dbModel.部署レベル = viewModel.部署レベル
        dbModel.所属長1SEQ = viewModel.所属長SEQ1
        dbModel.所属長2SEQ = viewModel.所属長SEQ2

        If viewModel.部署レベル = "02" Then
            dbModel.親部署Id = viewModel.親部署Id01
        ElseIf viewModel.部署レベル = "03" Then
            dbModel.親部署Id = viewModel.親部署Id02
        End If
        dbModel.更新者Id = ModelUpdateUtil.GetUserID()
        dbModel.更新日時 = ModelUpdateUtil.GetNowTime()

        ' DBモデルを保存する
        Await db.SaveChangesAsync()

        Return dbModel
    End Function

    Private Async Function CreateSectionAsync(corpSEQ As Integer) As Task(Of 会社部署)
        ' コードの最大値を取得する
        Dim records = Await ListSectionsDbAsync(corpSEQ, Nothing)
        Dim codeMax = 1
        If records.Count <> 0 Then
            codeMax = records.Max(Function(m) m.部署コード) + 1
        End If

        ' 部署を作成する
        Dim dbModel As 会社部署 = New 会社部署 With {
            .事業所SEQ = corpSEQ,
            .部署コード = codeMax,
            .更新者Id = ModelUpdateUtil.GetUserID(),
            .更新日時 = ModelUpdateUtil.GetNowTime()
        }
        db.会社部署.Add(dbModel)
        Await db.SaveChangesAsync()

        Return dbModel
    End Function

    ' 部署レベルが変更された場合に変更できるか判定する
    Private Async Function EnableChangeLevel(corpSEQ As Integer, 部署Id As Integer) As Task(Of Boolean)
        Dim sections = Await ListSectionsDbAsync(corpSEQ)
        For Each section In sections
            ' 自身の場合: 無視する
            If section.Id = 部署Id Then
                Continue For
            End If

            ' 他で参照されていた場合: Falseを返す
            If section.親部署Id = 部署Id Then
                Return False
            End If
        Next

        Return True
    End Function
End Class

