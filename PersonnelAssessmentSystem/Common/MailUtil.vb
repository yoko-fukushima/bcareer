Imports System.Net.Mail
Imports System.Net
Imports System.Threading.Tasks

Public Class MailUtil

    Private Shared ReadOnly SMTP_HOST As String = ConfigurationManager.AppSettings("smtp_host")
    Private Shared ReadOnly STMP_PORT As Integer = Integer.Parse(ConfigurationManager.AppSettings("smtp_port"))
    Private Shared ReadOnly SMTP_USER As String = ConfigurationManager.AppSettings("smtp_user")
    Private Shared ReadOnly SMTP_PASS As String = ConfigurationManager.AppSettings("smtp_pass")
    Private Shared ReadOnly SMTP_MAIL_FROM As String = ConfigurationManager.AppSettings("smtp_mail_from")
    Private Shared ReadOnly SMTP_MAIL_CUSTOM_FROM As String = ConfigurationManager.AppSettings("smtp_mail_custom_from")
    Private Shared ReadOnly SMTP_ENABLE_SSL As Boolean = Boolean.Parse(ConfigurationManager.AppSettings("smtp_enable_ssl"))

    Public Shared Async Function SendContactEmailAsync(viewModel As ContactSendMailViewModel) As Task
        Dim title = "【B-CAREER】お問い合わせ"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & viewModel.会社名 & "の" & viewModel.お名前 & "様よりお問い合わせを受け付けました。" & vbCrLf & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & viewModel.お問い合わせ内容 & vbCrLf _
                   & "連絡先電話番号: " & viewModel.お電話番号 & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf

        Dim mail As MailMessage = New MailMessage With {
            .From = New MailAddress(viewModel.メールアドレス),
            .Subject = title,
            .Body = body
        }
        mail.To.Add(SMTP_MAIL_CUSTOM_FROM)

        Dim smtp = GetSmtpClient()
        Await smtp.SendMailAsync(mail)
    End Function

    Public Shared Async Function SendContactEmailReplyAsync(viewModel As ContactSendMailViewModel) As Task
        Dim title = "【B-CAREER】お問い合わせ内容"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & viewModel.会社名 & "の" & viewModel.お名前 & "様" & vbCrLf & vbCrLf _
                   & "下記内容でお問い合わせしました。" & vbCrLf & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & viewModel.お問い合わせ内容 & vbCrLf _
                   & "連絡先電話番号: " & viewModel.お電話番号 & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf

        Await MailSendingAsync(title, body, {viewModel.メールアドレス})
    End Function

    Public Shared Async Function SendChangePlanResultEmailAsync(request As System.Web.HttpRequestBase, ByVal planName As String, ByVal userName As String, ByVal mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim title = "【B-CAREER】プラン変更通知"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & "プランを変更しました。" & vbCrLf & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("プラン名：{0}", planName) & vbCrLf _
                   & String.Format("{0}/Account/RegistCompany", uri) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf

        Await MailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendRequestForChangePlanEmailAsync(request As System.Web.HttpRequestBase, ByVal corpSEQ As Integer, ByVal mailAddrFrom As String, ByVal planName As String, ByVal corpName As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim title = "【B-CAREER】プラン変更依頼"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & "プラン変更の依頼が届きました。" & vbCrLf & vbCrLf _
                   & "以下URLからプランの変更をお願いします。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("会社名：{0}", corpName) & vbCrLf _
                   & String.Format("プラン名：{0}", planName) & vbCrLf _
                   & String.Format("{0}/Master/CompanyDetail?corpSEQ={1}", uri, corpSEQ) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf

        Dim mail As MailMessage = New MailMessage With {
            .From = New MailAddress(mailAddrFrom),
            .Subject = title,
            .Body = body
        }
        mail.To.Add(SMTP_MAIL_CUSTOM_FROM)

        Dim smtp = GetSmtpClient()
        Await smtp.SendMailAsync(mail)
    End Function

    Public Shared Async Function SendStartAnnualEvaluationEmail(
        uri As String,
        ByVal careerPathId As Integer,
        ByVal year As Integer,
        ByVal count As Integer,
        ByVal userName As String,
        ByVal mailAddrTo As String
    ) As Task
        Dim title = "【B-CAREER】年度評価開始"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & String.Format("{0}年度の{1}回目の年度評価が開始されました。", year, count) & vbCrLf _
                   & "下記URLをクリックすると評価対象の年度と評価回数を変更できます。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("{0}/EmployeeProfile/ChangeAssessment?careerPathId={1}", uri, careerPathId) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await MailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendStartEvaluationEvaluationEmail(request As System.Web.HttpRequestBase, ByVal userName As String, ByVal careerPathId As Integer, userSEQ As Integer, ByVal mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim title = "【B-CAREER】自己評価開始"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & "計画が承認されました。自己評価を開始してください。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("{0}/PersonalProgress/Progress?careerPathId={1}&userSEQ={2}", uri, careerPathId, userSEQ) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await MailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendRemandEmailAsync(request As System.Web.HttpRequestBase, ByVal userName As String, ByVal authorName As String, ByVal urlPath As String, ByVal notificationId As Integer, ByVal mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim link = ""
        If urlPath <> "" Then
            link = String.Format("{0}{1}", uri, urlPath)
        End If
        Dim title = "【B-CAREER】差戻"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & authorName & "様から差戻がありました。" & vbCrLf & vbCrLf _
                   & "差戻コメント" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("{0}/Notification/NotificationDetail?i={1}", uri, notificationId) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf _
                   & "シート" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & link & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await mailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendApprovalEmailAsync(request As HttpRequestBase, ByVal userName As String, ByVal authorName As String, ByVal path As String, ByVal mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim link = ""
        If path <> "" Then
            link = String.Format("{0}{1}", uri, path)
        End If
        Dim title = "【B-CAREER】承認依頼"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & authorName & "様から承認依頼が届きました。" & vbCrLf & vbCrLf _
                   & "シート" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & link & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await MailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendOpenEmailAsync(request As HttpRequestBase, userName As String, sheetname As String, path As String, mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim link = ""
        If path <> "" Then
            link = String.Format("{0}{1}", uri, path)
        End If
        Dim title = "【B-CAREER】評価公開"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & "評価が公開されました。" & vbCrLf & vbCrLf _
                   & sheetname & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & link & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await MailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendDecisionEmailAsync(
        request As HttpRequestBase,
        toUserName As String,
        evaluateeName As String,
        sheetname As String,
        path As String,
        mailAddrTo As String
    ) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim link = ""
        If path <> "" Then
            link = String.Format("{0}{1}", uri, path)
        End If
        Dim title = "【B-CAREER】評価決定"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & toUserName & "様" & vbCrLf & vbCrLf _
                   & evaluateeName & "様の評価が決定されました。" & vbCrLf & vbCrLf _
                   & sheetname & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & link & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await MailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendCommonUserRegistrationEmailAsync(request As System.Web.HttpRequestBase, ByVal userName As String, ByVal userID As String, ByVal authCode As String, ByVal mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim title = "【B-CAREER】ユーザ登録"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & userName & "様" & vbCrLf & vbCrLf _
                   & "人事評価システムへのユーザ登録方法をご案内いたします。" & vbCrLf & vbCrLf _
                   & "1. 下記URLを使ってユーザ登録ページにアクセスしてください。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("{0}/Account/RegistEmployee", uri) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf _
                   & "2. ユーザ登録画面が表示されます。" & vbCrLf _
                   & "下記の認証キーを入力し、パスワードを任意に設定してください。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & authCode & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf _
                   & "3.「ユーザー登録」のボタンを押します。" & vbCrLf _
                   & "ユーザー登録が完了し、自動的にB-CAREER Supporting a business careerのメインメニューに画面が切り替わります。" & vbCrLf & vbCrLf _
                   & "以降、B-CAREER Supporting a business careerをご利用される際は下記URLよりログインしてください。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & "URL: " & uri & vbCrLf _
                   & "ユーザーID: " & userID & vbCrLf _
                   & "パスワード: ユーザー登録時に設定されたもの" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf & vbCrLf

        Await mailSendingAsync(title, body, {mailAddrTo})
    End Function

    Public Shared Async Function SendUserRegistrationEmailAsync(request As System.Web.HttpRequestBase, ByVal code As String, ByVal authCode As String, ByVal mailAddrTo As String) As Task
        Dim uri = request.Url.GetComponents(UriComponents.SchemeAndServer, UriFormat.UriEscaped)
        Dim title = "【B-CAREER】ユーザ登録"
        Dim body = "B-CAREER" & vbCrLf & vbCrLf _
                   & "このメールは、登録フォームにご入力いただいたメールアドレスに自動でお送りしています。" & vbCrLf & vbCrLf _
                   & "以下URLからユーザ登録をお願いします。" & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf _
                   & String.Format("{0}/Account/RegistAdmin?code={1}", uri, code) & vbCrLf _
                   & String.Format("認証コード: {0}", authCode) & vbCrLf _
                   & "-----------------------------------------------------------------------------------------------------------" & vbCrLf

        Await mailSendingAsync(title, body, {mailAddrTo})
    End Function

    ''' <summary>
    ''' 日本シャルフからメールを送信します。
    ''' </summary>
    ''' <param name="subject">件名</param>
    ''' <param name="body">本文</param>
    ''' <param name="mailAddrTo">TO送信先メールアドレス（配列）</param>
    ''' <param name="mailAddrCc">CC送信先メールアドレス（配列）</param>
    ''' <param name="mailAddrBcc">BCC送信先メールアドレス（配列）</param>
    ''' <remarks>
    ''' </remarks>
    Public Shared Async Function MailSendingAsync(ByVal subject As String, ByVal body As String, Optional ByVal mailAddrTo As String() = Nothing, Optional ByVal mailAddrCc As String() = Nothing, Optional ByVal mailAddrBcc As String() = Nothing) As Task
        Dim smtp = GetSmtpClient()
        Dim mail = GetMailTemplate(subject, body, mailAddrTo, mailAddrCc, mailAddrBcc)
        Await smtp.SendMailAsync(mail)
    End Function

    Public Shared Function GetSmtpClient() As SmtpClient
        Dim smtp As SmtpClient

        'SMTP情報, 差出人資格情報, 暗号化（SSL）
        smtp = New SmtpClient(SMTP_HOST, STMP_PORT) With {
            .Credentials = New NetworkCredential(SMTP_USER, SMTP_PASS),
            .EnableSsl = SMTP_ENABLE_SSL
        }

        Return smtp
    End Function

    Public Shared Function GetMailTemplate(ByVal subject As String, ByVal body As String, Optional ByVal mailAddrTo As String() = Nothing, Optional ByVal mailAddrCc As String() = Nothing, Optional ByVal mailAddrBcc As String() = Nothing)
        '送信元メールアドレス
        Dim mail As MailMessage = New MailMessage With {
            .From = New MailAddress(SMTP_MAIL_FROM)
        }

        'TO送信先メールアドレス
        If Not mailAddrTo Is Nothing Then
            For i = 0 To UBound(mailAddrTo)
                mail.To.Add(mailAddrTo(i))
            Next i
        End If

        'CC送信先メールアドレス
        If Not mailAddrCc Is Nothing Then
            For i = 0 To UBound(mailAddrCc)
                mail.CC.Add(mailAddrCc(i))
            Next i
        End If

        'BCC送信先メールアドレス
        If Not mailAddrBcc Is Nothing Then
            For i = 0 To UBound(mailAddrBcc)
                mail.Bcc.Add(mailAddrBcc(i))
            Next i
        End If

        '件名
        mail.Subject = subject

        '本文
        mail.Body = body & vbCrLf & vbCrLf _
                  & "※本メールはシステムによる自動配信です。" & vbCrLf _
                  & "※Fromのメールアドレスには返信できません。" & vbCrLf

        Return mail
    End Function
End Class
