Imports System.Threading.Tasks
Imports log4net
Imports PersonnelAssessmentSystem.Exception

Public Class ContactService
    Private ReadOnly logger As ILog = LogManager.GetLogger("ContactService")
    Private ReadOnly userSQL As UserSQL
    Private ReadOnly corpSQL As CorpSQL

    Sub New(db)
        userSQL = New UserSQL(db)
        corpSQL = New CorpSQL(db)
    End Sub

    Public Async Function GetSendMailViewModelAsync(corpSEQ As Integer, userSEQ As Integer) As Task(Of ContactSendMailViewModel)
        ' DBモデルを取得する
        Dim corp = Await corpSQL.GetCorpDbAsync(corpSEQ)
        Dim user = Await userSQL.GetUserDbAsync(userSEQ)

        Dim viewModel = New ContactSendMailViewModel With {
            .お名前 = FormatUtil.UserName(user),
            .メールアドレス = user.Email,
            .会社名 = corp.事業所名称,
            .お電話番号 = "",
            .お問い合わせ内容 = ""
        }

        Return viewModel
    End Function
End Class