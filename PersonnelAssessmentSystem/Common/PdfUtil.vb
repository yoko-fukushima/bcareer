Imports System.IO
Imports iTextSharp.text.pdf
Imports iTextSharp.text
Imports iTextSharp.text.Font
Imports System.Globalization
Imports Ionic.Zip
Imports iTextSharp.text.pdf.AcroFields

Public Class PdfUtil

    Public Shared Function CreateBonusPdf(ByVal outputStream As Stream, model As EvaluationResultBonusPDFViewModel) As Boolean
        Using templateReader = CreatePDFTemplateReader("~/App_Data/notification_bonus_template_1.pdf"),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            BuildBonusPDF(writer, templateReader, model)

            doc.Close()
        End Using

        Return True

    End Function

    Public Shared Function CreateBonus2TimesPdf(ByVal outputStream As Stream, model As EvaluationResultBonus2TimesPDFViewModel) As Boolean
        Using templateReader = CreatePDFTemplateReader("~/App_Data/notification_bonus_template_2.pdf"),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            BuildBonus2TimesPDF(writer, templateReader, model)

            doc.Close()
        End Using

        Return True

    End Function

    Public Shared Function CreateSalaryPdf(ByVal outputStream As Stream, model As EvaluationResultSalaryPDFViewModel) As Boolean
        Using templateReader = CreatePDFTemplateReader("~/App_Data/notification_salary_template_1.pdf"),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            BuildSalaryPDF(writer, templateReader, model)

            doc.Close()
        End Using

        Return True

    End Function

    Public Shared Function CreateSalary2TimesPdf(ByVal outputStream As Stream, model As EvaluationResultSalary2TimesPDFViewModel) As Boolean
        Using templateReader = CreatePDFTemplateReader("~/App_Data/notification_salary_template_2.pdf"),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            BuildSalary2TimesPDF(writer, templateReader, model)

            doc.Close()
        End Using

        Return True

    End Function

    Public Shared Function CreateUserPdf(ByVal outputStream As Stream, model As EmployeePDFDetailViewModel) As Boolean
        Using templateReader = CreatePDFTemplateReader("~/App_Data/user_template.pdf"),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            BuildUserInfoPDF(writer, templateReader, model)

            doc.Close()
        End Using

        Return True

    End Function

    Public Shared Function CreateUsersZip(ByVal outputStream As Stream, models As List(Of EmployeePDFDetailViewModel)) As Boolean
        Using zip = New ZipFile(), templateReader = CreatePDFTemplateReader("~/App_Data/user_template.pdf")

            ' pdfをzipにアーカイブする
            For Each model In models
                Using pdfStream = New MemoryStream()
                    Using doc = New Document(PageSize.A4),
                          writer = PdfWriter.GetInstance(doc, pdfStream)

                        doc.Open()

                        BuildUserInfoPDF(writer, templateReader, model)

                        doc.Close()
                    End Using

                    zip.AddEntry(model.UserName + ".pdf", pdfStream.ToArray())
                End Using
            Next

            ' zipをストリームに書き込む
            zip.Save(outputStream)
        End Using

        Return True
    End Function

    Private Shared Function CreatePDFTemplateReader(filePath As String) As PdfReader
        'テンプレートを開く
        Dim templatePath = Hosting.HostingEnvironment.MapPath(filePath)
        Dim reader = New PdfReader(templatePath)
        Return reader
    End Function

    Private Shared Function BuildUserInfoPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As EmployeePDFDetailViewModel) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim Font = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 11.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        ' 名前
        col.SetSimpleColumn(New Phrase(model.FullName + "様", Font), 60, 710, 500, 730, 11.0F, Element.ALIGN_LEFT)
        col.Go()

        ' 認証キー
        col.SetSimpleColumn(New Phrase(model.AuthKey, Font), 147, 490, 500, 510, 11.0F, Element.ALIGN_LEFT)
        col.Go()

        ' ユーザ名
        col.SetSimpleColumn(New Phrase(model.UserName, Font), 147, 343, 500, 362, 11.0F, Element.ALIGN_LEFT)
        col.Go()

        Return True

    End Function

    Private Shared Function BuildBonusPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As EvaluationResultBonusPDFViewModel) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim Font = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 10.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        ' 名前
        Text(col, Font, model.ユーザ名 + "様", 70, 670)

        ' 年/月(ヘッダ)
        Dim dtNow = Now
        Text(col, Font, dtNow.Year, 464, 732)
        Text(col, Font, dtNow.Month, 500, 732)

        Dim r1 = 188
        Dim r2 = 340

        ' 目標上期
        Text(col, Font, model.目標管理_上期_自己評価, r1, 377)
        Text(col, Font, model.目標管理_上期_最終評価, r2, 377)

        ' 支払
        Text(col, Font, model.ステージタイトル, 173, 262)
        Text(col, Font, String.Format("{0:#,0}円", model.賞与), 173, 246)
        Text(col, Font, model.賞与_備考, 173, 230)

        ' 会社
        TextRight(col, Font, model.会社名, 540, 70)
        TextRight(col, Font, model.代表者職名 + " " + model.代表者氏名, 540, 58)

        Return True
    End Function

    Private Shared Function BuildBonus2TimesPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As EvaluationResultBonus2TimesPDFViewModel) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim Font = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 10.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        ' 名前
        Text(col, Font, model.ユーザ名 + "様", 70, 670)

        ' 年/月(ヘッダ)
        Dim dtNow = Now
        Text(col, Font, dtNow.Year, 464, 732)
        Text(col, Font, dtNow.Month, 500, 732)

        ' 年度
        Text(col, Font, model.年度, 80, 413)

        Dim r1 = 242
        Dim r2 = 360

        ' 目標上期
        Text(col, Font, model.目標管理_上期_自己評価, r1, 379)
        Text(col, Font, model.目標管理_上期_最終評価, r2, 379)

        ' 目標下期
        Text(col, Font, model.目標管理_下期_自己評価, r1, 363)
        Text(col, Font, model.目標管理_下期_最終評価, r2, 363)

        ' 支払
        Text(col, Font, model.ステージタイトル, 173, 252)
        Text(col, Font, String.Format("{0:#,0}円", model.賞与), 173, 236)
        Text(col, Font, model.賞与_備考, 173, 220)

        ' 会社
        TextRight(col, Font, model.会社名, 540, 70)
        TextRight(col, Font, model.代表者職名 + " " + model.代表者氏名, 540, 58)

        Return True
    End Function


    Private Shared Function BuildSalaryPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As EvaluationResultSalaryPDFViewModel) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim Font = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 10.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        ' 名前
        Text(col, Font, model.ユーザ名 + "様", 56, 717)

        ' 年/月(ヘッダ)
        Dim dtNow = Now
        Text(col, Font, dtNow.Year, 484, 739)
        Text(col, Font, dtNow.Month, 524, 739)

        ' 年/月(ヘッダ)
        Text(col, Font, model.年度, 56, 560)

        Dim r1 = 178
        Dim r2 = 320

        ' コンピテンシー
        Text(col, Font, model.コンピテンシー_自己評価, r1, 517)
        Text(col, Font, model.コンピテンシー_最終評価, r2, 517)

        ' コアバリュー
        Text(col, Font, model.コアバリュー_自己評価, r1, 470)
        Text(col, Font, model.コアバリュー_最終評価, r2, 470)

        ' 目標上期
        Text(col, Font, model.目標管理_上期_自己評価, r1, 397)
        Text(col, Font, model.目標管理_上期_最終評価, r2, 397)

        ' 目標下期
        Text(col, Font, model.目標管理_下期_自己評価, r1, 349)
        Text(col, Font, model.目標管理_下期_最終評価, r2, 349)

        ' 総合評価
        Text(col, Font, model.総合評価, r1, 301)

        ' 支払
        Text(col, Font, model.ステージタイトル + "　" + model.ステージタイトル_備考, 153, 236)
        Text(col, Font, String.Format("{0:#,0}円", model.基本給) + "　" + model.基本給_備考, 153, 218)
        Text(col, Font, String.Format("{0:#,0}円", model.評価後基本給) + "　" + model.評価後基本給_備考, 153, 202)
        Text(col, Font, String.Format("{0:#,0}円", model.賞与) + "　" + model.賞与_備考, 153, 185)

        ' 会社
        TextRight(col, Font, model.会社名, 540, 70)
        TextRight(col, Font, model.代表者職名 + " " + model.代表者氏名, 540, 58)
        Return True
    End Function

    Private Shared Function BuildSalary2TimesPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As EvaluationResultSalary2TimesPDFViewModel) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim Font = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 10.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        ' 名前
        Text(col, Font, model.ユーザ名 + "様", 56, 717)

        ' 年/月(ヘッダ)
        Dim dtNow = Now
        Text(col, Font, dtNow.Year, 484, 739)
        Text(col, Font, dtNow.Month, 524, 739)

        ' 年/月(ヘッダ)
        Text(col, Font, model.年度, 56, 560)

        Dim r1 = 240
        Dim r2 = 375

        ' コンピテンシー
        Text(col, Font, model.コンピテンシー_自己評価1, r1, 520)
        Text(col, Font, model.コンピテンシー_最終評価1, r2, 520)
        Text(col, Font, model.コンピテンシー_自己評価2, r1, 503)
        Text(col, Font, model.コンピテンシー_最終評価2, r2, 503)

        ' コアバリュー
        Text(col, Font, model.コアバリュー_自己評価1, r1, 468)
        Text(col, Font, model.コアバリュー_最終評価1, r2, 468)
        Text(col, Font, model.コアバリュー_自己評価2, r1, 450)
        Text(col, Font, model.コアバリュー_最終評価2, r2, 450)

        ' 目標上期
        Text(col, Font, model.目標管理_上期_自己評価1, r1, 388)
        Text(col, Font, model.目標管理_上期_最終評価1, r2, 388)
        Text(col, Font, model.目標管理_上期_自己評価2, r1, 370)
        Text(col, Font, model.目標管理_上期_最終評価2, r2, 370)

        ' 目標下期
        Text(col, Font, model.目標管理_下期_自己評価1, r1, 331)
        Text(col, Font, model.目標管理_下期_最終評価1, r2, 331)
        Text(col, Font, model.目標管理_下期_自己評価2, r1, 313)
        Text(col, Font, model.目標管理_下期_最終評価2, r2, 313)

        ' 総合評価
        Text(col, Font, model.総合評価, 170, 273)

        ' 支払
        Text(col, Font, model.ステージタイトル + "　" + model.ステージタイトル_備考, 153, 204)
        Text(col, Font, String.Format("{0:#,0}円", model.基本給) + "　" + model.基本給_備考, 153, 188)
        Text(col, Font, String.Format("{0:#,0}円", model.評価後基本給) + "　" + model.評価後基本給_備考, 153, 172)
        Text(col, Font, String.Format("{0:#,0}円", model.賞与) + "　" + model.賞与_備考, 153, 156)

        ' 会社
        TextRight(col, Font, model.会社名, 540, 70)
        TextRight(col, Font, model.代表者職名 + " " + model.代表者氏名, 540, 58)
        Return True
    End Function


    Private Shared Sub TextRight(ByRef col As ColumnText, ByRef font As Font, value As String, right As Double, top As Double)
        col.SetSimpleColumn(New Phrase(value, font), 0, 0, right, top, 10.0F, Element.ALIGN_RIGHT)
        col.Go()
    End Sub

    Private Shared Sub Text(ByRef col As ColumnText, ByRef font As Font, value As String, left As Double, top As Double, Optional align As Integer = Element.ALIGN_LEFT)
        col.SetSimpleColumn(New Phrase(value, font), left, 0, 590, top, 10.0F, align)
        col.Go()
    End Sub

    Public Shared Function CreatePromoNoticePdf(ByVal outputStream As Stream, model As List(Of String), evalCountSetting As String) As Boolean
        Dim template As String
        If evalCountSetting = "1" Then
            template = "~/App_Data/notification-file-template/notification_salary_template_1.pdf"
        Else
            template = "~/App_Data/notification-file-template/notification_salary_template_2.pdf"
        End If

        Using templateReader = CreatePDFTemplateReader(template),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            Dim note As String = ""
            Dim footerText As String = ""
            If model IsNot Nothing Then
                Dim totalItems As Integer = model.Count()
                Dim itemsPerPage As Integer = 8
                Dim totalPages As Integer = Math.Ceiling(totalItems / itemsPerPage)

                For page As Integer = 1 To totalPages
                    If page > 1 Then
                        doc.NewPage()
                    End If

                    If totalPages > 1 AndAlso page < totalPages Then
                        note = "（次ページへ続く）"
                    Else
                        note = ""
                    End If

                    Dim pageItems = model.Skip((page - 1) * itemsPerPage).Take(itemsPerPage).ToList()
                    footerText = $"{page} / {totalPages}"

                    PromoNoticeDownloadPDF(writer, templateReader, pageItems, evalCountSetting, footerText, note)
                Next
            Else
                PromoNoticeDownloadPDF(writer, templateReader, model, evalCountSetting, footerText, note)
            End If

            doc.Close()
        End Using

        Return True

    End Function

    Private Shared Function PromoNoticeDownloadPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As List(Of String), evalCountSetting As String, footerText As String, note As String) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim FontNormal = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 10.0F, NORMAL, BaseColor.BLACK)
        Dim FontHalf = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 6.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        If model IsNot Nothing Then
            Dim lineSpace As Double = 18

            'Left Items Postion
            Dim startLeft As Double = 60
            Dim startLeftColon As Double = 160

            'Right Items Postion
            Dim startRight As Double = 300
            Dim startRightColon As Double = 400

            'Footer position
            Dim leftFooter As Double = 280
            Dim bottomFooter As Double = 40

            'Note position
            Dim leftNote As Double = 450
            Dim bottomNote As Double
            Dim startBottom As Double

            If evalCountSetting = "1" Then
                startBottom = 240
                bottomNote = 170
            Else
                startBottom = 210
                bottomNote = 140
            End If

            Dim displayedItems = model.Take(8).ToList()
            Dim leftItems = displayedItems.Take(4).ToList() ' four items in the left
            Dim rightItems = displayedItems.Skip(4).Take(4).ToList() ' four items in the right

            For i As Integer = 0 To leftItems.Count - 1

                Dim yPosition As Double = startBottom - (i * lineSpace)

                ProcessText(col, leftItems(i), FontNormal, FontHalf, startLeft, yPosition)
                Text(col, FontNormal, ":", startLeftColon, yPosition)
            Next

            For i As Integer = 0 To rightItems.Count - 1

                Dim yPosition As Double = startBottom - (i * lineSpace)

                ProcessText(col, rightItems(i), FontNormal, FontHalf, startRight, yPosition)
                Text(col, FontNormal, ":", startRightColon, yPosition)
            Next

            If footerText IsNot Nothing Then
                Text(col, FontNormal, footerText, leftFooter, bottomFooter)
            End If

            If note IsNot Nothing Then
                Text(col, FontNormal, note, leftNote, bottomNote)
            End If
        End If

        Return True
    End Function

    Private Shared Sub ProcessText(ByRef col As ColumnText, textItem As String, FontNormal As Font, FontHalf As Font, posX As Double, posY As Double)
        If textItem.Length <= 10 Then
            Text(col, FontNormal, $"{textItem} ", posX, posY)
        Else
            Dim firstLine As String = textItem.Substring(0, 10)
            Dim secondLine As String = textItem.Substring(10)

            Text(col, FontHalf, $"{firstLine}-", posX, posY) ' Line 1
            Text(col, FontHalf, $"{secondLine}", posX, posY - 8) ' Line 2
        End If
    End Sub

    Public Shared Function CreateBonusPaymentPdf(ByVal outputStream As Stream, model As List(Of String), evalCountSetting As String) As Boolean
        Dim template As String
        If evalCountSetting = "1" Then
            template = "~/App_Data/notification-file-template/notification_bonus_template_1.pdf"
        Else
            template = "~/App_Data/notification-file-template/notification_bonus_template_2.pdf"
        End If

        Using templateReader = CreatePDFTemplateReader(template),
              doc = New Document(templateReader.GetPageSize(1)),
              writer = PdfWriter.GetInstance(doc, outputStream)

            doc.Open()

            Dim note As String = ""
            Dim footerText As String = ""
            If model IsNot Nothing Then
                Dim totalItems As Integer = model.Count()
                Dim itemsPerPage As Integer = 8
                Dim totalPages As Integer = Math.Ceiling(totalItems / itemsPerPage)

                For page As Integer = 1 To totalPages
                    If page > 1 Then
                        doc.NewPage()
                    End If

                    If totalPages > 1 AndAlso page < totalPages Then
                        note = "（次ページへ続く）"
                    Else
                        note = ""
                    End If

                    Dim pageItems = model.Skip((page - 1) * itemsPerPage).Take(itemsPerPage).ToList()
                    footerText = $"{page} / {totalPages}"

                    BonusPaymentDownloadPDF(writer, templateReader, pageItems, evalCountSetting, footerText, note)
                Next
            Else
                BonusPaymentDownloadPDF(writer, templateReader, model, evalCountSetting, footerText, note)
            End If
            doc.Close()
        End Using

        Return True

    End Function
    Private Shared Function BonusPaymentDownloadPDF(ByRef pdfWriter As PdfWriter, ByRef pdfTemplateReader As PdfReader, model As List(Of String), evalCountSetting As String, footerText As String, note As String) As Boolean
        ' PDFテンプレートををコピーする
        Dim pb = pdfWriter.DirectContent
        pb.AddTemplate(pdfWriter.GetImportedPage(pdfTemplateReader, 1), 0, 0)

        'フォントの設定
        Dim fontName = Hosting.HostingEnvironment.MapPath("~/App_Data/fonts/ipag.ttc,0")
        Dim FontNormal = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 10.0F, NORMAL, BaseColor.BLACK)
        Dim FontHalf = FontFactory.GetFont(fontName, pdf.BaseFont.IDENTITY_H, pdf.BaseFont.EMBEDDED, 6.0F, NORMAL, BaseColor.BLACK)

        Dim col = New ColumnText(pb)

        If model IsNot Nothing Then

            Dim lineSpace As Double = 18
            Dim lineSpaceHalf As Double = 10

            'Left Items Postion
            Dim startLeft As Double = 70
            Dim startLeftColon As Double = 160

            'Right Items Postion
            Dim startRight As Double = 300
            Dim startRightColon As Double = 400

            'Footer position
            Dim leftFooter As Double = 280
            Dim bottomFooter As Double = 40

            'Note position
            Dim leftNote As Double = 450
            Dim bottomNote As Double
            Dim startBottom As Double

            If evalCountSetting = "1" Then
                startBottom = 270
                bottomNote = 200
            Else
                startBottom = 260
                bottomNote = 190
            End If

            Dim displayedItems = model.Take(8).ToList()
            Dim leftItems = displayedItems.Take(4).ToList() ' four items in the left
            Dim rightItems = displayedItems.Skip(4).Take(4).ToList() ' four items in the right

            For i As Integer = 0 To leftItems.Count - 1

                Dim yPosition As Double = startBottom - (i * lineSpace)

                ProcessText(col, leftItems(i), FontNormal, FontHalf, startLeft, yPosition)
                Text(col, FontNormal, ":", startLeftColon, yPosition)
            Next

            For i As Integer = 0 To rightItems.Count - 1

                Dim yPosition As Double = startBottom - (i * lineSpace)

                ProcessText(col, rightItems(i), FontNormal, FontHalf, startRight, yPosition)
                Text(col, FontNormal, ":", startRightColon, yPosition)
            Next

            If footerText IsNot Nothing Then
                Text(col, FontNormal, footerText, leftFooter, bottomFooter)
            End If

            If note IsNot Nothing Then
                Text(col, FontNormal, note, leftNote, bottomNote)
            End If
        End If

        Return True
    End Function
End Class