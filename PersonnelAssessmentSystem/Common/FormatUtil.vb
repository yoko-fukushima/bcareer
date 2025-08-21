Imports System.ComponentModel.DataAnnotations

Public Class FormatUtil
    Public Shared Function Between(lower As Integer?, upper As Integer?, Optional prefix As String = "") As String
        If (lower Is Nothing And upper Is Nothing) Then
            Return ""
        ElseIf (upper Is Nothing) Then
            Return String.Format("{0}{1}～", lower, prefix)
        ElseIf (lower Is Nothing) Then
            Return String.Format("～{0}{1}", upper, prefix)
        Else
            Return String.Format("{0}{1}～{2}{3}", lower, prefix, upper, prefix)
        End If
    End Function

    Public Shared Function Pad0(ByVal value As Integer?, ByVal padding As Integer) As String
        If value Is Nothing Then
            Return ""
        Else
            Dim valueStr = value.ToString()
            Return valueStr.PadLeft(padding, "0")
        End If
    End Function

    Public Shared Function ConvertList(list As List(Of SelectListItem), value As Integer?) As List(Of SelectListItem)
        Dim convertedList = New List(Of SelectListItem)
        For Each s In list
            Dim b = If(s.Value = value, True, False)
            convertedList.Add(New SelectListItem With {
                .Value = s.Value,
                .Text = s.Text,
                .Selected = b
            })
        Next

        Return convertedList
    End Function

    Public Shared Function ConvertListText(list As List(Of SelectListItem), text As String) As List(Of SelectListItem)
        Dim convertedList = New List(Of SelectListItem)
        For Each s In list
            Dim b = s.Text = text
            convertedList.Add(New SelectListItem With {
                .Value = s.Value,
                .Text = s.Text,
                .Selected = b
            })
        Next

        Return convertedList
    End Function

    Public Shared Function GetModelErrorMessages(errors As List(Of ValidationResult)) As String
        Dim errorMessages = ""
        For Each e In errors
            errorMessages += e.ErrorMessage + " "
        Next
        Return errorMessages
    End Function

    Public Shared Function UserName(user As ApplicationUser) As String
        If user.削除フラグ Then
            Return String.Format("{0} {1}(削除済み)", user.姓, user.名)
        End If

        Return String.Format("{0} {1}", user.姓, user.名)
    End Function
    Public Shared Function UserName(user As EmployeeSQL.EmployeeListTmpViewModel) As String
        If user.削除フラグ Then
            Return String.Format("{0} {1}(削除済み)", user.姓, user.名)
        End If

        Return String.Format("{0} {1}", user.姓, user.名)
    End Function

    Public Shared Function UserName(userSEQ As Integer?, mapId2User As Dictionary(Of Integer, ApplicationUser)) As String
        Dim name = ""
        If mapId2User.ContainsKeyNullable(userSEQ) Then
            Dim user = mapId2User(userSEQ)
            name = FormatUtil.UserName(user)
        End If
        Return name
    End Function

    Public Shared Function UserName(userSEQ As Integer?, mapId2User As Dictionary(Of Integer, EmployeeSQL.EmployeeListTmpViewModel)) As String
        Dim name = ""
        If mapId2User.ContainsKeyNullable(userSEQ) Then
            Dim user = mapId2User(userSEQ)
            name = FormatUtil.UserName(user)
        End If
        Return name
    End Function

End Class
