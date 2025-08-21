Imports PersonnelAssessmentSystem.IdentityExtension
Imports System.Threading.Tasks
Imports log4net

<CustomAuthorizeAdmin>
Public Class ZipCodeController
    Inherits Controller

    Private ReadOnly zipCodeSQL As ZipCodeSQL
    Private ReadOnly db As New ApplicationDbContext
    Private ReadOnly logger As ILog = LogManager.GetLogger("ZipCodeController")

    Sub New()
        zipCodeSQL = New ZipCodeSQL(db)
    End Sub


    ' [GET] 住所
    ' [GET] /ZipCode/Address
    '
    Public Async Function Address(zipCode As String) As Task(Of ActionResult)
        '  Jsonを取得する
        Dim obj = Await zipCodeSQL.GetAddressJsonAsync(zipCode)

        ' Jsonを返す
        Return Json(obj, JsonRequestBehavior.AllowGet)
    End Function

End Class
