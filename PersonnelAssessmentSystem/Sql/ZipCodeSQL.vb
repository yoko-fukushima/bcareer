Imports System.Threading.Tasks
Imports System.Data.Entity
Imports log4net
Imports PersonnelAssessmentSystem.IdentityExtension

Public Class ZipCodeSQL
    Private ReadOnly logger As ILog = LogManager.GetLogger("ZipCodeSQL")
    Private ReadOnly db As ApplicationDbContext

    Sub New(db)
        Me.db = db
    End Sub

    Public Async Function GetAddressJsonAsync(zipCode As String) As Task(Of List(Of 住所))
        ' 事業所SEQを取得する
        Dim corpSEQ = HttpContext.Current.User.Identity.GetCorpId()

        ' DBモデルを取得する
        Dim dbModel = Await (From a In db.住所 Where a.ZipCode = zipCode).ToListAsync()

        ' データを返す
        Return dbModel
    End Function
End Class