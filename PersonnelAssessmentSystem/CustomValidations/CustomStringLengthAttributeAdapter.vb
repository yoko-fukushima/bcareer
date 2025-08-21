Imports System.ComponentModel.DataAnnotations

Public Class CustomStringLengthAttributeAdapter
    Inherits StringLengthAttributeAdapter


    Public Sub New(metadata As ModelMetadata, context As ControllerContext, attribute As StringLengthAttribute)
        MyBase.New(metadata, context, attribute)
        If String.IsNullOrEmpty(attribute.ErrorMessage) Then
            attribute.ErrorMessageResourceType = GetType(Resources.Messages)
            attribute.ErrorMessageResourceName = "PropertyValueStringLength"
        End If
    End Sub
End Class
