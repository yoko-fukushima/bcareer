Imports System
Imports System.ComponentModel.DataAnnotations
Imports System.Globalization

Namespace AttributeExtension
    Public Class StringLengthBytesAttribute
        Inherits ValidationAttribute
        Implements IClientValidatable

        Private _maxByteLength As Integer

        Public Sub New(maxByteLength As Integer)
            Me._maxByteLength = maxByteLength
            Me.ErrorMessage = "{0}は{1}文字以内で入力ください。(半角は1/2文字でカウントされます)"
        End Sub

        Public Overrides Function FormatErrorMessage(name As String) As String
            Return String.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, Me._maxByteLength / 2)
        End Function

        Public Overrides Function IsValid(value As Object) As Boolean
            If value Is Nothing Then
                Return True
            End If

            Dim byteLength = System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(value)

            If byteLength <= Me._maxByteLength Then
                Return True
            End If

            Return False
        End Function

        Public Function GetClientValidationRules(ByVal metadata As ModelMetadata, ByVal context As ControllerContext) As IEnumerable(Of ModelClientValidationRule) Implements IClientValidatable.GetClientValidationRules
            Dim rule = New ModelClientValidationRule With {
                .ValidationType = "stringlengthbytes",
                .ErrorMessage = FormatErrorMessage(metadata.GetDisplayName)
            }
            rule.ValidationParameters("opts") = _maxByteLength
            Dim list = New List(Of ModelClientValidationRule)()
            list.Add(rule)
            Return list
        End Function
    End Class
End Namespace
