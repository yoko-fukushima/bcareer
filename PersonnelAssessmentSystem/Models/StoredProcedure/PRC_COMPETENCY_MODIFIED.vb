Imports System.Data.SqlClient

Public Class PRC_COMPETENCY_MODIFIED

    'Private ReadOnly db As New ApplicationDbContext
    'Sub New(db)
    '    CareerPathSQL = New CareerPathSQL(db)
    '    AssessmentEmployeeSQL = New AssessmentEmployeeSQL(db)
    '    UserSQL = New UserSQL(db)
    '    GradeSQL = New GradeSQL(db)
    '    EvaluationGradeSQL = New EvaluationGradeSQL(db)
    '    PaymentSimulationSQL = New PaymentSimulationSQL(db)
    '    CoreValueGoalSQL = New CoreValueGoalSQL(db)
    'End Sub

    Public Sub CallStoredProcedure(CAREERPATH_ID As Integer, STARG_CD As Integer, KJN_SETTING_ID As Integer, USERID As Integer)
        ' SQL Serverへの接続文字列を設定

        Dim errMsg As String = ""

        Dim connectionString As String = "Data Source=DESKTOP-7O2U7B8\SHALF; Initial Catalog=develop;User ID=sa; Password=sh-3104a"

        ' SqlConnectionオブジェクトを作成し、接続を開く
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            ' SqlCommandオブジェクトを作成し、ストアドプロシージャの名前と接続を関連付ける
            Using command As New SqlCommand("PRC_COMPETENCY_MODIFIED", connection)
                ' コマンドの種類をストアドプロシージャに設定
                command.CommandType = CommandType.StoredProcedure

                ' ストアドプロシージャのパラメータを追加する場合は以下のように設定します
                command.Parameters.AddWithValue("@I_CAREERPATH_ID", CAREERPATH_ID)
                command.Parameters.AddWithValue("@I_STARG_CD", STARG_CD)
                command.Parameters.AddWithValue("@I_KJN_SETTING_ID", KJN_SETTING_ID)
                command.Parameters.AddWithValue("@I_USERID ", USERID)
                'command.Parameters.AddWithValue("@O_ERR_MSG ", "")
                'command.Parameters.Add("@O_ERR_MSG", SqlDbType.VarChar).Direction = ParameterDirection.Output

                ' 出力パラメーター
                'Dim newSalaryParam As SqlParameter = command.Parameters.Add("@O_ERR_MSG", SqlDbType.VarChar)
                'command.Parameters.AddWithValue("@O_ERR_MSG ", errMsg)
                'Dim newSalaryParam As SqlParameter = command.Parameters.Add("@O_ERR_MSG", SqlDbType.VarChar).Direction
                'command.Parameters.Add("@O_ERR_MSG", SqlDbType.VarChar, 2).Direction = ParameterDirection.Output

                'Dim newSalaryParam As SqlParameter = command.Parameters.Add("@O_ERR_MSG", SqlDbType.VarChar, 10)
                'Dim newSalaryParam As SqlParameter = command.Parameters.AddWithValue("@O_ERR_MSG", errMsg)
                'newSalaryParam.Direction = ParameterDirection.Output


                Dim outputParameter As New SqlParameter("@O_ERR_MSG", SqlDbType.VarChar, 1)
                outputParameter.Direction = ParameterDirection.InputOutput
                outputParameter.Value = ""
                command.Parameters.Add(outputParameter)

                ' ストアドプロシージャを実行し、結果を取得する
                Dim result As Integer = command.ExecuteNonQuery()
                Dim outputValue As String = Convert.ToString(outputParameter.Value)
                Debug.WriteLine(outputValue)

            End Using
        End Using
    End Sub
End Class
