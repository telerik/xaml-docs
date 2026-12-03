Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Documents.Spreadsheet.Utilities

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class HowtoCustomizeRowColumnHeaders
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-howto-customize-row-column-headers-block_1-vb
        Public Class CustomNameConverter
            Inherits HeaderNameRenderingConverterBase
            Protected Overrides Function ConvertColumnIndexToNameOverride(context As HeaderNameRenderingConverterContext, columnIndex As Integer) As String
                If columnIndex = 0 AndAlso context.VisibleRange.FromIndex.RowIndex >= 1 AndAlso context.VisibleRange.FromIndex.RowIndex <= 5 Then
                    Return "First Name"
                End If

                Return MyBase.ConvertColumnIndexToNameOverride(context, columnIndex)
            End Function
        End Class
        ' << radspreadsheet-howto-customize-row-column-headers-block_1-vb

        Private Sub Block2Method()
            ' >> radspreadsheet-howto-customize-row-column-headers-block_2-vb
            radSpreadsheet.Workbook.Worksheets(0).HeaderNameRenderingConverter = New CustomNameConverter()
            ' << radspreadsheet-howto-customize-row-column-headers-block_2-vb
        End Sub
    End Class
End Namespace
