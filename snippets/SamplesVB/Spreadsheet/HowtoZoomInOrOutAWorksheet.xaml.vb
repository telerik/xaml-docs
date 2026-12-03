Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class HowtoZoomInOrOutAWorksheet
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_1-vb

            radSpreadsheet.ActiveWorksheetEditor.ScaleFactor = New Size(2, 2)
            ' << radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_1-vb

            ' >> radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_2-vb

            radSpreadsheet.ActiveWorksheetEditor.ScaleFactor = New Size(0.5, 0.5)
            ' << radspreadsheet-howto-zoom-in-or-out-a-worksheet-block_2-vb
        End Sub



    End Class
End Namespace
