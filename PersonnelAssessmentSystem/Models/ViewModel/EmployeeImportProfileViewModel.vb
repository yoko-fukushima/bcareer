Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel
Imports PersonnelAssessmentSystem.AttributeExtension

Public Class ImportImageViewModel

    <FileUpload("png;jpg;gif", 1024 * 1024 * 10)>
    Public Property file As HttpPostedFileBase

    Public Property userSEQ As Integer
End Class
