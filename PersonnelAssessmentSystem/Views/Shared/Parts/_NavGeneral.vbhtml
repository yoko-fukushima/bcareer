<ul class="nav_drawer_nav">
    <li>
        <p>自分を評価する</p>
        <p class="m-framedttl">進捗管理</p>
        <ul class="">
            <li><a href="@Url.Action("CurrentAssessment", "EmployeeProfile")">評価を選択</a></li>
            <li><a href="@Url.Action("ProgressDefault", "PersonalProgress")">過去一覧</a></li>
            <li><a href="@Url.Action("AssessmentDefault", "IntegratedAssessment")">総合評価シート</a></li>
        </ul>
    </li>
    <li>
        <p>他者を評価する</p>
        <ul class="">
            <li><a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_TARGET})">目標管理を承認/評価する</a></li>
            <li><a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_COMPETENCY})">コンピテンシーを承認/評価する</a></li>
            <li><a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_COREVALUE})">コアバリューを承認する</a></li>
            <li><a href="@Url.Action("CoreValueList", "CoreValue")">コアバリューを評価する</a></li>
            <li><a href="@Url.Action("Reviewer", "Reviewer", New With {.type = G.REVIEW_TYPE_TOTAL})">総合評価をする</a></li>
        </ul>
    </li>
    <li>
        <p>
            <a href="@Url.Action("CareerPath", "CareerPath")">キャリアパスプラン全体像を見る</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("News", "Home")">お知らせ一覧</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("PastEvaluation", "History")">過去の評価者一覧</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("UpdateUserName", "Account")">ユーザ名を設定</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("ManualDownload", "Home")">マニュアルダウンロード</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("AllProgress", "PersonalProgress")">社員のシート</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("AllAssessment", "IntegratedAssessment")">社員の評価</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("SummaryAssessment", "IntegratedAssessment")">サマリーを確認する</a>
        </p>
    </li>
    <li>
        <p>
            <a href="@Url.Action("ListEmployee1on1", "Evaluation1on1")">1on1</a>
        </p>
    </li>
</ul>