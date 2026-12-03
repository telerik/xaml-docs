Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Forms
Imports Telerik.Documents.Spreadsheet.FormatProviders.OpenXml.Xlsx
Imports System.IO
Imports Telerik.Documents.Spreadsheet.Model
Imports System.Windows.Media
Imports Telerik.Documents.Model
#If Not NETFRAMEWORK
Imports Telerik.Documents.Common.Model
#End If
Imports System
Imports Telerik.Windows.Documents.FormatProviders.OpenXml.Docx
Imports Telerik.Windows.Documents.FormatProviders.Html
Imports Telerik.Windows.Documents.FormatProviders.Pdf
Imports Telerik.Windows.Controls.Pivot.Export
Imports Telerik.Windows.Documents.Model
Imports System.Runtime.InteropServices

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesExport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private pivot As RadPivotGrid
        ' >> radpivotgrid-features-export-block_1-vb
        Private Sub ExportToExcel()
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.DefaultExt = "xlsx"
            dialog.Filter = "Excel Workbook (xlsx) | *.xlsx |All Files (*.*) | *.*"

            Dim result = dialog.ShowDialog()
            If result = Forms.DialogResult.OK Then
                Try
                    Using stream = dialog.OpenFile()
                        Dim workbook = GenerateWorkbook()

                        Dim provider As XlsxFormatProvider = New XlsxFormatProvider()
                        provider.Export(workbook, stream, Nothing)
                    End Using
                Catch ex As IOException
                    System.Windows.MessageBox.Show(ex.Message)
                End Try
            End If
        End Sub

        Private Function GenerateWorkbook() As Workbook
            Dim export = pivot.GenerateExport()

            Dim workbook As Workbook = New Workbook()
            workbook.History.IsEnabled = False

            Dim worksheet = workbook.Worksheets.Add()

            workbook.SuspendLayoutUpdate()
            Dim rowCount = export.RowCount
            Dim columnCount = export.ColumnCount

            Dim allCells = worksheet.Cells(0, 0, rowCount - 1, columnCount - 1)
            allCells.SetFontFamily(New ThemableFontFamily(pivot.FontFamily))
            allCells.SetFontSize(12)
            allCells.SetFill(GenerateFill(pivot.Background))

            For Each cellInfo In export.Cells
                Dim rowStartIndex = cellInfo.Row
                Dim rowEndIndex = rowStartIndex + cellInfo.RowSpan - 1
                Dim columnStartIndex = cellInfo.Column
                Dim columnEndIndex = columnStartIndex + cellInfo.ColumnSpan - 1

                Dim cellSelection = worksheet.Cells(rowStartIndex, columnStartIndex)

                Dim value = cellInfo.Value
                If value IsNot Nothing Then
                    cellSelection.SetValue(Convert.ToString(value))
                    cellSelection.SetVerticalAlignment(RadVerticalAlignment.Center)
                    cellSelection.SetHorizontalAlignment(GetHorizontalAlignment(cellInfo.TextAlignment))
                    Dim indent = cellInfo.Indent
                    If indent > 0 Then
                        cellSelection.SetIndent(indent)
                    End If
                End If

                cellSelection = worksheet.Cells(rowStartIndex, columnStartIndex, rowEndIndex, columnEndIndex)

                SetCellProperties(cellInfo, cellSelection)
            Next

            For i = 0 To columnCount - 1
                Dim columnSelection = worksheet.Columns(i)
                columnSelection.AutoFitWidth()

                'NOTE: workaround for incorrect autofit.
                Dim newWidth = worksheet.Columns(i).GetWidth().Value.Value + 15
                columnSelection.SetWidth(New ColumnWidth(newWidth, False))
            Next

            workbook.ResumeLayoutUpdate()
            Return workbook
        End Function

        Private Function GetHorizontalAlignment(textAlignment As TextAlignment) As RadHorizontalAlignment
            Select Case textAlignment
                Case TextAlignment.Center
                    Return RadHorizontalAlignment.Center

                Case TextAlignment.Left
                    Return RadHorizontalAlignment.Left

                Case TextAlignment.Right
                    Return RadHorizontalAlignment.Right
                Case Else
                    Return RadHorizontalAlignment.Justify
            End Select
        End Function

        Private Shared Sub SetCellProperties(cellInfo As PivotExportCellInfo, cellSelection As CellSelection)
            Dim fill = GenerateFill(cellInfo.Background)
            If fill IsNot Nothing Then
                cellSelection.SetFill(fill)
            End If

            Dim solidBrush As SolidColorBrush = TryCast(cellInfo.Foreground, SolidColorBrush)
            If solidBrush IsNot Nothing Then
                cellSelection.SetForeColor(New ThemableColor(solidBrush.Color))
            End If

            If cellInfo.FontWeight.HasValue AndAlso cellInfo.FontWeight.Value <> FontWeights.Normal Then
                cellSelection.SetIsBold(True)
            End If

            Dim solidBorderBrush As SolidColorBrush = TryCast(cellInfo.BorderBrush, SolidColorBrush)
            If solidBorderBrush IsNot Nothing AndAlso cellInfo.BorderThickness.HasValue Then
                Dim borderThickness = cellInfo.BorderThickness.Value
                Dim color = New ThemableColor(solidBorderBrush.Color)
                Dim leftBorder = New CellBorder(GetBorderStyle(borderThickness.Left), color)
                Dim topBorder = New CellBorder(GetBorderStyle(borderThickness.Top), color)
                Dim rightBorder = New CellBorder(GetBorderStyle(borderThickness.Right), color)
                Dim bottomBorder = New CellBorder(GetBorderStyle(borderThickness.Bottom), color)
                Dim insideBorder = If(cellInfo.Background IsNot Nothing, New CellBorder(CellBorderStyle.None, color), Nothing)
                cellSelection.SetBorders(New CellBorders(leftBorder, topBorder, rightBorder, bottomBorder, insideBorder, insideBorder, Nothing, Nothing))
            End If
        End Sub

        Private Shared Function GetBorderStyle(thickness As Double) As CellBorderStyle
            If thickness < 1 Then
                Return CellBorderStyle.None
            ElseIf thickness < 2 Then
                Return CellBorderStyle.Thin
            ElseIf thickness < 3 Then
                Return CellBorderStyle.Medium
            Else
                Return CellBorderStyle.Thick
            End If
        End Function

        Private Shared Function GenerateFill(brush As Brush) As IFill
            If brush IsNot Nothing Then
                Dim solidBrush As SolidColorBrush = TryCast(brush, SolidColorBrush)
                If solidBrush IsNot Nothing Then
                    Return PatternFill.CreateSolidFill(solidBrush.Color)
                End If
            End If

            Return Nothing
        End Function
        ' << radpivotgrid-features-export-block_1-vb

        ' >> radpivotgrid-features-export-block_2-vb
        Private Function GenerateRadDocument() As RadDocument
            Dim export = pivot.GenerateExport()
            Dim rowCount = export.RowCount
            Dim columnCount = export.ColumnCount

            Dim document As RadDocument = New RadDocument()
            document.SectionDefaultPageMargin = New Telerik.Windows.Documents.Layout.Padding(10)
            document.LayoutMode = DocumentLayoutMode.Paged
            document.SectionDefaultPageOrientation = PageOrientation.Landscape
            document.Style.SpanProperties.FontFamily = pivot.FontFamily
            document.Style.SpanProperties.FontSize = pivot.FontSize
            document.Style.ParagraphProperties.SpacingAfter = 0

            Dim section = New Section()
            document.Sections.Add(section)
            section.Blocks.Add(New Paragraph())

            Dim table = New Table(rowCount, columnCount)
            section.Blocks.Add(table)

            Dim tableRows = table.Rows.ToArray()
            For Each cellInfo In export.Cells
                Dim rowStartIndex = cellInfo.Row
                Dim rowEndIndex = rowStartIndex + cellInfo.RowSpan - 1
                Dim columnStartIndex = cellInfo.Column
                Dim columnEndIndex = columnStartIndex + cellInfo.ColumnSpan - 1

                Dim value = cellInfo.Value
                Dim text = Convert.ToString(value)
                If Not String.IsNullOrWhiteSpace(text) Then
                    Dim cells = tableRows(rowStartIndex).Cells.ToArray()
                    Dim cell = cells(columnStartIndex)
                    Dim paragraph As Paragraph = New Paragraph()
                    cell.Blocks.Add(paragraph)
                    Dim span = New Span(text)
                    paragraph.Inlines.Add(span)
                    paragraph.TextAlignment = GetTextAlignment(cellInfo.TextAlignment)

                    If cellInfo.FontWeight.HasValue Then
                        span.FontWeight = cellInfo.FontWeight.Value
                    End If

                    Dim foreColor As Color
                    If GetColor(cellInfo.Foreground, foreColor) Then
                        span.ForeColor = foreColor
                    End If

                    cell.VerticalAlignment = GetVerticalAlignment(cellInfo.VerticalAlignment)
                    paragraph.LeftIndent = cellInfo.Indent * 20
                End If

                Dim borderThickness = cellInfo.BorderThickness
                Dim borderBrush = cellInfo.BorderBrush
                Dim background = cellInfo.Background

                Dim backColor As Color
                Dim hasBackground = GetColor(cellInfo.Background, backColor)

                If cellInfo.RowSpan > 1 AndAlso cellInfo.ColumnSpan > 1 Then
                    For k = rowStartIndex To rowEndIndex
                        Dim cells = tableRows(k).Cells.ToArray()
                        For j = columnStartIndex To columnEndIndex
                            Dim cell = cells(j)
                            If hasBackground Then
                                cell.Background = backColor
                            End If

                            cell.Borders = GetCellBorders(borderThickness, borderBrush, cell.Borders, k, rowStartIndex, rowEndIndex, j, columnStartIndex, columnEndIndex, hasBackground)
                        Next

                    Next
                ElseIf cellInfo.RowSpan > 1 Then
                    For j = rowStartIndex To rowEndIndex
                        ' TODO: check when ColumnSpan > 1;
                        Dim cell = tableRows(j).Cells.ToArray()(columnStartIndex)

                        Dim cellPosition = If(j = rowStartIndex, Position.First, If(j = rowEndIndex, Position.Last, Position.Middle))

                        cell.Borders = GetCellBorders(borderThickness, borderBrush, cellPosition, cell.Borders, True, cellInfo.Background IsNot Nothing)
                        If hasBackground Then
                            cell.Background = backColor
                        End If
                    Next
                ElseIf cellInfo.ColumnSpan > 1 Then
                    Dim cells = tableRows(rowStartIndex).Cells.ToArray()
                    For j = columnStartIndex To columnEndIndex
                        ' TODO: check when RowSpan > 1;
                        Dim cell = cells(j)

                        Dim cellPosition = If(j = columnStartIndex, Position.First, If(j = columnEndIndex, Position.Last, Position.Middle))
                        If hasBackground Then
                            cell.Background = backColor
                        End If

                        cell.Borders = GetCellBorders(borderThickness, borderBrush, cellPosition, cell.Borders, False, hasBackground)
                    Next
                End If
            Next

            Return document
        End Function

        Private Enum Position
            First
            Middle
            Last
        End Enum

        Private Function GetColor(brush As Brush, <Out> ByRef color As Color) As Boolean
            Dim solidBrush As SolidColorBrush = TryCast(brush, SolidColorBrush)
            If solidBrush IsNot Nothing Then
                color = solidBrush.Color
                Return True
            End If

            color = Colors.White
            Return False
        End Function

        Private Function GetCellBorders(borderThickness As Thickness?, borderBrush As Brush, cellBorders As TableCellBorders, rowIndex As Integer, rowStartIndex As Integer, rowEndIndex As Integer, columnIndex As Integer, columnStartIndex As Integer, columnEndIndex As Integer, hasBackground As Boolean) As TableCellBorders
            Dim borderBrushColor As Color
            GetColor(borderBrush, borderBrushColor)

            If Not borderThickness.HasValue Then
                Return New TableCellBorders(New Border(Telerik.Windows.Documents.Model.BorderStyle.None))
            End If

            Dim thickness = borderThickness.Value
            Dim topBorder = cellBorders.Top
            Dim bottomBorder = cellBorders.Bottom
            Dim leftBorder = cellBorders.Left
            Dim rightBorder = cellBorders.Right

            If rowIndex = rowStartIndex Then
                topBorder = New Border(thickness.Top, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
            End If

            If rowIndex = rowEndIndex Then
                bottomBorder = New Border(thickness.Bottom, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
            End If

            If rowStartIndex < rowIndex AndAlso rowIndex < rowEndIndex Then
                topBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Top)
                bottomBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Bottom)
            End If

            If columnIndex = columnStartIndex Then
                leftBorder = New Border(thickness.Left, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
            End If

            If columnIndex = columnEndIndex Then
                rightBorder = New Border(thickness.Right, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
            End If

            If columnStartIndex < columnIndex AndAlso columnIndex < columnEndIndex Then
                leftBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Left)
                rightBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Right)
            End If

            Return New TableCellBorders(leftBorder, topBorder, rightBorder, bottomBorder)
        End Function

        Private Function GetCellBorders(borderThickness As Thickness?, borderBrush As Brush, cellPosition As Position, cellBorders As TableCellBorders, isRow As Boolean, hasBackground As Boolean) As TableCellBorders
            Dim borderBrushColor As Color
            GetColor(borderBrush, borderBrushColor)

            If Not borderThickness.HasValue Then
                Return New TableCellBorders(New Border(Telerik.Windows.Documents.Model.BorderStyle.None))
            End If

            Dim thickness = borderThickness.Value
            If isRow Then
                Dim leftBorder = New Border(thickness.Left, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                Dim rightBorder = New Border(thickness.Right, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                Dim topBorder As Border
                Dim bottomBorder As Border
                Select Case cellPosition
                    Case Position.First
                        topBorder = New Border(thickness.Top, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                        bottomBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Bottom)

                    Case Position.Middle
                        topBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Top)
                        bottomBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Bottom)
                    Case Else
                        topBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Top)
                        bottomBorder = New Border(thickness.Bottom, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                End Select

                Return New TableCellBorders(leftBorder, topBorder, rightBorder, bottomBorder)
            Else
                Dim topBorder = New Border(thickness.Top, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                Dim bottomBorder = New Border(thickness.Bottom, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                Dim leftBorder As Border
                Dim rightBorder As Border
                Select Case cellPosition
                    Case Position.First
                        leftBorder = New Border(thickness.Left, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                        rightBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Right)

                    Case Position.Middle
                        leftBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Left)
                        rightBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Right)
                    Case Else
                        leftBorder = If(hasBackground, New Border(Telerik.Windows.Documents.Model.BorderStyle.None), cellBorders.Left)
                        rightBorder = New Border(thickness.Right, Telerik.Windows.Documents.Model.BorderStyle.Single, borderBrushColor)
                End Select

                Return New TableCellBorders(leftBorder, topBorder, rightBorder, bottomBorder)
            End If
        End Function

        Private Function GetVerticalAlignment(verticalAlignment As VerticalAlignment) As Telerik.Windows.Documents.Layout.RadVerticalAlignment
            Select Case verticalAlignment
                Case VerticalAlignment.Bottom
                    Return Telerik.Windows.Documents.Layout.RadVerticalAlignment.Bottom

                Case VerticalAlignment.Stretch, VerticalAlignment.Center
                    Return Telerik.Windows.Documents.Layout.RadVerticalAlignment.Center
                Case Else
                    Return Telerik.Windows.Documents.Layout.RadVerticalAlignment.Top
            End Select
        End Function

        Private Function GetTextAlignment(textAlignment As TextAlignment) As Telerik.Windows.Documents.Layout.RadTextAlignment
            Select Case textAlignment
                Case TextAlignment.Center
                    Return Telerik.Windows.Documents.Layout.RadTextAlignment.Center

                Case TextAlignment.Justify
                    Return Telerik.Windows.Documents.Layout.RadTextAlignment.Justify

                Case TextAlignment.Right
                    Return Telerik.Windows.Documents.Layout.RadTextAlignment.Right
                Case Else
                    Return Telerik.Windows.Documents.Layout.RadTextAlignment.Left
            End Select
        End Function
        ' << radpivotgrid-features-export-block_2-vb

        ' >> radpivotgrid-features-export-block_3-vb
        Private Shared Sub SaveFile(dialog As SaveFileDialog, provider As Telerik.Windows.Documents.FormatProviders.IDocumentFormatProvider, document As RadDocument)
            Dim result = dialog.ShowDialog()
            If result = Forms.DialogResult.OK Then
                Try
                    Using stream = dialog.OpenFile()
                        provider.Export(document, stream)
                    End Using
                Catch ex As IOException
                    System.Windows.MessageBox.Show(ex.Message)
                End Try
            End If
        End Sub
        ' << radpivotgrid-features-export-block_3-vb
        Private richTextBox As RadRichTextBox = New RadRichTextBox()
        ' >> radpivotgrid-features-export-block_4-vb
        Private Sub WordExport_Click(sender As Object, e As RoutedEventArgs)
            Dim document As RadDocument = GenerateRadDocument()
            richTextBox.Document = document

            Dim provider = New DocxFormatProvider()
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.DefaultExt = "docx"
            dialog.Filter = "Word document (docx) | *.docx |All Files (*.*) | *.*"
            SaveFile(dialog, provider, document)
        End Sub
        ' << radpivotgrid-features-export-block_4-vb

        ' >> radpivotgrid-features-export-block_5-vb
        Private Sub PdfExport_Click(sender As Object, e As RoutedEventArgs)
            Dim document As RadDocument = GenerateRadDocument()
            richTextBox.Document = document

            Dim provider = New PdfFormatProvider()
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.DefaultExt = "pdf"
            dialog.Filter = "Pdf document (pdf) | *.pdf |All Files (*.*) | *.*"
            SaveFile(dialog, provider, document)
        End Sub
        ' << radpivotgrid-features-export-block_5-vb

        ' >> radpivotgrid-features-export-block_6-vb
        Private Sub HtmlExport_Click(sender As Object, e As RoutedEventArgs)
            Dim document As RadDocument = GenerateRadDocument()
            richTextBox.Document = document

            Dim provider = New HtmlFormatProvider()
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.DefaultExt = "html"
            dialog.Filter = "Html document (html) | *.html |All Files (*.*) | *.*"
            SaveFile(dialog, provider, document)
        End Sub
        ' << radpivotgrid-features-export-block_6-vb

    End Class
End Namespace
