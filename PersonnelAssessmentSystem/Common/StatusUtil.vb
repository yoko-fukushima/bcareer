
Public Class StatusUtil
    Shared ReadOnly status2str As New Dictionary(Of Integer, String) From {
        {0, "評価準備"},
        {1, "本人作成中"},
        {2, "承認待ち"},
        {3, "承認待ち"},
        {4, "評価開始"},
        {5, "自己評価中"},
        {6, "上長評価中"},
        {7, "2次評価者評価中"},
        {8, "評価確定"},
        {9, "査定完了"},
        {10, "公開"}
    }

    Public Shared Function GetStatusStr(key As Integer?) As String
        If status2str.ContainsKeyNullable(key) Then
            Return status2str(key)
        End If

        Return ""
    End Function
End Class
