Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class HowtoHideRowColumnHeadersAndGridlines
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()

            ' >> radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_1-vb
            radSpreadsheet.ActiveWorksheetEditor.ShowRowColumnHeadings = False
            ' << radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_1-vb

            ' >> radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_2-vb
            radSpreadsheet.ActiveWorksheetEditor.ShowGridlines = False
            ' << radspreadsheet-howto-hide-row-column-headers-and-gridlines-block_2-vb
        End Sub


    End Class
End Namespace
