
<ul class="nav_drawer_nav">
    <li>
        <p>基本設定</p>
        <ul class="">
            <li>
                <a href="@Url.Action("RegistCompany", "Account")"> 会社情報の設定</a>
            </li>
            <li>
                <a href="@Url.Action("Section", "CorpRole")"> 部署・役職管理</a>
            </li>
            <li>
                <a href="@Url.Action("EmployeeSheet", "Employee")"> 社員情報管理</a>
            </li>
            <li>
                <a href="@Url.Action("UpdateUserName", "Account")">ユーザ名を設定</a>
            </li>
            <li>
                <a href="@Url.Action("UpdateEmailAddress", "Account")">メールアドレスを設定</a>
            </li>
        </ul>
    </li>
    <li>
        <p> キャリアパス</p>
        <ul class="">
            <li>
                <a href="@Url.Action("CreateCareerPath", "CareerPath")"> キャリアパスを作成</a>
            </li>
            <li>
                <a href="@Url.Action("Setting", "CareerPath")"> キャリアパスを選択</a>
            </li>
            <li>
                <a href="@Url.Action("CareerPath", "CareerPath")"> キャリアパス一覧</a>
            </li>
            <li>
                <a href="@Url.Action("Competencies", "CorpCompetency")"> コンピテンシーを設定</a>
            </li>
            <li>
                <a href="@Url.Action("CoreValue", "CorpCoreValue")"> コアバリューを設定</a>
            </li>
        </ul>
    </li>

    <li>
        <p> 社員総合評価の設定管理</p>
        <ul class="">
            <li>
                <a href="@Url.Action("Assessment", "Assessment")"> 年度を設定</a>
            </li>
            <li>
                <a href="@Url.Action("AssessmentEmployees", "Assessment")"> 社員総合評価を管理</a>
            </li>
            <li>
                <a href="@Url.Action("AssessmentProgresses", "Assessment")"> 進捗を管理</a>
            </li>
        </ul>
    </li>

    <li>
        <p>その他</p>
        <ul class="">
            <li>
                <a href="@Url.Action("SendMail", "Contact")">問い合わせ</a>
            </li>
            <li>
                <a href="@Url.Action("ManualDownload", "Home")">管理者用マニュアルダウンロード</a>
            </li>
            <li>
                <a href="@Url.Action("ListSkillMap", "SettingSkillMap")">スキルマップ検索</a>
            </li>
            <li>
                <a href="@Url.Action("SettingSheet", "Evaluation1on1")">シートの設定をする</a>
            </li>
        </ul>
    </li>
</ul>