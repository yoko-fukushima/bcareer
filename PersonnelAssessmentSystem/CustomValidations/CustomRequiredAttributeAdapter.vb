Imports System.ComponentModel.DataAnnotations

Public Class CustomRequiredAttributeAdapter
    Inherits RequiredAttributeAdapter


    Public Sub New(metadata As ModelMetadata, context As ControllerContext, attribute As RequiredAttribute)
        MyBase.New(metadata, context, attribute)
        If String.IsNullOrEmpty(attribute.ErrorMessage) Then
            attribute.ErrorMessageResourceType = GetType(Resources.Messages)
            attribute.ErrorMessageResourceName = "PropertyValueRequired"
        End If
    End Sub
End Class
