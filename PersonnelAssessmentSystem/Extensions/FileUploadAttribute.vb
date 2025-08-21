Imports System
Imports System.ComponentModel.DataAnnotations
Imports System.Globalization
Imports System.IO

Namespace AttributeExtension
    Public Class FileUploadAttribute
        Inherits ValidationAttribute
        Implements IClientValidatable

        Private _extensions As String
        Private _maxBytes As Integer

        Public Sub New(extensions As String, maxLength As Integer)
            Me._extensions = extensions
            Me._maxBytes = maxLength
            Me.ErrorMessage = "{0}は{1}KB以下の{2}ファイルをご指定ください。"
        End Sub

        Public Overrides Function FormatErrorMessage(name As String) As String
            Dim kByte = Math.Floor(Me._maxBytes / 1024)
            Return String.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, kByte, Me._extensions)
        End Function

        Public Overrides Function IsValid(value As Object) As Boolean
            If value Is Nothing Then
                Return True
            End If

            Dim postedFile As HttpPostedFileBase = value

            If (postedFile Is Nothing) Then
                Return True
            End If

            If postedFile.ContentLength > Me._maxBytes Then
                Return False
            End If

            Dim ext = Path.GetExtension(postedFile.FileName).Replace(".", "")

            If (Not String.IsNullOrEmpty(Me._extensions) And (Not Me._extensions.Split(";").Any(Function(p) p.ToLower() = ext.ToLower()))) Then
                Return False
            End If

            Return True
        End Function

        Public Function GetClientValidationRules(ByVal metadata As ModelMetadata, ByVal context As ControllerContext) As IEnumerable(Of ModelClientValidationRule) Implements IClientValidatable.GetClientValidationRules
            Dim rule = New ModelClientValidationRule With {
                .ValidationType = "fileupload",
                .ErrorMessage = FormatErrorMessage(metadata.GetDisplayName)
            }
            rule.ValidationParameters("extensions") = Me._extensions
            rule.ValidationParameters("maxbytes") = Me._maxBytes
            Dim list = New List(Of ModelClientValidationRule)()
            list.Add(rule)
            Return list
        End Function
    End Class
End Namespace
