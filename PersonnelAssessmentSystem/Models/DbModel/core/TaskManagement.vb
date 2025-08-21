Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Partial Public Class TaskManagement
    <Key>
    <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
    Public Property Id As Integer

    Public Property UserId As String

    Public Property DueDate As Date

    Public Property DueDateFrom As Date

    Public Property DueDateTo As Date

    Public Property Content As String

    Public Property Status As Integer
End Class
