Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports PersonnelAssessmentSystem.Exception
Imports System.ComponentModel.DataAnnotations
Imports System.Threading.Tasks
Imports System.Transactions
Imports iTextSharp.text.pdf.parser

Public Class SkillMapImportCSVService
    Private ReadOnly skillMapSQL As SkillMapSQL
    Private ReadOnly csvLines As New List(Of String())
    Private ReadOnly csvFields = {
        "大分類",
        "中分類",
        "小分類",
        "スキル"
    }

    Sub New(inputStream As Stream, db As ApplicationDbContext)
        csvLines = ReadCsv(inputStream)
        skillMapSQL = New SkillMapSQL(db)
    End Sub

    Public Async Function Import(httpContext As HttpContextBase, currentReference As Integer) As Threading.Tasks.Task(Of Boolean)

        Dim viewModels As New List(Of SkillMapImportCSVViewModel)
        viewModels = Await GetModles(currentReference)

        Await skillMapSQL.BulkInsertSkillMapAsync(httpContext, viewModels)

        Return True
    End Function

    Public Async Function GetModles(currentReference As Integer) As Task(Of List(Of SkillMapImportCSVViewModel))
        Dim models As New List(Of SkillMapImportCSVViewModel)

        Await ValidationCSVHeader(csvLines)

        For i = 1 To csvLines.Count - 1
            Dim line = csvLines(i)
            Dim model = Await GetModel(line, i + 1, currentReference)
            models.Add(model)
        Next
        Return models
    End Function

    Private Async Function ValidationCSVLine(
        fields As String(),
        lineCount As Integer) As Task(Of String())

        If fields(0).Length = 0 Then
            Throw New ErrorPageException(lineCount.ToString() + "大分類は必須です。")
        ElseIf fields(0).Length > 100 Then
            Throw New ErrorPageException(lineCount.ToString() + "大分類は100文字以下の文字列を入力してください。")
        End If
        If fields.Length < 2 Then
            fields = fields.Concat(New String() {String.Empty}).ToArray()
        Else
            If fields(1) IsNot Nothing AndAlso fields(1).Length > 100 Then
                Throw New ErrorPageException(lineCount.ToString() + "中分類は100文字以下の文字列を入力してください。")
            End If
        End If
        If fields.Length < 3 Then
            fields = fields.Concat(New String() {String.Empty}).ToArray()
        Else
            If fields(2) IsNot Nothing AndAlso fields(2).Length > 100 Then
                Throw New ErrorPageException(lineCount.ToString() + "小分類は100文字以下の文字列を入力してください。")
            End If
        End If
        If fields.Length < 4 Then
            fields = fields.Concat(New String() {String.Empty}).ToArray()
        Else
            If fields(3) IsNot Nothing AndAlso fields(3).Length > 800 Then
                Throw New ErrorPageException(lineCount.ToString() + "スキルは800文字以下の文字列を入力してください。")
            End If
        End If

        Return fields
    End Function

    Private Async Function ValidationCSVHeader(
        csvLines As List(Of String())) As Task

        If csvLines.Count = 0 Then
            Throw New ErrorPageException("画面のスキルマップ詳細と一致しません。")
        End If

        Dim line = csvLines(0)

        If line.Length <> csvFields.Length Then
            Throw New ErrorPageException("画面のスキルマップ詳細と一致しません。")
        End If

        For i As Integer = 0 To line.Length - 1
            If line(i) <> csvFields(i) Then
                Throw New ErrorPageException("画面のスキルマップ詳細と一致しません。")
            End If
        Next

    End Function

    Private Async Function GetModel(
        fields As String(),
        lineCount As Integer,
        currentReference As Integer
        ) As Task(Of SkillMapImportCSVViewModel)

        fields = Await ValidationCSVLine(fields, lineCount)

        Dim model = New SkillMapImportCSVViewModel With {
                .CurrentReferenceId = currentReference,
                .CurrentMajorName = fields(0),
                .CurrentMiddleName = fields(1),
                .CurrentSmallName = fields(2),
                .CurrentSkillName = fields(3)
            }
        Return model

    End Function

    Private Function ReadCsv(stream As Stream) As List(Of String())
        Dim csvLines = New List(Of String())

        Using parser = New TextFieldParser(stream, Encoding.UTF8)
            parser.TextFieldType = FieldType.Delimited
            parser.SetDelimiters(",")
            parser.HasFieldsEnclosedInQuotes = True

            While Not parser.EndOfData
                Dim fields = parser.ReadFields()
                csvLines.Add(fields)
            End While
        End Using

        Return csvLines
    End Function
End Class