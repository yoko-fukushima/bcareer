Imports System.ComponentModel.DataAnnotations

Public Class CustomRangeAttributeAdapter
    Inherits RangeAttributeAdapter


    Public Sub New(metadata As ModelMetadata, context As ControllerContext, attribute As RangeAttribute)
        MyBase.New(metadata, context, attribute)
        If String.IsNullOrEmpty(attribute.ErrorMessage) Then
            attribute.ErrorMessageResourceType = GetType(Resources.Messages)
            attribute.ErrorMessageResourceName = "PropertyValueRange"
        End If
    End Sub
End Class
